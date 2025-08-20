using AutoMapper;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.Repositories.IRepositories;
using Infrastructure.ViewModels.BaseViewModels;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace POS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IMapper _mapper;
        private readonly IAccountRepository _repository;
        private readonly int maxPageSize = 10;

        public AccountController(ILogger<AccountController> logger, IMapper mapper, IAccountRepository repository)
        {
            _logger = logger;
            _mapper = mapper;
            _repository = repository;
        }
        [AllowAnonymous]
        [HttpGet("{id}", Name = "GetAccountById")]
        public async Task<ActionResult> GetAccount(Guid id, bool withDetails = false)
        {
            if (id.Equals(string.Empty))
            {
                return BadRequest("Invalid Account Id.");
            }
            //AccountBase? account = withDetails ?
            //                        await _repository.GetByIdAsync(id)
            //                        : await _repository.GetByIdWithOutDetailsAsync(id);
            var account = await _repository.GetByIdAsync(id);
            if (account == null)
            {
                return NotFound($"Account with Id {id} not found.");
            }
            return Ok(account);
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            //  var (categories, paginationMetaData)
            var categories = await _repository.GetAllAsync();

            // Response.Headers.TryAdd("X-Pagination", JsonSerializer.Serialize(paginationMetaData));

            var roomsWithOutDetails = _mapper.Map<List<AccountWithoutDetails>>(categories);
            return Ok(roomsWithOutDetails);

        }
        //[Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateAccount([FromBody] AccountForCreate account)
        {
            if (account == null)
            {
                return BadRequest("Account data cannot be null.");
            }

            /*var newAccount =*/ await _repository.AddAsync(account);
            /*if (newAccount == null)
            {
                return Problem("Error creating Account. Please try again.");
            }*/
            return Created();
        }
        //[Authorize]
        [HttpDelete]
        public async Task<ActionResult> DeleteAccount(Guid id)
        {
            /*var accountDeleted =*/
            await _repository.DeleteAsync(id);

            /* if (accountDeleted == null)
             {
                 return BadRequest();
             }*/
            return NoContent();
        }
    }
}
