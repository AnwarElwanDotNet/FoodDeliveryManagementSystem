using BL.ViewModels;
using DAL.UserModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ui.Services;
namespace FoodDeliverySystem.Controllers
{
    [Route("Auth")]
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly GenericApiClient _apiClient;

        public AuthController(UserManager<ApplicationUser> userManager, GenericApiClient genericApiClient)
        {
            _userManager = userManager;
            _apiClient = genericApiClient;
        }

        // ================= CONFIRM EMAIL =================
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return BadRequest("Invalid request");

            var result = await _apiClient.GetAsync<bool>(
                $"api/auth/confirm-email?userId={Uri.EscapeDataString(userId)}&token={Uri.EscapeDataString(token)}"
            );

            TempData["Success"] = result
                ? "Email confirmed successfully"
                : "Invalid or expired link";

            return View("~/Views/EmailTemplates/WelcomeEmail.cshtml",
                new WelcomeEmailViewModel
                {
                    Name = "User",
                    DashboardLink = Url.Action("Login", "Account")!
                });
        }

        // ================= CONFIRM EMAIL CHANGE =================
        [HttpGet("ConfirmEmailChange")]
        public async Task<IActionResult> ConfirmEmailChange(string userId, string newEmail, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(newEmail) ||
                string.IsNullOrWhiteSpace(token))
                return BadRequest("Invalid request");

            var result = await _apiClient.GetAsync<bool>(
                $"api/auth/confirm-email-change?userId={userId}&newEmail={Uri.EscapeDataString(newEmail)}&token={Uri.EscapeDataString(token)}"
            );

            TempData["Success"] = result
                ? "Email updated successfully"
                : "Invalid or expired link";

            return View("~/Views/EmailTemplates/WelcomeEmail.cshtml",
                new WelcomeEmailViewModel
                {
                    Name = "User",
                    DashboardLink = Url.Action("Login", "Account")!
                });
        }

    }
}