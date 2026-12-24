## Summary

<!-- What changes and why. Link to the issue: Closes #... -->

## Gates

- [ ] Local build is clean: `dotnet build Crystal.UI.slnx -p:EnableWindowsTargeting=true`
- [ ] `dotnet test tests/Crystal.UI.Tests/Crystal.UI.Tests.csproj -c Release` passes
- [ ] Generators in sync: `python tools/gen_tokens_doc.py --check`, `python tools/gen_components_doc.py --check`, `python tools/gen_nuget_readme.py --check`
- [ ] README maintained in all 13 languages (identical heading structure; `ReadmeLocalizationTests`)
- [ ] Visual goldens updated if rendering changed (`tests/Crystal.UI.Tests/VisualBaselines/`)
- [ ] Contrast audit passes: `python tools/contrast_audit.py`
- [ ] Public API snapshot refreshed if the API changed (`tests/Crystal.UI.Tests/PublicApi.snapshot.txt`)
- [ ] An entry was added to `CHANGELOG.md` (`[Unreleased]`)

## Checklist for UI components

- [ ] Only `Crystal.*` tokens are used, no new raw hex colors
- [ ] All three schemes (Light, Dark, High Contrast) changed in sync (palette and schemes)
- [ ] Keyboard focus is visible, keyboard navigation checked
- [ ] Public API: no renames/removals, or there is an `[Obsolete]` and a `BREAKING` note

## How it was verified

- [ ] Visual changes checked in Light, Dark and High Contrast (before/after screenshots attached)

## Notes

<!-- Anything reviewers should look at first. -->
