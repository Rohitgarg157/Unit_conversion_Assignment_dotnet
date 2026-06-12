using Unit_Conversion_Api.Domain;

namespace Unit_Conversion_Api.Services;

public interface IUnitRegistry
{
    IReadOnlyList<UnitDefinition> GetAll();

    UnitDefinition? FindByName(string unitName);
}
