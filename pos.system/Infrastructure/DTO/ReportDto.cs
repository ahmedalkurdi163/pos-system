using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO
{
    public class ReportDto
    {
        public decimal TotalSales { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal TotalIncome { get; set; }
        public int InvoiceCount { get; set; }
        public decimal NetProfit => (TotalSales + TotalIncome - TotalExpenses);
    }

}
