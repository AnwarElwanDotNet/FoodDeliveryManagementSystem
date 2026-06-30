using BL.Contract;
using BL.Dtos;
using System.Security.Claims;

public class CurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUserService _userService;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor, IUserService userService)
    {
        _httpContextAccessor = httpContextAccessor;
        _userService = userService;
    }

   

    public Guid GetCurrentUserId()
    {
        var userId = _httpContextAccessor.HttpContext?.User?
            .FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userId, out var id) ? id : Guid.Empty;
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        var userId = _userService.GetLoggedInUser();
        if (userId == Guid.Empty)
            return null;

        return await _userService.GetUserByIdAsync(userId.ToString());
    }
}