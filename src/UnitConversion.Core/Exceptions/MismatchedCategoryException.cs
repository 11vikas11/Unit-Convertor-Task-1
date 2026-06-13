using System;

namespace UnitConversion.Core.Exceptions;

/// <summary>
/// Exception thrown when attempting to convert between units of different categories.
/// </summary>
public class MismatchedCategoryException : Exception
{
    public string FromCategory { get; }
    public string ToCategory { get; }

    public MismatchedCategoryException(string fromCategory, string toCategory)
        : base($"Cannot convert from category '{fromCategory}' to category '{toCategory}'. Units must belong to the same category.")
    {
        FromCategory = fromCategory;
        ToCategory = toCategory;
    }
}
