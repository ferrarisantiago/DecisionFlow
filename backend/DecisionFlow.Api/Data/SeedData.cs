using DecisionFlow.Api.Auth;
using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Data;

public static class SeedData
{
    private static readonly SemaphoreSlim InitializationLock = new(1, 1);

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        await InitializationLock.WaitAsync();
        try
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.EnsureCreatedAsync();

            foreach (var role in ApplicationRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var usersToSeed = new[]
            {
                new DemoUser("admin@local", "Password123!", "Avery Admin", ApplicationRoles.Admin),
                new DemoUser("manager@local", "Password123!", "Morgan Manager", ApplicationRoles.Manager),
                new DemoUser("contributor@local", "Password123!", "Casey Contributor", ApplicationRoles.Contributor),
                new DemoUser("viewer@local", "Password123!", "Taylor Viewer", ApplicationRoles.Viewer)
            };

            var seededUsers = new Dictionary<string, ApplicationUser>();

            foreach (var demoUser in usersToSeed)
            {
                var existingUser = await userManager.Users.FirstOrDefaultAsync(x => x.Email == demoUser.Email);

                if (existingUser is null)
                {
                    existingUser = new ApplicationUser
                    {
                        UserName = demoUser.Email,
                        Email = demoUser.Email,
                        FullName = demoUser.FullName,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        EmailConfirmed = true
                    };

                    var createResult = await userManager.CreateAsync(existingUser, demoUser.Password);
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join("; ", createResult.Errors.Select(x => x.Description));
                        throw new InvalidOperationException($"Unable to create demo user {demoUser.Email}: {errors}");
                    }
                }
                else if (existingUser.FullName != demoUser.FullName || !existingUser.IsActive || existingUser.CreatedAt == default)
                {
                    existingUser.FullName = demoUser.FullName;
                    existingUser.IsActive = true;
                    if (existingUser.CreatedAt == default)
                    {
                        existingUser.CreatedAt = DateTime.UtcNow;
                    }
                    await userManager.UpdateAsync(existingUser);
                }

                var existingRoles = await userManager.GetRolesAsync(existingUser);
                if (!existingRoles.Contains(demoUser.Role))
                {
                    if (existingRoles.Count > 0)
                    {
                        await userManager.RemoveFromRolesAsync(existingUser, existingRoles);
                    }

                    await userManager.AddToRoleAsync(existingUser, demoUser.Role);
                }

                seededUsers[demoUser.Role] = existingUser;
            }

            if (!await context.Meetings.AnyAsync())
            {
            var kickoffMeeting = new Meeting
            {
                Id = Guid.NewGuid(),
                Title = "Q2 Product Steering Committee",
                Description = "Review rollout risks, staffing, launch sequencing, and decision owners for the next release window.",
                MeetingDate = DateTime.UtcNow.AddDays(2).Date.AddHours(1),
                OrganizerId = seededUsers[ApplicationRoles.Manager].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };

            var retrospectiveMeeting = new Meeting
            {
                Id = Guid.NewGuid(),
                Title = "Pilot Readiness Review",
                Description = "Unblock delivery dependencies, close launch gaps, and prepare the implementation pilot.",
                MeetingDate = DateTime.UtcNow.AddDays(-8).Date.AddHours(15),
                OrganizerId = seededUsers[ApplicationRoles.Admin].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-26),
                UpdatedAt = DateTime.UtcNow.AddDays(-8)
            };

            var governanceMeeting = new Meeting
            {
                Id = Guid.NewGuid(),
                Title = "Governance Reporting Sync",
                Description = "Validate KPI definitions, reporting cadence, and executive dashboard updates.",
                MeetingDate = DateTime.UtcNow.AddDays(11).Date.AddHours(16),
                OrganizerId = seededUsers[ApplicationRoles.Manager].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            };

            var meetings = new[] { kickoffMeeting, retrospectiveMeeting, governanceMeeting };

