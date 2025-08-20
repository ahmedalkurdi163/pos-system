using Domain.Models;
using Infrastructure.DbContexts;
using Infrastructure.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class IncomeRepository : IIncomeRepository
    {
        private readonly AppDbContext _context;

        public IncomeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Income>> GetAllAsync()
        {
            return await _context.Incomes
                .Where(i => !i.IsDeleted)
                .ToListAsync();
        }

        public async Task<Income?> GetByIdAsync(Guid id)
        {
            return await _context.Incomes.FindAsync(id);
        }

        public async Task AddAsync(Income income)
        {
            await _context.Incomes.AddAsync(income);

            // تسجيل العملية
            var transaction = new Transaction
            {
                AccountId = income.AccountId,
                BranchId = income.BranchId,
                Description = income.Description,
                Amount = income.Amount,
                TransactionType = TransactionType.Income
            };

            await _context.Transactions.AddAsync(transaction);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var income = await _context.Incomes.FindAsync(id);
            if (income != null)
            {
                income.IsDeleted = true;
                _context.Incomes.Update(income);
                await _context.SaveChangesAsync();
            }
        }
    }

}
