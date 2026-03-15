using System.ComponentModel.DataAnnotations;

namespace DecisionFlow.Api.DTOs.Auth;

public class CreateUserRequestDto
{
    [Required]
    [MaxLength(160)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;
}
