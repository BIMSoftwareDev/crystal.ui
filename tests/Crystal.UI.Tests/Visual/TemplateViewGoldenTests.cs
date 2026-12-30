#if CRYSTAL_GOLDENS
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Theming;
using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Visual regression of the Revit plugin template views (templates/crystal-revit-plugin): the clash pane
/// (a DockablePane UserControl) and the content of the results window are rendered offscreen in the light
/// and dark themes (round-22 F22-QA-06) by the host project Crystal.UI.TemplateHost, which compiles those
/// template files without the Revit API, and compared with golden images in VisualBaselines/template
/// resp. VisualBaselines/template-dark.
/// </summary>
public class TemplateViewGoldenTests
{
    private const double PaneWidth = 420;

    /// <summary>The baseline file names of the template views, without the extension. An explicit
    /// list on purpose: the inventory guard compares it against the folder, so a stale or missing
    /// golden fails (round-8 F8-QA-01 — folder-derived lists are circular).</summary>
    public static readonly string[] Baselines = { "clash-pane", "clash-results-window" };

    /// <summary>Loader-failure identities filtered out of the derivation (the Revit-facing
    /// types compiled into TemplateHost; the Revit assemblies ship reference-only and cannot
    /// load outside Revit), pinned as an ordered multiset of (exception type, missing assembly
    /// FileName) (round-22 F22-QA-08): a bare count pinned only the total, so an identity swap
    /// (one more RevitAPI failure, one fewer RevitAPIUI failure) netted to the same count and
    /// passed. Missing-assembly details are normalized to the file name only, so the pin is
    /// not bound to the CI runner's absolute bin path (round-22 harvest).</summary>
    private static readonly string[] ExpectedRevitApiFailureIdentities =
    [
        "System.IO.FileNotFoundException|RevitAPIUI, Version=25.4.60.0, Culture=neutral, PublicKeyToken=null",
        "System.IO.FileNotFoundException|RevitAPIUI.dll",
        "System.IO.FileNotFoundException|RevitAPIUI.dll",
        "System.IO.FileNotFoundException|RevitAPIUI.dll",
    ];

    /// <summary>Types excluded from the derivation through the load-safe namespace /
    /// assignability catches, pinned by full name (round-22 F22-QA-08): a loaded type whose
    /// base chain throws must not silently drop out of the derivation.</summary>
    private static readonly string[] ExpectedLoaderExclusions =
    [
        "namespace:CrystalRevitPlugin.ClashSearchHandler+<>c",
        "namespace:CrystalRevitPlugin.ClashSearchHandler+<>c__DisplayClass15_0",
        "namespace:CrystalRevitPlugin.ClashSearchHandler+<AbortOnUiThreadAsync>d__15",
        "namespace:CrystalRevitPlugin.ClashSearchHandler+<ObserveSearchAsync>d__14",
        "namespace:CrystalRevitPlugin.ClashSearchHandler+PendingRaise",
        "namespace:CrystalRevitPlugin.PluginApplication+<>c__DisplayClass8_0",
    ];

