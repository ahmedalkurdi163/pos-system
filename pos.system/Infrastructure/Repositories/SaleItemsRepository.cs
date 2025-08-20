using AutoMapper;
using Domain.Models;
using Infrastructure.DbContexts;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.Repositories.IRepositories;
using Infrastructure.ViewModels;
using Infrastructure.ViewModels.ModelsWithDetails;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class SaleItemsRepository : GenericRepository<SaleItem>, ISaleItemsRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GenericRepository<SaleItem>> _logger;

        public SaleItemsRepository(AppDbContext context, IMapper mapper, ILogger<GenericRepository<SaleItem>> logger) : base(context, mapper, logger)
        {
            this._context = context;
            this._mapper = mapper;
            this._logger = logger;
        }

        public async Task<SaleItemWithoutDetails?> AddItemToSale(Guid? SaleId, Guid BranchId,string UserId, SaleItemForCreate saleItemDto)
        {
            Sale? sale = null;

            // إذا تم تمرير SaleId، حاول الحصول على الفاتورة
            if (SaleId.HasValue && SaleId.Value != Guid.Empty)
            {
                sale = await _context.Sales
                    .FirstOrDefaultAsync(s => s.Id == SaleId.Value && !s.IsDeleted);
            }

            // إذا لم توجد الفاتورة، أنشئ واحدة جديدة
            if (sale == null)
            {
                sale = new Sale
                {
                    Id = Guid.NewGuid(),
                    BranchId = BranchId,
                    TotalAmount = 0, // سيُحسب لاحقًا
                    IsDeleted = false,
                    PaymentMethod = "NA",
                    UserId = UserId,
                    

                };

                _context.Sales.Add(sale);
                await _context.SaveChangesAsync(); // ضروري عشان نحصل الـ Sale.Id
            }
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == saleItemDto.ProductId);
            if (product == null)
            {
                return null;
            }
            if (product.StockQuantity < saleItemDto.Quantity)
            {
                return null;
            }
            product.StockQuantity -= saleItemDto.Quantity;

            // إنشاء البند الجديد
            var saleItem = new SaleItem
            {
                Id = Guid.NewGuid(),
                SaleId = sale.Id,
                ProductId = saleItemDto.ProductId,
                Quantity = saleItemDto.Quantity,
                Price = product.Price,
                Total = product.Price * saleItemDto.Quantity
            };
            _context.Products.Update(product);
            _context.SaleItems.Add(saleItem);

            // تحديث إجمالي الفاتورة
            sale.TotalAmount += saleItem.Total;

            await _context.SaveChangesAsync();

            return new SaleItemWithoutDetails
            {
                Id = saleItem.Id,
                ProductId = saleItem.ProductId,
                Quantity = saleItem.Quantity,
                Price = saleItem.Price
            };
        }


        public Task<SaleItemWithoutDetails?> CreateAsync(SaleItemForCreate sale)
        {
            throw new NotImplementedException();
        }

        public async Task<(List<SaleItem>, PaginationMetaData)> GetAll(int pageNumber, int pageSize)
        {
            var query = _context.SaleItems as IQueryable<SaleItem>;
            query = query.Where(e => !e.IsDeleted);

            var totalCount = await query.CountAsync();

            var paginationData = new PaginationMetaData(totalCount, pageSize, pageNumber);

            var items = await query
                         .Skip(pageSize * (pageNumber - 1))
                         .Take(pageSize)
                         .ToListAsync();
            //var pookings = mapper.Map<List<CategoryWithoutDetails>>(items);
            return (items, paginationData);
        }

        public async Task<SaleItemWithDetails?> GetByIdWithDetailsAsync(Guid id)
        {
            var saleItem = await GetEntityByCondition(b => b.Id.Equals(id), query => query.Include(b => b.Product));
            if (saleItem is null)
            {
                // log here
                return null;
            }
            var saleItemWithDetails = _mapper.Map<SaleItemWithDetails>(saleItem);
            if (saleItemWithDetails is null)
            {
                // log here
                return null;
            }
            return saleItemWithDetails;
        }

        public async Task<SaleItemWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id)
        {
            var saleItem = await GetEntityByCondition(b => b.Id.Equals(id));
            if (saleItem is null)
            {
                // log here
                return null;
            }
            var saleItemWithOutDetails = _mapper.Map<SaleItemWithoutDetails>(saleItem);
            if (saleItemWithOutDetails is null)
            {
                // log here
                return null;
            }
            return saleItemWithOutDetails;
        }
    }
}
