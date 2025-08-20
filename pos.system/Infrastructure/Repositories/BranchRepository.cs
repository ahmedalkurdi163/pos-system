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
    public class BranchRepository : GenericRepository<Branch>, IBranchRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GenericRepository<Branch>> _logger;

        public BranchRepository(AppDbContext context, IMapper mapper, ILogger<GenericRepository<Branch>> logger) : base(context, mapper, logger)
        {
            this._context = context;
            this._mapper = mapper;
            this._logger = logger;
        }

        public async Task<BranchWithoutDetails?> CreateAsync(BranchForCreate branch)
        {
            if (branch == null)
            {
                return null;
            }
            var newBranch = _mapper.Map<Branch>(branch);

            _context.Branches.Add(newBranch);
            await SaveChangesAsync();

            var resulte = _mapper.Map<BranchWithoutDetails>(newBranch);
            return resulte;

        }

        public async Task<(List<Branch>, PaginationMetaData)> GetAll(int pageNumber, int pageSize)
        {
            var query = _context.Branches as IQueryable<Branch>;
            query = query.Where(e => !e.IsDeleted);

            var totalCount = await query.CountAsync();

            var paginationData = new PaginationMetaData(totalCount, pageSize, pageNumber);

            var items = await query
                         .Skip(pageSize * (pageNumber - 1))
                         .Take(pageSize)
                         .ToListAsync();
            return (items, paginationData);
        }

        public async Task<BranchWithDetails?> GetByIdWithDetailsAsync(Guid id)
        {
            var branch = await GetEntityByCondition(b => b.Id.Equals(id), query => query.Include(b => b.Products));
            if (branch is null)
            {
                // log here
                return null;
            }
            var branchWithDetails = _mapper.Map<BranchWithDetails>(branch);
            if (branchWithDetails is null)
            {
                // log here
                return null;
            }
            return branchWithDetails;
        }

        public async Task<BranchWithoutDetails?> GetByIdWithOutDetailsAsync(Guid id)
        {
            var branch = await GetEntityByCondition(b => b.Id.Equals(id));
            if (branch is null)
            {
                // log here
                return null;
            }
            var branchWithOutDetails = _mapper.Map<BranchWithoutDetails>(branch);
            if (branchWithOutDetails is null)
            {
                // log here
                return null;
            }
            return branchWithOutDetails;
        }
    }
}
