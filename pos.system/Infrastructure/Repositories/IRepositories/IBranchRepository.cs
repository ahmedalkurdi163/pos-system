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
    public interface IBranchRepository : IRepositoy<Branch>
    {

        Task<BranchWithoutDetails?> CreateAsync(BranchForCreate category);
        Task<BranchWithDetails?> GetByIdWithDetailsAsync(Guid id);
        Task<BranchWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id);
        Task<(List<Branch>, PaginationMetaData)> GetAll(int pageNumber, int pageSize/*, string keyword*/);
    }
}
