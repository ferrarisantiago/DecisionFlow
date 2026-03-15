using System.Net;
using System.Net.Http.Json;
using DecisionFlow.Api.IntegrationTests.Infrastructure;

namespace DecisionFlow.Api.IntegrationTests;

public class ReportsEndpointsTests
{
    [Fact]
    public async Task Manager_can_access_dashboard_and_owner_reports()
    {
        await using var factory = new DecisionFlowApiFactory();
        using var client = await TestAuthClient.CreateAuthorizedClientAsync(factory, "manager@local", "Password123!");

        var dashboardResponse = await client.GetAsync("/api/reports/dashboard-summary?range=thisMonth");
        Assert.Equal(HttpStatusCode.OK, dashboardResponse.StatusCode);

        var dashboard = await dashboardResponse.Content.ReadFromJsonAsync<DashboardSummaryResponse>();
        Assert.NotNull(dashboard);
        Assert.False(string.IsNullOrWhiteSpace(dashboard!.WelcomeMessage));

        var ownersResponse = await client.GetAsync("/api/reports/owners?range=all");
        Assert.Equal(HttpStatusCode.OK, ownersResponse.StatusCode);

        var owners = await ownersResponse.Content.ReadFromJsonAsync<List<OwnerPerformanceResponse>>();
        Assert.NotNull(owners);
        Assert.NotEmpty(owners!);
    }

    private sealed class DashboardSummaryResponse
    {
        public string WelcomeMessage { get; set; } = string.Empty;
    }

    private sealed class OwnerPerformanceResponse
    {
        public string OwnerName { get; set; } = string.Empty;
        public int DecisionsAssigned { get; set; }
    }
}