            var participants = meetings
                .SelectMany(meeting => new[]
                {
                    new MeetingParticipant
                    {
                        Id = Guid.NewGuid(),
                        MeetingId = meeting.Id,
                        UserId = seededUsers[ApplicationRoles.Admin].Id
                    },
                    new MeetingParticipant
                    {
                        Id = Guid.NewGuid(),
                        MeetingId = meeting.Id,
                        UserId = seededUsers[ApplicationRoles.Manager].Id
                    },
                    new MeetingParticipant
                    {
                        Id = Guid.NewGuid(),
                        MeetingId = meeting.Id,
                        UserId = seededUsers[ApplicationRoles.Contributor].Id
                    },
                    new MeetingParticipant
                    {
                        Id = Guid.NewGuid(),
                        MeetingId = meeting.Id,
                        UserId = seededUsers[ApplicationRoles.Viewer].Id
                    }
                })
                .ToArray();

            var launchDecision = new Decision
            {
                Id = Guid.NewGuid(),
                MeetingId = kickoffMeeting.Id,
                Title = "Approve phased enterprise launch",
                Description = "Proceed with the phased launch for the enterprise approvals module with weekly rollout checkpoints.",
                Priority = DecisionPriority.Critical,
                Status = DecisionStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddDays(-18),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                OwnerId = seededUsers[ApplicationRoles.Contributor].Id,
                DueDate = DateTime.UtcNow.AddDays(-1),
                ImpactLevel = ImpactLevel.High
            };

            var trainingDecision = new Decision
            {
                Id = Guid.NewGuid(),
                MeetingId = kickoffMeeting.Id,
                Title = "Prepare pilot training materials",
                Description = "Prepare manager training materials and facilitator notes before the first customer pilot.",
                Priority = DecisionPriority.High,
                Status = DecisionStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                OwnerId = seededUsers[ApplicationRoles.Manager].Id,
                DueDate = DateTime.UtcNow.AddDays(3),
                ImpactLevel = ImpactLevel.Medium
            };

            var blockedDecision = new Decision
            {
                Id = Guid.NewGuid(),
                MeetingId = retrospectiveMeeting.Id,
                Title = "Resolve identity provider contract gap",
                Description = "Finalize the identity provider contract terms before tenant onboarding can proceed.",
                Priority = DecisionPriority.Critical,
                Status = DecisionStatus.Blocked,
                CreatedAt = DateTime.UtcNow.AddDays(-12),
                UpdatedAt = DateTime.UtcNow.AddDays(-8),
                OwnerId = seededUsers[ApplicationRoles.Admin].Id,
                DueDate = DateTime.UtcNow.AddDays(4),
                ImpactLevel = ImpactLevel.High
            };

            var completedDecision = new Decision
            {
                Id = Guid.NewGuid(),
                MeetingId = retrospectiveMeeting.Id,
                Title = "Approve support escalation model",
                Description = "Approve the cross-functional support model for pilot incidents and executive escalation.",
                Priority = DecisionPriority.Medium,
                Status = DecisionStatus.Completed,
                CreatedAt = DateTime.UtcNow.AddDays(-24),
                UpdatedAt = DateTime.UtcNow.AddDays(-6),
                OwnerId = seededUsers[ApplicationRoles.Manager].Id,
                DueDate = DateTime.UtcNow.AddDays(-7),
                ImpactLevel = ImpactLevel.Medium
            };

            var reportingDecision = new Decision
            {
                Id = Guid.NewGuid(),
                MeetingId = governanceMeeting.Id,
                Title = "Publish portfolio health dashboard",
                Description = "Release the internal KPI dashboard for meetings, decisions, delays, and ownership views.",
                Priority = DecisionPriority.High,
                Status = DecisionStatus.Completed,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                OwnerId = seededUsers[ApplicationRoles.Contributor].Id,
                DueDate = DateTime.UtcNow.AddDays(-1),
                ImpactLevel = ImpactLevel.High
            };

