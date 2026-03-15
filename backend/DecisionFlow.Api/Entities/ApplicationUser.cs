using Microsoft.AspNetCore.Identity;

namespace DecisionFlow.Api.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Meeting> MeetingsOrganized { get; set; } = new List<Meeting>();
    public ICollection<MeetingParticipant> MeetingParticipations { get; set; } = new List<MeetingParticipant>();
    public ICollection<Decision> DecisionsOwned { get; set; } = new List<Decision>();
    public ICollection<ActionTaskItem> AssignedTasks { get; set; } = new List<ActionTaskItem>();
    public ICollection<NotificationItem> Notifications { get; set; } = new List<NotificationItem>();
}
