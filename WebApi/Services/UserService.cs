using BL.Contract;
using BL.Dtos;
using DAL.UserModels;
using Microsoft.AspNetCore.Identity;
using System.Net.Mail;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace WebApi.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailSender _emailSender;

        public UserService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _httpContextAccessor = httpContextAccessor;
        }

        // ================= REGISTER =================
        public async Task<UserResultDto> RegisterAsync(UserDto registerDto)
        {
            if (registerDto == null)
                throw new ArgumentNullException(nameof(registerDto));

            var errors = new List<string>();

            registerDto.Email = registerDto.Email?.Trim().ToLower();
            registerDto.Phone = registerDto.Phone?.Trim().Replace(" ", "").Replace("-", "");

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

            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Email already exists" }
                };
            }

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

            await _userManager.AddToRoleAsync(user, "User");

            // ================= EMAIL (HTML comes already ready) =================
            var confirmUrl = $"https://yourfrontend.com/confirm-email?userId={user.Id}";

            await _emailSender.SendEmailAsync(
                user.Email!,
                "Confirm Your Email",
                $"Click here to confirm: {confirmUrl}"
            );

            return new UserResultDto
            {
                Success = true,
                Message = "Check your email to confirm account"
            };
        }

        // ================= LOGIN =================
        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
            if (string.IsNullOrWhiteSpace(loginDto.Email) ||
                string.IsNullOrWhiteSpace(loginDto.Password))
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Email and password are required" }
                };
            }

            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null)
                return new UserResultDto { Success = false };

            if (!user.EmailConfirmed)
            {
                return new UserResultDto
                {
                    Success = false,
                    Errors = new[] { "Email not confirmed" }
                };
            }

            var result = await _signInManager.PasswordSignInAsync(
                loginDto.Email,
                loginDto.Password,
                true,
                false);

            return new UserResultDto
            {
                Success = result.Succeeded
            };
        }

        // ================= LOGOUT =================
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
                Email = user.Email ?? "",
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                Phone = user.Phone ?? "",
                Role = roles.FirstOrDefault()
            };
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? "",
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                Phone = user.Phone ?? "",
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
                    Email = u.Email ?? "",
                    FirstName = u.FirstName ?? "",
                    LastName = u.LastName ?? "",
                    Phone = u.Phone ?? "",
                    Role = roles.FirstOrDefault()
                });
            }

            return result;
        }

        // ================= UPDATE PROFILE =================
        public async Task<bool> UpdateUserProfileAsync(EditProfileDto model)
        {
            if (model == null || model.Id == Guid.Empty)
                return false;

            var user = await _userManager.FindByIdAsync(model.Id.ToString());

            if (user == null)
                return false;

            user.FirstName = model.FirstName?.Trim() ?? user.FirstName;
            user.LastName = model.LastName?.Trim() ?? user.LastName;
            user.Phone = model.Phone?.Trim() ?? user.Phone;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;
        }

        // ================= GET LOGGED USER =================
        public Guid GetLoggedInUser()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(userId, out var id) ? id : Guid.Empty;
        }

        public async Task<bool> ChangeEmailAsync(ChangeEmailDto model)
        {
            if (model == null || model.Id == Guid.Empty)
                return false;

            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
                return false;

            var currentEmail = user.Email?.Trim().ToLower();
            var newEmail = model.NewEmail?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(newEmail))
                return false;

            if (currentEmail == newEmail)
                return false;

            var existingUser = await _userManager.FindByEmailAsync(newEmail);
            if (existingUser != null)
                return false;

            var setEmailResult = await _userManager.SetEmailAsync(user, newEmail);
            if (!setEmailResult.Succeeded)
                return false;

            user.UserName = newEmail;

            // 🔥 IMPORTANT FIXES
            user.EmailConfirmed = false; // (optional but logical in real systems)
            await _userManager.UpdateSecurityStampAsync(user);

            await _userManager.UpdateNormalizedEmailAsync(user);
            await _userManager.UpdateNormalizedUserNameAsync(user);

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;
        }


        public async Task<bool> ChangePasswordAsync(ChangePasswordDto model)
        {
            if (model == null || model.Id == Guid.Empty)
                return false;

            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
                return false;

            if (model.NewPassword != model.ConfirmNewPassword)
                return false;

            // 🔥 verify current password explicitly first
            var checkPassword = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);
            if (!checkPassword)
                return false;

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword
            );

            return result.Succeeded;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // don't reveal system info (security)

            email = email.Trim().ToLower();

            var user = await _userManager.FindByEmailAsync(email);

            // 🔐 Always return true (prevents email enumeration attack)
            if (user == null)
                return true;

            // Generate secure reset token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var request = _httpContextAccessor.HttpContext?.Request;

            var baseUrl = request != null
                ? $"{request.Scheme}://{request.Host}"
                : string.Empty;

            if (string.IsNullOrEmpty(baseUrl))
                return true;

            var resetUrl =
                $"{baseUrl}/Account/ResetPassword?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";

            var body = $@"
            <h2>Password Reset Request</h2>
            <p>Hello {user.FirstName},</p>
            <p>We received a request to reset your password.</p>
            <p>
                <a href='{resetUrl}'>Click here to reset your password</a>
            </p>
            <p>If you did not request this, you can safely ignore this email.</p>";

            try
            {
                await _emailSender.SendEmailAsync(
                    user.Email!,
                    "Reset Your Password",
                    body
                );
            }
            catch
            {
                // still return true (security best practice)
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

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return false;

            // 🔐 Prevent password reuse
            if (await _userManager.CheckPasswordAsync(user, newPassword))
                return false;

            // Reset password using Identity secure token system
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
                return false;

            // 🔐 Security cleanup
            await _userManager.ResetAccessFailedCountAsync(user);
            await _userManager.UpdateSecurityStampAsync(user);

            return true;
        }
    }
}