    [Fact]
    public void Every_template_view_has_a_golden()
    {
        // Derived from the template host assembly (the views TemplateHost compiles):
        // a new template view without a golden fails here instead of shipping untested (F9-QA-01).
        System.Type[] types;
        string[] revitFailureIdentities = [];
        try
        {
            types = typeof(ClashPaneView).Assembly.GetTypes();
        }
        catch (System.Reflection.ReflectionTypeLoadException ex)
        {
            // A template type that fails to load must not silently drop out of the derivation
            // (round-15 F15-QA-04): any loader failure mentioning a CrystalRevitPlugin type
            // fails here instead of shrinking the derived set behind the pinned baselines.
            // Exception (round-19 F19-OPS-07): the Revit-facing template types compiled into
            // TemplateHost reference the Revit API assemblies, which ship as reference-only
            // packages and cannot load outside Revit at all - their loader failures are
            // expected and filtered out, but the filtered identities are pinned above
            // (round-21 F21-QA-03 count, round-22 F22-QA-08 identities) so a new load-failing view mentioning RevitAPI fails instead
            // of dropping out; views never reference the Revit API, and the set of
            // compiled template files is pinned by the LogicTests completeness inventory.
            revitFailureIdentities = (ex.LoaderExceptions ?? System.Array.Empty<System.Exception>())
                .Where(e => e is not null && e.ToString().Contains("RevitAPI", StringComparison.Ordinal))
                .Select(e => LoaderFailureIdentity(e))
                .OrderBy(id => id, StringComparer.Ordinal)
                .ToArray();
            var templateFailures = (ex.LoaderExceptions ?? System.Array.Empty<System.Exception>())
                .Where(e => e is not null && e.ToString().Contains("CrystalRevitPlugin", StringComparison.Ordinal))
                .Where(e => !e!.ToString().Contains("RevitAPI", StringComparison.Ordinal))
                .Select(e => e!.GetType().Name + ": " + e!.Message)
                .ToArray();
            Assert.True(templateFailures.Length == 0,
                "Template types failed to load and would be invisible to the golden derivation: " + string.Join(" | ", templateFailures));
            types = ex.Types.Where(t => t is not null).ToArray()!;
        }
        catch (System.IO.FileNotFoundException)
        {
            // GetTypes() surface load failure (round-19): treat as an empty derivation
            // so the baseline comparison below fails with a readable diff, not a bare
            // loader exception. Revit-facing types still cannot load outside Revit.
            types = System.Array.Empty<System.Type>();
        }

        // Widest-predicate enumeration with exclusion pins (round-12 F12-QA-02): a template
        // view in a sub-namespace, without a public parameterless constructor, or deriving a
        // bare FrameworkElement fails here until it is pinned/reviewed, not silently skipped.
        // (A view TemplateHost does not compile at all is caught by the LogicTests completeness
        // inventory instead — round-12 F12-QA-03.)
        var loaderExclusions = new System.Collections.Generic.List<string>();
        var all = types
            .Where(t => IsTemplateNamespace(t, loaderExclusions) && !t.IsAbstract && SafeIsAssignableTo(t, typeof(FrameworkElement), loaderExclusions))
            .ToArray();
        var computedExclusions = loaderExclusions.Distinct(StringComparer.Ordinal).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(ExpectedLoaderExclusions.SequenceEqual(computedExclusions, StringComparer.Ordinal),
            "Template types were excluded through the load-safe catches (round-22 F22-QA-08): computed [" + string.Join(", ", computedExclusions) + "], pinned [" + string.Join(", ", ExpectedLoaderExclusions) + "]");
        Assert.True(ExpectedRevitApiFailureIdentities.SequenceEqual(revitFailureIdentities, StringComparer.Ordinal),
            "Template loader-failure identities drifted (round-22 F22-QA-08): computed [" + string.Join(", ", revitFailureIdentities) + "], pinned [" + string.Join(", ", ExpectedRevitApiFailureIdentities) + "]");

        string[] Names(Func<Type, bool> predicate) => all
            .Where(predicate)
            .Select(t => t.FullName!)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new string[0], Names(t => t.IsGenericTypeDefinition));
        Assert.Equal(new string[0], Names(t => t.GetConstructor(Type.EmptyTypes) is null));
        Assert.Equal(new string[0], Names(t => !SafeIsAssignableTo(t, typeof(UserControl)) && !SafeIsAssignableTo(t, typeof(Window))));

