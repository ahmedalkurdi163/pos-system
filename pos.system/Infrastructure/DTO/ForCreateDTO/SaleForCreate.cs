using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForCreateDTO
{
    public class SaleForCreate
    {
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = null!;
        public string UserId { get; set; }
        public Guid BranchId { get; set; }
        
    }
}
