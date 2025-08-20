using Domain.Entities;

namespace Domain.Models
{
    public class Sale
    {
        public Sale()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
        }
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = null!;

        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    }

}