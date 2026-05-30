using BL.Contract;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // ================= LOGIN =================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _userService.LoginAsync(model);

            if (!result.Success)
            {
                AddErrors(result.Errors, "Invalid login attempt");
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        // ================= REGISTER =================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _userService.RegisterAsync(model);

            if (!result.Success)
            {
                AddErrors(result.Errors);
                return View(model);
            }

            TempData["Success"] = "Registration successful! Please confirm your email.";
            return RedirectToAction(nameof(Login));
        }

        // ================= LOGOUT =================
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _userService.LogoutAsync();
            return RedirectToAction(nameof(Login));
        }

        // ================= PROFILE =================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
                return Unauthorized();

            return View(user);
        }

        // ================= EDIT PROFILE =================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
                return Unauthorized();

            return View(new EditProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.Phone
            });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _userService.UpdateUserProfileAsync(model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Unable to update profile");
                return View(model);
            }

            TempData["Success"] = "Profile updated successfully";
            return RedirectToAction(nameof(Profile));
        }

        // ================= CHANGE EMAIL =================
        [Authorize]
        [HttpGet]
        public IActionResult ChangeEmail() => View();
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeEmail(ChangeEmailDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = _userService.GetLoggedInUser();

            if (model.Id == Guid.Empty)
                return Unauthorized();

            var result = await _userService.ChangeEmailAsync(model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to send email confirmation link");
                return View(model);
            }

            TempData["Success"] = "We sent a confirmation link to your new email. Please log in again after confirming.";

            return RedirectToAction(nameof(Login));
        }

        // ================= CHANGE PASSWORD =================
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword() => View();

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = _userService.GetLoggedInUser();

            if (model.Id == Guid.Empty)
                return Unauthorized();

            var result = await _userService.ChangePasswordAsync(model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to change password");
                return View(model);
            }

            TempData["Success"] = "Password changed successfully";
            return RedirectToAction(nameof(Profile));
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _userService.ForgotPasswordAsync(model.Email);

            // مهم: دايمًا نفس الرسالة عشان الأمان (مينفعش نكشف إذا الإيميل موجود ولا لا)
            TempData["Success"] = "If this email exists, a reset link has been sent.";

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
                return BadRequest();

            return View(new ResetPasswordDto
            {
                Token = token,
                Email = email
            });
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _userService.ResetPasswordAsync(model);

            if (!result)
            {
                ModelState.AddModelError("", "Invalid or expired token");
                return View(model);
            }

            TempData["Success"] = "Password reset successfully";
            return RedirectToAction(nameof(Login));
        }

        // ================= HELPERS =================
        private async Task<UserDto?> GetCurrentUserAsync()
        {
            var userId = _userService.GetLoggedInUser();
            if (userId == Guid.Empty)
                return null;

            return await _userService.GetUserByIdAsync(userId.ToString());
        }

        private void AddErrors(IEnumerable<string>? errors, string fallback = "")
        {
            if (errors != null && errors.Any())
            {
                foreach (var error in errors)
                    ModelState.AddModelError(string.Empty, error);
            }
            else if (!string.IsNullOrEmpty(fallback))
            {
                ModelState.AddModelError(string.Empty, fallback);
            }
        }
    }
}