# CompanyTheme: a brand style on top of Crystal.UI

Crystal.UI derives every color from semantic brushes `Crystal.Brush.*`
(`Primary`, `Accent`, `Border`, `Foreground`, …). To recolor the application
to your brand you do not need to touch the library: override a few
semantic keys in your own dictionary merged **after** the theme.

## Minimal example

`Themes/CompanyTheme.xaml` in your application:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options">

    <!-- 1. Accent: Primary buttons, focus ring, links, selected items -->
    <SolidColorBrush x:Key="Crystal.Brush.Primary"        Color="#0057B8" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Primary.Hover"  Color="#004A9C" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Primary.Pressed" Color="#003F86" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Accent"          Color="#E6F0FA" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Accent.Foreground" Color="#003F86" po:Freeze="True" />

    <!-- 2. Shell: surfaces and borders -->
    <SolidColorBrush x:Key="Crystal.Brush.Background" Color="#FFFFFF" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Card"       Color="#FFFFFF" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Border"     Color="#D0D7DE" po:Freeze="True" />
</ResourceDictionary>
```

`App.xaml` — the brand dictionary is placed **after** the theme, so it wins during resource lookup:

```xml
<Application xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:crystal="http://schemas.crystalui.dev/xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <crystal:CrystalTheme Theme="Light" IncludeControls="False" />
                <ResourceDictionary Source="/Themes/CompanyTheme.xaml" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

## What to override first

| Token | What it colors |
| --- | --- |
| `Crystal.Brush.Primary`, `.Hover`, `.Pressed`, `.Foreground` | primary button, focus ring, links, active items |
| `Crystal.Brush.Accent`, `.Foreground` | selected rows, highlights, subtle surfaces |
| `Crystal.Brush.Background`, `Card`, `Popover`, `Background.Inset` | window and card surfaces |
| `Crystal.Brush.Border`, `Border.Muted` | frames and dividers |
| `Crystal.Brush.Foreground`, `Muted.Foreground`, `Pale.Foreground` | primary / secondary / tertiary text |

The full list of keys is in `src/Crystal.UI/Themes/Schemes/Light.xaml` (and `Dark.xaml`):
all 200+ semantic brushes are named by meaning.

## Dark theme

For a brand you need to override both variants: put the same set of keys
in `Themes/CompanyTheme.Dark.xaml` with colors for the dark background and switch the
dictionary together with `ThemeManager.SetTheme(...)`, or define only the accent —
it is the same in both themes.

## Fonts and headings

```xml
<!-- Your own heading font instead of Comfortaa -->
<FontFamily x:Key="Crystal.FontFamily.Heading">Segoe UI</FontFamily>
```

## Verification rules

- After changing the accent, run `python tools/contrast_audit.py` if you
  override `Primary`/`Accent`/`Destructive` — the text contrast on them
  must be at least 4.5:1. The audit checks the library's own themes; check
  your brand pairs against the same 4.5:1 text / 3:1 UI thresholds.
- The tests in `tests/Crystal.UI.Tests` keep an eye on Light/Dark key parity and
  reference resolvability: new or renamed keys in the theme must exist in all three schemes (Light, Dark and High Contrast).
