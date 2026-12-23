# Performance — what is measured and what it costs

Recorded on the `windows-latest` CI runner, 2026-12 (net8.0-windows = Revit 2025 / 2026; net10.0-windows =
Revit 2027, and 2025.5 / 2026.5 hosts whose Revit API is .NET 10; net48 = Revit 2024). The runner is shared
and the spread is wide — the same test has measured 16–41 ms (net8) and 19–261 ms (net10) per window across
runs — so read these as orders of magnitude.
The 8 scene goldens run on all three targets and match their baselines everywhere. The 42 page, sample and
template goldens stay on net8.0-windows alone: WPF on .NET 10 rasterizes the pages' text slightly differently
(0.2–0.5 % of the pixels, up to a few dozen channel steps), so the same baselines would report a diff on every
page; the scenes stay inside the tolerance of the exact comparison.

| Measurement | net8.0-windows | net10.0-windows | net48 |
| --- | ---: | ---: | ---: |
| `Icons.json` parsed (`PackIconDataFactory.CreateIcons`) | ~175 ms | ~205 ms | ~163 ms |
| `CrystalTheme` + control styles built | ~29 ms | ~204 ms | ~22 ms |
| a `CrystalWindow` created and templated on a shared theme | ~21 ms per window | ~209 ms per window | ~5 ms per window |

The numbers are the test output of the last recorded run (run `51091254141`, the `trx` of each TFM); a run
re-measures them, the table is the last manual transcription. The net10 column predates the warm-up fix
(round-6 `F6-PERF-03`): current runs measure the theme there in tens of milliseconds too — the budget rule
below, not this column, is the contract. All numbers were recorded under the CI coverage collector, which
inflates them; read them as upper bounds.

Where the numbers come from: `tests/Crystal.UI.Tests/StartupPerformanceTests` writes them into a
`startup-perf-*.md` file next to the test assembly, and the CI step `Startup performance summary` appends
the file to the job summary of every run.

## Budgets

Every measurement warms up first (untimed) and then takes the minimum of three runs: a single stopwatch
reading on a shared runner measures the loudest neighbour, not the library. The theme measurement clears
the per-thread shared-dictionary cache before each timed build, so it times the parse the first theme in a
process pays, regardless of test order. The tests assert `Icons.json` parses in under 600 ms, the theme
builds in under 200 ms on net8/net48 and 350 ms on net10 (recorded ~29/~22/~32 ms), and a `CrystalWindow`
costs less than half of the theme build measured by the same test — with **no floor**: a window shares the
theme, so a window that rebuilt it would spend about the whole theme time and fail on every framework
(round-5 `F5-CON-08`; round-6 `F6-PERF-01`…`F6-PERF-04`). The window timing is ApplyTemplate plus a
Measure/Arrange pass, not a real Show/render. The icon index memory is asserted too: under 3.1M chars of
path data (the ~2.89M chars above are kept for the process lifetime, about 5.8 MB as UTF-16). When the
recorded baseline moves, update the table above and the constants in the test together.

The numbers are in-process and warm-JIT: the CLR and assembly load of the host application is not part of
them, and the first touch of a type pays its JIT. The cold start of a plugin is dominated by the host
(Revit), so the library keeps the per-window cost at zero extra theme work: create the theme once
(`UiTheme.Shared` in the template) and let every window share it; a window then only instantiates the
template (less than half of the theme build, the window budget).

## Virtualization

The `DataGrid` and `ListBox` templates virtualize by default, so a 1,000-row list realizes only the
visible rows — a smoke test renders a thousand-row grid offscreen to keep that pinned. Grouping switches
virtualization off: grouped lists realize every container, so group only what fits.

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
