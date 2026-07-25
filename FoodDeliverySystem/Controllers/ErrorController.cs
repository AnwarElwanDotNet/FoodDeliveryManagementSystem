using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        [Route("Error")]
        public IActionResult Index(string? message, int? statusCode = null)
        {
            // fallback message آمن
            var safeMessage = string.IsNullOrWhiteSpace(message)
                ? "Something went wrong. Please try again later."
                : message;

            ViewBag.Message = safeMessage;
            ViewBag.StatusCode = statusCode ?? 500;

            return View();
        }
    }
}