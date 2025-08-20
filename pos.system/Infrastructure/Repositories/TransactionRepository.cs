using AutoMapper;
using Domain.Models;
using Infrastructure.DbContexts;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TransactionRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            this._mapper = mapper;
        }

        public async Task<List<Transaction>> GetByAccountIdAsync(Guid accountId)
        {
            return await _context.Transactions
                .Where(t => t.AccountId == accountId && !t.IsDeleted)
                .ToListAsync();
        }

        public async Task<Transaction?> GetByIdAsync(Guid id)
        {
            return await _context.Transactions.FindAsync(id);
        }

        public async Task AddAsync(TransactionForCreate transaction)
        {
            var tran = _mapper.Map<Transaction>(transaction);
            await _context.Transactions.AddAsync(tran);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var trx = await _context.Transactions.FindAsync(id);
            if (trx != null)
            {
                trx.IsDeleted = true;
                _context.Transactions.Update(trx);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Transaction>> GetAllAsync(Expression<Func<Transaction, bool>> predicate)
        {
            return await _context.Transactions
                                 .Where(predicate)
                                 .ToListAsync();
        }

    }

}
