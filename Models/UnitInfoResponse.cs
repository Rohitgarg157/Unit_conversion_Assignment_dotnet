using Unit_Conversion_Api.Domain;

namespace Unit_Conversion_Api.Models;

public sealed class UnitInfoResponse
{
    public required string Code { get; init; }

    public required UnitCategory Category { get; init; }

    public required IReadOnlyList<string> Aliases { get; init; }
}
