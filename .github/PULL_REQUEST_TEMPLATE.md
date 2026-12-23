## Summary

<!-- What changes and why. -->

## Gates

- [ ] Local build is clean: `dotnet build Crystal.UI.slnx -p:EnableWindowsTargeting=true`
- [ ] Generators in sync: `python tools/gen_tokens_doc.py --check`, `python tools/gen_components_doc.py --check`, `python tools/gen_nuget_readme.py --check`
- [ ] README maintained in all 13 languages (identical heading structure; `ReadmeLocalizationTests`)
- [ ] Visual goldens updated if rendering changed (`tests/Crystal.UI.Tests/VisualBaselines/`)
- [ ] Contrast audit passes: `python tools/contrast_audit.py`
- [ ] Public API snapshot refreshed if the API changed (`tests/Crystal.UI.Tests/PublicApi.snapshot.txt`)

## Notes

<!-- Anything reviewers should look at first. -->
