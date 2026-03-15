using System.Security.Claims;
using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Reports;
using DecisionFlow.Api.Entities;
using DecisionFlow.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Tests;

public class ReportingServiceTests
{
    [Fact]
    public async Task GetOwnerPerformanceAsync_calculates_completion_overdue_and_blocked_counts()
    {
        await using var dbContext = CreateContext();
        var owner = CreateUser("owner-1", "owner@local", "Owner One");
        var meeting = CreateMeeting(owner.Id);

        dbContext.Users.Add(owner);
        dbContext.Meetings.Add(meeting);
        dbContext.Decisions.AddRange(
            CreateDecision(meeting.Id, owner.Id, "Completed", DecisionStatus.Completed, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(-2)),
            CreateDecision(meeting.Id, owner.Id, "Overdue", DecisionStatus.InProgress, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-1)),
            CreateDecision(meeting.Id, owner.Id, "Blocked", DecisionStatus.Blocked, DateTime.UtcNow.AddDays(3), DateTime.UtcNow.AddDays(-1)));
        await dbContext.SaveChangesAsync();

        var service = new ReportingService(dbContext);

        var performance = await service.GetOwnerPerformanceAsync(new ReportDateRangeQueryDto { Range = "all" });
        var ownerMetrics = Assert.Single(performance);

        Assert.Equal("Owner One", ownerMetrics.OwnerName);
        Assert.Equal(3, ownerMetrics.DecisionsAssigned);
        Assert.Equal(1, ownerMetrics.CompletedCount);
        Assert.Equal(1, ownerMetrics.OverdueCount);
        Assert.Equal(1, ownerMetrics.BlockedCount);
        Assert.Equal(33.3, ownerMetrics.CompletionRate);
    }

    [Fact]
    public async Task GetAccountabilitySummaryAsync_aggregates_owner_metrics()
    {
        await using var dbContext = CreateContext();
        var ownerA = CreateUser("owner-a", "a@local", "Owner A");
        var ownerB = CreateUser("owner-b", "b@local", "Owner B");
        var meeting = CreateMeeting(ownerA.Id);

        dbContext.Users.AddRange(ownerA, ownerB);
        dbContext.Meetings.Add(meeting);
        dbContext.Decisions.AddRange(
            CreateDecision(meeting.Id, ownerA.Id, "Done", DecisionStatus.Completed, DateTime.UtcNow.AddDays(-4), DateTime.UtcNow.AddDays(-1)),
            CreateDecision(meeting.Id, ownerA.Id, "Late", DecisionStatus.Open, DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddDays(-1)),
            CreateDecision(meeting.Id, ownerB.Id, "Blocked", DecisionStatus.Blocked, DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(-1)));
        await dbContext.SaveChangesAsync();

        var service = new ReportingService(dbContext);

        var summary = await service.GetAccountabilitySummaryAsync(new ReportDateRangeQueryDto { Range = "all" });

        Assert.Equal(2, summary.OwnersWithAssignments);
        Assert.Equal(3, summary.DecisionsAssigned);
        Assert.Equal(1, summary.OverdueDecisions);
        Assert.Equal(1, summary.BlockedDecisions);
        Assert.Equal(25, summary.AverageCompletionRate);
    }

    [Fact]
    public async Task GetCompletionTrendAsync_counts_completed_decisions_in_requested_window()
    {
        await using var dbContext = CreateContext();
        var owner = CreateUser("owner-1", "owner@local", "Owner One");
        var meeting = CreateMeeting(owner.Id);
        var startDate = DateTime.UtcNow.Date.AddDays(-6);

        dbContext.Users.Add(owner);
        dbContext.Meetings.Add(meeting);
        dbContext.Decisions.AddRange(
            CreateDecision(meeting.Id, owner.Id, "Completed A", DecisionStatus.Completed, startDate.AddDays(1), startDate.AddDays(1).AddHours(8)),
            CreateDecision(meeting.Id, owner.Id, "Completed B", DecisionStatus.Completed, startDate.AddDays(4), startDate.AddDays(4).AddHours(9)),
            CreateDecision(meeting.Id, owner.Id, "Open", DecisionStatus.Open, startDate.AddDays(5), startDate.AddDays(5).AddHours(10)));
        await dbContext.SaveChangesAsync();

        var service = new ReportingService(dbContext);

        var trend = await service.GetCompletionTrendAsync(new ReportDateRangeQueryDto
        {
            Range = "custom",
            StartDate = startDate,
            EndDate = startDate.AddDays(6)
        });

        Assert.True(trend.Count >= 7);
        Assert.Equal(2, trend.Sum(point => point.CompletedCount));
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new ApplicationDbContext(options);
    }

    private static ApplicationUser CreateUser(string id, string email, string fullName)
    {
        return new ApplicationUser
        {
            Id = id,
            UserName = email,
            Email = email,
            FullName = fullName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-20),
            EmailConfirmed = true
        };
    }

    private static Meeting CreateMeeting(string organizerId)
    {
        return new Meeting
        {
            Id = Guid.NewGuid(),
            Title = "Test meeting",
            Description = "Reporting test meeting",
            MeetingDate = DateTime.UtcNow.AddDays(-2),
            OrganizerId = organizerId,
            CreatedAt = DateTime.UtcNow.AddDays(-10),
            UpdatedAt = DateTime.UtcNow.AddDays(-2)
        };
    }

    private static Decision CreateDecision(
        Guid meetingId,
        string ownerId,
        string title,
        DecisionStatus status,
        DateTime dueDate,
        DateTime updatedAt)
    {
        return new Decision
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            Title = title,
            Description = $"{title} description",
            OwnerId = ownerId,
            Priority = DecisionPriority.High,
            Status = status,
            DueDate = dueDate,
            ImpactLevel = ImpactLevel.High,
            CreatedAt = updatedAt.AddDays(-2),
            UpdatedAt = updatedAt
        };
    }
}
