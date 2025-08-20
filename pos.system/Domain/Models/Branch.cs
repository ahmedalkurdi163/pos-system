using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Branch
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public bool IsDeleted { get; set; }
        public required string Address { get; set; }
        public required string Phone { get; set; }
        public required string ManagerName { get; set; }
        public string? BranchImage { get; set; }

        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public ICollection<Income> Incomes { get; set; } = new List<Income>();
    }

}
