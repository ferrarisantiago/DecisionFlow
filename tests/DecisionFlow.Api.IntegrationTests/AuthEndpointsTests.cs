using System.Net;
using System.Net.Http.Json;
using DecisionFlow.Api.DTOs.Auth;
using DecisionFlow.Api.IntegrationTests.Infrastructure;

namespace DecisionFlow.Api.IntegrationTests;

public class AuthEndpointsTests
{
    [Fact]
    public async Task Login_returns_jwt_and_user_payload_for_seeded_admin()
    {
        await using var factory = new DecisionFlowApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@local",
            Password = "Password123!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload!.AccessToken));
        Assert.Equal("admin@local", payload.User.Email);
        Assert.Equal("Admin", payload.User.Role);
    }
}
