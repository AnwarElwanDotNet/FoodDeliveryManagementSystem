using Azure;
using BL.Contract;
using BL.Dtos;
using DAL.UserModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Models;
using WebApi.Services;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IUserService _userService;
    private readonly IRefreshTokens _RefreshTokenService;
    private readonly IRefreshTokenRetriver _RefreshTokenRetriver;
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(
        TokenService tokenService,
        IUserService userService,
        IRefreshTokens refreshTokenService,
        IRefreshTokenRetriver refreshTokenRetriver,
        UserManager<ApplicationUser> userManager)
    {
        _tokenService = tokenService;
        _userService = userService;
        _RefreshTokenService = refreshTokenService;
        _RefreshTokenRetriver = refreshTokenRetriver;
        _userManager = userManager;
    }
    [Authorize]
    [HttpGet("debug")]
    public IActionResult Debug()
    {
        return Ok(new
        {
            IsAuth = User.Identity?.IsAuthenticated,
            Claims = User.Claims.Select(c => new { c.Type, c.Value })
        });
    }

    // ================= REGISTER =================
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserDto request)
    {
        var result = await _userService.RegisterAsync(request);

        if (!result.Success)
            return BadRequest(ApiResponse<bool>.Fail("Registration failed"));

        return Ok(ApiResponse<bool>.Ok(true, "User registered successfully"));
    }

    // ================= LOGIN =================
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var userResult = await _userService.LoginAsync(request);

        if (!userResult.Success)
            return Unauthorized(ApiResponse<string>.Unauthorized("Invalid credentials"));

        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            return Unauthorized(ApiResponse<string>.Unauthorized("Invalid credentials"));

        await _userManager.UpdateSecurityStampAsync(user);

        var isEmailConfirmed = await _userManager.IsEmailConfirmedAsync(user);

        if (!isEmailConfirmed)
            return Unauthorized(ApiResponse<string>.Unauthorized("Email not confirmed"));

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.Role, "User")
    };

        var accessToken = _tokenService.GenerateAccessToken(claims);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var storedToken = new RefreshTokenDto
        {
            Token = refreshToken,
            UserId = user.Id.ToString(),
            Expires = DateTime.UtcNow.AddDays(7),
            CurrentState = 1
        };

        await _RefreshTokenService.Refresh(storedToken);

        Response.Cookies.Append("RefreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = storedToken.Expires
        });

        return Ok(ApiResponse<object>.Ok(new
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        }, "Login successful"));
    }    // ================= REFRESH ACCESS TOKEN =================
    [HttpPost("RefreshAccessToken")]
    public async Task<IActionResult> RefreshAccessToken()
    {
        if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken))
            return Unauthorized(ApiResponse<string>.Unauthorized("No refresh token found"));

        var storedToken = await _RefreshTokenRetriver.GetByToken(refreshToken);

        if (storedToken == null ||
            storedToken.CurrentState == 2 ||
            storedToken.Expires < DateTime.UtcNow)
        {
            return Unauthorized(ApiResponse<string>.Unauthorized("Invalid or expired refresh token"));
        }

        var claims = await GetClimsById(storedToken.UserId);
        var newAccessToken = _tokenService.GenerateAccessToken(claims);

        Response.Cookies.Append("AccessToken", newAccessToken, new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            Expires = DateTime.UtcNow.AddMinutes(15)
        });

        return Ok(ApiResponse<string>.Ok(newAccessToken, "Token refreshed"));
    }

    // ================= REFRESH =================
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken))
            return Unauthorized(ApiResponse<string>.Unauthorized("No refresh token found"));

        var storedToken = await _RefreshTokenRetriver.GetByToken(refreshToken);

        if (storedToken == null ||
            storedToken.CurrentState == 2 ||
            storedToken.Expires < DateTime.UtcNow)
        {
            return Unauthorized(ApiResponse<string>.Unauthorized("Invalid or expired refresh token"));
        }

        var newRefreshToken = _tokenService.GenerateRefreshToken();

        var newRefreshDto = new RefreshTokenDto
        {
            Token = newRefreshToken,
            UserId = storedToken.Id.ToString(),
            Expires = DateTime.UtcNow.AddDays(7),
            CurrentState = 1
        };

        await _RefreshTokenService.Refresh(newRefreshDto);

        Response.Cookies.Append("RefreshToken", newRefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        return Ok(ApiResponse<string>.Ok(newRefreshToken, "Refresh token updated"));
    }

    // ================= LOGOUT =================
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _userService.LogoutAsync();

        Response.Cookies.Delete("RefreshToken");
        Response.Cookies.Delete("AccessToken");

        return Ok(ApiResponse<bool>.Ok(true, "Logged out successfully"));
    }

    // ================= FORGOT PASSWORD =================
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] string email)
    {
        await _userService.ForgotPasswordAsync(email);

        return Ok(ApiResponse<bool>.Ok(true, "If the email exists, a reset link has been sent."));
    }

    // ================= RESET PASSWORD =================
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
    {
        var result = await _userService.ResetPasswordAsync(model);

        if (!result)
            return BadRequest(ApiResponse<bool>.Fail("Password reset failed"));

        return Ok(ApiResponse<bool>.Ok(true, "Password reset successfully"));
    }

    // ================= ME =================
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = _userService.GetLoggedInUser();

        if (userId == Guid.Empty)
            return Unauthorized(ApiResponse<object>.Unauthorized("Unauthorized"));

        var user = await _userService.GetUserByIdAsync(userId.ToString());

        if (user == null)
            return NotFound(ApiResponse<object>.NotFound("User not found"));

        return Ok(ApiResponse<object>.Ok(user));
    }

    // ================= UPDATE PROFILE =================
    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] EditProfileDto model)
    {
        var result = await _userService.UpdateUserProfileAsync(model);

        if (!result)
            return BadRequest(ApiResponse<bool>.Fail("Profile update failed"));

        return Ok(ApiResponse<bool>.Ok(true, "Profile updated successfully"));
    }

    // ================= CHANGE EMAIL =================
    [Authorize]
    [HttpPost("change-email")]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailDto model)
    {
        var result = await _userService.ChangeEmailAsync(model);

        if (!result)
            return BadRequest(ApiResponse<bool>.Fail("Email change failed"));

        return Ok(ApiResponse<bool>.Ok(true, "Confirmation email sent"));
    }

    // ================= CHANGE PASSWORD =================
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        var result = await _userService.ChangePasswordAsync(model);

        if (!result)
            return BadRequest(ApiResponse<bool>.Fail("Password change failed"));

        return Ok(ApiResponse<bool>.Ok(true, "Password changed successfully"));
    }

    // ================= CONFIRM EMAIL =================
    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return NotFound(ApiResponse<bool>.NotFound("User not found"));

        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
            return BadRequest(ApiResponse<bool>.Fail("Email confirmation failed"));

        return Ok(ApiResponse<bool>.Ok(true, "Email confirmed successfully"));
    }

    // ================= CONFIRM EMAIL CHANGE =================
    
    [HttpGet("confirm-email-change")]
    public async Task<IActionResult> ConfirmEmailChange(string userId, string newEmail, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return NotFound(ApiResponse<bool>.NotFound("User not found"));

        newEmail = newEmail?.Trim().ToLower();
        token = Uri.UnescapeDataString(token);

        var result = await _userManager.ChangeEmailAsync(user, newEmail, token);

        if (!result.Succeeded)
            return BadRequest(ApiResponse<bool>.Fail("Email change failed"));

        user.UserName = newEmail;
        user.NormalizedUserName = newEmail.ToUpper();

        await _userManager.UpdateAsync(user);

        return Ok(ApiResponse<bool>.Ok(true, "Email changed successfully"));
    }
    // ================= HELPERS =================
    async Task<(Claim[], UserDto)> GetClims(string email)
    {
        var user = await _userService.GetUserByEmailAsync(email);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, "User")
        };

        return (claims, user);
    }

    async Task<Claim[]> GetClimsById(string userId)
    {
        var user = await _userService.GetUserByIdAsync(userId);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, "User")
        };

        return claims;
    }
}