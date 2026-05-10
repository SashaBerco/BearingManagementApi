namespace BearingManagementApi.Application.Contracts;

public record LoginResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;   
    public string Role { get; init; } = string.Empty;  
}