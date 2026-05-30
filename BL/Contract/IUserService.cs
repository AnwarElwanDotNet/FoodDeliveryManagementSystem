using BL.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IUserService
    {
        Task<UserResultDto> RegisterAsync(UserDto registerDto);

        Task<UserResultDto> LoginAsync(LoginDto loginDto);

        Task LogoutAsync();

        Task<UserDto?> GetUserByIdAsync(string userId);

        Task<UserDto?> GetUserByEmailAsync(string email);

        Task<IEnumerable<UserDto>> GetAllUsersAsync();

        Task<bool> UpdateUserProfileAsync(EditProfileDto model);
        Task<bool> ChangeEmailAsync(ChangeEmailDto model);
        Task<bool> ChangePasswordAsync(ChangePasswordDto model);
        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(ResetPasswordDto model);
        Guid GetLoggedInUser();
    }
}
