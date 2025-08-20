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
    public class ProductWithDetails : ProductBase
    {
        public CategoryWithoutDetails Category { get; set; } 
        public BranchWithoutDetails Branch { get; set; } 
    }
}
