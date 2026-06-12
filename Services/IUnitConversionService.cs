using Unit_Conversion_Api.Models;

namespace Unit_Conversion_Api.Services;

public interface IUnitConversionService
{
    ConversionResponse Convert(ConversionRequest request);

    IReadOnlyList<UnitInfoResponse> GetSupportedUnits();
}
