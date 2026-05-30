using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurant _service;

        public RestaurantController(IRestaurant service)
        {
            _service = service;
        }

        // GET: api/Restaurant/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var restaurants = await _service.GetAllAsync();

            return Ok(ApiResponse<List<RestaurantDto>>.Ok(
                restaurants,
                "Restaurants retrieved successfully"
            ));
        }

        // GET: api/Restaurant/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var restaurant = await _service.GetByIdAsync(id);

            if (restaurant == null)
                return NotFound(ApiResponse<RestaurantDto>.NotFound("Restaurant not found"));

            return Ok(ApiResponse<RestaurantDto>.Ok(
                restaurant,
                "Restaurant retrieved successfully"
            ));
        }

        // POST: api/Restaurant
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RestaurantDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<RestaurantDto>.Fail("Restaurant data is required"));

            if (string.IsNullOrWhiteSpace(dto.RestaurantAname) ||
                string.IsNullOrWhiteSpace(dto.RestaurantEname))
            {
                return BadRequest(ApiResponse<RestaurantDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Restaurant names are required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<RestaurantDto>.Created(dto, "Restaurant created successfully"));
        }

        // PUT: api/Restaurant/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RestaurantDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<RestaurantDto>.Fail("Restaurant data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<RestaurantDto>.NotFound("Restaurant not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<RestaurantDto>.Ok(
                dto,
                "Restaurant updated successfully"
            ));
        }

        // DELETE: api/Restaurant/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<RestaurantDto>.NotFound("Restaurant not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Restaurant deleted successfully"));
        }

        // 🔥 BUSINESS: Toggle open/close
        [HttpPatch("ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleStatus(Guid id)
        {
            var restaurant = await _service.GetByIdAsync(id);

            if (restaurant == null)
                return NotFound(ApiResponse<RestaurantDto>.NotFound("Restaurant not found"));

            restaurant.IsOpen = !restaurant.IsOpen;

            await _service.UpdateAsync(restaurant);

            return Ok(ApiResponse<RestaurantDto>.Ok(
                restaurant,
                "Restaurant status updated"
            ));
        }
    }
}