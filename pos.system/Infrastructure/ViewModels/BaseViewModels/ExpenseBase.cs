using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.BaseViewModels
{
    public class ExpenseBase
    {
        public Guid Id { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.Now;
        public required string Description { get; set; }
        public decimal Amount { get; set; }
        public required string Category { get; set; }

        public Guid AccountId { get; set; }
        public Guid BranchId { get; set; }
    }
}
