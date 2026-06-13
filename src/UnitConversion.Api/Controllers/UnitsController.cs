using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Core.Interfaces;
using UnitConversion.Core.Models;

namespace UnitConversion.Api.Controllers;

/// <summary>
/// API endpoints for querying metadata of supported units and categories.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UnitsController : ControllerBase
{
    private readonly IUnitRegistry _unitRegistry;

    public UnitsController(IUnitRegistry unitRegistry)
    {
        _unitRegistry = unitRegistry;
    }

    /// <summary>
    /// Gets all registered units.
    /// </summary>
    /// <returns>A list of all units.</returns>
    /// <response code="200">Returns the list of units.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Unit>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Unit>> GetUnits()
    {
        return Ok(_unitRegistry.GetUnits());
    }

    /// <summary>
    /// Gets all unique unit categories (e.g. Length, Temperature, Weight).
    /// </summary>
    /// <returns>A list of category names.</returns>
    /// <response code="200">Returns the list of categories.</response>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetCategories()
    {
        return Ok(_unitRegistry.GetCategories());
    }

    /// <summary>
    /// Gets all units belonging to a specific category.
    /// </summary>
    /// <param name="category">The category name (e.g. 'Length').</param>
    /// <returns>A list of units in that category.</returns>
    /// <response code="200">Returns the units for the specified category.</response>
    /// <response code="400">If the category is empty or not supported.</response>
    [HttpGet("categories/{category}")]
    [ProducesResponseType(typeof(IEnumerable<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<IEnumerable<Unit>> GetUnitsByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return BadRequest(new ProblemDetails { Title = "Bad Request", Detail = "Category parameter cannot be empty." });
        }

        var units = _unitRegistry.GetUnitsByCategory(category);
        return Ok(units);
    }
}
