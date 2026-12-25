using System.Reflection;
using Crystal.UI.Converters;
using System.Windows.Media.Effects;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;
using System.Windows.Markup;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Smoke-tests every public control of Crystal.UI.Controls: the default constructor,
/// the template, Measure/Arrange and the offscreen render must not throw.
/// Catches theme/template breakage that the build does not reveal.
/// </summary>
public class ControlSmokeTests
{
    [Fact]
    public void Every_public_control_renders_offscreen_without_exception()
    {
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                // Light and Dark (round-15 F15-QA-05): every public control renders in both
                // schemes here; HighContrast has its own fact below.
                foreach (var variant in new[] { CrystalThemeVariant.Light, CrystalThemeVariant.Dark })
                {
                var theme = new CrystalTheme(variant, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var host = new Border
                {
                    Width = 320,
                    Height = 200,
                    Background = Brushes.White,
                };

                var assembly = typeof(CrystalWindow).Assembly;
                var controlTypes = assembly.GetExportedTypes()
                    .Where(t => typeof(FrameworkElement).IsAssignableFrom(t))
                    .Where(t => !t.IsAbstract && !t.IsGenericTypeDefinition)
                    .Where(t => !typeof(Window).IsAssignableFrom(t))
                    .Where(t => t.GetConstructor(Type.EmptyTypes) is not null)
                    .OrderBy(t => t.FullName, StringComparer.Ordinal)
                    .ToList();

                foreach (var type in controlTypes)
                {
                    try
                    {
                        var element = (FrameworkElement)Activator.CreateInstance(type)!;
                        host.Child = element;
                        VisualTestHost.Render(host, dpi: 96);
                    }
                    catch (TargetInvocationException ex) when (ex.InnerException is not null)
                    {
                        failures.Add($"{variant}/{type.Name}: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                    }
                    catch (Exception ex)
                    {
                        failures.Add($"{variant}/{type.Name}: {ex.GetType().Name}: {ex.Message}");
                    }
                    finally
                    {
                        host.Child = null;
                    }
                }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0,
            "Some controls did not render offscreen:\n" + string.Join("\n", failures));
    }

    [Fact]
    public void Dialog_windows_apply_their_template_in_every_scheme()
    {
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                // Every scheme (round-7 F7-QA-03): this fact previously applied the dialog templates
                // in Light only and never rendered them, so a Dark/HighContrast-only break shipped first.
                foreach (var variant in new[] { CrystalThemeVariant.Light, CrystalThemeVariant.Dark, CrystalThemeVariant.HighContrast })
                {
                    VisualTestHost.UseTheme(new CrystalTheme(variant, includeControls: true));

                    foreach (var (key, create) in new (string, Func<CrystalDialogBase>)[]
                             {
                                 ("Crystal.Dialog", () => new CrystalDialog()),
                                 ("Crystal.ErrorDialog", () => new CrystalErrorDialog()),
                             })
                    {
                        try
                        {
                            var dialog = create();
                            dialog.Width = 420;
                            dialog.Height = 260;
                            dialog.SetResourceReference(FrameworkElement.StyleProperty, key);
                            dialog.ApplyTemplate();
                            Assert.NotNull(dialog.Template);
                            dialog.Measure(new Size(420, 260));
                            dialog.Arrange(new Rect(0, 0, 420, 260));
                            VisualTestHost.Render(dialog, dpi: 96);
                        }
                        catch (Exception ex)
                        {
                            failures.Add(variant + "/" + key + ": " + ex.GetType().Name + ": " + ex.Message);
                        }
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0,
            "Dialog windows did not apply/render in every scheme:\n" + string.Join("\n", failures));
    }

    /// <summary>
    /// High-contrast render smoke (round-7 F7-QA-05): the HighContrast scheme previously ran only
    /// with includeControls: false, so a broken HC control template passed every test.
    /// </summary>
    [Fact]
    public void Every_public_control_renders_in_high_contrast()
    {
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.HighContrast, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var host = new Border
                {
                    Width = 320,
                    Height = 200,
                    Background = Brushes.White,
                };

                var assembly = typeof(CrystalWindow).Assembly;
                var controlTypes = assembly.GetExportedTypes()
                    .Where(t => typeof(FrameworkElement).IsAssignableFrom(t))
                    .Where(t => !t.IsAbstract && !t.IsGenericTypeDefinition)
                    .Where(t => !typeof(Window).IsAssignableFrom(t))
                    .Where(t => t.GetConstructor(Type.EmptyTypes) is not null)
                    .OrderBy(t => t.FullName, StringComparer.Ordinal)
                    .ToList();

                foreach (var type in controlTypes)
                {
                    try
                    {
                        var element = (FrameworkElement)Activator.CreateInstance(type)!;
                        host.Child = element;
                        VisualTestHost.Render(host, dpi: 96);
                    }
                    catch (TargetInvocationException ex) when (ex.InnerException is not null)
                    {
                        failures.Add($"{type.Name}: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                    }
                    catch (Exception ex)
                    {
                        failures.Add($"{type.Name}: {ex.GetType().Name}: {ex.Message}");
                    }
                    finally
                    {
                        try
                        {
                            host.Child = null;
                        }
                        catch (Exception ex)
                        {
                            // Detach itself can throw for a control whose theme style is invalid
                            // in this scheme: name the type instead of letting it escape (F7-QA-05).
                            failures.Add($"{type.Name} (detach): {ex.GetType().Name}: {ex.Message}");
                        }
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0,
            "Some controls did not render in HighContrast:\n" + string.Join("\n", failures));
    }

    /// <summary>
    /// Inventory guard (round-7 F7-QA-03): the smoke enumeration silently skips Window-derived,
    /// generic-open and constructor-bound controls. Pin those shapes here so a new public control
    /// of any of them fails until it is reviewed and added explicitly (the dialog fact above covers
    /// the Window-derived shapes by applying and rendering their templates in every scheme).
    /// </summary>
    [Fact]
    public void Every_exempted_control_shape_is_pinned()
    {
        var assembly = typeof(CrystalWindow).Assembly;

        string[] Names(Func<Type, bool> predicate) => assembly.GetExportedTypes()
            .Where(t => typeof(FrameworkElement).IsAssignableFrom(t) && !t.IsAbstract && predicate(t))
            .Select(t => t.FullName!)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new[]
        {
            "Crystal.UI.Controls.CrystalDialog",
            "Crystal.UI.Controls.CrystalErrorDialog",
            "Crystal.UI.Controls.CrystalWindow"
        }, Names(t => typeof(Window).IsAssignableFrom(t)));
        Assert.Equal(new string[0], Names(t => t.IsGenericTypeDefinition && !typeof(Window).IsAssignableFrom(t)));
        Assert.Equal(new string[0], Names(t => t.GetConstructor(Type.EmptyTypes) is null
            && !t.IsGenericTypeDefinition && !typeof(Window).IsAssignableFrom(t)));
    }

    [Fact]
    public void Crystal_namespace_maps_controls_converters_and_localization()
    {
        StaRunner.Run(() =>
        {
            var window = XamlReader.Parse(
                "<crystal:CrystalWindow xmlns:crystal=\"http://schemas.crystalui.dev/xaml\" Width=\"10\" Height=\"10\" />");
            Assert.IsType<CrystalWindow>(window);

            var icon = XamlReader.Parse(
                "<crystal:PackIcon xmlns:crystal=\"http://schemas.crystalui.dev/xaml\" Kind=\"House\" />");
            Assert.IsType<PackIcon>(icon);

            // The name promises converters and localization too (round-7 F7-QA-10): parse both
            // through the same prefix, so a broken inner-namespace mapping fails here.
            var converter = XamlReader.Parse(
                "<crystal:BooleanToVisibilityConverter xmlns:crystal=\"http://schemas.crystalui.dev/xaml\" />");
            Assert.IsType<Crystal.UI.Converters.BooleanToVisibilityConverter>(converter);

            var caption = XamlReader.Parse(
                "<TextBlock xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:crystal=\"http://schemas.crystalui.dev/xaml\" Text=\"{x:Static crystal:CrystalStrings.DialogAccept}\" />");
            Assert.Equal(Crystal.UI.Localization.CrystalStrings.DialogAccept, ((TextBlock)caption).Text);
        });
    }

    /// <summary>Finds a named element in the realized visual tree: template parts live in the
    /// template namescope, which bare FindName on the templated root does not search.</summary>
    private static bool HasNamedDescendant(DependencyObject root, string name, Type? expectedType = null)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is FrameworkElement element && element.Name == name && (expectedType is null || expectedType.IsInstanceOfType(element)))
                return true;
            if (HasNamedDescendant(child, name, expectedType))
                return true;
        }

        return false;
    }

    /// <summary>[TemplatePart] attributes declared in this assembly only: GetCustomAttributes
    /// with inherit:true would also surface BCL base-class parts (e.g. ScrollViewer's scroll bars
    /// on TabStripScrollViewer) that Crystal's own templates never provide.</summary>
    private static IEnumerable<TemplatePartAttribute> DeclaredTemplateParts(Type type)
    {
        for (var t = type; t is not null && t.Assembly == typeof(CrystalWindow).Assembly; t = t.BaseType)
        {
            foreach (var attr in t.GetCustomAttributes<TemplatePartAttribute>(inherit: false))
            {
                yield return attr;
            }
        }
    }

    /// <summary>Reads the applied template through the concrete kind: Template lives on Control
    /// (and on Window), not on bare FrameworkElement.</summary>
    private static ControlTemplate? TemplateOf(FrameworkElement element)
    {
        if (element is System.Windows.Controls.Control templated)
            return templated.Template;
        if (element is System.Windows.Window window)
            return window.Template;
        return null;
    }

    /// <summary>
    /// PART_ contract guard (round-7 F7-QA-11): every PART_ name a whitelisted composite control's
    /// own template declares must exist in its realized visual tree, so renaming a part in XAML
    /// fails here instead of silently detaching the code-behind lookup. Item and header
    /// sub-templates are out of scope: only templates whose TargetType is the control itself count.
    /// Parts realized only while a popup or dialog is actually open (the DialogHost card
    /// transforms and popup content, the PopupBox popup content) are excluded: a standalone
    /// template never creates them.
    /// </summary>
    [Fact]
    public void Template_parts_exist_on_their_controls()
    {
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                var assembly = typeof(CrystalWindow).Assembly;

                foreach (var (typeName, parts) in new (string, string[])[]
                         {
                             ("CrystalWindow", new[] { "PART_Banner", "PART_DialogHost", "PART_Snackbar" }),
                             ("DialogHost", new[] { "PART_ContentCoverGrid", "PART_MainContentHost", "PART_OverlayFadeHost", "PART_Popup" }),
                             ("DrawerHost", new[] { "PART_BottomDrawer", "PART_BottomDrawerShadow", "PART_BottomDrawerSurface", "PART_ContentCover", "PART_LeftDrawer", "PART_LeftDrawerShadow", "PART_LeftDrawerSurface", "PART_MainContent", "PART_RightDrawer", "PART_RightDrawerShadow", "PART_RightDrawerSurface", "PART_TopDrawer", "PART_TopDrawerShadow", "PART_TopDrawerSurface" }),
                             ("NavigationRail", new[] { "PART_NavigationItemsControl" }),
                             ("PopupBox", new[] { "PART_Popup", "PART_Toggle" }),
                             ("SideNavigation", new[] { "PART_NavigationItemsControl" }),
                             ("Snackbar", new[] { "PART_Backdrop", "PART_ShadowLayer", "PART_SurfaceBorder", "PART_ToastHost" }),
                         })
                {
                    try
                    {
                        var type = assembly.GetType("Crystal.UI.Controls." + typeName, throwOnError: true)!;
                        var control = (FrameworkElement)Activator.CreateInstance(type)!;
                        var host = control is Window ? null : new Border { Width = 320, Height = 200 };
                        if (host is not null)
                        {
                            // Realize in a tree (implicit styles resolve there) without a Window:
                            // VisualTestHost.Render closes its window and detaches the control again,
                            // which would un-realize the template before the FindName checks below.
                            host.Child = control;
                            host.Measure(new Size(320, 200));
                            host.Arrange(new Rect(0, 0, 320, 200));
                            control.ApplyTemplate();
                        }
                        else
                        {
                            control.ApplyTemplate();
                        }

                        if (TemplateOf(control) is null)
                        {
                            // Keyed-style controls get no template standalone: assign the keyed
                            // style a consumer would set in XAML, then realize it.
                            var keys = typeName == "CrystalWindow"
                                ? new[] { "Crystal.Window", "Crystal.CrystalWindow" }
                                : new[] { "Crystal." + typeName };
                            foreach (var styleKey in keys)
                            {
                                control.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
                                control.ApplyTemplate();
                                if (TemplateOf(control) is not null)
                                    break;
                            }

                            if (host is not null)
                            {
                                host.Measure(new Size(320, 200));
                                host.Arrange(new Rect(0, 0, 320, 200));
                                control.ApplyTemplate();
                            }
                        }

                        foreach (var part in parts)
                        {
                            if (!HasNamedDescendant(control, part))
                                failures.Add(typeName + ": " + part + " not found");
                        }
                    }
                    catch (Exception ex)
                    {
                        failures.Add(typeName + ": " + ex.GetType().Name + ": " + ex.Message);
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0,
            "Missing template parts:\n" + string.Join("\n", failures));
    }

    /// <summary>
    /// TemplatePart guard (round-8 F8-QA-02): every control annotated with [TemplatePart] must
    /// actually contain those named elements once its template is realized, so a renamed XAML
    /// part (or a wrong [TemplatePart] attribute) fails here. Parts realized only while a popup
    /// or dialog is actually open are excluded (same list as Template_parts_exist_on_their_controls).
    /// </summary>
    [Fact]
    public void TemplatePart_attributes_match_realized_templates()
    {
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                var assembly = typeof(CrystalWindow).Assembly;
                var types = assembly.GetExportedTypes()
                    .Where(t => typeof(FrameworkElement).IsAssignableFrom(t) && !t.IsAbstract && !t.IsGenericTypeDefinition)
                    .Where(t => DeclaredTemplateParts(t).Any())
                    .Where(t => t.GetConstructor(Type.EmptyTypes) is not null)
                    .OrderBy(t => t.FullName, StringComparer.Ordinal)
                    .ToList();

                foreach (var type in types)
                {
                    try
                    {
                        var control = (FrameworkElement)Activator.CreateInstance(type)!;
                        var host = control is Window ? null : new Border { Width = 320, Height = 200 };
                        if (host is not null)
                        {
                            host.Child = control;
                            host.Measure(new Size(320, 200));
                            host.Arrange(new Rect(0, 0, 320, 200));
                            control.ApplyTemplate();
                        }
                        else
                        {
                            control.ApplyTemplate();
                        }

                        if (TemplateOf(control) is null)
                        {
                            // Keyed-style controls get no template standalone: assign the keyed
                            // style a consumer would set in XAML, then realize it.
                            var keys = type.Name switch
                            {
                                "CrystalWindow" => new[] { "Crystal.Window", "Crystal.CrystalWindow" },
                                "CrystalDialog" => new[] { "Crystal.Dialog" },
                                "CrystalErrorDialog" => new[] { "Crystal.ErrorDialog" },
                                _ => new[] { "Crystal." + type.Name },
                            };
                            foreach (var styleKey in keys)
                            {
                                control.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
                                control.ApplyTemplate();
                                if (TemplateOf(control) is not null)
                                    break;
                            }

                            if (host is not null)
                            {
                                host.Measure(new Size(320, 200));
                                host.Arrange(new Rect(0, 0, 320, 200));
                                control.ApplyTemplate();
                            }
                        }

                        if (TemplateOf(control) is null)
                        {
                            failures.Add(type.Name + ": no template realized (no implicit or Crystal.<Type> style)");
                            continue;
                        }

                        foreach (var attr in DeclaredTemplateParts(type))
                        {
                            // Dialog buttons are realized only for a configured/open dialog
                            // (setting Message alone does not realize them — verified on CI).
                            if ((type.Name, attr.Name) is ("DialogHost", "PART_CardScaleTransform") or ("DialogHost", "PART_CardTranslateTransform") or ("DialogHost", "PART_PopupContentElement") or ("PopupBox", "PART_PopupContentControl") or ("CrystalDialog", "PART_AcceptButton") or ("CrystalDialog", "PART_RejectButton") or ("CrystalDialog", "PART_CancelButton") or ("CrystalDialog", "PART_CopyTextButton") or ("CrystalErrorDialog", "PART_AcceptButton") or ("CrystalErrorDialog", "PART_RejectButton") or ("CrystalErrorDialog", "PART_CancelButton") or ("CrystalErrorDialog", "PART_CopyTextButton"))
                                continue;

                            if (!HasNamedDescendant(control, attr.Name, attr.Type))
                                failures.Add(type.Name + ": " + attr.Name + " (" + attr.Type.Name + ") not found");
                        }
                    }
                    catch (Exception ex)
                    {
                        failures.Add(type.Name + ": " + ex.GetType().Name + ": " + ex.Message);
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0, "TemplatePart mismatches:\n" + string.Join("\n", failures));
    }

    [Fact]
    public void Virtualizing_grid_renders_a_thousand_rows()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var grid = new DataGrid
                {
                    AutoGenerateColumns = true,
                    IsReadOnly = true,
                };
                grid.ItemsSource = Enumerable.Range(0, 1000).Select(i => new VirtualizationRow(i)).ToList();

                var host = new Border
                {
                    Width = 640,
                    Height = 320,
                    Background = Brushes.White,
                    Child = grid,
                };
                VisualTestHost.Render(host, 96);

                Assert.Equal(1000, grid.Items.Count);
                Assert.True(VirtualizingPanel.GetIsVirtualizing(grid), "the DataGrid template turned virtualization off");
                Assert.True(VirtualizingPanel.GetIsVirtualizingWhenGrouping(grid),
                    "the DataGrid template is expected to keep virtualization on when grouping (docs/PERF.md)");

                var realized = 0;
                CountRows(grid, ref realized);
                Assert.InRange(realized, 1, 100);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    private static void CountRows(DependencyObject parent, ref int count)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is DataGridRow)
                count++;
            CountRows(child, ref count);
        }
    }

    private sealed class VirtualizationRow(int id)
    {
        public int Id { get; } = id;
    }
    [Fact]
    public void Shadow_mask_cache_is_bounded()
    {
        // The mask cache evicts oldest-first past 128 entries instead of growing by one entry
        // per distinct resize size for the session (F10-PERF-01); repeat sizes hit the cache.
        StaRunner.Run(() =>
        {
            ShadowOpacityMaskConverter.ClearMaskCache();
            var blur = new DropShadowEffect { BlurRadius = 8 };
            for (var i = 0; i < 200; i++)
                _ = ShadowOpacityMaskConverter.Instance.Convert(new object[] { 100.0 + i, 50.0, Elevation.Medium }, typeof(Brush), blur, CultureInfo.InvariantCulture);

            Assert.True(ShadowOpacityMaskConverter.CachedMaskCount <= 128);
            var count = ShadowOpacityMaskConverter.CachedMaskCount;
            _ = ShadowOpacityMaskConverter.Instance.Convert(new object[] { 299.0, 50.0, Elevation.Medium }, typeof(Brush), blur, CultureInfo.InvariantCulture);
            Assert.Equal(count, ShadowOpacityMaskConverter.CachedMaskCount);
        });
    }
}
