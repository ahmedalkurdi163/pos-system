using Domain.Models;
using Infrastructure.DTO.ForCreateDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.IRepositories
{
    public interface IAccountRepository
    {
        Task<List<Account>> GetAllAsync();
        Task<Account?> GetByIdAsync(Guid id);
        Task AddAsync(AccountForCreate account);
        Task UpdateAsync(Account account);
        Task DeleteAsync(Guid id);
    }

}
