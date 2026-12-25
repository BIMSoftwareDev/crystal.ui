# Performance — what is measured and what it costs

Recorded on the `windows-latest` CI runner, 2026-12 (net8.0-windows = Revit 2025/2026; net10.0-windows = Revit 2027 and 2025.5/2026.5 hosts on .NET 10; net48 = Revit 2024). The runner is shared and the spread is wide, so read these as orders of magnitude. Every measurement warms up first (untimed) and then takes the minimum of three runs, under the CI coverage collector, which inflates them — read them as upper bounds. The 8 scene goldens run on all three targets and match their baselines everywhere; the 42 page, sample and template goldens stay on net8.0-windows alone because WPF on .NET 10 rasterizes text slightly differently (0.2–0.5 % of the pixels), so the same baselines would report a diff on every page.

The table below is transcribed from run `51752861965` (commit `423caa5de84b31c39e878ca16e7dfcfc2a098ff1`, the slice 13-B develop CI run, 2026-12-25); the per-TFM `startup-perf-*.md` files ride in the per-leg `test-results-<tfm>` artifacts, and the `Test gates` job merges them into its step summary on runs where all test legs complete.


| Measurement | net8.0-windows | net10.0-windows | net48 | Budget asserted in tests | Headroom |
| --- | ---: | ---: | ---: | --- | ---: |
| `Icons.json` parsed (`PackIconDataFactory.CreateIcons`) | 132.6 ms | 193.3 ms | 65.4 ms | 400 ms (+ index < 3.1M chars) | 2.1\u00d7 |
| `CrystalTheme` + control styles built (shared-dictionary cache cleared per timed build) | 27.6 ms | 84.3 ms | 91.3 ms | 200 ms net8/net48, 350 ms net10 | 2.2\u00d7 |
| A `CrystalWindow` created and templated on a shared theme, per window | 2.5 ms | 7.3 ms | 4.4 ms | < theme/2 (same run, no floor) and < ThemeBudget/4 absolute (50/87/50 ms) | 11.4\u00d7 (theme/2 gate) |
| 50 `Card`s, default (Medium) elevation: constructed + first rendered (fresh cards per repetition; construction timed from round 9; one shared size, so shadow masks are warm after the first repetition) | 101.5 ms | 158.9 ms | 153.6 ms | 600 ms | 3.8\u00d7 |
| 50 `Card`s resized (distinct size per card; drop-shadow effects are frozen and shared, only the per-size shadow masks are recreated) | 78.9 ms | 100.6 ms | 111.9 ms | 300 ms | 2.7\u00d7 |
| Warm same-size re-render of the same 50 `Card`s (the pre-8-B measurement, replaced; kept for history) | 87 ms | 87 ms | 92 ms | — | — |
| Theme switch Light→Dark / Dark→Light over a shown, populated window (pumped, per direction from round 9) | 80.4 ms / 98.0 ms | 43.7 ms / 46.6 ms | 25.6 ms / 28.1 ms | 150 ms each direction | 1.5\u00d7 |
| Cache-cleared `PackIcon` geometry re-parse, 18 longest-path kinds, `None` excluded (index warm; from round 9) | 0.9 ms | 4.3 ms | 2.4 ms | 25 ms | 5.8\u00d7 |
| `CrystalWindow` Show + render tick + close | 33.1 ms | 85.4 ms | 82.6 ms | 500 ms | 5.9\u00d7 |

Where the numbers come from: `tests/Crystal.UI.Tests/StartupPerformanceTests` writes them into a
`startup-perf-*.md` file next to the test assembly. The test legs collect the files into their
per-leg `test-results-<tfm>` artifacts; the `Test gates` job's `Startup performance summary`
step merges them into its own job summary on runs where all test legs complete (on a failed
leg there is no summary — read the artifacts instead).

## Budgets

Every measurement warms up first (untimed) and then takes the minimum of three runs; timings are fractional milliseconds (`Elapsed.TotalMilliseconds`) so sub-millisecond costs stay visible. The theme measurement clears the per-thread shared-dictionary cache before each timed build, so it times the parse the first theme in a process pays, regardless of test order (round-5/6 lineage). The icon-index memory is asserted too: under 3.1M chars of path data (the roughly 2.89M chars are kept for the process lifetime, about 5.8 MB as UTF-16).

- `Icons.json` parses in under 400 ms.
- The theme builds in under 200 ms on net8/net48 and 350 ms on net10, cache cleared per timed build.
- A `CrystalWindow` costs less than half of the theme build measured by the same run — with **no floor** — and under an absolute ceiling of a quarter of the theme budget (50 ms net8/net48, 87 ms net10), so a window regressing toward a full theme build fails even if the theme build also regressed. The window test also asserts its own theme measurement against the theme budget. The window timing is ApplyTemplate plus a Measure/Arrange pass on a shared theme, not a real Show (round-8 F8-PERF-02).
- 50 default-elevation `Card`s: construction + first render (fresh cards each repetition, construction timed — round-9 F9-PERF-03; one shared size, so shadow masks are warm after the first repetition) is asserted under 600 ms, and a subsequent resize to distinct per-card sizes (drop-shadow effects are frozen and shared; only the per-size shadow masks are recreated — round-12 F12-PERF-06) is asserted under 300 ms.
- Theme switching (Light↔Dark) is measured over a shown, populated window (cards, a list box and a data grid) with a render pump after each switch, per direction (round-9 F9-PERF-04), and asserted under 150 ms each.
- Cache-cleared `PackIcon` geometry re-parses (the 18 longest path-data kinds, `None` excluded, index warm — round-9 F9-PERF-05, de-biased in round 12) are asserted under 25 ms.
- Showing a `CrystalWindow` — layered-window creation, a render tick and an offscreen render, close — is asserted under 500 ms.

When the recorded baseline moves, update the table above and the constants in the test together.

## Test coverage floors

The `Test gates` CI step asserts per-TFM line coverage (duplicate reports for a TFM must agree
within 0.001 and the minimum counts, round-9 F9-QA-04). The 1.10.0 tag run recorded
55.6 % (net8.0-windows), 49.8 % (net10.0-windows) and 49.8 % (net48); the floors were raised
from 53/47/47 % to 55/49/49 % in round 9 (9-B) and to 55.5/50.0/50.5 % in the
post-round-11 testing pass and to 57.0/52.0/52.5 % in slice 12-C (round 12). The recording run for the table above measured
59.1 % (net8.0-windows), 54.4 % (net10.0-windows)
and 54.0 % (net48).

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
