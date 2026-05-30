using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly Iorder _service;

        public OrderController(Iorder service)
        {
            _service = service;
        }

        // GET: api/Order/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.GetAllAsync();

            return Ok(ApiResponse<List<OrderDto>>.Ok(orders, "Orders retrieved successfully"));
        }

        // GET: api/Order/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var order = await _service.GetByIdAsync(id);

            if (order == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            return Ok(ApiResponse<OrderDto>.Ok(order, "Order retrieved successfully"));
        }

        // POST: api/Order
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<OrderDto>.Fail("Order data is required"));

            if (dto.UserId == Guid.Empty ||
                dto.RestaurantId == Guid.Empty ||
                dto.AddressId == Guid.Empty)
            {
                return BadRequest(ApiResponse<OrderDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "UserId, RestaurantId, AddressId are required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            if (dto.TotalPrice <= 0)
            {
                return BadRequest(ApiResponse<OrderDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "TotalPrice must be greater than 0", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<OrderDto>.Created(dto, "Order created successfully"));
        }

        // PUT: api/Order/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] OrderDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<OrderDto>.Fail("Order data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<OrderDto>.Ok(dto, "Order updated successfully"));
        }

        // DELETE: api/Order/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Order deleted successfully"));
        }

        // 🔥 BUSINESS: Assign Driver
        [HttpPatch("AssignDriver/{orderId}")]
        public async Task<IActionResult> AssignDriver(Guid orderId, Guid driverId)
        {
            var order = await _service.GetByIdAsync(orderId);

            if (order == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            order.DriverId = driverId;

            await _service.UpdateAsync(order);

            return Ok(ApiResponse<OrderDto>.Ok(order, "Driver assigned successfully"));
        }

        // 🔥 BUSINESS: Accept Order
        [HttpPatch("Accept/{orderId}")]
        public async Task<IActionResult> Accept(Guid orderId)
        {
            var order = await _service.GetByIdAsync(orderId);

            if (order == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            order.AcceptedAt = DateTime.UtcNow;

            await _service.UpdateAsync(order);

            return Ok(ApiResponse<OrderDto>.Ok(order, "Order accepted"));
        }

        // 🔥 BUSINESS: Prepare Order
        [HttpPatch("Prepare/{orderId}")]
        public async Task<IActionResult> Prepare(Guid orderId)
        {
            var order = await _service.GetByIdAsync(orderId);

            if (order == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            order.PreparingAt = DateTime.UtcNow;

            await _service.UpdateAsync(order);

            return Ok(ApiResponse<OrderDto>.Ok(order, "Order is being prepared"));
        }

        // 🔥 BUSINESS: Pickup
        [HttpPatch("Pickup/{orderId}")]
        public async Task<IActionResult> Pickup(Guid orderId)
        {
            var order = await _service.GetByIdAsync(orderId);

            if (order == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            order.PickedUpAt = DateTime.UtcNow;

            await _service.UpdateAsync(order);

            return Ok(ApiResponse<OrderDto>.Ok(order, "Order picked up"));
        }

        // 🔥 BUSINESS: Deliver
        [HttpPatch("Deliver/{orderId}")]
        public async Task<IActionResult> Deliver(Guid orderId)
        {
            var order = await _service.GetByIdAsync(orderId);

            if (order == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            order.DeliveredAt = DateTime.UtcNow;

            await _service.UpdateAsync(order);

            return Ok(ApiResponse<OrderDto>.Ok(order, "Order delivered"));
        }
    }
}