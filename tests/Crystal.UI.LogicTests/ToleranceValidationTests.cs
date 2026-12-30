using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Regression suite for the template tolerance rules (round-11 F11-CON-01): the shipped
/// check was inverted, so every finite tolerance was rejected and NaN/Infinity passed,
/// and no test executed the validation. These facts run on plain net10.0 — no Windows
/// runner needed — which is the point of the two-track test layout.
/// </summary>
public class ToleranceValidationTests
{
    [Theory]
    [InlineData("10", 10)]
    [InlineData("0", 0)]
    [InlineData("0.5", 0.5)]
    [InlineData("1e3", 1000)]
    [InlineData(" 10 ", 10)]
    [InlineData("+3.25", 3.25)]
    [InlineData("\t10.5\r\n", 10.5)]
    public void Finite_non_negative_values_are_accepted(string text, double expected)
    {
        Assert.True(ToleranceValidation.TryParseTolerance(text, out var tolerance));
        Assert.Equal(expected, tolerance);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    [InlineData("-1")]
    [InlineData("-0.5")]
    [InlineData("abc")]
    [InlineData("1,5")]
    [InlineData("1;5")]
    [InlineData("1 0")]
    [InlineData("1_0")]
    [InlineData("10mm")]
    [InlineData("0x10")]
    public void Non_finite_or_negative_values_are_rejected(string? text)
    {
        Assert.False(ToleranceValidation.TryParseTolerance(text, out _));
    }

    [Fact]
    public void Format_uses_the_invariant_form()
    {
        Assert.Equal("10", ToleranceValidation.FormatTolerance(10));
        Assert.Equal("10.5", ToleranceValidation.FormatTolerance(10.5));
        Assert.Equal("0.125", ToleranceValidation.FormatTolerance(0.125));
    }

    [Theory]
    [InlineData(0.0004, "0")]
    [InlineData(0.0006, "0.001")]
    [InlineData(1.00049, "1")]
    [InlineData(1.00051, "1.001")]
    [InlineData(1234567.891, "1234567.891")]
    public void Format_rounds_to_three_decimal_places(double value, string expected) =>
        Assert.Equal(expected, ToleranceValidation.FormatTolerance(value));
}
