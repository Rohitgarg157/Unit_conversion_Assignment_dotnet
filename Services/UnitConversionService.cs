using Unit_Conversion_Api.Domain;
using Unit_Conversion_Api.Models;

namespace Unit_Conversion_Api.Services;

public sealed class UnitConversionService(IUnitRegistry registry) : IUnitConversionService
{
    public ConversionResponse Convert(ConversionRequest request)
    {
        var fromUnit = registry.FindByName(request.FromUnit)
            ?? throw new UnitNotFoundException(request.FromUnit);

        var toUnit = registry.FindByName(request.ToUnit)
            ?? throw new UnitNotFoundException(request.ToUnit);

        if (fromUnit.Category != toUnit.Category)
        {
            throw new IncompatibleUnitsException(fromUnit.Code, toUnit.Code, fromUnit.Category, toUnit.Category);
        }

        var valueInBase = fromUnit.ToBase(request.Value);
        var result = toUnit.FromBase(valueInBase);

        return new ConversionResponse
        {
            InputValue = request.Value,
            FromUnit = fromUnit.Code,
            ToUnit = toUnit.Code,
            Category = fromUnit.Category,
            Result = Math.Round(result, 10)
        };
    }

    public IReadOnlyList<UnitInfoResponse> GetSupportedUnits() =>
        registry.GetAll()
            .Select(unit => new UnitInfoResponse
            {
                Code = unit.Code,
                Category = unit.Category,
                Aliases = unit.Aliases
            })
            .OrderBy(unit => unit.Category)
            .ThenBy(unit => unit.Code)
            .ToList();
}

public sealed class UnitNotFoundException(string unitName)
    : Exception($"Unit '{unitName}' is not supported.");

public sealed class IncompatibleUnitsException(
    string fromUnit,
    string toUnit,
    UnitCategory fromCategory,
    UnitCategory toCategory)
    : Exception(
        $"Cannot convert from '{fromUnit}' ({fromCategory}) to '{toUnit}' ({toCategory}). Units must belong to the same category.");
