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
    public class TransactionWithDetails : TransactionBase
    {
        public SaleWithoutDetails? RelatedSale { get; set; }
        public AccountWithoutDetails Account { get; set; } = null!;
        public BranchWithoutDetails Branch { get; set; } = null!;
    }
}
