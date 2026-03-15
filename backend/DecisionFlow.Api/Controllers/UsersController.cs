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

    [HttpGet("lookup")]
    [ProducesResponseType(typeof(IEnumerable<UserLookupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserLookupDto>>> GetUserLookup()
    {
        var users = await userManager.Users
            .AsNoTracking()
            .Where(x => x.IsActive)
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
                Role = mappedUser.Role,
                IsActive = mappedUser.IsActive
            });
        }

        return Ok(response);
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequestDto request)
    {
        if (!ApplicationRoles.All.Contains(request.Role))
        {
            ModelState.AddModelError(nameof(request.Role), "The selected role is invalid.");
            return ValidationProblem(ModelState);
        }

        var existingUser = await userManager.Users.AnyAsync(x => x.Email == request.Email);
        if (existingUser)
        {
            ModelState.AddModelError(nameof(request.Email), "A user with this email already exists.");
            return ValidationProblem(ModelState);
        }

        var user = new ApplicationUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            FullName = request.FullName.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        var roleResult = await userManager.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        return StatusCode(StatusCodes.Status201Created, await MapUserAsync(user));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    [HttpPut("{id}/role")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> UpdateRole(string id, [FromBody] UpdateUserRoleRequestDto request)
    {
        if (!ApplicationRoles.All.Contains(request.Role))
        {
            ModelState.AddModelError(nameof(request.Role), "The selected role is invalid.");
            return ValidationProblem(ModelState);
        }

        var user = await userManager.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (user is null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (string.Equals(currentUserId, user.Id, StringComparison.Ordinal))
        {
            ModelState.AddModelError(nameof(id), "You cannot change your own role.");
            return ValidationProblem(ModelState);
        }

        var existingRoles = await userManager.GetRolesAsync(user);
        if (existingRoles.Count > 0)
        {
            await userManager.RemoveFromRolesAsync(user, existingRoles);
        }

        var roleResult = await userManager.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        return Ok(await MapUserAsync(user));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    [HttpPost("{id}/deactivate")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> DeactivateUser(string id)
    {
        var user = await userManager.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (user is null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (string.Equals(currentUserId, user.Id, StringComparison.Ordinal))
        {
            ModelState.AddModelError(nameof(id), "You cannot deactivate your own account.");
            return ValidationProblem(ModelState);
        }

        user.IsActive = false;
        await userManager.UpdateAsync(user);

        return Ok(await MapUserAsync(user));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    [HttpPost("{id}/activate")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> ActivateUser(string id)
    {
        var user = await userManager.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (user is null)
        {
            return NotFound();
        }

        user.IsActive = true;
        await userManager.UpdateAsync(user);

        return Ok(await MapUserAsync(user));
    }

    private async Task<UserDto> MapUserAsync(ApplicationUser user)
    {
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
