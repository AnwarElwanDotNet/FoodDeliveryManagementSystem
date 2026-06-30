using BL.Contract;
using BL.Dtos;
using BL.Helpers;
using BL.Services;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurant _service;
        private readonly IUserService _userService;
        private readonly IAddress _address;
        public RestaurantController(IRestaurant service, IUserService userService, IAddress address)
        {
            _service = service;
            _userService = userService;
            _address = address;
        }

        // GET: api/Restaurant/GetAll
        [HttpGet("GetAll")]
        [AllowAnonymous]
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
        [AllowAnonymous]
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
        [Authorize]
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
        [Authorize]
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
        [Authorize]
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
        [Authorize]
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

        [HttpGet("nearby")]
        [Authorize]
        public async Task<IActionResult> GetNearbyRestaurants(int page = 1, int pageSize = 20)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0 || pageSize > 50) pageSize = 30;

                var userId = _userService.GetLoggedInUser();

                if (userId == Guid.Empty)
                {
                    return Unauthorized(ApiResponse<PagedResult<RestaurantListDto>>
                        .Unauthorized("User is not authenticated"));
                }

                var userAddress = await _address.GetAddressByUserIdAsync(userId);

                if (userAddress == null)
                {
                    return Ok(ApiResponse<PagedResult<RestaurantListDto>>
                        .Ok(new PagedResult<RestaurantListDto>
                        {
                            Data = new List<RestaurantListDto>(),
                            Page = page,
                            PageSize = pageSize,
                            TotalCount = 0,
                            TotalPages = 0
                        }, "No address found for this user"));
                }

                var result = await _service.GetNearbyRestaurantsAsync(
                    userAddress.Latitude,
                    userAddress.Longitude,
                    page,
                    pageSize);

                return Ok(ApiResponse<PagedResult<RestaurantListDto>>
                    .Ok(result, "Nearby restaurants retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    ApiResponse<PagedResult<RestaurantListDto>>
                        .ServerError("Something went wrong while fetching restaurants"));
            }
        }

        [HttpGet("details/{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDetails(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(
                    ApiResponse<RestaurantDetailsDto>.Fail("Invalid restaurant id")
                );
            }

            var result = await _service.GetRestaurantDetailsAsync(id);

            if (result == null)
            {
                return NotFound(
                    ApiResponse<RestaurantDetailsDto>.NotFound("Restaurant not found")
                );
            }

            return Ok(
                ApiResponse<RestaurantDetailsDto>.Ok(
                    result,
                    "Restaurant details retrieved successfully"
                )
            );
        }
    }
}