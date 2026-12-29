# Performance — what is measured and what it costs

Recorded on the `windows-latest` CI runner, 2026-12 (net8.0-windows = Revit 2025/2026; net10.0-windows = Revit 2027 and 2025.5/2026.5 hosts on .NET 10; net48 = Revit 2024). The runner is shared and the spread is wide, so read these as orders of magnitude. Every measurement warms up first (untimed) and then takes the minimum of three runs — the exceptions are the 50-Card creation measurement, whose first repetition is process-warm and reported separately, not hard-asserted (round-15 F15-PERF-11/F15-DOCS-06), and the single-shot full-icon-set materialization and cold icon search (round-21 F21-PERF-06), under the CI coverage collector, which inflates them — read them as upper bounds; allocation probes take the minimum of three calls (round-20 F20-PERF-02). The 21 scene goldens run on all three targets and match their baselines everywhere; the 70 non-scene goldens per set (demo views, samples, template, chrome) have net10 copies under `net10/` while net48 shares the root set, because WPF on .NET 10 rasterizes text slightly differently (0.2–0.5 % of the pixels), so net10 legs compare against their own copies and net48 against the root set.

The table below is transcribed from run `52479462111` (commit `c00d7f1053577348ef0acee071543b0621ecdf18`, the slice 22-A harvest CI run, 2026-12-29; Dark theme builds recorded 30.4/28.0/59.4 ms and HighContrast 30.0/25.4/52.5 ms on net8/net10/net48 against the same per-variant budget; first-ever HighContrast builds recorded 96.5/71.6/60.7 ms, cache-hit Light builds 12.8/80.2/28.2 ms (report only)); the per-TFM `startup-perf-*.md` files ride in the per-leg `test-results-<tfm>` artifacts, and the `Test gates` job merges them into its step summary on runs where all test legs complete.


| Measurement | net8.0-windows | net10.0-windows | net48 | Budget asserted in tests | Headroom |
| --- | ---: | ---: | ---: | --- | ---: |
| `Icons.json` parsed (`PackIconDataFactory.CreateIcons`) | 164.9 ms | 152.5 ms | 116.6 ms | 400 ms (+ index < 3.1M chars) | 2.4× |
| `CrystalTheme` + control styles built (shared-dictionary cache cleared per timed build) | 30.3 ms | 26.0 ms | 62.3 ms | 200 ms net8/net48, 350 ms net10 | 3.2× |
| A `CrystalWindow` created and templated on a shared theme, per window | 2.8 ms | 2.5 ms | 2.4 ms | < theme/2 (same run, 1 ms floor), capped at ceiling/2, and < ThemeBudget/4 absolute (50/87/50 ms) | 5.2× (relative gate) |
| 50 `Card`s, default (Medium) elevation: constructed + first rendered (fresh cards per repetition; construction timed from round 9; one shared size, so shadow masks are warm after the first repetition) | 113.4 ms | 107.7 ms | 86.6 ms | 600 ms | 5.3× |
| 50 `Card`s resized (50 distinct fractional sizes per rep, shadow-mask cache cleared per rep; drop-shadow effects frozen/shared, masks rebuilt) | 109.8 ms | 116.7 ms | 73.8 ms | 300 ms | 2.6× |
| Warm same-size re-render of the same 50 `Card`s (the pre-8-B measurement, replaced; kept for history) | 87 ms | 87 ms | 92 ms | — | — |
| Theme switch Light→Dark / Dark→Light over a shown, populated window (dispatcher-drained, per direction from round 9) | 37.1 ms / 34.1 ms | 117.7 ms / 115.4 ms | 14.4 ms / 18.1 ms | 150 ms each direction | 1.3× |
| Cache-cleared `PackIcon` geometry re-parse, 18 longest-path kinds, `None` excluded (index warm; from round 9) | 1.2 ms | 0.9 ms | 1.2 ms | 25 ms | 20.8× |
| `CrystalWindow` Show + render tick + close | 63.0 ms | 36.1 ms | 53.4 ms | 500 ms | 7.9× |
| TreeView absent pending selection settle (610-node tree, armed/quiescent) | 16.5 ms | 14.8 ms | 20.2 ms | 250 ms charter (750 ms rerun ceiling) | 12.4× |
| Full icon set materialized (every kind parsed, transformed and frozen once) | 44.9 ms | 37.8 ms | 61.2 ms | 5000 ms | 81.7× |
| `PackIcon.Search` first call (cold reflection index build) | 3.8 ms | 3.9 ms | 7.1 ms | 1000 ms | 140.8× |
| TreeView checkbox cascade on realized tree (610-node tree; one root, 61 realized nodes, per rep) | 0.2 ms | 0.2 ms | 0.2 ms | 750 ms | 3750.0× |

