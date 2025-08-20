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
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;
        private readonly IMapper _mapper;
        private readonly IProductRepository _repository;
        private readonly int maxPageSize = 10;

        public ProductsController(ILogger<ProductsController> logger, IMapper mapper, IProductRepository repository)
        {
            _logger = logger;
            _mapper = mapper;
            _repository = repository;
        }
        [AllowAnonymous]
        [HttpGet("{id}", Name = "GetProductById")]
        public async Task<ActionResult> GetProduct(Guid id, bool withDetails = false)
        {
            if (id.Equals(string.Empty))
            {
                return BadRequest("Invalid Product Id.");
            }
            ProductBase? product = withDetails ?
                                    await _repository.GetByIdWithDetailsAsync(id)
                                    : await _repository.GetByIdWithOutDetailsAsync(id);
            if (product == null)
            {
                return NotFound($"Product with Id {id} not found.");
            }
            return Ok(product);
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            var (categories, paginationMetaData) = await _repository.GetAll(pageNumber, pageSize);

            Response.Headers.TryAdd("X-Pagination", JsonSerializer.Serialize(paginationMetaData));

            var productsWithOutDetails = _mapper.Map<List<ProductWithoutDetails>>(categories);
            return Ok(productsWithOutDetails);

        }
        //[Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateProduct([FromForm] ProductForCreate product)
        {
            if (product == null)
            {
                return BadRequest("Product data cannot be null.");
            }

            var newProduct = await _repository.CreateAsync(product);
            if (newProduct == null)
            {
                return Problem("Error creating Product. Please try again.");
            }
            return CreatedAtRoute("GetProductById", new { id = newProduct.Id }, newProduct);
        }
        //[Authorize]
        [HttpDelete]
        public async Task<ActionResult> DeleteProduct(Guid id)
        {
            var productDeleted = await _repository.DeleteByIdAsync(id);

            if (productDeleted == null)
            {
                return BadRequest();
            }
            return NoContent();
        }

        //[Authorize]
        //[HttpPut]
        //public async Task<ActionResult> EditProduct(Guid id, ProductForCreateDTO)
        //{

        //}

    }
}
