namespace UnitConversion.Core.Models;

/// <summary>
/// Represents a unit of measurement within a specific category.
/// </summary>
public record Unit(
    string Code,
    string Name,
    string Category,
    double Scale,
    double Offset = 0.0
);
