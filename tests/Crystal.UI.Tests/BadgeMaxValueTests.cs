using System;
using System.Windows;
using Crystal.UI.Controls;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-20 F20-CMP-06: Badge MaxValue is a literal cap validated to be
/// zero or greater on every registration (Badged, BadgeAssist, Badge).</summary>
public class BadgeMaxValueTests
{
    [Fact]
    public void Negative_max_value_is_rejected_on_badged()
    {
        StaRunner.Run(() =>
        {
            var badged = new Badged();
            Assert.Throws<ArgumentException>(() => badged.MaxValue = -1);
        });
    }

    [Fact]
    public void Negative_max_value_is_rejected_by_badge_assist_and_badge()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() => BadgeAssist.SetMaxValue(element, -1));

            var badge = new Badge();
            Assert.Throws<ArgumentException>(() => badge.MaxValue = -1);
        });
    }

    [Fact]
    public void Zero_max_value_is_a_literal_cap()
    {
        StaRunner.Run(() =>
        {
            var badge = new Badge { Value = 150, MaxValue = 0 };
            Assert.Equal("0+", badge.DisplayValue as string);

            badge.MaxValue = 99;
            Assert.Equal("99+", badge.DisplayValue as string);

            badge.Value = 5;
            Assert.Equal("5", badge.DisplayValue as string);
        });
    }
}
