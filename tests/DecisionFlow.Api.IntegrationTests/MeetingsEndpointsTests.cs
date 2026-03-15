using System.Net;
using System.Net.Http.Json;
using DecisionFlow.Api.DTOs.Meetings;
using DecisionFlow.Api.IntegrationTests.Infrastructure;

namespace DecisionFlow.Api.IntegrationTests;

public class MeetingsEndpointsTests
{
    [Fact]
    public async Task Manager_can_list_and_create_meetings()
    {
        await using var factory = new DecisionFlowApiFactory();
        using var client = await TestAuthClient.CreateAuthorizedClientAsync(factory, "manager@local", "Password123!");

        var existingUsers = await client.GetFromJsonAsync<List<UserLookupResponse>>("/api/users/lookup");
        Assert.NotNull(existingUsers);
        var organizer = Assert.Single(existingUsers!, user => user.Email == "manager@local");

        var listResponse = await client.GetAsync("/api/meetings");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var createResponse = await client.PostAsJsonAsync("/api/meetings", new SaveMeetingRequestDto
        {
            Title = "Phase 10 Meeting",
            Description = "Meeting created by integration test",
            MeetingDate = DateTime.UtcNow.AddDays(7),
            OrganizerId = organizer.Id
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdMeeting = await createResponse.Content.ReadFromJsonAsync<MeetingDetailResponse>();
        Assert.NotNull(createdMeeting);
        Assert.Equal("Phase 10 Meeting", createdMeeting!.Title);
        Assert.Equal(organizer.Id, createdMeeting.OrganizerId);
    }

    private sealed class UserLookupResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    private sealed class MeetingDetailResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string OrganizerId { get; set; } = string.Empty;
    }
}
