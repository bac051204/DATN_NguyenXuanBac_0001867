using System.Data.Common;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common;
using FluentValidationException = FluentValidation.ValidationException;

namespace SalesInventory.Api.Middleware;

/// <summary>
/// Turns every unhandled exception into an RFC 9457 ProblemDetails response (application/problem+json).
/// Business exceptions keep their message; unexpected ones become a generic 500 without internals
/// (stack trace only in Development).
/// </summary>
public class GlobalExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            await WriteProblemAsync(context, ex);
        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception exception)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        var (status, title) = exception switch
        {
            FluentValidationException => (StatusCodes.Status400BadRequest, "Dữ liệu không hợp lệ."),
            InvalidInputException => (StatusCodes.Status400BadRequest, exception.Message),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, exception.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ServiceUnavailableException => (StatusCodes.Status503ServiceUnavailable, exception.Message),
            SalesInventory.Application.Assistant.LlmException llm => (llm.StatusCode ?? StatusCodes.Status503ServiceUnavailable, exception.Message),
            BusinessRuleException => (StatusCodes.Status409Conflict, exception.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict,
                "Dữ liệu đã bị thay đổi bởi một yêu cầu khác, vui lòng thử lại."),
            DbUpdateException db when IsUniqueViolation(db) => (StatusCodes.Status409Conflict,
                "Dữ liệu bị trùng do một yêu cầu khác vừa lưu cùng lúc, vui lòng thử lại."),
            OperationCanceledException when context.RequestAborted.IsCancellationRequested => (499, "Yêu cầu đã bị hủy."),
            _ => (StatusCodes.Status500InternalServerError, "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại sau.")
        };

        // Expected business outcomes are warnings; anything else is an error with the full exception.
        if (status >= 500)
            logger.LogError(exception, "Unhandled exception for {Method} {Path}, traceId {TraceId}",
                context.Request.Method, context.Request.Path, traceId);
        else
            logger.LogWarning("Request {Method} {Path} failed with {Status}: {Message} (traceId {TraceId})",
                context.Request.Method, context.Request.Path, status, exception.Message, traceId);

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{status}",
            Title = title,
            Status = status,
            Instance = context.Request.Path,
            // Development shows the stack trace for 500s; Production never leaks internals.
            Detail = status >= 500 && environment.IsDevelopment() ? exception.ToString() : null
        };
        problem.Extensions["traceId"] = traceId;
        if (exception is InsufficientStockException stock)
            problem.Extensions["shortages"] = stock.Shortages;
        if (exception is FluentValidationException validation)
        {
            problem.Extensions["errors"] = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        }

        context.Response.Clear();
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem, (System.Text.Json.JsonSerializerOptions?)null,
            "application/problem+json", context.RequestAborted);
    }

    /// <summary>
    /// True when a save failed on a unique index, e.g. two concurrent requests generating the same
    /// order code (HD-/PN-yyyyMMdd-xxxx). SQL Server: error 2601/2627; SQLite (tests): "UNIQUE constraint failed".
    /// </summary>
    internal static bool IsUniqueViolation(DbUpdateException exception) => exception.InnerException switch
    {
        SqlException sql => sql.Number is 2601 or 2627,
        DbException db => db.Message.Contains("UNIQUE constraint failed", StringComparison.Ordinal),
        _ => false
    };
}
