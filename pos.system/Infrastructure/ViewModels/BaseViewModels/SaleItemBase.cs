using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.BaseViewModels
{
    public class SaleItemBase
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public Guid SaleId { get; set; }
        public Sale Sale { get; set; } = null!;
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }
}
