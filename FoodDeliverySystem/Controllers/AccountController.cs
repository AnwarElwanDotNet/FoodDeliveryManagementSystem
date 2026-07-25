using BL.Contract;
using BL.Dtos;
using FoodDeliverySystem.Models;
using FoodDeliverySystem.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using Ui.Services;
namespace FoodDeliverySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly GenericApiClient _apiClient;
        private readonly CurrentUserService _currentUserService;
        private readonly IUserService _userService;

        public AccountController(GenericApiClient apiClient, CurrentUserService currentUserService, IUserService userService)
        {
            _apiClient = apiClient;
            _currentUserService = currentUserService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        // ================= REGISTER PAGE =================
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto user)
        {
            if (!ModelState.IsValid)
                return View(user);

            // ================= 1️⃣ CALL API LOGIN =================
            var apiResult = await _apiClient.PostAsync<LoginApiModel>("api/auth/login", user);

            if (apiResult == null || string.IsNullOrEmpty(apiResult.AccessToken))
            {
                ModelState.AddModelError(string.Empty, "Token generation failed.");
                return View(user);
            }

            // ================= 2️⃣ GET USER FROM DB =================
            var dbUser = await _userService.GetUserByEmailAsync(user.Email);

            if (dbUser == null)
            {
                ModelState.AddModelError(string.Empty, "User not found.");
                return View(user);
            }

            // ================= 3️⃣ STORE JWT (FIXED - SINGLE SOURCE OF TRUTH) =================

            HttpContext.Items["AccessToken"] = apiResult.AccessToken;

            // (2) Access Token Cookie
            Response.Cookies.Append("AccessToken", apiResult.AccessToken, new CookieOptions
            {
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(30)
            });

            // (3) Refresh Token Cookie
            Response.Cookies.Append("RefreshToken", apiResult.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            var uiLoginResult = await _userService.LoginAsync(user);

            if (!uiLoginResult.Success)
            {
                ModelState.AddModelError(string.Empty, "UI Login session failed to initialize.");
                return View(user);
            }

            // ================= 4️⃣ ROLE REDIRECT =================
            if (!string.IsNullOrEmpty(dbUser.Role) && dbUser.Role.ToLower() == "admin")
            {
                return RedirectToRoute(new
                {
                    area = "admin",
                    controller = "Home",
                    action = "Index"
                });
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _apiClient.PostAsync<UserResultDto>("api/auth/register", model);

            if (result == null || !result.Success)
            {
                ModelState.AddModelError("", "Registration failed");
                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }

        public async Task<IActionResult> Logout()
        {
            await _userService.LogoutAsync();

            Response.Cookies.Delete("AccessToken");
            Response.Cookies.Delete("RefreshToken");

            return RedirectToAction(nameof(Login));
        }

        // ================= PROFILE =================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _currentUserService.GetCurrentUserAsync();
            if (user == null)
                return Unauthorized();

            return View(user);
        }

        // ================= EDIT PROFILE =================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _currentUserService.GetCurrentUserAsync();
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

            var token = Request.Cookies["AccessToken"];
            Debug.WriteLine("UI TOKEN = " + token);

            var result = await _apiClient.PutAsync<bool>("api/auth/profile", model);

            if (!result)
            {
                ModelState.AddModelError("", "Update failed");
                return View(model);
            }

            return RedirectToAction(nameof(Profile));
        }

        // ================= CHANGE EMAIL =================
        [Authorize]
        [HttpGet]
        public IActionResult ChangeEmail() => View();

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangeEmail(ChangeEmailDto model)
        {
            model.Id = _userService.GetLoggedInUser();

            var result = await _apiClient.PostAsync<bool>("api/auth/change-email", model);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to send email change request");
                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }

        // ================= CHANGE PASSWORD =================
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword() => View();

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
        {
            model.Id = _currentUserService.GetCurrentUserId();

            var result = await _apiClient.PostAsync<bool>("api/auth/change-password", model);

            if (!result)
            {
                ModelState.AddModelError("", "Password change failed");
                return View(model);
            }

            return RedirectToAction(nameof(Profile));
        }

        // ================= FORGOT PASSWORD =================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model)
        {
            await _apiClient.PostAsync<bool>("api/auth/forgot-password", model.Email);

            return RedirectToAction(nameof(Login));
        }

        // ================= RESET PASSWORD =================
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
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            var result = await _apiClient.PostAsync<bool>("api/auth/reset-password", model);

            if (!result)
            {
                ModelState.AddModelError("", "Reset failed");
                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }



    }
}