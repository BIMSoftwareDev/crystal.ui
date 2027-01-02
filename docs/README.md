# Documentation index

The guides of Crystal.UI live in this folder. They are written in English; the READMEs speak 12 languages.
Start with the guide that matches what you are doing:

There is no generated docs site (no DocFX): these markdown files are the documentation, rendered by
GitHub as they are. Revisit the decision when the guides outgrow a repository folder.

| Document | What it is for |
| :--- | :--- |
| [TOKENS.md](TOKENS.md) | The token glossary: every `Crystal.Brush.*` brush (Light/Dark in hex, High Contrast by system role), the metrics and the shadows — generated from the theme (`tools/gen_tokens_doc.py`). |
| [COMPANY-THEME.md](COMPANY-THEME.md) | A brand style on top of Crystal.UI: a brand in 6–10 keys. |
| [COMPONENTS.md](COMPONENTS.md) | The demo sections by component — generated from the `DemoSection` headers of the demo views (`tools/gen_components_doc.py`). |
| [LOCALIZATION.md](LOCALIZATION.md) | The UI languages (English by default and the satellites), switching the culture at runtime, adding a language, right-to-left. |
| [REVIT-PLUGIN.md](REVIT-PLUGIN.md) | Crystal.UI in a Revit plugin: the `dotnet new` template, the shared theme, a DockablePane, long-running work, the non-layered window opt-out and the icon subset. |
| [MIGRATION.md](MIGRATION.md) | Migrating from upstream `Crystal.UI` 1.0.0 (or your own styles) to this fork; the 1.1.0 → 1.2.0 (English by default) and the per-version walkthrough up to the current release. |
| [SEMVER.md](SEMVER.md) | The public API, SemVer and deprecation. |
| [2.0-REMOVALS.md](2.0-REMOVALS.md) | The 2.0.0 removal inventory: every `[Obsolete]` member promised removal in 2.0, the breaking budget and the support transition — generated from the API snapshot (`tools/gen_2_0_removals.py`). |
| [RELEASE.md](RELEASE.md) | The release checklist: version, annotated tag, the `pack` job, NuGet. |
| [ROADMAP.md](ROADMAP.md) | Near-term plans and the known issues that outlive a slice. |
| [UPSTREAM.md](UPSTREAM.md) | The upstream policy: no default PRs, the baseline tag, the sync procedure. |
| [.github/SUPPORT.md](../.github/SUPPORT.md) | Support and release cadence. |
| [PERF.md](PERF.md) | Startup and per-window cost: the recorded CI numbers, the budgets, one theme per process, the assembly size. |
| [EXECUTED-COVERAGE.md](EXECUTED-COVERAGE.md) | The name-referenced coverage inventory: public types the tests reference by name vs snapshot-only types (a reference scan, not executed coverage). |
| [A11Y-FOCUS.md](A11Y-FOCUS.md) | Keyboard focus, the contrast tokens, Windows High Contrast and the manual Windows checklist. |
| [releases/](releases/) | Per-version human release summaries (`<version>.md`), prepended to the GitHub Release body by the pack job. Summaries exist from 1.6.0 onward; earlier releases are documented in CHANGELOG.md only. |
| [AUDIT-2026-12.md](AUDIT-2026-12.md) | The first round of the audit: the architecture, consumer, QA, docs and security findings. |
| [AUDIT-2026-12-round2.md](AUDIT-2026-12-round2.md) | The second round of the audit: what was still open after the first one. |
| [AUDIT-2026-12-round4.md](AUDIT-2026-12-round4.md) | The round-4 by-role audit: the register (P0–P3), the plan and its closure in 1.2.0. |
| [AUDIT-2026-12-round5.md](AUDIT-2026-12-round5.md) | The round-5 by-role audit: the register (P0–P3) and the follow-up plan after 1.2.0 and the net10 target. |
| [AUDIT-2026-12-round6.md](AUDIT-2026-12-round6.md) | The round-6 design-system audit: the register (P0–P3) by thirteen roles and the follow-up plan after 1.3.2. |
| [AUDIT-2026-12-round7.md](AUDIT-2026-12-round7.md) | The round-7 audit of the design system: the register (P0–P3) by thirteen roles and the follow-up plan (slices 7-A to 7-D). |
| [AUDIT-2026-12-round8.md](AUDIT-2026-12-round8.md) | The round-8 audit: the register (P0–P3) by thirteen roles and the follow-up plan (slices 8-A to 8-D). |
| [AUDIT-2026-12-round9.md](AUDIT-2026-12-round9.md) | The round-9 audit: average 6.69, 164 findings (P0 0 · P1 8 · P2 54 · P3 102) and the follow-up plan (slices 9-A to 9-D). |
| [AUDIT-2026-12-round10.md](AUDIT-2026-12-round10.md) | The round-10 audit: average 6.85, 133 findings (P0 0 · P1 10 · P2 54 · P3 69) and the follow-up plan (slices 10-A to 10-D). |
| [AUDIT-2026-12-round11.md](AUDIT-2026-12-round11.md) | The round-11 audit: average 6.54, 157 findings (P0 1 · P1 11 · P2 55 · P3 90) and the follow-up plan (slices 11-A to 11-D). |
| [AUDIT-2026-12-round12.md](AUDIT-2026-12-round12.md) | The round-12 audit: average 6.77, 155 findings (P0 0 · P1 17 · P2 64 · P3 74) and the follow-up plan (slices 12-A to 12-D, shipped in 1.20.0–1.22.0). |
| [AUDIT-2026-12-round13.md](AUDIT-2026-12-round13.md) | The round-13 audit: average 7.62, 134 findings (P0 0 · P1 6 · P2 32 · P3 96) and the follow-up plan (slices 13-A to 13-D). |
| [AUDIT-2026-12-round14.md](AUDIT-2026-12-round14.md) | The round-14 audit: average 7.77, 131 findings (P0 0 · P1 2 · P2 29 · P3 100) and the follow-up plan (slices 14-A to 14-D). |
| [AUDIT-2026-12-round15.md](AUDIT-2026-12-round15.md) | The round-15 audit: average 7.15, 140 findings (P0 0 · P1 20 · P2 47 · P3 73) and the follow-up plan (slices 15-A to 15-D). |
| [AUDIT-2026-12-round16.md](AUDIT-2026-12-round16.md) | The round-16 audit: average 7.15, 135 findings (P0 0 · P1 19 · P2 55 · P3 61) and the follow-up plan (slices 16-A to 16-D). |
| [AUDIT-2026-12-round17.md](AUDIT-2026-12-round17.md) | The round-17 audit: average 7.08, 52 findings (P0 0 · P1 4 · P2 19 · P3 29) and the follow-up plan (slices 17-A to 17-D). |
| [AUDIT-2026-12-round18.md](AUDIT-2026-12-round18.md) | The round-18 audit: average 7.23, 69 findings (P0 0 · P1 0 · P2 17 · P3 52) and the follow-up plan (slices 18-A to 18-D). |
| [AUDIT-2026-12-round19.md](AUDIT-2026-12-round19.md) | The round-19 audit: average 6.92, 73 findings (P0 0 · P1 6 · P2 27 · P3 40) and the follow-up plan (slices 19-A to 19-D). |
| [AUDIT-2026-12-round20.md](AUDIT-2026-12-round20.md) | The round-20 audit: average 7.15, 91 findings (P0 0 · P1 3 · P2 32 · P3 56) and the follow-up plan (slices 20-A to 20-H). |
| [AUDIT-2026-12-round21.md](AUDIT-2026-12-round21.md) | The round-21 audit: average 7.00, 91 findings (P0 0 · P1 2 · P2 31 · P3 58) and the follow-up plan (slices 21-A to 21-I). |
| [AUDIT-2026-12-round22.md](AUDIT-2026-12-round22.md) | The round-22 audit: average 6.85, 85 findings (P0 0 · P1 6 · P2 30 · P3 49) and the follow-up plan (slices 22-A to 22-I). |
| [AUDIT-2026-12-round23.md](AUDIT-2026-12-round23.md) | The round-23 audit: average 7.31, 54 canonical findings (P0 0 · P1 1 · P2 10 · P3 43) and the follow-up plan (slices 23-A to 23-I). |
| [AUDIT-2026-12-round24.md](AUDIT-2026-12-round24.md) | The round-24 audit: average 8.08, 34 canonical findings (P0 0 · P1 0 · P2 1 · P3 33) and the follow-up plan (slices 24-A to 24-I). |
| [AUDIT-2026-12-round25.md](AUDIT-2026-12-round25.md) | The round-25 audit: average 8.08, 45 canonical findings (P0 0 · P1 0 · P2 2 · P3 43) and the follow-up plan (slices 25-A to 25-F). |
| [AUDIT-2026-12-round26.md](AUDIT-2026-12-round26.md) | The round-26 audit: average 8.23, 46 canonical findings (P0 0 · P1 0 · P2 2 · P3 44) and the follow-up plan (slices 26-A to 26-G). |
| [AUDIT-2026-12-round27.md](AUDIT-2026-12-round27.md) | The round-27 audit: average 8.00, 50 canonical findings (P0 0 · P1 0 · P2 5 · P3 45) and the follow-up plan (slices 27-A to 27-G). |
| [AUDIT-2026-12-round28.md](AUDIT-2026-12-round28.md) | The round-28 audit: average 8.23, 58 canonical findings (P0 0 · P1 0 · P2 2 · P3 56) and the follow-up plan (slices 28-A to 28-H). |
| [AUDIT-2026-12-round29.md](AUDIT-2026-12-round29.md) | The round-29 audit: average 8.15, 50 canonical findings (P0 0 · P1 0 · P2 2 · P3 48) and the follow-up plan (slices 29-A to 29-F). |
| [AUDIT-2026-12-round30.md](AUDIT-2026-12-round30.md) | The round-30 audit: average 8.38, 56 canonical findings (P0 0 · P1 0 · P2 2 · P3 54) and the follow-up plan (slices 30-A to 30-G). |

