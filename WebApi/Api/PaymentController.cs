using BL.Contract;
using BL.Dtos;
using BL.Services.Payment;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentGateway _paymentGateway;
        private readonly IPayment _paymentService; 
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(PaymentFactory gateway, IPayment paymentService, ILogger<PaymentController> logger = null)
        {
            _paymentGateway = gateway.GetPaymentGateway("US"); 
            _paymentService = paymentService;                  
            _logger = logger;
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreatePaymentRequest request)
        {
            try
            {
                if (request == null)
                {
                    _logger?.LogWarning("CreateOrder called with null request");
                    return BadRequest(new { error = "Payment request cannot be null" });
                }

                if (request.Items == null || request.Items.Count == 0)
                {
                    _logger?.LogWarning("CreateOrder called with no items");
                    return BadRequest(new { error = "At least one item is required" });
                }

                _logger?.LogInformation($"Creating PayPal order with {request.Items.Count} items, total: {request.Items.Sum(i => i.Price * i.Quantity):C}");

                var (orderId, success) = await _paymentGateway.CreateOrder(request);

                if (!success || string.IsNullOrEmpty(orderId))
                {
                    _logger?.LogError($"Failed to create PayPal order: {orderId}");
                    return BadRequest(new { error = orderId ?? "Unknown error creating order" });
                }

                _logger?.LogInformation($"PayPal order created successfully: {orderId}");
                return Ok(new { id = orderId });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error in CreateOrder");
                return StatusCode(500, new { error = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpPost("capture-order")]
        public async Task<IActionResult> CaptureOrder([FromBody] CaptureOrderRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.OrderId) || request.SystemOrderId == Guid.Empty)
                {
                    _logger?.LogWarning("CaptureOrder called with missing parameters");
                    return BadRequest(new { error = "بيانات الدفع أو رقم الطلب بالسيستم غير مكتملة." });
                }

                _logger?.LogInformation($"Capturing PayPal order: {request.OrderId} for System Order: {request.SystemOrderId}");

                var (result, success) = await _paymentGateway.CaptureOrder(request.OrderId);

                if (!success)
                {
                    _logger?.LogError($"Failed to capture PayPal order {request.OrderId}: {result}");
                    return BadRequest(new { error = result });
                }

                Guid databasePaymentId = Guid.Empty;
                try
                {
                    databasePaymentId = await _paymentService.CreatePaymentAsync(
                        request.SystemOrderId,
                        "PayPal",
                        request.Amount
                    );
                    _logger?.LogInformation($"Payment registered in TbPayment successfully with ID: {databasePaymentId}");
                }
                catch (Exception dbEx)
                {
                    _logger?.LogError(dbEx, $"PayPal captured successfully, but failed to insert into TbPayment for Order: {request.SystemOrderId}");
                }

                try
                {
                    var captureResult = JsonDocument.Parse(result);
                    _logger?.LogInformation($"PayPal order captured successfully: {request.OrderId}");

                    return Ok(new
                    {
                        success = true,
                        paymentId = databasePaymentId,
                        paypalDetails = captureResult.RootElement 
                    });
                }
                catch (JsonException ex)
                {
                    _logger?.LogError(ex, $"Failed to parse capture response for order {request.OrderId}: {result}");
                    return Ok(new { success = true, paymentId = databasePaymentId, rawResponse = result });
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error in CaptureOrder for order {request?.OrderId ?? "unknown"}");
                return StatusCode(500, new { error = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpGet("order-details/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(string orderId)
        {
            try
            {
                if (string.IsNullOrEmpty(orderId))
                    return BadRequest(new { error = "OrderId is required" });

                return Ok(new
                {
                    orderId = orderId,
                    message = "Order details endpoint - implement if needed",
                    status = "PENDING"
                });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error getting order details for {orderId}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("success")]
        public IActionResult Success([FromQuery] string token, [FromQuery] string PayerID)
        {
            _logger?.LogInformation($"PayPal success callback: token={token}, PayerID={PayerID}");
            return Ok(new
            {
                message = "Payment successful",
                token = token,
                payerId = PayerID
            });
        }

        [HttpGet("cancel")]
        public IActionResult Cancel([FromQuery] string token)
        {
            _logger?.LogInformation($"PayPal cancel callback: token={token}");
            return Ok(new
            {
                message = "Payment cancelled",
                token = token
            });
        }
    }
}