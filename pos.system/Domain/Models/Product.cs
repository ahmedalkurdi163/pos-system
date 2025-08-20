using Microsoft.AspNetCore.Http;

namespace Domain.Models
{
    public class Product
    {
        public Product()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
        }
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public bool IsDeleted { get; set; }
        public required string Barcode { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public required string Description { get; set; }
        public string? ProductImage {  get; set; }
        public int StockQuantity { get; set; }

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }


}