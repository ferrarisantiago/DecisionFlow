namespace DecisionFlow.Api.Entities;

public class Meeting
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Agenda { get; set; } = string.Empty;
    public DateTime ScheduledForUtc { get; set; }
    public string Location { get; set; } = string.Empty;
    public string CreatedById { get; set; } = string.Empty;
    public ApplicationUser? CreatedBy { get; set; }
    public ICollection<Decision> Decisions { get; set; } = new List<Decision>();
}
