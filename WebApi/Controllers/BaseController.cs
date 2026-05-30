using WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace Common.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult Success<T>(T data, string message = "Success")
        {
            return Ok(ApiResponse<T>.Ok(data, message));
        }

        protected IActionResult CreatedResponse<T>(T data)
        {
            return StatusCode(201, ApiResponse<T>.Created(data));
        }

        protected IActionResult Fail(string message)
        {
            return BadRequest(ApiResponse<string>.Fail(message));
        }

        protected IActionResult NotFoundResponse(string message)
        {
            return NotFound(ApiResponse<string>.NotFound(message));
        }
    }
}