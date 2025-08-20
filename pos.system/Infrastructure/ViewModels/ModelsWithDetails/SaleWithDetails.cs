using Domain.Entities;
using Domain.Models;
using Infrastructure.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.ModelsWithDetails
{
    public class SaleWithDetails : SaleBase
    {
        public Branch Branch { get; set; }
        public ApplicationUser User { get; set; }
        public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    }
}
