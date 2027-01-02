# Performance — what is measured and what it costs

Recorded on the `windows-2025` CI runner, 2026-12 (net10.0-windows = Revit 2027 and 2025.5/2026.5 hosts on .NET 10). The runner is shared and the spread is wide, so read these as orders of magnitude. Every measurement warms up first (untimed) and then takes the minimum of three runs (theme switch: minimum of five timed reps after a discarded settle rep) — the exceptions are the 50-Card creation measurement, whose first repetition is process-warm and reported separately, not hard-asserted (round-15 F15-PERF-11/F15-DOCS-06), and the single-shot full-icon-set materialization and cold icon search (round-21 F21-PERF-06), under the CI coverage collector, which inflates them — read them as upper bounds; allocation probes take the minimum of three calls (round-20 F20-PERF-02). The 25 scene goldens and the 85 non-scene goldens (demo views, samples, template, chrome) match their baselines on the single net10.0-windows leg. Asserted rows are warm-process minima of three runs (theme switch: five timed reps after a discarded settle rep; the test process JITs and caches before timing); the report-only singles are enumerated in the recording line and the Budgets list (the first HighContrast build, the cache-hit Light build, the first switch, the single 144-DPI rep and the 50-Card first repetition; the report-only triples are the large-shape switch, the large-shape show, the warm PackIcon.Search search and the allocation-probe spreads), while the full-icon-set materialization and the cold icon search are single-shot asserted rows, and the fresh-process first-window segment in the recording line is a median of three cold spawns: the spawned probe times first icons + first theme + first show in a cold process, three cold spawns per run reduced to per-segment medians with the spawn ranges recorded beside them; the medians are asserted in the spawning fact under loose smoke budgets (icons 600 ms, theme 1500 ms, show 2000 ms, total 4000 ms, round-25 F25-QA-06) and transcribed into the recording line as report-only values, not regression budgets (round-23 F23-PERF-02 as reshaped by round-24 F24-PERF-02 and round-25 F25-PERF-02, carrying the round-22 F22-PERF-05 residual).

