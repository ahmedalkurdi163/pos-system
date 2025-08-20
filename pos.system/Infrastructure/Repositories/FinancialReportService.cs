using Domain.Models;
using Infrastructure.DTO;
using Infrastructure.Repositories.IRepositories;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class FinancialReportService : IFinancialReportService
    {
        private readonly ITransactionRepository _transactionRepository;

        public FinancialReportService(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<FinancialReportDto> GetDailyReportAsync(DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1).AddTicks(-1);
            return await GenerateReportAsync(start, end);
        }

        public async Task<FinancialReportDto> GetMonthlyReportAsync(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddTicks(-1);
            return await GenerateReportAsync(start, end);
        }

        public async Task<FinancialReportDto> GetYearlyReportAsync(int year)
        {
            var start = new DateTime(year, 1, 1);
            var end = start.AddYears(1).AddTicks(-1);
            return await GenerateReportAsync(start, end);
        }

        private async Task<FinancialReportDto> GenerateReportAsync(DateTime start, DateTime end)
        {
            var transactions = await _transactionRepository
                .GetAllAsync(t => t.TransactionDate >= start && t.TransactionDate <= end);

            var report = new FinancialReportDto
            {
                StartDate = start,
                EndDate = end,
                TotalIncome = transactions.Where(t => t.TransactionType == TransactionType.Income).Sum(t => t.Amount),
                TotalExpense = transactions.Where(t => t.TransactionType == TransactionType.Expense).Sum(t => t.Amount),
                TotalSales = transactions.Where(t => t.TransactionType == TransactionType.SalePayment).Sum(t => t.Amount),
                TotalRefunds = transactions.Where(t => t.TransactionType == TransactionType.Refund).Sum(t => t.Amount),
                Transactions = transactions.Select(t => new TransactionDto
                {
                    TransactionDate = t.TransactionDate,
                    Description = t.Description,
                    Amount = t.Amount,
                    TransactionType = t.TransactionType.ToString()
                }).ToList()
            };

            return report;
        }

        public byte[] ExportReportToExcel(FinancialReportDto report)
        {
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var ws = workbook.Worksheets.Add("Financial Report");

            // العناوين
            ws.Cell(1, 1).Value = "Financial Report";
            ws.Cell(2, 1).Value = $"From: {report.StartDate:yyyy-MM-dd}";
            ws.Cell(3, 1).Value = $"To: {report.EndDate:yyyy-MM-dd}";

            // الملخص
            ws.Cell(5, 1).Value = "Total Income";
            ws.Cell(5, 2).Value = report.TotalIncome;

            ws.Cell(6, 1).Value = "Total Expense";
            ws.Cell(6, 2).Value = report.TotalExpense;

            ws.Cell(7, 1).Value = "Total Sales";
            ws.Cell(7, 2).Value = report.TotalSales;

            ws.Cell(8, 1).Value = "Total Refunds";
            ws.Cell(8, 2).Value = report.TotalRefunds;

            ws.Cell(9, 1).Value = "Net Profit";
            ws.Cell(9, 2).Value = report.NetProfit;

            // جدول المعاملات
            ws.Cell(11, 1).Value = "Date";
            ws.Cell(11, 2).Value = "Description";
            ws.Cell(11, 3).Value = "Type";
            ws.Cell(11, 4).Value = "Amount";

            int row = 12;
            foreach (var t in report.Transactions)
            {
                ws.Cell(row, 1).Value = t.TransactionDate;
                ws.Cell(row, 2).Value = t.Description;
                ws.Cell(row, 3).Value = t.TransactionType;
                ws.Cell(row, 4).Value = t.Amount;
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }


        public byte[] ExportReportToPdf(FinancialReportDto report)
        {
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
                    page.Header().Text($"Financial Report ({report.StartDate:yyyy-MM-dd} - {report.EndDate:yyyy-MM-dd})")
                        .FontSize(20).Bold().AlignCenter();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Total Income: {report.TotalIncome:C}");
                        col.Item().Text($"Total Expense: {report.TotalExpense:C}");
                        col.Item().Text($"Total Sales: {report.TotalSales:C}");
                        col.Item().Text($"Total Refunds: {report.TotalRefunds:C}");
                        col.Item().Text($"Net Profit: {report.NetProfit:C}").Bold();

                        col.Item().LineHorizontal(1);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.ConstantColumn(100);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Date").Bold();
                                header.Cell().Text("Description").Bold();
                                header.Cell().Text("Type").Bold();
                                header.Cell().Text("Amount").Bold();
                            });

                            foreach (var t in report.Transactions)
                            {
                                table.Cell().Text(t.TransactionDate.ToString("yyyy-MM-dd"));
                                table.Cell().Text(t.Description);
                                table.Cell().Text(t.TransactionType);
                                table.Cell().Text($"{t.Amount:C}");
                            }
                        });
                    });
                });
            });

            return document.GeneratePdf();
        }

    }

}
