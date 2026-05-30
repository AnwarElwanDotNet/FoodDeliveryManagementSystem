using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPayment _service;

        public PaymentController(IPayment service)
        {
            _service = service;
        }

        // GET: api/Payment/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var payment = await _service.GetByIdAsync(id);

            if (payment == null)
                return NotFound(ApiResponse<PaymentDto>.NotFound("Payment not found"));

            return Ok(ApiResponse<PaymentDto>.Ok(payment, "Payment retrieved successfully"));
        }

        // GET: api/Payment/GetByOrder/{orderId}
        [HttpGet("GetByOrder/{orderId}")]
        public async Task<IActionResult> GetByOrder(Guid orderId)
        {
            var payments = await _service.GetAllAsync();

            var filtered = payments.Where(x => x.OrderId == orderId).ToList();

            return Ok(ApiResponse<List<PaymentDto>>.Ok(filtered, "Payments retrieved successfully"));
        }

        // POST: api/Payment
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PaymentDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<PaymentDto>.Fail("Payment data is required"));

            if (dto.OrderId == Guid.Empty)
                return BadRequest(ApiResponse<PaymentDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "OrderId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (dto.Amount <= 0)
                return BadRequest(ApiResponse<PaymentDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Amount must be greater than 0", Code = "VALIDATION_ERROR" }
                    }
                ));

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<PaymentDto>.Created(dto, "Payment created successfully"));
        }

        // PUT: api/Payment/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] PaymentDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<PaymentDto>.Fail("Payment data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<PaymentDto>.NotFound("Payment not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<PaymentDto>.Ok(dto, "Payment updated successfully"));
        }

        // DELETE: api/Payment/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<PaymentDto>.NotFound("Payment not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Payment deleted successfully"));
        }

        // 🔥 BUSINESS: Pay Order
        [HttpPost("Pay")]
        public async Task<IActionResult> PayOrder([FromBody] PaymentDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<PaymentDto>.Fail("Payment data is required"));

            if (dto.OrderId == Guid.Empty || dto.Amount <= 0)
            {
                return BadRequest(ApiResponse<PaymentDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Invalid payment data", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return Ok(ApiResponse<PaymentDto>.Ok(dto, "Payment processed successfully"));
        }
    }
}