using Infrastructure.ViewModels.BaseViewModels;
using Infrastructure.ViewModels.ModelWithOutDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.ModelsWithDetails
{
    public class CategoryWithDetails : CategoryBase
    {
         public ICollection<ProductWithoutDetails> Products { get; set; } = new List<ProductWithoutDetails>();
    }
}