Allocation budgets (round-14 F14-PERF-04, hardened in round-20 F20-PERF-01/F20-PERF-02: minimum of three probes on net8/net10 — current-thread for icons/theme/Cards, process-wide for the theme switch, the probe spread quoted in the test summary; net48 has no `GC.GetTotalAllocatedBytes`, reports n/a for allocated bytes and asserts a retained-memory delta around a graph held alive across the measurement; the net48 switch probe builds and holds a fresh theme graph under the 24 MB theme budget instead of swapping prebuilt themes (round-21 F21-PERF-02)):

| Allocation | net8.0-windows | net10.0-windows | net48 | Budget asserted | Headroom (worst leg) |
| --- | ---: | ---: | ---: | ---: | ---: |
| Icons parse | 17.0 MB | 17.0 MB | n/a | 48 MB | 2.8× |
| Theme build (cache cleared) | 19.0 MB | 18.9 MB | n/a | 24 MB | 1.3× |
| Theme build Dark (cache cleared) | 19.0 MB | 18.9 MB | n/a | 24 MB | 1.3× |
| 50 Cards create+resize | 3.6 MB | 3.4 MB | n/a | 24 MB | 6.7× |
| Theme switch (one warm SetTheme, worst direction) | 0.2 MB | 0.6 MB | n/a | 6 MB | 10.0× |

Icons peak-live note (round-15 F15-PERF-05): the parse retains the <3.1M-char index asserted above; peak live memory during the parse is roughly twice the retained text (the full JSON string plus the indexed substrings, ≈6 MB of UTF-16 for the current file) plus the parser's transient buffers — the retained-char budget is the asserted bound, peak-live is quoted here for scale and stays outside the allocation budget by design. Type-init and the search index built on first search are likewise excluded by design.

Where the numbers come from: `tests/Crystal.UI.Tests/StartupPerformanceTests` writes them into a
`startup-perf-*.md` file next to the test assembly. The test legs collect the files into their
per-leg `test-results-<tfm>` artifacts; the `Test gates` job's `Startup performance summary`
step merges them into its own job summary on runs where all test legs complete (on a failed
leg there is no summary — read the artifacts instead).

## Budgets

Every measurement warms up first (untimed) and then takes the minimum of three runs — the exceptions are the 50-Card creation measurement, whose first repetition is process-warm and reported separately and not hard-asserted (round-15 F15-PERF-11/F15-DOCS-06), and the single-shot full-icon-set materialization and cold icon search (round-21 F21-PERF-06; the icon-set pass warms the geometry path with a few kinds untimed, clears the cache again, then times one pass); timings are fractional milliseconds (`Elapsed.TotalMilliseconds`) so sub-millisecond costs stay visible. The theme measurement clears the process-wide shared snapshot cache (LRU, 64 entries) before each timed build, so it times the parse the first theme in a process pays, regardless of test order (round-5/6 lineage). The icon-index memory is asserted too: under 3.1M chars of path data (the roughly 2.89M chars are kept for the process lifetime, about 5.8 MB as UTF-16).

