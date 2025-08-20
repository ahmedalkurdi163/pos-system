namespace Domain.Models
{
    public class Income
    {
        public Income()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
            IncomeDate = DateTime.Now;
        }

        public Guid Id { get; set; }
        public DateTime IncomeDate { get; set; }
        public required string Description { get; set; }
        public decimal Amount { get; set; }
        public required string Source { get; set; }

        public bool IsDeleted { get; set; }

        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; } = null!;
    }

}