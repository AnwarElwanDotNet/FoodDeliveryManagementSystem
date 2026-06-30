using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICart _cartService;
        private readonly IUserService _userService;

        public CartController(ICart cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        // GET: api/Cart/GetById/{id}
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var cart = await _cartService.GetByIdAsync(id);

            if (cart == null)
                return NotFound(ApiResponse<CartDto>.NotFound("Cart not found"));

            return Ok(ApiResponse<CartDto>.Ok(cart, "Cart retrieved successfully"));
        }

        // GET: api/Cart/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var carts = await _cartService.GetAllAsync();
            return Ok(ApiResponse<List<CartDto>>.Ok(carts, "Carts retrieved successfully"));
        }

        // POST: api/Cart
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CartDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CartDto>.Fail("Cart data is required"));

            if (dto.UserId == Guid.Empty)
                return BadRequest(ApiResponse<CartDto>.Validation(
                    new List<ApiError> { new ApiError { Message = "UserId is required", Code = "VALIDATION_ERROR" } }
                ));

            if (dto.RestaurantId == Guid.Empty)
                return BadRequest(ApiResponse<CartDto>.Validation(
                    new List<ApiError> { new ApiError { Message = "RestaurantId is required", Code = "VALIDATION_ERROR" } }
                ));

            await _cartService.AddAsync(dto);

            return StatusCode(201, ApiResponse<CartDto>.Created(dto, "Cart created successfully"));
        }

        // PUT: api/Cart/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CartDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CartDto>.Fail("Cart data is required"));

            var existing = await _cartService.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CartDto>.NotFound("Cart not found"));

            dto.Id = id;
            await _cartService.UpdateAsync(dto);

            return Ok(ApiResponse<CartDto>.Ok(dto, "Cart updated successfully"));
        }

        // DELETE: api/Cart/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _cartService.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CartDto>.NotFound("Cart not found"));

            await _cartService.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Cart deleted successfully"));
        }

        // ===================== SAVE CART (ONE CALL) =====================
        // POST: api/Cart/SaveCart
        [HttpPost("SaveCart")]
        public async Task<IActionResult> SaveCart([FromBody] SaveCartDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<object>.Fail("Cart data is required"));

            if (dto.RestaurantId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Fail("RestaurantId is required"));

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest(ApiResponse<object>.Fail("Cart items are required"));

            var userId = _userService.GetLoggedInUser();

            if (userId == Guid.Empty)
                return Unauthorized(ApiResponse<object>.Unauthorized("User is not authenticated"));

            var cartId = await _cartService.SaveCartAsync(userId, dto);

            if (cartId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Fail("Failed to save cart"));

            return Ok(ApiResponse<object>.Ok(new { cartId }, "Cart saved successfully"));
        }
    }
}