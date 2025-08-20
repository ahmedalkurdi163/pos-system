using Domain.Entities;
using Domain.Models;
using Infrastructure.ViewModels.BaseViewModels;
using Infrastructure.ViewModels.ModelWithOutDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.ModelsWithDetails
{
    public class BranchWithDetails : BranchBase
    {
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public ICollection<ProductWithoutDetails> Products { get; set; } = new List<ProductWithoutDetails>();
        public ICollection<SaleWithoutDetails> Sales { get; set; } = new List<SaleWithoutDetails>();
        public ICollection<AccountWithoutDetails> Accounts { get; set; } = new List<AccountWithoutDetails>();
        public ICollection<ExpenseWithoutDetails> Expenses { get; set; } = new List<ExpenseWithoutDetails>();
        public ICollection<IncomeWithoutDetails> Incomes { get; set; } = new List<IncomeWithoutDetails>();
    }
}
