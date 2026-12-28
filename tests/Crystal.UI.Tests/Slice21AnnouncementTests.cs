using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-21 slice 21-D: validation errors cycle through their Polite
/// live region, a default-open Banner cycles once on its first Loaded, and
/// the announcement restores prefer fresh binding values over captured
/// strings (F21-A11Y-01, F21-A11Y-03, F21-ARCH-05).</summary>
public class Slice21AnnouncementTests
{
    [Fact]
    public void TextBox_validation_error_cycles_through_the_polite_live_region()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var textBox = new TextBox { Width = 240 };
            var window = new Window { Content = textBox, Width = 400, Height = 200 };
            window.Show();
            try
            {
                var presenter = FindValidationPresenter(textBox);
                Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(presenter));
                var sawEmpty = false;
                TrackEmptyContent(presenter, () => sawEmpty = true);
                BindAlwaysInvalid(textBox, TextBox.TextProperty, nameof(InvalidVm.Text));
                StaRunner.PumpUntil(
                    () => sawEmpty && Equals(presenter.Content, "Required value missing"),
                    "the validation error cycles through empty and is restored");
                Assert.Equal(Visibility.Visible, presenter.Visibility);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void PasswordBox_validation_error_cycles_through_the_polite_live_region()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var passwordBox = new PasswordBox { Width = 240 };
            var window = new Window { Content = passwordBox, Width = 400, Height = 200 };
            window.Show();
            try
            {
                var presenter = FindValidationPresenter(passwordBox);
                Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(presenter));
                var sawEmpty = false;
                TrackEmptyContent(presenter, () => sawEmpty = true);
                // Password has no dependency property to bind, so a stand-in bindable
                // property carries the validation demonstration on the PasswordBox.
                BindAlwaysInvalid(passwordBox, FrameworkElement.TagProperty, nameof(InvalidVm.Text));
                StaRunner.PumpUntil(
                    () => sawEmpty && Equals(presenter.Content, "Required value missing"),
                    "the validation error cycles through empty and is restored",
                    () => $"content={presenter.Content}, visible={presenter.Visibility}, hasError={Validation.GetHasError(passwordBox)}");
                Assert.Equal(Visibility.Visible, presenter.Visibility);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void ComboBox_validation_error_cycles_through_the_polite_live_region()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var comboBox = new ComboBox { Width = 240 };
            var window = new Window { Content = comboBox, Width = 400, Height = 200 };
            window.Show();
            try
            {
                var presenter = FindValidationPresenter(comboBox);
                Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(presenter));
                var sawEmpty = false;
                TrackEmptyContent(presenter, () => sawEmpty = true);
                BindAlwaysInvalid(comboBox, ComboBox.SelectedItemProperty, nameof(InvalidVm.SelectedItem));
                StaRunner.PumpUntil(
                    () => sawEmpty && Equals(presenter.Content, "Required value missing"),
                    "the validation error cycles through empty and is restored");
                Assert.Equal(Visibility.Visible, presenter.Visibility);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TextBox_validation_error_does_not_cycle_when_ShowValidationError_is_false()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var textBox = new TextBox { Width = 240 };
            TextBoxAssist.SetShowValidationError(textBox, false);
            var window = new Window { Content = textBox, Width = 400, Height = 200 };
            window.Show();
            try
            {
                var presenter = FindValidationPresenter(textBox);
                var sawEmpty = false;
                TrackEmptyContent(presenter, () => sawEmpty = true);
                BindAlwaysInvalid(textBox, TextBox.TextProperty, nameof(InvalidVm.Text));
                StaRunner.PumpBackgroundPasses(3);
                Assert.Equal(Visibility.Collapsed, presenter.Visibility);
                Assert.False(sawEmpty);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Banner_default_open_cycles_once_on_first_loaded()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var banner = new Banner { Header = "Saved", Content = "Body text" };
            var loadedCount = 0;
            var sawEmptyOnLoaded = false;
            banner.Loaded += (_, _) =>
            {
                loadedCount++;
                sawEmptyOnLoaded = banner.Header is string { Length: 0 };
            };
            var window = new Window { Content = banner, Width = 600, Height = 300 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(
                    () => loadedCount >= 1 && Equals(banner.Header, "Saved") && Equals(banner.Content, "Body text"),
                    "the default-open banner cycles on first Loaded and restores");
                Assert.True(sawEmptyOnLoaded);

                sawEmptyOnLoaded = false;
                window.Content = null;
                window.Content = banner;
                StaRunner.PumpUntil(() => loadedCount >= 2, "the banner loads again after reparenting");
                StaRunner.PumpBackgroundPasses(3);
                Assert.False(sawEmptyOnLoaded);
                Assert.Equal("Saved", banner.Header);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Banner_announcement_restore_prefers_the_fresh_bound_value()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var source = new TextSource("Bound title");
            var banner = new Banner { IsOpen = false, Content = "Body text" };
            banner.SetBinding(Banner.HeaderProperty, new Binding(nameof(TextSource.Text)) { Source = source });
            var window = new Window { Content = banner, Width = 600, Height = 300 };
            window.Show();
            try
            {
                banner.SetCurrentValue(Banner.IsOpenProperty, true);
                Assert.Equal(string.Empty, banner.Header);

                source.Text = "Changed title";
                StaRunner.PumpUntil(
                    () => Equals(banner.Header, "Changed title"),
                    "the fresh bound header wins over the captured string");
                Assert.Equal("Changed title", banner.Header);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void SnackbarMessage_announcement_restore_prefers_the_fresh_bound_value()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var source = new TextSource("Old body");
            var message = new SnackbarMessage();
            message.SetBinding(ContentControl.ContentProperty, new Binding(nameof(TextSource.Text)) { Source = source });
            Assert.Equal("Old body", message.Content);

            message.CycleTextForAnnouncement();
            Assert.Equal(string.Empty, message.Content);

            source.Text = "New body";
            StaRunner.PumpUntil(
                () => Equals(message.Content, "New body"),
                "the fresh bound body wins over the captured string");
            Assert.Equal("New body", message.Content);
        });
    }

