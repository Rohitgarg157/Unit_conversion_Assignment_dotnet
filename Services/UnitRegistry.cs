using Unit_Conversion_Api.Domain;

namespace Unit_Conversion_Api.Services;

/// <summary>
/// In-memory catalog of supported units. New units can be added here or loaded from
/// external configuration in a future version without changing conversion logic.
/// </summary>
public sealed class UnitRegistry : IUnitRegistry
{
    private static readonly IReadOnlyList<UnitDefinition> Units = BuildUnits();

    private static readonly Dictionary<string, UnitDefinition> Lookup = Units
        .SelectMany(unit => new[] { unit.Code }
            .Concat(unit.Aliases)
            .Select(alias => new KeyValuePair<string, UnitDefinition>(alias.ToLowerInvariant(), unit)))
        .GroupBy(pair => pair.Key)
        .ToDictionary(group => group.Key, group => group.First().Value);

    public IReadOnlyList<UnitDefinition> GetAll() => Units;

    public UnitDefinition? FindByName(string unitName)
    {
        if (string.IsNullOrWhiteSpace(unitName))
        {
            return null;
        }

        return Lookup.TryGetValue(unitName.Trim().ToLowerInvariant(), out var unit)
            ? unit
            : null;
    }

    private static UnitDefinition Linear(
        string code,
        UnitCategory category,
        double toBaseFactor,
        params string[] aliases) =>
        new()
        {
            Code = code,
            Category = category,
            Aliases = aliases,
            ToBase = value => value * toBaseFactor,
            FromBase = value => value / toBaseFactor
        };

    private static IReadOnlyList<UnitDefinition> BuildUnits() =>
    [
        // Length (base: meter)
        Linear("meter", UnitCategory.Length, 1, "m", "meters", "metre", "metres"),
        Linear("kilometer", UnitCategory.Length, 1000, "km", "kilometers", "kilometre", "kilometres"),
        Linear("centimeter", UnitCategory.Length, 0.01, "cm", "centimeters", "centimetre", "centimetres"),
        Linear("millimeter", UnitCategory.Length, 0.001, "mm", "millimeters", "millimetre", "millimetres"),
        Linear("mile", UnitCategory.Length, 1609.344, "mi", "miles"),
        Linear("yard", UnitCategory.Length, 0.9144, "yd", "yards"),
        Linear("foot", UnitCategory.Length, 0.3048, "ft", "feet"),
        Linear("inch", UnitCategory.Length, 0.0254, "in", "inches"),

        // Weight / mass (base: kilogram)
        Linear("kilogram", UnitCategory.Weight, 1, "kg", "kilograms"),
        Linear("gram", UnitCategory.Weight, 0.001, "g", "grams"),
        Linear("milligram", UnitCategory.Weight, 0.000001, "mg", "milligrams"),
        Linear("pound", UnitCategory.Weight, 0.45359237, "lb", "lbs", "pounds"),
        Linear("ounce", UnitCategory.Weight, 0.028349523125, "oz", "ounces"),
        Linear("ton", UnitCategory.Weight, 1000, "t", "tonne", "tonnes", "metric ton", "metric tons"),

        // Temperature (base: celsius)
        new()
        {
            Code = "celsius",
            Category = UnitCategory.Temperature,
            Aliases = ["c", "centigrade", "°c"],
            ToBase = value => value,
            FromBase = value => value
        },
        new()
        {
            Code = "fahrenheit",
            Category = UnitCategory.Temperature,
            Aliases = ["f", "°f"],
            ToBase = value => (value - 32d) * 5d / 9d,
            FromBase = value => value * 9d / 5d + 32d
        },
        new()
        {
            Code = "kelvin",
            Category = UnitCategory.Temperature,
            Aliases = ["k", "°k"],
            ToBase = value => value - 273.15,
            FromBase = value => value + 273.15
        },

        // Currency (base: US dollar). Rates are static placeholders for demo purposes.
        Linear("dollar", UnitCategory.Currency, 1, "usd", "us-dollar", "us-dollars", "$"),
        Linear("pound-sterling", UnitCategory.Currency, 1.35, "gbp", "sterling", "british-pound", "£"),
        Linear("rupee", UnitCategory.Currency, 1.0 / 94.99, "inr", "rupees", "indian-rupee", "indian-rupees", "rs", "₹")
    ];
}
