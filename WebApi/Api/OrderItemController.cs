using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItem _service;

        public OrderItemController(IOrderItem service)
        {
            _service = service;
        }

        // GET: api/OrderItem/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null)
                return NotFound(ApiResponse<OrderItemDto>.NotFound("Order item not found"));

            return Ok(ApiResponse<OrderItemDto>.Ok(item, "Order item retrieved successfully"));
        }

        // GET: api/OrderItem/GetByOrder/{orderId}
        [HttpGet("GetByOrder/{orderId}")]
        public async Task<IActionResult> GetByOrder(Guid orderId)
        {
            var items = await _service.GetAllAsync();

            var filtered = items.Where(x => x.OrderId == orderId).ToList();

            return Ok(ApiResponse<List<OrderItemDto>>.Ok(filtered, "Order items retrieved successfully"));
        }

        // POST: api/OrderItem
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderItemDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<OrderItemDto>.Fail("Order item data is required"));

            if (dto.OrderId == Guid.Empty)
                return BadRequest(ApiResponse<OrderItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "OrderId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (string.IsNullOrWhiteSpace(dto.MenuItemAname) ||
                string.IsNullOrWhiteSpace(dto.MenuItemEname))
            {
                return BadRequest(ApiResponse<OrderItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Menu item name is required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            if (dto.Quantity <= 0)
            {
                return BadRequest(ApiResponse<OrderItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Quantity must be greater than 0", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            if (dto.PriceAtTime <= 0)
            {
                return BadRequest(ApiResponse<OrderItemDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "PriceAtTime must be greater than 0", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<OrderItemDto>.Created(dto, "Order item created successfully"));
        }

        // PUT: api/OrderItem/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] OrderItemDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<OrderItemDto>.Fail("Order item data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<OrderItemDto>.NotFound("Order item not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<OrderItemDto>.Ok(dto, "Order item updated successfully"));
        }

        // DELETE: api/OrderItem/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<OrderItemDto>.NotFound("Order item not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Order item deleted successfully"));
        }
    }
}