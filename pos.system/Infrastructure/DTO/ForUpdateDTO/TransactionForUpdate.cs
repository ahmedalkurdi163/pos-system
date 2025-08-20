using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForUpdateDTO
{
    public class TransactionForUpdate
    {
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; }
        public Guid AccountId { get; set; }
        public Guid? RelatedSaleId { get; set; }
        public Guid BranchId { get; set; }
    }
}
