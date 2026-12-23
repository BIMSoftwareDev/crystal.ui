# Performance — what is measured and what it costs

Recorded on the `windows-latest` CI runner, 2026-12 (net8.0-windows = Revit 2025/2026; net10.0-windows = Revit 2027 and 2025.5/2026.5 hosts on .NET 10; net48 = Revit 2024). The runner is shared and the spread is wide, so read these as orders of magnitude. Every measurement warms up first (untimed) and then takes the minimum of three runs, under the CI coverage collector, which inflates them — read them as upper bounds. The 8 scene goldens run on all three targets and match their baselines everywhere; the 42 page, sample and template goldens stay on net8.0-windows alone because WPF on .NET 10 rasterizes text slightly differently (0.2–0.5 % of the pixels), so the same baselines would report a diff on every page.

The table below is transcribed from run `51459408318` (the 1.8.0 build); every run re-measures and appends the new `startup-perf-*.md` summaries to its job summary. Rows whose measurement changed in round 8 (slice 8-B) are marked as recorded from the 8-B run.


| Measurement | net8.0-windows | net10.0-windows | net48 | Budget asserted in tests |
| --- | ---: | ---: | ---: | --- |
| `Icons.json` parsed (`PackIconDataFactory.CreateIcons`) | 90 ms | 107 ms | 89 ms | 600 ms (+ index < 3.1M chars) |
| `CrystalTheme` + control styles built (shared-dictionary cache cleared per timed build) | 55 ms | 68 ms | 47 ms | 200 ms net8/net48, 350 ms net10 |
| A `CrystalWindow` created and templated on a shared theme, per window | 4 ms | 9 ms | 7 ms | < theme/2 (same run, no floor) and < ThemeBudget/4 absolute (50/87/50 ms) |
| 50 `Card`s, default (Medium) elevation: created + first rendered (fresh cards per repetition) | recorded from the 8-B run | recorded from the 8-B run | recorded from the 8-B run | 2000 ms |
| 50 `Card`s resized (every elevation bitmap recreated) | recorded from the 8-B run | recorded from the 8-B run | recorded from the 8-B run | 2000 ms |
| Warm same-size re-render of the same 50 `Card`s (the pre-8-B measurement, replaced) | 87 ms | 87 ms | 92 ms | — |
| Theme switch Light↔Dark over a shown, populated window | recorded from the 8-B run | recorded from the 8-B run | recorded from the 8-B run | 250 ms (empty-application switch in the recorded run: 10/5/3 ms) |
| First 24 `PackIcon` geometry parses | 1 ms | 4 ms | 0 ms | 1000 ms (cache state depended on test order in the recorded run; cleared from 8-B) |
| `CrystalWindow` Show + render tick + close | recorded from the 8-B run | recorded from the 8-B run | recorded from the 8-B run | 2000 ms (Show+layout without render in the recorded run: 93/102/93 ms) |


Where the numbers come from: `tests/Crystal.UI.Tests/StartupPerformanceTests` writes them into a
`startup-perf-*.md` file next to the test assembly, and the CI step `Startup performance summary` appends
the file to the job summary of every run.

## Budgets

Every measurement warms up first (untimed) and then takes the minimum of three runs; timings are fractional milliseconds (`Elapsed.TotalMilliseconds`) so sub-millisecond costs stay visible. The theme measurement clears the per-thread shared-dictionary cache before each timed build, so it times the parse the first theme in a process pays, regardless of test order (round-5/6 lineage). The icon-index memory is asserted too: under 3.1M chars of path data (the roughly 2.89M chars are kept for the process lifetime, about 5.8 MB as UTF-16).

- `Icons.json` parses in under 600 ms.
- The theme builds in under 200 ms on net8/net48 and 350 ms on net10, cache cleared per timed build.
- A `CrystalWindow` costs less than half of the theme build measured by the same run — with **no floor** — and under an absolute ceiling of a quarter of the theme budget (50 ms net8/net48, 87 ms net10), so a window regressing toward a full theme build fails even if the theme build also regressed. The window test also asserts its own theme measurement against the theme budget. The window timing is ApplyTemplate plus a Measure/Arrange pass on a shared theme, not a real Show (round-8 F8-PERF-02).
- 50 default-elevation `Card`s: creation + first render (fresh cards each repetition, elevation bitmaps included) and a subsequent resize of every card (each resize recreates the card's elevation bitmap) are each asserted under 2000 ms. The previous same-size re-render measurement never paid the bitmap recreation (round-8 F8-PERF-01).
- Theme switching (Light↔Dark) is measured over a shown, populated window — switching pays template/style invalidation across the live tree — and asserted under 250 ms.
- The first 24 `PackIcon` geometry parses are timed with the geometry cache cleared first (cold stream lookup + `StreamGeometry` parse per kind) and asserted under 1000 ms.
- Showing a `CrystalWindow` — layered-window creation, a render tick and an offscreen render, close — is asserted under 2000 ms.

When the recorded baseline moves, update the table above and the constants in the test together.

## Virtualization

The `DataGrid` and `ListBox` templates virtualize by default, so a 1,000-row list realizes only the
visible rows — a smoke test renders a thousand-row grid offscreen to keep that pinned, and asserts the
template also keeps virtualization on when grouping.

## One theme per process

`new CrystalTheme(variant)` builds the tokens, the palette and every control style. In a WPF application
the theme comes from `Application.Resources`; in a Revit plugin (`Application.Current` is null) create it
once and merge that same instance into every view — see [REVIT-PLUGIN.md](REVIT-PLUGIN.md) §2 and
`templates/crystal-revit-plugin/UiTheme.cs`.

## Assembly size

- `Crystal.UI.dll` is about 5.54 MB: `Icons.json` 2.92 MB (1540 icons) and the fonts (Inter, Comfortaa,
  Geist Mono) 1.18 MB.
- Trim the icon set for a private build: `tools/trim_icons.py --subset …` writes the file and
  `dotnet pack src/Crystal.UI/Crystal.UI.csproj -p:CrystalUI_IconsJson=<file>` embeds it instead of the
  full set (see [REVIT-PLUGIN.md](REVIT-PLUGIN.md)). Icons outside the subset stay in `PackIconKind` but
  render nothing; the full-set icon tests return early in such a build.
- Each satellite language adds a ~6 KB folder (`ru/Crystal.UI.resources.dll`, …); English is the neutral
  resource.

## Layered windows (net48)

Every `CrystalWindow` is layered (`WindowStyle=None` + `AllowsTransparency=True` in the `Crystal.Window`
style), which on net48 renders without the hardware path. For a large window (clash results, big grids)
use the square opt-out: `Style="{StaticResource Crystal.Window.Square}"` — same header and pin toggle,
no rounded corners and no window shadow.
