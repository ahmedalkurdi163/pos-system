using Infrastructure.Repositories;
using Infrastructure.Repositories.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace POS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IFinancialReportService _financialReportService;

        public TestController(IFinancialReportService financialReportService)
        {
            this._financialReportService = financialReportService;
        }
        [HttpGet("monthly-report/excel")]
        public async Task<IActionResult> GetMonthlyExcel(int year, int month)
        {
            var report = await _financialReportService.GetMonthlyReportAsync(year, month);
            var file = _financialReportService.ExportReportToExcel(report);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MonthlyReport.xlsx");
        }

        [HttpGet("monthly-report/pdf")]
        public async Task<IActionResult> GetMonthlyPdf(int year, int month)
        {
            var report = await _financialReportService.GetMonthlyReportAsync(year, month);
            var file = _financialReportService.ExportReportToPdf(report);
            return File(file, "application/pdf", "MonthlyReport.pdf");
        }

        [HttpGet]
        public ActionResult Get()
        {
            return Ok();
        }
    }
}
