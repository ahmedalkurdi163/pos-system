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
    public class SaleRepository : GenericRepository<Sale>, ISaleRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GenericRepository<Sale>> _logger;

        public SaleRepository(AppDbContext context, IMapper mapper, ILogger<GenericRepository<Sale>> logger) : base(context, mapper, logger)
        {
            this._context = context;
            this._mapper = mapper;
            this._logger = logger;
        }

        public async Task<SaleWithoutDetails?> AddItemToSaleAsync(Guid SaleId, SaleItemForCreate saleItemforCreate)
        {
            var sale = await _context.Sales.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == SaleId);
            if (sale == null)
            {
                return null;
            }
            var saleItem = _mapper.Map<SaleItem>(saleItemforCreate);
            sale.Items.Add(saleItem);
            //---
            var product = await _context.Products.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == saleItem.ProductId);
            if (product == null)
                return null;
            if(product.StockQuantity < saleItem.Quantity)
            {
                return null;
            }
            product.StockQuantity -= saleItem.Quantity;
            
            _context.Products.Update(product);

            await _context.SaveChangesAsync();
            //---

            _context.Sales.Update(sale);    

            await _context.SaveChangesAsync();
            
            var saleShow = _mapper.Map<SaleWithoutDetails>(sale);

            return saleShow;

        }

        public async Task<SaleWithoutDetails?> CreateAsync(SaleForCreate sale)
        {
            if (sale == null)
            {
                return null;
            }
            var newSale = _mapper.Map<Sale>(sale);

            _context.Sales.Add(newSale);
            await SaveChangesAsync();

            var resulte = _mapper.Map<SaleWithoutDetails>(newSale);
            return resulte;
        }

        public async Task<(List<Sale>, PaginationMetaData)> GetAll(int pageNumber, int pageSize)
        {
            var query = _context.Sales as IQueryable<Sale>;
            query = query.Where(e => !e.IsDeleted);

            var totalCount = await query.CountAsync();

            var paginationData = new PaginationMetaData(totalCount, pageSize, pageNumber);

            var items = await query
                         .Skip(pageSize * (pageNumber - 1))
                         .Take(pageSize)
                         .ToListAsync();

            return (items, paginationData);
        }

        public async Task<SaleWithDetails?> GetByIdWithDetailsAsync(Guid id)
        {
            var sale = await GetEntityByCondition(b => b.Id.Equals(id), query => query.Include(b => b.Items));
            if (sale is null)
            {
                // log here
                return null;
            }
            var saleWithDetails = _mapper.Map<SaleWithDetails>(sale);
            if (saleWithDetails is null)
            {
                // log here
                return null;
            }
            return saleWithDetails;
        }

        public async Task<SaleWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id)
        {
            var saley = await GetEntityByCondition(b => b.Id.Equals(id));
            if (saley is null)
            {
                // log here
                return null;
            }
            var saleyWithOutDetails = _mapper.Map<SaleWithoutDetails>(saley);
            if (saleyWithOutDetails is null)
            {
                // log here
                return null;
            }
            return saleyWithOutDetails;
        }
    }
}
