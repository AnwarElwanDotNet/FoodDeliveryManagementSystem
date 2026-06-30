using BL.Contract;
using BL.Dtos;
using BL.ViewModels;
using DAL.UserModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace WebApi.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailSender _emailSender;

        private readonly IRazorViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public UserService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            IHttpContextAccessor accessor,
            IRazorViewEngine viewEngine,
            ITempDataProvider tempDataProvider,
            IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = accessor;
            _emailSender = emailSender;

            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        // ================= RENDER VIEW TO HTML =================
        public async Task<string> RenderViewAsync(string viewPath, object model)
        {
            var httpContext = _httpContextAccessor.HttpContext ?? new DefaultHttpContext
            {
                RequestServices = _serviceProvider
            };

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor()
            );

            await using var sw = new StringWriter();

            // =========================
            // Normalize path to full MVC view path
            // =========================
            var fullPath = viewPath.StartsWith("~/") || viewPath.StartsWith("/")
                ? viewPath
                : $"~/Views/{viewPath}.cshtml";

            var viewResult = _viewEngine.GetView(
                executingFilePath: null,
                fullPath,
                isMainPage: true
            );

            if (!viewResult.Success || viewResult.View == null)
                throw new Exception($"View not found: {viewPath}");

            var viewData = new ViewDataDictionary(
                new EmptyModelMetadataProvider(),
                new ModelStateDictionary()
            )
            {
                Model = model
            };

            var tempData = new TempDataDictionary(
                actionContext.HttpContext,
                _tempDataProvider
            );

            var viewContext = new ViewContext(
                actionContext,
                viewResult.View,
                viewData,
                tempData,
                sw,
                new HtmlHelperOptions()
            );

            await viewResult.View.RenderAsync(viewContext);

            return sw.ToString();
        }
        public async Task<UserResultDto> RegisterAsync(UserDto registerDto)
        {
            if (registerDto == null)
                throw new ArgumentNullException(nameof(registerDto));

            var errors = new List<string>();

            // ================= NORMALIZE =================
            registerDto.Email = registerDto.Email?.Trim().ToLower();
            registerDto.Phone = registerDto.Phone?.Trim().Replace(" ", "").Replace("-", "");

            // ================= VALIDATION =================
            if (string.IsNullOrWhiteSpace(registerDto.Email))
                errors.Add("Email is required");

            if (string.IsNullOrWhiteSpace(registerDto.Password))
                errors.Add("Password is required");

            if (string.IsNullOrWhiteSpace(registerDto.Phone))
                errors.Add("Phone is required");

            if (string.IsNullOrWhiteSpace(registerDto.FirstName))
                errors.Add("First name is required");

            if (string.IsNullOrWhiteSpace(registerDto.LastName))
                errors.Add("Last name is required");

            if (errors.Any())
                return new UserResultDto { Success = false, Errors = errors };

            // ================= PASSWORD =================
            if (registerDto.Password.Length < 8 ||
                !Regex.IsMatch(registerDto.Password, @"[A-Z]") ||
                !Regex.IsMatch(registerDto.Password, @"[a-z]") ||
                !Regex.IsMatch(registerDto.Password, @"[0-9]") ||
                !Regex.IsMatch(registerDto.Password, @"[^a-zA-Z0-9]"))
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Weak password" }
                };
            }

            if (registerDto.Password != registerDto.ConfirmPassword)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Password mismatch" }
                };
            }

            // ================= EMAIL VALIDATION =================
            try
            {
                _ = new MailAddress(registerDto.Email);
            }
            catch
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Invalid email" }
                };
            }

            // ================= EXISTS CHECK =================
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Email already exists" }
                };
            }

            // ================= CREATE USER =================
            var user = new ApplicationUser
            {
                UserName = registerDto.Email,
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Phone = registerDto.Phone,
                EmailConfirmed = false
            };

            var createResult = await _userManager.CreateAsync(user, registerDto.Password);

            if (!createResult.Succeeded)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = createResult.Errors.Select(x => x.Description)
                };
            }

            // ================= ROLE =================
            if (!await _userManager.IsInRoleAsync(user, "User"))
                await _userManager.AddToRoleAsync(user, "User");

            // ================= BASE URL =================
            var baseUrl = _configuration["AppUrls:UiBaseUrl"];

            // ================= EMAIL CONFIRM =================
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var confirmUrl =
                $"{baseUrl}/Auth/ConfirmEmail?userId={user.Id}&token={Uri.EscapeDataString(token)}";

            var confirmHtml = await RenderViewAsync(
                "EmailTemplates/ConfirmEmail",
                new ConfirmEmailViewModel
                {
                    Name = user.FirstName,
                    Link = confirmUrl
                }
            );

            try
            {
                await _emailSender.SendEmailAsync(
                    user.Email!,
                    "Confirm Your Email",
                    confirmHtml
                );
            }
            catch (Exception ex)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Email failed: " + ex.Message }
                };
            }

            return new UserResultDto
            {
                Success = true,
                Message = "Check your email to confirm account"
            };
        }
        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
            var errors = new List<string>();

            // ================= NULL CHECK =================
            if (loginDto == null)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Login data is required" }
                };
            }

            // ================= NORMALIZE =================
            loginDto.Email = loginDto.Email?.Trim().ToLower();
            loginDto.Password = loginDto.Password?.Trim();

            // ================= VALIDATION =================
            if (string.IsNullOrWhiteSpace(loginDto.Email))
                errors.Add("Email is required");

            if (string.IsNullOrWhiteSpace(loginDto.Password))
                errors.Add("Password is required");

            if (errors.Any())
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = errors
                };
            }

            // ================= USER CHECK =================
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Invalid credentials" }
                };
            }

            if (!user.EmailConfirmed)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Email not confirmed" }
                };
            }

            // ================= PASSWORD CHECK =================
            var passwordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);

            if (!passwordValid)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Invalid credentials" }
                };
            }

            // ================= ROLES =================
            var roles = await _userManager.GetRolesAsync(user);

            // ================= SUCCESS RESPONSE =================
            return new UserResultDto
            {
                Success = true,
                Message = "Login successful",
                Token = null,
                Errors = null
            };
        }
        public async Task LogoutAsync()
            => await _signInManager.SignOutAsync();

        // ================= GET USER =================
        public async Task<UserDto?> GetUserByIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Phone = user.Phone ?? string.Empty,
                Role = roles.FirstOrDefault()
            };
        }
        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Phone = user.Phone ?? string.Empty,
                Role = roles.FirstOrDefault()
            };
        }
        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = _userManager.Users.ToList();

            var result = new List<UserDto>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);

                result.Add(new UserDto
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    FirstName = u.FirstName ?? string.Empty,
                    LastName = u.LastName ?? string.Empty,
                    Phone = u.Phone ?? string.Empty,
                    Role = roles.FirstOrDefault()
                });
            }

            return result;
        }
        public async Task<bool> UpdateUserProfileAsync(EditProfileDto model)
        {
            if (model == null || model.Id == Guid.Empty)
                return false;

            var user = await _userManager.FindByIdAsync(model.Id.ToString());

            if (user == null)
                return false;

            // ================= BASIC INFO ONLY =================
            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.Phone = model.Phone.Trim();

       
            // ================= SAVE =================
            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;
        }

        public async Task<bool> ChangeEmailAsync(ChangeEmailDto model)
        {
            if (model == null || model.Id == Guid.Empty)
                return false;

            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
                return false;

            var newEmail = model.NewEmail?.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(newEmail))
                return false;

            // نفس الإيميل
            if (user.Email?.ToLower() == newEmail)
                return false;

            // مستخدم موجود بالفعل
            var existingUser = await _userManager.FindByEmailAsync(newEmail);
            if (existingUser != null)
                return false;

            var token = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);

            var baseUrl = _configuration["AppUrls:UiBaseUrl"];

            if (string.IsNullOrEmpty(baseUrl))
                return false;

            var confirmUrl =
                $"{baseUrl}/Auth/ConfirmEmailChange?userId={user.Id}&newEmail={Uri.EscapeDataString(newEmail)}&token={Uri.EscapeDataString(token)}";

            var html = await RenderViewAsync(
                "EmailTemplates/ConfirmEmail",
                new ConfirmEmailViewModel
                {
                    Name = user.FirstName,
                    Link = confirmUrl
                }
            );

            _ = Task.Run(() =>
                _emailSender.SendEmailAsync(newEmail, "Confirm your new email", html)
            );

          

            return true;
        }
        public async Task<bool> ChangePasswordAsync(ChangePasswordDto model)
        {
            if (model == null || model.Id == Guid.Empty)
                return false;

            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
                return false;

            if (string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                string.IsNullOrWhiteSpace(model.NewPassword) ||
                string.IsNullOrWhiteSpace(model.ConfirmNewPassword))
                return false;

            var currentPassword = model.CurrentPassword.Trim();
            var newPassword = model.NewPassword.Trim();
            var confirmPassword = model.ConfirmNewPassword.Trim();

            if (newPassword != confirmPassword)
                return false;

            // 🔐 1. Verify current password using Identity ONLY (secure & recommended)
            var isCurrentPasswordValid = await _userManager.CheckPasswordAsync(user, currentPassword);

            if (!isCurrentPasswordValid)
            {
                // ❗ optional: increment failed access count (security hardening)
                await _userManager.AccessFailedAsync(user);

                return false;
            }

            // 🔐 2. Prevent weak redundancy: same password reuse
            if (await _userManager.CheckPasswordAsync(user, newPassword))
                return false;

            // 🔐 3. Change password using Identity flow (secure hash + security stamp update)
            var result = await _userManager.ChangePasswordAsync(
                user,
                currentPassword,
                newPassword
            );

            if (!result.Succeeded)
            {
                // optional: you can log errors here via ILogger (not Debug)
                return false;
            }

            // 🔐 4. Reset lockout / security state (best practice)
            await _userManager.ResetAccessFailedCountAsync(user);

            return true;
        }
        public Guid GetLoggedInUser()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(userId, out var id) ? id : Guid.Empty;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;

            email = email.Trim().ToLower();

            ApplicationUser? user;

            try
            {
                user = await _userManager.FindByEmailAsync(email);
            }
            catch
            {
                return true;
            }

            if (user == null)
                return true;

            string token;

            try
            {
                token = await _userManager.GeneratePasswordResetTokenAsync(user);
            }
            catch
            {
                return true;
            }

            var baseUrl = _configuration["AppUrls:UiBaseUrl"];

            if (string.IsNullOrWhiteSpace(baseUrl))
                return true;

            // ================= RESET LINK =================
            var resetUrl =
                $"{baseUrl}/Account/ResetPassword" +
                $"?email={Uri.EscapeDataString(user.Email!)}" +
                $"&token={Uri.EscapeDataString(token)}";

            string html;

            try
            {
                // ✅ الإيميل كله من الـ Template (النظيف)
                html = await RenderViewAsync(
                    "EmailTemplates/WelcomeResetPassword",
                    new ResetPasswordViewModel
                    {
                        Name = user.FirstName ?? "User",
                        Link = resetUrl
                    }
                );
            }
            catch
            {
                // ❌ fallback آمن جدًا (بدون HTML UI)
                html = $"Reset Password Link: {resetUrl}";
            }

            try
            {
                await _emailSender.SendEmailAsync(
                    user.Email!,
                    "Reset Your Password - FoodWaGon",
                    html
                );
            }
            catch
            {
                return true;
            }

            return true;
        }
        public async Task<bool> ResetPasswordAsync(ResetPasswordDto model)
        {
            if (model == null)
                return false;

            var email = model.Email?.Trim().ToLower();
            var token = model.Token?.Trim();
            var newPassword = model.NewPassword?.Trim();
            var confirmPassword = model.ConfirmNewPassword?.Trim();

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
                return false;

            if (newPassword != confirmPassword)
                return false;

            // 🔐 Find user
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return false;

            // 🔥 Security: check if password is same as old one
            if (await _userManager.CheckPasswordAsync(user, newPassword))
                return false;

            // 🔐 Reset password using Identity token system
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
            {
                // optional: log errors
                return false;
            }

            // 🔐 Extra security cleanup
            await _userManager.ResetAccessFailedCountAsync(user);

            return true;
        }
    }
}