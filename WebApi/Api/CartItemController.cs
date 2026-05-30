using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItem _cartItemService;

        public CartItemController(ICartItem cartItemService)
        {
            _cartItemService = cartItemService;
        }

        // GET: api/CartItem/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _cartItemService.GetByIdAsync(id);

            if (item == null)
                return NotFound(ApiResponse<CartItemDto>.NotFound("Cart item not found"));

            return Ok(ApiResponse<CartItemDto>.Ok(item, "Cart item retrieved successfully"));
        }

        // GET: api/CartItem/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _cartItemService.GetAllAsync();

            return Ok(ApiResponse<List<CartItemDto>>.Ok(items, "Cart items retrieved successfully"));
        }

        // POST: api/CartItem
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CartItemDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CartItemDto>.Fail("Cart item data is required"));

            if (dto.CartId == Guid.Empty)
                return BadRequest(ApiResponse<CartItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "CartId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (dto.MenuItemId == Guid.Empty)
                return BadRequest(ApiResponse<CartItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "MenuItemId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (dto.Quantity <= 0)
                return BadRequest(ApiResponse<CartItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Quantity must be greater than 0", Code = "VALIDATION_ERROR" }
                    }
                ));

            await _cartItemService.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<CartItemDto>.Created(dto, "Cart item created successfully"));
        }

        // PUT: api/CartItem/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CartItemDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CartItemDto>.Fail("Cart item data is required"));

            var existing = await _cartItemService.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CartItemDto>.NotFound("Cart item not found"));

            if (dto.Quantity <= 0)
                return BadRequest(ApiResponse<CartItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Quantity must be greater than 0", Code = "VALIDATION_ERROR" }
                    }
                ));

            dto.Id = id;

            await _cartItemService.UpdateAsync(dto);

            return Ok(ApiResponse<CartItemDto>.Ok(dto, "Cart item updated successfully"));
        }

        // DELETE: api/CartItem/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _cartItemService.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CartItemDto>.NotFound("Cart item not found"));

            await _cartItemService.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Cart item deleted successfully"));
        }
    }
}