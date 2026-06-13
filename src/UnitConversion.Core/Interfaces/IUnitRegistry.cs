using System.Collections.Generic;
using UnitConversion.Core.Models;

namespace UnitConversion.Core.Interfaces;

/// <summary>
/// Defines the contract for retrieving units and categories of measurement.
/// </summary>
public interface IUnitRegistry
{
    /// <summary>
    /// Gets all registered units.
    /// </summary>
    IEnumerable<Unit> GetUnits();

    /// <summary>
    /// Retrieves a unit by its unique code (case-insensitive).
    /// </summary>
    Unit? GetUnit(string code);

    /// <summary>
    /// Gets all unique unit categories (e.g. Length, Temperature, Weight).
    /// </summary>
    IEnumerable<string> GetCategories();

    /// <summary>
    /// Gets all units belonging to a specific category.
    /// </summary>
    IEnumerable<Unit> GetUnitsByCategory(string category);
}
