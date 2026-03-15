using System.ComponentModel.DataAnnotations;

namespace DecisionFlow.Api.DTOs.Auth;

public class UpdateUserRoleRequestDto
{
    [Required]
    public string Role { get; set; } = string.Empty;
}
