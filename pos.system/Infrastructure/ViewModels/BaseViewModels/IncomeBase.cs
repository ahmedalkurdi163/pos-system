using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.BaseViewModels
{
    public class IncomeBase
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime IncomeDate { get; set; } = DateTime.Now;
        public required string Description { get; set; }
        public decimal Amount { get; set; }
        public required string Source { get; set; }

        public Guid AccountId { get; set; }
        public Guid BranchId { get; set; }

    }
}
