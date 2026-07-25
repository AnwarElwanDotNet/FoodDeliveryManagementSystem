using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategory _service;

        public CategoryController(ICategory service)
        {
            _service = service;
        }

        // GET: api/Category/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _service.GetAllAsync();

            return Ok(ApiResponse<List<CategoryDto>>.Ok(categories, "Categories retrieved successfully"));
        }

        // GET: api/Category/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await _service.GetByIdAsync(id);

            if (category == null)
                return NotFound(ApiResponse<CategoryDto>.NotFound("Category not found"));

            return Ok(ApiResponse<CategoryDto>.Ok(category, "Category retrieved successfully"));
        }

        // POST: api/Category
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CategoryDto>.Fail("Category data is required"));

            if (string.IsNullOrWhiteSpace(dto.CategoryAname))
                return BadRequest(ApiResponse<CategoryDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Arabic name is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (string.IsNullOrWhiteSpace(dto.CategoryEname))
                return BadRequest(ApiResponse<CategoryDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "English name is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<CategoryDto>.Created(dto, "Category created successfully"));
        }

        // PUT: api/Category/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CategoryDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CategoryDto>.Fail("Category data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CategoryDto>.NotFound("Category not found"));

            if (string.IsNullOrWhiteSpace(dto.CategoryAname) ||
                string.IsNullOrWhiteSpace(dto.CategoryEname))
            {
                return BadRequest(ApiResponse<CategoryDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Both names are required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<CategoryDto>.Ok(dto, "Category updated successfully"));
        }

        // DELETE: api/Category/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CategoryDto>.NotFound("Category not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Category deleted successfully"));
        }

        // GET: api/Category/GetAllWithImages
        [HttpGet("GetAllWithImages")]
        public async Task<IActionResult> GetAllWithImages()
        {
            var categories = await _service.GetAllWithImagesAsync();

            return Ok(ApiResponse<List<CategoryDto>>.Ok(categories, "Categories with images retrieved successfully"));
        }

        // GET: api/Category/GetPromotionalBanners
        [HttpGet("GetPromotionalBanners")]
        public async Task<IActionResult> GetPromotionalBanners([FromQuery] int count = 3)
        {
            var banners = await _service.GetPromotionalBannersAsync(count);

            return Ok(ApiResponse<List<CategoryDto>>.Ok(banners, "Promotional banners retrieved successfully"));
        }
    }
}