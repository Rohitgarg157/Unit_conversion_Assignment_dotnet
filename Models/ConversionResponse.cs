using Unit_Conversion_Api.Domain;

namespace Unit_Conversion_Api.Models;

public sealed class ConversionResponse
{
    public required double InputValue { get; init; }

    public required string FromUnit { get; init; }

    public required string ToUnit { get; init; }

    public required UnitCategory Category { get; init; }

    public required double Result { get; init; }
}
