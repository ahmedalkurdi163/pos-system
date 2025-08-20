using Domain.Models;
using Infrastructure.DTO.ForCreateDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.IRepositories
{
    public interface ITransactionRepository
    {
        Task<List<Transaction>> GetByAccountIdAsync(Guid accountId);
        Task<Transaction?> GetByIdAsync(Guid id);
        Task AddAsync(TransactionForCreate transaction);
        Task DeleteAsync(Guid id);
        Task<List<Transaction>> GetAllAsync(Expression<Func<Transaction, bool>> predicate);
        //Task<IEnumerable<object>> GetAllAsync(Func<object, bool> value);
    }

}
