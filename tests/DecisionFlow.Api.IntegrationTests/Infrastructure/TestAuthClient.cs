using System.Net.Http.Headers;
using System.Net.Http.Json;
using DecisionFlow.Api.DTOs.Auth;

namespace DecisionFlow.Api.IntegrationTests.Infrastructure;

internal static class TestAuthClient
{
    public static async Task<string> LoginAsAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = email,
            Password = password
        });

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        return payload?.AccessToken ?? throw new InvalidOperationException("Login did not return an access token.");
    }

    public static async Task<HttpClient> CreateAuthorizedClientAsync(
        DecisionFlowApiFactory factory,
        string email,
        string password)
    {
        var client = factory.CreateClient();
        var token = await LoginAsAsync(client, email, password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
