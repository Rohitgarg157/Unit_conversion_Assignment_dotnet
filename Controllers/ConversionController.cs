using Microsoft.AspNetCore.Mvc;
using Unit_Conversion_Api.Models;
using Unit_Conversion_Api.Services;

namespace Unit_Conversion_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ConversionController(IUnitConversionService conversionService) : ControllerBase
{
    /// <summary>
    /// Converts a numeric value from one unit to another.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<ConversionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<ConversionResponse> Convert([FromBody] ConversionRequest request)
    {
        try
        {
            return Ok(conversionService.Convert(request));
        }
        catch (UnitNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Unit not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (IncompatibleUnitsException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Incompatible units",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    /// <summary>
    /// Converts a numeric value using query parameters (convenience endpoint).
    /// </summary>
    [HttpGet]
    [ProducesResponseType<ConversionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<ConversionResponse> Convert(
        [FromQuery] double value,
        [FromQuery] string fromUnit,
        [FromQuery] string toUnit)
    {
        if (string.IsNullOrWhiteSpace(fromUnit) || string.IsNullOrWhiteSpace(toUnit))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "Both fromUnit and toUnit query parameters are required.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Convert(new ConversionRequest
        {
            Value = value,
            FromUnit = fromUnit,
            ToUnit = toUnit
        });
    }
}
