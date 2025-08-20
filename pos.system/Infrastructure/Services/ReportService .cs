using ClosedXML.Excel;
using Domain.Models;
using Infrastructure.DbContexts;
using Infrastructure.DTO;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public byte[] GenerateExcelReport(ReportDto report)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Report");

            worksheet.Cell("A1").Value = "Report Summary";
            worksheet.Cell("A3").Value = "Total Sales";
            worksheet.Cell("B3").Value = report.TotalSales;

            worksheet.Cell("A4").Value = "Total Income";
            worksheet.Cell("B4").Value = report.TotalIncome;

            worksheet.Cell("A5").Value = "Total Expenses";
            worksheet.Cell("B5").Value = report.TotalExpenses;

            worksheet.Cell("A6").Value = "Invoice Count";
            worksheet.Cell("B6").Value = report.InvoiceCount;

            worksheet.Cell("A7").Value = "Net Profit";
            worksheet.Cell("B7").Value = report.NetProfit;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }


        public async Task<ReportDto> GetDailyReportAsync(DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            return await GenerateReportAsync(start, end);
        }

        public async Task<ReportDto> GetMonthlyReportAsync(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);
            return await GenerateReportAsync(start, end);
        }

        public async Task<ReportDto> GetYearlyReportAsync(int year)
        {
            var start = new DateTime(year, 1, 1);
            var end = start.AddYears(1);
            return await GenerateReportAsync(start, end);
        }
        public byte[] GenerateProductReport(List<Product> products)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Product Report");

            // رؤوس الأعمدة
            worksheet.Cell(1, 1).Value = "Name";
            worksheet.Cell(1, 2).Value = "Barcode";
            worksheet.Cell(1, 3).Value = "Price";
            worksheet.Cell(1, 4).Value = "Cost";
            worksheet.Cell(1, 5).Value = "Description";
            worksheet.Cell(1, 6).Value = "Stock Quantity";
            worksheet.Cell(1, 7).Value = "Branch";
            worksheet.Cell(1, 8).Value = "Category";

            int row = 2;
            foreach (var product in products)
            {
                worksheet.Cell(row, 1).Value = product.Name;
                worksheet.Cell(row, 2).Value = product.Barcode;
                worksheet.Cell(row, 3).Value = product.Price;
                worksheet.Cell(row, 4).Value = product.Cost;
                worksheet.Cell(row, 5).Value = product.Description;
                worksheet.Cell(row, 6).Value = product.StockQuantity;
                worksheet.Cell(row, 7).Value = product.Branch?.Name ?? "N/A";
                worksheet.Cell(row, 8).Value = product.Category?.Name ?? "N/A";
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateExpensesReport(List<Expense> expenses)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Expenses Report");

            // رؤوس الأعمدة
            worksheet.Cell(1, 1).Value = "Date";
            worksheet.Cell(1, 2).Value = "Description";
            worksheet.Cell(1, 3).Value = "Amount";
            worksheet.Cell(1, 4).Value = "Category";
            worksheet.Cell(1, 5).Value = "Branch";
            worksheet.Cell(1, 6).Value = "Account";

            int row = 2;
            foreach (var expense in expenses)
            {
                worksheet.Cell(row, 1).Value = expense.ExpenseDate.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 2).Value = expense.Description;
                worksheet.Cell(row, 3).Value = expense.Amount;
                worksheet.Cell(row, 4).Value = expense.Category;
                worksheet.Cell(row, 5).Value = expense.Branch?.Name ?? "";
                worksheet.Cell(row, 6).Value = expense.Account?.Name ?? "";
                row++;
            }

            worksheet.Columns().AdjustToContents(); // لتعديل حجم الأعمدة تلقائيًا

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray(); // يمكنك إرجاع هذه البيانات كملف من خلال API
        }


        /*        public async Task SendReportByEmailAsync(byte[] excelFile, string email, string subject)
                {
                    var message = new MimeMessage();
                    message.From.Add(MailboxAddress.Parse("alkaysaradam@gmail.com"));
                    message.To.Add(MailboxAddress.Parse(email));
                    message.Subject = subject;

                    var builder = new BodyBuilder
                    {
                        TextBody = "الرجاء مراجعة التقرير المرفق."
                    };

                    builder.Attachments.Add("report.xlsx", excelFile, ContentType.Parse("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));
                    message.Body = builder.ToMessageBody();

                    using var client = new SmtpClient();
                    await client.ConnectAsync("smtp.yourprovider.com", 587, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync("your@email.com", "your_password");
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
        */

        private async Task<ReportDto> GenerateReportAsync(DateTime from, DateTime to)
        {
            var sales = await _context.Sales
                .Where(s => s.SaleDate >= from && s.SaleDate < to)
                .SumAsync(s => s.TotalAmount);

            var expenses = await _context.Expenses
                .Where(e => e.ExpenseDate >= from && e.ExpenseDate < to)
                .SumAsync(e => e.Amount);

            var income = await _context.Incomes
                .Where(i => i.IncomeDate >= from && i.IncomeDate < to)
                .SumAsync(i => i.Amount);

            var invoices = await _context.Sales
                .Where(s => s.SaleDate >= from && s.SaleDate < to)
                .CountAsync();

            return new ReportDto
            {
                TotalSales = sales,
                TotalExpenses = expenses,
                TotalIncome = income,
                InvoiceCount = invoices
            };
        }
    }

}
