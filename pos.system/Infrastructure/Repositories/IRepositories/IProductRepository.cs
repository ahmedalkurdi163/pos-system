using Domain.Models;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.ViewModels.ModelsWithDetails;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Infrastructure.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.IRepositories
{
    public interface IProductRepository : IRepositoy<Product>
    {
        Task<ProductWithoutDetails?> CreateAsync(ProductForCreate product);
        Task<List<Product>> GetAllWithDetailsAsync();
        Task<ProductWithDetails?> GetByIdWithDetailsAsync(Guid id);
        Task<ProductWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id);
        Task<(List<Product>, PaginationMetaData)> GetAll(int pageNumber, int pageSize/*, string keyword*/);
    }
}
