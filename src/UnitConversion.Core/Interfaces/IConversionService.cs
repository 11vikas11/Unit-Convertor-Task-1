namespace UnitConversion.Core.Interfaces;

/// <summary>
/// Service contract for converting values between units of measurement.
/// </summary>
public interface IConversionService
{
    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <param name="value">The numeric value to convert.</param>
    /// <param name="fromUnitCode">The code of the source unit.</param>
    /// <param name="toUnitCode">The code of the target unit.</param>
    /// <returns>The converted numeric value.</returns>
    double Convert(double value, string fromUnitCode, string toUnitCode);
}
