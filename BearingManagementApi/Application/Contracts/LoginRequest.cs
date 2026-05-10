using System.ComponentModel.DataAnnotations;

namespace BearingManagementApi.Application.Contracts;

public record LoginRequest
{
    [Required]
    public string Username { get; init; } = string.Empty;
    
    [Required]
    public string Password { get; init; } = string.Empty;
}