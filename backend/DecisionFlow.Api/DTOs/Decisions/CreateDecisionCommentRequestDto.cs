using System.ComponentModel.DataAnnotations;

namespace DecisionFlow.Api.DTOs.Decisions;

public class CreateDecisionCommentRequestDto
{
    [Required]
    [StringLength(4000)]
    public string Comment { get; set; } = string.Empty;
}
