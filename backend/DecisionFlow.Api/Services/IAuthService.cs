using System.Security.Claims;
using DecisionFlow.Api.DTOs.Auth;

namespace DecisionFlow.Api.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(string email, string password);
    Task<UserDto?> GetCurrentUserAsync(ClaimsPrincipal principal);
}
