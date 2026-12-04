namespace SalesInventory.Application.Common;

// Business exceptions thrown by application services; the API maps them to HTTP status codes.

/// <summary>Requested resource does not exist (HTTP 404).</summary>
public class NotFoundException(string message) : Exception(message);

/// <summary>Business rule violated, e.g. insufficient stock (HTTP 409).</summary>
public class BusinessRuleException(string message) : Exception(message);

/// <summary>Input is invalid in a way model binding could not catch (HTTP 400).</summary>
public class InvalidInputException(string message) : Exception(message);

/// <summary>Authentication failed, e.g. wrong email or password (HTTP 401).</summary>
public class UnauthorizedException(string message) : Exception(message);

/// <summary>Logged in, but this specific action is not allowed for the user's role (HTTP 403).</summary>
public class ForbiddenException(string message) : Exception(message);

/// <summary>
/// One or more lines exceed current stock (HTTP 409). Carries every short line, not just the first (FR-BAN-11).
/// </summary>
public class InsufficientStockException(IReadOnlyList<Dtos.StockShortageDto> shortages)
    : BusinessRuleException("Không đủ tồn kho: " + string.Join("; ", shortages.Select(s =>
        $"'{s.ProductName}' cần {s.Requested}, còn {s.Available} (thiếu {s.Requested - s.Available})")))
{
    public IReadOnlyList<Dtos.StockShortageDto> Shortages { get; } = shortages;
}

/// <summary>An external dependency (e.g. the AI provider) is unavailable or not configured (HTTP 503).</summary>
public class ServiceUnavailableException(string message) : Exception(message);
