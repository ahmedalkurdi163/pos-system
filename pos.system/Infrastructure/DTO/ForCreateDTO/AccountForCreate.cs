using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForCreateDTO
{
    public class AccountForCreate
    {
        public required string Name { get; set; }
        public required string Type { get; set; } // Cash, Bank, Expense, etc.
        public decimal Balance { get; set; }
        public string Currency { get; set; } = "USD";
        public string? Description { get; set; }

        //public DateTime CreatedAt { get; set; }
        //public DateTime UpdatedAt { get; set; }

        public Guid BranchId { get; set; }
        //public Branch Branch { get; set; } = null!;

    }
}
