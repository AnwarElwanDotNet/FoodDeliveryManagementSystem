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
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly Iorder _orderService;
        private readonly IUserService _userService;
        private readonly IAddress _addressService;

        public OrderController(
            Iorder service,
            IUserService userService,
            IAddress addressService)
        {
            _orderService = service;
            _userService = userService;
            _addressService = addressService;
        }

        // ============================================================
        // GET ALL (Admin)
        // ============================================================
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllAsync();

            return Ok(ApiResponse<List<OrderDto>>.Ok(orders, "Orders retrieved successfully"));
        }

        // ============================================================
        // GET ORDER BY ID 
        // ============================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var order = await _orderService.GetOrderDetailsAsync(id);

            if (order == null)
                return NotFound(ApiResponse<object>.NotFound("Order not found"));

            return Ok(ApiResponse<OrderDetailsDto>.Ok(order, "Order retrieved successfully"));
        }

        // ============================================================
        // GET USER ORDERS
        // ============================================================
        [HttpGet("User")]
        public async Task<IActionResult> GetUserOrders()
        {
            var userId = _userService.GetLoggedInUser();

            if (userId == Guid.Empty)
                return Unauthorized(ApiResponse<object>.Unauthorized("User is not authenticated"));

            var orders = await _orderService.GetUserOrdersAsync(userId);

            return Ok(ApiResponse<List<OrderSummaryDto>>.Ok(orders, "Orders retrieved successfully"));
        }

        // ============================================================
        // GET ORDER ITEMS  (مضافة)
        // ============================================================
        [HttpGet("{orderId}/items")]
        public async Task<IActionResult> GetOrderItems(Guid orderId)
        {
            var items = await _orderService.GetOrderItemsAsync(orderId);

            if (items == null || !items.Any())
                return NotFound(ApiResponse<object>.NotFound("No items found for this order"));

            return Ok(ApiResponse<List<OrderItemDto>>.Ok(items, "Order items retrieved successfully"));
        }

        // ============================================================
        // CREATE ORDER 
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<object>.Fail("Order data is required"));

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest(ApiResponse<object>.Fail("Order items are required"));

            var userId = _userService.GetLoggedInUser();

            if (userId == Guid.Empty)
                return Unauthorized(ApiResponse<object>.Unauthorized("User is not authenticated"));

            var addresses = await _addressService.GetAddressByUserId(userId);

            if (addresses == null || !addresses.Any())
                return BadRequest(ApiResponse<object>.Fail("No address found for user"));

            var addressId = addresses.First().Id;

            var order = await _orderService.CreateOrderAsync(userId, addressId, dto);

            if (order == null)
                return BadRequest(ApiResponse<object>.Fail("Failed to create order"));

            return Ok(ApiResponse<OrderResponseDto>.Ok(order, "Order created successfully"));
        }

        // ============================================================
        // UPDATE ORDER STATUS 
        // ============================================================
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Status))
                return BadRequest(ApiResponse<object>.Fail("Status is required"));

            var userId = _userService.GetLoggedInUser();

            if (userId == Guid.Empty)
                return Unauthorized(ApiResponse<object>.Unauthorized("User is not authenticated"));

            var result = await _orderService.UpdateOrderStatusAsync(id, dto.Status);

            if (!result)
                return BadRequest(ApiResponse<object>.Fail("Failed to update order status"));

            return Ok(ApiResponse<object>.Ok(null, "Order status updated successfully"));
        }

        // ============================================================
        // BUSINESS: Assign Driver
        // ============================================================
        [HttpPatch("AssignDriver/{orderId}")]
        public async Task<IActionResult> AssignDriver(Guid orderId, Guid driverId)
        {
            var order = await _orderService.GetByIdAsync(orderId);

            if (order == null)
                return NotFound(ApiResponse<OrderDto>.NotFound("Order not found"));

            order.DriverId = driverId;

            await _orderService.UpdateAsync(order);

            return Ok(ApiResponse<OrderDto>.Ok(order, "Driver assigned successfully"));
        }

        // ============================================================
        // CANCEL ORDER (API) 
        // ============================================================
        [HttpPatch("Cancel/{orderId}")]
        public async Task<IActionResult> CancelOrder(Guid orderId)
        {
            var userId = _userService.GetLoggedInUser();

            if (userId == Guid.Empty)
                return Unauthorized(ApiResponse<object>.Unauthorized("User is not authenticated"));

            try
            {
                await _orderService.CancelOrderAsync(orderId);
                return Ok(ApiResponse<object>.Ok(null, "Order cancelled successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}