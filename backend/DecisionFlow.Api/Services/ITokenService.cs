using DecisionFlow.Api.DTOs.Auth;
using DecisionFlow.Api.Entities;

namespace DecisionFlow.Api.Services;

public interface ITokenService
{
    Task<LoginResponseDto> CreateTokenAsync(ApplicationUser user);
}
