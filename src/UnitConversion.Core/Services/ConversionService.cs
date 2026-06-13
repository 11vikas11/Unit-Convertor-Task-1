using System;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Core.Services;

/// <summary>
/// Service responsible for executing conversions between units of measurement.
/// </summary>
public class ConversionService : IConversionService
{
    private readonly IUnitRegistry _unitRegistry;

    public ConversionService(IUnitRegistry unitRegistry)
    {
        _unitRegistry = unitRegistry ?? throw new ArgumentNullException(nameof(unitRegistry));
    }

    public double Convert(double value, string fromUnitCode, string toUnitCode)
    {
        if (string.IsNullOrWhiteSpace(fromUnitCode))
            throw new ArgumentException("Source unit code cannot be empty.", nameof(fromUnitCode));
        if (string.IsNullOrWhiteSpace(toUnitCode))
            throw new ArgumentException("Target unit code cannot be empty.", nameof(toUnitCode));

        var fromUnit = _unitRegistry.GetUnit(fromUnitCode) 
            ?? throw new UnitNotFoundException(fromUnitCode);

        var toUnit = _unitRegistry.GetUnit(toUnitCode) 
            ?? throw new UnitNotFoundException(toUnitCode);

        // Ensure both units belong to the same category
        if (!fromUnit.Category.Equals(toUnit.Category, StringComparison.OrdinalIgnoreCase))
        {
            throw new MismatchedCategoryException(fromUnit.Category, toUnit.Category);
        }

        // Convert value to the category's base unit
        // Formula: BaseValue = (Value * Scale) + Offset
        double baseValue = (value * fromUnit.Scale) + fromUnit.Offset;

        // Convert base unit value to target unit
        // Formula: TargetValue = (BaseValue - Offset) / Scale
        double targetValue = (baseValue - toUnit.Offset) / toUnit.Scale;

        return targetValue;
    }
}
