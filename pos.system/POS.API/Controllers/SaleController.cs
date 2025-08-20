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
    public class SaleController : ControllerBase
    {
        private readonly ILogger<SaleController> _logger;
        private readonly ISaleItemsRepository _itemsRepository;
        private readonly IMapper _mapper;
        private readonly ISaleRepository _repository;
        private readonly int maxPageSize = 10;

        public SaleController(ILogger<SaleController> logger,ISaleItemsRepository itemsRepository, IMapper mapper, ISaleRepository repository)
        {
            _logger = logger;
            this._itemsRepository = itemsRepository;
            _mapper = mapper;
            _repository = repository;
        }
        [AllowAnonymous]
        [HttpGet("{id}", Name = "GetSaleById")]
        public async Task<ActionResult> GetSale(Guid id, bool withDetails = false)
        {
            if (id.Equals(string.Empty))
            {
                return BadRequest("Invalid Sale Id.");
            }
            SaleBase? sale = withDetails ?
                                    await _repository.GetByIdWithDetailsAsync(id)
                                    : await _repository.GetByIdWithOutDetailsAsync(id);
            if (sale == null)
            {
                return NotFound($"Sale with Id {id} not found.");
            }
            return Ok(sale);
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            var (categories, paginationMetaData) = await _repository.GetAll(pageNumber, pageSize);

            Response.Headers.TryAdd("X-Pagination", JsonSerializer.Serialize(paginationMetaData));

            var roomsWithOutDetails = _mapper.Map<List<SaleWithoutDetails>>(categories);
            return Ok(roomsWithOutDetails);

        }
        //[Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateSale([FromBody] SaleForCreate sale)
        {
            if (sale == null)
            {
                return BadRequest("Sale data cannot be null.");
            }

            var newSale = await _repository.CreateAsync(sale);
            if (newSale == null)
            {
                return Problem("Error creating Sale. Please try again.");
            }
            return CreatedAtRoute("GetSaleById", new { id = newSale.Id }, newSale);
        }
        [HttpPost("AddToSale")]
        public async Task<ActionResult> AddToSale(Guid? SaleId, Guid Branch, string UserId, SaleItemForCreate saleItem)
        {
            if (saleItem == null)
            {
                return BadRequest("Sale Item data cannot be null.");
            }
           await _itemsRepository.AddItemToSale(SaleId, Branch,UserId, saleItem);
           return Ok();
        }
        //[Authorize]
        [HttpDelete]
        public async Task<ActionResult> DeleteSale(Guid id)
        {
            var saleDeleted = await _repository.DeleteByIdAsync(id);

            if (saleDeleted == null)
            {
                return BadRequest();
            }
            return NoContent();
        }
    }
}
