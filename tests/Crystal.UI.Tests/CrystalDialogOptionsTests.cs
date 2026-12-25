using System;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Windows.Options;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Option-list completeness facts (round-14 F14-ARCH-09): the single-sourced
/// <c>CopyTo</c> capture list and the dialog-apply list must both cover every settable
/// <see cref="CrystalDialogOptions"/> property, so a future option cannot silently drop
/// or fail to apply.
/// </summary>
public class CrystalDialogOptionsTests
{
    private static object? SentinelFor(Type type, string name)
    {
        // Most option properties are Nullable<T> wrappers (bool?, double?, enum?):
        // unwrap before dispatching, reflection wraps the value back on SetValue.
        var effective = Nullable.GetUnderlyingType(type) ?? type;
        if (effective == typeof(string))
        {
            return "sentinel-" + name;
        }

        if (effective == typeof(bool))
        {
            return true;
        }

        if (effective == typeof(double))
        {
            return 321.5;
        }

        if (type == typeof(IntPtr))
        {
            return new IntPtr(42);
        }

        if (type == typeof(Window))
        {
            return new Window();
        }

        if (effective == typeof(Brush))
        {
            return Brushes.Red;
        }

        if (effective.IsEnum)
        {
            var values = Enum.GetValues(effective);
            return values.Length > 1 ? values.GetValue(1) : values.GetValue(0);
        }

        throw new InvalidOperationException("No sentinel for " + type);
    }

    private static CrystalDialogOptions FullyPopulated()
    {
        var options = new CrystalDialogOptions();
        foreach (var prop in typeof(CrystalDialogOptions).GetProperties().Where(p => p.CanWrite))
        {
            prop.SetValue(options, SentinelFor(prop.PropertyType, prop.Name));
        }

        return options;
    }

    [Fact]
    public void CopyTo_captures_every_settable_option()
    {
        StaRunner.Run(() =>
        {
            var source = FullyPopulated();
            var target = new CrystalDialogOptions();

            source.CopyTo(target);

            foreach (var prop in typeof(CrystalDialogOptions).GetProperties().Where(p => p.CanWrite))
            {
                Assert.Equal(prop.GetValue(source), prop.GetValue(target));
            }
        });
    }

    [Fact]
    public void ApplyOptions_applies_every_mapped_option_to_the_dialog()
    {
        StaRunner.Run(() =>
        {
            var source = FullyPopulated();
            var dialog = new CrystalDialog(options => source.CopyTo(options));

            Assert.Equal(source.Width, dialog.Width);
            Assert.Equal(source.Height, dialog.Height);
            Assert.Equal(source.Title, dialog.Title);
            Assert.Equal(source.Message, dialog.Message);
            Assert.Equal(source.AdditionalMessage, dialog.AdditionalMessage);
            Assert.Equal(source.IsFontMono, dialog.IsFontMono);
            Assert.Equal(source.DialogLevelType, dialog.DialogLevelType);
            Assert.Equal(source.IconKind, dialog.IconKind);
            Assert.Equal(source.IconForeground, dialog.IconForeground);
            Assert.Equal(source.ShowIcon, dialog.ShowIcon);
            Assert.Equal(source.IsIconSolid, dialog.IsIconSolid);
            Assert.Equal(source.AcceptButtonLabel, dialog.AcceptButtonLabel);
            Assert.Equal(source.AcceptButtonType, dialog.AcceptButtonType);
            Assert.Equal(source.ShowAcceptButton, dialog.ShowAcceptButton);
            Assert.Equal(source.RejectButtonLabel, dialog.RejectButtonLabel);
            Assert.Equal(source.ShowRejectButton, dialog.ShowRejectButton);
            Assert.Equal(source.CancelButtonLabel, dialog.CancelButtonLabel);
            Assert.Equal(source.ShowCancelButton, dialog.ShowCancelButton);
            Assert.Equal(source.ShowCloseButton, dialog.ShowCloseButton);
            Assert.Equal(source.ShowCopyTextButton, dialog.ShowCopyTextButton);
        });
    }
}
