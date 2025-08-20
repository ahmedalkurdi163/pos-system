using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.ViewModels.ModelsWithDetails;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Infrastructure.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Infrastructure.Repositories.IRepositories
{
    public interface ISaleRepository : IRepositoy<Sale>
    {

        Task<SaleWithoutDetails?> CreateAsync(SaleForCreate sale);
        Task<SaleWithoutDetails?> AddItemToSaleAsync(Guid SaleId, SaleItemForCreate saleItem);

        Task<SaleWithDetails?> GetByIdWithDetailsAsync(Guid id);
        Task<SaleWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id);
        Task<(List<Sale>, PaginationMetaData)> GetAll(int pageNumber, int pageSize/*, string keyword*/);

    }
}
