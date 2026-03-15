using System.Security.Claims;
using DecisionFlow.Api.DTOs.Auth;
using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ITokenService tokenService) : IAuthService
{
    public async Task<LoginResponseDto?> LoginAsync(string email, string password)
    {
        var user = await userManager.Users.SingleOrDefaultAsync(x => x.Email == email);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            return null;
        }

        return await tokenService.CreateTokenAsync(user);
    }

    public async Task<UserDto?> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        var userId = userManager.GetUserId(principal);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var user = await userManager.Users.SingleOrDefaultAsync(x => x.Id == userId);
        if (user is null)
        {
            return null;
        }

        if (!user.IsActive)
        {
            return null;
        }

        var roles = await userManager.GetRolesAsync(user);

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Role = roles.FirstOrDefault() ?? string.Empty,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}
