using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Models;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Api.Controllers;

/// <summary>
/// API endpoints for performing unit conversions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly IUnitRegistry _unitRegistry;

    public ConversionsController(IConversionService conversionService, IUnitRegistry unitRegistry)
    {
        _conversionService = conversionService;
        _unitRegistry = unitRegistry;
    }

    /// <summary>
    /// Converts a value from one unit to another via query parameters.
    /// </summary>
    /// <param name="value">The numeric value to convert.</param>
    /// <param name="from">The code of the source unit (e.g. 'm').</param>
    /// <param name="to">The code of the target unit (e.g. 'ft').</param>
    /// <returns>A conversion response with the result and metadata.</returns>
    /// <response code="200">Returns the converted value.</response>
    /// <response code="400">If parameters are invalid or categories do not match.</response>
    /// <response code="404">If a specified unit is not found.</response>
    [HttpGet("convert")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<ConversionResponse> ConvertGet(
        [FromQuery] double value,
        [FromQuery] string from,
        [FromQuery] string to)
    {
        if (string.IsNullOrWhiteSpace(from))
        {
            return BadRequest(new ProblemDetails { Title = "Bad Request", Detail = "Source unit code 'from' must be specified." });
        }
        if (string.IsNullOrWhiteSpace(to))
        {
            return BadRequest(new ProblemDetails { Title = "Bad Request", Detail = "Target unit code 'to' must be specified." });
        }

        var result = _conversionService.Convert(value, from, to);
        var unit = _unitRegistry.GetUnit(from); // guaranteed to exist since Convert succeeded

        return Ok(new ConversionResponse
        {
            SourceValue = value,
            From = from,
            To = to,
            Result = result,
            Category = unit?.Category ?? string.Empty
        });
    }

    /// <summary>
    /// Converts a value from one unit to another via a JSON payload.
    /// </summary>
    /// <param name="request">The conversion request containing details.</param>
    /// <returns>A conversion response with the result and metadata.</returns>
    /// <response code="200">Returns the converted value.</response>
    /// <response code="400">If payload is invalid or categories do not match.</response>
    /// <response code="404">If a specified unit is not found.</response>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<ConversionResponse> ConvertPost([FromBody] ConversionRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = _conversionService.Convert(request.Value!.Value, request.From, request.To);
        var unit = _unitRegistry.GetUnit(request.From); // guaranteed to exist since Convert succeeded

        return Ok(new ConversionResponse
        {
            SourceValue = request.Value.Value,
            From = request.From,
            To = request.To,
            Result = result,
            Category = unit?.Category ?? string.Empty
        });
    }
}
