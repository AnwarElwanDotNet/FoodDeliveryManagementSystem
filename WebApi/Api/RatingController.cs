using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingController : ControllerBase
    {
        private readonly IRating _service;

        public RatingController(IRating service)
        {
            _service = service;
        }

        // GET: api/Rating/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var rating = await _service.GetByIdAsync(id);

            if (rating == null)
                return NotFound(ApiResponse<RatingDto>.NotFound("Rating not found"));

            return Ok(ApiResponse<RatingDto>.Ok(rating, "Rating retrieved successfully"));
        }

        // GET: api/Rating/GetByRestaurant/{restaurantId}
        [HttpGet("GetByRestaurant/{restaurantId}")]
        public async Task<IActionResult> GetByRestaurant(Guid restaurantId)
        {
            var ratings = await _service.GetAllAsync();

            var filtered = ratings.Where(x => x.RestaurantId == restaurantId).ToList();

            return Ok(ApiResponse<List<RatingDto>>.Ok(filtered, "Ratings retrieved successfully"));
        }

        // POST: api/Rating
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RatingDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<RatingDto>.Fail("Rating data is required"));

            if (dto.UserId == Guid.Empty ||
                dto.RestaurantId == Guid.Empty ||
                dto.OrderId == Guid.Empty)
            {
                return BadRequest(ApiResponse<RatingDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "UserId, RestaurantId, OrderId are required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            if (dto.Value < 1 || dto.Value > 5)
            {
                return BadRequest(ApiResponse<RatingDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Rating must be between 1 and 5", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<RatingDto>.Created(dto, "Rating created successfully"));
        }

        // PUT: api/Rating/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RatingDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<RatingDto>.Fail("Rating data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<RatingDto>.NotFound("Rating not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<RatingDto>.Ok(dto, "Rating updated successfully"));
        }

        // DELETE: api/Rating/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<RatingDto>.NotFound("Rating not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Rating deleted successfully"));
        }

        // 🔥 BUSINESS: Approve/Reject rating
        [HttpPatch("Allow/{id}")]
        public async Task<IActionResult> Allow(Guid id, bool isAllowed)
        {
            var rating = await _service.GetByIdAsync(id);

            if (rating == null)
                return NotFound(ApiResponse<RatingDto>.NotFound("Rating not found"));

            rating.IsAllowed = isAllowed;

            await _service.UpdateAsync(rating);

            return Ok(ApiResponse<RatingDto>.Ok(rating, "Rating status updated"));
        }
    }
}