- `Icons.json` parses in under 400 ms.
- Each theme variant builds in under 200 ms on net8/net48 and 350 ms on net10, cache cleared per timed build (Light, Dark and HighContrast timed separately since round-15 F15-PERF-01; the table quotes Light, the startup-perf theme summary quotes all three; the first HighContrast build and a cache-hit second-instance Light build are timed and reported but not asserted (round-20 F20-PERF-07; recorded in the recording line above)).
- A `CrystalWindow` costs less than half of the theme build measured by the same run — with a **1 ms floor**, capped at half that ceiling — and under an absolute ceiling of a quarter of the theme budget (50 ms net8/net48, 87 ms net10), so a window regressing toward a full theme build fails even if the theme build also regressed. The window test also asserts its own theme measurement against the theme budget. The window timing is ApplyTemplate plus a Measure/Arrange pass on a shared theme, not a real Show (round-8 F8-PERF-02).
- 50 default-elevation `Card`s: construction + first render (fresh cards each repetition, construction timed — round-9 F9-PERF-03; one shared size, so shadow masks are warm after the first repetition; the first repetition (process-warm) is reported in the summary line but not hard-asserted (first-render JIT on a shared runner is not a library budget)) is asserted under 600 ms, and a subsequent resize to 50 distinct fractional sizes per card (round-14 F14-PERF-03: non-round sizes asserted distinct in the test, shadow-mask cache cleared before each timed repetition so each rep pays 50 mask builds) is asserted under 300 ms. One 144-DPI resize rep is reported in the summary but not asserted (round-20 F20-PERF-07; at the the slice 22-A harvest CI run recording it took 158.4/145.0/98.6 ms per leg (net8/net10/net48)).
- Theme switching (Light↔Dark) is measured over a shown, populated window (cards, a list box and a data grid) with the dispatcher drained after each switch (content render, not a full composition frame — round-15 F15-PERF-08), per direction (round-9 F9-PERF-04), asserted under 150 ms each (the pumped worst-of-reps is asserted under a 300 ms tripwire = 2x budget since round-20 F20-PERF-08). Round-14 F14-PERF-01 methodology: warmup switches are pumped once, the first timed pair is a discarded settle rep, minima come from the next three pairs, and the SetTheme-only duration (pump excluded) is asserted under its own 80 ms sub-budget. If only the pumped total fails on `windows-latest` while the SetTheme-only sub-budget passes comfortably (round-16 F16-PERF-03: both directions' SetTheme-only minima at or under 40 ms, half the 80 ms sub-budget, with the pumped max-of-reps recorded beside the minima in the summary; worst-of-reps recorded at the slice 22-A harvest CI run (2026-12-29): Light->Dark 118.0/130.1/51.1 ms, Dark->Light 37.1/197.5/36.9 ms per leg (2x-budget tripwire asserted since round-20 F20-PERF-08); first-ever switch 0.0/0.0/0.0 ms (report only); SetTheme-only minima vs the 80 ms sub-budget: Light->Dark 28.4/73.5/7.3 ms, Dark->Light 25.5/75.3/7.6 ms per leg (round-21 F21-PERF-05)), the sanctioned response is one isolated rerun of that single test, logged with its SetTheme-only and pumped values in the release commit notes; a failure that repeats on the rerun blocks merge — the 150 ms budget is not raised for slow pools.
- Allocation budgets (round-14 F14-PERF-04; net8/net10 via `GC.GetTotalAllocatedBytes`, net48 asserts a retained-memory delta via a full-GC GC.GetTotalMemory probe instead (round-19 F19-PERF-06, with the measured graph held alive across the probe since round-20 F20-PERF-01; the allocation API does not exist there, so the table still quotes allocated values for net8/net10 only)): a minimum-of-three Icons.json parse under 48 MB, minimum-of-three cache-cleared Light/Dark theme builds under 24 MB each, minimum-of-three 50-Card create+resize under 24 MB, minimum-of-three theme switches under 6 MB per direction (round-15 F15-PERF-02: both directions probed; budgets unchanged, headroom recorded in the allocation table). Allocation probe spreads at the the slice 22-A harvest CI run recording (largest min-of-3 spread across the five probed scenarios): net8 0.1 MB / net10 0.6 MB (report only, round-21 F21-PERF-05). Allocation probe spreads at the the slice 21-H harvest CI run recording (largest min-of-3 spread across the five probed scenarios): net8 0.6 MB / net10 0.1 MB (report only, round-21 F21-PERF-05). Allocation probe spreads at the the slice 21-G harvest CI run recording (largest min-of-3 spread across the five probed scenarios): net8 0.1 MB / net10 0.6 MB (report only, round-21 F21-PERF-05). Allocation probe spreads at the the slice 21-F rerun CI run recording (largest min-of-3 spread across the five probed scenarios): net8 0.1 MB / net10 0.6 MB (report only, round-21 F21-PERF-05). Allocation probe spreads at the the slice 21-F harvest CI run recording (largest min-of-3 spread across the five probed scenarios): net8 0.7 MB / net10 0.6 MB (report only, round-21 F21-PERF-05). Allocation probe spreads at the the slice 21-F harvest CI run recording (largest min-of-3 spread across the five probed scenarios): net8 0.1 MB / net10 0.1 MB (report only, round-21 F21-PERF-05). Allocation probe spreads at the the slice 21-E harvest CI run recording (largest min-of-3 spread across the five probed scenarios): net8 0.1 MB / net10 0.1 MB (report only, round-21 F21-PERF-05).
- The currency guard cannot see the `windows-latest` runner image changing behind its label (round-15 F15-PERF-03): a sudden across-the-board shift at a constant diff is an image change; re-record before trusting the table.
- TreeView absent pending selection (round-14 F14-PERF-02): settling an absent `BindableSelectedItem` on a 610-node tree to its armed/quiescent state is hard-asserted under the 250 ms charter target (the 750 ms ceiling is documented rerun guidance for slow pools, mirroring the theme-switch protocol — round-15 F15-PERF-09).
- Full icon-set materialization and cold icon search (round-19 F19-PERF-04): parsing every deduplicated icon kind into the bounded geometry cache is asserted under 5000 ms, and the first icon search on a cold index under 1000 ms; both are recorded as table rows since round-20 F20-PERF-03. Warm `PackIcon.Search` min-of-3 for the same query at the the slice 22-A harvest CI run recording (0 hits): 0.1/0.1/0.5 ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07). Warm `PackIcon.Search` min-of-3 for the same query at the the slice 21-H harvest CI run recording (0 hits): 0.1/0.1/0.5 ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07). Warm `PackIcon.Search` min-of-3 for the same query at the the slice 21-G harvest CI run recording (0 hits): 0.1/0.1/0.6 ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07). Warm `PackIcon.Search` min-of-3 for the same query at the the slice 21-F rerun CI run recording (0 hits): 0.1/0.1/0.7 ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07). Warm `PackIcon.Search` min-of-3 for the same query at the the slice 21-F harvest CI run recording (0 hits): 0.1/0.1/0.7 ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07). Warm `PackIcon.Search` min-of-3 for the same query at the the slice 21-F harvest CI run recording (0 hits): 0.1/0.1/0.8 ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07). Warm `PackIcon.Search` min-of-3 for the same query at the the slice 21-E harvest CI run recording (0 hits): 0.1/0.1/0.6 ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07).
- TreeView checkbox cascade (round-19 F19-PERF-02): cascading a check state over a realized tree is asserted under the 750 ms ceiling; recorded as a table row since round-20 F20-PERF-03.
- Cache-cleared `PackIcon` geometry re-parses (the 18 longest path-data kinds, `None` excluded, index warm — round-9 F9-PERF-05, de-biased in round 12) are asserted under 25 ms.
- Cache notes (round-15 F15-PERF-07/F15-PERF-12/F15-PERF-13): the shadow-mask cache is exact-double keyed with LRU hit-refresh eviction (a same-size dedupe, not a resize cache — continuous fractional resize still rebuilds masks per new size); the ShadowConverter clone cache stays bounded FIFO by design (clone+freeze under its lock, retained count bounded — accepted without hit-refresh); `SharedResourceDictionary` is a single process-wide LRU cache (hit-refresh, 64 entries) that evicts the least-recently-used snapshot instead of clearing wholesale, and every source assignment still copies the full flattened snapshot copy-on-hit (bounded by the 100k copy-work budget, round-15 F15-ARCH-06, and a 256 copy-depth bound, round-17 F17-ARCH-04).
- Showing a `CrystalWindow` — layered-window creation, a render tick and an offscreen render, close — is asserted under 500 ms.

