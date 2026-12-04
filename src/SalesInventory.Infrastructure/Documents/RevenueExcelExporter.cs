using ClosedXML.Excel;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Infrastructure.Documents;

/// <summary>Daily revenue report as .xlsx (ClosedXML): sheet "DoanhThu", header, rows, total row.</summary>
public class RevenueExcelExporter : IRevenueExcelExporter
{
    private const string MoneyFormat = "#,##0 \"₫\"";

    public byte[] Export(IReadOnlyList<RevenueByDayDto> rows, DateOnly from, DateOnly to)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("DoanhThu");

        sheet.Cell(1, 1).Value = $"Báo cáo doanh thu từ {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}";
        sheet.Cell(1, 1).Style.Font.Bold = true;

        var header = new[] { "Ngày", "Số đơn", "Doanh thu" };
        for (var c = 0; c < header.Length; c++)
        {
            sheet.Cell(3, c + 1).Value = header[c];
            sheet.Cell(3, c + 1).Style.Font.Bold = true;
            sheet.Cell(3, c + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        var r = 4;
        foreach (var row in rows)
        {
            sheet.Cell(r, 1).Value = row.Date.ToDateTime(TimeOnly.MinValue);
            sheet.Cell(r, 1).Style.DateFormat.Format = "dd/MM/yyyy";
            sheet.Cell(r, 2).Value = row.OrderCount;
            sheet.Cell(r, 3).Value = row.TotalRevenue;
            sheet.Cell(r, 3).Style.NumberFormat.Format = MoneyFormat;
            r++;
        }

        // Total row uses formulas so the sheet stays correct if someone edits a value.
        sheet.Cell(r, 1).Value = "Tổng cộng";
        sheet.Cell(r, 2).FormulaA1 = rows.Count == 0 ? "0" : $"SUM(B4:B{r - 1})";
        sheet.Cell(r, 3).FormulaA1 = rows.Count == 0 ? "0" : $"SUM(C4:C{r - 1})";
        sheet.Cell(r, 3).Style.NumberFormat.Format = MoneyFormat;
        sheet.Range(r, 1, r, 3).Style.Font.Bold = true;

        sheet.Columns(1, 3).AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
