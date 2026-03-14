using System.Security.Claims;
using DecisionFlow.Api.Auth;
using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Notifications;
using DecisionFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Services;

public class NotificationService(ApplicationDbContext dbContext) : INotificationService
{
    public async Task ScanAndCreateRemindersAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;
        var dueSoonDate = utcNow.Date.AddDays(3);

        var existingKeys = await dbContext.Set<NotificationItem>()
            .AsNoTracking()
            .Select(x => $"{x.UserId}|{x.DecisionId}|{x.Type}")
            .ToHashSetAsync(cancellationToken);

        var decisions = await dbContext.Decisions
            .AsNoTracking()
            .Include(x => x.Meeting)
            .Include(x => x.Owner)
            .ToListAsync(cancellationToken);

        foreach (var decision in decisions)
        {
            if (string.IsNullOrWhiteSpace(decision.OwnerId))
            {
                continue;
            }

            if (decision.DueDate.HasValue &&
                decision.DueDate.Value.Date == dueSoonDate &&
                decision.Status is not DecisionStatus.Completed and not DecisionStatus.Cancelled)
            {
                CreateNotificationIfMissing(
                    existingKeys,
                    decision,
                    NotificationType.DueSoon,
                    "Decision due in 3 days",
                    $"\"{decision.Title}\" is due on {decision.DueDate.Value:dd MMM yyyy}.");
            }

            if (decision.DueDate.HasValue &&
                decision.DueDate.Value < utcNow &&
                decision.Status is not DecisionStatus.Completed and not DecisionStatus.Cancelled)
            {
                CreateNotificationIfMissing(
                    existingKeys,
                    decision,
                    NotificationType.Overdue,
                    "Decision is overdue",
                    $"\"{decision.Title}\" missed its due date on {decision.DueDate.Value:dd MMM yyyy}.");
            }

            if (decision.Status == DecisionStatus.Blocked &&
                decision.UpdatedAt <= utcNow.AddDays(-7))
            {
                CreateNotificationIfMissing(
                    existingKeys,
                    decision,
                    NotificationType.BlockedStale,
                    "Blocked decision needs attention",
                    $"\"{decision.Title}\" has been blocked since {decision.UpdatedAt:dd MMM yyyy}.");
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetMyNotificationsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return [];
        }

        var notifications = await QueryNotifications()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.IsRead)
            .ThenByDescending(x => x.CreatedAt)
            .Take(25)
            .ToListAsync(cancellationToken);

        return notifications.Select(MapNotification).ToList();
    }

    public async Task<IReadOnlyList<NotificationDto>> GetTeamNotificationsAsync(CancellationToken cancellationToken = default)
    {
        var notifications = await QueryNotifications()
            .OrderBy(x => x.IsRead)
            .ThenByDescending(x => x.CreatedAt)
            .Take(50)
            .ToListAsync(cancellationToken);

        return notifications.Select(MapNotification).ToList();
    }

    public async Task<NotificationDto?> MarkReadAsync(Guid id, ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var notification = await dbContext.Set<NotificationItem>()
            .Include(x => x.User)
            .Include(x => x.Decision)
                .ThenInclude(x => x!.Meeting)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (notification is null)
        {
            return null;
        }

        var canManageTeamNotifications =
            user.IsInRole(ApplicationRoles.Admin) || user.IsInRole(ApplicationRoles.Manager);

        if (!canManageTeamNotifications && !string.Equals(notification.UserId, userId, StringComparison.Ordinal))
        {
            return null;
        }

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return new NotificationDto
        {
            Id = notification.Id,
            UserId = notification.UserId,
            UserName = notification.User?.FullName ?? string.Empty,
            DecisionId = notification.DecisionId,
            DecisionTitle = notification.Decision?.Title ?? string.Empty,
            MeetingTitle = notification.Decision?.Meeting?.Title ?? string.Empty,
            Type = notification.Type.ToString(),
            Title = notification.Title,
            Message = notification.Message,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            ReadAt = notification.ReadAt
        };
    }

    private IQueryable<NotificationItem> QueryNotifications()
    {
        return dbContext.Set<NotificationItem>()
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Decision)
                .ThenInclude(x => x!.Meeting);
    }

    private static NotificationDto MapNotification(NotificationItem notification)
    {
        return new NotificationDto
        {
            Id = notification.Id,
            UserId = notification.UserId,
            UserName = notification.User?.FullName ?? string.Empty,
            DecisionId = notification.DecisionId,
            DecisionTitle = notification.Decision?.Title ?? string.Empty,
            MeetingTitle = notification.Decision?.Meeting?.Title ?? string.Empty,
            Type = notification.Type.ToString(),
            Title = notification.Title,
            Message = notification.Message,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            ReadAt = notification.ReadAt
        };
    }

    private void CreateNotificationIfMissing(
        HashSet<string> existingKeys,
        Decision decision,
        NotificationType type,
        string title,
        string message)
    {
        var key = $"{decision.OwnerId}|{decision.Id}|{type}";
        if (existingKeys.Contains(key))
        {
            return;
        }

        existingKeys.Add(key);
        dbContext.Set<NotificationItem>().Add(new NotificationItem
        {
            Id = Guid.NewGuid(),
            UserId = decision.OwnerId,
            DecisionId = decision.Id,
            Type = type,
            Title = title,
            Message = message,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
    }
}
