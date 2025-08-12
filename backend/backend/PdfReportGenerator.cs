using backend.DTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace backend
{
    public record PayrollPdfOptions(
    string CompanyName = "HEXABUCKS",
    string CompanyAddress = "H-5, Sipcot It Park, Post, Navalur, Siruseri, Tamil Nadu 603103",
    byte[]? Logo = null,
    CultureInfo? Culture = null     // e.g., new CultureInfo("en-IN")
);

    public class PdfReportGenerator
    {
        public static byte[] GeneratePayrollSummaryPdf(
            List<PayrollSummaryDto> data,
            int month,
            int year,
            PayrollPdfOptions? options = null)
        {
            options ??= new PayrollPdfOptions();
            var culture = options.Culture ?? new CultureInfo("en-IN");

            // Validate month/year defensively
            if (month < 1 || month > 12)
                throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");

            var period = new DateTime(year, month, 1).ToString("MMMM yyyy", culture);
            var generatedOn = DateTime.Now.ToString("dd-MMM-yyyy HH:mm", culture);

            // Totals
            var totalGross = data?.Sum(x => x?.GrossPay ?? 0m) ?? 0m;
            var totalPF = data?.Sum(x => x?.EmployeePF ?? 0m) ?? 0m;
            var totalTax = data?.Sum(x => x?.IncomeTax ?? 0m) ?? 0m;
            var totalNet = data?.Sum(x => x?.NetPay ?? 0m) ?? 0m;

            string Money(decimal v) => v.ToString("C2", culture); // culture-based currency

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(32);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    // Header: logo + company + title
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            if (options.Logo is not null && options.Logo.Length > 0)
                                row.ConstantItem(48).Image(options.Logo);

                            row.RelativeItem().Column(h =>
                            {
                                h.Item().Text(options.CompanyName).FontSize(30).SemiBold();
                                if (!string.IsNullOrWhiteSpace(options.CompanyAddress))
                                    h.Item().Text(options.CompanyAddress).FontSize(9).Light();
                            });
                        });

                        col.Item().PaddingTop(8).Text($"Payroll Summary — {period}")
                            .FontSize(13).Bold().Underline();
                    });

                    // Content
                    page.Content().Element(content =>
                    {
                        if (data == null || data.Count == 0)
                        {
                            content.PaddingVertical(24)
                                   .AlignCenter()
                                   .Text(t => t.Span("No payroll records found for this period.")
                                               .FontSize(12).Italic().FontColor(Colors.Grey.Medium));
                            return;
                        }

                        content.Table(table =>
                        {
                            // Columns
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(28);  // #
                                columns.RelativeColumn(2);   // Employee
                                columns.ConstantColumn(70);  // Gross
                                columns.ConstantColumn(70);  // PF
                                columns.ConstantColumn(70);  // Tax
                                columns.ConstantColumn(70);  // Net
                            });

                            // Header
                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).AlignCenter().Text("#");
                                header.Cell().Element(HeaderCell).Text("Employee");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Gross");
                                header.Cell().Element(HeaderCell).AlignRight().Text("PF");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Tax");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Net");
                            });

                            // Rows (zebra)
                            var rowIndex = 0;
                            foreach (var (item, idx) in data.Select((v, i) => (v, i + 1)))
                            {
                                bool zebra = rowIndex++ % 2 == 1;
                                var bg = zebra ? Colors.Grey.Lighten5 : Colors.White;

                                table.Cell().Element(c => BodyCell(c, bg)).AlignCenter().Text(idx.ToString());
                                table.Cell().Element(c => BodyCell(c, bg)).Text(item.EmployeeName);
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Money(item.GrossPay));
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Money(item.EmployeePF));
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Money(item.IncomeTax));
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Money(item.NetPay));
                            }

                            // Totals row
                            table.Cell().ColumnSpan(2).Element(FooterCell).Text("TOTALS").SemiBold();
                            table.Cell().Element(FooterCell).AlignRight().Text(Money(totalGross)).SemiBold();
                            table.Cell().Element(FooterCell).AlignRight().Text(Money(totalPF)).SemiBold();
                            table.Cell().Element(FooterCell).AlignRight().Text(Money(totalTax)).SemiBold();
                            table.Cell().Element(FooterCell).AlignRight().Text(Money(totalNet)).SemiBold();
                        });
                    });

                    // Footer with page numbers and timestamp
                    page.Footer().Row(row =>
                    {
                        // Left side text with styles INSIDE the Text lambda
                        row.RelativeItem().Text(t =>
                        {
                            t.Span($"Generated by {options.CompanyName} • {generatedOn}")
                             .FontSize(9)
                             .FontColor(Colors.Grey.Medium);
                        });

                        // Right side page numbers
                        row.ConstantItem(120).AlignRight().Text(t =>
                        {
                            t.Span("Page ").FontSize(9).FontColor(Colors.Grey.Medium);
                            t.CurrentPageNumber().FontSize(9).FontColor(Colors.Grey.Medium);
                            t.Span(" of ").FontSize(9).FontColor(Colors.Grey.Medium);
                            t.TotalPages().FontSize(9).FontColor(Colors.Grey.Medium);
                        });
                    });
                });
            })
            .GeneratePdf();

            // ---- local style helpers ----
            static IContainer HeaderCell(IContainer container) =>
                container.DefaultTextStyle(x => x.SemiBold())
                         .PaddingVertical(6)
                         .PaddingHorizontal(4)
                         .Background(Colors.Grey.Lighten3)
                         .BorderBottom(1)
                         .BorderColor(Colors.Grey.Medium);

            static IContainer BodyCell(IContainer container, string bg) =>
                container.Background(bg)
                         .PaddingVertical(5)
                         .PaddingHorizontal(4)
                         .BorderBottom(1)
                         .BorderColor(Colors.Grey.Lighten3);

            static IContainer FooterCell(IContainer container) =>
                container.PaddingVertical(6)
                         .PaddingHorizontal(4)
                         .Background(Colors.Grey.Lighten4)
                         .BorderTop(1)
                         .BorderColor(Colors.Grey.Medium);
        }

        
    }

}