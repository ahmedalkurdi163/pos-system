using AutoMapper;
using Domain.Models;
using Infrastructure.DbContexts;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.ViewModels.ModelsWithDetails;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Infrastructure.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Repositories.IRepositories;
using Microsoft.AspNetCore.Http;
using Azure.Core;
using Infrastructure.Services;

namespace Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GenericRepository<Product>> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProductRepository(AppDbContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, ILogger<GenericRepository<Product>> logger) : base(context, mapper, logger)
        {
            this._context = context;
            this._mapper = mapper;
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<ProductWithoutDetails?> CreateAsync(ProductForCreate product)
        {
            if (product == null)
            {
                return null;
            }
            var httpContext = _httpContextAccessor.HttpContext;
            var picture = await FileUpload.Upload(product.ProductImage);
            picture = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/uploads/{picture}";


            var newProduct = _mapper.Map<Product>(product);
            newProduct.ProductImage = picture;

            _context.Products.Add(newProduct);
            await SaveChangesAsync();

            var resulte = _mapper.Map<ProductWithoutDetails>(newProduct);
            return resulte;
        }
        public async Task<List<Product>> GetAllWithDetailsAsync()
        {
            return await _context.Products
                .Where(p => !p.IsDeleted)
                .Include(p => p.Branch)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<(List<Product>, PaginationMetaData)> GetAll(int pageNumber, int pageSize)
        {
            var query = _context.Products as IQueryable<Product>;
            query = query.Where(e => !e.IsDeleted);

            var totalCount = await query.CountAsync();

            var paginationData = new PaginationMetaData(totalCount, pageSize, pageNumber);

            var items = await query
                         .Skip(pageSize * (pageNumber - 1))
                         .Take(pageSize)
                         .ToListAsync();
            //var pookings = mapper.Map<List<ProductWithoutDetails>>(items);
            return (items, paginationData);

        }

        public async Task<ProductWithDetails?> GetByIdWithDetailsAsync(Guid id)
        {
            var product = await GetEntityByCondition(b => b.Id.Equals(id));
            if (product is null)
            {
                // log here
                return null;
            }
            var productWithDetails = _mapper.Map<ProductWithDetails>(product);
            if (productWithDetails is null)
            {
                // log here
                return null;
            }
            return productWithDetails;
        }

        public async Task<ProductWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id)
        {
            var product = await GetEntityByCondition(b => b.Id.Equals(id));
            if (product is null)
            {
                // log here
                return null;
            }
            var productWithOutDetails = _mapper.Map<ProductWithoutDetails>(product);
            if (productWithOutDetails is null)
            {
                // log here
                return null;
            }
            return productWithOutDetails;
        }

    }
}
