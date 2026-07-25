using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly IMenuItem _service;

        public MenuItemController(IMenuItem service)
        {
            _service = service;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllWithImagesAsync();

            return Ok(ApiResponse<List<MenuItemListDto>>.Ok(items, "Menu items retrieved successfully"));
        }

        // GET: api/MenuItem/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null)
                return NotFound(ApiResponse<MenuItemDto>.NotFound("Menu item not found"));

            return Ok(ApiResponse<MenuItemDto>.Ok(item, "Menu item retrieved successfully"));
        }

        // POST: api/MenuItem
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MenuItemDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<MenuItemDto>.Fail("Menu item data is required"));

            if (string.IsNullOrWhiteSpace(dto.MenuItemAname) ||
                string.IsNullOrWhiteSpace(dto.MenuItemEname))
            {
                return BadRequest(ApiResponse<MenuItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Names are required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            if (dto.Price <= 0)
            {
                return BadRequest(ApiResponse<MenuItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Price must be greater than 0", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            if (dto.CategoryId == Guid.Empty || dto.RestaurantId == Guid.Empty)
            {
                return BadRequest(ApiResponse<MenuItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "CategoryId and RestaurantId are required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<MenuItemDto>.Created(dto, "Menu item created successfully"));
        }

        // PUT: api/MenuItem/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] MenuItemDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<MenuItemDto>.Fail("Menu item data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<MenuItemDto>.NotFound("Menu item not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<MenuItemDto>.Ok(dto, "Menu item updated successfully"));
        }

        // DELETE: api/MenuItem/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<MenuItemDto>.NotFound("Menu item not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Menu item deleted successfully"));
        }

        //  BUSINESS: Get by Restaurant
        [HttpGet("ByRestaurant/{restaurantId}")]
        public async Task<IActionResult> GetByRestaurant(Guid restaurantId)
        {
            var items = await _service.GetAllWithImagesAsync();

            var filtered = items.Where(x => x.RestaurantId == restaurantId).ToList();

            return Ok(ApiResponse<List<MenuItemListDto>>.Ok(filtered, "Menu items by restaurant"));
        }

        //  BUSINESS: Get by Category
        [HttpGet("ByCategory/{categoryId}")]
        public async Task<IActionResult> GetByCategory(Guid categoryId)
        {
            var items = await _service.GetAllWithImagesAsync();

            var filtered = items.Where(x => x.CategoryId == categoryId).ToList();

            return Ok(ApiResponse<List<MenuItemListDto>>.Ok(filtered, "Menu items by category"));
        }

        //  BUSINESS: Get Popular Items
        [HttpGet("Popular")]
        public async Task<IActionResult> GetPopular(double lat, double lng, int count = 5)
        {
            // التحقق من القيم المدخلة
            if (lat < -90 || lat > 90 || lng < -180 || lng > 180)
            {
                return BadRequest(ApiResponse<List<MenuItemListDto>>.Fail("Invalid coordinates provided"));
            }

            var popularItems = await _service.GetPopularItemsAsync(lat, lng, count);

            return Ok(ApiResponse<List<MenuItemListDto>>.Ok(popularItems, "Popular menu items retrieved successfully"));
        }
    }
}