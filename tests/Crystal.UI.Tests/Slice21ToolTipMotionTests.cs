using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-21 F21-DSGN-01: ToolTipAssist.Resolve* distinguish an absent
/// Motion.Fast token (fallback durations) from a present zeroed token
/// (reduced motion resolves to zero instead of the fallback).</summary>
public class Slice21ToolTipMotionTests
{
    private static TimeSpan ResolveOpen(ToolTip toolTip)
        => (TimeSpan)typeof(ToolTipAssist)
            .GetMethod("ResolveOpenAnimationDuration", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, new object[] { toolTip })!;

    private static TimeSpan ResolveClose(ToolTip toolTip)
        => (TimeSpan)typeof(ToolTipAssist)
            .GetMethod("ResolveCloseAnimationDuration", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, new object[] { toolTip })!;

    [Fact]
    public void Automatic_motion_fast_token_falls_back_to_the_pinned_durations()
    {
        // Round-21 F21-DSGN-01: an unresolved Fast token (absent, or the Automatic
        // sentinel set here so the element-local resource shadows ancestor tokens
        // deterministically) takes the pinned fallbacks; only a present zeroed
        // token (reduced motion) resolves to zero.
        StaRunner.Run(() =>
        {
            var toolTip = new ToolTip();
            toolTip.Resources[CrystalThemeKeys.Motion.Fast] = Duration.Automatic;
            Assert.Equal(TimeSpan.FromMilliseconds(200), ResolveOpen(toolTip));
            Assert.Equal(TimeSpan.FromMilliseconds(150), ResolveClose(toolTip));
        });
    }

    [Fact]
    public void Zeroed_motion_fast_token_resolves_to_zero_not_the_fallback()
    {
        StaRunner.Run(() =>
        {
            var toolTip = new ToolTip();
            toolTip.Resources[CrystalThemeKeys.Motion.Fast] = new Duration(TimeSpan.Zero);
            Assert.Equal(TimeSpan.Zero, ResolveOpen(toolTip));
            Assert.Equal(TimeSpan.Zero, ResolveClose(toolTip));
        });
    }

    [Fact]
    public void Present_motion_fast_token_scales_the_close_duration()
    {
        StaRunner.Run(() =>
        {
            var toolTip = new ToolTip();
            toolTip.Resources[CrystalThemeKeys.Motion.Fast] = new Duration(TimeSpan.FromMilliseconds(100));
            Assert.Equal(TimeSpan.FromMilliseconds(100), ResolveOpen(toolTip));
            Assert.Equal(TimeSpan.FromMilliseconds(70), ResolveClose(toolTip));
        });
    }
}
