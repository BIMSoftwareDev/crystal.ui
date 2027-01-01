# ClashCheck — demo windows of a Revit clash detection plugin on Crystal.UI

Sample UI of an imaginary Revit clash detection plugin,
built on the **Crystal.UI** WPF library from this repository (a fork of
https://github.com/BIMSoftwareDev/crystal.ui). The plugin itself is not written — only the windows
and demo data so you can see the visuals.

The project references the library sources: `..\..\src\Crystal.UI\Crystal.UI.csproj`.

## Windows

| File | What it shows | Crystal.UI components |
| --- | --- | --- |
| `Windows/ClashSearchWindow.xaml` | Clash search: scope, A/B sets, tolerances, rules | `CrystalWindow`, `Card` (+Footer), `Tag`, Primary/Secondary/Outline/Link buttons, `ButtonAssist` (icons, Lg size) |
| `Windows/ClashResultsWindow.xaml` | Results: summary 7 / 3 Critical / 4 Minor / 1 Resolved, computed from the `DemoClashData` rows, pair table | `DataGrid` + `DataGridAssist` (Label/Description/ToolbarContent/FooterContent), `Tag` in the status column, stat cards |
| `Windows/ClashDetailWindow.xaml` | Clash card C-012: wall × pipe Ø 110, intersection point, resolution | `Card`, `Tag` (Destructive/Neutral), Eye/Focus/History/Check icons |
| `Windows/ClashRulesWindow.xaml` | Clash rules, ignored pairs, run history (tabs) | `TabControl`, `Tag`, Plus/Trash2/Download icons |

The table data is `Models/DemoClashData.cs` (the same rows as in the screenshots).

## Screenshots (`screenshots/`)

- `01-search.png` — clash search
- `02-results.png` — ClashCheck · Clash search results (demo data)
- `03-detail.png` — the C-012 clash card
- `04-rules-dark.png` — clash rules in the dark theme

The screenshots are rendered from the HTML previews in `preview/` — in a Linux sandbox WPF cannot
be run. The previews mirror the Crystal.UI theme one-to-one: the tokens are taken from
`Themes/Palette/Palette.Light.xaml` / `Palette.Dark.xaml` and `Themes/Schemes/*.xaml`
in the repository (background `#FFFFFF`/`#0D1117`, card `#FFFFFF`/`#151B23`, border `#E0E6EB`/`#2F3742`, control and field border `#818B98`/`#656C76`, primary `#0969DA`/`#1F6FEB`
etc.), the fonts are the same Inter / Comfortaa / Geist Mono that are embedded in the library itself.
The XAML windows in this project are shipped code: on Windows they produce the same windows.

Preview fidelity (round-15 F15-UXW-01/F15-UXW-05; re-verified and corrected in rounds 16-17, F16-UXW-01..05 and F17-UXW-03..07, after the previews were found to diverge from the live windows): the HTML previews mirror the live XAML — canonical window titles/headings, disabled states, window-chrome right-commands (only the search window's gear button, titled "Rule settings" as in XAML), the seven-column results grid with plain-text severity, the rules window's header-row Add rule button and bottom-docked banner, title-case run-history severity tags, and the detail pair-card headers (`A · Cast-in-place wall 300` / `B · Drainage pipe Ø 110`) with the ElementId line as the first body row included. Buttons that are `IsEnabled="False"` in XAML render `disabled` in the previews, each with its live ToolTip: search (Save set, Swap sets A and B, New set), results (Export to Excel, Export HTML report — while New clash search stays enabled, as in XAML), detail (Previous, Next, Show in Revit, Isolate pair, Compare with the previous run, Save — Close stays enabled), rules (Add rule, Save rules, remove-pair ×3, download run report ×3). Preview formats are English canonical: comma thousands separators, dot decimals, `12 Jun · 09:41` dates, title-case severity labels (`Critical` / `Minor`), and every results status tag neutral, as bound in XAML.

## Hosting note (standalone sample vs Revit)

This sample is a standalone WPF application (`App : Application`, `StartupUri`, the theme
merged into `Application.Resources`, windows opened modally) so the windows can be run and
screenshotted outside Revit. Inside Revit none of that hosting exists
(`Application.Current == null`): the generated plugin template merges the theme per-view
(`UiTheme.Shared`), hosts the search in a modeless DockablePane and owns dialogs by the
Revit main-window handle. Treat the sample XAML as the visual source of truth, not as
hostable-in-Revit code; see `docs/REVIT-PLUGIN.md` in the library repository for the Revit
recipe.

## Running on Windows

Requires the .NET 10 SDK (the version `global.json` pins) and Windows. The project references `src/Crystal.UI` of this repository:

```powershell
dotnet run --project samples/CrystalClashRevitDemo/CrystalClashRevitDemo.csproj
```

The start window is the search; the “Run clash search” button opens the results,
double-clicking a table row opens the clash card, the gear (“Rule settings”) and the “Edit rules” link button open the rules.

If the library comes as a package, replace the ProjectReference with:

```xml
<PackageReference Include="BIMSoftwareDev.Crystal.UI" Version="2.2.31" />
```

## Dark theme

In `App.xaml` the theme is set in one line (`CrystalTheme`):

```xml
<crystal:CrystalTheme Theme="Dark" IncludeControls="False" />
```

Switch `Light` to `Dark` — all four windows repaint into the
`Palette.Dark.xaml` palette (as in screenshot 04); the markup needs no changes.
