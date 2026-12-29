<div align="center">

<img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**A modern design system and XAML component library for WPF**  
The expressiveness and convenient patterns of **Material Design** combined with the terse engineering aesthetics of **shadcn/ui**.

Targets .NET Framework 4.8, .NET 8 and .NET 10 — including the Revit 2024, 2025–2026 and 2027 APIs.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#requirements-and-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#requirements-and-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#requirements-and-build)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#key-features)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/LICENSE.txt)

</div>

---

> **Fork.** This is a fork of [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> The fork's package is `BIMSoftwareDev.Crystal.UI` (NuGet), the repository is [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Fork changes are in [CHANGELOG.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/CHANGELOG.md), the audits are in [docs/AUDIT-2026-12.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12.md) (round 1) and [docs/AUDIT-2026-12-round2.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round2.md) (round 2), and [docs/AUDIT-2026-12-round4.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round4.md) (round 4), [docs/AUDIT-2026-12-round5.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round5.md) (round 5), [docs/AUDIT-2026-12-round6.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round6.md) (round 6) and [docs/AUDIT-2026-12-round7.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round7.md) (round 7), [docs/AUDIT-2026-12-round8.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round8.md) (round 8), [docs/AUDIT-2026-12-round9.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round9.md) (round 9) and [docs/AUDIT-2026-12-round10.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round10.md) (round 10), the rules of participation are in [CONTRIBUTING.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/CONTRIBUTING.md).
> The audits continue in [docs/AUDIT-2026-12-round11.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round12.md) (round 12) and [docs/AUDIT-2026-12-round13.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round13.md) (round 13).

## Documentation

- [docs/README.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/README.md) — The documentation index: every guide in `docs/` with one line.
- [docs/TOKENS.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/TOKENS.md) — The token glossary: every `Crystal.Brush.*` brush (Light/Dark in hex), the metrics and the shadows — generated from
  the theme (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/COMPANY-THEME.md) — A brand style on top of Crystal.UI: a brand in 6–10 keys.
- [docs/COMPONENTS.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/COMPONENTS.md) — The demo sections by component — generated from the `DemoSection` headers of the demo views
  (`tools/gen_components_doc.py`).
- [docs/LOCALIZATION.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/LOCALIZATION.md) — The UI languages (English by default and the satellites), switching the culture at runtime, adding a language,
  right-to-left.
- [docs/REVIT-PLUGIN.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/REVIT-PLUGIN.md) — Crystal.UI in a Revit plugin: the `dotnet new` template, the shared theme, a DockablePane, long-running work, the
  non-layered window opt-out and the icon subset.
- [docs/MIGRATION.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/MIGRATION.md) — Migrating from upstream `Crystal.UI` 1.0.0 (or your own styles) to this fork; the 1.1.0 → 1.2.0 notes (English by
  default).
- [docs/SEMVER.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/SEMVER.md) — The public API, SemVer and deprecation.
- [docs/RELEASE.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/RELEASE.md) — The release checklist: version, annotated tag, the `pack` job, NuGet.
- [docs/PERF.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/PERF.md) — Startup and per-window cost: the recorded CI numbers, the budgets, one theme per process, the assembly size.
- [docs/A11Y-FOCUS.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/A11Y-FOCUS.md) — Keyboard focus, the contrast tokens, Windows High Contrast and the manual Windows checklist.
- [docs/AUDIT-2026-12.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12.md) — The first round of the audit: the architecture, consumer, QA, docs and security findings.
- [docs/AUDIT-2026-12-round2.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round2.md) — The second round of the audit: what was still open after the first one.
- [docs/AUDIT-2026-12-round4.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round4.md) — The round-4 by-role audit: the register (P0–P3), the plan and its closure in 1.2.0.
- [docs/AUDIT-2026-12-round5.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round5.md) — The round-5 by-role audit: the register (P0–P3) and the follow-up plan after 1.2.0 and the net10 target.
- [docs/AUDIT-2026-12-round6.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round6.md) — The round-6 design-system audit: the register (P0–P3) by thirteen roles and the follow-up plan after 1.3.2.
- [docs/AUDIT-2026-12-round7.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round7.md) — The round-7 audit of the design system: the register (P0–P3) by thirteen roles and the follow-up plan (slices 7-A to 7-D).
- [docs/AUDIT-2026-12-round8.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round8.md) — The round-8 audit: the register (P0–P3) by thirteen roles and the follow-up plan (slices 8-A to 8-D).
- [docs/AUDIT-2026-12-round9.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round9.md) — The round-9 audit: average 6.69, 164 findings (P0 0 · P1 8 · P2 54 · P3 102) and the follow-up plan (slices 9-A to 9-D).
- [docs/AUDIT-2026-12-round10.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round10.md) — The round-10 audit: average 6.85, 133 findings (P0 0 · P1 10 · P2 54 · P3 69) and the follow-up plan (slices 10-A to 10-D).
- [docs/AUDIT-2026-12-round11.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round11.md) — The round-11 audit: average 6.54, 157 findings (P0 1 · P1 11 · P2 55 · P3 90) and the follow-up plan (slices 11-A to 11-D).
- [docs/AUDIT-2026-12-round12.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round12.md) — The round-12 audit: average 6.77, 155 findings (P0 0 · P1 17 · P2 64 · P3 74) and the follow-up plan (slices 12-A to 12-D, shipped in 1.20.0–1.22.0).
- [docs/AUDIT-2026-12-round13.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round13.md) — The round-13 audit: average 7.62, 134 findings (P0 0 · P1 6 · P2 32 · P3 96) and the follow-up plan (slices 13-A to 13-D).
- [docs/AUDIT-2026-12-round14.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round14.md) — The round-14 audit: average 7.77, 131 findings (P0 0 · P1 2 · P2 29 · P3 100) and the follow-up plan (slices 14-A to 14-D).
- [docs/AUDIT-2026-12-round15.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round15.md) — The round-15 audit: average 7.15, 140 findings (P0 0 · P1 20 · P2 47 · P3 73) and the follow-up plan (slices 15-A to 15-D).
- [docs/AUDIT-2026-12-round16.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round16.md) — The round-16 audit: average 7.15, 135 findings (P0 0 · P1 19 · P2 55 · P3 61) and the follow-up plan (slices 16-A to 16-D).
- [docs/AUDIT-2026-12-round17.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round17.md) — The round-17 audit: average 7.08, 52 findings (P0 0 · P1 4 · P2 19 · P3 29) and the follow-up plan (slices 17-A to 17-D).
- [docs/AUDIT-2026-12-round18.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round18.md) — The round-18 audit: average 7.23, 69 findings (P0 0 · P1 0 · P2 17 · P3 52) and the follow-up plan (slices 18-A to 18-D).
- [docs/AUDIT-2026-12-round19.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round19.md) — The round-19 audit: average 6.92, 73 findings (P0 0 · P1 6 · P2 27 · P3 40) and the follow-up plan (slices 19-A to 19-D).
- [docs/AUDIT-2026-12-round20.md](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/AUDIT-2026-12-round20.md) — The round-20 audit: average 7.15, 91 findings (P0 0 · P1 3 · P2 32 · P3 56) and the follow-up plan (slices 20-A to 20-H).

## About the project

**Crystal UI (`Crystal XAML ToolKit`)** — a general-purpose UI kit for building modern corporate and desktop WPF applications. The library is designed around clean typography, well-measured spacing, a strict system of semantic color tokens and high visual tree performance on both classic **.NET Framework 4.8** and **.NET 8** and **.NET 10**.

The repository contains three product projects (plus the test projects under `tests/` and the template package under `templates/`):
- **`Crystal.UI`** — the main library of themes, tokens, markup extensions, Assist properties and controls (`net48`; `net8.0-windows`; `net10.0-windows`).
- **`Crystal.UI.Demo`** — an interactive demo application (a component catalogue with live theme and radius switching and XAML source viewing).
- **`samples/CrystalClashRevitDemo`** — a sample of clash detection Revit plugin windows built on Crystal.UI (screenshots in `samples/CrystalClashRevitDemo/screenshots`).

---

## Key features

- **shadcn/ui aesthetics + Material Design patterns** — tidy outlines, semantic surfaces (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), unobtrusive micro-animations and attached properties familiar to WPF developers (`*Assist`).
- **A single XAML namespace** — all themes, controls, markup extensions and Assist properties are available through the shared schema `http://schemas.crystalui.dev/xaml` without a pile of `clr-namespace` entries.
- **Three built-in color schemes (`Light`, `Dark` and High Contrast)** — base scales (`Crystal.Palette.*`), extended palettes (`Crystal.Palette.Display.*`), semantic brushes (`Crystal.Brush.*`) and reactive markup extensions `PaletteBrush` / `DisplayPaletteBrush`.
- **A dynamic corner radius scale (`BaseRadius`)** — the single `BaseRadius` property on `CrystalTheme` recomputes the whole interface geometry (`Sm`..`Xl4` and the component aliases `Control`, `Card`, `Button`, `Window`) on the fly.
- **Performance out of the box** — brush freezing (`po:Freeze="True"`), automatic generation of frozen `SolidColorBrush` objects for palettes and lazy caching of vector icon geometry.
- **Lucide vector icons (`PackIcon`)** — a built-in icon set with size presets, the `{crystal:PackIcon}` markup extension, transforms (`Flip`, `Rotation`, hardware-backed `Spin`) and semantic backdrops `PackIconContainer`.
- **A complete window infrastructure (`CrystalWindow`)** — a custom window with built-in slots for the system `Banner`, the `Snackbar` notification queue, an in-window `DialogHost` and the modal `CrystalDialog` / `CrystalErrorDialog` windows.
- **Built for Revit plugins** — targets `net48` (Revit 2024), `net8.0-windows` (Revit 2025/2026) and `net10.0-windows` (Revit 2027 / .NET 10 hosts) from one package, ships a `dotnet new` Revit template, and themes panes and windows created by hand (`CrystalTheme` in `UserControl.Resources`; dialogs get the shared fallback theme).
- **High Contrast and 21 languages out of the box** — a third, system-color scheme that follows the Windows setting, and English-first UI strings with 20 satellite languages (see `docs/LOCALIZATION.md`).

Why a fork? The upstream 1.0.0 was the theme core; this fork adds the Revit hosts, the High Contrast scheme, the localization, the template and the test gates above. Fit for Revit-plugin work, compared with the established toolkits:

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Revit hosts (net48 + net8 + net10 presets) | yes | — | — | — | — |
| Light / Dark / High Contrast schemes | yes | — | — | — | — |
| 21 UI languages | yes | — | — | — | — |
| `dotnet new` Revit plugin template | yes | — | — | — | — |
| Package dependencies | none | — | — | — | — |

— means "not that toolkit's focus", not "missing": each of them is excellent at its own scope.

---

## Quick start

### 1. Installing the package

> **Not on nuget.org yet.** The fork cannot publish to nuget.org until its owner adds the NuGet API key, so
> `dotnet add package BIMSoftwareDev.Crystal.UI` answers "not found" today. Until then take
> `BIMSoftwareDev.Crystal.UI.*.nupkg` from the [latest GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> or build the package with `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` and add it to a local
> feed (`dotnet nuget add source artifacts --name crystal-local`). The template package
> `BIMSoftwareDev.Crystal.UI.Templates` is unpublished the same way — see the template section of
> `docs/REVIT-PLUGIN.md`.

Install the `BIMSoftwareDev.Crystal.UI` package through the .NET CLI or the NuGet package manager (the target framework `net48` or `net8.0-windows` or `net10.0-windows` is picked automatically):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

### 2. Wiring it up in `App.xaml`

Include the root `CrystalTheme` dictionary — it automatically loads the metrics, shadows, the radius scale and the chosen theme (`Light`, `Dark` or High Contrast) and, with `IncludeControls="True"`, applies the base styles to the stock WPF controls the theme covers (`DatePicker`, `Calendar` and `RichTextBox` keep the default Windows styles):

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

### 3. Using the window and components

For a custom title bar and the built-in dialog, banner and notification infrastructure, use `CrystalWindow` as the window's root element:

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
                Content="Save changes" />
    </Grid>
</crystal:CrystalWindow>
```

> **Note:** make sure that in the code-behind (`MainWindow.xaml.cs`) the `Window` base class is either removed from the `partial class MainWindow` declaration or replaced with `CrystalWindow`.

### 4. Controlling the theme and radius from C#

Switching the color scheme at runtime:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Changing the base corner radius (`BaseRadius`) dynamically through the connected `CrystalTheme` instance:

```csharp
using System.Linq;
using System.Windows;
using Crystal.UI.Theming;

var crystalTheme = Application.Current.Resources.MergedDictionaries
    .OfType<CrystalTheme>()
    .FirstOrDefault();

if (crystalTheme is not null)
{
    crystalTheme.BaseRadius = 10; // Recomputes the whole Crystal.Radius.* scale on the fly
}
```

If needed, `CrystalTheme` can be initialized programmatically in a single pass (for example, when applying user settings before the main window is shown):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Guidance on working with resources in WPF

- **`DynamicResource` for themes and radii:** when creating your own templates and containers, refer to the semantic brushes (`Crystal.Brush.*`) and the radius tokens (`Crystal.Radius.*`) through `{DynamicResource ...}`. Using `{StaticResource ...}` freezes the value at XAML load time, and elements will not update when `ThemeManager.SetTheme(...)` is called or `BaseRadius` changes.
- **Palette markup extensions:** to bind directly to the shades of the color scales with automatic reaction to a theme switch, use `{crystal:PaletteBrush ...}` and `{crystal:DisplayPaletteBrush ...}` instead of duplicating theme triggers by hand.
- **Modular inclusion:** if you only need the design tokens and palettes without overriding the implicit styles of stock WPF elements, set `IncludeControls="False"` on `CrystalTheme`.

---

## Library contents

### Design tokens
| Category | Description |
| :--- | :--- |
| **Colors** | Semantic brushes `Crystal.Brush.*` (surfaces, accents, the `Primary`, `Success`, `Warning`, `Destructive`, `Done` statuses, the `Chart.1`..`Chart.5` series), the base and `Display` palette scales. |
| **Tokens** | Typography (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), the spacing scale `Crystal.Spacing.*` (`4..32 px`), the standard control heights (`24..36 px`) and the dynamic `Crystal.Radius.*` scale. |

### Components and containers
| Component | Purpose |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, the native modal windows `CrystalDialog` and `CrystalErrorDialog`, the in-window overlay `DialogHost` and built-in banner/notification management. |
| **DrawerHost** | Slide-out side panes for navigation and contextual inspectors over the content. |
| **Actionbar** | A floating inverse bar for batch and contextual actions, with a selection counter, animation and closing on `Esc`. |
| **Banner & Snackbar** | System information strips (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) and the queue of pop-up notifications. |
| **PackIcon** | Lucide vector icons, the `{crystal:PackIcon}` markup extension and the `PackIconContainer` container (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Buttons of various variants and sizes, icon buttons and configuration through `ButtonAssist`. |
| **Input** | Input fields, selectors and text controls with support for hints, icons and validation states. |
| **Card / GroupBox / Expander** | Surface cards with radius and shadow control (`ElevationAssist`), grouping and collapsible blocks. |
| **Badge & Tag** | Compact indicators, counters and semantic labels. |
| **DataGrid / ListView / Tab / Menu** | Styled grids, lists, tabs, context menus, `Divider`, `ProgressBar` and a custom `ScrollViewer`. |

---

## Demo application (`Crystal.UI.Demo`)

The **`Crystal.UI.Demo`** project serves as living documentation and a sandbox for the design system:
- viewing every styling variant, color scheme and state of each control;
- an inspector button **`</>`** next to any example (based on `ShowMeTheXAML` and `AvalonEdit`) for viewing and copying the ready XAML markup;
- instant checking of components in the **Light / Dark / High Contrast** themes and at different **BaseRadius** presets (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

<img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/1.png" alt="Demo home page" />
<img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/2.png" alt="Button page" />
<img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/3.png" alt="Card page" />
<img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/4.png" alt="Input page" />
<img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/5.png" alt="TreeView page" />
<img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/6.png" alt="Snackbar page" />
---

## Showcase: clash detection plugin windows (`samples/CrystalClashRevitDemo`)

The demo windows of a hypothetical Revit plugin **ClashCheck**, assembled only from the library's controls and tokens:
clash search, a results grid, a clash card and a rules editor in the dark theme.
XAML sources are in `samples/CrystalClashRevitDemo/Windows`, HTML previews are in
`samples/CrystalClashRevitDemo/preview`, the gallery is `samples/CrystalClashRevitDemo/screenshots.html`.

<table>
<tr>
<td><img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/samples/CrystalClashRevitDemo/screenshots/01-search.png" alt="ClashCheck · Revit 2024" /></td>
<td><img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/samples/CrystalClashRevitDemo/screenshots/02-results.png" alt="ClashCheck · Clash search results (demo data)" /></td>
</tr>
<tr>
<td><img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/samples/CrystalClashRevitDemo/screenshots/03-detail.png" alt="ClashCheck · Clash card" /></td>
<td><img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/samples/CrystalClashRevitDemo/screenshots/04-rules-dark.png" alt="ClashCheck · Clash rules" /></td>
</tr>
</table>

### Composites for plugins (`Crystal.UI.Demo`)

Ready-made composite blocks from the demo application (no new controls — only `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): a model browser, a rules editor and a clash card.
HTML previews are in `docs/preview/composites`.

<table>
<tr>
<td><img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/composites/model-browser.png" alt="Model browser (plugin composite)" /></td>
</tr>
<tr>
<td><img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/composites/rules-editor.png" alt="Clash rules editor (plugin composite)" /></td>
</tr>
<tr>
<td><img src="https://github.com/BIMSoftwareDev/crystal.ui/raw/main/docs/composites/element-card.png" alt="Element card (plugin composite)" /></td>
</tr>
</table>
---

## Repository structure

```text
├── src/Crystal.UI/            # The library: styles, themes, controls (net48; net8.0-windows; net10.0-windows)
├── src/Crystal.UI.Demo/       # Demo application and interactive component catalogue
├── samples/CrystalClashRevitDemo/ # Sample windows of the clash detection Revit plugin
├── templates/crystal-revit-plugin/ # `dotnet new` template of a Revit plugin (template package BIMSoftwareDev.Crystal.UI.Templates, not yet on nuget.org)
├── tests/Crystal.UI.Tests/    # xUnit tests and visual baselines
├── tests/Crystal.UI.LogicTests/    # plain-net8.0 logic tests (any OS, no WPF)
├── tests/Crystal.UI.TemplateHost/  # template sources compiled without the Revit API
├── tools/                     # contrast, tokens, icons and README scripts
├── docs/                      # guides, audits, screenshots
├── Crystal.UI.slnx            # Solution file (XML Solution format)
└── LICENSE.txt                # License agreement
```

---

## Requirements and build

### Using the package in an application
- **OS:** Windows 10 / Windows 11 (or Windows Server with Desktop Experience support)
- **Target framework:** `.NET Framework 4.8` or `.NET 8.0+` (`net8.0-windows`, `net10.0-windows`)
- **Deprecation notice:** the `net48` and `net8.0-windows` assets are deprecated as of 1.44.1 and scheduled for removal in 2.0.0 (single `net10.0-windows` asset for Revit 2025.5+ / 2026.5+ / 2027); see `docs/SEMVER.md` (Target framework support). Projects that must stay on `net48`/`.NET 8` should pin the 1.x line.

### Building the repository from source
- **IDE:** Visual Studio 2022 (**17.13+** or **17.10+** with `.slnx` support enabled) or JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (required — `global.json` pins 10.0.100; builds net48/net8.0-windows/net10.0-windows), `.NET Framework 4.8 Developer Pack` (net48 target). Running the net8.0-windows tests locally needs the .NET 8 runtime

Cloning and running the demo application from the command line:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## License

The terms of distribution and use are given in [LICENSE.txt](https://github.com/BIMSoftwareDev/crystal.ui/blob/main/LICENSE.txt).
