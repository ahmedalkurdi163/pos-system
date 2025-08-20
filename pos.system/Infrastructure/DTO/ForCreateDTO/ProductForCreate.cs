using Domain.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DTO.ForCreateDTO
{
    public class ProductForCreate
    {
        public required string Name { get; set; }
        public required string Barcode { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public IFormFile ProductImage { get; set; }
        public required string Description { get; set; }
        public Guid BranchId { get; set; }
        public Guid CategoryId { get; set; }
    }
}
