using System.ComponentModel.DataAnnotations;
using BearingManagementApi.Application.Validation;

namespace BearingManagementApi.Application.Contracts;

public record UpdateBearingRequest
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Name contains invalid characters")]
    public string Name { get; init; } = string.Empty; 
    
    [Required]
    [StringLength(50, MinimumLength = 3)]
    [AllowedBearingType]
    public string Type { get; init; } = string.Empty;
    
    [StringLength(100, MinimumLength = 2)]
    [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Manufacturer contains invalid characters")]
    public string? Manufacturer { get; init; }
    
    [StringLength(50, MinimumLength = 2)]
    [RegularExpression(@"^[\p{L}\p{N}][\p{L}\p{N}\s\-./xX]*$",
        ErrorMessage = "Size format is invalid. Example: 20x47x14 or 50 mm.")]
    public string? Size { get; init; }
}