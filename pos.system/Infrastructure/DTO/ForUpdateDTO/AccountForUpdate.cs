using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForUpdateDTO
{
    public class AccountForUpdate
    {
        public string? Name { get; set; }
        public string? Type { get; set; } // Cash, Bank, Expense, etc.
        public decimal Balance { get; set; }
        public string? Currency { get; set; } = "USD";
        public string? Description { get; set; }

        //public DateTime CreatedAt { get; set; }
        //public DateTime UpdatedAt { get; set; }

        public Guid BranchId { get; set; }
        //public Branch Branch { get; set; } = null!;
    }
}
