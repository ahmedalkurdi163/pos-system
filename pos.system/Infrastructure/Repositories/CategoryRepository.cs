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
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GenericRepository<Category>> _logger;

        public CategoryRepository(AppDbContext context, IMapper mapper, ILogger<GenericRepository<Category>> logger) : base(context, mapper, logger)
        {
            this._context = context;
            this._mapper = mapper;
            this._logger = logger;
        }

        public async Task<CategoryWithoutDetails?> CreateAsync(CategoryForCreate category)
        {
            if (category == null)
            {
                return null;
            }
            var newCategory = _mapper.Map<Category>(category);

            _context.Categories.Add(newCategory);
            await SaveChangesAsync();

            var resulte = _mapper.Map<CategoryWithoutDetails>(newCategory);
            return resulte;
        }

        public async Task<(List<Category>, PaginationMetaData)> GetAll(int pageNumber, int pageSize)
        {
            var query = _context.Categories as IQueryable<Category>;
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

        public async Task<CategoryWithDetails?> GetByIdWithDetailsAsync(Guid id)
        {
            var category = await GetEntityByCondition(b => b.Id.Equals(id), query => query.Include(b => b.Products));
            if (category is null)
            {
                // log here
                return null;
            }
            var categoryWithDetails = _mapper.Map<CategoryWithDetails>(category);
            if (categoryWithDetails is null)
            {
                // log here
                return null;
            }
            return categoryWithDetails;
        }

        public async Task<CategoryWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id)
        {
            var category = await GetEntityByCondition(b => b.Id.Equals(id));
            if (category is null)
            {
                // log here
                return null;
            }
            var categoryWithOutDetails = _mapper.Map<CategoryWithoutDetails>(category);
            if (categoryWithOutDetails is null)
            {
                // log here
                return null;
            }
            return categoryWithOutDetails;
        }
    }
}
