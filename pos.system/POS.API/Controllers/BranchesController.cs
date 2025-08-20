using AutoMapper;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.Repositories.IRepositories;
using Infrastructure.ViewModels.BaseViewModels;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace POS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchesController : ControllerBase
    {
        private readonly ILogger<BranchesController> _logger;
        private readonly IMapper _mapper;
        private readonly IBranchRepository _repository;
        private readonly int maxPageSize = 10;

        public BranchesController(ILogger<BranchesController> logger, IMapper mapper, IBranchRepository repository)
        {
            _logger = logger;
            _mapper = mapper;
            _repository = repository;
        }

        [AllowAnonymous]
        [HttpGet("{id}", Name = "GetBranchById")]
        public async Task<ActionResult> GetBranch(Guid id, bool withDetails = false)
        {
            if (id.Equals(string.Empty))
            {
                return BadRequest("Invalid Branch Id.");
            }
            BranchBase? branch = withDetails ?
                                    await _repository.GetByIdWithDetailsAsync(id)
                                    : await _repository.GetByIdWithOutDetailsAsync(id);
            if (branch == null)
            {
                return NotFound($"Branch with Id {id} not found.");
            }
            return Ok(branch);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            var (branches, paginationMetaData) = await _repository.GetAll(pageNumber, pageSize);

            Response.Headers.TryAdd("X-Pagination", JsonSerializer.Serialize(paginationMetaData));

            var branchesWithOutDetails = _mapper.Map<List<BranchWithoutDetails>>(branches);
            return Ok(branchesWithOutDetails);

        }

        [HttpPost]
        public async Task<ActionResult> CreateBranch([FromBody] BranchForCreate branch)
        {
            if (branch == null)
            {
                return BadRequest("Branch data cannot be null.");
            }

            var newBranch = await _repository.CreateAsync(branch);
            if (newBranch == null)
            {
                return Problem("Error creating Branch. Please try again.");
            }
            return CreatedAtRoute("GetBranchById", new { id = newBranch.Id }, newBranch);
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteBranch(Guid id)
        {
            var branchDeleted = await _repository.DeleteByIdAsync(id);

            if (branchDeleted == null)
            {
                return BadRequest();
            }
            return NoContent();
        }
    }
}
