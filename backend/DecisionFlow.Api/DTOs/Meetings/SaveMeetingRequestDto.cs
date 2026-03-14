using System.ComponentModel.DataAnnotations;

namespace DecisionFlow.Api.DTOs.Meetings;

public class SaveMeetingRequestDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime? MeetingDate { get; set; }

    [Required]
    public string OrganizerId { get; set; } = string.Empty;
}
