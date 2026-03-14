using DecisionFlow.Api.Auth;
using DecisionFlow.Api.DTOs.Auth;
using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController(UserManager<ApplicationUser> userManager) : ControllerBase
{
    [Authorize(Roles = ApplicationRoles.Admin)]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        var users = await userManager.Users
            .AsNoTracking()
            .OrderBy(x => x.Email)
            .ToListAsync();

        var response = new List<UserDto>();
        foreach (var user in users)
        {
            response.Add(await MapUserAsync(user));
        }

        return Ok(response);
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(IEnumerable<UserLookupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserLookupDto>>> GetUserLookup()
    {
        var users = await userManager.Users
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .ToListAsync();

        var response = new List<UserLookupDto>();
        foreach (var user in users)
        {
            var mappedUser = await MapUserAsync(user);
            response.Add(new UserLookupDto
            {
                Id = mappedUser.Id,
                Email = mappedUser.Email,
                FullName = mappedUser.FullName,
                Role = mappedUser.Role
            });
        }

        return Ok(response);
    }

    private async Task<UserDto> MapUserAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Role = roles.FirstOrDefault() ?? string.Empty
        };
    }
}
