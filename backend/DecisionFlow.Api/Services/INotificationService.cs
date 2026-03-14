using System.Security.Claims;
using DecisionFlow.Api.DTOs.Notifications;

namespace DecisionFlow.Api.Services;

public interface INotificationService
{
    Task ScanAndCreateRemindersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationDto>> GetMyNotificationsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationDto>> GetTeamNotificationsAsync(CancellationToken cancellationToken = default);
    Task<NotificationDto?> MarkReadAsync(Guid id, ClaimsPrincipal user, CancellationToken cancellationToken = default);
}
