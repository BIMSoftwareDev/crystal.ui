# Crystal UI

**Modern Design System and XAML Component Library for WPF**  
Combining the expressive, developer-friendly patterns of **Material Design** with the clean engineering aesthetic of **shadcn/ui**.

[![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](https://github.com/andreev777/Crystal.UI)
[![.NET 8.0-windows](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](https://github.com/andreev777/Crystal.UI)
[![WPF XAML](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](https://github.com/andreev777/Crystal.UI)

---

## Overview

**Crystal UI (`Crystal XAML ToolKit`)** is a versatile UI kit built for modern enterprise and desktop WPF applications. It is engineered around crisp typography, consistent spacing, a strict semantic color token system, and high visual-tree performance across both **.NET Framework 4.8** and **.NET 8**.

The repository consists of two projects:
- **`Crystal.UI`** — core library containing themes, design tokens, markup extensions, `*Assist` attached properties, and UI controls (`net48`; `net8.0-windows`).
- **`Crystal.UI.Demo`** — interactive showcase application featuring live theme switching, corner radius presets, and an integrated XAML inspector.

---

## Key Features

- **shadcn/ui Aesthetic + Material Design Patterns** — crisp borders, semantic surfaces (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), subtle micro-interactions, and Idiomatic WPF attached properties (`*Assist`).
- **Unified XAML Namespace** — all themes, controls, markup extensions, and Assist properties are exposed under a single schema `http://schemas.crystalui.dev/xaml` without cluttered `clr-namespace` declarations.
- **Two-Tier Color System (`Light` & `Dark`)** — base scales (`Crystal.Palette.*`), extended display palettes (`Crystal.Palette.Display.*`), semantic brushes (`Crystal.Brush.*`), and reactive markup extensions (`PaletteBrush` / `DisplayPaletteBrush`).
- **Dynamic Corner Radius Scale (`BaseRadius`)** — a single `BaseRadius` property on `CrystalTheme` recalculates the entire UI geometry (`Sm`..`Xl4` as well as component aliases `Control`, `Card`, `Button`, `Window`) on the fly.
- **Performance Out of the Box** — frozen brushes (`po:Freeze="True"`), auto-generated frozen `SolidColorBrush` palette instances, and lazy-cached vector icon geometries.
- **Lucide Vector Icons (`PackIcon`)** — built-in icon pack supporting size presets, `{crystal:PackIcon}` markup extension, transforms (`Flip`, `Rotation`, hardware-accelerated `Spin`), and semantic `PackIconContainer` backdrops.
- **Complete Windowing Infrastructure (`CrystalWindow`)** — custom chrome window with built-in slots for system `Banner`, `Snackbar` notification queue, in-window `DialogHost`, native modal dialogs (`CrystalDialog` / `CrystalErrorDialog`), and a modal dimming scope (`EnterModal()`).

---

## Quick Start

### 1. Install the Package

Install `Crystal.UI` via the .NET CLI or NuGet Package Manager (the appropriate `net48` or `net8.0-windows` target is selected automatically):

```bash
dotnet add package Crystal.UI
```

### 2. Configure `App.xaml`

Add `CrystalTheme` to your application resources. It automatically loads metrics, elevation shadows, the corner radius scale, the selected theme variant (`Light` or `Dark`), and — when `IncludeControls="True"` — implicit styles for standard WPF controls:

```xml
<Application x:Class="MyApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:crystal="http://schemas.crystalui.dev/xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <crystal:CrystalTheme Theme="Light"
                                      BaseRadius="6"
                                      IncludeControls="True" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

### 3. Use `CrystalWindow` and Controls

Use `CrystalWindow` as the root element of your window to enable custom window chrome along with the integrated dialog, banner, and notification hosts:

```xml
<crystal:CrystalWindow x:Class="MyApp.MainWindow"
                       xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                       xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                       xmlns:crystal="http://schemas.crystalui.dev/xaml"
                       Title="My Application"
                       Width="960"
                       Height="640">
    <Grid Margin="24">
        <Button HorizontalAlignment="Left"
                VerticalAlignment="Top"
                Content="Save Changes" />
    </Grid>
</crystal:CrystalWindow>
```

> **Note:** Make sure your code-behind (`MainWindow.xaml.cs`) either omits the explicit `: Window` base type on `partial class MainWindow` or inherits from `CrystalWindow`.

### 4. Control Theme and Radius from C#

Switch between `Light` and `Dark` themes at runtime:

```csharp
using Crystal.UI.Theming;

// Switch theme at runtime (Light / Dark)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Update the base corner radius (`BaseRadius`) dynamically on the active `CrystalTheme` instance:

```csharp
using System.Linq;
using System.Windows;
using Crystal.UI.Theming;

var crystalTheme = Application.Current.Resources.MergedDictionaries
    .OfType<CrystalTheme>()
    .FirstOrDefault();

if (crystalTheme is not null)
{
    crystalTheme.BaseRadius = 10; // Recalculates all Crystal.Radius.* tokens on the fly
}
```

You can also initialize `CrystalTheme` entirely in code-behind in a single pass (for example, when applying persisted user settings before showing the main window):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## WPF Resource Best Practices

- **Use `DynamicResource` for themes and radii:** When authoring custom styles, templates, or layouts, reference semantic brushes (`Crystal.Brush.*`) and radius tokens (`Crystal.Radius.*`) via `{DynamicResource ...}`. Using `{StaticResource ...}` captures the initial value at XAML load time and prevents elements from updating when `ThemeManager.SetTheme(...)` is called or `BaseRadius` changes.
- **Reactive palette markup extensions:** When binding directly to palette shades, prefer `{crystal:PaletteBrush ...}` and `{crystal:DisplayPaletteBrush ...}` so colors automatically adapt to theme changes without manual theme triggers.
- **Modular opt-in:** Set `IncludeControls="False"` on `CrystalTheme` if you only want to consume Crystal UI design tokens and palettes without overriding implicit styles for built-in WPF controls.

---

## Library Contents

### Design Tokens
| Category | Description |
| :--- | :--- |
| **Colors** | Semantic brushes `Crystal.Brush.*` (surfaces, accents, statuses `Primary`, `Success`, `Warning`, `Destructive`, `Done`, chart series `Chart.1`..`Chart.5`), plus base and `Display` palette scales. |
| **Tokens** | Typography (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), spacing scale `Crystal.Spacing.*` (`4..32 px`), standard control heights (`24..36 px`), and dynamic corner radius scale `Crystal.Radius.*`. |

### Components & Hosts
| Component | Purpose |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, native modal dialogs `CrystalDialog` and `CrystalErrorDialog`, in-window `DialogHost` overlay, and built-in banner/notification management. |
| **DrawerHost** | Slide-out side panels for navigation and contextual inspectors over content. |
| **Actionbar** | Floating inverse bar for batch and contextual actions featuring a selection counter, animations, and `Esc` dismissal. |
| **Banner & Snackbar** | System alert bars (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) and queued toast notifications. |
| **PackIcon** | Lucide vector icons, `{crystal:PackIcon}` markup extension, and `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Multi-variant and multi-size buttons, icon buttons, and customization via `ButtonAssist`. |
| **Input** | Text inputs, selectors, and form controls with placeholders, leading/trailing icons, and validation states. |
| **Card / GroupBox / Expander** | Surface containers with configurable corner radii and shadows (`ElevationAssist`), grouping boxes, and collapsible sections. |
| **Badge & Tag** | Compact status indicators, counters, and semantic tags. |
| **DataGrid / ListView / Tab / Menu** | Styled data grids, list views, tabs, context menus, `Divider`, `ProgressBar`, and custom `ScrollViewer`. |

---

## Demo Application (`Crystal.UI.Demo`)

The **`Crystal.UI.Demo`** project serves as interactive documentation and a live design-system sandbox:
- browse all variants, color schemes, and interactive states of every component;
- click the **`</>`** inspector button next to any sample (powered by `ShowMeTheXAML` and `AvalonEdit`) to inspect and copy ready-to-use XAML markup;
- test components instantly across **Light / Dark** themes and **BaseRadius** presets (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

---

## Repository Structure

```text
├── Crystal.UI/               # Core styles, themes, and controls library (net48; net8.0-windows)
├── Crystal.UI.Demo/          # Interactive component catalog and demo app
├── Crystal.UI.slnx           # XML Solution file
└── LICENSE.txt               # License agreement
```

---

## Requirements & Building from Source

### Package Consumers
- **OS:** Windows 10 / Windows 11 (or Windows Server with Desktop Experience)
- **Target Framework:** `.NET Framework 4.8` or `.NET 8.0+` (`net8.0-windows`)

### Building the Repository
- **IDE:** Visual Studio 2022 (**17.13+** or **17.10+** with `.slnx` preview enabled) or JetBrains Rider **2024.2+**
- **SDK:** `.NET Framework 4.8 Developer Pack` and `.NET 8 SDK` (**.NET SDK 9.0.200+** is recommended to build `.slnx` directly via the CLI)

Clone the repository and run the demo application from the command line:

```bash
git clone https://github.com/andreev777/Crystal.UI.git
cd Crystal.UI

# Build the solution (requires .NET SDK 9.0.200+ for .slnx CLI support)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo project directly (works with .NET 8 SDK)
dotnet run --project Crystal.UI.Demo -c Release -f net8.0-windows
```

---

## License

See [LICENSE.txt](https://github.com/andreev777/Crystal.UI/blob/main/LICENSE.txt) for licensing terms and conditions.