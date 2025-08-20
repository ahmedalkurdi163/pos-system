using Domain.Entities;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.BaseViewModels
{
    public class SaleBase
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = null!;

        public string UserId { get; set; }
        public Guid BranchId { get; set; }

    }
}
