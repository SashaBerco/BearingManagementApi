using System.ComponentModel.DataAnnotations;

namespace BearingManagementApi.Application.Validation;

public class AllowedBearingTypeAttribute : ValidationAttribute
{
    private static readonly string[] AllowedTypes =
    {
        "Ball Bearing",
        "Roller Bearing",
        "Thrust Bearing",
        "Tapered Roller Bearing",
        "Spherical Roller Bearing"
    };

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        var typeValue = value.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(typeValue))
        {
            return ValidationResult.Success;
        }

        var isAllowed = AllowedTypes.Any(x => x.Equals(typeValue, StringComparison.Ordinal));

        if (isAllowed)
        {
            return ValidationResult.Success;
        }

        var supportedTypes = string.Join(", ", AllowedTypes);
        return new ValidationResult($"The type must be one of the following: {supportedTypes}");
    }
}