using Microsoft.AspNetCore.Identity;

namespace DecisionFlow.Api.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public ICollection<Meeting> MeetingsCreated { get; set; } = new List<Meeting>();
    public ICollection<Decision> DecisionsOwned { get; set; } = new List<Decision>();
    public ICollection<ActionTaskItem> AssignedTasks { get; set; } = new List<ActionTaskItem>();
}