## Other things in this folder

- `1.png` … `6.png` — the demo application screenshots the READMEs show (English UI, light theme);
- `preview/` and `composites/` — the HTML sources and the PNG renders of the showcase composites
  (`docs/composites/*.png`);
- `logo.svg` — the project logo.

## Tooling that keeps the documents honest

- `tools/gen_tokens_doc.py` — regenerates `TOKENS.md` from the theme XAML (CI runs `--check`);
- `tools/gen_components_doc.py` — regenerates `COMPONENTS.md` from the `DemoSection` headers of the demo views (CI runs `--check`);
- `tools/contrast_audit.py` — checks the contrast pairs quoted in `A11Y-FOCUS.md`;
- `tools/gen_nuget_readme.py` — generates `README-nuget-eng.md` (the readme nuget.org shows) from `README.md`;
- `tools/trim_icons.py` — the icon subset helper named in `REVIT-PLUGIN.md` and `PERF.md`;
- `tools/gen_2_0_removals.py` — regenerates `2.0-REMOVALS.md` from the public-API snapshot (`bump_version.py --check` fails on drift);
- `tools/test_bump_version.py` — unit tests for the release snapshot classifier (CI runs it in the pwsh-parse job);
- `tools/bump_version.py` — the version bump of `RELEASE.md` (CI runs `--check`);
- `tools/perf_rerecord.py` — re-records the `PERF.md` coverage and budget sentences from a CI run;
- `tools/harvest_ci.py` — harvests pinned test names and golden baselines from CI artifacts;
- `tools/verify_release_assets.py` — verifies a GitHub Release asset set, digests and SBOM hashes;
- `tools/snapshot_diff.py` — the public-API snapshot classifier extracted from bump_version.py (round-28 F28-ARCH-07); bump_version re-exports its surface;
- `tools/perf_consts.py` — the shared anchored parser for the startup budget constants in the test sources;
- `tools/extract_workflow_pwsh.py` — extracts the PowerShell blocks from the workflow files for replay checks;
- `tools/test_perf_rerecord.py` — unit tests for the PERF recorder;
- `tools/test_harvest_ci.py` — unit tests for the CI harvest tool;
- `tools/test_verify_release_assets.py` — unit tests for the release-asset verifier;
- `tools/test_workflow_bindings.py` — replays the extracted workflow blocks locally and in CI.
- `tools/test_contrast_audit.py` — unit tests for the contrast auditor;
