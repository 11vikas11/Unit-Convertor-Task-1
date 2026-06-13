namespace UnitConversion.Api.Models;

/// <summary>
/// Response payload containing the result of a unit conversion.
/// </summary>
public class ConversionResponse
{
    /// <summary>
    /// The original numeric value that was converted.
    /// </summary>
    public double SourceValue { get; set; }

    /// <summary>
    /// The unit code converted from.
    /// </summary>
    public string From { get; set; } = string.Empty;

    /// <summary>
    /// The unit code converted to.
    /// </summary>
    public string To { get; set; } = string.Empty;

    /// <summary>
    /// The resulting converted numeric value.
    /// </summary>
    public double Result { get; set; }

    /// <summary>
    /// The category of the conversion (e.g. Length, Temperature, Weight).
    /// </summary>
    public string Category { get; set; } = string.Empty;
}