            var actionTasks = new[]
            {
                new ActionTaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Confirm launch checklist owners",
                    Status = "Pending",
                    DecisionId = launchDecision.Id,
                    AssignedToId = seededUsers[ApplicationRoles.Contributor].Id,
                    DueDateUtc = DateTime.UtcNow.AddDays(3)
                },
                new ActionTaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Draft pilot briefing deck",
                    Status = "Pending",
                    DecisionId = trainingDecision.Id,
                    AssignedToId = seededUsers[ApplicationRoles.Manager].Id,
                    DueDateUtc = DateTime.UtcNow.AddDays(5)
                },
                new ActionTaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Confirm legal review path",
                    Status = "In Progress",
                    DecisionId = blockedDecision.Id,
                    AssignedToId = seededUsers[ApplicationRoles.Admin].Id,
                    DueDateUtc = DateTime.UtcNow.AddDays(2)
                }
            };

            var comments = new[]
            {
                new DecisionComment
                {
                    Id = Guid.NewGuid(),
                    DecisionId = launchDecision.Id,
                    UserId = seededUsers[ApplicationRoles.Manager].Id,
                    Comment = "Please confirm the launch dependencies before the steering update.",
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new DecisionComment
                {
                    Id = Guid.NewGuid(),
                    DecisionId = trainingDecision.Id,
                    UserId = seededUsers[ApplicationRoles.Contributor].Id,
                    Comment = "Draft outline is in progress and will be reviewed with enablement this week.",
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new DecisionComment
                {
                    Id = Guid.NewGuid(),
                    DecisionId = blockedDecision.Id,
                    UserId = seededUsers[ApplicationRoles.Admin].Id,
                    Comment = "Waiting on vendor redlines before we can unblock procurement.",
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new DecisionComment
                {
                    Id = Guid.NewGuid(),
                    DecisionId = reportingDecision.Id,
                    UserId = seededUsers[ApplicationRoles.Manager].Id,
                    Comment = "Dashboard draft is ready for stakeholder review.",
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                }
            };

            var historyEntries = new[]
            {
                new DecisionHistory
                {
                    Id = Guid.NewGuid(),
                    DecisionId = launchDecision.Id,
                    ChangedBy = seededUsers[ApplicationRoles.Manager].Id,
                    FieldChanged = "Priority",
                    OldValue = "High",
                    NewValue = "Critical",
                    ChangedAt = DateTime.UtcNow.AddDays(-3)
                },
                new DecisionHistory
                {
                    Id = Guid.NewGuid(),
                    DecisionId = launchDecision.Id,
                    ChangedBy = seededUsers[ApplicationRoles.Manager].Id,
                    FieldChanged = "Status",
                    OldValue = "Open",
                    NewValue = "InProgress",
                    ChangedAt = DateTime.UtcNow.AddDays(-2)
                },
                new DecisionHistory
                {
                    Id = Guid.NewGuid(),
                    DecisionId = trainingDecision.Id,
                    ChangedBy = seededUsers[ApplicationRoles.Admin].Id,
                    FieldChanged = "Owner",
                    OldValue = seededUsers[ApplicationRoles.Admin].FullName,
                    NewValue = seededUsers[ApplicationRoles.Manager].FullName,
                    ChangedAt = DateTime.UtcNow.AddDays(-2)
                },
                new DecisionHistory
                {
                    Id = Guid.NewGuid(),
                    DecisionId = blockedDecision.Id,
                    ChangedBy = seededUsers[ApplicationRoles.Manager].Id,
                    FieldChanged = "Status",
                    OldValue = "InProgress",
                    NewValue = "Blocked",
                    ChangedAt = DateTime.UtcNow.AddDays(-3)
                },
                new DecisionHistory
                {
                    Id = Guid.NewGuid(),
                    DecisionId = reportingDecision.Id,
                    ChangedBy = seededUsers[ApplicationRoles.Manager].Id,
                    FieldChanged = "Status",
                    OldValue = "InProgress",
                    NewValue = "Completed",
                    ChangedAt = DateTime.UtcNow.AddDays(-1)
                }
            };

                await context.Meetings.AddRangeAsync(meetings);
                await context.MeetingParticipants.AddRangeAsync(participants);
                await context.Decisions.AddRangeAsync(
                    launchDecision,
                    trainingDecision,
                    blockedDecision,
                    completedDecision,
                    reportingDecision);
                await context.DecisionComments.AddRangeAsync(comments);
                await context.DecisionHistory.AddRangeAsync(historyEntries);
                await context.ActionTasks.AddRangeAsync(actionTasks);
                await context.SaveChangesAsync();
            }
        }
        finally
        {
            InitializationLock.Release();
        }
    }

    private sealed record DemoUser(string Email, string Password, string FullName, string Role);
}
