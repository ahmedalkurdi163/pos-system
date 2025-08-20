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
    public class CategoriesController : ControllerBase
    {
        private readonly ILogger<CategoriesController> _logger;
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _repository;
        private readonly int maxPageSize = 10;

        public CategoriesController(ILogger<CategoriesController> logger, IMapper mapper, ICategoryRepository repository)
        {
            _logger = logger;
            _mapper = mapper;
            _repository = repository;
        }
        [AllowAnonymous]
        [HttpGet("{id}", Name = "GetCategoryById")]
        public async Task<ActionResult> GetCategory(Guid id, bool withDetails = false)
        {
            if (id.Equals(string.Empty))
            {
                return BadRequest("Invalid Category Id.");
            }
            CategoryBase? category = withDetails ?
                                    await _repository.GetByIdWithDetailsAsync(id)
                                    : await _repository.GetByIdWithOutDetailsAsync(id);
            if (category == null)
            {
                return NotFound($"Category with Id {id} not found.");
            }
            return Ok(category);
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            var (categories, paginationMetaData) = await _repository.GetAll(pageNumber, pageSize);

            Response.Headers.TryAdd("X-Pagination", JsonSerializer.Serialize(paginationMetaData));

            var roomsWithOutDetails = _mapper.Map<List<CategoryWithoutDetails>>(categories);
            return Ok(roomsWithOutDetails);

        }
        //[Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateCategory([FromBody] CategoryForCreate category)
        {
            if (category == null)
            {
                return BadRequest("Category data cannot be null.");
            }

            var newCategory = await _repository.CreateAsync(category);
            if (newCategory == null)
            {
                return Problem("Error creating Category. Please try again.");
            }
            return CreatedAtRoute("GetCategoryById", new { id = newCategory.Id }, newCategory);
        }
        //[Authorize]
        [HttpDelete]
        public async Task<ActionResult> DeleteCategory(Guid id)
        {
            var categoryDeleted = await _repository.DeleteByIdAsync(id);

            if (categoryDeleted == null)
            {
                return BadRequest();
            }
            return NoContent();
        }

        //[Authorize]
        //[HttpPut]
        //public async Task<ActionResult> EditCategory(Guid id, CategoryForCreateDTO)
        //{

        //}
    }
}
