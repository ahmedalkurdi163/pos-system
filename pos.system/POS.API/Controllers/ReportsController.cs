using Infrastructure.DTO;
using Infrastructure.Repositories.IRepositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace POS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly IProductRepository _productRepository;

        public ReportsController(IReportService reportService, IProductRepository productRepository)
        {
            _reportService = reportService;
            this._productRepository = productRepository;
        }

        [HttpGet("daily")]
        public async Task<ActionResult<ReportDto>> GetDailyReport(DateTime date)
            => Ok(await _reportService.GetDailyReportAsync(date));

        [HttpGet("monthly")]
        public async Task<ActionResult<ReportDto>> GetMonthlyReport(int year, int month)
            => Ok(await _reportService.GetMonthlyReportAsync(year, month));

        [HttpGet("yearly")]
        public async Task<ActionResult<ReportDto>> GetYearlyReport(int year)
            => Ok(await _reportService.GetYearlyReportAsync(year));

        //[HttpGet("export-expenses")]
        //public async Task<IActionResult> ExportExpenses()
        //{
        //    var expenses = await _expenseRepository.GetAllAsync(); // افترض وجود هذه الدالة

        //    var fileContent = _reportService.GenerateExpensesReport(expenses);

        //    return File(fileContent,
        //                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //                "ExpensesReport.xlsx");
        //}

        [HttpGet("export-products")]
        public async Task<IActionResult> ExportProducts()
        {
            var products = await _productRepository.GetAllWithDetailsAsync();

            var reportBytes = _reportService.GenerateProductReport(products);

            return File(reportBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ProductsReport.xlsx");
        }

    }


}
