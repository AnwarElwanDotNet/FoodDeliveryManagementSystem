using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingController : ControllerBase
    {
        private readonly IRating _service;
        private readonly Iorder _orderService; 

        public RatingController(IRating service, Iorder orderService)
        {
            _service = service;
            _orderService = orderService;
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
            var ratings = await _service.GetByRestaurantIdAsync(restaurantId);
            return Ok(ApiResponse<List<RatingDto>>.Ok(ratings, "Ratings retrieved successfully"));
        }

        // POST: api/Rating
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] RatingDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<RatingDto>.Fail("Rating data is required"));

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                return Unauthorized(ApiResponse<RatingDto>.Fail("Invalid user identity"));

            dto.UserId = userId;

            var order = await _orderService.GetByIdAsync(dto.OrderId);
            if (order == null)
                return NotFound(ApiResponse<object>.NotFound("Order not found"));

            if (order.Status != OrderStatus.Delivered)
            {
                return BadRequest(ApiResponse<object>.Fail("You can only rate orders that have been 'Delivered'"));
            }

            try
            {
                await _service.AddAsync(dto);
                return StatusCode(201, ApiResponse<RatingDto>.Created(dto, "Rating created successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // PUT: api/Rating/{id}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RatingDto dto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null)
                return NotFound(ApiResponse<RatingDto>.NotFound("Rating not found"));

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (existing.UserId.ToString() != userIdClaim)
                return Forbid();

            dto.Id = id;
            await _service.UpdateAsync(dto);
            return Ok(ApiResponse<RatingDto>.Ok(dto, "Rating updated successfully"));
        }

        // DELETE: api/Rating/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null)
                return NotFound(ApiResponse<RatingDto>.NotFound("Rating not found"));

            await _service.DeleteAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Rating deleted successfully"));
        }

        //  BUSINESS: Approve/Reject rating
        [Authorize(Roles = "Admin")]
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