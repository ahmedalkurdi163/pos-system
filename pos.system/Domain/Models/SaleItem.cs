namespace Domain.Models
{
    public class SaleItem
    {
        public SaleItem()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
        }
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public Guid SaleId { get; set; }
        public Sale Sale { get; set; } = null!;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }

}