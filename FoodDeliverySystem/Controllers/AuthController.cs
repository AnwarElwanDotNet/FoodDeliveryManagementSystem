using BL.ViewModels;
using DAL.UserModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    [Route("Auth")]
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // ================= CONFIRM EMAIL =================
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return BadRequest("Invalid request");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound("User not found");

            bool isNewlyConfirmed = false;

            if (!user.EmailConfirmed)
            {
                var result = await _userManager.ConfirmEmailAsync(user, token);

                if (!result.Succeeded)
                    return BadRequest("Invalid or expired token");

                isNewlyConfirmed = true;
            }

            TempData["Success"] = isNewlyConfirmed
                ? "Email confirmed successfully"
                : "Email already confirmed";

            var model = new WelcomeEmailViewModel
            {
                Name = user.FirstName,
                DashboardLink = Url.Action("Login", "Account", null, Request.Scheme)!
            };

            return View("~/Views/EmailTemplates/WelcomeEmail.cshtml", model);
        }

        [HttpGet("ConfirmEmailChange")]
        public async Task<IActionResult> ConfirmEmailChange(string userId, string newEmail, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(newEmail) ||
                string.IsNullOrWhiteSpace(token))
            {
                return BadRequest("Invalid request");
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound("User not found");

            newEmail = newEmail.Trim().ToLower();

            var result = await _userManager.ChangeEmailAsync(user, newEmail, token);

            if (!result.Succeeded)
                return BadRequest("Invalid or expired token");

            TempData["Success"] = "Email updated successfully. Please login again.";

            var model = new WelcomeEmailViewModel
            {
                Name = user.FirstName,
                DashboardLink = Url.Action("Login", "Account", null, Request.Scheme)!
            };

            return View("~/Views/EmailTemplates/WelcomeEmail.cshtml", model);
        }
    }
}