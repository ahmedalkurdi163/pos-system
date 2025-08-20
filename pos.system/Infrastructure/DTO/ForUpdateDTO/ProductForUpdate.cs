using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForUpdateDTO
{
    public class ProductForUpdate
    {
        public string Name { get; set; }
        public string Barcode { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public IFormFile? ProductImage { get; set; }
        public  string? Description { get; set; }
        public Guid BranchId { get; set; }
        public Guid CategoryId { get; set; }
    }
}
