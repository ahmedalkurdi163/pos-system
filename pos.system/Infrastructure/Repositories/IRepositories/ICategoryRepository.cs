using Domain.Models;
using Infrastructure.ViewModels.ModelsWithDetails;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Infrastructure.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.DTO.ForCreateDTO;

namespace Infrastructure.Repositories.IRepositories
{
    public interface ICategoryRepository : IRepositoy<Category>
    {

        Task<CategoryWithoutDetails?> CreateAsync(CategoryForCreate category);
        Task<CategoryWithDetails?> GetByIdWithDetailsAsync(Guid id);
        Task<CategoryWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id);
        Task<(List<Category>, PaginationMetaData)> GetAll(int pageNumber, int pageSize/*, string keyword*/);

    }
}
