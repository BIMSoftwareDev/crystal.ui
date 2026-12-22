# Performance — what is measured and what it costs

Recorded on the `windows-latest` CI runner, 2026-12 (net8.0-windows = Revit 2025 / 2026; net48 = Revit 2024).
The `net10.0-windows` target (the Revit API of Revit 2027 and the 2025.5 / 2026.5 point releases is .NET 10)
runs the same behaviour tests and uses the same net8 budgets: 1000 ms for the theme, 400 ms per window.
The visual goldens stay on net8.0-windows: WPF on .NET 10 rasterizes text slightly differently (0.2–0.5 % of
the pixels, up to a few dozen channel steps), so the same baselines would report a diff on every page.

| Measurement | net8.0-windows | net48 |
| --- | ---: | ---: |
| `Icons.json` parsed (`PackIconDataFactory.CreateIcons`) | ~145 ms | ~121 ms |
| `CrystalTheme` + control styles built | ~290 ms | ~529 ms |
| a `CrystalWindow` created and templated on a shared theme | ~16 ms per window | ~162 ms per window |

Where the numbers come from: `tests/Crystal.UI.Tests/StartupPerformanceTests` writes them into a
`startup-perf-*.md` file next to the test assembly, and the CI step `Startup performance summary` appends
the file to the job summary of every run.

## Budgets

The tests assert `Icons.json` parses in under 600 ms, the theme builds in under 1000 ms on net8 /
1600 ms on net48 and a `CrystalWindow` is created and templated in under 400 ms per window. The budgets are
headroom for a noisy runner, not a fixed multiple of the recorded numbers: the icon budget is 4.1× the net8
value and the theme budget 3.4×, while the per-window budget is 25× the recorded ~16 ms — a window that
rebuilt the theme would still pass, so that number is the first to tighten (see `F5-CON-08` in
`AUDIT-2026-12-round5.md`). When the recorded baseline moves, update the table above and the constants in
the test together.

The numbers are in-process and warm-JIT: the CLR and assembly load of the host application is not part of
them, and the first touch of a type pays its JIT. The cold start of a plugin is dominated by the host
(Revit), so the library keeps the per-window cost at zero extra theme work: create the theme once
(`UiTheme.Shared` in the template) and let every window share it; a window then only instantiates the
template (the 400 ms budget).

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
