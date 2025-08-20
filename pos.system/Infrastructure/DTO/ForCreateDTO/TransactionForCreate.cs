using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForCreateDTO
{
    public class TransactionForCreate
    {
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public required string TransactionType { get; set; }
        public Guid AccountId { get; set; }
        public Guid? RelatedSaleId { get; set; }
        public Guid BranchId { get; set; }
    }
}
