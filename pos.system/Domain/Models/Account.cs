
namespace Domain.Models
{
    public class Account
    {
        public Account()
        {
            IsDeleted = false;
            Balance = 0;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; } // Cash, Bank, Expense, etc.
        public decimal Balance { get; set; }
        public string Currency { get; set; } = "USD";
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }


}