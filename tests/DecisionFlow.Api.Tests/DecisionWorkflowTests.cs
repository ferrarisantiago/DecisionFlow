using DecisionFlow.Api.Controllers;
using DecisionFlow.Api.Entities;

namespace DecisionFlow.Api.Tests;

public class DecisionWorkflowTests
{
    [Fact]
    public void IsOverdue_returns_true_for_past_due_non_terminal_decision()
    {
        var decision = BuildDecision(DateTime.UtcNow.AddHours(-2), DecisionStatus.Open);

        Assert.True(DecisionsController.IsOverdue(decision));
        Assert.Equal(DecisionStatus.Overdue, DecisionsController.GetEffectiveStatus(decision));
    }

    [Fact]
    public void IsOverdue_returns_false_for_completed_decision()
    {
        var decision = BuildDecision(DateTime.UtcNow.AddDays(-3), DecisionStatus.Completed);

        Assert.False(DecisionsController.IsOverdue(decision));
        Assert.Equal(DecisionStatus.Completed, DecisionsController.GetEffectiveStatus(decision));
    }

    [Fact]
    public void GetEffectiveStatus_keeps_non_overdue_status_when_due_date_is_in_future()
    {
        var decision = BuildDecision(DateTime.UtcNow.AddDays(2), DecisionStatus.Blocked);

        Assert.Equal(DecisionStatus.Blocked, DecisionsController.GetEffectiveStatus(decision));
    }

    private static Decision BuildDecision(DateTime dueDate, DecisionStatus status)
    {
        return new Decision
        {
            Id = Guid.NewGuid(),
            MeetingId = Guid.NewGuid(),
            Title = "Decision",
            Description = "Decision test item",
            OwnerId = "owner-1",
            Priority = DecisionPriority.High,
            Status = status,
            DueDate = dueDate,
            ImpactLevel = ImpactLevel.Medium,
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };
    }
}
