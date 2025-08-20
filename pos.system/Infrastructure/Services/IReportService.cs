using Domain.Models;
using Infrastructure.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public interface IReportService
    {
        Task<ReportDto> GetDailyReportAsync(DateTime date);
        Task<ReportDto> GetMonthlyReportAsync(int year, int month);
        Task<ReportDto> GetYearlyReportAsync(int year);
        byte[] GenerateExcelReport(ReportDto report);
        byte[] GenerateExpensesReport(List<Expense> expenses);
        byte[] GenerateProductReport(List<Product> products);
        //Task SendReportByEmailAsync(byte[] excelFile, string email, string subject);
    }

}
