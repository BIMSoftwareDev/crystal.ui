# Contributing

Crystal.UI fork (BIMSoftwareDev). Thank you for wanting to help!

## Branches

- `main` — stable branch, merge commits only (PRs from `develop` or `feature/*`).
- `develop` — integration branch.
- `feature/<short-name>`, `fix/<short-name>` — working branches off `develop`.

Changes go through a pull request into `develop` only; into `main` — from `develop` after a green CI.

## Build and tests (Windows required)

The .NET SDK is required (9.0.200+ for `.slnx`; the .NET 8 SDK is enough for the project without the solution):

```powershell
dotnet build Crystal.UI.slnx -c Release
dotnet test tests/Crystal.UI.Tests/Crystal.UI.Tests.csproj -c Release
# demo application
dotnet run --project src/Crystal.UI.Demo -c Release -f net8.0-windows
```

The library is multi-target: `net48;net8.0-windows` — both targets must build without errors.
On Linux/macOS the WPF projects do not build: CI runs the build and the tests on `windows-latest`.

## Code rules

- Semantic colors and sizes — `Crystal.*` tokens only; a raw `#RRGGBB` in the theme XAML is forbidden
  (checked by a test). A new color goes into both `Palette.Light.xaml` and `Palette.Dark.xaml`
  and into both `Schemes/Light.xaml` / `Schemes/Dark.xaml` with the same set of keys.
- Key naming: `Crystal.Brush.<Role>[.<State>]`, `Crystal.Radius.<Step>`,
  `Crystal.FontSize.*`, `Crystal.Spacing.*`, `Crystal.Motion.*`.
- The public API is a contract: renaming/removal only in a major version, and `[Obsolete]` first.
- Follow `.editorconfig`; new C# files — file-scoped namespace, `Nullable`, 4 spaces.
- Attached properties — `*Assist`, styles — `Crystal.<Control>[.<Variant>]`.

## Tests

- New behavior — a new test in `tests/Crystal.UI.Tests` (xUnit).
- Theme tests read the XAML from the repository (`RepoPaths`) — edit the XAML so that the parity and
  the resolvability of the resources stay green.
- Create WPF types inside `StaRunner.Run(...)` (an STA thread with a Dispatcher).

## Commits and PRs

- A commit in the imperative, with a scope: `fix(DialogHost): use Crystal.Brush.Overlay token`.
- A PR: a "what/why" description, before/after screenshots for visual changes (Light and Dark),
  a "Closes #…" note.
- A behavior change — a line in `CHANGELOG.md` (the `[Unreleased]` section).

## License

By submitting a PR you agree that your contribution is licensed under MIT (see `LICENSE.txt`).
