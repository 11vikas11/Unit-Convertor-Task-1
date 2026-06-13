using System;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;
using UnitConversion.Core.Services;
using Xunit;

namespace UnitConversion.Tests;

public class ConversionServiceTests
{
    private readonly IUnitRegistry _unitRegistry;
    private readonly IConversionService _conversionService;

    public ConversionServiceTests()
    {
        _unitRegistry = new UnitRegistry();
        _conversionService = new ConversionService(_unitRegistry);
    }

    [Theory]
    [InlineData(10, "m", "ft", 32.80839895013123)]
    [InlineData(100, "cm", "in", 39.37007874015748)]
    [InlineData(1, "mi", "km", 1.609344)]
    [InlineData(3, "yd", "m", 2.7432)]
    public void Convert_WithValidLengthUnits_ReturnsExpectedResult(double value, string fromUnit, string toUnit, double expected)
    {
        // Act
        var result = _conversionService.Convert(value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expected, result, precision: 5);
    }

    [Theory]
    [InlineData(0, "C", "F", 32.0)]
    [InlineData(100, "C", "F", 212.0)]
    [InlineData(-40, "C", "F", -40.0)]
    [InlineData(32, "F", "C", 0.0)]
    [InlineData(212, "F", "C", 100.0)]
    [InlineData(0, "K", "C", -273.15)]
    [InlineData(273.15, "K", "C", 0.0)]
    [InlineData(293.15, "K", "F", 68.0)]
    public void Convert_WithValidTemperatureUnits_ReturnsExpectedResult(double value, string fromUnit, string toUnit, double expected)
    {
        // Act
        var result = _conversionService.Convert(value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expected, result, precision: 5);
    }

    [Theory]
    [InlineData(10, "kg", "lb", 22.046226218487757)]
    [InlineData(1, "lb", "g", 453.59237)]
    [InlineData(16, "oz", "lb", 1.0)]
    public void Convert_WithValidWeightUnits_ReturnsExpectedResult(double value, string fromUnit, string toUnit, double expected)
    {
        // Act
        var result = _conversionService.Convert(value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expected, result, precision: 5);
    }

    [Fact]
    public void Convert_WithMismatchedCategories_ThrowsMismatchedCategoryException()
    {
        // Act & Assert
        var exception = Assert.Throws<MismatchedCategoryException>(() =>
            _conversionService.Convert(10, "m", "C"));

        Assert.Equal("Length", exception.FromCategory);
        Assert.Equal("Temperature", exception.ToCategory);
    }

    [Fact]
    public void Convert_WithUnknownFromUnit_ThrowsUnitNotFoundException()
    {
        // Act & Assert
        var exception = Assert.Throws<UnitNotFoundException>(() =>
            _conversionService.Convert(10, "xyz", "m"));

        Assert.Equal("xyz", exception.UnitCode);
    }

    [Fact]
    public void Convert_WithUnknownToUnit_ThrowsUnitNotFoundException()
    {
        // Act & Assert
        var exception = Assert.Throws<UnitNotFoundException>(() =>
            _conversionService.Convert(10, "m", "abc"));

        Assert.Equal("abc", exception.UnitCode);
    }

    [Theory]
    [InlineData("", "m")]
    [InlineData("m", "")]
    [InlineData(null, "m")]
    [InlineData("m", null)]
    public void Convert_WithNullOrEmptyUnits_ThrowsArgumentException(string fromUnit, string toUnit)
    {
        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() =>
            _conversionService.Convert(10, fromUnit, toUnit));
    }
}
