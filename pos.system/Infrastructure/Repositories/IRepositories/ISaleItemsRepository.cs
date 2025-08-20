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
    public interface ISaleItemsRepository : IRepositoy<SaleItem>
    {

        Task<SaleItemWithoutDetails?> CreateAsync(SaleItemForCreate sale);
        Task<SaleItemWithoutDetails?> AddItemToSale(Guid? SaleId,Guid BranchId, string UserId, SaleItemForCreate sale);

        Task<SaleItemWithDetails?> GetByIdWithDetailsAsync(Guid id);
        Task<SaleItemWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id);
        Task<(List<SaleItem>, PaginationMetaData)> GetAll(int pageNumber, int pageSize/*, string keyword*/);

    }
}