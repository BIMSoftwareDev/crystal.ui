## What was done

<!-- Briefly: what and why. Link to the issue: Closes #... -->

## How it was verified

- [ ] `dotnet build Crystal.UI.slnx -c Release` (net48, net8.0-windows, net10.0-windows)
- [ ] `dotnet test tests/Crystal.UI.Tests/Crystal.UI.Tests.csproj -c Release`
- [ ] Visual changes checked in Light, Dark and High Contrast (before/after screenshots attached)
- [ ] An entry was added to `CHANGELOG.md` (`[Unreleased]`)

## Checklist for UI components

- [ ] Only `Crystal.*` tokens are used, no new raw hex colors
- [ ] Light and Dark keys changed in sync (palette and schemes)
- [ ] Keyboard focus is visible, keyboard navigation checked
- [ ] Public API: no renames/removals, or there is an `[Obsolete]` and a `BREAKING` note