        var derived = all
            .Select(ToBaselineName)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(Baselines.OrderBy(n => n, StringComparer.Ordinal).ToArray(), derived);
    }

    // Load-safe assignability (round-19 F19-OPS-07 follow-up): resolving the base
    // chain of a Revit-facing template type throws (Revit API assemblies cannot
    // load outside Revit) instead of returning false.
    // Load-safe namespace check (round-19 F19-OPS-07 follow-up): Type.Namespace
    // resolves the declaring type, which throws for Revit-facing template types
    // whose Revit API assemblies cannot load outside Revit.
    private static bool IsTemplateNamespace(System.Type type, System.Collections.Generic.List<string>? exclusions = null)
    {
        string? ns;
        try
        {
            ns = type.Namespace;
        }
        catch (Exception ex) when (ex is System.IO.FileNotFoundException or System.TypeLoadException or System.BadImageFormatException)
        {
            exclusions?.Add("namespace:" + SafeTypeName(type));
            return false;
        }

        return ns == "CrystalRevitPlugin"
            || (ns?.StartsWith("CrystalRevitPlugin.", StringComparison.Ordinal) ?? false);
    }

    private static bool SafeIsAssignableTo(System.Type type, System.Type target, System.Collections.Generic.List<string>? exclusions = null)
    {
        try
        {
            return target.IsAssignableFrom(type);
        }
        catch (Exception ex) when (ex is System.IO.FileNotFoundException or System.TypeLoadException or System.BadImageFormatException)
        {
            exclusions?.Add("assignable:" + SafeTypeName(type));
            return false;
        }
    }

    private static string SafeTypeName(System.Type type)
    {
        try
        {
            return type.FullName ?? type.Name;
        }
        catch (Exception)
        {
            return type.Name;
        }
    }

    private static string LoaderFailureIdentity(System.Exception? ex)
    {
        var detail = ex is System.IO.FileNotFoundException fileNotFound
            ? NormalizeMissingAssembly(fileNotFound.FileName)
            : ex?.Message ?? string.Empty;
        return (ex?.GetType().FullName ?? ex?.GetType().Name ?? "?") + "|" + detail;
    }

    // FileNotFoundException.FileName carries the probing absolute path for file-based
    // loads (runner-specific); the file name alone is the stable identity component.
    private static string NormalizeMissingAssembly(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return string.Empty;
        var name = System.IO.Path.GetFileName(fileName.Trim());
        return name.Length > 0 ? name : fileName;
    }

    private static string ToBaselineName(System.Type type)
    {
        var name = type.Name.EndsWith("View", StringComparison.Ordinal) ? type.Name[..^4] : type.Name;
        var builder = new System.Text.StringBuilder();
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i > 0
                && (char.IsLower(name[i - 1]) || char.IsDigit(name[i - 1])
                    || (i + 1 < name.Length && char.IsLower(name[i + 1]))))
            {
                builder.Append('-');
            }

            builder.Append(char.ToLowerInvariant(c));
        }

        return builder.ToString();
    }

    [Fact]
    public void Clash_pane_matches_baseline()
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var host = new Border { Width = PaneWidth };
                host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
                host.Child = new ClashPaneView();

                host.Measure(new Size(PaneWidth, double.PositiveInfinity));
                host.Height = Math.Ceiling(host.DesiredSize.Height);

                var bitmap = VisualTestHost.Render(host, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(TemplateBaselinesDir(), Baselines[0], png!);
    }

    [Fact]
    public void Clash_results_window_content_matches_baseline()
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var window = new ClashResultsWindow();
                var content = (FrameworkElement)window.Content;
                window.Content = null;

                var host = new Border { Width = window.Width, Height = window.Height };
                host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
                host.Child = content;

                var bitmap = VisualTestHost.Render(host, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(TemplateBaselinesDir(), Baselines[1], png!);
    }

    [Fact]
    public void Dark_clash_pane_matches_baseline()
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true));

                var host = new Border { Width = PaneWidth };
                host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
                host.Child = new ClashPaneView();

                host.Measure(new Size(PaneWidth, double.PositiveInfinity));
                host.Height = Math.Ceiling(host.DesiredSize.Height);

                var bitmap = VisualTestHost.Render(host, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(VisualBaseline.FolderDir("template-dark"), Baselines[0], png!);
    }

    [Fact]
    public void Dark_clash_results_window_content_matches_baseline()
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true));

                var window = new ClashResultsWindow();
                var content = (FrameworkElement)window.Content;
                window.Content = null;

                var host = new Border { Width = window.Width, Height = window.Height };
                host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
                host.Child = content;

                var bitmap = VisualTestHost.Render(host, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(VisualBaseline.FolderDir("template-dark"), Baselines[1], png!);
    }

    private static string TemplateBaselinesDir() => VisualBaseline.FolderDir("template");
}
#endif
