using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.IRepositories
{
    public interface IIncomeRepository
    {
        Task<List<Income>> GetAllAsync();
        Task<Income?> GetByIdAsync(Guid id);
        Task AddAsync(Income income);
        Task DeleteAsync(Guid id);
    }

}
