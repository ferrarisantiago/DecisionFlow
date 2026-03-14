using System.ComponentModel.DataAnnotations;

namespace DecisionFlow.Api.DTOs.Meetings;

public class UpdateParticipantsRequestDto
{
    [Required]
    [MinLength(1)]
    public List<string> UserIds { get; set; } = [];
}
