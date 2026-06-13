using System.ComponentModel.DataAnnotations;

namespace UnitConversion.Api.Models;

/// <summary>
/// Payload for requesting a unit conversion.
/// </summary>
public class ConversionRequest
{
    /// <summary>
    /// The numeric value to convert.
    /// </summary>
    [Required(ErrorMessage = "The value to convert is required.")]
    public double? Value { get; set; }

    /// <summary>
    /// The unit code of the source unit (e.g., 'm', 'C', 'kg').
    /// </summary>
    [Required(ErrorMessage = "The source unit code 'from' is required.")]
    [MinLength(1, ErrorMessage = "The source unit code 'from' cannot be empty.")]
    public string From { get; set; } = string.Empty;

    /// <summary>
    /// The unit code of the target unit (e.g., 'ft', 'F', 'lb').
    /// </summary>
    [Required(ErrorMessage = "The target unit code 'to' is required.")]
    [MinLength(1, ErrorMessage = "The target unit code 'to' cannot be empty.")]
    public string To { get; set; } = string.Empty;
}
