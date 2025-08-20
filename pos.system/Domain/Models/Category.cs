using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Category
    {
        public Category()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
        }
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

}
