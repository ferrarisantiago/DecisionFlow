using System.Net;
using System.Net.Http.Json;
using DecisionFlow.Api.DTOs.Decisions;
using DecisionFlow.Api.Entities;
using DecisionFlow.Api.IntegrationTests.Infrastructure;

namespace DecisionFlow.Api.IntegrationTests;

public class DecisionsEndpointsTests
{
    [Fact]
    public async Task Manager_can_list_and_create_decisions()
    {
        await using var factory = new DecisionFlowApiFactory();
        using var client = await TestAuthClient.CreateAuthorizedClientAsync(factory, "manager@local", "Password123!");

        var meetings = await client.GetFromJsonAsync<List<MeetingLookupResponse>>("/api/meetings");
        var users = await client.GetFromJsonAsync<List<UserLookupResponse>>("/api/users/lookup");
        Assert.NotNull(meetings);
        Assert.NotNull(users);

        var meeting = meetings!.First();
        var owner = users!.First(user => user.Email == "contributor@local");

        var listResponse = await client.GetAsync("/api/decisions");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var createResponse = await client.PostAsJsonAsync("/api/decisions", new SaveDecisionRequestDto
        {
            MeetingId = meeting.Id,
            Title = "Phase 10 Decision",
            Description = "Decision created by integration test",
            OwnerId = owner.Id,
            Priority = DecisionPriority.High,
            Status = DecisionStatus.Open,
            DueDate = DateTime.UtcNow.AddDays(4),
            ImpactLevel = ImpactLevel.High
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdDecision = await createResponse.Content.ReadFromJsonAsync<DecisionDetailResponse>();
        Assert.NotNull(createdDecision);
        Assert.Equal("Phase 10 Decision", createdDecision!.Title);
        Assert.Equal(owner.Id, createdDecision.OwnerId);
    }

    private sealed class MeetingLookupResponse
    {
        public Guid Id { get; set; }
    }

    private sealed class UserLookupResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    private sealed class DecisionDetailResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
    }
}
