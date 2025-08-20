using AutoMapper;
using Infrastructure.DbContexts;
using Infrastructure.Repositories.IRepositories;
using Infrastructure.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T> : IRepositoy<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly IMapper mapper;
        private readonly ILogger<GenericRepository<T>> logger;

        public GenericRepository(AppDbContext context, IMapper mapper, ILogger<GenericRepository<T>> logger)
        {
            _context = context;
            this.mapper = mapper;
            this.logger = logger;
        }


        public async Task<T?> DeleteByIdAsync(Guid id)
        {
            var entity = await GetEntityByIdAsync(id);
            if (entity == null)
            {
                return null;
            }

            var isDeletedProp = entity.GetType().GetProperty("IsDeleted");
            if (isDeletedProp != null && isDeletedProp.PropertyType == typeof(bool))
            {
                isDeletedProp.SetValue(entity, true);
                _context.Set<T>().Update(entity);
            }
            await SaveChangesAsync();
            return entity;
        }

        public async Task<T?> GetEntityByIdAsync(Guid id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<T?> GetEntityByCondition(Expression<Func<T, bool>> condition, Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            return await query.FirstOrDefaultAsync(condition);
        }

        public async Task<(List<T>, PaginationMetaData)> GetEntitiesByCondition(IQueryable<T> query, int pageNumber, int pageSize)
        {
            var totalCount = await query.CountAsync();

            var paginationData = new PaginationMetaData(totalCount, pageSize, pageNumber);

            var items = await query
                         .Skip(pageSize * (pageNumber - 1))
                         .Take(pageSize)
                         .ToListAsync();

            return (items, paginationData);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }

}
