using System.ComponentModel.DataAnnotations;

namespace Unit_Conversion_Api.Models;

public sealed class ConversionRequest
{
    [Required]
    public double Value { get; init; }

    [Required]
    [MinLength(1)]
    public required string FromUnit { get; init; }

    [Required]
    [MinLength(1)]
    public required string ToUnit { get; init; }
}
