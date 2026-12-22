# Documentation index

The guides of Crystal.UI live in this folder. They are written in English; the READMEs speak 12 languages.
Start with the guide that matches what you are doing:

| Document | What it is for |
| :--- | :--- |
| [TOKENS.md](TOKENS.md) | The token glossary: every `Crystal.Brush.*` brush (Light/Dark in hex), the metrics and the shadows — generated from the theme by `tools/gen_tokens_doc.py` |
| [COMPANY-THEME.md](COMPANY-THEME.md) | A brand style on top of Crystal.UI: a brand in 6–10 keys |
| [COMPONENTS.md](COMPONENTS.md) | The demo sections by component |
| [LOCALIZATION.md](LOCALIZATION.md) | The UI languages (English by default and the satellites), switching the culture at runtime, adding a language, right-to-left |
| [REVIT-PLUGIN.md](REVIT-PLUGIN.md) | Crystal.UI in a Revit plugin: the `dotnet new` template, the shared theme, a DockablePane, long-running work, the non-layered window opt-out and the icon subset |
| [MIGRATION.md](MIGRATION.md) | Moving from upstream `Crystal.UI` 1.0.0 (or your own styles) to this fork; the 1.1.0 → 1.2.0 notes (English by default) |
| [SEMVER.md](SEMVER.md) | The public API, SemVer and deprecation |
| [RELEASE.md](RELEASE.md) | The release checklist: version, annotated tag, the `pack` job, NuGet |
| [PERF.md](PERF.md) | Startup and per-window cost: the recorded CI numbers, the budgets, one theme per process, the assembly size |
| [A11Y-FOCUS.md](A11Y-FOCUS.md) | Keyboard focus, the contrast tokens, Windows High Contrast and the manual Windows checklist |
| [AUDIT-2026-12.md](AUDIT-2026-12.md) | Audit round 1: the architecture, consumer, QA, docs and security findings |
| [AUDIT-2026-12-round2.md](AUDIT-2026-12-round2.md) | Audit round 2: what was still open after round 1 |
| [AUDIT-2026-12-round4.md](AUDIT-2026-12-round4.md) | Audit round 4: the by-role findings register (P0–P3), the plan and its status |
| [AUDIT-2026-12-round5.md](AUDIT-2026-12-round5.md) | Audit round 5: the by-role findings register (P0–P3) and the follow-up plan after 1.2.0 and the net10 target |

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
- `tools/bump_version.py` — the version bump of `RELEASE.md` (CI runs `--check`).
