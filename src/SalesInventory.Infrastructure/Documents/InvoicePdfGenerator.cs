using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Infrastructure.Documents;

/// <summary>Sales invoice as A4 PDF (QuestPDF, Community license set at startup).</summary>
public class InvoicePdfGenerator : IInvoicePdfGenerator
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    private static string Money(decimal v) => v.ToString("#,0", Vi) + " ₫";

    public byte[] Generate(InvoiceDocumentDto invoice) =>
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                // Lato ships with QuestPDF and covers Vietnamese diacritics.
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Lato"));

                page.Header().Column(col =>
                {
                    col.Item().Text(invoice.StoreName).FontSize(18).SemiBold();
                    col.Item().PaddingTop(8).Text("HÓA ĐƠN BÁN HÀNG").FontSize(14).Bold();
                    col.Item().Text($"Mã đơn: {invoice.Code}");
                    col.Item().Text($"Ngày: {invoice.OrderDateUtc.AddHours(7):dd/MM/yyyy HH:mm}");
                    col.Item().Text($"Khách hàng: {invoice.CustomerName}");
                    if (invoice.Status == "Cancelled")
                        col.Item().Text("ĐƠN ĐÃ HỦY").FontColor(Colors.Red.Medium).Bold();
                });

                page.Content().PaddingVertical(16).Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(28);
                            c.RelativeColumn(4);
                            c.RelativeColumn(1);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                        });

                        table.Header(h =>
                        {
                            h.Cell().BorderBottom(1).PaddingVertical(4).Text("#").SemiBold();
                            h.Cell().BorderBottom(1).PaddingVertical(4).Text("Sản phẩm").SemiBold();
                            // Numeric columns are right-aligned, like their values.
                            foreach (var title in new[] { "SL", "Đơn giá", "Thành tiền" })
                                h.Cell().BorderBottom(1).PaddingVertical(4).AlignRight().Text(title).SemiBold();
                        });

                        var i = 0;
                        foreach (var item in invoice.Items)
                        {
                            table.Cell().PaddingVertical(3).Text($"{++i}");
                            table.Cell().PaddingVertical(3).Text(item.ProductName);
                            table.Cell().PaddingVertical(3).AlignRight().Text($"{item.Quantity}");
                            table.Cell().PaddingVertical(3).AlignRight().Text(Money(item.UnitPrice));
                            table.Cell().PaddingVertical(3).AlignRight().Text(Money(item.LineTotal));
                        }
                    });

                    col.Item().PaddingTop(12).AlignRight().Column(totals =>
                    {
                        totals.Item().Text($"Tiền hàng: {Money(invoice.Subtotal)}");
                        totals.Item().Text($"Giảm giá: {Money(invoice.DiscountAmount)}");
                        totals.Item().Text($"Tổng thanh toán: {Money(invoice.TotalAmount)}").FontSize(13).Bold();
                    });
                });

                page.Footer().AlignCenter().Text("Cảm ơn quý khách!").Italic();
            });
        }).GeneratePdf();
}
