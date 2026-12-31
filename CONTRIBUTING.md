# Contributing

Crystal.UI fork (BIMSoftwareDev). Thank you for wanting to help!

## Branches

- `main` — stable branch, merge commits only (PRs from `develop` or `feature/*`).
- `develop` — integration branch.
- `feature/<short-name>`, `fix/<short-name>` — working branches off `develop`.

Changes go through a pull request into `develop` only; into `main` — from `develop` after a green CI.

## Build and tests

The .NET SDK **10.0.100+** is required — `global.json` pins it:

```powershell
dotnet build Crystal.UI.slnx -c Release
dotnet test tests/Crystal.UI.Tests/Crystal.UI.Tests.csproj -c Release -f net10.0-windows
# demo application
dotnet run --project src/Crystal.UI.Demo -c Release
```

The library has a single target, `net10.0-windows` — that one target must build without errors.
On Linux/macOS the projects build with `-p:EnableWindowsTargeting=true`, but the WPF tests and the demo only run on Windows; CI runs the build and the tests on Windows.
CodeQL runs on push/PR to `main`/`develop` plus a weekly schedule on its own per-event concurrency group, so scheduled analyses never queue behind or cancel push analyses (round-15 F15-OPS-14).

## Code rules

- Semantic colors and sizes — `Crystal.*` tokens only; a raw `#RRGGBB` in the theme XAML is forbidden
  (checked by a test). A new palette color goes into both `Palette.Light.xaml` and `Palette.Dark.xaml`;
  a new semantic brush key goes into `Schemes/Light.xaml`, `Schemes/Dark.xaml` and
  `Schemes/HighContrast.xaml` (HighContrast maps it to a `SystemColors` entry) — all three schemes
  keep the same key set (checked by a test).
- Key naming: `Crystal.Brush.<Role>[.<State>]`, `Crystal.Radius.<Step>`,
  `Crystal.FontSize.*`, `Crystal.Spacing.*`, `Crystal.Motion.*`.
- The public API is a contract: renaming/removal only in a major version, and `[Obsolete]` first.
- Follow `.editorconfig`; new C# files — file-scoped namespace, `Nullable`, 4 spaces.
- Attached properties — `*Assist`, styles — `Crystal.<Control>[.<Variant>]`.

## Tests

- New behavior — a new test in `tests/Crystal.UI.Tests` (xUnit; pure-logic pins that must run on any OS go in `tests/Crystal.UI.LogicTests`).
- Theme tests read the XAML from the repository (`RepoPaths`) — edit the XAML so that the parity and
  the resolvability of the resources stay green.
- Create WPF types inside `StaRunner.Run(...)` (an STA thread with a Dispatcher).

Test-project shape (round-23 F23-ARCH-04, reviewed 2026-12-30): `tests/Crystal.UI.Tests` stays a single project referencing the library, the demo, the sample, `Crystal.UI.TemplateHost` and `Crystal.UI.FreshProbe` by explicit acceptance (round-24 F24-ARCH-05: the FreshProbe scenario-executable reference joined in round-23 F23-PERF-02 and is covered by the same re-review); the library-only versus visual/template split is deferred until a demo, sample, template or FreshProbe compile break actually blocks the library suite, and is re-reviewed at that point or by 2027-06-30. The Revit API version is the one shared `$(RevitApiVersion)` pin in the root `Directory.Build.props` (the shipped template keeps its own per-variant pins); the Nice3point ref-copy layout in the test project is parameterized as `$(RevitApiRefTfm)` and fails at build time, not silently, if the feed layout changes.

Logic-test link project (round-25 F25-ARCH-05): `tests/Crystal.UI.LogicCore` owns no sources of its own - it links four pure template helpers from `templates/crystal-revit-plugin/` plus the library's `Converters/FiniteDoubleParsing.cs` into a plain net10.0 library so coverlet can instrument them on the Linux leg, and `Crystal.UI.LogicTests` references it as if it were a normal library (the whole linked set - the four template helpers plus the library's `Converters/FiniteDoubleParsing.cs` - and the solution's project membership are pinned by `TemplateHostCompletenessTests`, so a new pure template helper or src link joins the Linux coverage only deliberately, and a new csproj joins `Crystal.UI.slnx` or is named there as a deliberate exclusion, never by accident).

## Visual goldens

The demo pages (`tests/Crystal.UI.Tests/VisualBaseline`-driven `DemoViewGoldenTests`) and the scenes
(`VisualScene` tests) are compared pixel by pixel with the PNG files under
`tests/Crystal.UI.Tests/VisualBaselines/`. When a render differs, the test writes `<name>.actual.png`
next to the baseline and fails; the CI artifact `test-results-net10` carries the rendered images.

To accept an intentional visual change:

1. Run the tests, download the `test-results-net10` artifact from the failed CI run (or use the local
   `*.actual.png` files).
2. Refresh the baselines with the harvest script — `python3 tools/harvest_ci.py --run <id> --artifacts artifacts --copy-goldens`
   copies the actuals over the baselines with the `.actual` suffix stripped and syncs the README screenshot
   copies — or copy every `.actual.png` over its baseline manually (drop the `.actual` suffix) and delete the
   leftover `.actual.png` files (they are ignored by git: `tests/Crystal.UI.Tests/VisualBaselines/**/*.actual.png`).
3. Describe the change in the PR description (the `CHANGELOG.md` entry lands with the release train, not in
   slice commits) and, for a theme change, note all three schemes (Light, Dark, High Contrast).
4. The image height may drift by up to 2 pixels (the same layout measured one line-height off) without
   failing the test; anything above that is a real layout change and must be accepted as above.

## README translations

The READMEs are translated into 11 languages next to `README.md` (12 READMEs in total with the English root, plus the generated `README-nuget-eng.md`). A translation repeats the English
headings, the fenced code blocks and the file link targets verbatim, so a change to `README.md`
(commands, links, code samples) is copied into every `README.*.md` in the same PR — `ReadmeLocalizationTests`
fails otherwise. Prose is translated freely; native Russian text in the language switcher is allowed
only in `README.ru.md` (the English-only guard allowlists that file).

## Commits and PRs

- A commit subject in the imperative (English). A conventional prefix (`fix(DialogHost): …`) is welcome but not enforced — the history contains both styles (round-6 F6-UP-10).
- A PR: a "what/why" description, before/after screenshots for visual changes (Light, Dark and High Contrast),
  a "Closes #…" note; a change to `README.md` — the same change in the 11 translations (see
  "README translations"); a visual change — the refreshed baselines committed.
- A behavior change — describe it in the PR/commit text; maintainers add the `CHANGELOG.md` entry when cutting the release (slice commits do not touch `CHANGELOG.md`).

## License

By submitting a PR you agree that your contribution is licensed under MIT (see `LICENSE.txt`).

## Converters

Theme templates consume converters through their `Converter.Instance` singleton (`{x:Static converters:FooConverter.Instance}`); that is the house convention. `Themes/Converters.xaml` keeps three keyed registrations (`BooleanToVisibilityConverter`, `TextVisibilityConverter`, `CoalesceValueConverter`) for the window-chrome templates and for consumers. Do not add new keyed converters — add an `Instance` singleton instead. A few converters live nested in `Controls/*Assist.Validation.cs` for historical public-API reasons; do not add new ones there.
