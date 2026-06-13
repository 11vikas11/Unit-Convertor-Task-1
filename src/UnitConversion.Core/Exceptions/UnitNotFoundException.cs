using System;

namespace UnitConversion.Core.Exceptions;

/// <summary>
/// Exception thrown when a requested unit of measurement is not found.
/// </summary>
public class UnitNotFoundException : Exception
{
    public string UnitCode { get; }

    public UnitNotFoundException(string unitCode)
        : base($"Unit of measurement '{unitCode}' was not found.")
    {
        UnitCode = unitCode;
    }
}
