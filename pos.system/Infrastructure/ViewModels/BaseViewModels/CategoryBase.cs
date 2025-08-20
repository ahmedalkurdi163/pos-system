using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ViewModels.BaseViewModels
{
    public class CategoryBase
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public bool IsDeleted { get; set; }
    }
}