The table below is transcribed from run `53253945954` (commit `196de02b01f4790eace49bb750efb6c169c3d215`, the slice 29-B harvest CI run, 2027-01-02; Dark theme builds recorded 20.7 ms and HighContrast 20.0 ms on net10.0-windows against the same per-variant budget; first-ever HighContrast builds recorded 127.8 ms, cache-hit Light builds 94.1 ms (report only); first window in a fresh process (report only): icons 156.4 ms, theme 251.5 ms, show 422.5 ms, total 895.5 ms (3-spawn ranges: icons 15.8 ms, theme 4.0 ms, show 18.7 ms, total 24.5 ms, round-24 F24-QA-07/F24-PERF-02 medians of 3 cold spawns, round-23 F23-PERF-02); the `startup-perf-*.md` files ride in the `test-results-net10` artifact, and the `Test gates` job merges them into its step summary when the test leg completes.


| Measurement | net10.0-windows | Budget asserted in tests | Headroom |
| --- | ---: | --- | ---: |
| `Icons.json` parsed (`PackIconDataFactory.CreateIcons`) | 104.8 ms | 400 ms (+ index < 3.1M chars) | 3.8× |
| `CrystalTheme` + control styles built (shared-dictionary cache cleared per timed build) | 21.2 ms | 350 ms | 16.5× |
| A `CrystalWindow` created and templated on a shared theme, per window | 2.0 ms | < theme/2 (same run, 1 ms floor), capped at ceiling/2, and < ThemeBudget/4 absolute (87 ms) | 5.3× (relative gate) |
| 50 `Card`s, default (Medium) elevation: constructed + first rendered (fresh cards per repetition; construction timed from round 9; one shared size, so shadow masks are warm after the first repetition) | 81.7 ms | 600 ms | 7.3× |
| 50 `Card`s resized (50 distinct fractional sizes per rep, shadow-mask cache cleared per rep; drop-shadow effects frozen/shared, masks rebuilt) | 82.1 ms | 300 ms | 3.7× |
| Warm same-size re-render of the same 50 `Card`s (the pre-8-B measurement, replaced; kept for history) | 87 ms | — | — |
| Theme switch Light→Dark / Dark→Light over a shown, populated window (dispatcher-drained, per direction from round 9) | 86.5 ms / 86.6 ms | 150 ms each direction | 1.7× |
| Cache-cleared `PackIcon` geometry re-parse, 18 longest-path kinds, `None` excluded (index warm; from round 9) | 0.70 ms | 25 ms | 35.7× |
| `CrystalWindow` Show + render tick + close | 31.3 ms | 500 ms | 16.0× |
| TreeView absent pending selection settle (610-node tree, armed/quiescent) | 12.4 ms | 250 ms charter (750 ms rerun ceiling) | 20.2× |
| Full icon set materialized (every kind parsed, transformed and frozen once) | 29.5 ms | 5000 ms | 169.5× |
| `PackIcon.Search` first call (cold reflection index build) | 3.0 ms | 1000 ms | 333.3× |
| TreeView checkbox cascade on realized tree (610-node tree; one root, 61 realized nodes, per rep) | 0.16 ms | 750 ms | 4687.5× |

Allocation budgets (round-14 F14-PERF-04, hardened in round-20 F20-PERF-01/F20-PERF-02: minimum of three probes on net10.0-windows via `GC.GetTotalAllocatedBytes` — current-thread for icons/theme/Cards, process-wide for the theme switch, the probe spread quoted in the test summary):

| Allocation | net10.0-windows | Budget asserted | Headroom |
| --- | ---: | --- | ---: |
| Icons parse | 17.0 MB | 48 MB | 2.8× |
| Theme build (cache cleared) | 19.0 MB | 24 MB | 1.3× |
| Theme build Dark (cache cleared) | 19.0 MB | 24 MB | 1.3× |
| Theme build HighContrast (cache cleared) | 18.8 MB | 24 MB | 1.3× |
| 50 Cards create+resize | 3.5 MB | 24 MB | 6.9× |
| Theme switch (one warm SetTheme, worst direction) | 0.50 MB | 6 MB | 12.0× |

Icons peak-live note (round-15 F15-PERF-05): the parse retains the <3.1M-char index asserted above; peak live memory during the parse is roughly twice the retained text (the full JSON string plus the indexed substrings, ≈6 MB of UTF-16 for the current file) plus the parser's transient buffers — the retained-char budget is the asserted bound, peak-live is quoted here for scale and stays outside the allocation budget by design. Type-init and the search index built on first search are likewise excluded by design.

Where the numbers come from: `tests/Crystal.UI.Tests/StartupPerformanceTests` writes them into a
`startup-perf-*.md` file next to the test assembly. The test leg collects the files into its
`test-results-net10` artifact; the `Test gates` job's `Startup performance summary`
step merges them into its own job summary when the test leg completes (on a failed
leg there is no summary — read the artifacts instead).

## Budgets

Every measurement warms up first (untimed) and then takes the minimum of three runs (theme switch: minimum of five timed reps after a discarded settle rep) — see the opening caveat above for the full exception list, including the report-only singles and the median-of-3 fresh segment; timings are fractional milliseconds (`Elapsed.TotalMilliseconds`) so sub-millisecond costs stay visible. The theme measurement clears the process-wide shared snapshot cache (LRU, 64 entries) before each timed build, so it times the parse the first theme in a process pays, regardless of test order (round-5/6 lineage). The icon-index memory is asserted too: under 3.1M chars of path data (the roughly 2.89M chars are kept for the process lifetime, about 5.8 MB as UTF-16).

- `Icons.json` parses in under 400 ms.
- Each theme variant builds in under 350 ms on net10.0-windows, cache cleared per timed build (Light, Dark and HighContrast timed separately since round-15 F15-PERF-01; the table quotes Light, the startup-perf theme summary quotes all three; the first HighContrast build and a cache-hit second-instance Light build are timed and reported but not asserted (round-20 F20-PERF-07; recorded in the recording line above)).
- A `CrystalWindow` costs less than half of the theme build measured by the same run — with a **1 ms floor**, capped at half that ceiling — and under an absolute ceiling of a quarter of the theme budget (87 ms), so a window regressing toward a full theme build fails even if the theme build also regressed. The window test also asserts its own theme measurement against the theme budget. The window timing is ApplyTemplate plus a Measure/Arrange pass on a shared theme, not a real Show (round-8 F8-PERF-02).
- 50 default-elevation `Card`s: construction + first render (fresh cards each repetition, construction timed — round-9 F9-PERF-03; one shared size, so shadow masks are warm after the first repetition; the first repetition (process-warm) is reported in the summary line but not hard-asserted (first-render JIT on a shared runner is not a library budget)) is asserted under 600 ms, and a subsequent resize to 50 distinct fractional sizes per card (round-14 F14-PERF-03: non-round sizes asserted distinct in the test, shadow-mask cache cleared before each timed repetition so each rep pays 50 mask builds) is asserted under 300 ms. One 144-DPI resize rep is reported in the summary but not asserted (round-20 F20-PERF-07; at the slice 29-B harvest CI run recording it took 109.7 ms (net10.0-windows)).
- Theme switching (Light↔Dark) is measured over a shown, populated window (cards, a list box and a data grid) with the dispatcher drained after each switch (content render, not a full composition frame — round-15 F15-PERF-08), per direction (round-9 F9-PERF-04), asserted under 150 ms each (the pumped worst-of-reps is asserted under a 300 ms tripwire = 2x budget since round-20 F20-PERF-08). Round-14 F14-PERF-01 methodology: warmup switches are pumped once, the first timed pair is a discarded settle rep, minima come from the next five pairs (round-23 F23-QA-01: timed reps 3 -> 5, settle rep kept), and the SetTheme-only duration (pump excluded) is asserted under its own 100 ms sub-budget (recalibrated from 80 ms against the observed 81-85 ms firing minima; all five timed reps per direction are transcribed beside the minima since round-23 F23-PERF-01). If only the pumped total fails on `windows-2025` while the SetTheme-only sub-budget passes comfortably (round-16 F16-PERF-03: both directions' SetTheme-only minima at or under 40 ms, half the 80 ms sub-budget, with the pumped max-of-reps recorded beside the minima in the summary; worst-of-reps recorded at the slice 29-B harvest CI run (2027-01-02): Light->Dark 182.1 ms, Dark->Light 103.6 ms (2x-budget tripwire asserted since round-20 F20-PERF-08); first-ever switch 0.00 ms (report only); SetTheme-only minima vs the 100 ms sub-budget: Light->Dark 54.4 ms, Dark->Light 55.3 ms (round-21 F21-PERF-05); large-shape (200 controls, report only): switch (SetTheme-only, min of 3) 76.0 ms, show (show+layout+render, min of 3) 183.5 ms (round-22 F22-PERF-07; scopes labeled round-23 F23-PERF-06); SetTheme reps recorded at the slice 29-B harvest CI run (2027-01-02): Light->Dark [143.4, 54.5, 57.5, 79.9, 54.4] ms, Dark->Light [55.3, 59.1, 68.5, 56.0, 57.6] ms; pumped reps recorded at the slice 29-B harvest CI run (2027-01-02): Light->Dark [182.1, 86.5, 90.4, 118.2, 86.8] ms, Dark->Light [86.6, 95.5, 103.6, 87.3, 88.6] ms (round-23 F23-PERF-01; watch round-24 F24-PERF-01 durable state round-25 F25-PERF-01: watch: clear; raised when 2+ of 5 SetTheme reps in a direction reach the 100 ms sub-budget or a pumped minimum exceeds 135 ms, and two consecutive raised recordings open a budget review)), the sanctioned response is one isolated rerun of that single test, logged with its SetTheme-only and pumped values in the release commit notes; a failure that repeats on the rerun blocks merge — the 150 ms budget is not raised for slow pools.
- Allocation budgets (round-14 F14-PERF-04; net10.0-windows via `GC.GetTotalAllocatedBytes`): a minimum-of-three Icons.json parse under 48 MB, minimum-of-three cache-cleared Light/Dark theme builds under 24 MB each, minimum-of-three 50-Card create+resize under 24 MB, minimum-of-three theme switches under 6 MB per direction (round-15 F15-PERF-02: both directions probed; budgets unchanged, headroom recorded in the allocation table). Allocation probe spreads at the slice 29-B harvest CI run recording (largest min-of-3 spread across the six probed scenarios): net10 0.60 MB (report only, round-21 F21-PERF-05).
- The currency guard cannot see the `windows-2025` runner image changing behind its label (round-15 F15-PERF-03): a sudden across-the-board shift at a constant diff is an image change; re-record before trusting the table.
- TreeView absent pending selection (round-14 F14-PERF-02): settling an absent `BindableSelectedItem` on a 610-node tree to its armed/quiescent state is hard-asserted under the 250 ms charter target (the 750 ms ceiling is documented rerun guidance for slow pools, mirroring the theme-switch protocol — round-15 F15-PERF-09).
- Full icon-set materialization and cold icon search (round-19 F19-PERF-04): parsing every deduplicated icon kind into the bounded geometry cache is asserted under 5000 ms, and the first icon search on a cold index under 1000 ms; both are recorded as table rows since round-20 F20-PERF-03. Warm `PackIcon.Search` min-of-3 for the same query at the slice 29-B harvest CI run recording (0 hits): 0.06 ms (net10.0-windows, report only, round-21 F21-PERF-07).
- TreeView checkbox cascade (round-19 F19-PERF-02): cascading a check state over a realized tree is asserted under the 750 ms ceiling; recorded as a table row since round-20 F20-PERF-03.
- Cache-cleared `PackIcon` geometry re-parses (the 18 longest path-data kinds, `None` excluded, index warm — round-9 F9-PERF-05, de-biased in round 12) are asserted under 25 ms.
- Cache notes (round-15 F15-PERF-07/F15-PERF-12/F15-PERF-13): the shadow-mask cache is exact-double keyed with LRU hit-refresh eviction (a same-size dedupe, not a resize cache — continuous fractional resize still rebuilds masks per new size); the ShadowConverter clone cache stays bounded FIFO by design (clone+freeze under its lock, retained count bounded — accepted without hit-refresh); `SharedResourceDictionary` is a single process-wide LRU cache (hit-refresh, 64 entries) that evicts the least-recently-used snapshot instead of clearing wholesale, and every source assignment still copies the full flattened snapshot copy-on-hit (bounded by the 100k copy-work budget, round-15 F15-ARCH-06, and a 256 copy-depth bound, round-17 F17-ARCH-04).
- Fresh-process first window (round-25 F25-PERF-02): the medians of three cold spawns are asserted under loose smoke budgets (icons 600 ms, theme 1500 ms, show 2000 ms, total 4000 ms); the medians and ranges are transcribed into the recording line report-only, so the budgets guard a broken cold start without pretending to distribution-calibrated regression budgets.
- Showing a `CrystalWindow` — layered-window creation, a render tick and an offscreen render, close — is asserted under 500 ms.

When the recorded baseline moves, update the table above and the constants in the test together.

## Test coverage floors

The `Test gates` CI step asserts line coverage for the net10.0-windows leg (duplicate reports must agree
within 0.001 and the minimum counts, round-9 F9-QA-04). The 1.10.0 tag run recorded
58.0 % (net10.0-windows); the floor was raised to 63.0 % in the round-22 22-F harvest and raised to 64.0 % at the slice 23-B re-record (round-23 F23-PERF-04: recorded 67.1 % holds at least 67 %, so the floor ratchets one point to restore the margin guard slack).
The recording run for the table above measured
67.6 % (net10.0-windows; branch coverage 46.6 %). The net10 test total pinned in the `Test gates` step of `ci.yml` (851 net10.0-windows at the slice 29-B recording, plus the plain-net10.0 LogicTests suite of 105 cases gated in the Build job and the Linux leg) must match the sorted name lists in `.github/test-names/` — refresh the numbers below together with the totals when they move. Template ViewModel tests and the page/sample/template goldens run on the net10.0-windows leg behind `CRYSTAL_VMTESTS`/`CRYSTAL_GOLDENS`, against the committed baselines (round-20 F20-QA-03).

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

- `Crystal.UI.dll` is about 5.54 MB (hand-maintained approximate total, last verified 2027-01-01; the source-derivable figures in this bullet are gate-checked in round-27 F27-PERF-06): `Icons.json` 2.92 MB (1540 icons) and the fonts (Inter, Comfortaa,
  Geist Mono) 1.18 MB.
- Trim the icon set for a private build: `tools/trim_icons.py --subset …` writes the file and
  `dotnet pack src/Crystal.UI/Crystal.UI.csproj -p:CrystalUI_IconsJson=<file>` embeds it instead of the
  full set (see [REVIT-PLUGIN.md](REVIT-PLUGIN.md)). Icons outside the subset stay in `PackIconKind` but
  render nothing; the full-set icon tests return early in such a build.
- Each satellite language adds a roughly 6 KB folder (hand-maintained approximate, last verified 2027-01-01) (`ru/Crystal.UI.resources.dll`, …); English is the neutral
  resource.

## Layered windows

Every `CrystalWindow` is layered (`WindowStyle=None` + `AllowsTransparency=True` in the `Crystal.Window`
style), which renders without the hardware path. For a large window (clash results, big grids)
use the square opt-out: `Style="{StaticResource Crystal.Window.Square}"` — same header and pin toggle,
no rounded corners and no window shadow.
