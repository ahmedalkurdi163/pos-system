using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.BaseViewModels
{
    public class AccountBase
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; } // Cash, Bank, Expense, etc.

        public Guid BranchId { get; set; }
        public decimal Balance { get; set; }
        public string Currency { get; set; }
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}
