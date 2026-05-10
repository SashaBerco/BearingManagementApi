namespace BearingManagementApi.Application.Contracts;

public record BearingDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;  
    public string Type { get; init; } = string.Empty; 
    public string? Manufacturer { get; init; }
    public string? Size { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}