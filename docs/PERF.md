# Performance — what is measured and what it costs

Recorded on the `windows-latest` CI runner, 2026-12 (net8.0-windows = Revit 2025/2026; net10.0-windows = Revit 2027 and 2025.5/2026.5 hosts on .NET 10; net48 = Revit 2024). The runner is shared and the spread is wide, so read these as orders of magnitude. Every measurement warms up first (untimed) and then takes the minimum of three runs, under the CI coverage collector, which inflates them — read them as upper bounds. The 8 scene goldens run on all three targets and match their baselines everywhere; the 42 page, sample and template goldens stay on net8.0-windows alone because WPF on .NET 10 rasterizes text slightly differently (0.2–0.5 % of the pixels), so the same baselines would report a diff on every page.

The table below is transcribed from run `51497999203` (the round-9 slice 9-B development build, 2026-12-24); every run re-measures and appends the new `startup-perf-*.md` summaries to its job summary. The citation is provenance, not freshness: re-record the table when a perf-relevant library change lands (see the release checklist in docs/RELEASE.md). Rows whose measurement was replaced in round 8 (slice 8-B) keep their historical values and say so in the row label. Headroom is the tightest budget/recorded ratio across the three TFMs of the recording run.


| Measurement | net8.0-windows | net10.0-windows | net48 | Budget asserted in tests | Headroom |
| --- | ---: | ---: | ---: | --- | ---: |
| `Icons.json` parsed (`PackIconDataFactory.CreateIcons`) | 74.6 ms | 91.2 ms | 69.0 ms | 400 ms (+ index < 3.1M chars) | 4.4× |
| `CrystalTheme` + control styles built (shared-dictionary cache cleared per timed build) | 14.2 ms | 56.9 ms | 32.2 ms | 200 ms net8/net48, 350 ms net10 | 6.2× |
| A `CrystalWindow` created and templated on a shared theme, per window | 3.0 ms | 6.4 ms | 3.1 ms | < theme/2 (same run, no floor) and < ThemeBudget/4 absolute (50/87/50 ms) | 2.4× (theme/2 gate) |
| 50 `Card`s, default (Medium) elevation: constructed + first rendered (fresh cards per repetition; construction timed from round 9) | 156.5 ms | 157.1 ms | 132.7 ms | 600 ms | 3.8× |
| 50 `Card`s resized (every elevation shadow mask/effect recreated; frozen masks/effects shared from round 9) | 84.7 ms | 83.9 ms | 82.7 ms | 300 ms | 3.5× |
| Warm same-size re-render of the same 50 `Card`s (the pre-8-B measurement, replaced; kept for history) | 87 ms | 87 ms | 92 ms | — | — |
| Theme switch Light→Dark / Dark→Light over a shown, populated window (pumped, per direction from round 9) | 31.1 ms / 35.7 ms | 30.6 ms / 34.2 ms | 23.9 ms / 25.9 ms | 150 ms each direction | 4.2× |
| Cache-cleared `PackIcon` geometry re-parse, 18 sampled kinds across the enum (index warm; from round 9) | 0.8 ms | 0.6 ms | 0.6 ms | 25 ms | 31.2× |
| `CrystalWindow` Show + render tick + close | 48.2 ms | 73.1 ms | 66.0 ms | 500 ms | 6.8× |

Where the numbers come from: `tests/Crystal.UI.Tests/StartupPerformanceTests` writes them into a
`startup-perf-*.md` file next to the test assembly, and the CI step `Startup performance summary` appends
the file to the job summary of every run.

## Budgets

Every measurement warms up first (untimed) and then takes the minimum of three runs; timings are fractional milliseconds (`Elapsed.TotalMilliseconds`) so sub-millisecond costs stay visible. The theme measurement clears the per-thread shared-dictionary cache before each timed build, so it times the parse the first theme in a process pays, regardless of test order (round-5/6 lineage). The icon-index memory is asserted too: under 3.1M chars of path data (the roughly 2.89M chars are kept for the process lifetime, about 5.8 MB as UTF-16).

- `Icons.json` parses in under 400 ms.
- The theme builds in under 200 ms on net8/net48 and 350 ms on net10, cache cleared per timed build.
- A `CrystalWindow` costs less than half of the theme build measured by the same run — with **no floor** — and under an absolute ceiling of a quarter of the theme budget (50 ms net8/net48, 87 ms net10), so a window regressing toward a full theme build fails even if the theme build also regressed. The window test also asserts its own theme measurement against the theme budget. The window timing is ApplyTemplate plus a Measure/Arrange pass on a shared theme, not a real Show (round-8 F8-PERF-02).
- 50 default-elevation `Card`s: construction + first render (fresh cards each repetition, construction timed — round-9 F9-PERF-03) is asserted under 600 ms, and a subsequent resize of every card (each resize recreates the card's elevation shadow mask/effect; frozen masks and effects are cached and shared) under 300 ms. The previous same-size re-render measurement never paid the recreation (round-8 F8-PERF-01).
- Theme switching (Light↔Dark) is measured over a shown, populated window (cards, a list box and a data grid) with a render pump after each switch, per direction (round-9 F9-PERF-04), and asserted under 150 ms each.
- Cache-cleared `PackIcon` geometry re-parses (18 sampled kinds across the enum, index warm — round-9 F9-PERF-05) are asserted under 25 ms.
- Showing a `CrystalWindow` — layered-window creation, a render tick and an offscreen render, close — is asserted under 500 ms.

When the recorded baseline moves, update the table above and the constants in the test together.

## Test coverage floors

The `Test gates` CI step asserts per-TFM line coverage (duplicate reports for a TFM must agree
within 0.001 and the minimum counts, round-9 F9-QA-04). The 1.10.0 tag run recorded
55.6 % (net8.0-windows), 49.8 % (net10.0-windows) and 49.8 % (net48); the floors were raised
from 53/47/47 % to 55/49/49 % in round 9 (9-B). The recording run for the table above measured
55.9 % (net8.0-windows), 50.0 % (net10.0-windows)
and 50.0 % (net48).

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
