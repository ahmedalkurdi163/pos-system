using Infrastructure.ViewModels.BaseViewModels;
using Infrastructure.ViewModels.ModelWithOutDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.ModelsWithDetails
{
    public  class AccountWithDetails : AccountBase
    {
        public ICollection<TransactionWithoutDetails> Transactions { get; set; } = new List<TransactionWithoutDetails>();
    }
}