When the recorded baseline moves, update the table above and the constants in the test together.

## Test coverage floors

The `Test gates` CI step asserts per-TFM line coverage (duplicate reports for a TFM must agree
within 0.001 and the minimum counts, round-9 F9-QA-04). The 1.10.0 tag run recorded
62.3 % (net8.0-windows), 58.0 % (net10.0-windows) and 57.7 % (net48); the floors were raised
from 53/47/47 % to 55/49/49 % in round 9 (9-B) and to 55.5/50.0/50.5 % in the
post-round-11 testing pass and to 57.0/52.0/52.5 % in slice 12-C (round 12) and to 60.0/57.0/56.5 % in slice 18-B (round 18) and to 60.0/57.0/57.0 % in slice 20-B (round 20) and to 60.0/60.5/57.0 % in slice 20-C (round 20) and to 62.0/61.5/58.5 % in slice 21-A (round 21).
The recording run for the table above measured
66.2 % (net8.0-windows), 66.3 % (net10.0-windows)
and 63.4 % (net48). The per-TFM test totals pinned in the `Test gates` step of `ci.yml` (841 net8.0-windows / 841 net10.0-windows / 733 net48 at the slice 22-A recording, plus the plain-net8.0 LogicTests suite of 87 cases gated in the Build job and the Linux leg) must match the sorted name lists in `.github/test-names/` — refresh the numbers below together with the totals when they move. Template ViewModel tests run on the net8 and net10 legs behind `CRYSTAL_VMTESTS`, while the page/sample/template goldens run on the net8 and net10 legs behind `CRYSTAL_GOLDENS`, each against its own baseline copies (round-20 F20-QA-03).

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
