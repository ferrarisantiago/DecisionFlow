using System.ComponentModel.DataAnnotations;
using DecisionFlow.Api.Entities;

namespace DecisionFlow.Api.DTOs.Decisions;

public class SaveDecisionRequestDto
{
    [Required]
    public Guid? MeetingId { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    [Required]
    public DecisionPriority? Priority { get; set; }

    [Required]
    public DecisionStatus? Status { get; set; }

    public DateTime? DueDate { get; set; }

    [Required]
    public ImpactLevel? ImpactLevel { get; set; }
}
