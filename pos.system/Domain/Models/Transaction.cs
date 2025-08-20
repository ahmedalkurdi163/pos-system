using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Transaction
    {
        public Transaction()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
        }
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }

        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public Guid? RelatedSaleId { get; set; }
        public Sale? RelatedSale { get; set; }

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; } = null!;
    }
    public enum TransactionType
    {
        Income,
        Expense,
        SalePayment,
        Refund,
        Transfer
    }


}
