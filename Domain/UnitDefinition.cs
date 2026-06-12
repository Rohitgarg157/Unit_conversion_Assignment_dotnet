namespace Unit_Conversion_Api.Domain;

/// <summary>
/// Describes a measurable unit and how to convert it to and from the category base unit.
/// </summary>
public sealed class UnitDefinition
{
    public required string Code { get; init; }

    public required IReadOnlyList<string> Aliases { get; init; }

    public required UnitCategory Category { get; init; }

    public required Func<double, double> ToBase { get; init; }

    public required Func<double, double> FromBase { get; init; }

    public bool Matches(string unitName) =>
        string.Equals(Code, unitName, StringComparison.OrdinalIgnoreCase) ||
        Aliases.Any(alias => string.Equals(alias, unitName, StringComparison.OrdinalIgnoreCase));
}
