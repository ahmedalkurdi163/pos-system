using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForUpdateDTO
{
    public class IncomeForUpdate
    {
        public DateTime IncomeDate { get; set; } = DateTime.Now;
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; }

        public Guid AccountId { get; set; }
        public Guid BranchId { get; set; }
    }
}
