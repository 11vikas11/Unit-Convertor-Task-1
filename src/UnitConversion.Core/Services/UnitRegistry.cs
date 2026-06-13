using System;
using System.Collections.Generic;
using System.Linq;
using UnitConversion.Core.Interfaces;
using UnitConversion.Core.Models;

namespace UnitConversion.Core.Services;

/// <summary>
/// A registry containing predefined units of measurement for length, temperature, and weight/mass.
/// </summary>
public class UnitRegistry : IUnitRegistry
{
    private static readonly Dictionary<string, Unit> UnitsByCode = new(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> UniqueCategories = new(StringComparer.OrdinalIgnoreCase);

    static UnitRegistry()
    {
        var units = new List<Unit>
        {
            // --- Length (Base Unit: Meter) ---
            new("m", "Meter", "Length", 1.0),
            new("km", "Kilometer", "Length", 1000.0),
            new("cm", "Centimeter", "Length", 0.01),
            new("mm", "Millimeter", "Length", 0.001),
            new("ft", "Foot", "Length", 0.3048),
            new("in", "Inch", "Length", 0.0254),
            new("mi", "Mile", "Length", 1609.344),
            new("yd", "Yard", "Length", 0.9144),

            // --- Temperature (Base Unit: Celsius) ---
            // Formula to convert to Celsius: C = (Value * Scale) + Offset
            // Fahrenheit: C = (F - 32) * 5/9 = F * 5/9 - 160/9
            new("C", "Celsius", "Temperature", 1.0, 0.0),
            new("F", "Fahrenheit", "Temperature", 5.0 / 9.0, -160.0 / 9.0),
            new("K", "Kelvin", "Temperature", 1.0, -273.15),

            // --- Weight/Mass (Base Unit: Kilogram) ---
            new("kg", "Kilogram", "Weight", 1.0),
            new("g", "Gram", "Weight", 0.001),
            new("lb", "Pound", "Weight", 0.45359237),
            new("oz", "Ounce", "Weight", 0.028349523125)
        };

        foreach (var unit in units)
        {
            UnitsByCode[unit.Code] = unit;
            UniqueCategories.Add(unit.Category);
        }
    }

    public IEnumerable<Unit> GetUnits() => UnitsByCode.Values;

    public Unit? GetUnit(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        return UnitsByCode.TryGetValue(code, out var unit) ? unit : null;
    }

    public IEnumerable<string> GetCategories() => UniqueCategories;

    public IEnumerable<Unit> GetUnitsByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category)) return Enumerable.Empty<Unit>();
        return UnitsByCode.Values.Where(u => u.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }
}
