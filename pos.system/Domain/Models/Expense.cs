namespace Domain.Models
{
    public class Expense
    {
        public Expense()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
            ExpenseDate = DateTime.Now;
        }

        public Guid Id { get; set; }
        public DateTime ExpenseDate { get; set; }
        public required string Description { get; set; }
        public decimal Amount { get; set; }
        public required string Category { get; set; }

        public bool IsDeleted { get; set; }

        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; } = null!;
    }

}