    private static ContentPresenter FindValidationPresenter(Control control)
    {
        // Template.FindName does not search this dictionary-loaded template
        // namescope; walk the realized template tree and pump until the
        // template is applied.
        ContentPresenter? presenter = null;
        StaRunner.PumpUntil(
            () => (presenter = FindNamedPresenter(control)) is not null,
            "the validation presenter exists in the applied template");
        return presenter!;
    }

    private static ContentPresenter? FindNamedPresenter(DependencyObject root)
    {
        var pending = new Stack<DependencyObject>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            var count = VisualTreeHelper.GetChildrenCount(current);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(current, i);
                if (child is ContentPresenter candidate && candidate.Name == "PART_ValidationError")
                {
                    return candidate;
                }

                pending.Push(child);
            }
        }

        return null;
    }

    private static void BindAlwaysInvalid(FrameworkElement target, DependencyProperty property, string path)
    {
        // A public-API validation error: an IDataErrorInfo source that always
        // reports the same message, so the binding validation broker adds it
        // to the attached errors collection on the initial transfer.
        target.SetBinding(property, new Binding(path)
        {
            Source = new InvalidVm(),
            Mode = BindingMode.OneWay,
            ValidatesOnDataErrors = true,
            NotifyOnValidationError = true,
        });
        target.GetBindingExpression(property)?.UpdateTarget();
    }

    private sealed class InvalidVm : IDataErrorInfo
    {
        public string Text => string.Empty;

        public object? SelectedItem => null;

        public string Error => "Required value missing";

        public string this[string columnName] => "Required value missing";
    }

    private static void TrackEmptyContent(ContentPresenter presenter, Action onEmpty)
    {
        var descriptor = DependencyPropertyDescriptor.FromProperty(ContentPresenter.ContentProperty, typeof(ContentPresenter))!;
        descriptor.AddValueChanged(presenter, (_, _) =>
        {
            if (presenter.Content is null)
            {
                onEmpty();
            }
        });
    }

    private sealed class TextSource : INotifyPropertyChanged
    {
        private string _text;

        public TextSource(string text)
        {
            _text = text;
        }

        public string Text
        {
            get => _text;
            set
            {
                if (_text == value)
                {
                    return;
                }

                _text = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
