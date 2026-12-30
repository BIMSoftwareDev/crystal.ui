using Crystal.UI.Converters;
using System.Globalization;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>Round-19 F19-QA-07: the finite-double parsing shared by the numeric converters,
/// exercised without WPF so it runs on the plain-net10.0 Linux leg.</summary>
public class FiniteDoubleParsingTests
{
    [Fact]
    public void Parses_invariant_and_cultured_strings()
    {
        Assert.True(FiniteDoubleParsing.TryParseFinite("0.5", CultureInfo.InvariantCulture, out var invariant));
        Assert.Equal(0.5, invariant);
        Assert.True(FiniteDoubleParsing.TryParseFinite("0,5", CultureInfo.GetCultureInfo("de-DE"), out var cultured));
        Assert.Equal(0.5, cultured);
        Assert.True(FiniteDoubleParsing.TryParseFiniteString("-2.25", CultureInfo.InvariantCulture, out var negative));
        Assert.Equal(-2.25, negative);
    }

    [Fact]
    public void Rejects_non_finite_and_overflowing_strings()
    {
        Assert.False(FiniteDoubleParsing.TryParseFinite("1e999", CultureInfo.InvariantCulture, out _));
        Assert.False(FiniteDoubleParsing.TryParseFinite("NaN", CultureInfo.InvariantCulture, out _));
        Assert.False(FiniteDoubleParsing.TryParseFinite("Infinity", CultureInfo.InvariantCulture, out _));
        Assert.False(FiniteDoubleParsing.TryParseFinite("-Infinity", CultureInfo.InvariantCulture, out _));
        Assert.False(FiniteDoubleParsing.TryParseFiniteString("1e999", CultureInfo.InvariantCulture, out _));
    }

    [Fact]
    public void Rejects_null_and_unparsable_values()
    {
        Assert.False(FiniteDoubleParsing.TryParseFinite(null, CultureInfo.InvariantCulture, out var result));
        Assert.Equal(0.0, result);
        Assert.False(FiniteDoubleParsing.TryParseFinite("abc", CultureInfo.InvariantCulture, out _));
        Assert.False(FiniteDoubleParsing.TryParseFinite("", CultureInfo.InvariantCulture, out _));
    }

    [Fact]
    public void Converts_numeric_objects()
    {
        Assert.True(FiniteDoubleParsing.TryParseFinite(3, CultureInfo.InvariantCulture, out var three));
        Assert.Equal(3.0, three);
        Assert.True(FiniteDoubleParsing.TryParseFinite(2.5, CultureInfo.GetCultureInfo("de-DE"), out var twoPointFive));
        Assert.Equal(2.5, twoPointFive);
    }
}
