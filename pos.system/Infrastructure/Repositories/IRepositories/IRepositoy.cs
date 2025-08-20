using Infrastructure.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.IRepositories
{
    public interface IRepositoy<T> where T : class
    {
        Task<int> SaveChangesAsync();
        Task<T?> GetEntityByIdAsync(Guid id);
        Task<T?> DeleteByIdAsync(Guid id);
        Task<(List<T>, PaginationMetaData)> GetEntitiesByCondition(IQueryable<T> query, int pageNumber, int pageSize);
        Task<T?> GetEntityByCondition(Expression<Func<T, bool>> condition, Func<IQueryable<T>, IQueryable<T>>? include = null);
    }

}
