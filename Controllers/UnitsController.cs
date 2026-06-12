using Microsoft.AspNetCore.Mvc;
using Unit_Conversion_Api.Models;
using Unit_Conversion_Api.Services;

namespace Unit_Conversion_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UnitsController(IUnitConversionService conversionService) : ControllerBase
{
    /// <summary>
    /// Returns all supported units grouped by conversion category.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UnitInfoResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<UnitInfoResponse>> GetSupportedUnits() =>
        Ok(conversionService.GetSupportedUnits());
}
