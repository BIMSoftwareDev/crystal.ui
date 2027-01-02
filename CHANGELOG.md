# Changelog

The format is [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), versions follow [SemVer](https://semver.org/).

## [Unreleased]

## [2.3.23] — 2027-01-02

- Architecture residuals landed across the gate tools: the release checker phase state is now a typed holder instead of a string-keyed dict, the snapshot parser returns a named parse result and the obsolete-transition scan is split by type and member with order preserved, the living-doc gate is decomposed into shared-read, census, plural-leg and ledger helpers, and the PERF rep-list shape lives in one parser shared by gate and recorder. The harvest golden planning and the release verifier third-party checks are split at their planning/checking seams, the template file list is single-sourced in TemplateFiles.targets (TemplateHost imports it whole, LogicCore imports and removes the non-logic tail, with the completeness inventories following the import), and the contrast auditor gains its own characterization suite. Pump watchdog comments now state the starvation-only scope honestly with a shortened-budget starvation fact behind the new seam, the parallel facts await with a named 30-second bound, and the geometry summary prints at 2dp. There are no library API, theme-key or package-shape changes; this train touches internals, test plumbing and tooling only (round-29 F29-ARCH-01, F29-ARCH-02, F29-ARCH-03, F29-ARCH-04, F29-ARCH-06, F29-ARCH-07, F29-ARCH-08, F29-QA-01, F29-QA-06, F29-PERF-03).
- Gates: net10 tests 853, LogicTests 105, classifier suite 143, verifier suite 61, harvest tool tests 38, workflow bindings 14 (5 skipped), recorder tests 28, contrast suite 11, snapshot-only types 146, coverage floor 64.0% against the 67.51% recording from run 53283783857 at `08af535` (slice 29-F commits `7761536`, `f789b6e`, `37093c3`, `08af535`, `fce8e56`; slice CI run 53280507353 failed on the totals/PERF currency it made necessary, harvest CI run 53281657373 failed on the pump-inventory name the new fact tripped, run 53283783857 recorded PERF, run 53285017198 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.23` points at `e78c471`, the post-bump card harvest commit on top of Release `f808e25` and slice `7761536` (card goldens and docs/3.png harvested from run 53286097465 at the bump commit, per the bump-first ordering; see AUDIT round29 section 5, 29-F entry); it was not moved after publication.

## [2.3.22] — 2027-01-02

### Changed

- Release-tooling checks now bind the evidence they cite instead of accepting lookalike records: the publish-or-pause trigger review and the per-train pause decision must carry the computed consecutive-train count token for the train they name (a publish outcome must also cite its observing CI run id), flaky allowlist renewal citations are probed against GitHub when gh is available, and the PATCH citation duty now covers a wider set of out-of-stem paraphrases of the same set-time wording duty, each probed against the shipped 2.3.9-2.3.21 sections which stay clean. The harvest tool declines an artifacts tree carrying more than one net10 snapshot actual instead of picking the first silently, and the no-previous-tag card check now waives only on its own CRYSTAL_ALLOW_STALE_CARD_GOLDENS variable. PERF text parsing is single-sourced between the gate and the recorder, the pin-only comparison normalizes version literals only on pin lines and the Demo announcement surfaces, and the recorder derives its recording date from the cited run createdAt stamp. There are no library API, theme-key or package-shape changes; this train touches release tooling and tests only (round-29 F29-PM-01, F29-PM-02, F29-PM-03, F29-PM-04, F29-QA-02, F29-QA-03, F29-QA-04, F29-QA-05, F29-QA-07, F29-PERF-01, F29-PERF-02, F29-PERF-04, F29-PERF-05, F29-DOCS-02).
- Gates: net10 tests 852, LogicTests 105, classifier suite 143, verifier suite 61, harvest tool tests 38, workflow bindings 14 (5 skipped), recorder tests 28, snapshot-only types 146, coverage floor 64.0% against the 67.5% recording from run 53261829918 at 020fb60 (slice 29-E commit 3f3aa34; slice CI run 53273915279 FULL; tools, tests and runbook only, PERF recording unchanged).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.22` points at `e34c4f0`, the post-bump card harvest commit on top of Release `cacc213` and slice `3f3aa34` (card goldens and docs/3.png harvested from run 53274747988 at the bump commit, per the bump-first ordering; see AUDIT round29 section 5, 29-E entry); it was not moved after publication.

## [2.3.21] — 2027-01-02

### Changed

- Release asset verification now checks package contents below entry names: the symbol package must carry a rooted nuspec plus a pdb under lib/, the Templates package must carry the deep crystal-revit-plugin template.json, and every nuspec is XML-parsed with its id and version pinned against the package identity (round-29 F29-CON-01). The attested SBOM also pins the Lucide snapshot-id shape, a real calendar timestamp, the verbatim third-party descriptions and the Lucide external-reference pair (round-29 F29-CON-02). The workflow bindings now pin each CI exact-set asset block individually, the Publish download patterns, and the CI third-party type/licence/supplier tuples against the verifier tables, so a one-step or one-field drift fails offline instead of at publish time (round-29 F29-CON-03). There are no library API, theme-key or package-shape changes; this train touches release tooling only.
- Gates: net10 tests 852, LogicTests 105, classifier suite 137, verifier suite 61, harvest tool tests 36, workflow bindings 14 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.5% recording from run 53261829918 at `020fb60` (slice 29-D commit `3937f90`; slice CI run 53268194884 FULL; tools only, PERF recording unchanged).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.21` points at `53599bd`, the post-bump card harvest commit on top of Release `bd6601c` and slice `3937f90` (card goldens and docs/3.png harvested from run 53269310762 at the bump commit, per the bump-first ordering; see AUDIT round29 section 5, 29-D entry); it was not moved after publication.

## [2.3.20] — 2027-01-02

### Changed

- Whitespace parity for the remaining rendered slots: `Banner` and `SnackbarMessage` action content now share one predicate, so an empty or whitespace-only action string collapses the action presenter on both twins exactly like `null` (round-29 F29-CMP-01); a whitespace-only `Actionbar.SelectionStringFormat` now takes the plain-count fallback and a whitespace-only `ProgressControl.PercentageStringFormat` takes the documented culture percent pattern, matching what an empty format already did at the same call sites (round-29 F29-CMP-02). The dependency-property metadata inventory now fails closed on an unpinned bare identifier in the ambiguous two-argument slot (a renamed coerce helper included) and on metadata constructions hoisted outside a registration block (round-29 F29-CMP-03). Design-token absolute values are now pinned in tests — the full FontSize/FontWeight/FontFamily tables, the Spacing/ControlHeight/Icon.Size scales with their Margin mirror, the micro geometry tokens (icon stroke weights, disabled opacity, border and focus-ring thickness), the singleton sizes (tooltip widths, window header, menu popup minimum), and the Freeze/RenderingBias flags on the easing and shadow singletons — so a one-line retune fails a test instead of drifting silently (round-29 F29-DSGN-01, F29-DSGN-02, F29-DSGN-03, F29-DSGN-04, F29-DSGN-05).
- Gates: net10 tests 852, LogicTests 105, classifier suite 137, verifier suite 54, harvest tool tests 36, workflow bindings 14 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.5% recording from run 53261829918 at `020fb60` (slice 29-C commits `b88f090`, `020fb60`, `1326038`; runs 53260543203 and 53261829918 failed on the totals/PERF-counts harvest they made necessary, run 53262850560 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.20` points at `b33edfc`, the post-bump card harvest commit on top of Release `9fc6190` and slice `b88f090` (card goldens and docs/3.png harvested from run 53263993367 at the bump commit, per the bump-first ordering; see AUDIT round29 section 5, 29-C entry); it was not moved after publication.

## [2.3.19] — 2027-01-02

### Changed

- Sample, documentation and accessibility truth pass: the clash-rules preview now shows the full live subtitle and the footer now reads "Demo only — changes are not saved and apply to no run" (it previously claimed the opposite), the clash-search preview banner and footer match the live window word for word, and both screenshots were re-rendered (round-29 F29-UXW-01, F29-UXW-02); the check/radio whitespace mechanism is now documented as what it is — the assist changed callback stores null, templates bind directly — with the bound path pinned alongside PasswordBox/ComboBox whitespace facts, and the accessibility ear pass names the demo helper fields it uses (round-29 F29-A11Y-01, F29-A11Y-02, F29-A11Y-03); the living-doc spelling gate covers the honour/neighbour/artefact/acknowledgement families and prefixed derivatives, with the five existing sites corrected to en-US (round-29 F29-I18N-01); the living set derivation is now recursive over the docs and .github trees, hyphenated root README topic docs join it, and any unclassified markdown file fails the release check until classified deliberately (round-29 F29-I18N-02); the upstream divergence recount is re-anchored at the v2.3.18 tag tree and the ship-log recount duty is now written into the release checklist (round-29 F29-UP-01); the release runbook step cross-references are unswapped (round-29 F29-PM-05) and the semver contract now scopes the error-obsolete flip to already-obsolete members and de novo additions alike (round-29 F29-CON-04).
- Gates: net10 tests 851, LogicTests 105, classifier suite 137, verifier suite 54, harvest tool tests 36, workflow bindings 14 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.6% recording from run 53253945954 at `196de02` (slice 29-B commits `ffc3668`, `b3a7d6f`, `196de02`, `ab00cbb`; runs 53251638650 and 53252794819 failed on the components-index regeneration and the Expander golden / PERF currency they made necessary, run 53253945954 recorded PERF, run 53254918385 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.19` points at `b2522ea`, the post-bump card harvest commit on top of Release `cc13737` and slice `ffc3668` (card goldens and docs/3.png harvested from run 53255938846 at the bump commit, per the bump-first ordering; see AUDIT round29 section 5, 29-B entry); it was not moved after publication.

## [2.3.18] — 2027-01-02

### Changed

- Release trains no longer lose their tag run to a timeout-shaped parse cancellation: the release classifier suite now runs in its own job with a 30-minute budget beside the 15-minute workflow-parse job, a manual Publish dispatch waits for an active CI tag train instead of racing it, and the remaining git/gh network calls in the publish paths carry explicit timeouts (round-29 F29-OPS-01, F29-OPS-02, F29-OPS-04); the workflow concurrency groups and the parse/classifier topology are now pinned in the bindings suite (round-29 F29-OPS-03).
- Gates: net10 tests 851, LogicTests 105, classifier suite 137, verifier suite 54, harvest tool tests 36, workflow bindings 14 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.5% recording from run 53241648818 at `82233fd` (slice 29-A commit `f5c547b`; slice CI run 53246055814 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.18` points at `a770594`, the post-bump card harvest commit on top of Release `3cc1415` and slice `f5c547b` (card goldens and docs/3.png harvested from run 53246919181 at the bump commit, per the bump-first ordering; see AUDIT round29 section 5, 29-A entry); it was not moved after publication.

## [2.3.17] — 2027-01-02

### Changed

- Upstream divergence counts are re-anchored at the v2.3.16 tag (994 commits ahead of the db199fa baseline) with the routine ship-log re-anchor convention and the fetch URL pinned in the sync procedure; the release runbook expiry step now lists all seven files the gate flags and its narrative drift (flaky renewal train, trigger order, decision tense) is corrected; the manual accessibility checklist is renumbered 1-15 with no duplicate item and its helper-text ear item now names runnable demo fields for the element and whitespace sub-cases, which the Input demo now carries; and the sample search window and its previews and screenshots now carry functional titles and live rows (Category/Level/Element, demo-default labels and captions, live Export wording) pinned by truthfulness tests (round-28 F28-UP-01, F28-UP-02, F28-DOCS-01, F28-PM-06, F28-A11Y-01, F28-A11Y-03, F28-UXW-01, F28-UXW-02, F28-UXW-03).
- Gates: net10 tests 851, LogicTests 105, classifier suite 137, verifier suite 54, harvest tool tests 36, workflow bindings 12 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.6% recording from run 53234191106 at `3c885ce` (slice 28-H PERF CI run 53234863024 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.17` points at `6d6708b`, the post-bump card harvest commit on top of Release `f58bd0c` and slice `299603f` (card goldens and docs/3.png harvested from run 53235635990 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-H entry); it was not moved after publication. The push tag run was cancelled infra-side before publishing and the release completed on a workflow_dispatch tag run at the same tag.

## [2.3.16] — 2027-01-02

### Changed

- The release verifier now opens the Templates package and the symbol package and pins their zip shape at library strength (unique entries, a root .nuspec, real content files), and the SBOM envelope is pinned end to end (third-party SHA-256 hashes, exact font versions with their escaped purls, the metadata tools entry and timestamp shape, the Templates description, and file-component bom-refs), so a directory-only or nuspec-less Templates zip, an empty or non-zip symbol package, and an attenuated SBOM envelope are stopped before publish instead of verifying clean (round-28 F28-CON-02, F28-CON-03, F28-CON-04); the CI exact-set steps count directories like the verifier inventory, same-tag CI trains serialize across events, and the manual publish liveness downloads carry connect and read timeouts like the tag path (round-28 F28-CON-05, F28-OPS-02, F28-OPS-03).
- Gates: net10 tests 851, LogicTests 103, classifier suite 137, verifier suite 54, harvest tool tests 36, workflow bindings 12 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.6% recording from run 53218691259 at `9595f1c` (slice 28-G commit `ae72cf7`; slice CI run 53226480587 FULL, recording unchanged).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.16` points at `388ce19`, the post-bump card harvest commit on top of Release `c9ae8a0` and slice `ae72cf7` (card goldens and docs/3.png harvested from run 53227650492 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-G entry); it was not moved after publication.

## [2.3.15] — 2027-01-02

### Changed

- Living documentation enrollment is now glob-derived (root markdown minus the changelog and the localized README satellites, plus the .github, templates and samples trees), so a new English consumer doc joins the spelling and license gates automatically instead of escaping them until someone hand-lists it (round-28 F28-I18N-03); the English README headline counts are pinned as literals in the bump gate and the WPF twin with the CI badge pinned exactly-once per README (round-28 F28-QA-05); the UK-spelling stems widen to the labell family and neighbouring -is-/-ence stems with the living docs themselves corrected to en-US (round-28 F28-I18N-01); the golden drift ledger expiry is mechanical now and fires at its stated version (round-28 F28-QA-02); the workflow-bindings suite parses and compares the SBOM twin values (cultures, asset templates, Nice versions, third-party identity and the file bom-ref form), and the analyzer-pin record must carry phrase, source and version on one line (round-28 F28-CON-08, F28-CON-09).
- Gates: net10 tests 851, LogicTests 103, classifier suite 137, verifier suite 40, harvest tool tests 36, workflow bindings 12 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.6% recording from run 53218691259 at `9595f1c` (slice 28-F commit `9595f1c`; slice PERF CI run 53219704842 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.15` points at `2286435`, the post-bump card harvest commit on top of Release `7c4cfea` and slice `9595f1c` (card goldens and docs/3.png harvested from run 53220839815 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-F entry); it was not moved after publication. The push tag run was cancelled infra-side before publishing and the release completed on a workflow_dispatch tag run at the same tag.

## [2.3.14] — 2027-01-01

### Changed

- Test-side pins now cover the tooltip timing tokens against the public ApplyDefaultServiceTimings defaults (150/100/12000 ms in both sources), the five easing tokens by element type and EasingMode, and the radius caps 8/10/12 at a base where the caps actually bind, so a token retune in the library themes is a deliberate test update rather than a silent drift (round-28 F28-DSGN-01..03); the coerce-callback inventory now classifies the coerce argument slot fail-closed for registrations and metadata overrides alike (round-28 F28-CMP-04); the STA census counts whitespace-tolerant call forms recursively and the pump budgets are watchdog-owned, and the snapshot-only triage is pinned by explicit category lists (round-28 F28-QA-04, F28-QA-06).
- Gates: net10 tests 851, LogicTests 103, classifier suite 137, verifier suite 40, harvest tool tests 36, workflow bindings 12 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.5% recording from run 53211688621 at `a55b370` (slice 28-E commit `a55b370`; slice PERF CI run 53212433301 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.14` points at `7a20f53`, the post-bump card harvest commit on top of Release `ece2a2b` and slice `a55b370` (card goldens and docs/3.png harvested from run 53213624996 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-E entry); it was not moved after publication.

## [2.3.13] — 2027-01-01

### Changed

- Release tooling now has explicit phase contracts (the living-doc gate is its own phase, the migration bullet reaches the snapshot phase through a visible context object, and the stamp and breaking helpers return their problem lists) and the snapshot classifier reads obsolete and segment payloads in one parse pass, so a snapshot line-shape change lands in exactly one place (round-28 F28-ARCH-01, F28-ARCH-03); navigation initialization now runs one shared internal sequence for the side navigation and the rail, with the public surface unchanged (round-28 F28-ARCH-06); the classifier itself moved to tools/snapshot_diff.py behind the existing re-export surface (round-28 F28-ARCH-07).
- Gates: net10 tests 851, LogicTests 103, classifier suite 137, verifier suite 40, harvest tool tests 36, workflow bindings 12 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.6% recording from run 53204943289 at `bb99398` (slice 28-D commit `bb99398`; slice PERF CI run 53205819680 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.13` points at `7e554d9`, the post-bump card harvest commit on top of Release `aff307a` and slice `bb99398` (card goldens and docs/3.png harvested from run 53207068998 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-D entry); it was not moved after publication.

## [2.3.12] — 2027-01-01

### Changed

- Performance records now read every budget, tree shape and sentence shape from one shared parser, so the gate and the recorder cannot drift apart on a comment line; the recording probe also mirrors the gate run checks (same run id, same head, green Test jobs) before a single number is rewritten, and the caveat now states the theme-switch five-rep minimum and the report-only triples it previously omitted (round-28 F28-PERF-01, F28-PERF-02, F28-PERF-03, F28-PERF-04, F28-PERF-05, F28-PERF-06, F28-PERF-08, F28-PERF-09, F28-ARCH-02, F28-ARCH-04, F28-ARCH-05).
- Gates: net10 tests 851, LogicTests 103, classifier suite 137, verifier suite 40, harvest tool tests 36, workflow bindings 12 (5 skipped), recorder tests 25, snapshot-only types 146, coverage floor 64.0% against the 67.6% recording from run 53197025187 at `30424f1` (slice 28-C commit `30424f1`; slice PERF CI run 53198263387 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.12` points at `218901a`, the post-bump card harvest commit on top of Release `73e56d7` and slice `30424f1` (card goldens and docs/3.png harvested from run 53199218054 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-C entry); it was not moved after publication.

## [2.3.11] — 2027-01-01

### Changed

- Release gates now hold their own evidence to the same standard as the code they guard: a member or type turned into a compile error in one step classifies as breaking exactly like the two-step path, golden refresh duty follows announcement wording changes at the same version, flaky-renewal citations bind per group with the run recorded in the train section, and harvest runs check everything before rewriting any pin (round-28 F28-CON-01, F28-CON-06, F28-CON-07, F28-QA-01, F28-QA-03, F28-PM-01, F28-PM-02, F28-PM-03, F28-PM-05).
- Gates: net10 tests 851, LogicTests 103, classifier suite 132, verifier suite 40, harvest tool tests 36, workflow bindings 12 (5 skipped), recorder tests 21, snapshot-only types 146, coverage floor 64.0% against the 67.5% recording from run 53184996228 at `a654262` (slice 28-B commit `bbea5e1`; slice CI run 53190678883 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.11` points at `1a3308f`, the post-bump card harvest commit on top of Release `e637527` and slice `bbea5e1` (card goldens and docs/3.png harvested from run 53191670827 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-B entry); it was not moved after publication.

## [2.3.10] — 2027-01-01

### Changed

- Whitespace-only text now collapses everywhere a slot decides visibility: window/dialog/snackbar text slots, the error-dialog title fallback, description and counter presenters, and check/radio helper descriptions all treat a blank string exactly like empty text, so echoed blank input no longer renders empty rows, badges, or a blank title bar (round-28 F28-CMP-01, F28-CMP-02, F28-CMP-03, F28-A11Y-02).
- Gates: net10 tests 851, LogicTests 103, classifier suite 121, verifier suite 40, harvest tool tests 31, workflow bindings 12 (5 skipped), recorder tests 16, snapshot-only types 146, coverage floor 64.0% against the 67.5% recording from run 53184996228 at `a654262` (slice 28-A chain: slice 77ca0b0, census/snapshot fix 82c59e5, doc-list fix 65ce1c6, names harvest 795ed44, callback normalization a654262, PERF 757dec8; slice CI run 53185778923 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.10` points at `4b1d018`, the post-bump card harvest commit on top of Release `e6ce17e` and slice `77ca0b0` (card goldens and docs/3.png harvested from run 53186628162 at the bump commit, per the bump-first ordering; see AUDIT round28 section 5, 28-A entry); it was not moved after publication.

## [2.3.9] — 2027-01-01

### Changed

- The release gate now runs on one ordered phase table with a uniform (problems, notes) contract and a single printer, with the flaky-expiry gate extracted; every problem string and print order is unchanged, so a maintainer gets the same --check output from a smaller composition (round-27 F27-ARCH-01).
- The PERF budget checks split into return-list sub-phases (ms, allocation, window, fresh) with the cell/list parsers lifted to module level; the gate output is byte-identical while a PERF prose fix and a fresh-budget fix no longer share one 135-line body (round-27 F27-ARCH-02).
- The public-API snapshot classifier decomposes into obsolete-transition, member-removal, member-addition and header-diff helpers over one shared segment-change loop; classifications are unchanged, and a future payload rule lands in one shared place instead of two copies (round-27 F27-ARCH-03).
- The PERF recorder renders through separate rows/allocations/counts helpers with the consecutive watch state computed during measurement checks, and the two release tools (asset verifier and CI harvest) share one anchored budget-constant parser behind thin mains; recorded tables and harvest reports are unchanged (round-27 F27-ARCH-04, F27-ARCH-07).
- SideNavigation and NavigationRail share one InitItems prune/preset sequence through internal helpers over private state; selection adoption and synthesized names behave exactly as before, with no public or protected API change (round-27 F27-ARCH-05).
- The Crystal.Motion token durations (80/100/200/250/800/2000 ms) and the full BaseRadius scale table including caps, rings and the fixed PopupBox 24 are now pinned by tests, with the default base 6 asserted; retuning a token or scale step fails a test instead of drifting silently (round-27 F27-DSGN-01, F27-DSGN-02).
- The docs index tooling list names every tools/ helper and a test pins the inventory, so a new tool cannot land unindexed; the publish workflow also states its never-cancel concurrency explicitly (round-27 F27-DOCS-03, F27-OPS-03).
- The upstream sync procedure pins the widened fetch refspec with --replace-all (idempotent on multi-valued remotes), defines the recount anchor as the tag/parent tree, and the release/upstream narratives use past tense where the trains have shipped (round-27 F27-UP-01, F27-UP-02, F27-PM-06).
- Gates: net10 tests 850, LogicTests 103, classifier suite 121, verifier suite 40, harvest tool tests 31, workflow bindings 12 (5 skipped), recorder tests 16, coverage floor 64.0% against the 67.3% recording from run 53169723229 at `aa1eb63` (slice 27-G chain: slice c7127b6, snapshot harvest 7f7603f, internal-helper fix aa1eb63, PERF 0bca839; slice CI run 53170340723 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.9` points at `9d31cc5`, the post-bump card harvest commit on top of Release `5e04701` and slice `c7127b6` (card goldens and docs/3.png harvested from run 53171171387 at the bump commit, per the bump-first ordering; see AUDIT round27 section 5, 27-G entry); it was not moved after publication.

## [2.3.8] — 2027-01-01

### Changed

- The living-document gate set is complete and pinned: CODE_OF_CONDUCT.md, the pull-request template and the sample README join the spelling and licence scans, the set is read once for all three scans, a missing living file now fails the check instead of dropping out silently, and the exact membership is pinned by test (round-27 F27-ARCH-06, F27-I18N-02, F27-QA-04).
- One plural-leg phrase tuple now scans the whole living set, PERF.md, EXECUTED-COVERAGE.md and RELEASE.md included; their narrower dedicated bans are retired into the unified scan, with RELEASE keeping its legacy tokens as additions (round-27 F27-DOCS-02, F27-QA-04).
- The British-spelling stems widen to the full word families (colouring/coloured, licenced/licencing now gate beside organising/localising), while the en-US color/license forms stay clean (round-27 F27-I18N-01).
- The English README headline is now an absolute anchor: a zero headline token count in README.md fails the check instead of moving every satellite to zero, and the generated nuget README headline segment is mutant-pinned beside the German one (round-27 F27-QA-05).
- Governance records require uniqueness and substance: exactly one pause-decision and one trigger-review line per train (the duplicate 2.3.0 pause line is removed), the shipped 2.3.0 trigger line now carries train-specific evidence, and the retargetable trigger sentence skeleton no longer satisfies any later train (round-27 F27-PM-01, F27-PM-02).
- The PATCH justification citation must be restorative in form in the same bullet; a bare documented-behavior mention about anything else no longer satisfies the duty (round-27 F27-PM-03).
- Flaky-renewal citations are per-group and due whenever an until-version changes against the previous tag, on any train kind: one citing line per (until, group) must carry the until string, a run id, renewal wording and the group name or its row count (round-27 F27-PM-07, F27-CON-06, F27-QA-03).
- The release checklist now has a support-window expiry step ahead of the 2027-03-29 close, naming the gate-flagged files and requiring the post-window statement as a dated owner-decision line; the replacement wording itself stays the account owner decision (round-27 F27-PM-04).
- Harvest and PERF re-record run probing is fail-closed on the residual paths: a download without a resolvable HEAD SHA stops with an error, a missing gh binary prints guidance instead of a traceback, the PERF hint prints only for a probe-verified run, and the recorder probes that its run is a CI run at HEAD before writing anything (round-27 F27-OPS-01).
- The workflow-bindings suite now says so when its pwsh replay legs did not run locally, and CRYSTAL_REQUIRE_PWSH=1 turns that skip into a failure for operators who want the local run to mean verified (round-27 F27-OPS-02).
- Gates: net10 tests 850, LogicTests 103, classifier suite 121, verifier suite 40, harvest tool tests 31, workflow bindings 12 (5 skipped), recorder tests 16, coverage floor 64.0% against the 67.4% recording from run 53151673708 at `a35484b` (tools/docs-only slice, no PERF inputs moved; slice 27-F CI run 53162912107 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.8` points at `ea7712f`, the post-bump card harvest commit on top of Release `424f023` and slice `d7892cc` (card goldens and docs/3.png harvested from run 53163695362 at the bump commit, per the bump-first ordering; see AUDIT round27 section 5, 27-F entry); it was not moved after publication.

## [2.3.7] — 2027-01-01

### Changed

- The card-golden release gate now checks harvest order, not just changed paths: each card baseline and docs/3.png must have been last refreshed at or after the announcement change it renders, so a pre-bump harvest - which displays the previous version text in every README screenshot - fails the release check instead of passing it (round-27 F27-UXW-01, F27-CON-07).
- The release runbook now prescribes the bump-first ordering the gate enforces: bump the announcements, push, harvest the card goldens from the Windows leg run at the bump commit, then tag the harvest commit (round-27 F27-UXW-01).
- Gates: net10 tests 850, LogicTests 103, classifier suite 115, verifier suite 40, harvest tool tests 27, workflow bindings 12 (5 skipped), recorder tests 16, coverage floor 64.0% against the 67.4% recording from run 53151673708 at `a35484b` (tools/docs-only slice, no PERF inputs moved; slice 27-E CI run 53158757203 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.7` points at `035efed`, the post-bump card harvest commit on top of Release `538bca2` and slice `02b86b1` (card goldens and docs/3.png harvested from run 53159363082 at the bump commit, per the new bump-first ordering; see AUDIT round27 section 5, 27-E entry); it was not moved after publication.

## [2.3.6] — 2027-01-01

### Changed

- The publish verifier now accepts the SBOM the release pipeline actually generates: the Nice3point identity pin uses the proper-case package names ci emits (only the purl is lower-cased), so a genuine ci SBOM passes the offline gate instead of failing it for the wrong reason (round-27 F27-CON-01).
- Package-content pins now cover the edges: the Templates package must carry a content/ entry (a single stray file no longer satisfies the content-only shape), and the library package must carry its nuspec and must not carry duplicate zip entries (round-27 F27-CON-02).
- The artifacts inventory now counts directories as well as files, so a stray directory sitting beside the four release assets fails verification instead of riding past it (round-27 F27-CON-03).
- SBOM third-party nodes now pin their full identity (library type, proper name, pkg:generic purl shape, version and supplier), and the document envelope pins the root publisher and the top-level document version, beside the licence and copyright pins (round-27 F27-CON-04).
- The analyzer-pin changelog record now binds the version value to the record line itself: a pin mentioned only in an unrelated bullet no longer satisfies the release gate (round-27 F27-CON-05).
- Gates: net10 tests 850, LogicTests 103, classifier suite 113, verifier suite 40, harvest tool tests 27, workflow bindings 12 (5 skipped), recorder tests 16, coverage floor 64.0% against the 67.4% recording from run 53151673708 at `a35484b` (tools-only slice, no PERF inputs moved; slice 27-D CI run 53155962837 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.6` points at `5b346bf`, the Release commit on top of slice `2f8f8d0` (card goldens harvested from run 53155962837 ride the Release commit; see AUDIT round27 section 5, 27-D entry); it was not moved after publication.

## [2.3.5] — 2027-01-01

### Changed

- The shared half-radius converter now collapses a non-finite offset (a NaN or Infinity double, or a parsed "NaN"/"Infinity" string parameter) to the neutral 0, matching its popup-shadow sibling; finite offsets are unchanged (round-27 F27-CMP-01).
- `Divider.Inset` now fails at the setter for non-finite components, with the same finite-components rule (negatives still allowed) the panel twin has carried since round 26, so the wrapper getter can no longer disagree with the rendered inset (round-27 F27-CMP-02).
- Helper-text whitespace now means "no helper text" on every input path: a whitespace-only string yields no screen-reader description on TextBox, PasswordBox and ComboBox, and the visual helper row collapses the same way, matching the CheckBox/RadioButton string assists (round-27 F27-CMP-03).
- The dependency-property metadata inventory now also pins every coerce callback (19 registration sites, including the PopupBox tooltip override), so removing or retargeting one fails the metadata test instead of passing silently (round-27 F27-CMP-04).
- Accessibility docs and pins: the focus-draw table now credits ComboBoxItem with both its highlight and its FocusVisual adorner, realized HelpText pins cover PasswordBox and ComboBox beside TextBox, and the screen-reader section plus the manual-pass checklist document the helper-text description (round-27 F27-A11Y-01, F27-A11Y-02, F27-A11Y-03).
- Gates: net10 tests 850, LogicTests 103, classifier suite 113, verifier suite 33, harvest tool tests 27, workflow bindings 12 (5 skipped), recorder tests 16, coverage floor 64.0% against the 67.4% recording from run 53151673708 at `a35484b` (slice 27-C CI chain 53150581503 -> 53151193089 -> 53151673708 -> 53152143245 -> 53152673166 FULL, PERF re-recorded at this train).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.5` points at `d64364a`, the Release commit on top of slice `abc7fbb`, fixes `0aa6495`/`a35484b`/`6a26856`, harvest `d5500e4` and PERF commit `f0590d8` (card goldens harvested from run 53152673166 ride the Release commit; see AUDIT round27 section 5, 27-C entry); it was not moved after publication.

## [2.3.4] — 2027-01-01

### Changed

- The PERF coverage recording sentence is now anchored in one coverage-plus-branch shape shared byte-for-byte by the recorder and the release gate, and the historical 1.10.0 quote reads its true 58.0 % again instead of the current recording (round-27 F27-PERF-01, F27-DOCS-01).
- PERF recorder characterization tests now cover the render, coverage-collection and scenario-pick paths and run in CI beside the other Python suites, and negative end-to-end mutants prove the fresh-budget quotes, fresh medians, watch token, pumped table pair and Dark/HighContrast recordings each redden the release gate when they drift (round-27 F27-PERF-02, F27-PERF-03).
- Fresh-budget quotes are anchored to the opening caveat and the Budgets bullet, the watch escalation suffix is cross-checked against the previous recording, source-derivable assembly-size figures are gate-checked against the icon and font files and the snapshot-cache constant, and the warm-process caveat now separates report-only singles from single-shot asserted rows (round-27 F27-PERF-04, F27-PERF-05, F27-PERF-06, F27-PERF-07).
- Gates: net10 tests 846, LogicTests 103, classifier suite 113, verifier suite 33, harvest tool tests 27, workflow bindings 12 (5 skipped), recorder tests 16, coverage floor 64.0% against the 67.3% recording from run 53147242334 at `3a83ad5` (slice 27-B CI chain 53147242334 -> 53147701973 FULL, PERF re-recorded at this train, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.4` points at `8f1a4d7`, the Release commit on top of slice `3a83ad5` and PERF commit `10f4b34` (card goldens harvested from run 53147701973 ride the Release commit; see AUDIT round27 section 5, 27-B entry); it was not moved after publication.

## [2.3.3] — 2027-01-01

### Changed

- Demo pages now label the framework as WPF (.NET 10) in the default-selected Input combo item and on the Tag page, matching the single target framework, with a logic pin keeping stale ".NET 8" and net8.0 labels out of the demo views (round-27 F27-UXW-02).
- Golden drifts that a harvest deliberately leaves uncopied are now recorded in a drift ledger in the coverage inventory with disposition and expiry version, and the harvest tooling fails closed on an unparseable parity set, duplicate or counter-inconsistent TRX rows, and projected per-folder golden counts that drift from the pinned inventory before any byte is written; a selective mode copies named pockets and reports differing skipped actuals (round-27 F27-QA-01, F27-QA-06).
- Dispatcher settle pumps now run under a wall-clock budget, the visual-test inventories pin their file and RunVisual censuses exactly with a ratchet ceiling on unbounded STA calls, and the startup-performance probes run under the timed visual entry point (round-27 F27-QA-07).
- The release checker end-to-end fixture now derives its simulated next-MINOR train from the tree version and always runs the real bump, so the simulation stays valid at a real 2.4.0 tree, and negative end-to-end cases prove the card-golden gate reddens on stale card goldens or a stale docs/3.png (round-27 F27-QA-02).
- Gates: net10 tests 846, LogicTests 103, classifier suite 108, verifier suite 33, harvest tool tests 27, workflow bindings 12 (5 skipped), recorder tests 11, coverage floor 64.0% against the 67.3% recording from run 53144307408 at `aede551` (slice 27-A CI chain 53142374310 -> 53142843400 -> 53143427333 -> 53143883222 -> 53144307408 -> 53144726922 FULL, PERF re-recorded at this train, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.3` points at `3751c95`, the Release commit on top of slice `19a39f0`, harvests `2018940` and `aede551`, fixes `06f5808` and `64334fd`, and PERF commit `4839653` (see AUDIT round27 section 5, 27-A entry); it was not moved after publication.

## [2.3.2] — 2027-01-01

### Changed

- Living documentation now passes one derived en-US gate set: British spellings, the licence noun and retired plural-leg phrasing are scanned across the whole living doc set instead of hand-picked files, and the final-1.x support promise scan derives from the same set (round-26 F26-DOCS-02, F26-DOCS-04, F26-DOCS-05, F26-I18N-02).
- Every README headline now pins its target tokens in the headline segment itself (the generated nuget README included), so a satellite cannot move its Revit 2025.5 mention into body text and still pass (round-26 F26-I18N-01).
- The localization guide now names the error dialog's localized inner-exception separator lines and draws the boundary against the unlocalized exception detail inside them (round-26 F26-I18N-03).
- The roadmap known-issues list no longer claims cold process starts are unmeasured; it now matches the fresh-process smoke budgets recorded in PERF (round-26 F26-DOCS-01).
- The upstream policy recount is refreshed at the current tree, and the revival procedure now pins the fetch refspec in config, names the Get-literal bijection guard, and recounts against the new baseline when the tag moves (round-26 F26-UP-01, F26-UP-02, F26-UP-03, F26-UP-04, F26-DOCS-03).
- Gates: net10 tests 846, LogicTests 102, classifier suite 106, verifier suite 33, harvest tool tests 21, workflow bindings 12 (5 skipped), recorder tests 11, coverage floor 64.0% against the 67.3% recording from run 53121405235 at `ec0a355` (slice 26-G CI chain 53121405235 -> 53121854139 -> 53122408213 FULL, PERF re-recorded at this train, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.2` points at `de391da`, the Release commit on top of slice `ec0a355`, PERF commit `684f1e4` and harvest `666bf4c` (see AUDIT round26 section 5, 26-G entry); it was not moved after publication.

## [2.3.1] — 2027-01-01

### Changed

- The demo Card page and the README Card screenshot now show the current version and the net10.0 badge, and the release check now fails a train that changes the demo announcement strings without refreshing the card goldens and docs/3.png in the same commit (round-26 F26-UXW-01, F26-UXW-04).
- All eleven localized READMEs now describe the demo theme switching truthfully: Light and Dark switch live in the demo window, and the High Contrast scheme is rendered by the golden tests (round-26 F26-UXW-02).
- The sample detail preview subtitle now matches the live ClashDetailWindow text for clash C-012 instead of invented intersection coordinates (round-26 F26-UXW-03).
- Gates: net10 tests 846, LogicTests 102, classifier suite 104, verifier suite 33, harvest tool tests 21, workflow bindings 12 (5 skipped), recorder tests 11, coverage floor 64.0% against the 67.3% recording from run 53117629901 at `fe637e2` (slice 26-F CI chain 53116990126 -> 53117629901 -> 53118214604 FULL, PERF re-recorded at this train, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.1` points at `aad6f3c`, the Release commit `39f753c` plus the classifier-fixture golden-refresh simulation fix on top of slice `34c229c`, harvest `fe637e2` and PERF commit `74f5403` (see AUDIT round26 section 5, 26-F entry); it was not moved after publication.

## [2.3.0] — 2027-01-01

### Changed

- Input helper text is now announced by screen readers when the field gains focus: string HelperText on TextBox, PasswordBox and ComboBox propagates to AutomationProperties.HelpText, matching CheckBox and RadioButton, while element helper content stays visual-only (round-26 F26-A11Y-02).
- Popup shadow offsets collapse non-finite converter parameters and margin components to zero instead of propagating NaN or Infinity into popup placement (round-26 F26-CMP-01).
- Dialog copy-to-clipboard now uses the single library clipboard policy with busy-failure tracing, and DividerPanel.Inset rejects non-finite components at set time while still allowing negatives (round-26 F26-CMP-02, F26-CMP-03).
- Flaky zero-hit coverage exemptions renewed to 2.4.0: the 23 dispatcher-timer-dependent classes still flip between zero-hit and covered across runs (CrystalWindow/ModalScope was zero-hit in run 53059761912 and covered in run 53113038450); the stale FiniteDoubleParsing zero-hit row was removed as that class is now covered (round-26 F26-PM-01).
- Census and focus documentation brought back to one truth: the motion-literal census comments describe the single Task.Delay clipboard site and the token-driven Expander motion, and the focus-draw table lists the ListBox container and GridViewColumnHeader focus mechanisms (round-26 F26-DSGN-01, F26-DSGN-02, F26-A11Y-01).
- Gates: net10 tests 846, LogicTests 100, classifier suite 101, verifier suite 33, harvest tool tests 21, workflow bindings 12 (5 skipped), recorder tests 11, coverage floor 64.0% against the 67.3% recording from run 53113527456 at `f9c5b9e` (slice 26-E CI chain 53063474637 -> 53113038450 -> 53113527456, PERF re-recorded at this train, watch clear). Snapshot-only types now 149.
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.3.0` points at `987e3c7`, the Release commit `6946340` plus the classifier-fixture idempotence fix on top of slice `e01c77c` and its PERF commit `0c2a519` (see AUDIT round26 section 5, 26-E entry); it was not moved after publication.

## [2.2.31] — 2027-01-01

### Changed

- Release tooling internals are reorganized without behavior change: the version checker now reports every phase through one list-and-emit mechanism, its PERF currency phase is split into diff, CI-range and rep-list segments, and the PERF recorder shares one formatter set across collection, checking and rendering with characterization tests (round-26 F26-ARCH-01, F26-ARCH-02, F26-ARCH-03, F26-ARCH-04, F26-ARCH-05).
- SideNavigation subclasses that hook their containers without calling the base InitItems now get synthesized accessibility names from the hook itself, so label-less items stay named for screen readers without a second manual pass; the rail's redundant manual call is gone (round-26 F26-ARCH-06).
- Project-graph drift is pinned more tightly: the LogicCore link set as a whole (four template helpers plus the one shipped-src converter) and the solution's project membership (on-disk csprojs minus the two deliberate template exclusions) are checked by the Linux logic suite (round-26 F26-ARCH-07).
- Gates: net10 tests 843, LogicTests 100, classifier suite 101, verifier suite 33, harvest tool tests 21, workflow bindings 12 (5 skipped), recorder tests 11, coverage floor 64.0% against the 67.3% recording from run 53059761912 at `1e52fa2` (slice CI 53059761912 executions green, PERF re-record `e43195d`, CI 53060381692 FULL, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.31` points at `2b61832`, the Release commit on top of slice `c3d3a8b` and its PERF commit `e43195d` (see AUDIT round26 section 5, 26-D entry); it was not moved after publication.

## [2.2.30] — 2026-12-31

### Changed

- Performance numbers in the release notes now cross-check against the budgets and rep lists they quote: fresh-process smoke budgets bind both PERF quotes and the recorded medians and ranges, the watch token recomputes from the transcribed reps, pumped table minima and recording-line theme values are verified, and the branch-coverage floor is margin-checked against its transcribed recording (round-26 F26-PERF-01, F26-PERF-02, F26-PERF-03, F26-QA-05).
- Test and harvest tooling is stricter where silent drift was possible: the PERF caveat is now the single canonical statement with report-only singles enumerated, the harvest golden total fails closed on an unparseable pin with parity preflighted before any copy, and the theme-restore census uses the stripped whitespace-tolerant probe (round-26 F26-PERF-04, F26-QA-01, F26-QA-03).
- Gates: net10 tests 842, LogicTests 98, classifier suite 101, verifier suite 33, harvest tool tests 21, workflow bindings 12 (5 skipped), coverage floor 64.0% against the 67.3% recording from run 53054655866 at `1e40341` (slice CI chain 53054655866 -> 53055161090 FULL after the PERF re-record, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.30` points at `58dd2dd`, the Release commit on top of slice `1e40341` and its PERF commit `c0d0bd5` (see AUDIT round26 section 5, 26-C entry); it was not moved after publication.

## [2.2.29] — 2026-12-31

### Changed

- The publish verifier now pins the full package and SBOM identity shape before anything can be pushed: the library main assembly and a non-empty Templates package are required, SBOM format, root, library, Templates and generated-component identities with their licences are pinned, the artifacts directory must contain exactly the four release assets, and the verifier declines optimized-interpreter runs where its checks would compile away (round-26 F26-CON-01, F26-CON-02, F26-CON-03, F26-CON-05).
- Release tooling guards are tighter at the point of use: the analyzer-pin record binds its version with boundary matching and fails closed when the pin cannot be extracted, the snapshot triage list is pinned duplicate-free, and the harvest download verifies a CI run at the expected SHA before fetching so a same-SHA CodeQL run stops with guidance (round-26 F26-CON-04, F26-CON-06, F26-OPS-01).
- Gates: net10 tests 842, LogicTests 98, classifier suite 101, verifier suite 33, harvest tool tests 19, workflow bindings 12 (5 skipped), coverage floor 64.0% against the 67.3% recording from run 53051336665 at `d12a60e` (slice CI chain 53051336665 -> 53051724143 FULL after the PERF re-record, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.29` points at `b232de4`, the Release commit on top of slice `d12a60e` and its PERF commit `5263ad6` (see AUDIT round26 section 5, 26-B entry); it was not moved after publication.

## [2.2.28] — 2026-12-31

### Changed

- Release governance records now need substance before a future MINOR train can ship: every future flaky-exemption cohort needs its observing run id in the reaching train notes, pause, trigger and waiver reasons must clear a minimum length without postponement boilerplate, and the 366-day pause freshness is written into the release checklist and the failure wording (round-26 F26-PM-01, F26-PM-02).
- The version checker wording gates and support window are stricter at the point of use: a PATCH note that describes acceptance tightening must cite the documented behavior it restores in the same bullet, the analyzer record must name the nuget.org flat-container source on its own line, and the final-1.x support-expiry scan now covers ROADMAP, the removals doc and the MIGRATION support-end bullet (round-26 F26-PM-03, F26-DOCS-04).
- Gates: net10 tests 842, LogicTests 98, classifier suite 101, verifier suite 26, harvest tool tests 16, workflow bindings 12 (5 skipped), coverage floor 64.0% against the 67.4% recording from run 53046656012 at `92ced4e` (slice CI 53048839004 FULL, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.28` points at `867e80e`, the Release commit on top of slice `c339d4f` (see AUDIT round26 section 5, 26-A entry); it was not moved after publication.

## [2.2.27] — 2026-12-31

### Changed

- The error dialog now separates inner-exception blocks with a localized separator in all 21 resource files instead of one hardcoded English line, so a copied error report reads in the dialog language; the text is reached through internal accessors, so the public API and snapshot are unchanged (round-25 F25-I18N-03).
- Consumer documentation now matches the shipped behavior in the places maintainers copy from: the PERF fresh-process caveat describes the median-of-three smoke-budgeted probe instead of a single report-only sample, the focus-draw table names Slider, ToggleButton, the ListBox item template and ScrollBar, the Metrics enumeration names the SpinDuration and ShadowAnimationDuration defaults and the ToolTip floor of 60, and the upstream divergence recount is refreshed with a PR-head fetch command and a complete sync guard list (round-25 F25-DOCS-01, F25-DOCS-02, F25-A11Y-01, F25-DSGN-01, F25-UP-01, F25-UP-02).
- Release and publish contracts are tighter and documented at the point of use: the RELEASE publish floor now states the executable >= v2.0.0, the harvest runbook warns that CodeQL runs share the push SHA, the asset verifier pins the Nice3point Revit versions and a content-only Templates package, and the version checker now compares satellite headline token counts, scans the PERF and EXECUTED docs for retired plural-leg wording, widens the UK-spelling stems and living-doc files, and guards the publish floor literal (round-25 F25-CON-01, F25-CON-02, F25-CON-03, F25-I18N-01, F25-I18N-02, F25-OPS-02).
- Gates: net10 tests 842, LogicTests 98, classifier suite 101, verifier suite 26, harvest tool tests 16, workflow bindings 12 (5 skipped), coverage floor 64.0% against the 67.4% recording from run 52999236430 at `8ec3683` (slice CI chain 52998519063 -> 52999236430 -> 52999861392 FULL after the internal-accessor fix, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.27` points at `7316e06`, the Release commit on top of slice `b29545f`, its fix `8ec3683` and PERF commit `c7fbcfe` (see AUDIT round25 section 5, 25-F entry); it was not moved after publication.

## [2.2.26] — 2026-12-31

### Changed

- The version checker internals are decomposed with no behavior change: the MIGRATION walkthrough and dated CHANGELOG section phases are extracted from `check()` behind the same one-mechanism output, `_perf_problems` is split into currency/budget/floor/headroom sub-phases sharing one ordered problem list (waiver notes now return through the phase contract), and `_snapshot_problems` is split into errata-key, deprecated-transition and inventory-lift helpers with its waiver note on the same contract; problem strings, order and exit codes are characterisation-pinned by the unchanged classifier suite (round-25 F25-ARCH-01, F25-ARCH-02, F25-ARCH-03).
- The snapshot-only triage breakdown (14 event-args shapes, 100 other shape-only types, 36 behavioural candidates) is now machine-pinned beside the inventory list itself, including the six pure dialog/window shapes staying outside the behavioural list, so a reclassification cannot drift silently (round-25 F25-ARCH-04).
- The phantom LogicCore link project is documented in CONTRIBUTING: a plain net10.0 library with no sources of its own that links four pure template helpers plus `FiniteDoubleParsing.cs` for Linux coverlet measurement (round-25 F25-ARCH-05).
- The SideNavigation subclass-call wiring is documented at the definition, at the base `InitItems` end, and at the `NavigationRail` call site: an override that skips base must repeat the synthesized-name pass itself, and forgetting it silently leaves label-less items unnamed (round-25 F25-ARCH-06).
- Gates: net10 tests 842, LogicTests 98, classifier suite 100, verifier suite 19, harvest tool tests 16, workflow bindings 12 (5 skipped), coverage floor 64.0% against the 67.3% recording from run 52993695101 at `697091c` (slice CI chain 52993695101 -> 52994334343 FULL, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.26` points at `38e9567`, the Release commit on top of slice `697091c` and its PERF commit (see AUDIT round25 section 5, 25-E entry); it was not moved after publication.

## [2.2.25] — 2026-12-31

### Changed

- The SetTheme watch now has one durable home: `docs/PERF.md` records the documented watch state (clear/raised) in the worst-of-reps segment on every re-record, the pumped threshold derives from the switch budget (135 ms at the 150 ms budget), and two consecutive raised recordings open a budget review; the test constant comment points at that home instead of restating a separate trigger (round-25 F25-PERF-01).
- The PERF currency gate now counts the measurement projects themselves (FreshProbe, LogicTests, LogicCore, plus the LogicTests coverlet settings file) as recording inputs, so a probe-only or Logic-suite-only change can no longer leave the table looking current (round-25 F25-PERF-03).
- The bump gate now parses the numbers inside the PERF recording prose: rep-list lengths with minima and worst-of-reps cross-checked against the lists, the fresh-process medians+ranges shape, and the test-count sentence against the pinned name lists; the recorder asserts the rep count at transcription too (round-25 F25-PERF-04).
- FreshProbe smoke budgets are now named constants in the probe fact (600/1500/2000/4000 ms, about 3x the recorded maxima instead of 8-13x), the PERF recorder reads the same constants for its sanity backstop with a range check added, and the detached 30 s/60 s recorder literals are gone (round-25 F25-PERF-05, F25-QA-06).
- The golden harvest now enforces the pinned golden total (exit 2 when the on-disk count or the copied baselines drift from PinnedCounts) and reports baselines and README parity copies as separate counts instead of one mixed total (round-25 F25-QA-02).
- The visual inventory now pins the RunVisual wrapper body (30 s RunWithTimeout delegation), the bare-Run detector catches a newline before the opening parenthesis with self-checks, and the 21 themed root test files outside the restore scope are pinned as an exact census so the boundary cannot grow silently (round-25 F25-QA-03, F25-QA-04).
- Gates: net10 tests 842, LogicTests 98, classifier suite 100, verifier suite 19, harvest tool tests 16, workflow bindings 12 (5 skipped), coverage floor 64.0% against the 67.3% recording from run 52989059147 at `20c9278` (slice CI chain 52989059147 -> 52989585950 FULL, watch clear).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.25` points at `599b4d3`, the Release commit on top of slice `20c9278` and its PERF commit (see AUDIT round25 section 5, 25-D entry); it was not moved after publication.

## [2.2.24] — 2026-12-31

### Changed

- The demo card golden baselines and the README card screenshot now show the current package version again (the 2.2.23 announcement copy regenerated on the Windows golden leg; the dialoghost and snackbar scenes were checked and their actuals were byte-identical), and the release runbook now requires a golden refresh whenever the demo announcement strings move (round-25 F25-UXW-01).
- The README demo section now describes the live theme switch honestly: Light and Dark switch in the demo window, while High Contrast is rendered by the golden tests (round-25 F25-UXW-02).
- Demo home-page feedback outside a CrystalWindow shell now lands on the triggering button at every call site, and the button original tooltip is restored after the message instead of being overwritten permanently (round-25 F25-UXW-03).
- The demo drawer selection wiring is now also pinned on the plain Linux LogicTests leg (SelectedItem over the filtered catalogue, no SelectedIndex binding), not only in the Windows golden leg (round-25 F25-UXW-04).
- A new catalogue fact pins that every demo page reachable from the shell catalogue has both a view type and a golden scene, so an unreachable page can no longer look covered (round-25 F25-UXW-05).
- Gates: net10 tests 842, LogicTests 98, classifier suite 100, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.3% recording from run 52984513594 at `f5d91b0` (slice CI chain 52983737475 -> 52984513594 -> 52985099059 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.24` points at `a39fa76`, the Release commit on top of slice `3c67184` and its fix/harvest/PERF commits (see AUDIT round25 section 5, 25-C entry); it was not moved after publication.

## [2.2.23] — 2026-12-31

### Changed

- Tree indent, tab spacing, divider gaps and popup placement offsets now fail fast on assignment of NaN or infinite values (sizes also on negatives), so a bad number can no longer flow into measure, render and placement geometry as NaN; documented sentinels stay: `Snackbar.SlideOffset` keeps NaN for the full-edge slide and the popup offsets still accept negative values (round-25 F25-CMP-01).
- Revealing a password no longer steals focus back after the box was unloaded or hidden in the meantime: the queued focus restore now rechecks loaded and visible state at dispatch time (round-25 F25-CMP-02).
- Copy-to-clipboard from the dialog host now retries without blocking the UI thread and tolerates the busy-clipboard `InvalidOperationException` case, matching the dialog copy path; failures are traced instead of surfacing from the click handler (round-25 F25-CMP-03).
- The documented dependency-property validation inventory pinned in tests grew from 84 to 96 sites and now also fails on orphan validation tokens and on lambda expressions in the validation slot, so swapping a method-group check for a lambda can no longer ship invisibly; the Snackbar message-queue validation was renamed into the same IsValid shape (round-25 F25-CMP-04).
- Corner-radius and elevation converters now collapse non-finite parameters to their neutral defaults (offset 2, multiplier 1) instead of propagating NaN into radii and blur (round-25 F25-CMP-05).
- ScrollBar track repeat buttons are pinned non-tabbable in both orientations, twinning the Slider fact (round-25 F25-A11Y-02).
- Gates: net10 tests 841, LogicTests 97, classifier suite 100, verifier suite 19, harvest tool tests 15, snapshot-only types 150 (four types gained name-referenced facts), coverage floor 64.0% against the 67.3% recording from run 52979473001 at `9977216` (slice CI chain 52978866061 -> 52979473001 -> 52980153725 -> 52980817284 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` stays 18.13.4, still the latest published version; no pin change in this train.

- Tag `v2.2.23` points at `d0e5095`, the Release commit on top of slice `040d8bc` and its fix/harvest/PERF commits (see AUDIT round25 section 5, 25-B entry); it was not moved after publication.

## [2.2.22] — 2026-12-31

### Changed

- Flaky exemptions can no longer be renewed silently at a MINOR train: rows renewed to the next MINOR must cite their observing run id in that train's CHANGELOG section (`run <id>` naming the renewed until-version), the CI gates parser now checks the until format as X.Y.Z and warns when an exempt class has recovered coverage, and an e2e fixture copy without the citation fails the release check on exactly that gate (round-25 F25-PM-01 canonical, incl. F25-QA-01).
- The pause-decision gate gained a freshness horizon: a dated github-only/publish decision older than 366 days at bump time is stale and needs a fresh line (the recorded 2026-12-31 github-only decision for 2.3.0 is inside the window) (round-25 F25-PM-02).
- Two phrase gates now bind values instead of sentences: the PATCH citation duty requires the word documented in the same bullet as the trigger wording, and the analyzer-pin record must state the actual `Directory.Build.props` pin when it states a version (classifier suite 98 to 100 cases) (round-25 F25-PM-03 canonical, incl. F25-CON-04).
- The final-1.x support window is now mechanized: after 2027-03-29 the release check fails stale security-fix promises in the living docs, and the support texts state that fixes in the window ride the newest 2.x train only with no separate 1.44.x backport train (round-25 F25-PM-04 docs and date-gate half).
- Gates: net10 tests 832, LogicTests 97, classifier suite 100, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.3% recording (no re-record needed for this tools/docs/CI train; slice CI 52975417426 FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.22` points at `c60e546`, the Release commit on top of slice `6de9104` (see AUDIT round25 section 5, 25-A entry); it was not moved after publication.

## [2.2.21] — 2026-12-31

### Changed

- The release checker's snapshot-classification phase now lives in its own `_snapshot_problems(...)` function (snapshot diff, theme-key diff, breaking-step gate, errata conditions, deprecation naming and the 2.0 removals inventory), with `check()` left as aggregation and printing; the 98-case classifier suite passes unmodified against the extracted phase (round-24 F24-ARCH-01).
- The `EXECUTED-COVERAGE` snapshot-only triage now marks the six pure dialog/window shapes (`DialogClosedEventHandler`, `DialogClosingEventHandler`, `DialogOpenedEventHandler`, `DialogLevelType`, `DialogHostControlOptions`, `CrystalWindowBannerOptions`) as snapshot-only by design instead of behavioural candidates, and records that per-type funnel pointers are added when a type gains logic (triage now 14 event-args + 103 shape-only + 37 behavioural = 154; the pinned 154-name list is untouched) (round-24 F24-ARCH-03).
- Gates: net10 tests 832, LogicTests 97, classifier suite 98, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.3% recording (no re-record needed for this tools/docs train; the slice CI run 52961144769 stayed FULL).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.21` points at `f59659b`, the Release commit on top of slice `dce26ff` (see AUDIT round24 section 5, 24-I entry); it was not moved after publication.

## [2.2.20] — 2026-12-31

### Changed

- The C# motion census now also pins the two semantic clipboard retry intervals, `Task.Delay(20)` in `CrystalDialogBase` and `Thread.Sleep(20)` in `ClipboardCopy` (35 classified entries in total), so a future edit to those intervals fails the census until it is classified as a retry interval (round-24 F24-DSGN-01).
- The `Metrics.xaml` motion-discipline comment now enumerates the two derived pacing constants it previously omitted, the DrawerHost reversal floor `Math.Max(0.25d, remainingRatio)` (x4 inside `FromTicks`) and the ToolTipAssist close-scale `TotalMilliseconds * 0.7`, matching what the census already pinned (round-24 F24-DSGN-02).
- The three stale "mirroring NavigationRail" comments in `SideNavigation` now state the current shape in past tense: the synthesized toggle-name mechanism lives only in the base class since round-23, and `NavigationRail` delegates to it instead of keeping a second copy (round-24 F24-ARCH-04).
- The god-project acceptance in `CONTRIBUTING.md` now lists all five references of `tests/Crystal.UI.Tests`, adding `Crystal.UI.FreshProbe` with the same compile-break trigger and re-review date as the other references (round-24 F24-ARCH-05).
- Gates: net10 tests 832, LogicTests 97, classifier suite 98, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.3% recording (PERF re-recorded from slice CI run 52957570639 at `624fc5f`, counts 832/97).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.20` points at `4f5f940`, the Release commit on top of slice `624fc5f` (plus PERF `e6e8865`; see AUDIT round24 section 5, 24-H entry); it was not moved after publication.

## [2.2.19] — 2026-12-31

### Changed

- The fresh-process perf segment is now the median of 3 cold probe spawns with per-segment ranges transcribed beside it (icons 129.1 ms range 0.30 ms, theme 277.0 ms range 12.0 ms, show 437.4 ms range 32.6 ms, total 913.2 ms range 38.3 ms in this recording), and the probe fact carries loose smoke budgets calibrated at about 8x the recorded maxima instead of the open-ended 120 s bound alone; the recorder also gained a sanity offender orders of magnitude above the recorded distribution (round-24 F24-PERF-02, F24-QA-07).
- Theme-switch tail pressure is now watched instead of eyeballed: the recorder warns (without failing the re-record) when 2 or more of 5 SetTheme reps in a direction exceed the 100 ms sub-budget or a pumped minimum exceeds 135 ms, a matching revisit trigger sits beside the sub-budget constant (recorded minimum over 90 ms in two consecutive recordings re-opens the calibration), and no budget changed on this single recording (round-24 F24-PERF-01, F24-QA-06).
- The perf methodology numbers are now asserted rather than label-carried: the switch fact asserts 5 reps on each of its four rep lists, the recorder asserts the same counts while parsing, the HighContrast allocation row joined the drift list, and the sub-budget anchor narrowed to the exact segment phrase (round-24 F24-PERF-04).
- Sub-millisecond perf summaries (tree cascade, warm icon search, first-ever switch) now print 2 decimal places at the source, so the recorder's 2 dp publication is earned by the measurement instead of formatting 1 dp input (round-24 F24-PERF-03).
- The visual test inventories are pinned: a new LogicTests fact bans unbounded `StaRunner.Run(` in the visual golden files in favor of the 30 s `RunVisual` choke point (15 call sites today, with detector self-checks), and the theme-restore inventory now also enumerates the one pinned non-visual themed file, `StartupPerformanceTests.cs`, with the remaining scope boundary recorded in its docstring (round-24 F24-QA-04, F24-QA-05).
- Gates: net10 tests 832, LogicTests 97, classifier suite 98, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.3% recording (PERF re-recorded from slice CI run 52953637101 at `4822943`, raw coverage 67.28%, counts 832/97).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.19` points at `839a034`, the Release commit on top of slice `4822943` (plus harvest `72ca840` and PERF `e1dd30a`; see AUDIT round24 section 5, 24-G entry); it was not moved after publication.

## [2.2.18] — 2026-12-31

### Changed

- The release checker's pause-decision gate now matches its documented contract: the outcome enum is `publish|github-only` only (a `published` claim belongs to a probed published stamp), trigger-review boilerplate no longer counts as decision content, and a decision dated before the 2026-12-29 resumption instruction does not satisfy the train (round-24 F24-PM-01).
- The PATCH citation duty now also gates the synonym paraphrases raises/refused/validates, with the step-2 prose stating explicitly that the stem list approximates the semantic duty and paraphrases outside the stems still rely on release-thread review (round-24 F24-PM-05).
- The flaky-renewal procedure now names where the observing run id lives: per renewed row group in that train's CHANGELOG bullet, with the allowlist row format staying exactly three fields (round-24 F24-PM-02, incl. F24-QA-01).
- Gates: net10 tests 832, LogicTests 96, classifier suite 98, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.2% recording (no re-record needed for this tools/docs train, the Build currency guard stayed green in slice CI 52950568531).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.18` points at `bd3707f`, the Release commit on top of slice `46d6f7e` (see AUDIT round24 section 5, 24-F entry); it was not moved after publication.

## [2.2.17] — 2026-12-31

### Changed

- Label-less navigation items that stay unrealized across two separate item-set changes now trace the bounded-retry exhaustion warning once per cohort again: the traced flag resets together with the retry counter when a pass completes with no missing toggle, instead of suppressing every later cohort's diagnostic in the same loaded lifetime; naming itself is unchanged (round-24 F24-A11Y-01).
- Gates: net10 tests 832, LogicTests 96, classifier suite 98, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52947349412; PERF CI 52947831975 FULL green).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.17` points at `b408f11`, the Release commit on top of slice `23f0afb` and PERF re-record `a63634c` (see AUDIT round24 section 5, 24-E entry); it was not moved after publication.

## [2.2.16] — 2026-12-31

### Changed

- Length properties that feed layout now reject invalid values at set time, matching the documented behavior of their validated siblings: scroll bar `ThumbMinLength` and both `FieldMinHeight` properties (ComboBox and TextBox) reject negative, NaN and infinite values, and `MaxDropDownWidth` rejects NaN and negative widths while positive infinity remains the documented unbounded sentinel (round-24 F24-CMP-01).
- Validation and empty-state announcement cycles no longer write captured content into unloaded elements: the error announcer bails at cycle entry when its control is not loaded, and the DataGrid and ComboBox empty-text twins gate both the binding refresh and the captured-text restore on `IsLoaded` (round-24 F24-CMP-02, F24-CMP-03).
- Set-time validation coverage is now guard-pinned by a source inventory of every validator registration site (84 sites by balanced-paren scan), so removing or retargeting a validator fails CI instead of shipping invisibly behind the snapshot (round-24 F24-CMP-04).
- Gates: net10 tests 832, LogicTests 96, classifier suite 98, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52943389908 at `474feff`; citation-fix CI 52944644142 FULL green).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.16` points at `d230422`, the Release commit on top of slice `474feff`, harvest `26a58bf`, PERF re-record `c88b90e` and citation fix `399013d` (see AUDIT round24 section 5, 24-D entry); it was not moved after publication.

## [2.2.15] — 2026-12-31

### Changed

- The publish gate now also asserts the total SBOM shape (13 components: 3 files + 4 third-party + library + Templates + 4 Nice3point; exactly the library and Templates dependency entries), so an inserted component or dependency entry fails verification instead of riding through behind the exact subset pins (round-24 F24-CON-02).
- The manual lock-regeneration workflow now installs the global.json-pinned SDK like every other workflow leg, instead of floating the newest 10.0.x band (round-24 F24-OPS-02).
- The golden harvest now fails closed when a README-parity golden was not refreshed by the artifact, prints copied vs baselines-on-disk vs the pinned topology total, and warns when an artifact carries more than one TRX instead of silently taking the first (round-24 F24-QA-03).
- Gates: net10 tests 830, LogicTests 96, classifier suite 98, verifier suite 19, harvest tool tests 15, coverage floor 64.0% against the 67.2% recording (no re-record needed for this tools/CI train, the Build currency guard stayed green in slice CI 52940601090).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.15` points at `6f8ef23`, the Release commit on top of slice `6c2418a` (see AUDIT round24 section 5, 24-C entry); it was not moved after publication.

## [2.2.14] — 2026-12-31

### Changed

- The release checklist harvest prose now describes the single net10 leg without plural-leg residue (sorted net10 name lists, the single coverage file at the artifact root) and names the `--copy-goldens` harvest step; the checker now fails on the residue phrases themselves (`per-TFM`, `duplicates must agree`, `coverage-<leg>`, `each leg`) instead of letting them drift back (round-24 F24-DOCS-01, incl. F24-QA-02 and F24-PM-04).
- The name-referenced coverage triage arithmetic is corrected to sum to the pinned inventory (14 event-args + 97 other + 43 behavioral = 154), and the living-docs UK-spelling gate now also covers `templates/README.md` (round-24 F24-CON-01, incl. F24-ARCH-02 and F24-DOCS-02; F24-DOCS-03).
- Maintainer-facing tails are aligned: the manual-publish example tag sits at the current release above the >=2.0.0 floor, Dependabot covers the FreshProbe project directory, the upstream divergence recount is refreshed at its new anchor with aligned check dates, the README headline tokens (`net10.0-windows`, `2025.5`) ride the localization equality pin, and a trailing net8-only clause left by the plain-net10 sweep is dropped (round-24 F24-OPS-01, F24-OPS-03, F24-UP-01 incl. F24-PM-03, F24-I18N-01, F24-CON-03).
- Gates: net10 tests 830, LogicTests 96, classifier suite 98, verifier suite 17, harvest tool tests 12, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52937083605; PERF CI 52937567917 FULL green).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.14` points at `1d45778`, the Release commit on top of slice `97d17dd` and PERF re-record `754a84f` (see AUDIT round24 section 5, 24-B entry); it was not moved after publication.

## [2.2.13] — 2026-12-31

### Changed

- The demo shell now reliably starts on the restored page: a fresh install and a returning start left on Home show the Home page instead of an empty content host, because construction assigns the selected item directly instead of relying on a no-op index assignment (round-24 F24-UXW-01).
- The demo landing-page Browse action now surfaces its unavailable-drawer message on the triggering element when the host window is not a CrystalWindow shell, instead of staying silent outside the shipped shell (round-24 F24-UXW-02).
- The demo drawer filter guard now also pins the ListView wiring at the XAML source (filtered collection plus SelectedItem only), so a SelectedIndex binding cannot creep back onto the filtered view behind the view-model fact (round-24 F24-UXW-03).
- Gates: net10 tests 830, LogicTests 96, classifier suite 98, verifier suite 17, harvest tool tests 12, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52933543339; PERF CI 52934252756 FULL green).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.13` points at `477d98a`, the Release commit on top of slice `f614d34` and PERF re-record `277785c` (see AUDIT round24 section 5, 24-A entry); it was not moved after publication.

## [2.2.12] — 2026-12-30

### Changed

- The release checker now runs its forgiven-gate stamp and PERF verification phases as extracted helpers behind the unchanged classifier suite, so future release policy is reviewed against a characterized phase instead of inside one long function (round-23 F23-ARCH-01).
- The deliberate lambda-body snapshot residual now names its revisit trigger at both sites: at the next `global.json` SDK bump it is either spiked as a within-SDK normalized body hash or re-recorded deliberately, instead of riding a routine harvest silently (round-23 F23-ARCH-02).
- The Revit API version for the test host projects is now the one shared `$(RevitApiVersion)` pin in the root `Directory.Build.props`, the Nice3point ref-copy feed layout is parameterized as `$(RevitApiRefTfm)` so a layout rename fails at build time instead of silently, and the single test-project shape is recorded as an explicit acceptance with a review date in CONTRIBUTING.md (round-23 F23-ARCH-04).
- The snapshot-only coverage triage now names per-kind indirect demo and golden funnels for the behavioral types and its prose count matches the list it labels (43 types) (round-23 F23-ARCH-05).
- Gates: net10 tests 830, LogicTests 96, classifier suite 98, verifier suite 17, harvest tool tests 12, coverage floor 64.0% against the 67.3% recording (PERF re-recorded from run 52826999427; PERF CI 52827742843 FULL green).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.12` points at `dc03c30`, the Release commit on top of slice `5eb1309` and PERF re-record `81ebae2` (see AUDIT round23 section 5, 23-I entry); it was not moved after publication.

## [2.2.11] — 2026-12-30

### Changed

- The publish gate now also fails on a library package missing any of the 20 satellite resource assemblies and on an SBOM whose dependency edges were attenuated, and the documented publish floor is honestly >= v2.0.0 instead of the stale >= v1.3.7 promise (round-23 F23-I18N-01, F23-CON-03, F23-OPS-02).
- The tested CI legs (build, Logic, test, smoke) now install the global.json-pinned SDK instead of floating 10.0.x, matching the pack legs that ship the packages, and the unreachable snapshot-actuals block is gone from the gates job (round-23 F23-OPS-05, F23-OPS-03).
- The HighContrast Highlight and HighlightText rows (101 keys, the largest share of any row) are now pinned by exact key groups in the tests, the derived pacing constants (PopupBox stagger and deferred end, the DrawerHost 0.25 reversal floor, the ToolTipAssist 0.7 close scale) join the whole-src motion census, and the Metrics comment now states the Get versus GetReducedAware split truthfully (round-23 F23-DSGN-01, F23-DSGN-02).
- The release classifier fixtures now pin the fail-closed absent-kind breaking step, a MAJOR carrying theme removals alone, and the documented theme-value-change labelling (MINOR-by-default, no key naming, stated in docs/SEMVER.md) (round-23 F23-ARCH-03).
- Internal comments across the tests and shipped sources now state the plain net10.0 reality and the pinned windows-2025 runner instead of the retired net8/net48 legs and the floating windows-latest alias (round-23 F23-CON-01, F23-CON-02).
- Gates: net10 tests 830, LogicTests 96, classifier suite 98, verifier suite 17, harvest tool tests 12, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52821853540; PERF CI 52822674876 FULL green).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.11` points at `baa5c70`, the Release commit on top of slice `517edc6` and PERF re-record `314e14a` (see AUDIT round23 section 5, 23-H entry); it was not moved after publication.

## [2.2.10] — 2026-12-30

### Changed

- Radio button indicator and dot sizes and scroll bar thumb thicknesses now reject negative or infinite values at set time, matching the documented CheckBox indicator behavior (NaN remains auto for the radio sizes); the thumb-thickness converter likewise clamps non-finite base, hover and progress inputs to its documented fallbacks instead of propagating them into layout (round-23 F23-CMP-01, F23-CMP-04).
- Scroll bars finally honor `ScrollBarAssist.ThumbMinLength`: the vertical and horizontal thumb templates bind it to the thumb minimum height/width, so the shipped 24 (18 in the compact style) minimum applies instead of being silently ignored (round-23 F23-CMP-02).
- Banner, snackbar, DataGrid empty-state and validation-error announcement cycles no longer restore captured text into an unloaded or superseded control: queued Background restores are generation-guarded, presenters check `IsLoaded`, and the DataGrid empty-text restore falls back to the captured text when its binding has detached (round-23 F23-CMP-03).
- Divider automation no longer announces an element header's CLR type name: a string header is the divider's name, an element header contributes only its explicit automation name, and other headers contribute no name while their own peers still expose the text (round-23 F23-A11Y-04).
- Label-less `SideNavigation` and `NavigationRail` toggles keep their synthesized positional names without polling forever: the bounded retry now resets only after a pass with no missing toggle, so an unrealized toggle traces once instead of being re-armed by realized siblings, and the rail delegates to the single base-class mechanism instead of its duplicate copy (round-23 F23-A11Y-03, F23-ARCH-06).
- Link contrast on Popover, Muted, Background.Inset and Sidebar surfaces is now gated as text at WCAG AA (4.5:1) instead of passing silently at the 3:1 non-text bar, and the accessibility guide now describes PackIcon spinning truthfully under reduced motion (it never starts while motion tokens are zeroed and stops live on toggle) with the non-text pair count at 56 (round-23 F23-A11Y-01, F23-A11Y-02).
- Gates: net10 tests 830, LogicTests 96, classifier suite 98, verifier suite 14, harvest tool tests 12, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52815773974; slice CI 52817564429 FULL green).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.10` points at `443d625`, the Release commit on top of slice `80721c9` and fixes `af34578`/`d3f1364`/`81c5cea`/`48264a2`/`56e7351`, harvest `5189039`, PERF re-record `8b3b86d` and allowlist fix `c26c0ed` (see AUDIT round23 section 5, 23-G entry); it was not moved after publication.

## [2.2.9] — 2026-12-30

### Changed

- Localized READMEs in all 11 languages now state the single-target truth in their About paragraphs (on **.NET 10** only, no present-tense .NET Framework 4.8 / .NET 8), carry the headline target sentence next to the badges, and caption the ClashCheck screenshot without the retired Revit 2024 host; the generated NuGet README follows (round-23 F23-DOCS-01, incl. F23-UP-01, F23-I18N-02).
- CONTRIBUTING.md now teaches the single-net10 build (library target `net10.0-windows`, the test command with `-f net10.0-windows`, the demo run without a retired `-f`) and the current release cycle: slice commits describe changes in the PR/commit text and the CHANGELOG entry lands with the release train (round-23 F23-DOCS-02, incl. F23-PM-03).
- RELEASE.md harvest prose now speaks singular-leg throughout (the single `test-results-net10` artifact, its `coverage-net10.xml` files and the net10 leg's trx), matching the one-leg harvest the checklist actually runs (round-23 F23-DOCS-03, incl. F23-QA-07, F23-PM-05).
- SECURITY.md asks reporters for the supported target framework (`net10.0-windows`; pre-2.0 TFMs only for final-1.x reports until 2027-03-29) instead of the retired three-TFM list (round-23 F23-DOCS-05).
- The living-docs spelling gate now catches plural UK stems (the behaviours/colours forms) and covers the template README, whose own colours/behaviours are now en-US colors/behaviors (round-23 F23-DOCS-06).
- docs/UPSTREAM.md recounts the divergence counted at `34c61ef` (783 fork commits, 942 files changed, +120,410/-33,609 lines, 50 files deleted; upstream still static at `db199fa` with both fork flat-containers at 404, re-checked 2026-12-30) and prints the anchor sha in the sentence so staleness is tellable from error (round-23 F23-UP-02, incl. F23-DOCS-04, F23-PM-04; F23-UP-03).
- Gates: net10 tests 824, LogicTests 96, classifier suite 98, verifier suite 14, harvest tool tests 12, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52801736203 at 67.17%; no re-record needed for this docs/tools train, the Build currency guard stayed green in slice CI 52807105693).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.9` points at `6073f5c`, the Release commit on top of slice `35fef4c` (see AUDIT round23 section 5, 23-F entry); it was not moved after publication.

## [2.2.8] — 2026-12-30

### Changed

- The demo drawer filter now matches pages by their displayed title (Home included, via a name fallback), shows a visible "Filter pages" placeholder, adds a "No pages match" empty state, and keeps selection on the underlying item — the ListView no longer carries a second SelectedIndex binding that could drift from it (round-23 F23-UXW-02, incl. ARCH-07).
- The sample HTML previews and regenerated screenshots now present the computed 7-clash universe consistently (7 total, 3 Critical, 4 Minor, 1 resolved): the results footer reads "Showing 7 of 7", export tooltips cite the 7 demo rows, the search banner carries the resolved clause, and the screenshots gallery caption matches the data; the truthfulness pin now also covers screenshots.html and the retired 47-row literals (round-23 F23-UXW-01).
- The demo Home hero is honest about availability and navigation: "Browse all components" opens the drawer through the shell view model (with snackbar feedback in a standalone host instead of a silent no-op), and a caption under the install command states the package is not on nuget.org yet and points to the GitHub-Release nupkg (round-23 F23-UXW-04, F23-UXW-08).
- Menu demo gestures are bound or no longer advertised: Del now echoes through the same path as its Edit-menu click, and Exit no longer displays Alt+F4, an OS-owned window-close gesture this page does not bind; the in-code exemption comment covers both (round-23 F23-UXW-05).
- XamlDisplayEx copy feedback no longer clobbers the owner's tooltip: the original tooltip is saved on first feedback and restored when its 1.5-second timer fires or the owner unloads (failure text and the cleared success tooltip both restore instead of sticking), and routed-string copies now raise the copied feedback on success as well as reporting failure (round-23 F23-UXW-06).
- README screenshot parity gains an enumeration guard: the numeric docs/*.png set and the README image references must exactly equal the pinned golden pairs, so a stray, renamed or unreferenced screenshot fails in LogicTests instead of drifting silently (round-23 F23-UXW-07).
- harvest_ci --copy-goldens now strips the .actual suffix from CI golden actuals before copying them over the baselines (found during the 23-E harvest: copying verbatim landed 110 gitignored *.actual.png files beside the baselines and refreshed nothing); the tool test fixture uses the real .actual.png naming (round-23 F23-QA-04 follow-up).
- Gates: net10 tests 824 (the drawer-filter fact), LogicTests 96 (the screenshot enumeration fact), classifier suite 98, verifier suite 14, harvest tool tests 12, coverage floor 64.0% against the 67.2% recording (PERF re-recorded from run 52801736203 at 67.17%).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.8` points at `cea8aa0`, the Release commit on top of slice `d1a8123`, harvest `e6d0813` and PERF re-record `0a3bf61` (see AUDIT round23 section 5, 23-E entry); it was not moved after publication.

## [2.2.7] — 2026-12-30

### Changed

- A fresh-process first-window measurement now exists for the Revit add-in scenario: a spawned probe times first icons, first theme build and first show in a cold process (236.4 / 554.0 / 450.5 ms, 1298.8 ms total at the slice 23-D recording, report-only until a distribution exists to calibrate budgets against), transcribed beside the warm-process minima in `docs/PERF.md` (round-23 F23-PERF-02).
- Gates: net10 tests 823 (the fresh-process probe fact), LogicTests 95, classifier suite 98, verifier suite 14, harvest tool tests 12, coverage floor 64.0% against the 67.1% recording (PERF re-recorded from run 52795111180 at 67.09%).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.7` points at `fbc1f90`, the Release commit on top of slice `f9f8329`, lock `b59bb44`, fix `6d2837b` and PERF re-record `834f70b` (see AUDIT round23 section 5, 23-D entry); it was not moved after publication.

## [2.2.6] — 2026-12-30

### Changed

- The demo shell golden is now deterministic on any machine: it renders against an isolated temp settings file, re-applies its variant after view-model construction, forces and asserts the Home selection, takes the demo Generic.xaml back out of the shared Application resources afterwards, and detaches the view-model theme handler on unload so a closed shell cannot keep rewriting the real demo settings (round-23 F23-QA-02, F23-QA-08).
- Hang diagnosability and harvest mechanics hardened: visual golden facts run under a named 30-second STA timeout, the theme-restore inventory brace-tracks finally blocks with synthetic negatives (LogicTests 92 -> 95), and the harvest script copies goldens with the README parity sync, fails closed when `--write-names` has no LogicTests TRX, and exits nonzero on pin diffs in check mode (round-23 F23-QA-05, F23-QA-06, F23-QA-04).
- Coverage gates now enforce allowlist row shapes where they are consumed: flaky rows must be exactly three fields and low rows two fields or the explicit net10 form, with malformed rows failing the step instead of silently exempting a class (round-23 F23-QA-09, F23-PM-02).
- Gates: net10 tests 822, LogicTests 95, classifier suite 98, verifier suite 14, harvest tool tests 12, coverage floor 64.0% against the 67.1% recording (PERF re-recorded from run 52789315894 at 67.06%).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.6` points at `8545d3b`, the Release commit on top of slice `2cb847e`, fix `3fafd0e` and PERF re-record `7537786` (see AUDIT round23 section 5, 23-C entry); it was not moved after publication.

## [2.2.5] — 2026-12-30

### Changed

- Theme-switch measurement is sturdier on shared runners: timed reps per direction rose from three to five (the discarded settle rep is kept) and the SetTheme-only sub-budget moved from 80 ms to 100 ms against the observed 81-85 ms firing minima, while every timed rep is now transcribed into `docs/PERF.md` so the tail behind the minimum stays visible instead of expiring in a CI artifact (round-23 F23-QA-01, F23-PERF-01).
- Performance records are harder to misread: the 144-DPI recording segment is count-asserted like every other segment, sub-millisecond timings print at two decimals, and the two large-shape values carry their timed scopes (SetTheme-only switch; show+layout+render) as minima of three instead of single samples (round-23 F23-PERF-03, F23-PERF-05, F23-PERF-06).
- The coverage floor ratcheted from 63.0% to 64.0% at the slice 23-B re-record because the recording held at 67.1% (run 52783479524, raw 67.06), restoring margin-guard slack instead of drifting toward the five-point limit (round-23 F23-PERF-04).
- Gates: net10 tests 822, LogicTests 92, classifier suite 98, verifier suite 14, coverage floor 64.0% against the refreshed 67.1% recording.
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.5` points at `cd75fb5`, the Release commit on top of slice `d1b0dcf` and PERF re-record `ca8d0ab` (see AUDIT round23 section 5, 23-B entry); it was not moved after publication.

## [2.2.4] — 2026-12-30

### Changed

- A re-forgiven MINOR train at or past 2.3.0 can no longer ship on the boilerplate trigger review alone: the release check now requires a dated per-train pause-decision record (publish or github-only; a pause outcome ships no MINOR), because the 2026-12-29 round-22 supersession is exhausted and the PATCH-only pause stands again from 2.3.0 (round-23 F23-PM-01).
- The release checklist now stages the flaky-allowlist renewal at the train that reaches a row's until-version: each row is renewed with its observing run id or removed, instead of the version check failing at the bump for a reason the checklist never mentioned (round-23 F23-PM-02).
- The PATCH justification gate now matches throw/reject wording by stem instead of an exact phrase list, so a paraphrased set-time change cannot walk around the documented-behavior citation duty (round-23 F23-PM-06).
- Gates: net10 tests 822, LogicTests 92, classifier suite 97 -> 98 (the pause-decision helper), verifier suite 14, coverage floor 63.0% (tools/docs train).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.4` points at `7f92326`, the Release commit on top of slice `67e39d3` (see AUDIT round23 section 5, 23-A entry); it was not moved after publication.

## [2.2.3] — 2026-12-30

### Changed

- Upstream sync guardrails are now measured and TFM-aware: the divergence from the `db199fa` baseline is quantified in `docs/UPSTREAM.md` (755 fork commits, 931 files changed, 287 of 327 upstream files differing at the 2026-12-30 recount, upstream still byte-static with zero drift), outbound PRs require a net48/net8 backport build proof before a fix can count as tiny, and inbound cherry-picks must pass a target-framework/LangVersion compatibility check before the snapshot/golden/CI guards (round-22 F22-UP-04).
- Maintainer checkouts re-pin the upstream remote in one recorded step: step 1 of `docs/UPSTREAM.md` now says to re-apply both pinning commands (widened fetch refspec and the invalid-host push placeholder) when the remote already exists, and this checkout's upstream remote was re-pinned and fetched read-only accordingly (fetch shows the push url disabled, upstream `main` still at the baseline) (round-22 F22-UP-03).
- Gates unchanged: net10 tests 822, LogicTests 92, classifier suite 97, verifier suite 14, coverage floor 63.0% (docs-only train, PERF recording unchanged).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.3` points at `fb730c0`, the Release commit on top of slice `0f4c6d3` (see AUDIT round22 section 5, 22-I entry); it was not moved after publication.

## [2.2.2] — 2026-12-30

### Changed

- Release trains can no longer carry a breaking change under a MINOR or PATCH label: the version check now enforces the step-based rule (a breaking diff requires a MAJOR step, whatever heading labels it), closing the heading-only loophole on 2.x trains while the 1.x theme-key errata path stays intact (round-22 F22-ARCH-02).
- Demo catalogue navigation is discoverable on first launch: the drawer starts open when no settings file exists yet, the drawer gains a page filter box over a filtered catalogue view, Home gains a Browse-all-components button that opens the drawer, and the header arrows are labelled previous/next/first page instead of slide (round-22 F22-UXW-04).
- Disabled demo menu items no longer advertise keyboard gestures that do nothing (the dead Ctrl+E/Ctrl+Y gesture text is gone from Export-the-template and Retry), and both XamlDisplay copy paths now surface a failure tooltip instead of silently discarding a failed clipboard write (round-22 F22-UXW-05, F22-UXW-06).
- HighContrast token mapping is now exact-key pinned for the two largest rows (Window surfaces and WindowText text join HotTrack, GrayText, WindowFrame and Control), so a SystemColor remap in HighContrast.xaml fails a test instead of silently falsifying the documented A11Y table (round-22 F22-DSGN-03).
- Style and maintenance truthfulness: the library namespace convention is stated as a warning-level editorconfig rule with CrystalStrings converted to block style (one library outlier removed, no mass reformat), the Revit reference version in the template tests is a single RevitApiVersion property, stale net48/net8 present-tense comments across src, tests, CI and docs are swept to the single-net10 present, SBOM diagnostics name the real two-version Nice3point shape, the Linux Logic leg installs the .NET 10 SDK its name claims, and the manual publish workflow pins its Python interpreter like CI (round-22 F22-CON-03, F22-CON-04, F22-CON-06, F22-ARCH-04, F22-OPS-02, F22-OPS-06, F22-OPS-07).
- Architecture records made explicit: lambda-body DP callbacks stay unpinned as a deliberate residual on single-SDK churn grounds (not the expired multi-leg rationale), the reflection-snapshot plus source-inventory dual pinning for DP metadata is documented as a permanent contract in SEMVER.md, the 158 snapshot-only types are triaged by kind in EXECUTED-COVERAGE.md (45 behavioural candidates riding indirect coverage, the rest shape-only), code-driven pacing constants are documented as deliberate non-token semantics in Metrics.xaml, and the release check's living-doc claims are extracted into their own phase (round-22 F22-ARCH-01, F22-ARCH-03, F22-ARCH-05, F22-ARCH-06, F22-CON-05, F22-UXW-07).
- Gates: net10 test total 821 -> 822 (the Window/WindowText HighContrast pin), LogicTests stay 92, classifier suite 96 -> 97 (the step-based breaking gate); the coverage floor stays 63.0% against the refreshed 67.1% recording.
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.2` points at `d5325af`, the empty-rerun commit on top of Release `9fb0451`, PERF re-record `a7ec385`, harvest `8e24c4e` and slice `0f753fb` (see AUDIT round22 section 5, 22-H entry); the first tag object at `9fb0451` was recreated before any release existed after the chronic Theme_switch flake in tag run 52725617786 (pre-checks clean, run id and value recorded in `d5325af`), and the recreated tag was not moved after publication.

## [2.2.1] — 2026-12-30

### Changed

- Release automation now refuses to ship once a waived flaky test reaches its expiry version: every flaky allowlist row carries an until-version (2.3.0 for the current rows) and the version check fails at that train instead of waivers silently outliving the release they were granted for (round-22 F22-QA-01).
- The per-class coverage floor now applies from 10 valid lines instead of 20 (still at 0.10), so small classes that previously escaped the floor entirely are gated; the recording behind the 63.0% floor was refreshed from the slice harvest run (round-22 F22-QA-04).
- CI no longer carries the dead multi-leg snapshot cross-check: any stale snapshot actual left in the gates job now fails closed in the single-leg (net10-only) world instead of comparing against an artifact that can never arrive (round-22 F22-QA-05, F22-OPS-05).
- Golden coverage widened: the six README-screenshot demo pages render HighContrast, the four samples and two template views render Dark, the Input view renders narrow in both themes, and the disabled/error scenes render at 144 dpi — 25 scene and 85 non-scene baselines in total (round-22 F22-QA-06).
- The demo shell itself (window chrome, drawer host and content area) is now a golden in Light and Dark at 1160 px, so a shell-level regression in the first screen every evaluator sees fails a test instead of shipping unnoticed (round-22 F22-QA-07).
- Template loader failures are pinned by identity (exception type and missing assembly) and the load-safe exclusions are pinned by full type name, so an identity swap or a silently dropped template type fails the derivation instead of netting out in a bare count (round-22 F22-QA-08).
- Baseline and pinned-name harvests are now scripted (`tools/harvest_ci.py`, with its own test suite): it extracts the sorted TRX test names, diffs them against the pins and prints the exact totals moves, while the literals in CI stay deliberate manual edits (round-22 F22-QA-09).
- STA work in tests can now time out by name (`StaRunner.RunWithTimeout` throws naming the timed-out action), and a LogicTests inventory requires every theme-applying visual test file to restore the initial theme in a finally block (round-22 F22-QA-10).
- The name-referenced coverage scan no longer credits references inside disabled preprocessor regions (evaluated for the net10 symbol set), closing a hole where dead `#if` code could mask a snapshot-only type (round-22 F22-QA-11).
- Release-day runbook: `docs/RELEASE.md` now spells out the tag-recreation pre-checks (no published release, no attestations, both package ids absent from the nuget.org flat-container, run ids recorded in the fix commit) and keeps the empty-commit rerun practice, with a second consecutive SetTheme-only flake recorded as a budget-review signal (round-22 F22-OPS-04, F22-OPS-08, F22-OPS-10).
- Gates: net10 test total 795 -> 821 (new goldens and inventories), LogicTests 91 -> 92, classifier suite 95 -> 96, plus a new 8-case harvest suite; the coverage floor stays 63.0%.
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.2.1` points at `a8c350d`, the Release commit on top of PERF re-record `9523a21`, harvest `d5bf9e8` and slice `7399b2f` (see AUDIT round22 section 5, 22-G entry); it was not moved after publication.

## [2.2.0] — 2026-12-30

### Fixed

- A label-less `SideNavigation` item now announces a synthesized positional name ("Navigation item N of M", localized) instead of an unnamed toggle, matching `NavigationRail`; a real `Label` and an authored toggle name still win, and the item model itself is not mutated (round-22 F22-A11Y-03).
- The `Slider` track's transparent repeat buttons are no longer tab stops (`Focusable=False`, `IsTabStop=False`, as on `ScrollBar`), so keyboard focus lands only on the `Slider` itself and no invisible stop remains on the track parts (round-22 F22-A11Y-04).

### Changed

- The contrast audit now pins 60 non-text pairs: variant focus rings, input borders and `Link` are audited on the Popover/Muted/Sidebar/Background.Inset surfaces too; `Secondary` as a host surface for inputs and links is documented out of scope (Dark `Input`/`Link` on `Secondary` sit below threshold) and its tokens are deliberately not lightened (round-22 F22-A11Y-02).
- The manual Windows pass in `docs/A11Y-FOCUS.md` is now a concrete 14-item checklist across steps 1-6, with step 5 (reduced-motion runtime behavior) named in the unverified scope and the pending log row reading steps 1-6 (round-22 F22-A11Y-01).
- Gates: net10 test total 792 -> 795 (three new a11y facts), LogicTests stay 91, and the net10 line-coverage floor ratchets 62.0% -> 63.0% against the 67.1% recording.
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.


- Tag `v2.2.0` points at `afad180`, the Release commit on top of empty rerun `39156ff`, harvest `7a29cb7` and slice `c10c7c9` (see AUDIT round22 section 5, 22-F entry); it was not moved after publication.

## [2.1.0] — 2026-12-29
### Changed

- Window and check-box sizes now reject negative and non-finite values at set time instead of silently collapsing in layout: `CrystalWindow.HeaderHeight` and the check-box indicator/thumb sizes throw `ArgumentException` for out-of-range sets, restoring the documented length semantics (non-negative device-independent pixels, with NaN-as-auto preserved only where the bound target carries it: window margins and indicator width/height) (round-22 F22-CMP-03).
- `Snackbar.MinToastWidth` and `MaxToastWidth` are now reconciled at set time: setting Min above Max clamps Min to Max, and setting Max below Min raises Max to Min, so the documented bounds can no longer contradict each other (round-22 F22-CMP-04).
- `SideNavigation` no longer raises WillSelect side-effects (event, command, callback) after the control unloads, and a selection queued before unload is dropped instead of processed on the detached host; `Actionbar` deferred status updates likewise no longer write status state after unload (round-22 F22-ARCH-07, F22-ARCH-08).
- `PopupBox` now declares its `PopupStates` visual-state group (`IsOpen`/`IsClosed`) in the shipped template, so the `[TemplateVisualState]` contract its code goes to is honoured by the default template (open/close animation visuals are unchanged) (round-22 F22-CMP-02).
- Errata: `MathOperation` was listed among the converter types removed in 2.0.0 but the enum itself was retained and remains shipped; its removal is deferred to the next MAJOR train, where the snapshot will drop it (round-22 F22-CMP-01).
- The demo token showcase now references the generated radius keys that actually exist (`Crystal.Radius.2Xl`/`3Xl`/`4Xl`, `Crystal.Radius.Button.Xs`/`Button.Sm`), so its scale specimen rows render with their corners instead of squares (round-22 F22-DSGN-02).
- Motion-literal pins now also cover expression-shaped defaults (TimeSpan-constructor and bare-double SpinDuration defaults and Math.Max floors), so a token retune cannot silently bypass the census (round-22 F22-DSGN-01).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.


- Tag `v2.1.0` points at `ed2e81b`, the Release commit on top of harvest `ea98879`, fix2 `8b216ff`, fix `91c9a83` and slice `8354863` (see AUDIT round22 section 5, 22-E entry); it was not moved after publication.

## [2.0.4] — 2026-12-29

### Changed

- The final 1.x release (1.44.1) now has a published end date: it receives security fixes only until 2027-03-29, after which 1.x is unsupported and host-captive consumers (Revit 2024, base Revit 2025.0-2025.4 / 2026.0-2026.4) should vendor 1.44.1; 2.x support is unchanged (round-22 F22-PM-02).
- Release governance now records a dated decision instead of deferral boilerplate: the publish-or-pause trigger fired at train #25 (1.43.0) and the project enters PATCH-only mode on 2.0.x until the first nuget.org publish or a fresh dated owner decision; trigger-review lines are labelled by train and validated per train (round-22 F22-PM-01, F22-PM-05).
- PATCH releases can no longer carry a set-time rejection or throw-behavior change without naming the documented behavior it restores: the release check enforces the citation, and 1.42.1/1.43.3 are dispositioned in the checklist errata without relabelling tagged releases (round-22 F22-PM-03).
- Release-record conventions are now checker-enforced for the current train: the summary file must be a plain paragraph without a heading or BOM, and the CHANGELOG section must record the analyzer-pin check (round-22 F22-PM-04, F22-PM-06).
- Two deferred decisions are now recorded with review dates instead of expiring silently: the template localization scaffold stays deferred past 2.0 (next review at the first localized consumer request or 2027-12-31), and package signing is revisited on 2027-06-28 or dropped from the roadmap (round-22 F22-PM-07).
- Analyzer pin checked against the nuget.org flat-container: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.0.4` points at `5872a19`, the Release commit on top of slice `3eb61f1` (see AUDIT round22 section 5, 22-D entry); it was not moved after publication.

## [2.0.3] — 2026-12-29

### Fixed

- PERF recording is now round-trip safe: the recorder replaces its report-only segments instead of appending stale copies, asserts exactly one of each at write time, and the release check mirrors those counts; the published PERF.md no longer carries compounding contradictory spread/warm values (round-22 F22-PERF-01).
- The recorder now guards the values it previously transcribed unchecked (Dark and HighContrast theme times, pumped worst-of-reps tripwire) and publishes the HighContrast allocation row; coverage transcription verifies duplicate agreement and records the minimum (round-22 F22-PERF-02, F22-PERF-06).
- Switch measurements now emit every SetTheme and pumped rep (not only minima), drain at Background priority before each timed rep, and add report-only large-shape switch/show reps over ~200 controls; the published PERF.md states plainly that every number is a warm-process minimum (round-22 F22-PERF-03, F22-PERF-07, F22-PERF-05 caveat).
- The PERF currency gate now scopes ci.yml pattern lines to the Test and Test gates jobs (with matrix patterns narrowed to matrix.tfm/matrix.short): prose edits elsewhere in the workflow no longer invalidate a recording (round-22 F22-PERF-04).
- Analyzer pin verified against the nuget.org flat-container index: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.0.3` points at `4673961`, the Release commit on top of the PERF re-record `e9c0572` and slice `df1a4c3` (see AUDIT round22 section 5, 22-C entry); it was not moved after publication.

## [2.0.2] — 2026-12-29

### Fixed

- README and release docs now state the single `net10.0-windows` target honestly: the headline, badges and demo run command in all 12 READMEs (plus the generated NuGet README) dropped the removed .NET Framework 4.8 / .NET 8 claims, the localized Requirements, Key-features and Quick-start sections were retranslated to the 2.0.0 matrix, and RELEASE.md, SEMVER.md, EXECUTED-COVERAGE.md, LOCALIZATION.md and REVIT-PLUGIN.md no longer describe the retired three-leg world in the present tense (round-22 F22-DOCS-01..09, F22-I18N-01/02, F22-UP-02).
- Sample previews and screenshots present the computed 7-clash universe (7 total / 3 Critical / 4 Minor / 1 Resolved) instead of the retired 47-clash one, the generated template README and `template.json` no longer advertise the removed `--net8` / `--revit2024` / `--net10` variants, and the demo Home screen states the .NET 10 target (round-22 F22-UXW-01/02/03).
- Support pages (SUPPORT.md, SECURITY.md, ROADMAP.md, SEMVER.md) now state the post-2.0.0 support tense with the 2026-12-29 transition date; the 2.0.0 entry in MIGRATION.md gained per-cohort successor steps (hosts and SDK, template regeneration, DialogHost async methods, deleted converters and theme-key aliases, ExpanderAssist tokens, the removed `Snackbar.Dismiss` key).
- Analyzer pin verified against the nuget.org flat-container index: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.0.2` points at `79bf283`, the Release commit on top of the harvest `22cd5ec`, the PERF re-record `f8af26c`, the sanctioned rerun `2b9e431`, the golden harvest `94701c4` and slice `e757a87` (see AUDIT round22 section 5, 22-B entry); it was not moved after publication.

## [2.0.1] — 2026-12-29

### Fixed

- Publish path repaired for the single-TFM package (round-22 F22-CON-01, F22-OPS-01, F22-UP-01): `tools/verify_release_assets.py` now pins exactly the one `net10.0-windows7.0` lib folder instead of the pre-2.0 triple, matching the pack-job check in `ci.yml`; the verifier fixture builds the shipped single-TFM shape and rejects the triple-lib shape (suite 12 to 14 tests).
- Publish-time SBOM shape pins (round-22 F22-OPS-09): the verifier now asserts the generated graph it previously trusted — exactly 4 Nice3point Revit API components (2 ids x 2 Revit versions), the library `dependsOn` equal to the embedded third-party set, and Templates `dependsOn` = library first + the 4 generated refs.
- Pack job asserts satellite assemblies inside the library nupkg (round-22 F22-I18N-03): all 20 `lib/<tfm>/<culture>/Crystal.UI.resources.dll` entries are required next to the lib-folder check, instead of relying on the downstream template-smoke build to notice a missing satellite.
- Analyzer pin verified against the nuget.org flat-container index: `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4 remains the latest published version; no pin change in this train.

- Tag `v2.0.1` points at `0e45bb5`, the Release commit on top of slice `291cfee` (see AUDIT round22 section 5, 22-A entry); it was not moved after publication.

## [2.0.0] — 2026-12-29

### Breaking

- Target framework assets: the package now ships a single `net10.0-windows` asset for Revit 2025.5+ / 2026.5+ / 2027 hosts (all .NET 10). The `net48` (Revit 2024) and `net8.0-windows` (base Revit 2025/2026) assets deprecated in 1.44.1 are removed; consumers on base Revit 2025.0-2025.4 / 2026.0-2026.4 hosts or .NET Framework / .NET 8 desktops stay on the 1.x line.
- Removed API (the 83 inventoried 2.0 removals executed): the 35 converter types in `Crystal.UI.Converters` (including `MathOperation`), the 29 `CrystalThemeKeys` alias constants (the successor keys remain), `DialogHost.Close`, `DialogHost.GetDialogSession` and `DialogHost.IsDialogOpen` (use the *Async* methods), `GroupBoxAssist.ShowUnderline` with its accessors (use `IsHeaderDividerVisible`), the `CrystalStrings.DialogConfirm`, `DialogCopyDetails`, `DialogCopyTextToolTip` and `SnackbarDismiss` aliases (successors remain), the `SideNavigation.IconForeground` and `SideNavigation.SelectionBackgroundOpacity` dependency properties, and the `ExpanderAssist.IsAnimated` / `ExpanderAssist.AnimationDuration` attached properties with their accessors (the template animates from the `Crystal.Motion` theme tokens). The orphaned `Snackbar.Dismiss` resource key is removed with its last accessor.
- Removed API members in full: Close; AnimationDurationProperty; IsAnimatedProperty; SetAnimationDuration; GetAnimationDuration; GetIsAnimated; SetIsAnimated; ShowUnderlineProperty; GetShowUnderline; SetShowUnderline; IconForegroundProperty; SelectionBackgroundOpacityProperty; IconForeground; Crystal.UI.Converters.BooleanAndConverter; BooleanAndConverter; Convert; ConvertBack; Crystal.UI.Converters.BooleanAndToVisibilityConverter; BooleanAndToVisibilityConverter; FalseValue; TrueValue; Crystal.UI.Converters.BooleanOrConverter; BooleanOrConverter; Crystal.UI.Converters.BooleanOrToVisibilityConverter; BooleanOrToVisibilityConverter; Crystal.UI.Converters.BrushOpacityConverter; BrushOpacityConverter; Crystal.UI.Converters.BrushRoundConverter; BrushRoundConverter; HighValue; LowValue; Crystal.UI.Converters.ComboBoxDropdownMenuWidthConverter; ComboBoxDropdownMenuWidthConverter; Crystal.UI.Converters.CountToVisibilityConverter; CountToVisibilityConverter; Crystal.UI.Converters.CursorConverter; CursorConverter; FallbackCursor; Crystal.UI.Converters.DrawerOffsetConverter; DrawerOffsetConverter; Instance; Crystal.UI.Converters.EmptyEnumerableToBoolConverter; EmptyEnumerableToBoolConverter; EmptyValue; Crystal.UI.Converters.EmptyEnumerableVisibilityConverter; EmptyEnumerableVisibilityConverter; EmptyVisibility; NotEmptyVisibility; Crystal.UI.Converters.EqualityToVisibilityConverter; EqualityToVisibilityConverter; Crystal.UI.Converters.HeightToUniformCornerRadiusConverter; HeightToUniformCornerRadiusConverter; Crystal.UI.Converters.HintProxyFabricConverter; HintProxyFabricConverter; Crystal.UI.Converters.HorizontalThicknessConverter; HorizontalThicknessConverter; Crystal.UI.Converters.IsNotNullConverter; IsNotNullConverter; Crystal.UI.Converters.IsTransparentBrushConverter; IsTransparentBrushConverter; Crystal.UI.Converters.MathConverter; MathConverter; Operation; Crystal.UI.Converters.MathMultipleConverter; MathMultipleConverter; Crystal.UI.Converters.NotConverter; NotConverter; Crystal.UI.Converters.NotNullBooleanConverter; NotNullBooleanConverter; Crystal.UI.Converters.NotNullToVisibilityConverter; NotNullToVisibilityConverter; NullValue; Crystal.UI.Converters.NotZeroConverter; NotZeroConverter; Crystal.UI.Converters.NotZeroToVisibilityConverter; NotZeroToVisibilityConverter; Crystal.UI.Converters.NullableToVisibilityConverter; NullableToVisibilityConverter; NotNullValue; Crystal.UI.Converters.ObjectCollectionToVisibilityConverter; ObjectCollectionToVisibilityConverter; Crystal.UI.Converters.PointValueConverter; PointValueConverter; Crystal.UI.Converters.RangeLengthConverter; RangeLengthConverter; Crystal.UI.Converters.SnackbarActionButtonPlacementModeConverter; SnackbarActionButtonPlacementModeConverter; Crystal.UI.Converters.TextFieldHelperTextVisibilityConverter; TextFieldHelperTextVisibilityConverter; IsEmptyValue; IsNotEmptyValue; Crystal.UI.Converters.TextFieldHintVisibilityConverter; TextFieldHintVisibilityConverter; Crystal.UI.Converters.TextFieldPrefixTextVisibilityConverter; TextFieldPrefixTextVisibilityConverter; Crystal.UI.Converters.ThicknessCloneConverter; ThicknessCloneConverter; CloneEdges; AdditionalOffsetBottom; AdditionalOffsetLeft; AdditionalOffsetRight; AdditionalOffsetTop; FixedBottom; FixedLeft; FixedRight; FixedTop; NonClonedEdgeValue; Crystal.UI.Converters.ThicknessEdges; ThicknessEdges; All; Bottom; Left; None; Right; Top; Crystal.UI.Converters.ToolBarOverflowButtonVisibilityConverter; ToolBarOverflowButtonVisibilityConverter; DialogConfirm; FontSizeDisplay; FontSizeLarge; FontSizeMicro; FontSizeSmall; FontWeightBold; FontWeightMedium; FontWeightNormal; FontWeightSemiBold; EasingAccelerate; EasingDecelerate; EasingQuadratic; EasingSmartHint; EasingStandard; MarginLg; MarginMd; MarginSm; MarginXl; MarginXs; PaddingToolTip; PaddingToolTipExtended; IconStrokeThicknessBold; IconStrokeThicknessHeavy; IconStrokeThicknessLight; IconStrokeThicknessMedium; IconStrokeThicknessStrong; IconStrokeThicknessThin; WindowHeaderHeight; WindowHeaderPadding; WindowLogoSize; method static System.Void Close(System.Object dialogIdentifier); method static System.Void Close(System.Object dialogIdentifier, System.Object parameter); method static Crystal.UI.Controls.DialogSession GetDialogSession(System.Object dialogIdentifier); method static System.Boolean IsDialogOpen(System.Object dialogIdentifier); field static readonly System.Windows.DependencyProperty AnimationDurationProperty = default 00:00:00.2000000; field static readonly System.Windows.DependencyProperty IsAnimatedProperty = default true; method static System.Void SetAnimationDuration(System.Windows.DependencyObject element, System.Windows.Duration value); method static System.Windows.Duration GetAnimationDuration(System.Windows.DependencyObject element); method static System.Boolean GetIsAnimated(System.Windows.DependencyObject element); method static System.Void SetIsAnimated(System.Windows.DependencyObject element, System.Boolean value); field static readonly System.Windows.DependencyProperty ShowUnderlineProperty = default false; method static System.Boolean GetShowUnderline(System.Windows.DependencyObject element); method static System.Void SetShowUnderline(System.Windows.DependencyObject element, System.Boolean value); field static readonly System.Windows.DependencyProperty IconForegroundProperty = default null; field static readonly System.Windows.DependencyProperty SelectionBackgroundOpacityProperty = default 0.08; prop System.Double SelectionBackgroundOpacity { get; set; }; prop System.Windows.Media.Brush IconForeground { get; set; }; ctor (); method virtual System.Object Convert(System.Object[] values, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); method virtual System.Object[] ConvertBack(System.Object value, System.Type[] targetTypes, System.Object parameter, System.Globalization.CultureInfo culture); prop System.Windows.Visibility FalseValue { get; set; }; prop System.Windows.Visibility TrueValue { get; set; }; method virtual System.Object Convert(System.Object value, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); method virtual System.Object ConvertBack(System.Object value, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); prop System.Windows.Media.Brush HighValue { get; set; }; prop System.Windows.Media.Brush LowValue { get; set; }; prop System.Windows.Input.Cursor FallbackCursor { get; set; }; prop Crystal.UI.Converters.DrawerOffsetConverter Instance { static get; }; prop System.Boolean EmptyValue { get; set; }; prop System.Windows.Visibility EmptyVisibility { get; set; }; prop System.Windows.Visibility NotEmptyVisibility { get; set; }; prop Crystal.UI.Converters.HintProxyFabricConverter Instance { static get; }; prop Crystal.UI.Converters.MathOperation Operation { get; set; }; method virtual System.Object Convert(System.Object[] value, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); prop System.Windows.Visibility NullValue { get; set; }; prop System.Windows.Visibility NotNullValue { get; set; }; prop System.Windows.Visibility EmptyValue { get; set; }; prop System.Windows.Visibility IsEmptyValue { get; set; }; prop System.Windows.Visibility IsNotEmptyValue { get; set; }; prop Crystal.UI.Converters.ThicknessEdges CloneEdges { get; set; }; prop System.Double AdditionalOffsetBottom { get; set; }; prop System.Double AdditionalOffsetLeft { get; set; }; prop System.Double AdditionalOffsetRight { get; set; }; prop System.Double AdditionalOffsetTop { get; set; }; prop System.Double FixedBottom { get; set; }; prop System.Double FixedLeft { get; set; }; prop System.Double FixedRight { get; set; }; prop System.Double FixedTop { get; set; }; prop System.Double NonClonedEdgeValue { get; set; }; field const Crystal.UI.Converters.ThicknessEdges All = 15; field const Crystal.UI.Converters.ThicknessEdges Bottom = 8; field const Crystal.UI.Converters.ThicknessEdges Left = 1; field const Crystal.UI.Converters.ThicknessEdges None = 0; field const Crystal.UI.Converters.ThicknessEdges Right = 4; field const Crystal.UI.Converters.ThicknessEdges Top = 2; prop System.String DialogConfirm { static get; }; prop System.String DialogCopyDetails { static get; }; prop System.String DialogCopyTextToolTip { static get; }; prop System.String SnackbarDismiss { static get; }; field const System.String FontSizeDisplay = Crystal.FontSize.Display; field const System.String FontSizeLarge = Crystal.FontSize.Large; field const System.String FontSizeMicro = Crystal.FontSize.Micro; field const System.String FontSizeSmall = Crystal.FontSize.Small; field const System.String FontWeightBold = Crystal.FontWeight.Bold; field const System.String FontWeightMedium = Crystal.FontWeight.Medium; field const System.String FontWeightNormal = Crystal.FontWeight.Normal; field const System.String FontWeightSemiBold = Crystal.FontWeight.SemiBold; field const System.String EasingAccelerate = Crystal.Easing.Accelerate; field const System.String EasingDecelerate = Crystal.Easing.Decelerate; field const System.String EasingQuadratic = Crystal.Easing.Quadratic; field const System.String EasingSmartHint = Crystal.Easing.SmartHint; field const System.String EasingStandard = Crystal.Easing.Standard; field const System.String MarginLg = Crystal.Margin.Lg; field const System.String MarginMd = Crystal.Margin.Md; field const System.String MarginSm = Crystal.Margin.Sm; field const System.String MarginXl = Crystal.Margin.Xl; field const System.String MarginXs = Crystal.Margin.Xs; field const System.String PaddingToolTip = Crystal.Padding.ToolTip; field const System.String PaddingToolTipExtended = Crystal.Padding.ToolTip.Extended; field const System.String IconStrokeThicknessBold = Crystal.Icon.StrokeThickness.Bold; field const System.String IconStrokeThicknessHeavy = Crystal.Icon.StrokeThickness.Heavy; field const System.String IconStrokeThicknessLight = Crystal.Icon.StrokeThickness.Light; field const System.String IconStrokeThicknessMedium = Crystal.Icon.StrokeThickness.Medium; field const System.String IconStrokeThicknessStrong = Crystal.Icon.StrokeThickness.Strong; field const System.String IconStrokeThicknessThin = Crystal.Icon.StrokeThickness.Thin; field const System.String WindowHeaderHeight = Crystal.Window.HeaderHeight; field const System.String WindowHeaderPadding = Crystal.Window.HeaderPadding; field const System.String WindowLogoSize = Crystal.Window.LogoSize
- Templates: `dotnet new crystal-revit-plugin` generates only the default (.NET 10) and `--revit2027` variants; the `--net8`, `--net10` and `--revit2024` switches and the net48-only `NetFrameworkShims.cs` are gone.

### Changed

- Executed removals (formerly inventoried in `docs/2.0-REMOVALS.md`, now exhausted): BooleanAndConverter, BooleanAndToVisibilityConverter, BooleanOrConverter, BooleanOrToVisibilityConverter, BrushOpacityConverter, BrushRoundConverter, ComboBoxDropdownMenuWidthConverter, CountToVisibilityConverter, DialogConfirm, DialogCopyDetails, DialogCopyTextToolTip, SnackbarDismiss, FontSizeDisplay, FontSizeLarge, FontSizeMicro, FontSizeSmall, FontWeightBold, FontWeightMedium, FontWeightNormal, FontWeightSemiBold, EasingAccelerate, EasingDecelerate, EasingQuadratic, EasingSmartHint, EasingStandard, MarginLg, MarginMd, MarginSm, MarginXl, MarginXs, PaddingToolTip, PaddingToolTipExtended, IconStrokeThicknessBold, IconStrokeThicknessHeavy, IconStrokeThicknessLight, IconStrokeThicknessMedium, IconStrokeThicknessStrong, IconStrokeThicknessThin, WindowHeaderHeight, WindowHeaderPadding, WindowLogoSize, CursorConverter, Object dialogIdentifier), Object parameter), Object dialogIdentifier), Object dialogIdentifier), DrawerOffsetConverter, EmptyEnumerableToBoolConverter, EmptyEnumerableVisibilityConverter, EqualityToVisibilityConverter, AnimationDurationProperty, DependencyObject element), DependencyObject element), IsAnimatedProperty, Duration value), Boolean value), DependencyObject element), Boolean value), ShowUnderlineProperty, HeightToUniformCornerRadiusConverter, HintProxyFabricConverter, HorizontalThicknessConverter, IsNotNullConverter, IsTransparentBrushConverter, MathConverter, MathMultipleConverter, NotConverter, NotNullBooleanConverter, NotNullToVisibilityConverter, NotZeroConverter, NotZeroToVisibilityConverter, NullableToVisibilityConverter, ObjectCollectionToVisibilityConverter, PointValueConverter, RangeLengthConverter, IconForeground, SelectionBackgroundOpacity, SnackbarActionButtonPlacementModeConverter, TextFieldHelperTextVisibilityConverter, TextFieldHintVisibilityConverter, TextFieldPrefixTextVisibilityConverter, ThicknessCloneConverter, ToolBarOverflowButtonVisibilityConverter
- Analyzer pin checked against the nuget.org flat-container index on 2026-12-29: `Microsoft.VisualStudio.Threading.Analyzers` latest remains 18.13.4; the pin is unchanged.
- Localized READMEs retain their 1.x target-framework wording pending a translation pass; the English README and `docs/SEMVER.md` are canonical for 2.0.0 (language-neutral TFM tokens were updated in place).

- Tag `v2.0.0` points at `a4b6bf9`, the PERF re-record commit on top of the SBOM pin fix `815ac65`, the README heading fix `d1460fa`, Release `c0ab9e8` and the fixture advance `f5cc480` (tag attempts 1-3 were deleted unpublished and recreated at fix commits; see AUDIT round21 section 5, phase 2 entry); it was not moved after publication.

## [1.44.1] — 2026-12-29

### Changed

- Changed: target-framework deprecation announcement (round-22 plan A phase 1): the net48 and net8.0-windows assets are deprecated as of 1.44.1 and scheduled for removal in 2.0.0, which will ship a single net10.0-windows asset for Revit 2025.5+ / 2026.5+ / 2027 hosts; the deprecated assets receive no new features until then (critical fixes only), the policy is recorded in docs/SEMVER.md (Target framework support) and docs/MIGRATION.md, and consumers pinned to net48 or .NET 8 should stay on the 1.x maintenance line; no public API, snapshot or theme changes. Analyzer pin checked against the nuget.org flat-container, stays 18.13.4 (F21-PM-07).

- Tag `v1.44.1` points at `fff3066`, the isolated rerun commit on top of fix `435d40f` and Release `3a15474` (see AUDIT round21 section 5, 22-B entry); it was not moved after publication.

## [1.44.0] — 2026-12-29

### Changed

- Changed: snapshot generator harvest (round-21 F21-CON-03, F21-CON-05 generator part, F21-CON-09): the public-API snapshot now renders [TemplatePart] and [TemplateVisualState] type attributes and member-level [TypeConverter] inside the [attr:] segment, the [dp:] segment pins declaring-type-qualified callback names (named methods fully qualified; lambdas by declaring type and enclosing member, with lambda bodies remaining an unpinned residual because IL streams diverge between the net48 and net8 compilers), and generic constraints additionally ride a new [gpa:] segment carrying the raw GenericParameterAttributes bitmask; the classifier strips [gpa:] for identity like [dp:]/[attr:] and reports segment appearance/retargeting as additions, so the richer snapshot classifies as a MINOR (237 reported additions, no removals) with no public API change. Analyzer pin checked against the nuget.org flat-container, stays 18.13.4 (F21-PM-07).

- Tag `v1.44.0` points at `5d5059f`, the Release commit; it was not moved after publication.

## [1.43.5] — 2026-12-29

### Fixed

- Fixed: release process, supply chain and documentation truthfulness (round-21 F21-PM-01..07, F21-OPS-02, F21-OPS-03, F21-OPS-06, F21-OPS-08, F21-UP-01..04, F21-DOCS-01, F21-DOCS-03): the 1.41.1 and 1.41.4 PATCH mislabels are recorded as worked errata in docs/SEMVER.md and docs/RELEASE.md step 2 (tagged releases are not relabelled) with a forward rule that a PATCH carrying a validation tightening or template precedence/generated-shape change must name the documented behaviour it restores or bump MINOR; the release checklist is executable as written (summary creation before the green --check, expanded publish-or-pause sub-bullets with the fact-line/range edits and owner-action publish preconditions, summary format rule, pinned ubuntu-24.04 runner name, analyzer-pin check recorded in CHANGELOG bullets against the flat-container index); the bump tool next-step print now points at the checklist instead of a shortcut sequence; --check also gates historical release summaries for every version from 1.6.0 (F21-PM-04), the PERF golden-topology counts against the enumerated baseline tree (F21-DOCS-01), and the en-US licence spelling in NOTICE.md/docs/MIGRATION.md (F21-DOCS-03, five sites fixed); CodeQL runners are pinned (windows-2025/ubuntu-24.04) and the Windows tool jobs pin CPython 3.12 via setup-python (SHA-pinned v5.6.0) with the Linux image-interpreter residual recorded, and release-assets retention aligns to 14 days with the harvest deadline noted in step 7; SBOM library licence mapping now matches the dependency branch (single id or one compound expression, never flattened) and the Templates licence derives from its packed nuspec with throw-if-missing, the generation self-validation no longer exempts first-party refs, and the release verifier pins the first-party licences (library/root MIT AND ISC AND OFL-1.1, Templates MIT) with a dropped-licence fixture case; the upstream sync procedure widens the fetch to every branch plus PR heads, pins the remote push-proof, fixes the peeled-tag verification command, and scopes the maintainers commit claim to the db199fa baseline; no public API, snapshot or theme changes. Analyzer pin checked against the nuget.org flat-container, stays 18.13.4 (F21-PM-07).

- Tag `v1.43.5` points at `f11b07c`, the rerun commit on top of Release `62c036d` (attempt 1 at `62c036d` deleted before publication after the net8 SetTheme-only flake; see AUDIT round21 section 5); it was not moved after publication.

## [1.43.4] — 2026-12-29

### Fixed

- Fixed: contracts and classifier fidelity (round-21 F21-CON-01, F21-CON-02, F21-CON-04, F21-CON-06, F21-CON-07, F21-CON-08): obsolete payloads now compare per member and type, so flipping [Obsolete(error: true)] on an already-obsolete member is classified breaking instead of invisible, and a message reword or error downgrade counts as a deprecated transition that the Deprecated gate can require a bullet for; [dp:]/[attr:] segment appearance and disappearance are reported additions alongside retargeting, so a callback or content-property change can no longer ride a PATCH silently; header tokens include punctuation (array rank, variance, nested names), segment extraction is quote-aware and indexer names are bracket-stripped; the dead-XAML-token errata conditions are now enforced by the gate (prev-tree unreferenced scan, keys named in the errata/Removed bullets, release notes naming the keys or stating the fail-fast consequence); ValidateValueCallback sites are pinned at zero by the DP inventory test; the conservative classifier false positives (unsealing, visibility widening, generic-parameter renames) are recorded in docs/SEMVER.md as a deliberate ruling; no public API, snapshot or theme changes, and the generator attribute pins (TemplatePart/TemplateVisualState/member TypeConverter, callback declaring type, constraint bitmask) ride the next MINOR snapshot harvest as recorded in docs/SEMVER.md (F21-CON-03, F21-CON-05, F21-CON-09).

- Tag `v1.43.4` points at `20646ce`, the Release commit; it was not moved after publication.

## [1.43.3] — 2026-12-29

### Fixed

- Fixed: localization agreement and contract (round-21 F21-I18N-01..05): the Actionbar selection line is now number-invariant in the eight satellites that used plural participles (es/it/pt/pt-BR/tr/da/nb/sv now use noun labels, so a count of 1 reads correctly), pinned by count=1 spot checks in the eight cultures; a malformed consumer SelectionStringFormat no longer throws out of every selection-count change (it traces once per distinct bad format and falls back to the localized selection line, mirroring ProgressControl); the CrystalStrings facade summary now cross-references the set-both-cultures contract (strings follow CurrentUICulture, numbers/percents/dates and search folding follow CurrentCulture or the binding culture); a new bijection guard pins every Get literal in CrystalStrings.cs against the neutral resx key set and the dormant ToggleAutomationName caption-guard exemption is dropped (zero sites); the neutral resx carries translator comments on the four format keys and the retained Snackbar.Dismiss, and the DialogAccept summary now quotes the shipped Accept wording; no public API or theme changes.

- Tag `v1.43.3` points at `d8794ab`, the Release commit; it was not moved after publication.

## [1.43.2] — 2026-12-29

### Fixed

- Fixed: demo/sample/template truthfulness residuals (round-21 F21-UXW-01..10): the sample windows now present one computed clash universe (7 rows: 3 Critical / 4 Minor / 1 Resolved) in the search banner, the results chrome and the sample README instead of the stale 47-clash numbers; the results pairs and delta lines follow the rows actually shown, the delta no longer promises model writes, and opening a card on an empty filter is refused with feedback instead of showing the default C-012 card; the clash detail labels its assignee, due date and history as demo defaults, captions non-wall/pipe schematics as generic illustrative drawings, and keeps the header status tag in sync with the Resolution combo; the rules window carries its demo-only hint in the header and on the General tab; the template pane keeps its previous results until a successful search replaces them so cancel and failure really update nothing, labels itself a simulated stub from first load, and its README states the generated LangVersion 12.0 / .NET 8 SDK prerequisite; the demo ModelBrowser search expands the branches containing a match and Reset unchecks every node, the Menu bindings match the advertised gestures (Ctrl+B toggles Side panel, Shift+Q echoes Sign out, the Cut/Paste/Retry/Bold binds are gone), and the PackIcon, Colors and XamlDisplay open/copy actions report browser or clipboard failures instead of throwing or staying silent; no public API or theme changes.

- Tag `v1.43.2` points at `a5eca74`, the PERF re-record commit on top of Release `d7d3f1f` (the first release attempt at `d7d3f1f` failed only on a CRLF-sensitive LogicTests pin in the Build job, fixed in `cb73f8e`; the rerun at `cb73f8e` failed only on the net8 SetTheme-only flake at 82.1 ms and was rerun empty as `413eebe`); it was not moved after publication.

## [1.43.1] — 2026-12-29

### Fixed

- Fixed: detection and measurement integrity (round-21 F21-PERF-01..07, F21-QA-01..10, F21-OPS-01, F21-OPS-04, F21-OPS-05): the PERF recorder now replaces its report-only segment instead of compounding stale ones (the six accumulated segments in the recording line are cleaned to one), refuses over-budget artifacts before writing, and transcribes the SetTheme-only minima, the allocation spreads and the warm PackIcon.Search probe; the net48 Icons and theme-switch retained probes hold a truly retained graph, the Cards allocation probe clears shadow masks per repetition, and the full-icon-set pass warms deterministically before its single timed pass; the per-class coverage floor folds compiler-generated state machines into their outer classes and tiers at 20 lines, the flaky zero-hit exclusions are exact names instead of a wildcard with per-leg low exceptions, the TreeView drift winner is chosen by normalised delta criteria with excluded-band pixels at full deviation, template golden derivation pins the RevitAPI loader-failure count, the DP-options inventory accounts for every metadata construction, snapshot-only crediting anchors qualified names and excludes TemplateHost sources (inventory 183 to 188), enumeration guards assert their corpora are non-empty, and the harvest guards fail closed on missing pins, duplicate disagreement and single-leg snapshot actuals; no public API or theme changes.

- Tag `v1.43.1` points at `a7d6c75`, the Release commit; it was not moved after publication.

## [1.43.0] — 2026-12-28

### Fixed

- Fixed: screen-reader announcements for validation errors and banner text (round-21 F21-A11Y-01, F21-A11Y-03, F21-A11Y-04, F21-A11Y-05, F21-ARCH-05): the `PART_ValidationError` presenters in the TextBox, PasswordBox and ComboBox templates are now Polite live regions and cycle the first error text through empty when an error appears or changes (staying silent while `ShowValidationError` hides the presenter), so a submitted form is announced instead of silently flipping visibility; a default-open Banner cycles once on its first Loaded instead of never; the Banner and SnackbarMessage announcement restores prefer the fresh value of a binding over the captured string so a source update landing during the empty window is not overwritten with stale text; the screen-reader-name summary in docs/A11Y-FOCUS.md now matches the guard scope sentence (consumer-bound navigation labels, the code-set PopupBox name, the coerced Actionbar name) and the manual-pass log scope sentence names the step 2, 4 and 6 hand checks; the non-text contrast audit gains the Popover, Muted and Background.Inset surface pairs (38 pairs).

- Tag `v1.43.0` points at `9b00422`, the isolated rerun commit on top of Release `3a8498f` (the first release attempt at `3a8498f` failed only on the net8 SetTheme-only flake at 81.9 ms against the 80 ms sub-budget and was verified unpublished before the rerun); it was not moved after publication.

## [1.42.2] — 2026-12-28

### Fixed

- Fixed: design-literal and parity pin completeness (round-21 F21-DSGN-01..06, F21-QA-11): the C# motion literals are now a classified whole-src census (DP defaults including the field-indirected ExpanderAssist default, token fallbacks, feedback timers and queue timers) and `ToolTipAssist.ResolveOpen/CloseAnimationDuration` themselves resolve a zeroed Motion.Fast token to zero under reduced motion instead of relying on the Lifecycle rescue wrap, which stays as defense in depth; the double-typed `UniformCornerRadius` defaults are pinned exactly (12.0 optical exemptions, 8.4 consts coinciding with Crystal.Radius.Xl at the default base radius, documented NaN unset sentinels and token-linked fields); the sample windows and the shipped template bind `Crystal.Radius.Xl` instead of literal 8 and the demo literals are pinned as a conscious inventory; the five scheme shadow entries are pinned per scheme (Light/Dark tables, HighContrast all-zero opacity), the HighContrast HotTrack/GrayText/WindowFrame/Control key groups from the documented mapping table are pinned exactly, resolved Light/Dark parity now enumerates every SolidColorBrush under Themes with code-created brush sites censused by file, and novel-value Margin/Padding literals are pinned as the deliberate optical-nudge inventory.

- Tag `v1.42.2` points at `dea7a5f`, the Release commit; it was not moved after publication.

## [1.42.1] — 2026-12-28

### Fixed

- Fixed: numeric validation honesty (round-21 F21-CMP-04..08, F21-ARCH-04): negative durations are rejected at set time on `ShadowAssist.ShadowAnimationDuration`, `DrawerHost.OpenDuration`/`CloseDuration` and `ProgressBarAssist.SmoothAnimationDuration` (Automatic stays allowed on the Duration properties and zero stays a legitimate instant/no-animation request); the four remaining `UniformCornerRadius` surfaces (`CrystalWindow`, `CrystalDialogBase`, `DialogHost.DialogContentUniformCornerRadius`, `DialogHostControlBase`) share the finite non-negative validator; the icon-size family (`ButtonAssist`, `ComboBoxAssist`, `TextBoxAssist`, `Banner`, `TabItemAssist`, `TreeViewItemAssist`, `Tag`) rejects negative/infinite sizes at set time with NaN still meaning Auto; `Snackbar.MaxToastWidth`/`MinToastWidth`, `MenuAssist.MaxDropDownHeight` and `DialogHost.OverlayOpacity` (0..1) are validated, `TabStripScrollViewer.ScrollStep` must be positive and finite and `Actionbar.SelectionCount` non-negative; `DrawerHost` advances its animation tokens on unload so completions captured before detach no longer raise `DrawerOpened`/`DrawerClosed` on a detached host.

- Tag `v1.42.1` points at `4982fc5`, the Release commit; it was not moved after publication.

## [1.42.0] — 2026-12-28

### Fixed

- Input and focus residuals (round-21 slice 21-A): held-key repeats no longer storm the keyboard paths they were never guarded on: PopupBox F4/Alt+Arrow toggles once per press instead of per repeat tick, and Escape/Delete repeats are ignored in DrawerHost, DialogHost, CrystalDialogBase and the Tag close keys, so a vetoed close is not re-fired at repeat rate (F21-CMP-01, F21-CMP-02). `TagAutomationPeer` now implements the Invoke pattern its Button control type advertises, gated on interactive, visible and enabled, so assistive technology can activate a tag (F21-CMP-03). DrawerHost focus-in revalidates visible/enabled/focusable at dispatch time through the shared FocusRestoreHelper instead of bare Focus/MoveFocus calls (F21-CMP-09). DialogHost close-restore is generation-guarded so a dialog reopened by a DialogClosed handler keeps focus inside the new dialog (F21-ARCH-01), and a permanently unloaded host cancels its pending async show at Input priority instead of stranding the awaiter forever, while a temporary detach that reloads keeps the reload-survival contract (F21-ARCH-06). TreeView pending selection no longer re-hooks its external retry sources from synchronous entries while the tree is detached after unload (the discarded tree stays unrooted and the pending selection rejoins on reload) (F21-ARCH-02); SideNavigation revalidates its unloaded suspension after the awaited WillSelect callback before applying the selection (F21-ARCH-03); and the Actionbar deferred status update is generation-guarded with its pending flag reset on unload (F21-ARCH-07).

- Tag `v1.42.0` points at `ee3b4f5`, the isolated rerun commit on top of Release `4a33316` (the first tag attempt at `4a33316` failed on the net8 SetTheme-only flake at 82.7 ms and was verified unpublished before the tag was recreated); it was not moved after publication.

## [1.41.7] — 2026-12-28

### Fixed

- Supply-chain, upstream-record and documentation accuracy (round-20 slice 20-H): the release SBOM now derives the library licences from the packed nuspec licence expression instead of a hard-coded list, and `tools/verify_release_assets.py` pins every embedded third-party component's licence ids and copyright credits (Lucide ISC+MIT with the Cole Bemis credit, fonts OFL-1.1 with their project authors) so a dropped licence fails verification (F20-UP-01). `docs/UPSTREAM.md` records the upstream package provenance commit `8d1bbec` (unreachable from the pinned base, zero `src/` tree differences), corrects the `Latest` distance to 10 commits, aligns the licence-completion dates, and gains a post-push verification step for baseline-tag moves (F20-UP-02, F20-UP-03, F20-UP-04, F20-UP-07); `NOTICE.md` states the fork `Icons.json` is the vendored snapshot after `trim_icons.py` coordinate rounding, which is the file the SBOM hashes (F20-UP-05); the Templates package now credits only `BIMSoftwareDev` as its author (F20-UP-06). Workflow hardening: the pwsh-parse verifier step runs both suites under `Invoke-Checked` with a bindings-test guard (F20-OPS-01), startup-perf artifacts are asserted per leg in the gates summary instead of vanishing silently (F20-OPS-07), the CI concurrency group is per-event (F20-OPS-08), the vulnerability scan fails closed on unparsed output wording (F20-OPS-09), `nuget.config` joins every setup-dotnet cache key (F20-OPS-05), and runner labels are pinned (`windows-2025`, `ubuntu-24.04`) in ci/publish/gen-locks (F20-OPS-06). Dependabot gains the missing `/tests/Crystal.UI.LogicCore` entry and the root analyzer pin is settled as manual-only by design (F20-OPS-04). Documentation: the hotfix topology is now one executable procedure (fix on the tag branch, cherry-pick to `develop`, full checklist there, tag from `develop`) (F20-PM-03); `docs/SEMVER.md` records that detector counts never label a train (F20-PM-05); the 1.40.0/1.40.1 MIGRATION bullets are errata-corrected for the shipped trace and shadow-token XAML change (F20-PM-06, F20-CON-04); the High Contrast table now matches the scheme (`Border.Muted` exception, `Chart.2`, `Skeleton` to `Control`, the two `#000000` exemptions) (F20-DSGN-03); Light/Dark resolved-value parity is pinned to the 18-key allowlist (F20-DSGN-02); and the English docs are swept to the en-US spelling convention (F20-DOCS-03).

- Tag `v1.41.7` points at `9572953`, the Release commit; it was not moved after publication.

## [1.41.6] — 2026-12-28

### Fixed

- Performance measurement integrity (round-20 slice 20-G): the net48 retained-memory probes now hold the constructed theme/Cards graph alive across the measurement instead of GC-collecting a discarded instance (the delta was vacuous); allocation probes take the minimum of three calls (current-thread for icons, theme builds and Cards, process-wide for the theme switch) and quote the spread in the test summary; the pumped theme-switch worst-of-reps is asserted under a 300 ms tripwire (2x budget) and recorded beside the minima; the round-19 scenarios (full icon set, cold icon search, TreeView cascade) are recorded as PERF.md table rows with recomputed headrooms; the first HighContrast build, the first switch over a populated window, a cache-hit theme build and a 144-DPI Cards resize rep are timed and reported (not asserted); the PERF re-recorder now lives in the repo as `tools/perf_rerecord.py` (parameterized by run id and artifact directory, budgets read from the test constants), and the currency gate counts the Demo and sample projects compiled into the measured legs plus the root `nuget.config` (F20-PERF-01, F20-PERF-02, F20-PERF-03, F20-PERF-05, F20-PERF-06, F20-PERF-07, F20-PERF-08, F20-QA-09).

- Tag `v1.41.6` points at `e62a358`, the Release commit; it was not moved after publication.

## [1.41.5] — 2026-12-28

### Fixed

- Screen-reader announcements and a11y documentation truthfulness (round-20 slice 20-F): `Banner` now cycles its string `Header`/`Content` through empty when it opens, so assistive technology announces the message through its Polite live region instead of relying on the Collapsed-to-Visible flip (F20-A11Y-01). The reduced-motion token split is pinned under test: the five finite `Crystal.Motion.*` durations zero while `ProgressIndeterminate` keeps its value, and the PackIcon spin exception (consumer-driven, not a motion token) is documented as the second keeps-moving case (F20-A11Y-04). `docs/A11Y-FOCUS.md` now matches the templates: the Snackbar close name and the DialogHost copy name are the keys the templates actually bind (`SnackbarCloseCommand`, `DialogCopyText`), the literal-name guard scope is stated honestly with its consumer/label-binding and code-set exceptions named, the omitted DataGrid/ComboBox/PasswordBox names are listed, and the contrast prose counts all 34 non-text pairs in `UI_PAIRS` instead of listing a subset (F20-A11Y-02, F20-A11Y-05).
- `CrystalStrings.SnackbarDismiss` is obsolete in favour of `SnackbarCloseCommand` (removal scheduled for 2.0); the dead localized string no longer reads as the shipped announcer term (round-20 F20-I18N-01).

### Deprecated

- `SnackbarDismiss` (`CrystalStrings.SnackbarDismiss`) is obsolete and was never the term the shipped snackbar close button speaks (it uses `SnackbarCloseCommand`): switch any binding or lookup to `SnackbarCloseCommand` now (removal version 2.0.0, round-20 F20-I18N-01).

- Tag `v1.41.5` points at `611dfa4`, the Release commit; it was not moved after publication.

## [1.41.4] — 2026-12-28

### Fixed

- Demo, sample and template truthfulness (round-20 slice 20-E): the sample clash windows now tell the truth about their data — summary cards and footers compute counts from the same rows the grid shows (export tooltips quote the real total), the clash detail body (schematic caption, pair-card rows, status selection, history line) follows the selected row, and the search Run applies the level and name-filter inputs while unwired inputs are disabled and the detail/rules forms carry demo-only hints (F20-UXW-01, F20-UXW-02, F20-UXW-08). Demo showcases act instead of posing: Actionbar batch buttons run through the wired command (Approve and Delete also clear the selection) with a visible status line, Banner Refresh/Details update the banner, menu items echo through a status line and the advertised Ctrl shortcuts are real key bindings (F20-UXW-03, F20-UXW-04). The demo Refresh button now really recreates the page (cache eviction), the shell persists theme and selected page across restarts, and external-link/copy actions share one guarded path with snackbar feedback instead of a crash risk or a silent swallow (F20-UXW-05, F20-UXW-06, F20-UXW-07). The Revit template emits LangVersion 13 for the revit2027 variant even under combined flags (precedence now matches the guide, with a combined-flag smoke assert), unknown severities render Neutral instead of destructive with the Critical/Minor contract documented on the service and in the generated README, and validation messages say Enter from a single literal feeding status and queue (F20-CON-03, F20-DOCS-02, F20-UXW-09, F20-UXW-10). Demo and sample pin the en-US culture at startup (thread cultures plus Language on the roots) so their English-only scope cannot mix with the OS culture (F20-I18N-02). The README intro now reads three product projects plus tests and template package in all twelve language copies (F20-DOCS-01).

- Tag `v1.41.4` points at `519239e`, the Release commit; it was not moved after publication.

## [1.41.3] — 2026-12-28

### Fixed

- Release tooling and classifier hardening (round-20 slice 20-D): the version bump classifier no longer misses metadata retargets: a changed coerce/change-callback or ContentProperty/TypeConverter segment on an existing member or type is now reported as an addition, so the PATCH gate sees it (F20-CON-01), and an interface gaining an inherited interface is labelled breaking like a member addition (F20-CON-02). CI gate totals are single-sourced: both LogicTests gates derive their expected total from the pinned list instead of duplicated numeric literals in two shells, the per-TFM totals literals are asserted against the pinned lists by `bump_version.py --check`, and the workflow shell-block pins are asserted against the extractor counts (F20-OPS-02, F20-PM-01). The forgiven-gate re-decision triggers are now enforced: from consecutive re-forgiven train #25 or 2027-06-28, a re-forgiven stamp additionally requires a dated trigger-review line (F20-PM-02). The published-stamp probe now covers both package ids (library and Templates), re-probes only the current train, and accepts a CI tag run with a successful pack-publish job as evidence (F20-PM-07). The publish-or-pause record in `docs/RELEASE.md` is refreshed to train #23 with the fact line mechanically checked (F20-PM-04).

- Tag `v1.41.3` points at `fb411a9`, the Release commit; it was not moved after publication.

## [1.41.2] — 2026-12-28


### Fixed

- Detection layer (round-20 slice 20-C): CI coverage gates now floor every large class (not only the aggregate) and fail on stale allowlist entries instead of tolerating them; golden comparison gates delta magnitude (mean-deviation cap and high-delta pixel fraction) on top of the diff-pixel count, and height-drift allowances are priced per case (10px for the TreeView pages including their net10 copies, 0 elsewhere) instead of one global bound; the LogicTests branch floor derives its class set from the LogicCore project links; leg snapshot actuals are cross-checked for agreement when present. Visual coverage widened: page/sample/template goldens now also run on net10 against their own baseline copies, demo pages render in Dark for every view (was 6 of 30), inputs/content scenes join showcase at 150% DPI, disabled/error states render in HighContrast, one demo page renders at narrow width, and CrystalWindow chrome (pin toggle in both states) plus a focused button have goldens. `FrameworkPropertyMetadataOptions` are pinned by a new source inventory test with the snapshot caveat documented in SEMVER.md; test pump helpers are centralized in StaRunner (local DispatcherFrame pumps removed; the measured startup probes keep their single-frame pump as the documented exception).

- Tag `v1.41.2` points at `2194de0`, the Release commit; it was not moved after publication.

## [1.41.1] — 2026-12-28

### Fixed

- Theming engine residuals (round-20 slice 20-B): a retrying `CrystalTheme` initialization no longer strands a registered theme without its scheme (same-instance reapply reinserts the cleared scheme, the published pair resets on retry, and a throwing `IncludeControls` load rolls the flag back); HighContrast palette synthesis refreshes on cache hits when the OS high-contrast colours changed (unchanged entries keep their frozen instances); `ThemeManager.SetTheme` rejects undefined `CrystalThemeVariant` values with `ArgumentOutOfRangeException` instead of rendering Light under a bogus variant and growing the per-variant caches; `SmartHint` proxy subscribe/unsubscribe isolate each event accessor; a failed `SharedResourceDictionary` Source switch restores the previous merged copy at its original index; `DrawerHost` focus restore revalidates at dispatch time through the shared `FocusRestoreHelper` and falls back to the host, matching `DialogHost`. Timeline literals (`KeyTime`/`BeginTime`) and C# literal DP defaults are now pinned by exact inventories, and the keyframe reduced-motion exemption is documented in `docs/A11Y-FOCUS.md`.

- Tag `v1.41.1` points at `d2cd10c`, the Release commit; it was not moved after publication.

## [1.41.0] — 2026-12-28

### Added

- `RelayCommand.RaiseCanExecuteChanged()` raises the global requery so availability changes made outside input events reach bound controls (round-20 F20-CMP-09).

### Changed

- `RelayCommand.Execute` now honors `CanExecute` for direct callers, not only for bound controls (round-20 F20-CMP-09).
- `PopupBox` refuses to open while disabled and closes when disabled while open, matching its automation peer's enabled gate (round-20 F20-CMP-02).
- `Tag` no longer executes its click on Space/Enter key-repeat or with Ctrl held (round-20 F20-CMP-03).
- Snackbar message durations are validated like the queue constructor (positive or `Timeout.InfiniteTimeSpan`); negative values throw `ArgumentOutOfRangeException` instead of silently becoming persistent, and `ActivateDuration`/`DeactivateDuration` reject negative values (round-20 F20-CMP-05).
- `Badge`/`Badged`/`BadgeAssist` `MaxValue` is a literal cap validated to be zero or greater; zero caps every positive number at "0+" and negatives are rejected instead of disabling the cap (round-20 F20-CMP-06).
- `ButtonAssist.UniformCornerRadius` and `SnackbarMessage.ContentMaxHeight` reject NaN, infinite and negative values instead of propagating them into layout; `DoubleToCornerRadiusConverter` sanitizes non-finite binding results to a zero radius (round-20 F20-CMP-07).
- The ComboBox clear-search command honors the same enabled/readonly gating as the clear command (round-20 F20-CMP-08).

### Fixed

- TreeView deferred cascading check no longer replays `CheckCommand` per descendant when containers generate; the originating cascade still executes it once, and the pending-cascade generator handler is now unsubscribed when the pending state clears (round-20 F20-CMP-01, F20-CMP-11).
- Pending-selection and NavigationRail icon retries queued before unload no longer act or re-hook external sources after unload, while never-loaded hosts keep their queued retries (round-20 F20-ARCH-01, F20-ARCH-02); an already-armed absent TreeView selection no longer recounts realized containers on every layout pass (round-20 F20-PERF-04).
- `TreeItemsCollapseDecorator` suppression resets are generation-guarded so an earlier queued reset cannot disarm a later recycle's suppression (round-20 F20-ARCH-08).
- `DialogHost` focus-in retry stays armed across a visibility toggle of the popup target and unsubscribes the target actually subscribed on close (round-20 F20-CMP-10).
- Gate totals now 742 net8.0-windows / 690 net10.0-windows / 667 net48, LogicTests 73; the snapshot-only inventory pin moved 195 to 192 because the new tests now reference `BadgeAssist`, `Badged` and `RelayCommand`; the PERF table was re-recorded from run 52297884015.

- Tag `v1.41.0` points at `e77d95e`, the Release commit; it was not moved after publication.

## [1.40.1] — 2026-12-28

### Added

- High Contrast visual-regression goldens: the `showcase`, `inputs` and `content` scenes now also render in High Contrast (15 scene cases per test leg, baselines in `VisualBaselines` and `VisualBaselines/net10`), so an HC-only visual regression is caught (round-19 F19-DSGN-01).
- The High Contrast palette synthesis now traces once per process (`Trace.TraceWarning` when the first HC theme is built), so the system-colour collapse of `Crystal.Brush.Palette.*` hues is discoverable at runtime instead of silent (round-19 F19-DSGN-03).

### Changed

- `CrystalTheme.RefreshMotionDurations` documentation and `docs/A11Y-FOCUS.md` (step 5) now state that already-created controls keep their animated durations after the OS animation setting changes and must be re-created (visual tree rebuild or theme re-apply) to pick the change up (round-19 F19-DSGN-02).
- The `CrystalThemeKeys` classification table now lists the nested `Left` (8), `Top` (7), `Right` (7) and `Bottom` (7) counts and the 90 runtime-generated palette brushes, reconciling the documented counts to the pinned total of 517 (round-19 F19-DSGN-04).
- Documentation and governance records of round 19 slice 19-D: labelling errata and worked MINOR examples in the release checklist (F19-PM-01/02), a conscious stamp-gate re-decision with revisit triggers (F19-PM-03), the pre-push annotated-tag verification step (F19-PM-04), the hotfix path rewritten for newest-only support (F19-PM-05), revisit triggers for the solo/unsigned maintainer risk and the immutable-releases migration (F19-PM-06), a manual-pass log and matched claims scope in `docs/A11Y-FOCUS.md` (F19-A11Y-02), the demo/sample English-only scope statement (F19-A11Y-05), the upstream `Latest` anomaly and the licence-completion basis (F19-UP-02/03) in `docs/UPSTREAM.md` and `NOTICE.md`, and the collision disclosure carried until first publish (F19-UP-01). The manual Windows accessibility pass itself remains a human action on a Windows machine; until it is recorded in the log, Snackbar announcement and real-scheme High Contrast legibility stay unverified by hand.
- Gate totals now 721 net8.0-windows / 669 net10.0-windows / 646 net48, LogicTests 73; the PERF table was re-recorded from run 52288330707.

- Tag `v1.40.1` points at `a996294`, the Release commit; it was not moved after publication.

## [1.40.0] — 2026-12-28

### Changed

- README translation sync (round-19 F19-DOCS-01/02/03, F19-I18N-01): all 11 localized READMEs gained the missing Key-features tail (Revit plugins, High Contrast and 21 languages), the "Why a fork?" paragraph and the toolkit comparison table, and the audit-round index now runs through round 19 in every language; the stale quick-start sentence that installed the upstream `Crystal.UI` package is gone, leaving only the fork's `BIMSoftwareDev.Crystal.UI`. Three structural pins in `ReadmeLocalizationTests` (fork package-id mentions, Key-features bullet count plus comparison-table presence, audit-round link count) keep the translations from drifting again.
- Template variants (round-19 F19-CON-01/02/04/07): the shipped template surfaces no longer claim the default .NET 10 build targets Revit 2027 (it compiles against the 2025.4.60 API for the 2025.5/2026.5 hosts; Revit 2027 is the revit2027 variant), `revit2027` carries the same build-checked-not-executed caveat as the net48/net8 variants in the guide and the generated README, the `.addin` comment names the net8 hosts, and generated projects use `LangVersion` 12 for the net8/net48 (Revit 2024) variants so the .NET 8 SDK suffices for them.
- Template packaging lead (round-19 F19-CON-03): the packaged templates README now leads with the not-on-nuget.org notice and the source-checkout install form, like the guide, instead of the package install command that answers "package not found".
- Generated NuGet README guard (round-19 F19-I18N-02): `tools/gen_nuget_readme.py --check` now also asserts that every rewritten blob/raw target exists on the `main` branch, so the readme nuget.org shows cannot link to files that only exist on develop.
- Demo wiring (round-19 F19-UXW-01/02/06): the demo header Refresh button re-selects the current page, Documentation opens the documentation index, and the command-less Settings button was removed; the GitHub button's accessible name is now its visible label ("GitHub repository") instead of the raw URL; the TreeView trailing "Advanced" buttons announce their file name and post their action through the view-model, and "Add a file" is bound to a command.
- Sample detail flow (round-19 F19-CON-05/06): the clash detail card now opens for the selected grid row (severity/status tags, pair-card headers and ElementId lines follow the row) instead of always showing the first C-012 card, and the sample README names the current "Minor" soft severity.

### Fixed

- Template validation copy (round-19 F19-UXW-04): the en-US template messages use a single space in "different sets" and American "millimeters".
- Dialog defaults documented (round-19 F19-UXW-07): `DialogHostControlOptions.AcceptButtonLabel`/`RejectButtonLabel` document that the localized Accept/Reject defaults are placeholder verbs consumers should replace with specific action labels.
- Design pins (round-19 F19-DSGN-05/06): the 13 literal CornerRadius sites that bypass the BaseRadius scale are pinned as an exact inventory by `CornerRadiusLiteralTests`, and the HighContrast shadow effects now reference the `Crystal.Shadow.Color` token they sit beside (still fully transparent, so rendered output is unchanged).

- Tag `v1.40.0` points at `7ae2f4b`, the Release commit plus two release-fix commits; it was not moved after publication.

## [1.39.0] — 2026-12-28

### Changed

- Icon geometry cache bounded (round-19 F19-PERF-03): `PackIconDataFactory` keeps at most 512 parsed geometries in an LRU cache instead of retaining every kind ever shown for the process lifetime; an evicted kind transparently re-parses on next use, and the parse clone is retained because `Geometry.Parse` returns a `StreamGeometry` that rejects property sets such as the flip transform.
- Shadow mask sizes device-pixel quantized (round-19 F19-PERF-05): the shadow opacity mask cache key and built rectangle round width/height to whole device pixels, so sub-pixel size changes during a drag reuse the cached mask instead of rebuilding per frame; the rendered difference stays under half a device pixel under the blur.
- Release pipeline hardening (round-19 F19-OPS-01..04): SBOM generation resolves every dependency version through the restored assets graph (a nuspec version is a minimum range, not an exact pin) and maps compound licence expressions explicitly, failing closed instead of shipping licence-less; the pack-release job re-asserts the exact four-file asset set after download before attesting; the pack-build job no longer uses the setup-dotnet cache on the release path; the publish job checkout does not persist credentials.
- CI gates strengthened (round-19 F19-QA-02/F19-QA-07/F19-OPS-07): per-TFM branch-coverage floors (0.36/0.31/0.29) beside the line floors, a zero-hit class inventory allowlist, and a Linux branch-coverage gate over the pure-logic classes (now compiled in the `Crystal.UI.LogicCore` library so the collector can instrument them); TemplateHost compiles the full template including the Revit-facing sources against the reference-only Revit API packages, and CodeQL runs the security-extended queries over them.

### Fixed

- Snapshot metadata pinning (round-19 F19-QA-01/F19-QA-06): the public-API snapshot generator now records dependency-property changed/coerce callbacks, type `ContentProperty`/`TypeConverter` attributes, core-library interfaces in lineage, operators, explicit implementations, indexers and nested-generic headers; the version classifier strips the metadata segments and whole-segment label gains when labelling breaks.
- Startup budgets cover every leg (round-19 F19-QA-04/F19-PERF-04/F19-PERF-06): net48 asserts retained-memory deltas where the allocation API does not exist, the cold icon-search index build and full icon-set materialization carry their own budgets, and the window budget is capped at half the absolute ceiling as well as half the theme build.

- Tag `v1.39.0` points at `a7efeca`, the Release commit; it was not moved after publication. (The Release commit was amended once before tagging (`e0b4a60` -> `a7efeca`) to fix the checker fixture stamp targets; no tag move occurred.)

## [1.38.0] — 2026-12-28

### Added

- Localized Banner peer name (round-19 F19-I18N-03): a new `Banner.NameFormat` string key ships in all 21 cultures (French: `"{0} : {1}"`, Japanese and Chinese: the fullwidth colon, every other culture: `"{0}: {1}"`), and the Banner automation peer composes its default name through `CrystalStrings.BannerNameFormat` under the current UI culture instead of a hard-coded colon.

### Changed

- Decorative icon peers (round-19 F19-A11Y-01/F19-A11Y-04): the PackIcon, PackIconContainer and Logo automation peers no longer announce their kind name by default; they are silent (not control elements) until an automation name is set explicitly. Name the instances that must stay informative.
- Snackbar close text unified (round-19 F19-UXW-03/F19-UXW-05): the close button's automation name and its new default tooltip both read the `SnackbarCloseCommand` string ("Close snackbar" in the neutral culture; the tooltip was empty by default and the name used the Dismiss wording). The ComboBox clear buttons gained tooltips matching their automation names.
- Input coercion (round-19 F19-CMP-02/F19-CMP-04): `PackIcon.SpinDuration` and its PackIconContainer twin clamp into the documented 0.05-3600 second range and reject non-finite values; Badge `CornerRadius` components are sanitized (negative, NaN and infinite components become 0) instead of reaching the renderer unchecked.
- PopupBox and TreeView behaviour (round-19 F19-CMP-03/F19-CMP-05, F19-PERF-01/F19-PERF-02): switching `PopupMode` while the popup is open reconciles mouse capture (taken in Click mode, released otherwise) and no longer closes the popup through the synthetic capture loss or hover leave; the checkbox-cascade reentrancy guard is per-tree, so a reentrant cascade in another tree is no longer dropped; the pending-selection retry skips its realized-tree walk on layout passes while the frontier is exhausted (collection and generator signals still drive fresh passes), and the cascade is measured against a 750 ms budget.
- Lifecycle hardening (round-19 F19-ARCH-01..06): a theme switch whose rollback partially failed repairs the still-committed variant on the next same-variant `SetTheme`; SideNavigation applies item changes made while unloaded when it reloads; `NoScrollingBehaviour` detaches cleanly when turned off; a NavigationRail retry scheduled before unload no longer fires after it; SmartHint tolerates proxies whose members throw and never disposes an externally supplied proxy.
- DialogHost focus restore (round-19 F19-A11Y-03): the invoker's focus is restored only when it is visible, enabled and focusable and the focus call succeeds at dispatch time; otherwise the host itself takes focus instead of focus vanishing into a dead element.

### Deprecated

- `ExpanderAssist.IsAnimated` (`IsAnimatedProperty`, `GetIsAnimated`, `SetIsAnimated`) and `ExpanderAssist.AnimationDuration` (`AnimationDurationProperty`, `GetAnimationDuration`, `SetAnimationDuration`) are obsolete and never had an observable effect: the expander template always animated from the `Crystal.Motion.*` theme tokens, so the supported migration is removing uses now (removal version 2.0.0) and tuning motion at theme level via the `Crystal.Motion` tokens.

### Fixed

- Tag `v1.38.0` points at `87b9c91`, the Release commit; it was not moved after publication.

## [1.37.3] — 2026-12-28

### Changed

- Release integrity (round-18 F18-OPS-01/03/04/05/06): the Confirm step now forgives only a proven missing NuGet key — an empty or unknown push outcome fails closed instead of passing silently, and the recorded reason is written exactly once per exit — the SBOM generated-dependency derivation is pinned to its exact present shape (3 RevitApiVersions, 7 entries, the fixed id set) instead of a >=3 floor, the manual publish workflow attestation-verifies the SBOM alongside the packages, the push-only publish job pins its SDK through global.json like the pack build, and docs/RELEASE.md documents the immutable-releases setting (currently off by deliberate choice because the digest-checked --clobber rerun path needs a mutable release) with the owner-toggle migration steps.
- Fault isolation and lifecycle hardening (round-18 F18-ARCH-03/04/05/06/07, F18-CMP-05/06): hint-proxy builders that throw are traced and skipped instead of breaking hint behaviour process-wide from template code; the pending-theme slot is published with a CAS loop and reconciled after the in-flight release so a late coalesced request is not lost or applied stale by the next call, and a pending request discarded by a failed switch is traced; accordion group registration is lazy (a never-loaded expander never enters the group map) and peer collapse iterates a snapshot so a handler clearing its own group mid-collapse cannot disturb the loop; the PopupBox template-swap window is no longer misclassified as a partless template (a deferred open survives until the new template applies and Expand() does not throw); the TreeView pending-selection retry hook unsubscribes detached ItemsSources and generators when the replacement-source fresh pass is consumed.
- Banner close semantics and peer names (round-18 F18-CMP-08/09): a binding-driven IsOpen=false close now executes CloseCommand after the Closing veto (when the command can execute) before Closed raises, matching the side effects of Close(), which still refuses the close when the command cannot execute and executes it exactly once; Tag and Banner automation names fall back to TextBlock content/header text, and the Banner peer composes header and content before deferring to the base name fallback.
- Theme-key documentation (round-18 F18-DSGN-05/07/08): CrystalThemeKeys carries a classification table (where each nested class keys are defined, with per-class const counts pinned by a test), the High Contrast parity filter that exempted palette keys is removed so HC parity covers the full brush/shadow set, the two font-size naming generations and their alias groups are documented in Metrics.xaml with the equalities pinned by a test, and the RTL section also states that PackIcon mirrors only manually via Flip and that the directional margin tokens are physical.
- Template variant contract (round-18 F18-CON-01): the default template variant is documented as the 2025.5/2026.5 point-release build (compiled against the 2025.4.60 API) in the guide, the template README, the template.json symbol description and the default .addin comment; Revit 2027 uses the --revit2027 variant, and the --net8 forward-compatibility claim is scoped to build-checked in CI.

### Fixed

- Contrast audit pinning (round-18 F18-DSGN-06): tools/contrast_audit.py now fails when a new pair enters the WARN headroom band or the paired/exempt counts drift from the pinned per-scheme counts, instead of only printing the drift.
- Upstream record (round-18 F18-UP-01): docs/UPSTREAM.md last-checked date refreshed to 2026-12-28 (upstream re-verified by ls-remote at the db199fad3ea3 baseline, zero drift). The NuGet name-collision disclosure (F18-UP-02) stands until the fork id first publishes.
- Tag `v1.37.3` points at `921ce9e` — moved twice from the Release commit `80eac36`: first to `813df62` after tag run 52246519955 failed in pack-publish Setup .NET (the job had no checkout for global.json; the incomplete GitHub Release was deleted before the move), then to `921ce9e` after tag run 52247419815 failed only the PERF currency check (the checkout lines are a measurement input; no GitHub Release existed at that move). The first move also recreated the tag lightweight by mistake, which tag run 52248126306 caught; the tag was recreated annotated at the same commit `921ce9e` before the final green tag run 52248760881.

## [1.37.2] — 2026-12-28

### Changed

- Template wording unified (round-18 F18-UXW-03/F18-UXW-08): a cancelled search now reads the same Status from both entry paths (the queue-removal path used the short fragment "Clash search cancelled" before; both now read "Clash search cancelled — no results were updated."), the already-running and Revit-busy warning snackbars are two sentences matching their Status lines, the results window title is plain "Clash search results", the no-subscriber rescan fallback reads "Reopen the search from the clash pane.", and the sets-must-differ message reads "must be different sets" instead of the coined "clashed against itself".
- Soft-clash severity renamed (round-18 F18-UXW-05): the grade is now "Minor" instead of "Needs review" in the template stub, the sample data and windows and the demo rules editor — update code matching on the old string. The sample detail window's "New" status tag is now Neutral, matching every results-grid status tag (it was Destructive red beside Critical).
- Localization recipe (round-18 F18-I18N-01): docs/LOCALIZATION.md and the template README now set the root element's `Language` alongside the thread cultures, because WPF takes converter culture from the element Language (en-US by default) — bound numeric strings in comma-decimal cultures parse as documented only when both are set; a realized fact pins the journey.
- README quick-start (round-18 F18-CON-03): the not-on-nuget.org-yet note now leads the install step instead of following the `dotnet add package` command that answers "not found" today; the 11 translated READMEs gained the install sentence and the 1.1.0 migration-notes mention (round-18 F18-I18N-03), pinned by a new count fact.
- Sample previews (round-18 F18-CON-02) draw the by-default window pin button the live sample windows show (plus re-rendered screenshots), and the demo Input hints are complete phrases instead of ellipsis fragments (round-18 F18-UXW-07: "Inset background", "Filled — no border", "Transparent — no fill"); the multi-line TextBox sections settle on one prose name.
- Docs accuracy (round-18 F18-UXW-02/F18-UXW-06/F18-DOCS-04): A11Y-FOCUS narrates the pin's constant "Pin window" name with its toggle state (tooltips "Keep on top"/"Remove from top") and the Banner close row names `Banner.Close`; shared button names are quoted en-US (minimize/maximize) across A11Y-FOCUS, REVIT-PLUGIN and LOCALIZATION.
- Localization guide (round-18 F18-I18N-02/F18-I18N-05): the standalone PackIcon/PackIconContainer peer-name fallback (the English kind identifier in every culture) is now the documented exception to localized accessibility names in both guides — peer output itself is unchanged, and any change is a separate a11y-reviewed slice; the RTL section enumerates the surfaces that do follow FlowDirection (TextBox parts, ResizeGrip, popup placement) against the non-mirrored chrome.
- Release hygiene (round-18 F18-PM-02/F18-PM-03/F18-PM-04/F18-DOCS-02): the 1.31.0 waiver sits in chronological order in docs/RELEASE.md, the numbered release checklist now carries the publish-or-pause step before tagging, and the [1.36.0]/[1.37.0] entries record their tag targets (`06003dc` / `72e5ed5`, neither moved).

### Fixed

- Obsolete converters (round-18 F18-I18N-04): MathConverter and BrushOpacityConverter parse operands with TryParse (binding culture for the value, invariant for the parameter) and return Binding.DoNothing for null, non-numeric, overflowing (for example "1e999") or non-finite operands instead of throwing Format/Overflow exceptions or silently producing an invisible brush.
- Tag `v1.37.2` points at `c94ef95`, the Release commit; it was not moved after publication (round-18 F18-PM-04).

## [1.37.1] — 2026-12-28

### Changed

- Guard inventories now pin literal sites (file|line|value) instead of per-file counts for CornerRadius, KeyTime and the new Duration="0" inventory; PackIcon Width/Height fixed boxes are pinned per site, and the icon-size guard now covers literal Size on PackIcon elements in every theme file (the menu chevron is tokenized to Crystal.Icon.Size.Xs) (round-18 F18-DSGN-01/04).
- Token liveness is generalized to every Metrics key: the thirteen demo-only keys are pinned in both directions (a library consumer or a lost demo consumer fails), and {StaticResource Crystal.Radius.*} use in templates is banned (round-18 F18-DSGN-02/03).
- The coverage floors are ratcheted from 57.0/52.0/52.5 % to 60.0/57.0/56.5 % (recorded-minus-~3 points), and the release checker now asserts the floors stay within five points under the recorded coverage (round-18 F18-PERF-02).

### Fixed

- Visual goldens: views/input (light and dark) and docs/4.png are refreshed to the current render (helper text matches the source again), and golden actuals are now always written into CI artifacts so within-tolerance drift can be probed instead of passing silently; the compare tolerance itself is unchanged after the probe (round-18 F18-QA-01).
- Release checker: the three remaining first-match PERF budget lookups (theme, icons, window rows) are fail-closed on zero or duplicate rows (round-18 F18-PERF-03).
- Workflow gates: pwsh/bash extraction now globs every workflow file (pins unchanged at 41/11), the net48 template smoke asserts the exact output dll set instead of presence only, and both SHA-512 local-artifact bindings gained committed offline replay tests (round-18 F18-OPS-02/07, F18-CON-04).
- Realized facts strengthened: the accordion sweep fact now asserts the deferred-collection intermediate state and a collected-target precondition on every leg, and the Banner live-region fact realizes through a shown window instead of the style-fallback path (round-18 F18-QA-02/04).

## [1.37.0] — 2026-12-27

### Added

- `CrystalStrings.BannerClose` (`Banner.Close` in all 21 languages): the Banner close button now speaks its own automation name instead of reusing the dialog close string (round-18 F18-A11Y-02).

### Changed

- Fault isolation completed on the remaining close/toggle paths (round-18 F18-CMP-01..04): a throwing `CanExecute` is traced and reads as refusal instead of escaping the close, PopupBox toggle/transition raises and the SideNavigation WillSelect stage are isolated per stage, and Badge, SnackbarMessage, TreeViewAssist and DataGridAssist raises and commands are traced so processing continues.
- The Snackbar polite live region is scoped to the message text stack; the icon, action and close controls stay outside it (round-18 F18-A11Y-01).

### Fixed

- Theme switching (round-18 F18-ARCH-01/02): the shared fallback theme is now constructed register-only so it cannot clobber a coalesced pending switch with the outgoing variant, and a failed repair of a mid-switch-registered theme is retried at the next `SetTheme` call — even for the already-active variant — instead of stranding that theme on the outgoing variant.
- DialogHost (round-18 F18-CMP-07): a reentrant `session.Close(result)` during Closing dispatch now wins as the dialog result instead of being silently discarded; a parameterless cooperative close still keeps the outer result.
- Tag `v1.37.0` points at `72e5ed5`, the Release commit; it was not moved after publication (round-18 F18-PM-04).

## [1.36.0] — 2026-12-27

### Changed

- PackIcon glyph sizes are now driven by the `Crystal.Icon.Size.*` tokens (round-17 F17-DSGN-01): overriding a token re-sizes glyph and container together, so the theme-key values of `Crystal.PackIcon.Xs/Sm/Md/Lg/Xl` now reference the tokens instead of literals. This consumer-visible propagation is why the release is a MINOR.
- Banner's polite live region is scoped to its content grid instead of the whole subtree including the close button (round-17 F17-A11Y-03), repeated theme applies with an unchanged OS animation setting no longer rewrite the five motion-duration keys (F17-PERF-01), hint-proxy lookups read a lock-free copy-on-write snapshot (F17-PERF-02), and dead accordion groups are swept on unload and whenever the group map is touched (F17-ARCH-02).

### Fixed

- Guard corrections (round-17 slice 17-D): the icon-size guard walks parsed XAML and compares numerically (F17-DSGN-02), `Crystal.Spacing.*` gained the same liveness guard as margins (F17-DSGN-03), the English-only scan covers every non-binary file including extensionless ones (F17-QA-01), the PERF checker now verifies the Theme build Dark allocation row, fails on duplicate row markers and binds the 750 ms treeview ceiling (F17-PERF-03), the geometry perf test honours trimmed-icon builds (F17-PERF-04), and the treeview settle measurement asserts a layout pass actually ran (F17-PERF-05).
- Accessibility evidence and docs (round-17 slice 17-D): a realized fact pins caption/pin keyboard reachability and Space toggling `Topmost` (F17-A11Y-01), the High Contrast doc now states the exact pinned mappings (F17-A11Y-02), the CI summary labels `notExecuted` correctly (F17-QA-02), PERF.md describes the process-wide LRU snapshot cache with its depth bound (F17-ARCH-04), the Revit guide documents `CrystalDialogs.DefaultOwnerHandle` for modal dialogs (F17-CON-01, pinned in `RevitPluginGuideTests`), and NOTICE lists the byte-identical font copies with their md5s (F17-UP-01).
- Tag `v1.36.0` points at `06003dc` — one checker-test fix (`tools/test_bump_version.py`) after the Release commit `99db693`; the library tree is identical and the tag did not move after publication (round-18 F18-PM-04).

## [1.35.2] — 2026-12-27

### Changed

- README demo screenshots (`docs/1.png`..`docs/6.png`) regenerated from the current demo goldens behind a byte-parity guard (`ReadmeScreenshotParityTests`), so the hero picture shows the fork package id `BIMSoftwareDev.Crystal.UI`, the fork repository and the three target frameworks instead of the stale upstream render (round-17 F17-UXW-01/F17-UXW-02).
- Sample HTML previews and screenshots corrected to mirror the live windows: invented theme swatches and gear buttons removed from windows without right commands (the search window's gear is titled "Rule settings" as in XAML), the results grid is back to seven plain-text severity columns, the rules preview docks its banner at the bottom with Add rule in the header row and title-case run-history tags without invented avatars, and the detail pair cards use the live `A · Cast-in-place wall 300` / `B · Drainage pipe Ø 110` headers with the ElementId line in the body and a flat rectangle schematic (round-17 F17-UXW-03..07); the sample README fidelity sentence now enumerates the mirrored chrome, columns and ordering (F17-UXW-06).
- Docs index links the round-16 and round-17 audit reports behind an every-root-document guard (`DocsIndexTests`); the localization recipe's add-a-language step now names the copy-guard `allowList` entry a new satellite needs (round-17 F17-DOCS-01/F17-I18N-03).

### Fixed

- Demo Input hint shortened so it renders in full instead of clipping mid-word, and the DialogHost demo hint gains its final period (round-17 F17-UXW-08).
- Translation defects fixed: Polish `Window.UnpinToolTip` spelling, the Japanese README round averages and spellings, and the English "and" left in seven translated READMEs (round-17 F17-I18N-04).
- Guide and template corrections: one consistent `CrystalTheme` cost wording (tens of milliseconds on every leg, see PERF.md), `System.Numerics.Vectors.dll` added to the net48 copy list in the template README and the CI required list, the porting recipe extended with the 1.34.0 seams and files, the busy-state paragraph now attributes phase-2 completion to the view model's dispatcher, and guide §1 states the unpublished library package and the `LocalFeed` step where a first-time reader needs them (round-17 F17-CON-02..06).

## [1.35.1] — 2026-12-27

### Changed

- Publish and SBOM integrity gates (round-17 F17-OPS-01/02/03): the manual publish confirm now binds the attested local artifact SHA-512 on every run (the round-16 binding sat dead inside the mismatch branch; replay-verified to fail with an empty `artifacts/` and pass with a matching copy); the SBOM template-graph derivation fails closed on a missing or malformed version and asserts a derived-count floor instead of attesting a versionless or silently shrunk graph; all workflow bash run blocks are now syntax-checked in CI (`bash -n`, pin 11) alongside the PowerShell parse gate (pin 41), and the publish asset verifier moved to `tools/verify_release_assets.py` with its own offline test suite.
- Release checker execution coverage (round-17 F17-PM-03/04/06): `tools/test_bump_version.py` now executes `check()` end-to-end on a cloned fixture tree (valid 1.36.0 pass, missing-waiver, short-MIGRATION-bullet and undated-section failures; 53 tests total); an undated current-version CHANGELOG section now fails `--check` instead of disabling the summary and pending-notes gates; newly deprecated members must state a removal version in their `### Deprecated` bullet, the 2.0 inventory carries a deprecated-since version per entry, and a MAJOR removal is refused when fewer than two MINOR trains elapsed since the first deprecation.

### Fixed

- Generated Revit plugin template warning (round-17 F17-CON-07): `ClashSearchHandler._disposed` is now accessed only through `Volatile.Read`/`Volatile.Write` (the `volatile` modifier itself caused CS0420 on the by-ref write), so generated projects build without the template's own warning. Regenerate the plugin project or port the declaration and read lines.
- Release record completed (round-17 F17-PM-05): the `[1.34.0]` and `[1.35.0]` CHANGELOG sections now record their pre-publication tag moves as `docs/RELEASE.md` requires, alongside the round-report entries.

Gate totals 634/583/560, LogicTests 66. PERF re-recorded from run 52137318091 (coverage 63.7/59.8/59.3; headrooms icons 2.8×, theme 2.1×, window 7.6×, cards-create 4.1×, cards-resize 2.4×, theme-switch 1.2×, geometry 11.4×, show 7.5×, treeview-settle 8.8×). Tag `v1.35.1` was moved `9576ce2` before any GitHub Release existed (first tag run 52141168264 failed in Pack: the checker's git-show decoding followed the locale encoding in the pack job, so BOM-carrying scheme files fingerprinted empty; fixed by explicit utf-8-sig decoding) - the shipped packages come from the moved tag.

## [1.35.0] — 2026-12-27

### Changed

- PopupBox initial open state survives realization (round-17 F17-CMP-01/04): setting `IsPopupOpen=true` before the template is applied no longer reverts when `PART_Popup` exists; a genuinely partless template (known-missing discriminator) still reverts the open state without open/close events, and reapplying a partless template while open reverts too.
- TreeView pending selection after ItemsSource replacement (round-17 F17-CMP-02): replacing `ItemsSource` while the armed absent-selection latch is exhausted earns a fresh frontier pass once the new source root containers are generated, instead of staying latched against the old source until the next collection change.
- Themes registered during a switch (round-17 F17-ARCH-01/03): a `CrystalTheme` constructed and registered from a consumer callback mid-swap (for example during DynamicResource re-resolution) is repaired to the committed variant after the switch instead of staying on the outgoing one; nested switching settles within a bounded number of coalesced rounds (traced if it does not), and the pending-theme holder is race-free.
- Release checker errata and theme-value scope (round-17 F17-PM-01/02): in 1.x the `### Breaking (errata)` subsection may carry only removed theme keys, so a public-API break can no longer be waived by the errata heading, and theme-key value changes (not just additions/removals) now fail PATCH classification. Five new classifier unit tests (46 total). No public API change; the snapshot is unchanged.

### Fixed

- Close-path fault isolation completed (round-17 F17-CMP-03): Actionbar dismiss (close command execution and `Dismissed`/`Opened`/`Closed` raises), Tag `Click`/`Selected`/`Unselected` raises and command execution, and Snackbar activation events can no longer escape throwing subscriber or command faults; faults are traced and the state change always completes.
- CrystalWindow banner configure ordering (round-17 F17-CMP-05): the new banner configure callback now runs before the previous banner completion callback fires, so a throwing configure leaves the previous banner displayed with its callback still armed instead of completing it.
- Converter culture contract (round-17 F17-I18N-01/02): `MathConverter` and `BrushOpacityConverter` parse their XAML-authored `ConverterParameter` invariantly, so `0.5` means one half in comma-decimal cultures too, while bound values keep the binding culture; `docs/LOCALIZATION.md` now documents that WPF supplies the element `Language` culture (en-US by default) and the library never overrides it.

Gate totals 634/583/560, LogicTests 66. PERF re-recorded from run 52132080169 (coverage 63.7/59.7/59.3; headrooms icons 2.6×, theme 2.0×, window 4.9×, cards-create 3.8×, cards-resize 2.3×, theme-switch 1.2×, geometry 11.4×, show 5.7×, treeview-settle 8.3×). Tag `v1.35.0` was moved `461bd9f` -> `0d1ff9d` before any GitHub Release existed (first tag run 52133451424 failed in Pack on SBOM file licences; attempt 1 also hit the theme-switch flake at SetTheme-only 77.3/84.3 ms) - the shipped packages come from the moved tag.

## [1.34.0] — 2026-12-27

### Added

- New icon-size theme tokens `Crystal.Icon.Size.Xxs` (11), `Crystal.Icon.Size.Lg` (20) and `Crystal.Icon.Size.Xl` (24) with `CrystalThemeKeys.Sizes.IconSizeXxs` / `IconSizeLg` / `IconSizeXl` constants (round-16 F16-DSGN-03); the PackIcon, Tag and Actionbar literal icon sizes now consume them (including `LeadingIconSize` via the matching `Crystal.Icon.Size.Xs` token). Snapshot additions only; nothing removed.
- `HintProxyFabric.UnregisterBuilder` (round-16 F16-ARCH-10) removes one previously registered builder pair (the same delegates passed to `RegisterBuilder`). Snapshot addition only; nothing removed.

### Changed

- Theme affinity is fail-loud (round-16 F16-ARCH-02): `CrystalTheme` captures its owning dispatcher on first initialization, and the variant/include-controls setters throw `InvalidOperationException` when called from any other dispatcher instead of silently no-oping (the applied snapshot is published atomically, so readers never observe a half-switched theme). Code that configured a theme off the UI thread must marshal to the owning dispatcher.
- Theme switching coalesces nested requests (round-16 F16-ARCH-03/04/14): a `ThemeManager.SetTheme` call made re-entrantly from a ThemeChanged handler no longer recurses — the newest pending request applies once after the outer switch's notifications, as ordered (old, new) pairs — and throwing subscribers are traced instead of escaping the switch.
- `CrystalStrings.Get` throws on misuse (round-16 F16-I18N-03): whitespace keys raise `ArgumentException` and missing keys raise `InvalidOperationException` (previously a debug assertion and the key echoed back as its own text). Code relying on the echo fallback must register the key.
- SharedResourceDictionary cache is process-wide LRU (round-16 F16-ARCH-05/06): dictionary snapshots are shared across dispatchers with bounded least-recently-used eviction, and merged-dictionary copying is depth-bounded (256) into the existing rollback. HintProxy builders now run outside the registry lock, exact-duplicate registrations are ignored, and registration is capped at 64 builders (round-16 F16-ARCH-10).
- Numeric converters follow the binding culture (round-16 F16-I18N-05): `MathConverter` and `BrushOpacityConverter` convert through the culture WPF supplies for the target instead of always using the invariant culture.
- Generated Revit plugin template (round-16 F16-ARCH-07/13, F16-UXW-07/10): the search handler is now an instance owned by `PluginApplication` (created via the UI dispatcher, cleared at teardown together with the trace listener and the default-owner/main-window handles), the pane ViewModel accepts an injectable scan service (defaulting to the simulated one), and every Status line is the first sentence of its Snackbar announcement — failed and cancelled outcomes state that no results were updated, and the success status now matches the snackbar including the simulated-results suffix. Regenerate the plugin project or port the handler-construction and Status lines.
- SBOM and release verification hardened (round-16 F16-OPS-01..05, F16-UP-03): ranged dependency versions resolve to exact pins from `project.assets.json` before purls are built, licence-less, unmappable or mismatched components fail the pack step instead of shipping unlicensed, the generated-project graph is derived from the template csproj (every non-library package reference, licence table pinned), embedded Icons/fonts hashes are verified for every TFM, the SBOM metadata component carries a distinct `root-component` bom-ref, the publication confirm binds the attested local artifact hash (not only the nuget.org sidecar), and the PowerShell-parse gate now covers `codeql.yml` (pin 40).

### Fixed

- Palette step direction is test-enforced (round-16 F16-DSGN-04/05): both palette files document the luminance direction rule, `ThemeTokenParityTests` assert it for all 28 families per scheme, and the contrast audit now covers Dark (223/223 pairs both schemes) and warns on thin headroom instead of only gating Light.
- Preview and screenshot fidelity (round-16 F16-UXW-01..04): the sample previews, composites and rendered screenshots now match the live XAML tooltips verbatim, the canonical window titles and the actual button states (including the demo-only simulated-results disclosure), and the README screenshot alt texts name the actual demo pages, sample windows and composites in all 12 READMEs.
- Provenance honesty (round-16 F16-UP-01/08/09, F16-I18N-01): NOTICE.md documents the manual Lucide snapshot procedure and the Feather-derived component rationale, UPSTREAM.md records the license completion, a missing icon now traces a one-time warning instead of rendering nothing silently, and the deferred template-localization decision is reaffirmed with a review date in the localization docs.

Gate totals 622/571/548, LogicTests 66. PERF re-recorded from run 52088619922 (coverage 63.3/59.3/58.7; headrooms icons 2.4×, theme 2.9×, window 8.5×, cards-create 3.9×, cards-resize 2.6×, theme-switch 1.7×, geometry 8.3×, show 5.1×, treeview-settle 11.1×). Tag `v1.34.0` was moved `c80352f` -> `baab71b` before any GitHub Release existed (first tag run 52090212827 failed in SBOM with empty generated ids) - the shipped packages come from the moved tag.

## [1.33.1] — 2026-12-27

### Changed

- Release checker hardened (round-16 F16-PM-01..10, F16-DOCS-06): `--check` now enforces the single-step rule against the previous release and requires stamps for every MINOR train 1.19.0..current; `published` stamps are probed (publish run at the train tag commit plus a live nuget.org flat-container) instead of substring-matched; current-train stamp/waiver date expiries must still be in the future; a PATCH carrying public-API or theme-key additions (or a MAJOR carrying no breaking substance) fails; newly deprecated members must be named under `### Deprecated` and 2.0-inventory lifts must be named, and removals must be named under the errata/Breaking subsection itself; dotted header gains are legal only as interface additions in the implements segment; theme-key diffs ignore commented-out keys and `{x:Static}` values; PERF run verification defaults to on whenever gh is available (loud named waivers otherwise); the MIGRATION walkthrough region ends at equal-or-higher headings, stray subsections fail, and the current bullet needs 120+ chars. The classifier and helper paths are pinned by 20 new unit tests (41 total). No public API change.

### Fixed

- Revit plugin guide re-synced with the shipped template (round-16 F16-DOCS-01..04, F16-CON-01/03/04/05): the DockablePane recipe now shows the constructor-injected provider/view/registration chain (the parameterless constructors delegate nulls for design-time/tests only), the handler `Event` getter shows both disposed checks plus `DisposeEvent`, `RevitThemeSync` shows the idempotence guard, and the upgrading recipe no longer names the deleted `SearchWiring` type (the 1.28/1.29/1.31 seams are named explicitly). The locked-down restore instructions now include the `RestorePackagesWithLockFile` enabling step in the guide and the template README; the template README year list gains 2026, its license sentence now correctly places `LICENSE-THIRD-PARTY.txt` in the library package, and the default `.addin` comment is year-generic. `docs/RELEASE.md` publish-or-pause prose is advanced to stamp #15 with single-train waivers, and `docs/LOCALIZATION.md` qualifies the `{x:Static}` capture-time claim for already-materialized templates (F16-I18N-02).

Gate totals 613/562/539, LogicTests 66. PERF table unchanged (recorded run 52081491886 at `c02e8bf`; no measurement inputs changed).

## [1.33.0] — 2026-12-27

### Added

- `Crystal.Padding.TextBox` (6,0) and `Crystal.Padding.TextBox.Textarea` (6,8) theme tokens with `CrystalThemeKeys.Paddings.TextBox` / `TextBoxTextarea` constants (round-16 F16-DSGN-01); the TextBox/PasswordBox padding setters now consume them. Snapshot addition only, nothing removed.

### Changed

- Measurement and QA guards hardened (round-16 F16-QA-01..06, F16-PERF-01..03, F16-DSGN-02): the name-reference inventory universe now includes nested types with pinned counts (287 exported, 21 nested, 211 snapshot-only, zero collision groups; the XAML-generated helper namespace excluded); the golden drift allowlist is folder-qualified (`views/treeview`, `views-dark/treeview`) and the trailing-crop candidate is gone so bottom-band pixels are always examined; the comment/string stripper tracks interpolation holes; the margin matrix asserts all 36 values on comment-stripped text with duplicate-key failure; TemplateHost guards reject ancestor-conditioned includes and require one unconditional `EnableDefaultItems=false`; theme color maps parse XML instead of order-coupled regexes.
- PERF governance: `TreeViewCharterMs` (250) is the named charter const quoted as the PERF row budget (750 ms rerun ceiling); the bump checker anchors allocation budgets/headrooms, icon-chars and SetTheme-only checks to their PERF rows and parses the window ceiling divisor from the test source; theme-switch summaries record pumped max-of-reps beside the minima, and a sanctioned rerun is defined as SetTheme-only at or under 40 ms both directions.

### Fixed

- Thickness guards treat space-separated forms (`6 0`) and numeric spellings (`6.0`, `1,1`) as the same value (round-16 F16-DSGN-01/02); the Window logo margin (was `0 0 8 0`) now uses `Crystal.Margin.Right.Sm`. Margin/Padding setter, BorderThickness and Motion guards walk parsed XML (all attribute orders, Setter.Value form) instead of spelling-bound regexes.

Gate totals 613/562/539, LogicTests 66. PERF re-recorded from run 52081491886 (coverage 63.1/59.1/58.7; headrooms icons 3.7×, theme 4.5×, window 8.5×, cards-create 3.7×, cards-resize 2.8×, theme-switch 1.6×, geometry 10.0×, show 8.6×, treeview-settle 13.2×).

## [1.32.0] — 2026-12-27

### Changed

- Close-path fault isolation completed (round-16 F16-CMP-01): a throwing Closing handler or close command on Tag, Banner (including the DP-driven close path), TabAssist, DialogHostControlBase Accept/Reject and Snackbar is now traced and cannot escape the close path or strand control state — the same isolation DrawerHost, DialogHost and SideNavigation already had. Per-control semantics: Tag counts a throwing command as not executed (Closed stays gated on an actual collapse/execution), TabAssist still decides Closed by actual tab removal, and Banner, Snackbar and DialogHostControlBase proceed with the close after tracing.
- CrystalWindow banner callbacks cannot strand state (round-16 F16-CMP-02): the previous banner's OnClosed now completes (guarded) before configure runs, so a throwing configure leaves nothing armed behind; all three completion sites trace a throwing callback instead of letting it escape the Closed raise or strand IsBannerOpen.
- PopupBox programmatic open honors the no-part gate (round-16 F16-CMP-03): setting IsPopupOpen to true on a template without PART_Popup now traces a warning and reverts to false instead of reporting Opened/Expanded for a popup that cannot exist; popup transitions are state-guarded so the revert raises no phantom Closed. The automation peer Expand() gate is unchanged.
- TreeView pending selection no longer leaves the tree bulk-expanded (round-16 F16-CMP-05): when the realized frontier is exhausted without reaching an absent target, frontier expansions are restored to the pre-attempt snapshot while the pending selection stays armed for late-arriving data. A frontier-exhausted flag (cleared only by collection changes, never by generator status events) stops LayoutUpdated retries from re-expanding in a loop, and snapshot restore skips no-op expansion writes.
- SideNavigation selection application is fault-isolated per item (round-16 F16-CMP-06): a throwing item IsSelected setter is traced and skipped while the remaining items still apply, and a throwing selection restore traced-falls-back to clearing the selection instead of escaping the DP callback half-applied.
- Spinning PackIcon no longer roots itself for the process lifetime (round-16 F16-ARCH-01): the static reduced-motion broadcast subscription now attaches only while the icon is loaded, detaches on Unloaded and re-attaches on Loaded, so dropped loading indicators do not accumulate in the broadcast invocation list.

### Added

- PopupBoxAutomationPeer forwards the toggle's resolved automation name (round-16 F16-A11Y-03): the new GetNameCore override returns the toggle name with the toggle's own precedence (explicit ToggleAutomationName, then visible toggle text, then template-supplied or localized default, re-read at query time), so the owner peer and its toggle announce one name for one action. Snapshot addition only; nothing removed.

### Fixed

- Snackbar announcement cycling preserves bindings and hosts one live region (round-16 F16-A11Y-02): Title/Content now cycle via SetCurrentValue, so a bound message keeps following its source after the first announcement (only string title/content cycle; element content relies on the Visibility flip, now documented on CycleTextForAnnouncement). The duplicate Polite live region on the toast host is removed; the message template's live region remains the single announcement surface.
- DialogHost refocus on template reapply now has a realized fact (round-16 F16-CMP-04, closing the F15-CMP-17 code-verified-only residual).

Gate totals 608/557/534, LogicTests 66. PERF re-recorded from run 52078104645 (coverage 63.1/59.1/58.7; headrooms icons 2.6×, theme 2.7×, window 5.1×, cards-create 4.4×, cards-resize 2.5×, theme-switch 1.5×, geometry 5.8×, show 6.5×, treeview-settle 30.7×). TreeView demo goldens re-rendered in the frontier-restored expansion state (1653 px vs 1781 px).

## [1.31.0] — 2026-12-25

### Added

- `CrystalStrings.TextBoxCharacterCounterFormat` (round-15 F15-I18N-04): the TextBox character-counter separator now comes from resources in all 21 cultures (language-invariant numeric pattern, allowlisted in the satellite-copy guard).

### Changed

- Template search raise outcomes are classified, not collapsed (round-15 F15-CON-01): `ClashSearchHandler.TryRaiseFor` returns `RaiseOutcome` (Accepted/Denied/Unavailable/Faulted) instead of `bool`, so a disposed or uninitialized handler is reported as "Search handler is not available" instead of the misleading busy message, and an unexpected raise fault reports scan-failed. The wiring is constructor-injected (F15-ARCH-03): the `SearchWiring`/`SearchLogPath` process-global slots are removed and PluginApplication passes the handler delegates and log path through the pane provider, view and ViewModel constructors.
- Template consumer fixes (round-15 F15-CON-02..F15-CON-11): CSV export actions have a single owner (ViewModel busy state combined with export-in-progress) and report formatting runs off the UI thread over a click-time snapshot; `WindowPlacement` writes atomically (temp file + replace) and preserves unreadable state as `.bak` with a trace; the ribbon keeps one shared tab but panel/button ids are per-assembly; a cancel requested during the dispatcher hop is honored instead of erased; pane re-arm maps a mid-search predecessor to Ready with progress reset; set names are captured trimmed and Unicode FormC-normalized; `RaiseQueue` rollback is reference-identical; handler disposal is ordered under lock; the dead `CloseResultsWindow` helper is removed and teardown failures are traced.
- Component contracts (round-15 F15-CMP-14..F15-CMP-18, F15-A11Y-02): PopupBox Opened/Closed transitions coalesce reentrant flips so Opened always precedes Closed, and peer `Expand()` without PART_Popup traces and throws `ElementNotAvailableException`; NavigationRail synthesized-name retries are bounded (25, then one trace) and authored toggle names win over synthesis and labels; DialogHost reschedules its focus move when the template reapplies while open; Snackbar messages cycle their title/body text through empty on activation for the Polite live region. RenderTransform ownership by controls is documented at every assignment site (F15-CMP-18).
- Theme affinity and cache bounds (round-15 F15-ARCH-04..F15-ARCH-08, F15-PERF-13): ElevationInfo evicts only the exact failed snapshot factory instance; motion-refresh completion handles operations aborted before subscription exactly once; `SharedResourceDictionary` copies are work-budgeted (100k visits/entries) and trim one entry at a time past 64 snapshots instead of clearing wholesale; the ComboBox filter accessor cache is bounded at 256 entries with nulls never cached; Expander accordion groups are pruned when their last peer dies.
- Token discipline (round-15 F15-DSGN-01/F15-DSGN-02/F15-DSGN-04/F15-DSGN-05/F15-DSGN-06/F15-DSGN-09): setter-form Margin/Padding literals equal to token values are tokenized (27 sites, plus 3 normalized attribute-form sites), uniform `BorderThickness="1"` setters use `Crystal.BorderThickness`, and PackIcon IconSize setters use `Crystal.Icon.Size` tokens where defined; CornerRadius (28 sites) and KeyTime (38 sites) literals are pinned by exemption-inventory guards; `DynamicResource` motion durations are confined to DialogHost/DrawerHost and documented as the reduced-motion exception.
- Numeric converters (round-15 F15-I18N-03): the obsolete MathMultiple, RangeLength, PointValue, NotZero and NotZeroToVisibility converters read numbers with the binding culture (direct conversion for numeric values, supplied-culture parsing for strings) instead of ambient-culture round-trips.

### Fixed

- CI and supply chain (round-15 F15-OPS-01..F15-OPS-15, F15-UP-01..F15-UP-09): nuget.org confirmation now compares flat-container SHA-512 sidecars, not just index presence; a failed push is never forgiven (only a missing key is); the pwsh-parse job pins 38 run blocks across ci/publish/gen-locks; SBOM licence lookup throws for exact-version dependencies and the Lucide component carries its copyright; publish.yml hashes Icons.json from its manifest stream, pins the SDK via global.json and stops persisting checkout credentials; gen-locks restores and tag-check git calls are exit-checked; a root `nuget.config` pins nuget.org as the only package source; dependabot covers `/templates` and LogicTests; CodeQL concurrency is per-event. `NOTICE.md` refresh steps are executable and font preview copies are listed; `docs/UPSTREAM.md` records the sync-procedure gaps, the withdrawn PRs #3/#4 and the unpublished-package disclosure.
- Previews and demo (round-15 F15-UXW-01..F15-UXW-10): the HTML previews mirror the live XAML one-to-one (disabled button states, canonical window titles, live subtitles, no preview-only invented chrome), the rules preview is rebuilt from the live rows with the verbatim severity legend, one severity phrasing is used in sample, template and previews, demo ElementCard dead buttons are disabled with ToolTips and diameter spacing is canonical; the sample README documents preview button states and formats.

Gate totals 589/538/515, LogicTests 66. PERF re-recorded from run 51829679087 (coverage 62.7/58.5/58.0; headrooms icons 2.3×, theme 2.9×, window 9.9×, cards-create 4.0×, cards-resize 2.6×, theme-switch 1.6×, geometry 8.1×, show 6.0×, treeview-settle 66.4×).

## [1.30.2] — 2026-12-25

### Changed

- The release snapshot classifier now catches breaking additions and header changes (round-15 F15-PM-01): adding a member to an interface, adding an abstract member to an abstract type, removing header tokens (base type, implemented interfaces, kind), or adding non-interface header tokens (sealing, abstract/static, generic constraints) is a breaking diff; a pure interface addition stays legal. The classifier is extracted to `classify_snapshot_diff` and pinned by 21 synthetic cases in `tools/test_bump_version.py`, executed in CI.
- Deprecation transitions no longer false-fire as removals (round-15 F15-PM-02): `[Obsolete]` segments are normalized out of the snapshot diff, so adding, rewording or lifting a deprecation with membership unchanged is non-breaking - but newly deprecated members now require a `### Deprecated` CHANGELOG entry.
- Breaking labels must carry substance (round-15 F15-PM-03/F15-PM-07): a `### Breaking (errata)` / `### Breaking` heading now requires bullets, and every removed member/type name from the gate's own diff must appear in the section or the MIGRATION bullet. Removed shipped theme `x:Key`s are classified like removed members and must be named in the MIGRATION bullet.
- The MIGRATION gate verifies guidance, not just existence (round-15 F15-PM-08): bullets are parsed only under the walkthrough heading, must be newest-first with at least 40 characters of guidance, and the required set is the union of CHANGELOG sections and merged v-tags plus the current version (floor pinned at 1.3.0); bullets for unreleased versions fail.
- The publish-or-pause decision point is enforced (round-15 F15-PM-04/F15-PM-05/F15-PM-09): a new MINOR train whose consecutive re-forgiven count would exceed 12 fails `--check` unless it publishes or carries a dated waiver line in `docs/RELEASE.md` (PATCH releases ride the 1.30.0 #12 stamp); `published` stamps must cite nuget.org liveness and the publish run id; date expiries are capped at 366 days; pre-1.25.0 stamps must carry their retroactive markers and later stamps must not. Version bumps accept exactly patch+1, the next MINOR, or the next MAJOR above the latest merged tag, and stamp requirements are bounded to released trains plus the current train.
- The 2.0 removal story is now an inventory (round-15 F15-PM-06/F15-PM-10): `docs/2.0-REMOVALS.md` lists all 76 `[Obsolete]`-promised removals (35 converter types, 29 `CrystalThemeKeys` aliases, 4 `DialogHost` static methods, 3 `GroupBoxAssist` members, 3 `CrystalStrings` aliases, 2 `SideNavigation` dependency properties), generated from the snapshot by `tools/gen_2_0_removals.py` and drift-guarded by `--check`, with an explicit 2.0 breaking budget (the inventory only) and the support transition (support moves to 2.x at 2.0.0; the final 1.x gets security fixes for a 90-day overlap) mirrored in `docs/SEMVER.md`, `docs/ROADMAP.md`, `.github/SUPPORT.md` and `SECURITY.md`.
- The PERF citation is verified, not just shaped (round-15 F15-PM-11): in CI, `--check` verifies the cited run id and its headSha via `gh` (explicit repository slug), and a headroom value that cannot be recomputed now fails instead of being skipped.

### Fixed

- `CrystalStrings.Get` no longer silently leaks a missing resource key name (round-15 F15-I18N-06): the missing-neutral branch fails loud via `Debug.Fail` in debug builds, and a new mapping fact pins every public string property to a non-empty value that is not a key name under en-US and de-DE. The pt/pt-BR pin comment now counts the eight differing keys correctly (F15-I18N-05).
- Documentation index now lists the round-14 and round-15 audits, `EXECUTED-COVERAGE.md` and `2.0-REMOVALS.md` (round-15 F15-DOCS-02); `docs/SEMVER.md` no longer excepts the `Crystal.UI.Internal` namespace the snapshot no longer excludes (F15-DOCS-03); `docs/LOCALIZATION.md` counts five routed commands with four distinct texts (F15-DOCS-05); the README "About" sentences name .NET 10 in all 12 READMEs (nuget README regenerated) (F15-DOCS-07).

Gate totals 569/518/500, LogicTests 58. PERF re-recorded from run 51823227447 (coverage 62.3/58.0/57.7 unchanged).

## [1.30.1] — 2026-12-25

### Fixed

- Golden height-drift comparison now examines the bottom band (round-15 F15-QA-01): the diff allowance is computed from the compared area of the winning candidate instead of the full shared height, rows beyond the shared area count as differing on the strict path, the treeview trailing crop excludes only the observed height delta (not a fixed 32 rows), and the drift allowlist is the exact baseline name `treeview` instead of a substring.
- The coverage inventory is honestly renamed `NameReferencedCoverageInventoryTests` (round-15 F15-QA-02): the corpus is comment/string-stripped test source, so a type named only in a comment or literal no longer counts as referenced; `docs/EXECUTED-COVERAGE.md` (206 pinned names) states the scan's limits instead of claiming execution.
- CI gates assert per-TFM trx counters/results agreement (`passed == total`, error/inconclusive/notRunnable/disconnected zero, result count == counters.total, round-15 F15-QA-03) and distinct actual names in the Windows LogicTests gate (F15-QA-10); template golden derivation fails when a CrystalRevitPlugin type fails to load instead of silently dropping it (F15-QA-04).
- Every-control smoke now also renders every public control in the Dark scheme (round-15 F15-QA-05); `TemplateHostCompletenessTests` fails on conditional/removing Compile/Page items and pins `EnableDefaultItems=false` in both guarded projects (F15-QA-06).
- Text-scan guards strip comments before matching (round-15 F15-QA-07): XAML comments no longer define resource keys, and margin-token liveness requires a real `{DynamicResource}`/`{StaticResource}` or C# reference with a stale-allowlist check.
- Icon subset detection is separator-insensitive and requires the metadata to exist (round-15 F15-QA-08), so a forward-slash default cannot flip the full-set icon checks to vacuous passes; golden folder counts are pinned independently of the case lists (F15-QA-09).
- The public-API snapshot test asserts the committed snapshot carries no UTF-8 BOM (round-15 F15-QA-11), and the English-only guard also scans `.xml`/`.ps1`/`.sh`/`.bat`/`.cmd` files (F15-QA-12).

### Changed

- Theme performance measurement covers every variant (round-15 F15-PERF-01): Dark and HighContrast builds are timed against the same theme budget as Light (recorded Dark 70.5/70.4/51.6 ms, HighContrast 68.3/57.0/42.9 ms on net8/net10/net48). Allocation probes now include a Dark theme build and both theme-switch directions, budgets unchanged, with a headroom column in the allocation table (F15-PERF-02).
- The PERF currency guard covers all of `Themes/Resources/` (fonts included), nested `.props`/`.targets`, and the checkout/cache/concurrency lines of `ci.yml` (round-15 F15-PERF-03); the `windows-latest` image residual is documented in PERF.md.
- `gen_tokens_doc.py` fails loud when a token element's spelling is invisible to its parsers (round-15 F15-DSGN-07). Theme parity tests are duplicate-key checked over comment-stripped text, include `Crystal.Shadow.*` in HighContrast parity, scope the literal-black exemption to `Crystal.Brush.Overlay`/`Crystal.Shadow.Color`, and verify HighContrast palette-brush generation for every Light palette suffix (F15-DSGN-08).
- The directional margin completeness test parses Thickness values and pins the full side-by-step matrix, `Left.Dp10`/`Horizontal.Dp2`, and the 36-key count (round-15 F15-DSGN-03). The PackIconContainer size ladder is documented in place as the scale definition it is (F15-DSGN-09; literal tokenization deferred to slice 15-D).

Gate totals 568/517/499, LogicTests 58. PERF re-recorded from run 51820323996 (coverage 62.3/58.0/57.7).

## [1.30.0] — 2026-12-25

### Changed

- DrawerHost completion events (round-15 F15-CMP-01/02): `DrawerOpened` now fires when opening finishes (animation end or immediate sync), not at transition start, and `DrawerClosed` fires exactly once per completed close on every path, including transitions-disabled closes and template re-syncs. Throwing closing/opened handlers are traced and can neither veto by exception nor strand aggregate state.
- Close means closed, library-wide (F15-CMP-03/05/07/08/12): a close command that cannot execute vetoes the close before any Closing event (DialogHostControlBase Accept/Reject, Tag, Banner, TabAssist, Snackbar close button), and `Closed` is raised only when the close took effect. Banner `IsOpen=false` runs the same vetoable `Closing` check as `Close()`. DialogHostControl Accept/Reject commands run before the host's vetoable DialogClosing (documented pre-close notification; a veto leaves the command's effects standing).
- DialogHost closing dispatch (F15-CMP-10): the session no longer reports `IsEnded` while DialogClosing handlers run, so handlers can still `UpdateContent`/`Close` to cooperate (reentrant closes are ignored), and a reentrant `IsOpen=false` during dispatch is ignored so it cannot defeat a veto.
- CrystalDialogBase result publication (F15-CMP-04): `Result` is applied in `OnClosed` from a pending value that a cancelling `OnClosing` clears, so a vetoed close never leaves a stale explicit result for a later system close. Adds the protected `OnClosing` override (one additive snapshot line).
- Sortable `DataGridColumnHeader` gained a keyboard-focus cue (`IsKeyboardFocused` highlights the header background); the built focus guard no longer exempts the type (F15-A11Y-01).
- ThemeManager dispatcher-less contract hardened (F15-ARCH-01): once a registration dispatcher is captured, wrong-thread theme calls throw `InvalidOperationException` instead of only tracing; the capture is cleared when that dispatcher shuts down; `CrystalThemeFallback` reuses a registered theme only on its own dispatcher and declines insertion off the element's dispatcher.

### Fixed

- DrawerHost commands ignore undefined dock parameters (`(Dock)999`, `"999"`, `"Left,Top"`) with a trace instead of throwing out of the routed command; `Handled` is set only when an action ran (F15-CMP-09).
- CrystalTabControl presenter pruning is deferred until container generation completes, so unrealized tabs keep their cached content state; the waiting-for-containers state now collapses all presenters instead of leaving stale content visible (F15-CMP-06).
- CrystalWindow banner `OnClosed` completes exactly once when a banner is replaced by a new `ShowBanner` (instead of being dropped) and when dismissed with no banner part (instead of staying armed) (F15-CMP-11).
- SideNavigation `NavigationItemSelected` handlers and the selected command are fault-isolated in the `SelectedItem` callback (trace-and-continue per raise/execute) (F15-CMP-13).
- PackIconDataFactory (F15-ARCH-02): a failed index build evicts only the exact failed Lazy (no process-lifetime poisoning), a missing embedded `Icons.json` yields the documented empty index, `Icons` returns a read-only view, and the dead `AssemblyTextFileReader.ReadFile` is removed.

Gate totals 566/515/497, LogicTests 57. PERF re-recorded from run 51815331323 (coverage 62.3/58.0/57.8).

## [1.29.1] — 2026-12-25

### Fixed

- SBOM font component versions in the 1.29.0 asset were mojibake: the pack step sliced TTF name bytes into an untyped array before decoding them. The sliced bytes are now cast to `byte[]` before decoding and the parsed versions are shape-validated at pack time, so a garbled version fails the tag run instead of shipping inside an attested asset (correction of the F14-UP-03 change in 1.29.0).

## [1.29.0] — 2026-12-25

### Added

- Directional margin tokens `Crystal.Margin.Horizontal.Dp2` (2,0,2,0) and `Crystal.Margin.Left.Dp10` (10,0,0,0) with matching `CrystalThemeKeys` constants, and focus-visual frame tokens `Crystal.FocusVisual.FrameThickness` / `Crystal.FocusVisual.Offset` with constants (F14-DSGN-02/05).
- `CrystalStrings.WindowPinName` (`Window.PinName` in all 21 languages): a stable screen-reader name for the pin toggle in both topmost states (F13-UXW-06).

### Changed

- Template spacing literals migrated to tokens with identical default values: the ComboBox symmetric 2dp insets, the 10dp left insets, the password/text-box left padding, the seven verbatim focus-visual frames and five `BorderThickness="1"` sites now follow token overrides (F14-DSGN-02/05).
- Pin-toggle tooltips shortened to a parallel pair in all 21 languages (English: "Keep on top" / "Remove from top"); the demo pin toggle label now flips with its checked state (F13-UXW-06).
- Template-only wording: the cancelled-search message no longer overstates ("no results were updated"), and the simulated stub element names are spaced and unit-corrected (F13-UXW-05/09).
- The Templates package no longer packs `LICENSE-THIRD-PARTY.txt`/`NOTICE.md` (the library package carries them), and the library nuspec licence expression is now the composite `MIT AND ISC AND OFL-1.1` (F14-UP-05).

### Fixed

- Release pipeline: a new Workflow PowerShell parse CI job parse-checks every pwsh run block in `ci.yml`/`publish.yml` before any tag exists, the SBOM step self-validates its dependency graph, the release upload is digest-aware and rerun-safe, and startup-perf copies are leg-renamed in the merged gates artifact (F14-OPS-01/02).
- SBOM precision: Feather-derived icons carry MIT alongside Lucide ISC plus a feathericons.com reference; font versions are parsed from the TTF name tables (Inter keeps its git build suffix in version and purl), font descriptions state the source-hash provenance with hashes asserted against the embedded streams, and manual Publish now verifies the embedded third-party hashes from the downloaded package (F14-UP-01..04).
- Versioning gates: the snapshot classification gate now blocks 1.x breaks outright (only a deliberate `### Breaking (errata)` heading may label one), diffs the snapshot as a multiset per owning type so duplicated lines cannot hide removals, and fails closed without a reachable previous tag; the forgiven-stamp contract validates expiry semantics, duplicate stamps and the consecutive re-forgiven count (F14-PM-01..03).
- Generators and docs: the COMPONENTS generator parses tolerantly and fails loudly instead of silently omitting sections (Home and two Tokens sections are back; 133 items); TOKENS.md gains the High Contrast brush section by system role and the `Crystal.Shadow.Color` row, with the radius prose qualified for capped and optical sizes; REVIT-PLUGIN.md gains the busy-state/observed-launch/dispatcher-hop guidance and the pane re-arm note; README Requirements no longer overstate the .NET 8 SDK in all 12 READMEs (F14-DOCS-01/03/04/05, F14-DSGN-03 prose).
- Sample/demo coherence: preview HTMLs and re-rendered PNGs aligned to the live windows (canonical "Clash rules", comma thousands separators, live dates, no pager, no v0.9 badge, spaced dimension forms), severity casing unified, the sample search window carries its demo caption, demo status lines are complete sentences, fictional demo version labels unified at v1.4.0, and the demo rules editor states its severity legend (F14-UXW-01..05, F13-UXW-07/08/10).

Gate totals 539/488/470, LogicTests 57. PERF re-recorded from run 51799541594 (coverage 61.1/56.6/56.2).

## [1.28.0] — 2026-12-25

### Added

- Directional margin tokens completed: `Crystal.Margin.Bottom.Dp6`/`Md`/`Xl`, `Crystal.Margin.Top.Xl` and `Crystal.Margin.Right.Xl`, with matching `CrystalThemeKeys.Margins` constants, so every side x step combination (Dp2/Dp6/Xs/Sm/Md/Lg/Xl) exists (F14-ARCH-12).
- The `crystal:` XAML prefix now also resolves the `Crystal.UI.Windows.Options` namespace (`XmlnsDefinition` added), so `CrystalDialogOptions` is reachable by prefix like every other public namespace (F14-ARCH-09).

### Changed

- Template pane re-arm preserves user state (template-only): hide/show or dock/float unload/load cycles now carry the element sets, tolerance, last status and results over to the fresh ViewModel instead of resetting them to defaults (F14-CON-03).
- Template handler lifecycle (template-only): `ClashSearchHandler.DisposeEvent()` releases the rooted `ExternalEvent` when the plugin stops, the startup wiring captures the handler instance instead of re-reading the static getter per raise, and a not-initialized/disposed handler now reports "Search handler is not available" instead of the misleading "Revit is busy right now" (F14-CON-05). The `SearchWiring` hook is backed by a volatile field and traces when a ViewModel is created unwired (F14-ARCH-11).
- ThemeManager robustness: overlapping `RefreshAllMotionDurations` calls announce only for the latest generation, and operations aborted by dispatcher teardown no longer strand the pending count (F14-ARCH-03); a failed elevation snapshot creation evicts its single-flight factory so the next caller retries instead of rethrowing a cached exception forever (F14-ARCH-04); `Theme` is backed by a volatile field and dispatcher-less hosts get a traced check against the first-registered dispatcher in `VerifyAccess` instead of a no-op (F14-ARCH-05).
- `SharedResourceDictionary` copy is cycle-safe inside the snapshot's own merged graph: a cyclic internal graph now throws `InvalidOperationException` into the existing rollback path instead of recursing to a process-fatal `StackOverflowException` (F14-ARCH-06).
- `ShadowConverter` clone cache is bounded (64 entries, FIFO eviction), mirroring the shadow-mask cache cap (F14-ARCH-07).
- Dialog options copy is single-sourced: `CrystalDialogOptions.CopyTo` (internal) is the one option list consumed by the hosting capture path, replacing the duplicated hand-mirrored assignments (F14-ARCH-09).
- Templates package README states the correct default variant (`.NET 10`) and the full flag precedence including `--net8`; the generated project README carries the same precedence sentence (F14-CON-01). The REVIT-PLUGIN upgrade procedure now reads the effective variant from the existing csproj, reuses the same `-n` name, and lists every behaviour-carrying template file including `ClashCsvExport.cs` (F14-CON-02).

### Fixed

- Template trace-log lifecycle (template-only): trace-listener registration is idempotent, `Trace.AutoFlush` is captured and restored on plugin stop, `SearchLogPath` is cleared on stop so failure sentences stop promising log details nobody writes, and `RevitThemeSync.Attach` no longer double-subscribes (F14-CON-04).
- Removed the unused internal `ClearText` helper (F14-ARCH-08; `AssemblyTextFileReader` is retained — `PackIconDataFactory` consumes its read extension).
- Public-API snapshot guard no longer excludes the `Crystal.UI.Internal` namespace wholesale (dead filter today — its types are internal — removed so any future public type there is guarded) (F14-ARCH-10, partial: the actual-snapshot write location is unchanged).
- Docs: REVIT-PLUGIN section-5 snippets synced with the shipped template (culture-correct completion wording with the simulated-results disclosure, the guarded `AddAndRaise` raise helper, the full dispatcher-capture throw message) and pinned by extended `RevitPluginGuideTests` asserts covering section 4-6 shapes and the Templates README (F14-DOCS-02).

Gate totals 534/483/465, LogicTests 57. PERF re-recorded from run 51795477621 (coverage 61.1/56.5/56.2).

## [1.27.0] — 2026-12-25

### Added

- Executed-coverage inventory (`docs/EXECUTED-COVERAGE.md`): every top-level public type of the library is classified as named by a test source or snapshot-only (200 names pinned), and `ExecutedCoverageInventoryTests` fails when the set drifts, so new public types must be executed or pinned deliberately (F14-QA-03).

### Changed

- Template CSV export hardening (template-only): a null field now exports as an empty quoted field instead of crashing the export, and the formula-injection guard also triggers for `=`, `+`, `-`, `@` markers hiding behind leading spaces/tabs, not only at the very first character (F14-QA-07). Generated plugins that copied the old helper should take the new `ClashCsvExport.cs` on their next template refresh.
- Template raise queue (template-only): `PendingRaiseQueue.Remove` now matches by reference instead of default equality, so an equal-but-distinct entry can no longer be dropped in place of the caller's own queued entry (F14-QA-07).
- Perf measurement methodology (no consumer-facing API or behavior change in the library): the theme-switch measurement pumps once after warmup, discards a settle rep, takes minima over the next three pumped pairs and asserts the SetTheme-only duration under a new 80 ms sub-budget while the pumped total stays 150 ms (F14-PERF-01); allocation budgets are now asserted (Icons parse 48 MB, theme build 24 MB, 50-Card create+resize 24 MB, one warm theme switch 6 MB; net48 reports n/a) (F14-PERF-04); the Cards resize measurement now uses 50 genuinely distinct fractional sizes with the shadow-mask cache cleared per repetition, and the cold first creation rep is reported in the summary line (F14-PERF-03); a TreeView absent-target pending-selection settle charter fact asserts the armed/quiescent state is reached under 750 ms on a 610-node tree (recorded best 4.7/7.3/10.4 ms against a 250 ms charter target) (F14-PERF-02).

### Fixed

- Golden drift honesty (tests): the bounded vertical alignment search is allowlisted to the TreeView demo pages with observed runner-image drift; every other golden compares strictly top-aligned even when heights differ, and failure messages report the alignment mode used (F14-QA-02).
- Test-project self-inclusion inventories (tests): `TemplateHostCompletenessTests` now uses recursive relative-path inventories parsed from the project XML for the template, LogicTests and TemplateHost folders (subfolders, same-basename files and wildcard includes can no longer hide), pairs markup/code-behind in both directions, and pins the exact pure-template-helper set LogicTests executes (F14-QA-01/F14-QA-06).
- LogicTests gates (CI): both the Windows pwsh gate and the Linux leg now assert trx `counters.total`/`passed` equal the pinned total, not only the bad counters and names (F14-QA-11). LogicTests grew 40 to 57 cases with the edge contracts for CSV null/leading-blank fields, queue reference removal and tolerance rounding/whitespace forms (F14-QA-07).
- Docs: `docs/RELEASE.md` records the sanctioned response to a lone `Theme_switch_fits_budget` failure on `windows-latest` (one isolated rerun; only a repeated failure blocks; the 150 ms budget is not raised for slow pools) (F14-PERF-01).

Gate totals 522/471/456, LogicTests 57. PERF re-recorded from run 51790946677 (coverage 60.2/55.7/55.3).

## [1.26.0] — 2026-12-25

### Added

- `ISnackbarMessageQueue.PauseScope()` (**Breaking** for custom implementations: add the member; the shipped sealed `SnackbarMessageQueue` already implements it) so interface-based consumers can pause the queue (F14-CMP-08).

### Changed

- DialogHost already-open contract unified (F14-CMP-01): `OpenDialogCommand` can execute only while no dialog is open (`CanExecute` false while open; executing it while a dialog is open throws the same `InvalidOperationException` as the async Show APIs) instead of silently swapping content under the live session.
- TreeView pending programmatic selection (F14-CMP-05): retries are progress-driven (ancestor-path expansion, realized-frontier generation, container/collection/layout signals) instead of a fixed 25-pass expand-all give-up; an absent target stays armed and the bound value is no longer overwritten on give-up, so late-arriving data is picked up without re-setting `BindableSelectedItem`. Foreign-tree `TreeViewItem` targets are traced and ignored (F14-CMP-06); data-item matching remains equality-based first-match like `TreeView.SelectedItem`.
- Navigation hosts (F14-CMP-03/F14-CMP-04): a `SelectedItem` assigned before `Items` is adopted by InitItems instead of being silently cleared, and re-templating fills the new items control immediately (NavigationRail re-hooks its container generator per control instance).
- PopupBox toggle name (F14-CMP-07): re-evaluated on `ToggleContent`/`ToggleContentTemplate` changes, and visible text realized from a template (TextBlock content) outranks the localized default like string content does; clearing a code-applied name now uses ClearValue.
- Elevation shadow reads (F14-ARCH-01/F14-ARCH-02): a failed marshal to the application dispatcher no longer reads the dispatcher-owned scheme dictionary on the calling thread (last cached shadows are served, else none), shadow preload runs before the theme commit point, and half-applied themes join SetTheme rollback.

### Fixed

- DialogHost vetoed close (F14-CMP-02): a cancelled close clears its pending parameter, so a later bypass close (IsOpen=false / host window closed) cannot complete the Show task with the vetoed result.
- Snackbar pause race (F14-CMP-08): a PauseScope taken while waiting for a snackbar to pair now holds the next message, and disposing the queue while paused wakes and exits the processing loop.
- ComboBox "no results" announcement (F14-CMP-09): typing a query that filters to zero items now cycles the empty-state live text like the dropdown-open path; the restore tick also tolerates a detached binding (popup closed first).
- Focus guards (F14-A11Y-01/F14-A11Y-02/F14-A11Y-03): the built guard shares the string-keyed style enumeration with the delegating test, MultiTrigger focus credit requires every condition to be keyboard-satisfiable, and thickness/paint credit is scoped to the ring element (known positive tokens only; TemplateBinding thickness resolves through the style root).
- Docs: the idle runtime culture-switch freeze is now an explicit accepted contract in `docs/LOCALIZATION.md` (coerced defaults, template x:Static names, code-applied names/texts, options-object captions), qualified on `CrystalStrings` and in the A11Y-FOCUS checklist (F14-CMP-10/F14-A11Y-04).
- Visual goldens refreshed for the TreeView pending-selection behavior change (TreeView views, ModelBrowser view); gate totals 518/467/452, LogicTests 40. PERF re-recorded from run 51787318475 (coverage 60.3/55.7/55.4).

## [1.25.1] — 2026-12-25

### Fixed

- SBOM dependency graph: in the 1.25.0 SBOM the Templates node's `dependsOn` concatenated the library purl into the first generated purl as one string (PowerShell scalar-plus-array concatenation); fixed to a proper array concat (`@($libraryRef) + $generatedRefs`), verified in the 1.25.1 SBOM (F13-OPS-05 follow-up).

## [1.25.0] — 2026-12-25

### Changed

- Template reader wording (template-only): the completion Snackbar now ends "(simulated results)." and the exported CSV's first line is "# Simulated results from the template stub — not a model collect."; the completion Status ends with a period (F13-UXW-04). Already-generated projects port the two lines deliberately — a package bump does not update copied template sources.
- Sample clash windows (sample-only): the results toolbar (search / status / grouping) now actually filters and groups the demo rows, with an empty-filter line and "(demo data)" in the results title; the placeholder "Ignored pairs" / "Run history" tabs are removed (their content is the cards on the Clash rules tab); previews, composites and screenshots match the live windows (spaced dimensions, "Solid" badge, short dates, full "critical" counts) (F13-UXW-01..03).
- Governance: `docs/SEMVER.md` records the 1.21.0 sealing errata (sealing is a MAJOR trigger now), documents the single library+templates version train, tightens the dead-token exception (same-release `Breaking` labelling; the paired `CrystalThemeKeys` constant is kept `[Obsolete]` until 2.0), replaces the deprecation calendar term with a removal-version promise, and aligns the API-change checklist with release-commit notes (F13-PM-01/03/04/05, F13-DOCS-02/03).

### Fixed

- Release gates in `bump_version.py --check`: the snapshot classification now fails a 1.x MINOR/PATCH whose diff removes a public line or seals a type without a `Breaking` marker (and any `### Removed` without one); forgiven-gate stamps are contract-validated (real date, verb, `until` expiry, `NUGET_API_KEY` named) for every MINOR train from 1.19.0, with the 1.19.0–1.21.0 stamps relabelled retroactive; the MIGRATION walkthrough asserts one bullet per version (F13-PM-01/02/03, F13-DOCS-05).
- MIGRATION walkthrough completed: the 1.22.0 bullet now names Banner `DynamicResource` resolution, the weak elevation hint / motion marshaling, `CrystalStrings.SnackbarCloseCommand` and the template formatting/empty-state changes; the 1.21.0 bullet counts its two further breaking-shaped changes; the 1.19.0 bullet gains the CSV/raise-queue extraction errata; the install pin carries the not-yet-on-nuget.org feed note (F13-PM-05/07/08, F13-DOCS-08).
- SBOM fidelity: the Lucide component's supplier and URL are corrected (Lucide Contributors, lucide.dev; its version stays a content-hash snapshot id, now stated honestly), licence lookup reads the real nuspec schema (type attribute + element text) on both branches with the library branch failing loudly instead of shipping licence-less, the generated-dependency list is sync-guarded against the template csproj pins, nuspec misses warn instead of falling back silently, and the Templates graph gains the library edge (F13-UP-01/02, F13-OPS-04/05).
- Docs: `docs/RELEASE.md` qualifies the MIGRATION gate floor, summary availability (from 1.6.0), pin locations and the README audit-index duty; `docs/PERF.md` states the pinned test totals, the LogicTests count and the VM/golden split; the README audit index (all languages) now lists rounds 12 and 13 (F13-DOCS-04/06/07, F13-PM-08).
- Test guard: `ThemeTokenParityTests` now also pins the reverse direction — every Light-scheme `Crystal.Brush.*` key has a `CrystalThemeKeys` constant (`Palette.*` exempt as runtime-generated) (F13-DSGN-01). Gate totals 507/456/441, LogicTests 40.

## [1.24.1] — 2026-12-25

### Fixed

- CI template smoke: every native command in the three smoke steps is now exit-code checked (scriptblock wrapper), so a failing variant build can no longer be masked by a later success (F13-OPS-01).
- Release pipeline integrity: pack-build asserts the exact four-file release asset set before upload; pack-publish asserts the same set on both the artifact and the release side and attestation-verifies every expected asset including the SBOM; the NuGet push checks each invocation's exit code and the confirm step probes nuget.org's flat-container index for both package ids on a reported-success push (the manual Publish workflow mirrors the probe) (F13-OPS-02/03).
- Test gates: the LogicTests gate (Windows Build job and the Linux leg, now with locked restore and a pinned trx gate of its own) reads trx outcome counters, so a skipped case fails instead of passing on names alone; pin-list hygiene (ordinal order, distinctness, count) is asserted on the raw lines before any sort, and the main gates assert the exact trx set (F13-QA-01/02, F13-OPS-06).
- PERF governance: the recording-currency guard now also trips on runner/SDK/matrix/topology CI lines and on Directory.Build.props/global.json/packages.lock.json/xunit.runner.json/.resx inputs; the budgets check is completed (icon-index chars, window share/ceiling, coverage-floor agreement with ci.yml, recomputation of every Headroom cell), the PERF window headroom is corrected to the binding-gate figure, and the "no floor" wording is corrected to the asserted 1 ms floor (F13-PERF-01/02).

## [1.24.0] — 2026-12-25

### Changed

- Template pane lifecycle (template-only; the library API and visuals are unchanged): the pane re-arms a fresh ViewModel after an unload/load cycle instead of staying torn down with a disposed snackbar queue; phase-2 entry from a background thread hops to the construction-captured dispatcher, a dispatcher-less entry releases the busy flag with a failure outcome instead of stranding it, and a faulted finish clears busy too; both search launches go through one observed helper so capture/validation faults announce outcomes instead of becoming discarded faulted tasks; and the pane inputs disable while a search is queued or running (`CanEditInputs`), so the pane cannot show different sets than the ones being searched (round-13 F13-CON-02/F13-CON-04/F13-CON-05/F13-CON-09).
- Docs: `docs/REVIT-PLUGIN.md` section-5 snippets are synced verbatim with the shipped template (the `ClaashScanInput` typo fixed, click-time `CaptureInput()` snapshot restored) and pinned by a LogicTests guide test; prerequisites (.NET 10 SDK / .NET 9+ compiler for `LangVersion` 13 / .NET Framework 4.8 Developer Pack) are documented in section 1 and the template README; and an "Upgrading a generated plugin" procedure (regenerate-scratch, diff, port) now states explicitly that a package bump alone never updates copied template sources (round-13 F13-CON-01/F13-CON-03/F13-CON-06/F13-DOCS-01).
- Visual goldens now tolerate up to 16px of trailing-height drift between runner images (width still exact; the shared area is still compared pixel-strict), after the TreeView demo golden rendered 1717px and 1725px tall on different windows-latest images.

## [1.23.0] — 2026-12-25

### Added

- `CrystalStrings.NavigationRailItem` ("Navigation item {0} of {1}") in all 21 languages: the localized positional fallback automation name for rail toggles that have no label or meaningful icon name (round-13 F13-A11Y-01).

### Changed

- Navigation selection is runtime-safe: a selected item that becomes non-selectable clears the selection, a rejected programmatic assignment restores only a selectable previous item (or clears) without ping-pong recursion or re-firing `NavigationItemSelected`, and item collections are observed through `INotifyCollectionChanged` so concrete `ObservableCollection<NavigationItem>` / `ObservableCollection<FirstLevelNavigationItem>` no longer freeze (F13-CMP-01/F13-CMP-06).
- Rail toggle names re-synthesize when `Label`/`Icon`/`IconTemplate` change and renumber when the item set changes; enum/PackIcon kind identifiers are no longer announced verbatim \u2014 authored string/named icons win and everything else gets the generic localized name, so a rail toggle is never unnamed (F13-CMP-07/F13-A11Y-01).
- `DialogHost` closed handlers are isolated like the opened/closing ones: a throwing `DialogClosed` handler is traced and cannot strand the session or the Show task, whose completion is now unconditional (F13-CMP-02).
- TreeView pending programmatic selection expands only the ancestor path when the data walk can see it, restores every unrelated branch it expanded on completion, and rolls `BindableSelectedItem` back to the actual selection when it gives up (F13-CMP-03). Vertical Slider ticks are verified placement-derived (TickBar has no `Orientation` property) with a height-tracking realized fact (F13-CMP-04).
- ComboBox/DataGrid empty states re-announce across a dispatcher tick so UIA does not coalesce them into a net-zero change; the DataGrid handler now runs from `PART_ScrollViewer` (it was unreachable) and the dead empty template trigger is removed. The Snackbar reveal announcement stays checklist-verified in `docs/A11Y-FOCUS.md` (F13-CMP-05/F13-A11Y-02).
- Theming affinity completed: reduced-motion subscribers are notified only after every queued refresh completes, from a captured dispatcher; elevation snapshots are single-flight per variant and shadow reads marshal to the application dispatcher; the fallback theme is held weakly and its insertion off the application dispatcher is declined with a trace (F13-ARCH-01/F13-ARCH-02/F13-ARCH-03).

## [1.22.0] — 2026-12-25

### Added

- `CrystalThemeKeys` coverage completed: constants for every Tag/Banner brush family (plus `Border.Control` and `Link`), the `Palette.Display.Blue` shades 2–6, one-sided `Dp2`/`Dp6` directional margin tokens (and `CrystalStrings.SnackbarCloseCommand`).

### Changed

- Banner metric tokens resolve through `DynamicResource` like every other control; routed command texts (`Clear`, `Clear search`, `Close tab`, `Close Snackbar`) are read from `CrystalStrings` at first use; the ComboBox/DataGrid empty-state defaults are now sentences in all 21 languages.
- The elevation hint is held weakly, automatic motion refresh marshals to each theme's registered dispatcher and announces only on success, and elevation snapshots are created on the application dispatcher when one exists.
- The demo clash-rules page uses the unified `Critical`/`Needs review` axis; sample windows no longer ship silent dead actions or free-text Version badges (dead actions disabled with tooltips or wired), the template pane has an empty state, and the sample previews/docs composites match the live windows again.
- Release SBOM: the icons hash is taken from the built assembly's embedded resource, generated-project dependencies carry licence data, the dependency graph is per-component, and `pack-publish` verifies attestations and release digests before pushing.

## [1.21.1] — 2026-12-25

### Changed

- Icon index parsing now reads the embedded resource as one buffered block and resolves iconkind names through a dictionary instead of a per-key `Enum.TryParse`, with identical results.
- Coverage floors raised to 57.0/52.0/52.5 % (net8/net10/net48) against the re-recorded 58.0/52.8/53.4 %; the geometry re-parse sample now measures the 18 longest path-data kinds (`None` excluded) instead of a fixed enum stride, and the Cards measurements state honestly what is warm/shared.
- The PERF currency guard now covers the whole measurement system — test sources, csprojs beyond the `<Version>` line and the CI test/coverage step lines — and checks the PERF Budgets column against the test constants. The MIGRATION walkthrough floor is pinned at 1.3.0 in the tool instead of being derived from the file it guards.
- The plain-net8.0 `Crystal.UI.LogicTests` suite is pinned by total and name list and now also runs on a Linux CI leg. Per-leg test artifacts carry leg-named coverage and snapshot-actual files, and the gates job attributes coverage by leg filename and rejects truncated pinned test names.

## [1.21.0] — 2026-12-25

### Changed

- Navigation selection runs through one serialized pump for the toggle funnel and the SelectNavigationItem command (latest request wins; toggles are re-asserted at latch time so UIA never shows an ungranted checked state), and NavigationRail now tracks IsSelected writes, skips invalid entries instead of throwing on load, and synthesizes icon-only toggle names without mutating Label.
- Non-selectable navigation items can no longer become the selection from any entry point, IsSelectable changes notify realized toggles immediately, and PropertyChanged(null) reconciles like an IsSelected change.
- DialogHost.Show cancellation now completes the task as cancelled (it previously completed with a null result); throwing opened handlers fault the Show task and close the dialog, and throwing closing handlers can no longer strand or block the close.
- TreeView BindableSelectedItem reaches items under collapsed parents (ancestors expand, with a traced give-up after bounded retries), the checkbox cascade reaches children generated after the check, and ancestors go indeterminate instead of computing state from a realized subset.
- SnackbarMessageQueue.PauseScope now actually pauses processing, vertical Sliders show their ticks, ProgressControl resolves its cancel caption at the template part (null content means the localized default) and falls back instead of throwing on an invalid PercentageStringFormat, and pressing Space to edit a DataGrid text cell inserts the space into the editor.

### Breaking changes

- SnackbarMessageQueue and DialogSession are sealed; subclassing them no longer compiles.

### Added

- Executed regression facts for the behaviors above (gate totals 457/406/396, logic suite still 39 cases).

## [1.20.0] — 2026-12-24

### Changed

- Revit plugin template: queued clash-search raises now carry the click-time input snapshot (edits made while the raise waits in the Revit queue no longer change the search), add+raise is atomic, and a duplicate phase-2 entry is ignored instead of aborting the running search.
- Template teardown is dead-first (closing the pane discards a finishing search instead of reopening the results window), and the pane ViewModel delegates are per-instance instead of process-global statics.
- Results window and CSV export now say "simulated" in the subtitle, the card description and the saved message; the CSV header is `ID` (was `Id`); the tolerance display normalization no longer rewrites values the format cannot represent exactly (the typed tolerance is searched).

### Added

- Executed template ViewModel concurrency facts (duplicate entry, teardown discard, click-time capture) and a TemplateHost link-completeness guard; the plain-net8.0 logic suite now has 39 cases.

## [1.19.1] — 2026-12-24

### Changed

- CI runs the three per-TFM test legs in parallel (per-leg artifacts, a gates job over the merged trx files, and an aggregator keeping the `Build and test (Windows)` required check); test infrastructure only.
- Coverage floors raised to 55.5 / 50.0 / 50.5 % (net8/net10/net48), and the template ViewModel tests now also run on the net10 leg.

### Added

- Round-12 full audit report (`docs/AUDIT-2026-12-round12.md`): P0 0 · P1 17 · P2 64 · P3 74, average 6.54 -> 6.77; slices 12-A..12-D proposed.

## [1.19.0] — 2026-12-24

### Added

- Template flag `--net8`: generates the Revit 2025 / 2026 variant (`net8.0-windows`, `Nice3point.Revit.Api.*` 2025.4.60) explicitly.

### Changed

- The Revit plugin template now defaults to the .NET 10 variant: `dotnet new crystal-revit-plugin` without flags generates a `net10.0-windows` project (still on the Revit 2025 API packages 2025.4.60), matching the current Revit hosts — Revit 2027 and the 2025.5 / 2026.5 point releases run on .NET 10, and a plugin binary targets its host's runtime. `--net10` is kept working as the explicit spelling of the default; `--revit2027` (2027 API) and `--revit2024` (net48) are unchanged. Flag precedence is now `--revit2027` > `--revit2024` > `--net8` > `--net10`. Already-generated projects are unaffected; regenerate (or retarget manually) to move an existing plugin between runtimes. The REVIT-PLUGIN guide, the template README and the CI variant comment were synced to the new default.

## [1.18.0] — 2026-12-24

### Added

- Directional margin tokens `Crystal.Margin.Left.*`, `.Top.*`, `.Right.*` and `.Bottom.*` at the spacing-scale steps the templates use (Left Xs–Xl; Top and Right Xs–Lg; Bottom Xs/Sm/Lg), with matching `CrystalThemeKeys.Margins.Left/Top/Right/Bottom` constants. On-scale `Margin` literals (uniform and one-sided at 4/8/12/16/24) and exact-match `Padding` patterns in the library themes now reference the spacing tokens via `DynamicResource` instead of literals, so a spacing retune edits the token file once. Off-scale optical literals (2/6dp steps, negative adjustments, asymmetric combinations) intentionally remain literal.

### Changed

- Previously dead tokens are wired at their natural sites: `Crystal.Margin.Sm`/`Lg` (uniform margin setters, demo), `Crystal.Padding.Control` (TabItem padding), `Crystal.Icon.StrokeThickness.Thin` (Slider thumb stroke), `Crystal.ToolTip.BetweenShowDelay`/`ShowDuration` (the ToolTip style now sets the delays from the tokens — 100 ms / 12 s instead of the WPF defaults 500 ms / 5 s), and `Crystal.Shadow.Color` (the Light/Dark scheme `DropShadowEffect`s reference it; the HighContrast effects keep their `WindowTextColor` at opacity 0). `tools/gen_tokens_doc.py` now counts all `Crystal.Shadow.*` keys including the color, and `TOKENS.md` is regenerated.
- Contrast audit (`tools/contrast_audit.py`): every HighContrast brush is pinned to its expected `SystemColors` entry (222 mappings asserted, previously 17 roles), so a remap, a missing brush or a new unpinned mapping fails CI; brush exemptions are a named per-brush list (82 entries with per-category justifications) instead of category predicates, so a new brush cannot escape the audit by matching a category.
- `docs/PERF.md` re-recorded from run 51594948036 (commit `03d70eefe237f07a0ca6b6ca40ce26c241c561c1`): icons 188.8/186.7/158.5 ms, theme 97.3/117.3/88.5 ms, Cards created+rendered 174.6/180.1/152.8 ms, resized 92.1/94.9/93.7 ms, switch at most 41.0 ms per direction, Show at most 91.7 ms; coverage 56.3/51.0/51.0 %. Budgets unchanged; every recorded value is within its budget.
- Docs and samples: the MIGRATION walkthrough bullets for 1.11.0–1.14.0 gained their omitted consumer-actionable clauses (combined-flag precedence, search-box name and live regions, reduced-motion popup placement, SearchHint ellipsis, scrim mapping); the RELEASE checklist now executes in written order (bump before the MIGRATION/PERF steps, human summary is step 5, PERF re-record after the green run with the exact fetch); all 12 READMEs gained the round-11 audit row (the docs index already carried round-10/11); `docs/A11Y-FOCUS.md` lists the navigation funnel, live-region announcements, pin-name state/culture and PopupBox name precedence checks. The clash severity legend now states the mapping (Critical = bodies intersect, Needs review = soft clearance-under-tolerance) in the sample rules window, the template pane and results window, and the search caption uses the capitalized tag form; the static previews and the published rules-editor composite show "Needs review" instead of "Warning".
- Test gate totals are now 439/382/382 (+4 `TypeInitializerTests` cases for the new `CrystalThemeKeys.Margins` nested classes); per-name lists regenerated from the green-legs trx actuals. The pt-PT localization pin is completed with `DataGrid.EmptyText` and both window pin tooltips (all 10 pt/pt-BR-differing strings now pinned).

### Removed

- Six dead theme tokens and their `CrystalThemeKeys` constants, which had no rendering proof anywhere in the repository: `Crystal.FontFamily.Brand` (a duplicate of `Crystal.FontFamily.Sans`), `Crystal.Motion.Shimmer`, `Crystal.Easing.EaseInOut`, `Crystal.Easing.ComboBox.Chevron`, `Crystal.Menu.Popup.MaxHeight` (the `MenuAssist.MaxDropDownHeight` default of 380 remains the contract) and `Crystal.Badge.MinHeight`. A consumer XAML reference to one now fails fast with a missing-resource error instead of silently doing nothing. XAML resource keys cannot carry `[Obsolete]`, so these were removed directly in this MINOR (the same approach as the 1.6.0 dead-type removal).

> **Errata (round 12, 2026-12-25):** the removals above were consumer-visible and should have been marked Breaking; the two `[Obsolete]` easing alias constants among them were promised removal in 2.0. The keys were dead (unreferenced anywhere in the repository) — see the narrow dead-token exception in `docs/SEMVER.md`. This note is the record; no restore is planned.

## [1.17.0] — 2026-12-24

### Fixed

- Public API snapshot generator (tests): property, event and method modifiers are rendered per accessor from one shared helper, so a setter-only visibility/virtuality change can no longer hide behind the getter; event remove accessors are always rendered (`[remove: ...]`, with none/hidden markers) and static events carry their modifier; generic variance is recorded once on the type header (`<out T, in U>`) instead of as prefixes at every use site; dynamic and tuple handling now covers by-ref, params-array, property and field shapes; tuple flattening above seven elements is driven by the flattened `TransformNames` (including Roslyn's `ValueTuple` rest wrapper) instead of assuming the 8th argument is always the rest tuple. Five new generator facts pin the shapes the live API does not exercise yet (sealed override, init, volatile, dynamic, remove accessor, variance, 8/9-element and nested tuples), calibrated per runtime because custom-modifier reflection visibility differs between .NET Framework and .NET (Core). The snapshot baseline was refreshed from CI actuals; the public API itself is unchanged.
- Built focus guard (`AccessibilityFocusTests`): removed the any-focus-trigger short-circuit — descendant-element and template triggers must now show the same setter evidence (`TriggerShowsFocusTreatment`) as template triggers, and `ItemDrawsFocus` requires visible/opacity/border/background setter evidence over all MultiTrigger conditions instead of accepting any highlighted/selected/focused trigger. The BCL ctor-less and no-theme-style skip sets are pinned by name (StickyNoteControl; 34 no-style types), so a control silently leaving the guard's coverage fails CI.

### Changed

- `docs/PERF.md` re-recorded from run 51579098801 (commit `6707544e454d614fba1b3aeed0fac5ee88094140`): icons 150.4/143.3/127.5 ms, theme 47.1/49.2/45.9 ms, Cards creation 96.5/86.0/86.9 ms, resize 53.3/52.7/53.3 ms, switch at most 22.5 ms per direction, Show at most 59.9 ms. `tools/bump_version.py --check` now also fails when any `src/Crystal.UI` source changed since the recording commit, so the table cannot silently go stale across releases.
- Release pipeline (OPS-02): the tag pack job is split into a credential-less `pack-build` (pack, verify, SBOM generation; `contents: read`, checkout without persisted credentials), `pack-release` (the only job holding `contents: write`/`id-token: write`/`attestations: write`: download artifacts, attest, create the GitHub Release), and `pack-publish` (`contents: read`: NuGet push with the secret, isolated from MSBuild, plus the completion confirm gate).
- SBOM (CycloneDX): own-package purls/bom-refs lowercased to match dependencies; file components and the metadata component carry bom-refs/purls (metadata component renamed to `BIMSoftwareDev.Crystal.UI`); a `dependencies` graph links the metadata component to files, packages, embedded and generated components; dependencies are deduplicated by purl (the per-TFM nuspec groups no longer triplicate bom-refs), exact-version dependencies throw when their nuspec is missing while ranged versions warn and are noted in the step summary, and purl segments are URL-encoded. Embedded third-party components (Lucide, Feather, Inter, Comfortaa, Geist Mono) gain `purl`, font `version` (name-ID5), SHA-256 `hashes` computed from the shipped files, `supplier` and verbatim `copyright` (Feather now carries the `(c)` form from the licence file). Template-generated dependencies are enumerated with pinned versions (Nice3point.Revit.Api.RevitAPI/RevitAPIUI 2024.3.60/2025.4.60/2027.4.0 per variant, System.Text.Json 8.0.6) and the Templates entry states it is content-only.
- `tools/bump_version.py --check`: the MIGRATION walkthrough gate now requires a bullet for **every** released version from the walkthrough floor (1.3.0), not only the current version as a substring. Backfilled: the missing 1.10.4 bullet, the missing 1.3.4 bullet, and the 1.10.1 bullet's `ShadowConverter` shared-frozen-effect note. Earlier walkthrough-completion claims were overstated; the gate now keeps the walkthrough complete by construction.
- `docs/RELEASE.md`: the forgiven-gate expiry text (1.14.0-train deadline, expired in its own release) is replaced by a rolling review rule — owner: the `BIMSoftwareDev` account owner; re-decide at every MINOR before tagging; the gate may carry one forgiven MINOR past the 1.16.0 review (this release), after which the next MINOR either publishes or the train pauses until `NUGET_API_KEY` exists.
- Branch ruleset (owner-side setting, applied via API): strict up-to-date branches required, `Analyze Python` and `Analyze Actions` added to the required status checks, and a `pull_request` rule added.
- Test gate totals are now 435/378/378 (five new snapshot-generator facts); per-name lists regenerated from the green run's trx actuals.

## [1.16.0] — 2026-12-24

### Fixed

- `ThemeManager.SetTheme`: a partial apply failure no longer flips the global variant and announces success. The switch is aborted, already-applied themes are rolled back to the old variant (best effort), `Theme` stays unchanged and `ThemeChanged` is not raised. `Register` now applies before registering (a throwing apply leaves no half-initialized theme registered), and the `CrystalTheme` code constructor initializes before selecting globally.
- `ElevationInfo` (internal): shadows are cached by the scheme dictionary instance, not the whole `CrystalTheme` root, so a long-lived host no longer retains up to three full theme graphs; the active-instance shortcut is verified against the instance's actually-applied scheme and resolved outside the cache lock from a volatile hint (no per-conversion target snapshot). Shadow resolution moved behind an ordinal facade so Theming no longer references Controls; `ElevationMarginConverter`/`ElevationRadiusConverter` relocated to `Converters/` (same namespace, themes unchanged) and made null-safe.
- `SharedResourceDictionary`: the cycle check now runs before a snapshot is cached (a rolled-back cyclic graph cannot poison later requests), the per-thread cache is bounded (64 entries, wholesale eviction), a null `Source` clears the contribution like `ResourceDictionary.Source` instead of throwing, and the shallow, flattened copy semantics are documented.
- The diverged `HalfToCornerRadiusConverter` copies in CheckBox/RadioButton assists are one shared internal converter now (converter-parameter offset; the CheckBox behavior is reproduced exactly at the default offset).
- HighContrast `Crystal.Brush.Overlay` is now the literal black scrim at 0.5 opacity, same as Light/Dark, instead of `WindowTextColor` (white under dark HC themes brightened the dimmed content). `contrast_audit.py` asserts the literal matches Light's and that text over the composited scrim keeps 4.5:1 under both HC polarities (21:1 dark, 5.32:1 light).
- `SideNavigation`: the Checked/Unchecked funnel now only accepts this host's own item toggles (toggles inside item content and nested navigations are no longer hijacked), direct `IsSelected` writes are reconciled into `SelectedItem` (selecting adopts, deselecting the current item clears), non-selectable items are rejected on every entry point before the WillSelect event, a toggle without an item DataContext is not selection input, and legacy templates binding the select command to the toggle itself are not invoked twice.
- `PopupBox` toggle automation name: visible text content now outranks the localized default (WCAG Label-in-Name), a name supplied by the toggle style/template is respected, and the localized default is re-read when the popup opens so a runtime culture switch is picked up.
- `CrystalWindow` pin toggle: name and tooltip are re-read from `CrystalStrings` on template apply and on every toggle, so a runtime culture switch is picked up at the next toggle instead of freezing the template-load language.

### Changed

- `CrystalThemeKeys`: the 31 constants added in 1.14.0 are re-homed to match their token prefixes and sibling patterns — `Fonts.Size*`/`Weight*`, new `Margins`, `Windows` and `Easings` homes, `Strokes.IconStrokeThickness*` variants, `Paddings.ToolTip*` — with obsolete aliases (removal in 2.0) left at the old locations and documentation unified to the sibling form.
- Test gate totals are now 430/373/373 (new realized/executed facts for the lifecycle, funnel, PopupBox and pin behaviors, plus parity cases for the new key classes); per-name lists regenerated from the green run's trx actuals.

## [1.15.0] — 2026-12-24

### Fixed

- Template (P0): the clash pane's finite-tolerance check was inverted — every finite tolerance was rejected and NaN/Infinity were admitted (shipped in the 1.13.0/1.14.0 templates). Validation and capture now share one pure `ToleranceValidation` helper (finite, non-negative, invariant), pinned by a new plain-net8.0 logic test suite that runs on any OS plus executed ViewModel facts on windows-latest.
- `SideNavigation`: the toggle re-assert after a veto/cancel/re-click wrote a local `IsChecked` value, freezing the toggle against later binding pushes — it now clears the local value and lets the one-way binding re-push. Selection is also serialized: toggles arriving during an async WillSelect callback are latched (latest request wins) instead of racing to completion out of order.
- `SideNavigation`: `WillSelectNavigationItemCallbackAsync` polarity now matches its documented contract (returning `false` cancels the selection; the code did the opposite). Flip existing callbacks that returned `true` to veto.
- `SideNavigation`: setting `SelectedItem` crashed with a NullReferenceException when `NavigationItemSelectedCommand` was not set (the command DP defaults to null and was dereferenced unguarded) — found by the new realized funnel tests.
- Template handler: the `Dispatcher` is now captured at startup on the Revit UI thread (`PluginApplication.InitializeSearchHandler`, called from `OnStartup`; the constructor throws when there is none) instead of a static field initializer on an unverified thread, and no code path treats a null dispatcher as "already on the UI thread" any more.
- Template taxonomy: the Status/Snackbar split (short status fragment vs full snackbar sentence) is now applied on the handler-failure and phase-2-cancel paths too, and simulated results are labeled in the results window title and in the exported CSV header row.

### Changed

- `NavigationRail`: automation-name synthesis now also covers `FrameworkElement` icons (their automation name, else type name) and image icons, not only pack-icon kinds and strings.
- Test gate: the pinned per-name lists now fail closed when a list file is missing, compare ordinally, and assert distinctness; regenerated from the green run's trx actuals (415/358/358).
- `docs/REVIT-PLUGIN.md` section 5: the handler and ScanAsync snippets are resynced to the shipped semantics (startup dispatcher capture, split abort sentences, validation + busy gates).

## [1.14.1] — 2026-12-24

### Documentation

- Round-11 audit report (`docs/AUDIT-2026-12-round11.md`): 157 findings (P0 1 · P1 11 · P2 55 · P3 90), average 6.54 (from 6.85). Report only; the P0 (inverted finite-tolerance check in the generated template, shipped since 1.13.0) heads slice 11-A.

## [1.14.0] — 2026-12-24

### Changed

- Tab indicator contrast (F10-DSGN-01/02): the Light `Tab.Indicator` moves from `Crystal.Palette.Coral.3` to `Coral.4` (2.29:1 → 3.03:1 on Muted, passing on Background/Card/Muted/Secondary), the HighContrast overlay scrim maps to `SystemColors.WindowTextColor`, and the contrast parser now reads literal and `Transparent` brushes and fails loudly on any defined brush it cannot parse (223/223 brushes per scheme; HighContrast 223 mappings of 223 defined).
- Severity taxonomy unified (F10-UXW-01/02): stub and sample rows use only `Critical` / `Needs review` (no more `Warning`/`Info` severities), the pane severity tag colors by severity, rule tags read "Soft · under X mm" like the search window, `AbortSearch` separates the short `Status` fragment from the full Snackbar sentence (cancelled, already-running and no-model paths carry both), and the completion count pluralizes ("1 clash").
- Naming and guards (F10-UXW-05, F10-I18N-01/03/08): the window pin toggle's automation name follows its checked state (Pin/Unpin like its tooltip), `ComboBox.SearchHint` uses the single ellipsis glyph in all 21 cultures, the caption-name guard also scans Setter-form `AutomationProperties.Name`, and the pt Tab strings are pinned in tests.
- Snapshot generator latent shapes (F10-QA-03/04): the public-API snapshot now renders sealed overrides, init-only accessors, volatile fields, event remove-accessor asymmetry, array rank, generic variance, enum underlying types, `params`/`dynamic`/tuple parameters and the obsolete error flag, so those breaking changes can no longer pass silently.

### Added

- `CrystalThemeKeys` constants for every Metrics token (F10-DSGN-08): 31 new constants (FontWeight, Margin.Xs–Lg, Easing, Icon stroke thickness, Padding.ToolTip, Window sizes).
- Per-name test gate (F10-QA-05): CI pins the sorted test-name list per framework (`.github/test-names/`) next to the totals, so a deleted case compensated by a new one still fails.
- MIGRATION walkthrough completed (F10-DOCS-01): entries for 1.10.2, 1.10.3, 1.11.0, 1.12.0 and 1.13.0, enforced by `bump_version.py --check` requiring the current version's bullet; RELEASE checklist gains the MIGRATION, labeling and PERF re-record steps plus compare-link/attestation verification (F10-DOCS-02/07, F10-PM-02/04), the docs index lists `releases/` (F10-DOCS-04), and all 13 READMEs gain the round-10 audit row and blockquote links (F10-DOCS-03).
- SBOM identifiers (F10-UP-02/OPS-05): dependency components carry `purl`/`bom-ref`, embedded third-party components carry stable `bom-ref` ids, and a licence lookup failure now warns instead of silently shipping an unlicensed entry.
- PERF header synced (F10-QA-12/F10-PERF-02): the perf test header quotes the current budgets and the relative-with-cap window budget; PERF.md states the recorded run is provenance, not freshness.

## [1.13.0] — 2026-12-24

### Changed

- Template handler hardening (F10-CON-01–04): the fault continuation marshals through the `Dispatcher` captured when the handler was created (never `TaskScheduler.FromCurrentSynchronizationContext()`, which throws without an ambient context), phase-1 and escaped phase-2 faults are traced, the pending queue holds per-raise entries so a denied or faulted raise removes only its own entry, and a throwing `Raise()` is traced and reported as denied.
- Pane teardown releases a queued search (F10-CON-02): `RemoveFromHandlerQueue` aborts the still-queued busy state (`IsBusy` without a running phase 2), and each `Unloaded` step is individually guarded so one fault cannot skip the remaining cleanup.
- Phase-2 thread affinity (F10-CON-06): a re-entrant `ExecuteSearchAsync` aborts the duplicate instead of stranding busy; progress reports through a dispatcher-marshal `IProgress<double>` and the `finally` finish is marshaled to the dispatcher captured at entry.
- Tolerance validation (F10-CON-12): non-finite values (`NaN`, infinities — checked via `IsNaN`/`IsInfinity` for net48) and same-set searches (A = B) are rejected up front, and `CaptureInput` fails fast instead of silently falling back to 10.
- Clash search log (F10-CON-05): the log moves to a per-plugin path (`%LOCALAPPDATA%\<PluginAssemblyName>\clash-search.log`, from the assembly name) so template-based plugins no longer share one file, and failure sentences name the log only when registration succeeded (`ScanFailedStatus` is computed from `SearchLogPath`).
- CSV export (F10-CON-07): catch-all error handling with tracing, formula-injection prefixing (`'`) for values starting with `=`, `+`, `-`, `@`, tab or CR, and an async `StreamWriter` write (net48-safe) instead of a synchronous UI-thread `File.WriteAllText`.
- Stub honesty (F10-CON-08): a completed search now reports "(simulated results — replace ClashScanService with a real collect)" in the pane status, and the generated README plus the guide disclose the stub.

### Added

- Template package readme (F10-CON-14): `templates/README.md` packed via `PackageReadmeFile` (variants, flag precedence, stub and log-path disclosure); the root README tree comment no longer advertises the Templates package as published (aligned in all 13 readmes, nuget readme regenerated).
- Documentation (F10-CON-09/10/13): the REVIT-PLUGIN guide's handler and raise snippets now match the shipped template (dispatcher observation, `_cancelRequested` reset, raiser try/catch, denied `Status`, service-owned `Task.Run` wording); a "Locked-down (offline) environments" section documents the offline restore variant (also in the generated README); the sample README gains a standalone-vs-Revit hosting note.
- Template flags (F10-CON-11): the net48 shim exclusion now respects combined-flag precedence (`--revit2027` output no longer leaks `NetFrameworkShims.cs`), and `template.json` documents the precedence `--revit2027` > `--revit2024` > `--net10`.

## [1.12.0] — 2026-12-24

### Changed

- Navigation selection is driven by the item toggles (F10-CMP-01, F10-A11Y-02): `SideNavigation` funnels `Checked`/`Unchecked` from the item `ToggleButton`s through the same selection logic as `SelectNavigationItemCommand`, so keyboard and UIA Toggle activation select exactly like a mouse click. On cancel, veto (`WillSelectNavigationItemCallbackAsync` returning true) or re-clicking the already-selected item, `IsChecked` is re-asserted from `IsSelected` instead of diverging from it; the item templates no longer bind the command.
- Rail items synthesize an automation name when `Label` is empty (F10-A11Y-01): `NavigationRail.InitItems` traces a warning and stores the icon-kind name as the label (rail items render no label text), so icon-only rail toggles are never unnamed.
- `ComboBoxItem` selected state has a fill (F10-CMP-02): the `IsSelected` trigger sets `PART_ItemBorder` background to `Crystal.Brush.Selected` (highlight/hover layer above it), and the focus-ring corner radius aligns to `Crystal.Radius.MenuItem`.
- Window header command containers are no longer tab stops (F10-CMP-03): the `CrystalWindowCommandsItem` style restores `IsTabStop=False`/`Focusable=False`; the caption and command buttons inside remain tabbable.
- Slider ticks sit inside the padded root (F10-CMP-04): the reserved tick rows moved into `PART_Root`'s inner grid so consumer `Padding` insets ticks and track alike, and `PART_FocusRing` is scoped to the track row.
- `TreeView` virtualization pin completed to the `ListView` set (F10-CMP-05): `ScrollViewer.PanningMode=Both`, `VirtualizingPanel.VirtualizationMode=Recycling`, `VirtualizingPanel.ScrollUnit=Pixel` setters and the template `PanningMode` binding. The PopupBox toggle is named in code regardless of template (F10-A11Y-06, below), and the PART_ smoke guard now checks declared part types (F10-CMP-07).
- Searchable `ComboBox` naming and empty-state announcements (F10-CMP-06, F10-A11Y-09): `PART_SearchTextBox` carries the localized `CrystalStrings.ComboBoxSearchTextBox` name; the ComboBox `PART_EmptyState` and DataGrid `PART_EmptyText` are polite live regions.
- Focus guards tightened (F10-A11Y-03/04/05): the text guard requires showing setters (not `Collapsed`/`Opacity 0`/`Transparent`) on the effective template only and exact focus-property names; the built-style guard requires a focus trigger that actually shows `PART_FocusRing`, enumerates keyed-only BCL styles, and pins delegating exemptions to styles that hide the host visual or non-tabbable hosts.
- A nameless `PackIcon` leaves the automation tree (F10-A11Y-10): `OnCreateAutomationPeer` returns no peer unless `AutomationProperties.Name` is set, so decorative icons inside named parents are silent instead of announced by kind name.

### Added

- Localized default name for the icon-only `PopupBox` toggle (F10-A11Y-06): `CrystalStrings.PopupBoxMoreActions` ("More actions") applies when `ToggleAutomationName` is null or empty, on template apply and on property change.
- Two `CrystalStrings` properties with keys in all 21 resource files: `ComboBoxSearchTextBox` (`ComboBox.SearchTextBox`) and `PopupBoxMoreActions` (`PopupBox.MoreActions`).

## [1.11.0] — 2026-12-24

### Changed

- Theme/motion lifecycle has a single owner (F10-ARCH-01, F10-A11Y-07): `ThemeManager` is now the only `SystemParameters.StaticPropertyChanged` subscriber in the library. The replaceable `MotionDurations.ReducedMotionChanged` slot (last constructed theme won) is gone — `MotionDurations` exposes a multicast `ReducedMotionRefreshed` notification raised by `ThemeManager` after the per-theme refresh, and `CrystalTheme` no longer registers itself on construction. Running `PackIcon` spins now stop when reduced motion turns on, and `PopupBox` placement key times collapse to instant under reduced motion.
- `ThemeManager.SetTheme` applies before flipping `ThemeManager.Theme` (F10-ARCH-01): if every registered theme fails to apply, the old variant keeps being reported (with a trace summary) instead of announcing a switch that never happened; partial failures are counted and traced. The `_targets` registry is lock-guarded and iterated via snapshots (F10-ARCH-08).
- `SharedResourceDictionary.Source` is transactional (F10-ARCH-02): load failures and detected cycles restore the previous source and merged contribution, and a cycle now throws `InvalidOperationException` naming the URI instead of silently leaving a half-switched state. Instances merge private copies of cached snapshots (cached snapshots never escape, so consumers cannot mutate shared state through `MergedDictionaries`), and cycle checks memoize the descendant closure (F10-PERF-06).
- `ElevationInfo` moved from `Controls` to `Theming` and caches shadows by (variant, source dictionary instance) with per-variant scheme snapshots; `CrystalTheme.ApplyTheme` preloads shadows so the first elevated render pays no cold scheme parse (F10-ARCH-03/07).
- The shadow opacity-mask cache is bounded at 128 entries with oldest-first eviction and test hooks (F10-PERF-01); Navigation VisualState durations are back to `StaticResource` (freeze-safe; reduced-motion refresh reaches later-created templates as documented) (F10-ARCH-05); the duplicated check-box/radio-button `AddCornerRadiusConverter` copies are deduplicated into `Converters` (F10-ARCH-07).

## [1.10.4] — 2026-12-24

### Added

- `docs/AUDIT-2026-12-round10.md` — the round-10 full audit by thirteen roles (133 findings: P0 0 · P1 10 · P2 54 · P3 69; average 6.69 → 6.85) with synthesis-verified regressions from slices 9-A–9-C (navigation ToggleButton divergence, template handler fault paths, contrast coverage denominator 221 of 223) and proposed slices 10-A…10-D. Report-only release — no code changes.

## [1.10.3] — 2026-12-24

### Changed

- Release and publish hardening (F9-OPS-01–05, F9-PM-01/02/04/08): the manual Publish floor is documented in `publish.yml` and `docs/RELEASE.md` (releases >= v1.3.7 carry the exact asset set its verifier asserts; older releases fail by design); `RELEASE.md` records the `NUGET_API_KEY` decision point (unset `ALLOW_UNPUBLISHED_RELEASE` the same day the secret lands, publish the newest release, verify liveness manually — the confirm gate never queries nuget.org) and the proven-vs-unproven state of the Publish exercise (verification proven on v1.6.0 assets in run 51480686002; first real push still unproven). Publish now asserts tagged-tree parity (library csproj `<Version>` == tag, dated CHANGELOG heading) mirroring the pack job; its verifier fails with named messages on duplicate asset names and malformed digests and selects SBOM hashes by `alg == 'SHA-256'`; the `ls-remote` tag checks in ci.yml (pack job) and publish.yml run authenticated (`persist-credentials: true`, token removed in the post step). The bump gate is ROOT-relative (passes from any working directory) and requires a non-empty human summary; the pack job throws when `docs/releases/<version>.md` is missing instead of silently falling back, and the confirm step warns on forgiven releases. Any future release artifact must be added to publish.yml's expected set in the same change (commented in ci.yml's release step).
- Release SBOM third-party components (F9-UP-11): the CycloneDX SBOM now lists the embedded Lucide icons (ISC), the Feather-derived subset (MIT), the embedded Inter/Comfortaa/Geist Mono fonts (OFL-1.1 with their copyright lines), the Templates package, and dependency licences resolved from restored nuspecs when available — previously it was a file inventory plus the library package only.
- Dependabot, cache and CodeQL coverage (F9-OPS-08/10/11/12): Dependabot gains nuget entries for `/templates` and `/tests/Crystal.UI.TemplateHost` (`Directory.Build.props` noted as package-free); both setup-dotnet cache keys include `Directory.Build.props`; CodeQL gains `Analyze Python` (over `tools/`, build-mode none) and `Analyze Actions` jobs next to the manual C# analysis (all three green on their first run). The gen-locks workflow was exercised end-to-end (run 51513918384): regenerated locks are content-identical to the committed ones (CRLF line endings only). Dependabot alerts verified live via API (0 open alerts; security updates enabled).
- The `upstream-v1.0.0` baseline tag is now annotated at the same commit (`db199fa`, peeled ref verified) instead of lightweight, and `docs/UPSTREAM.md` teaches the annotated recreate-and-force-push form for future syncs (F9-UP-09).
- `docs/SEMVER.md` codifies the F9-PM-03 labeling lesson: judge a release by what consumers observe, not diff size or file type — theme-XAML/test diffs that change rendered visuals are behavior changes (1.8.1's focus visuals should have been a MINOR under the forward rule).

## [1.10.2] — 2026-12-24

### Changed

- Template clash-search recipe hardened (F9-CON-01–09): the handler captures the target ViewModel per raise in a queue (a denied second raise can no longer overwrite the queued first caller's slot and strand its pane busy); with no active document the search aborts with "Open a model first" instead of running phase 2 to a misleading success; phase 2 now covers faults from its setup onward (busy always cleared in `finally`, the handler observes the task) and applies results on the UI dispatcher captured at entry; Cancel pressed while the event is still queued is remembered and honored before phase 2; pane input is validated before raising (both element sets required, tolerance parsed invariantly, non-negative and shown back); pane teardown cancels and dequeues the search and closes the results window, rescan subscription is symmetric, a results window shown without a ViewModel says so instead of failing silently, and Export/Rescan are disabled while busy. The template registers a Trace listener (per-user `clash-search.log`) so the trace its error sentences point at actually exists, and scan vs I/O failure sentences are differentiated.
- Demo and sample wording finished (F9-UXW-01–09): the Button showcase round icon button is named; Hard/Soft remains the clash-*type* axis with a one-line legend in the Rules window (severity Critical / Needs review stays in the results), history tags spell out "critical" in one colour; sample locale formats unified (comma grouping, `12 Jun · 09:41`, `2 min 08 s`, spaced units); the sample README names the real controls (pinned by a new guard test); the demo's version announcements are pinned to the current version by `bump_version.py` in one precision; the demo brand form is unified to `Crystal.UI` in chrome and headings; the house ellipsis glyph, realistic empty-state hints and the "Confirmation (Accept / Cancel)" pair; the template pane's primary action is the verb "Run clash search" with one success sentence and an initial status of "Ready".
- Documentation and localization sync (F9-I18N-01/02/03, F9-DOCS-01–12): the MIGRATION upgrade snippet sets both cultures (plus the `DefaultThread*` pair); the MIGRATION version walkthrough is newest-first with the previously missing releases (1.3.2/1.3.3/1.3.8/1.6.1/1.8.1/1.9.0/1.9.1 and newer) and a generic checklist pin; the contrast-audit instructions are scoped to the shipped palettes; the RELEASE checklist creates `docs/releases/<version>.md` before commit (no fallback body) and lists the SBOM asset; REVIT-PLUGIN §2/§3/§5 snippets match the shipped template (High Contrast subscription, `MainWindowHandle`, handler queue) and cite PERF.md instead of stale figures; SEMVER lists the `Crystal.Margin.*`/`Crystal.Easing.*`/`Crystal.Icon.StrokeThickness.*` families and points at the support window; the COMPANY-THEME `App.xaml` snippet gains the default presentation namespace; LOCALIZATION qualifies its headline claim and lists the template as not localized (the template README now states its English-only stance); localized SDK lines match the root scope; audit indexes gain rounds 7–9 in every README with link parity preserved; two-scheme phrasing replaced by three schemes.

### Fixed

- The character counter converter formats both branches with the culture it is given instead of mixing interpolated current-culture text with an invariant branch (F9-I18N-09).
- Satellite wording (F9-I18N-07/08): the pt satellite's Tab strings use Portugal forms (`separador`, `deslocar`) instead of pt-BR `aba`/`rolar`; the tr password pair uses one noun (`şifre`) for show/hide. Both pairs are pinned by the spot-fix test alongside the new ProgressControl custom-format scale fact, the character-counter culture fact, neutral-fallback alias rows (`nn-NO`/`en-GB`/`en-AU`) and a scan guard requiring every theme `AutomationProperties.Name` site to be a localized `x:Static` binding or an allowlisted data/template binding (F9-I18N-04/05/06). Test totals 401/350/350.

## [1.10.1] — 2026-12-24

### Changed

- Golden inventories are cross-checked against code (F9-QA-01): the new `Every_sample_window_has_a_golden` and `Every_template_view_has_a_golden` facts derive the sample window types and the template host view types and assert equality with the golden lists, so a new sample window or template view without a golden fails in CI instead of shipping untested (net8 test total 393 → 395).
- Template smoke now also builds a generated project with the shipped `nuget.config` byte-identical (F9-QA-02): the relative `LocalFeed` source the template ships is populated from the packed library instead of rewriting the generated config, proving the no-`<clear/>`, corporate-feed-preserving config restores exactly as generated.
- The focus text guard is structural now (F9-QA-03): themes are parsed as XML, each style's BasedOn chain is resolved, tabbability follows the effective (last-wins) setters with WPF type defaults as the fallback, `MultiTrigger` `.Setters` are read, a keyboard-focus trigger that restyles any named template element counts as the element drawing its own focus state (including the `IsFocusVisible`/`IsKeyboardFocusVisible` assist translations), delegating containers and internal hosts mirror the built-style guard, and every template-ring exception must match an evaluated style.
- Contrast audit coverage (F9-DSGN-02): `X.Foreground` text pairs are derived from the scheme keys (14 new pairs), focus-ring and sidebar-ring UI pairs cover every surface they render on, text on the subtle/banner/header surfaces is hand-paired, and the audit now fails when a scheme brush appears in no audited pair and is not in a classified exemption category (hairline borders, chart series, palette ramps, status dots, translucent state overlays). Recording run result: 221/221 brushes covered.
- Elevation shadows are cheaper to produce (F9-PERF-03): `ShadowOpacityMaskConverter` caches frozen mask brushes by (width, height, blur radius) and `ShadowConverter` caches one frozen effect clone per distinct effect values (keyed by every copied property, so a theme switch never serves the previous theme's shadow). No visual change.
- Performance measurements are honest again (F9-PERF-01–05): `docs/PERF.md` is re-recorded from run 51497999203 with a Headroom column; Card construction and the resize size-sets are inside the timed regions; the theme switch is measured per direction with a render pump over a larger tree (cards, a list box, a data grid); geometry is a cache-cleared sampled re-parse (index warm), min of 3. Budgets retuned to the recorded margins (icons 400 ms, Cards 600/300 ms, switch 150 ms each way, geometry 25 ms, Show 500 ms). `bump_version.py --check` now also requires PERF.md to cite the run its table was recorded from.
- Coverage gate (F9-QA-04): per-TFM line-coverage floors raised to 55/49/49 % (the 1.10.0 tag run recorded 55.6/49.8/49.8 %); duplicate cobertura reports for a TFM must agree within 0.001 and the minimum counts, so a stale duplicate report can no longer mask a coverage drop. `docs/PERF.md` records the floors and the recorded values.

## [1.10.0] — 2026-12-24

### Added

- Navigation selection now exposes the UIA toggle pattern: SideNavigation/NavigationRail items are ToggleButtons (new `Crystal.ToggleButton.Ghost` style) whose checked state reflects `IsSelected` one-way (the routed select command stays the single selection path), and SideNavigation items gained the Label-based automation name the rail already had (F9-A11Y-01/F9-CMP-02).

### Changed

- Window caption buttons (minimize/maximize/restore/close, the dialog close button and header command items) are keyboard-tabbable like the pin toggle instead of being explicitly unreachable (F9-A11Y-02/F9-CMP-05).
- Slider ticks: the tick bar gets a reserved row (above for TopLeft, below for BottomRight) with explicit height and TickFrequency binding, so ticks actually render; vertical sliders still show no ticks (documented in the demo and COMPONENTS) (F9-CMP-01).
- TreeView virtualization pinned like ListBox (`IsVirtualizing`/`IsVirtualizingWhenGrouping`/`CanContentScroll` style setters + template binding; the redundant template trigger is removed) (F9-CMP-04).
- Motion tokens refresh mid-session when the OS animation setting changes — newly begun animations and newly created controls honor it (template storyboards resolve durations at load; DialogHost durations bind dynamically; a running timeline keeps its begun duration) — and ProgressBar smooth animation plus PackIcon spin honor reduced motion in code (F9-ARCH-15).

### Fixed

- ComboBoxItem focus visual: removed the later `{x:Null}` setter that shadowed the 1.8.1 FocusVisualStyle, and the focus guard now evaluates the effective setter (last-wins within a style, derived before base) (F9-DSGN-01/F9-A11Y-03).
- `DialogHost.Show` no longer blocks on a synchronous host lookup: the full overload awaits `GetInstanceAsync` (the sync lookup remains only in the obsolete members) (F9-ARCH-03/F9-CMP-15).
- `SharedResourceDictionary` caches immutable per-URI snapshots instead of the owning instance, so switching one instance's source cannot mutate co-sharers' views; registration before load plus a transitive merged-descendant check close the indirect-cycle hole (F9-ARCH-02).
- Disabled opacity at the five literal sites (GridSplitter, PackIcon) now uses `Crystal.Opacity.Disabled` (F9-CMP-06).

## [1.9.2] — 2026-12-24

### Added

- `docs/AUDIT-2026-12-round9.md` — the round-9 full audit by thirteen role auditors at `3e7540c`: average 6.69 (round 8: 6.62), 164 findings (P0 0 · P1 8 · P2 54 · P3 102), with slices 9-A…9-D proposed; round 8 is closed except the carried external items.

## [1.9.1] — 2026-12-24

### Added

- Release gate in `tools/bump_version.py --check`: a dated current-version CHANGELOG section now requires `docs/releases/<version>.md` (the human release summary) to exist (F8-PM-06).
- The templates package now packs `LICENSE.txt` and `NOTICE.md` beside `LICENSE-THIRD-PARTY.txt` and credits the upstream author (`Authors: andreev777; BIMSoftwareDev`, with `PackageProjectUrl`) (F8-UP-02).

### Changed

- All GitHub Actions are pinned to Node 24-native majors by SHA: checkout v7, setup-dotnet v6, upload-artifact v7, attest-build-provenance v4 (now also attesting `.snupkg`) and codeql-action v4 (F8-OPS-02).
- Pack-job tag checks reach parity with the docs: `bump_version.py --check` runs inside pack, the CHANGELOG heading must be dated, and the peeled annotated-tag ref must equal `HEAD` (F8-OPS-08).
- Support-window wording aligned with the per-fix-batch cadence: only the newest 1.x is supported (no calendar promise, no LTS); `SECURITY.md` states the same window (F8-PM-03).

### Fixed

- Manual Publish workflow can actually succeed: it downloads the SBOM it verifies, asserts the exact release asset set (three packages + SBOM) with SHA-256 digests and SBOM file hashes, verifies attestations for `.snupkg` too, and checks the tag strictly (shape, annotated peeled ref, on main) on the tagged tree before pushing (F8-OPS-01/06).
- The confirm-the-release gate wording is truthful: it inspects the NuGet push outcome only (never queries nuget.org); the log line distinguishes an accepted push from a forgiven failure, and `docs/RELEASE.md` says so (F8-OPS-04).
- Third-party attributions corrected from the fonts' own name tables (Comfortaa/Geist Mono holders, Inter URL), the duplicated Inter line removed from the OFL appendix, and Feather-derived Lucide icons now carry their MIT notice; the duplicate stale PR template is merged into the canonical one and removed; README fork blockquotes mention audit rounds 6 and 7 in all languages; the CONTRIBUTING translation count is clarified (F8-UP-01/03/04/06/10).

## [1.9.0] — 2026-12-24

### Added

- Template: the clash pane hosts a `DialogHost` (`Identifier="ClashSearch"`) and `docs/REVIT-PLUGIN.md` documents the async dialog recipe — dialogs are shown from pane code, never from inside an ExternalEvent handler (F8-CON-06).
- New theme tokens: `Crystal.Margin.*` uniform thicknesses (the type-correct `Margin` counterpart of the `Crystal.Spacing.*` doubles), named icon stroke weights (`Crystal.Icon.StrokeThickness.Thin/Light/Medium/Strong/Bold/Heavy`) and `Crystal.Easing.Quadratic` (F8-DSGN-02/04/05).

### Changed

- Template ExternalEvent recipe restructured to the two-phase pattern: the handler collects a snapshot synchronously in the API context and never commits a transaction around fire-and-forget async work; the pane marks itself busy before raising and reports a denied raise instead of running outside the API context; results-window rescan goes through the same ExternalEvent with the pane settings (F8-CON-01/02/03).
- Theme literals tokenized: the three Double-to-Margin sites use `Crystal.Margin.*`, eight icon stroke literals use the named weights, eight inline easings use `Crystal.Easing.*` tokens, and the dialog window corner binds `Crystal.Radius.LgValue`; remaining asymmetric spacing/radius literals are documented as accepted optical sizes (F8-DSGN-02/03/04/05).
- Quick-start prose in all 13 READMEs now names all three built-in schemes (Light, Dark, High Contrast) (F8-DOCS-02).

### Fixed

- Template: CSV export is owned by the results window, escapes every field, writes UTF-8 with BOM for Excel and reports save failures instead of crashing the Revit host; search failures no longer point at a log nothing writes (F8-CON-04, F8-UXW-05).
- Generated `nuget.config` no longer clears inherited package sources, so a corporate feed configured in the user-level NuGet.Config stays available (F8-CON-05).
- Samples/demo: remaining icon-only buttons named (ignored-pair remove/download in the rules window, demo drawer toggle), sample vocabulary unified on Clash rules / Ignored pairs with Critical/Warning severity, sample README numbers reconciled (47/12/35), the bounding-box culling claim given its before/after pair, and the demo fictional v2.4 update replaced with current-version (1.9) fiction (F8-UXW-01/02/03/04).
- Localization: the second recipe snippet now sets `CurrentCulture` as well as `CurrentUICulture`; regional-alias prose corrected (`nn-NO` has no satellite and falls back to neutral English); alias tests added for pt-AO/zh-SG/zh-HK and the pt password pair + hu caption verbs pinned by a spot-check fact; the ProgressControl custom-format scale (0–100) documented in `docs/LOCALIZATION.md` and the `PercentageStringFormat` XML doc (F8-I18N-01/04/06/07).
- `docs/A11Y-FOCUS.md`: High Contrast key count corrected to 223 per scheme (212 semantic + 11 palette), the same set in all three schemes (F8-DOCS-03).

## [1.8.1] — 2026-12-23

### Changed

- Golden baseline inventories derive from code again (the sample window list, an explicit template list) instead of the PNG folders — folder-derived lists were circular and could not catch a stale or missing golden (round-8 F8-QA-01).
- Golden failure artifacts (`*.actual.png`) are written under `TestResults/actual-goldens/` instead of beside the baselines, and the baseline inventory again forbids committed `*.actual.png` files (F8-QA-05).
- The public API snapshot now distinguishes `override` from `virtual`, records `const`/`static`/`readonly` field modifiers, `protected internal` members, generic constraints, and `ref`/`out`/`in` parameters (F8-QA-04).
- The focus guards now cover BCL-typed controls this theme styles, excuse focus rings per style block (with named template-owned exceptions), and assert that every composite exemption still exists (F8-QA-03).
- Performance tests measure honestly (round-8 F8-PERF-01…04): `Card` creation + resize (bitmap recreation), theme switching over a populated window, cold-cache geometry parses, `CrystalWindow` Show with a render tick; fractional-millisecond timings throughout; the window ceiling is retuned to a quarter of the theme budget and the window test asserts its own theme measurement. `docs/PERF.md` re-recorded from the 1.8.0 run.
- `tools/bump_version.py` manages the fork ("after") pin in MIGRATION.md and asserts the upstream ("before") example stays at the 1.0.0 baseline (F8-PM-02/F8-DOCS-01).

### Fixed

- `ElevationInfo` reads shadow effects from the active theme's already-parsed scheme dictionary instead of re-parsing the scheme file on first use (F8-PERF-05).

## [1.8.0] — 2026-12-23

### Changed

- `ThemeManager.SetTheme` now isolates each registered theme application: one faulty theme no longer blocks the switch for the others (F8-ARCH-01).
- `SharedResourceDictionary.Source` switching replaces the dictionary contents: previously merged shared dictionaries and duplicate merges are dropped (F8-ARCH-02).
- `DialogHost.IsDialogOpen` is `[Obsolete]` in favor of `IsDialogOpenAsync` (F8-ARCH-03).
- `SnackbarHelper` standalone shows dispose their own cancellation source when their await settles and trace failures instead of faulting unobserved tasks (F8-ARCH-04).
- `SideNavigation.IconForeground` and `SideNavigation.SelectionBackgroundOpacity` are `[Obsolete]` — not consumed by the item template since 1.4.0; scheduled for removal in 2.0 (F8-CMP-04).
- Converter convention documented: theme templates use `Converter.Instance` singletons; the three keyed registrations in `Themes/Converters.xaml` remain for the window-chrome templates and consumers (F8-ARCH-05).

### Fixed

- Slider `TickBar` margins now follow `TickPlacement` (BottomRight); vertical sliders still show no ticks because `TickBar` is horizontal-only (F8-CMP-01, partial).
- ListBox template `ScrollViewer` binds `CanContentScroll` and scrollbar visibility from the `ListBox`, and virtualization when grouping is enabled (F8-CMP-02).
- Corrects the 1.4.0 entry: navigation items were not converted to `ToggleButton`s in 1.4.0 (the conversion was reverted before that release over an implicit-style clash); they remain `Button`s with a visual-only selected state, and the UIA toggle pattern stays deferred (F8-CMP-03 errata). NavigationRail items now carry an accessible name from `Label` (F8-A11Y-01, partial).
- PopupBox main template toggle now honors `ToggleAutomationName` (it was bound only in the Floating variant) (F8-CMP-05/F8-A11Y-04).
- DataGrid select-all corner button has a designed keyboard-focus indication (F8-A11Y-03).

## [1.7.0] — 2026-12-23

### Added

- `Crystal.Radius.PopupBox.Value` double token (the `.Value` twin of `Crystal.Radius.PopupBox`, mirroring the Popover pattern) and `CrystalThemeKeys.Radius.PopupBoxValue`.

### Changed

- Golden baseline inventories are derived from code again (the sample window list, an explicit template list) instead of the PNG folders — folder-derived lists were circular and could not catch a stale or missing golden (round-8 F8-QA-01). The PART_ guard now also verifies every `[TemplatePart]` annotation against the realized template (F8-QA-02).

### Fixed

- PopupBox toggle card bound the `CornerRadius` token `Crystal.Radius.PopupBox` to the double `UniformCornerRadius` DP, which silently failed to convert and fell back to the default radius while the hover/pressed layers used 24 (F8-DSGN-01); it now binds `Crystal.Radius.PopupBox.Value`. Added guard tests that every `UniformCornerRadius`/`FontSize` DynamicResource resolves to a double token.

## [1.6.1] — 2026-12-23

### Added

- Audit round 8 report (`docs/AUDIT-2026-12-round8.md`): thirteen role auditors, 141 findings (P0 0 · P1 10 · P2 52 · P3 79), average score 6.62 (round 7: 6.38). No public API changes.

## [1.6.0] — 2026-12-23

### Added

- Slice 7-D of the round-7 audit (the last slice): the asynchronous DialogHost API
  (`CloseAsync`, `GetDialogSessionAsync`, `IsDialogOpenAsync`; the synchronous methods are
  `[Obsolete]`); `CrystalStrings.DialogConfirm` / `DialogCopyTextToolTip` / `DialogCopyDetails`
  restored as `[Obsolete]` aliases (the 1.3.6 removal corrected); the generated
  `Crystal.Radius.PopupBox` key and the `Crystal.FontSize.Xs` token; third-party license texts
  (ISC + SIL Open Font License 1.1) packed into both packages as `LICENSE-THIRD-PARTY.txt`; new
  performance budgets for theme switching, the first PackIcon geometry parse and a real
  `CrystalWindow` Show, plus an absolute per-window ceiling; the CodeQL check is now required by
  the branch ruleset; dialog templates render in every scheme in tests, a HighContrast render
  smoke covers every control, exempted control shapes are pinned, template `PART_` names are
  contract-checked, and contrast pairs are derived from the scheme keys.

### Changed

- Support window stated (`.github/SUPPORT.md`, `docs/ROADMAP.md`): the newest 1.x release is
  supported for at least 90 days, no LTS branch. `docs/SEMVER.md` records the forward rule
  (observed-behavior changes are features and ship as MINOR) and closes the 1.3.6 exception. The
  baseline tag `upstream-v1.0.0` was force-moved from the root commit to the 1.0.0 release merge
  (`db199fa`); see `docs/UPSTREAM.md`.

### Fixed

- Dead internal types removed and the three missed public converters obsoleted (removal in 2.0);
  one clipboard retry policy shared by the dialogs and DialogHost; `CrystalTheme` initialization
  is retryable after a failed registration; palette collection is cycle-guarded; the drawer
  shadow fade honors reduced motion; palette brushes are defined statically in the Light/Dark
  schemes; the PopupBox corner, icon stroke, demo captions and sample display headings use
  tokens instead of literals; the release upload no longer clobbers existing assets; the
  templates package ships the third-party licenses and credits the upstream author.

## [1.5.0] — 2026-12-23

### Added

- Slice 7-C of the round-7 audit: `PopupBox.ToggleAutomationName` for naming an icon-only popup
  toggle; a localized, keyboard-focusable DataGrid select-all corner (`DataGrid.SelectAll` in all
  21 languages); automation names on the demo's and sample's icon-only controls (theme switch, tree
  trailing buttons, icon-size showcase, rule delete, set swap); tr-TR percent-pattern and
  shipped-template caption-name guard tests.

### Changed

- Sample vocabulary unified on "clash search" with severity (`Critical`/`Warning`) kept apart from
  status (`New`/`In progress`/`Resolved`); the sample numbers reconcile (12 critical + 35 soft = 47,
  card shows 35); "Ignorings" → "Ignored". Demo brand and framework voice unified (`Crystal.UI`,
  .NET Framework 4.8 + .NET 8 + .NET 10, v1.4 demo data). `docs/LOCALIZATION.md` prescribes setting
  both cultures, documents the regional-alias fallback and scopes the unlocalized command/icon texts.

### Fixed

- Three translations: pt-PT hide-password now uses the Portugal term, ja dialog Accept is 承認,
  hu Minimize/Maximize are verbs (Kisebbítés/Nagyobbítás). Template failure snackbars no longer leak
  raw exception text. Dialog XML docs say "Accept", not "OK". The README SDK requirement names
  .NET SDK 10.0.100+ as required.

## [1.4.1] — 2026-12-23

### Fixed

- Slice 7-B of the round-7 audit: the template results window recreates after close and opens owned by
  the Revit main window; the template ships a real `ClashSearchHandler` ExternalEvent (created once,
  `Raise()` checked, Transaction in `Execute`) mirrored in the REVIT-PLUGIN recipe; Export writes a real
  CSV and Search again rescans and dismisses its Loading snackbar; the net48 Square opt-out is a runtime
  check and the net48-only shim is excluded from other variants at generation (CI asserts both); the
  net48 deployment list and CI gate now include the full System.Text.Json closure (`System.Buffers`,
  `System.ValueTuple`). The fallback install path in all 13 READMEs names
  `BIMSoftwareDev.Crystal.UI.*.nupkg` and packs with `-o artifacts`; `bump_version.py` moves
  `[Unreleased]` notes under the dated heading and guards the sample and MIGRATION pins; contributor
  docs teach the three-scheme sync and the COMPANY-THEME examples compile as copied.

## [1.4.0] — 2026-12-23

### Added

- Slice 7-A of the round-7 audit — this is a MINOR release (new template behavior in Slider/ListBox/
  ToggleButton/Navigation counts as features, per the forward rule now stated in SEMVER.md):
  `Slider` renders tick marks and a keyboard-focus ring; `ListBox` virtualizes by default and
  `ListBoxItem` has a disabled state; the global `ToggleButton` template finally binds `Padding`;
  `NavigationRail` renders icon-only items; the vertical Expander header has a disabled state;
  elevation shadows follow the active scheme (Dark is light-edged, HighContrast has none) instead of
  always using the Light scheme; the demo grew Slider and ListBox sections.
- A built-style focus guard (every tabbable control has a FocusVisualStyle or its own focus ring),
  `virtual`/`abstract` pinned in the public-API snapshot, and a 50-Card default-elevation render
  budget test.

### Fixed

- `SharedResourceDictionary` no longer merges a dictionary into itself when its `Source` is re-set to
  the same URI, and stale cache entries are dropped on URI change. A throwing theme-change
  subscriber no longer blocks the remaining notifications. A throwing Snackbar action callback no
  longer strands the message (logged instead of rethrown), the queue loop survives a faulty message,
  and the available-signal is published/cleared under the queue lock. Recursive theme-dictionary
  walks are cycle-guarded. DrawerHost, Snackbar, ToolTip and ShadowAssist code animations respect
  reduced motion. SideNavigation selection is a solid Primary background with the label and icon
  inheriting the selected foreground (item is now a ToggleButton, so the selection is exposed to
  UI Automation). `TOKENS.md` now lists every metric (font weights and easings included), every
  generated radius key, and the shadows of all three schemes.


## [1.3.8] — 2026-12-23

### Added

- The round-7 audit report (`docs/AUDIT-2026-12-round7.md`): 13 role auditors at `89567a2`, 143 findings
  (P1 13, P2 57, P3 73), average 6.38 (round 6: 6.31), and the slice plan 7-A…7-D.

## [1.3.7] — 2026-12-23

### Added

- Slice 6-D of the round-6 audit (release, performance, product and upstream — the last slice):
  a CycloneDX SBOM (`Crystal.UI-<version>-sbom.cdx.json`) in every GitHub Release; `LICENSE.txt` and
  `NOTICE.md` inside the nupkg; `packages.lock.json` for every project with `--locked-mode` restores in
  CI and CodeQL; rulesets for `main`/`develop` and `v*` tags, Dependabot alerts and private vulnerability
  reporting enabled; the `upstream-v1.0.0` baseline tag and `docs/UPSTREAM.md`; `docs/ROADMAP.md` and
  `.github/SUPPORT.md`; a virtualization smoke test (1,000-row grid).
- The Revit template: the `ExternalEvent` recipe in `docs/REVIT-PLUGIN.md` (the Revit API from a
  modeless window, the window `Owner` pattern); the results window actually opens after a scan and
  reuses its saved placement.

### Changed

- Release pipeline: strict `vX.Y.Z` tag regex; the GitHub Release is created by the first-party `gh`
  CLI (no third-party release action); the release body keeps the version heading and date, leads with a
  one-line summary and closes with the Full Changelog compare link; the manual Publish workflow verifies
  asset hashes, names and package contents before pushing. CodeQL no longer persists credentials, scans
  PRs to `develop` too, and push/schedule runs are not cancelled.
- Performance budgets: warm-up + min-of-three everywhere, the shared-dictionary cache cleared before each
  timed theme build, the window budget is half the same-run theme build with **no floor**, and the theme
  budgets are 200 ms (net8/net48) / 350 ms (net10); the icon index memory is asserted (< 3.1M chars).
  The dialog fallback reuses the registered theme instance instead of building a second theme, and icon
  search no longer runs `Enum.ToString()` per query. Golden tolerance tightened (0.002 → 0.001) and the
  coverage floors ratcheted (53% net8, 47% net10/net48); the public-API snapshot now includes the
  protected surface, and the theme-structure scan covers every static resource key, not only `Crystal.*`.
- Template: the `.addin` `<Assembly>` is the plain file name next to the manifest (Revit does not expand
  `%APPDATA%`); the pane ViewModel uses the library `RelayCommand` (Cancel enables while busy) and the
  required install file list is documented.


## [1.3.6] — 2026-12-23

### Added

- Slice 6-C of the round-6 audit (documentation, content and localization truth): the password reveal
  button announces "Hide password" while the password is shown (`CrystalStrings.PasswordBoxHidePassword`
  in all 21 languages); guard tests for satellite `{n}` placeholders, untranslated copies of the neutral
  text, template strings following a culture switch, and the `zh-CN` / `zh-TW` culture aliases; the Revit
  template ships a `nuget.config` with a local feed and documents it (the package is not on nuget.org yet);
  `.github/ISSUE_TEMPLATE/config.yml`.

### Changed

- One dialog accept label everywhere: `ShowConfirmDialogAsync` now defaults to `DialogAccept` ("Accept")
  like the dialog windows; the copy-text button tooltip and automation name are both "Copy text".
  `ProgressControl` renders the default percentage with the culture percent pattern (`P0` — tr-TR shows
  `%50`); `PercentageStringFormat` now defaults to null. The demo teaches the fork package
  (`BIMSoftwareDev.Crystal.UI`) and repository; header and carousel buttons have real tooltips and
  automation names; one term ("Clash search") across the template and the sample; en-US digit grouping
  in the sample; `RevitThemeSync` also follows Windows High Contrast changes; the template's `--revit2027`
  precedence over `--revit2024`/`--net10` is now implemented in the csproj conditions and the source
  modifiers; the template results window has a localized-style empty state. `docs/RELEASE.md` is rewritten
  to match `ci.yml` (annotated tag on `main`, the `ALLOW_UNPUBLISHED_RELEASE` variable, the manual
  publish workflow); the README quick start paths work from the clone root in all 13 READMEs, which now
  name the three schemes (Light, Dark, High Contrast) and carry the net10 badge; `docs/MIGRATION.md`
  covers 1.2.0 → 1.3.x; `docs/LOCALIZATION.md` no longer claims English-literal accessibility names or a
  theme rebuild on culture switch. The docs-site decision is recorded in `docs/README.md`: markdown in
  the repository, no DocFX.

### Removed

- `CrystalStrings.DialogConfirm`, `DialogCopyTextToolTip` and `DialogCopyDetails` and their resx keys —
  use `DialogAccept` and `DialogCopyText` (`Dialog.CopyText`).

### Fixed

- Japanese `Window.Restore` was the word for "undo"; it now means restoring the window size. The Revit
  guide's theme-build numbers are the `PERF.md` ones (~29 ms net8 / ~22 ms net48); the nonexistent
  "unregister the pane in the exit handler" is removed; `A11Y-FOCUS.md` counts 212 brush keys.

## [1.3.5] — 2026-12-23

### Fixed

- Slice 6-B of the round-6 audit (`F6-ARCH-01` … `F6-ARCH-10`, `F6-DSGN-04` … `F6-DSGN-12`, `F6-CMP-05`,
  `F6-CMP-08`, `F6-CMP-09`, `F6-CMP-10` noted, `F6-DOCS-10`, `F6-PM-10`): the `http://schemas.crystalui.dev/xaml`
  namespace now maps `Crystal.UI.Controls`, `Crystal.UI.Converters` and `Crystal.UI.Localization`, so the
  quick-start `<crystal:CrystalWindow>` compiles (with a parse smoke test); the four dead `CrystalThemeKeys`
  constants resolve now (`Crystal.Brush.Skeleton` in every scheme, `Crystal.FontFamily.Brand`,
  `Crystal.Badge.MinHeight`, `Crystal.Motion.Shimmer`) and a guard test resolves every constant;
  code-driven animations read their durations from the theme (`MotionDurations`, with the built-in timings
  as fallbacks) at the actionbar and tree-collapse sites; High Contrast synthesizes the
  `Crystal.Brush.Palette.*` brushes from the Light palette names, so `PaletteBrush` rendering there no longer
  misses its keys; `CrystalTheme.Theme` documents its process-wide effect; the converter resources live in
  one dictionary (`Themes/Converters.xaml`) instead of nine copies, and the duplicate focus trigger in the
  text box template is gone; `ClearText` is internal and the API snapshot excludes the `Internal` namespace
  and the XAML-generated helper type; the light scheme no longer carries a designer note into `TOKENS.md`;
  the radius scale is documented in `docs/TOKENS.md` (generated section); the tool-tip delay metrics are
  wired (`ToolTipService` setters, the menu popup max height) and `ToolTipAssist` defaults to the token
  value; single-value margins/paddings and exact-match corner radii use the spacing/radius tokens; easing
  functions are shared tokens (`Crystal.Easing.*`, the two one-off keys moved into `Metrics.xaml`);
  typography has the missing size/weight tokens and the demo uses them; elevation shadows are per theme
  (Light unchanged, Dark light-edged, High Contrast none); `SideNavigation`, `NavigationRail`,
  `ListSortDirectionIndicator` and `Snackbars` finally have templates, `Slider`, `ListBox`/`ListBoxItem`
  and a global `ToggleButton` style exist, and the READMEs no longer promise styles for `DatePicker`,
  `Calendar` and `RichTextBox`, which keep the default Windows styles; the demo gained navigation and
  resizable-text-box sections. `F6-DSGN-11` (hue tag keys) is accepted as an intentional feature and
  `F6-CMP-10` (the two switch templates) is left duplicated — both noted in the audit.

### Deprecated

- The converters the theme never used are marked `[Obsolete]` (removal in 2.0), as are the three
  `GroupBoxAssist` members whose messages did not name a removal version.


## [1.3.4] — 2026-12-23

### Fixed

- Slice 6-A of the round-6 audit (`F6-A11Y-01` … `F6-A11Y-09`, `F6-CMP-01` … `F6-CMP-10`, `F6-DSGN-01` … `F6-DSGN-03`,
  `F6-QA-01`, `F6-QA-02`, `F6-QA-05`, `F6-QA-06`, `F6-QA-11`): the High Contrast grid/list headers and the
  `State.Foreground` triggers no longer paint text that disappears on `Highlight` (a local `Foreground` on the
  caption, actionbar and dialog buttons is gone, so the state triggers win); `Snackbar` and `Banner` are live
  regions and `SnackbarMessage.Title` is shown again; the focus ring of `CheckBox` and its switch variants
  follows `CheckBoxAssist.IsFocusVisible` (new read-only attached property, like the radio button's) and uses
  the `Crystal.FocusRing.Thickness` token in all three templates; a clickable `Tag` shows its hover and
  pressed layers; `ButtonAssist.IconForeground` and `ButtonAssist.TextMargin` are read by the button template
  (`CoalesceValueConverter`); the clear, reveal and close icon buttons are 24×24 and reachable by keyboard;
  the Light warning banner icon is darkened to meet 3:1 and audited; the logo palette resolves in High
  Contrast; `Button.xaml` no longer references the missing `ToolTipInitialShowDelay` key; finite theme
  motion durations are zeroed while the Windows animation setting is off (the indeterminate progress
  duration is kept); `contrast_audit.py` also audits the `State.Foreground` pairs, the
  warning icon pair and the High Contrast `SystemColors` mapping; the focus and icon-only guards were
  throwing false negatives (the Setter form of `FocusVisualStyle`, a derived icon-button list, the dialog
  close and copy buttons named); the High Contrast theme is instantiated by tests with its system colours
  compared, `ThemeManager.GetSystemTheme()` is tested, and the dialog windows render in a smoke test;
  `docs/A11Y-FOCUS.md` states the real key count, the `Input` mapping and the reduced-motion mechanism.

## [1.3.3] — 2026-12-23

### Added

- `docs/AUDIT-2026-12-round6.md` — the round-6 audit of the design system and the library by thirteen roles
  (architect, design system designer, component engineer, accessibility, QA, performance, localization,
  content design, docs, consumer, product manager, devops, upstream): the register of 145 findings
  (P0 0, P1 19, P2 71, P3 55), the score table round 5 → round 6 and the follow-up plan (slices 6-A … 6-D).
  The audit ran read-only on `3d12b50` (v1.3.2); the round-6 findings are the state of that commit.

## [1.3.2] — 2026-12-23

### Fixed

- The clash sample screenshots, the docs composites and the preview CSS show the theme of 1.2.0/1.3.0
  (round-5 `F5-DS-08`): the preview tokens follow the current schemes — `--border` `#E0E6EB`/`#2F3742`,
  `--border-soft` `#EFF2F5`/`#151B23`, and a new `--input` `#818B98`/`#656C76` for fields, checkboxes,
  switches and outline buttons — the stale `#D1D9E0` border is gone from every image, the four screenshots and
  the three composites were re-rendered from the previews with headless Chromium, and the sample README names
  the new colours.

## [1.3.1] — 2026-12-22

### Changed

- The public API snapshot records more of the contract (round-5 `F5-QA-05`): `sealed` / `abstract` on types,
  the base type and the implemented interfaces, the default value a dependency property registers, the
  `static` modifier of a property, `[Obsolete]` on properties, fields and events, and the default values of
  optional parameters. The baseline `PublicApi.snapshot.txt` was regenerated from the CI run.

## [1.3.0] — 2026-12-22

### Fixed

- Template variants (round-5 `F5-CON-03`, `F5-CON-06`, `F5-CON-07`, `F5-ARCH-05`, `F5-CON-11`): the `.addin`
  manifest now carries the year of the variant (2024 / 2025 / 2027) — three manifest files in the template,
  one selected per variant via `sources` modifiers; the template's `RevitThemeSync` selects
  `CrystalThemeVariant.HighContrast` when Windows High Contrast is on; the results window of the Revit 2024
  variant (`NETFRAMEWORK`) uses the non-layered `Crystal.Window.Square`; the package-path CI smoke builds
  the `--net10` variant too, and the template symbols say that `--revit2027` wins over `--revit2024` /
  `--net10`.

- CI gates hardened (round-5 `F5-QA-01`, `F5-QA-02`, `F5-OPS-02`, `F5-OPS-03`, `F5-OPS-05`, `F5-OPS-06`,
  `F5-OPS-08`, `F5-ARCH-03`, `F5-ARCH-04`): the test gate asserts the expected total per TFM (net8 361,
  net10 318, net48 318) and a line coverage floor per TFM (net8 50 %, net10 45 %, net48 45 %; a TFM without a
  coverage file fails); the visual goldens are behind a `CRYSTAL_GOLDENS` constant instead of the exact
  `NET8_0` symbol; the pack job checks that the tag is on main and asks the remote for the exact tag refs,
  passes `GITHUB_REF_NAME` / `VERSION` through the environment, creates the GitHub Release before the NuGet
  push and fails the run when nuget.org was not updated unless the repository variable
  `ALLOW_UNPUBLISHED_RELEASE=true` is set; a new manual `Publish (manual)` workflow pushes the packages of an
  existing release to nuget.org once a key exists; both jobs have `timeout-minutes`, checkouts do not
  persist credentials, dependabot watches the root build props package, and the tests project silences
  VSTHRD001 for its dispatcher runner.

- High Contrast and the focus ring (round-5 `F5-DS-01`, `F5-DS-02`, `F5-DS-03`, `F5-DS-04`):
  `Crystal.Brush.Input` is mapped to `SystemColors.WindowFrameColor` (it was the window colour, so text
  fields had no visible border in High Contrast); the Underlined tab indicator uses the new semantic
  `Crystal.Brush.Tab.Indicator` (Light/Dark = the Coral.3 palette colour it had, High Contrast =
  `HighlightColor`) instead of a palette brush that scheme did not define; the `FocusRing*` brushes are
  opaque again (`Opacity=0.5` put the ring at 2.16:1 Light / 1.88:1 Dark, below 3:1).
- Dark theme: the Primary and Destructive hover/pressed overlays darken the base colour now (`Blue.6`@0.3 /
  `Blue.7`@0.5, `Red.6`@0.3 / `Red.7`@0.5, the Light values). They lightened it and the label fell to
  3.87:1 (hover) and 2.95:1 (pressed) against white (`F5-DS-05`).
- High Contrast state text (round-5 `F5-DS-02`): the hover/selected fills of High Contrast are
  `SystemColors.HighlightColor`, so the text on them has to be `HighlightTextColor` — the new
  `Crystal.Brush.State.Foreground` token (Light/Dark = the normal text colour, High Contrast =
  `HighlightTextColor`) is used by the hover/pressed/selected triggers of the buttons (Outline, Ghost,
  Secondary), ListView items, TreeView items, DataGrid rows, ComboBox items, menus (top level and submenu)
  and the tab item. `CrystalThemeKeys.Brushes.StateForeground` is new.
- High Contrast state foregrounds extended to the tab strip buttons (`Tab.Parts.xaml`, pressed) and the
  expander headers (`Expander.Header.xaml`, `Expander.Header.Vertical.xaml`); the structural High Contrast
  tests (`ThemeTokenParityTests`): the field borders differ from the surface, the state fills are
  `HighlightColor` with `HighlightTextColor` text, and every `Crystal.Brush.*` the theme XAML references is
  defined in the High Contrast scheme (`F5-DS-07`).
- `tools/gen_components_doc.py --check` is a CI step, and the pin toggle entry of `docs/COMPONENTS.md` is
  a `DemoSection` of `WindowView.xaml` again (a `ToggleButton` bound to `Window.Topmost`), so running the
  generator no longer deletes a hand-written line; the docs index names the tool (`F5-DS-11`, `F5-QA-06`,
  `F5-DOC-05`).
- `tools/contrast_audit.py` reads the brush opacity, audits the `FocusRing*` non-text pairs and the
  composited state pairs (text on a hover/pressed/selected overlay over its base surface) at 4.5:1; the
  `docs/A11Y-FOCUS.md` wording about what the automated tests cover matches the tests (`F5-DS-09`,
  `F5-QA-07`).

### Changed

- The stale `1.2.0` / `1.0.1` pins in `docs/MIGRATION.md`, the sample README and the sample csproj comment
  moved to `1.3.0`, and the bug-report form suggests `1.3.0` (`F5-CON-10`).
- Release integrity (round-5 `F5-ARCH-02`, `F5-CON-01`): the pack job checks that the library package carries
  `lib/net48`, `lib/net8.0-windows7.0` and `lib/net10.0-windows7.0` — the three target frameworks the template
  variants can emit — so no variant can silently fall back to an older asset; `tools/bump_version.py --check`
  fails when `[Unreleased]` still has notes while the current version's CHANGELOG section is already dated.
- The 12 READMEs and `docs/REVIT-PLUGIN.md` say that neither `BIMSoftwareDev.Crystal.UI` nor
  `BIMSoftwareDev.Crystal.UI.Templates` is on nuget.org yet and how to get them meanwhile: the `.nupkg` of the
  latest GitHub Release, `dotnet pack`, a local feed, the template from the sources (`F5-DOC-06`, `F5-CON-04`).
- Repository hygiene (`F5-OPS-07`): the seven `pr/*` branches are deleted (each was an ancestor of
  `upstream-pr`, which stays as the archive of the upstream-facing work), GitHub issues are enabled so the
  issue templates are reachable, and the local `main` matches `origin/main`.
- The documentation list of the READMEs and the table of `docs/README.md` name the same documents with the same
  one-liners (audit rounds 1 and 2 are in the README list too) and `docs/RELEASE.md` names
  `tools/bump_version.py` (`F5-DOC-12`).

- The NuGet readme (`README-nuget-eng.md`) links at `main` instead of `develop`, so the links of a published
  package open the released tree (`F5-DOC-11`; regenerated with `tools/gen_nuget_readme.py`).
- The CHANGELOG has one subsection per type per version (1.2.0 had two `### Changed`, 1.1.0 two
  `### Fixed`) and plain backticks instead of the escaped ones that rendered literally in the GitHub release
  body (`F5-DOC-09`, `F5-DOC-10`); `docs/RELEASE.md` asks for both in its checklist. `docs/PERF.md` states
  that the 8 scene goldens run on all three target frameworks while the 42 page, sample and template goldens
  are net8-only (`F5-QA-03`).

- Startup performance budgets (round-5 `F5-CON-08`, `F5-QA-04`): a `CrystalWindow` must now cost less than
  half of the theme build measured in the same run (the old fixed 400 ms per window was 25× the net8
  baseline, so a window that rebuilt the theme still passed); the window test warms up with one window before
  timing three, because the first window of a process pays the JIT. `docs/PERF.md` gains the net10.0-windows
  measurements (previously it said net10 "uses the same net8 budgets" with nothing measured) and the spread
  seen across runs.

- Documentation tells the truth after the net10 move (round-5 `F5-DOC-01` … `F5-DOC-08`, `F5-CON-05`,
  `F5-ARCH-06`): the READMEs (12 languages) and `CONTRIBUTING.md` name the .NET SDK **10.0.100+** that
  `global.json` pins (`.NET 10 SDK` added to the SDK bullet, the build comment updated), the English README says
  three projects, `docs/REVIT-PLUGIN.md` says `CopyLocalLockFileAssemblies` is `true` in the template and sizes
  the plugin folder at ~6 MB (the assembly is 5.6 MB) and describes `--net10` as experimental (no 2025.5 /
  2026.5 API package exists yet; the 2024/2025/2026/2027/TFM lists in `CONTRIBUTING`, `RELEASE`, `SECURITY`,
  the bug-report form and the template package Description now include net10); `docs/PERF.md` states the real
  budget ratios (per-window 25×); the stale 1.1.0 pins in `MIGRATION.md` and the sample README are 1.2.0; the
  unused `DemoViewScene.BaselinePath` helper is gone; `README-nuget-eng.md` is regenerated.

- `docs/README.md` — the documentation index (every guide of `docs/` with one line, the extra files and the
  tools that keep the documents honest), listed first in the Documentation section of all 12 READMEs;
  `docs/PERF.md` is in that list too; the version badge of `Window.xaml` explains why its corner radius is
  not a `Crystal.Radius.*` token.

### Added

- `BaselineInventoryTests` guards the golden folders against stale images (`F5-QA-08`): every PNG under
  `VisualBaselines` must be the baseline of a test case of the target framework and every test case must
  have its PNG; the case lists of the golden tests (`VisualRegressionTests.Scenes` with `CaseName`,
  `SampleWindowGoldenTests.BaselineNames`, `TemplateViewGoldenTests.Baselines`) are the single source of the
  names.

- `docs/AUDIT-2026-12-round5.md` — the round-5 by-role audit: 68 findings (P0 1, P1 13, P2 28, P3 26), the scores and the follow-up plan; linked from the docs index and all 12 READMEs.
- `net10.0-windows` target of the library and of the test project: the Revit API of Revit 2027 — and of
  the Revit 2025.5 / 2026.5 point releases — is .NET 10. The package now ships `net48`,
  `net8.0-windows` and `net10.0-windows` assets; the behaviour tests run on all three in CI, the visual
  goldens stay on net8.0-windows (WPF on .NET 10 rasterizes text slightly differently — see `docs/PERF.md`).
- The `crystal-revit-plugin` template grows `--revit2027` (`net10.0-windows`, `Nice3point.Revit.Api.*`
  2027.4.0) and `--net10` (the 2025/2026 API packages on `net10.0-windows`, for a 2025.5 / 2026.5 host).
- `global.json` moves the SDK pin to 10.0.100 (`rollForward: latestFeature`); CI installs .NET 8 and .NET 10.

## [1.2.0] — 2026-12-19

### Breaking

- The default UI language is **English** (it was Russian in 1.1.0): the neutral resource is
  `Resources/Strings.resx`, Russian moved to the satellite `Resources/Strings.ru.resx`, and the assembly
  declares `[assembly: NeutralResourcesLanguage("en")]`. An application that wants Russian sets
  `CultureInfo.CurrentUICulture` to `ru-RU` (see `docs/MIGRATION.md` and `docs/LOCALIZATION.md`); a culture
  without a satellite now gets English instead of Russian. The public API is unchanged — this release
  is **1.2.0** (`docs/SEMVER.md` records the deliberate exception).

### Changed

- CodeQL runs on every push to `main`/`develop`, on pull requests to `main` and weekly
  (`.github/workflows/codeql.yml`, `csharp`, manual build because the solution is an `.slnx`); the manual
  Windows accessibility pass has its checklist in `docs/A11Y-FOCUS.md` ("Manual pass on Windows").
- Performance budgets cover the per-window cost (round-4 `F4-PE-03`): `StartupPerformanceTests` creates three
  `CrystalWindow` instances on one shared theme and asserts under 400 ms per window, writes the measurement
  to the startup summary; `docs/PERF.md` names the warm-JIT scope of the numbers and the shared-theme rule.
- Release tags are annotated and guarded (round-4 `F4-OP-07`): the `pack` job fails on a lightweight tag
  (`git cat-file -t` must print `tag`), `docs/RELEASE.md` shows `git tag -a vX.Y.Z -m "Crystal.UI X.Y.Z"`,
  and the existing `v1.1.0` tag was re-created as an annotated tag; the repository has a tag ruleset for
  `v*` (no deletion, no move) and a branch ruleset for `main` (no deletion, no force-push; administrators
  may bypass).
- Motion tokens are enforced (round-4 `F4-DS-07`): two more `Crystal.Motion.*` durations (`Instant` 0.08 s,
  `Long` 0.8 s) next to `Fast`, `Normal`, `Slow` and `ProgressIndeterminate`, and the 73 raw `Duration` literals
  of 23 theme dictionaries now reference them (`Duration="0"` stays a literal); the dictionaries that use a
  motion token merge `Tokens/Metrics.xaml`; `ThemeDictionaryStructureTests` fails on a raw non-zero duration.
  Durations moved by at most 0.05 s (`0.12/0.14/0.15` → `Fast`, `0.16/0.18` → `Normal`, `0.3` → `Slow`,
  `0.85` → `Long`); `docs/TOKENS.md` regenerated.
- Round-4 P2 batch 2: `ThemeManager.Subscribe` holds the handler strongly until disposed and
  `ThemeManager.SubscribeWeak` is the explicit weak subscription (an inline lambda is no longer dropped by
  the GC); `tools/bump_version.py` bumps the library, the template package and the template's pinned
  `Crystal.UI` version and moves `[Unreleased]` of the CHANGELOG to the new version (`--check` in CI);
  `Microsoft.VisualStudio.Threading.Analyzers` moved to `Directory.Build.props` (a build-time analyzer for
  every project, not a package reference of the library); `LICENSE.txt` names the upstream author and the
  Crystal.UI contributors; the nullable annotations of the public API are noted.
- Round-4 P2 batch: `Crystal.Window.HeaderHeight`, `Crystal.Window.HeaderPadding` and `Crystal.Window.LogoSize`
  tokens replace the raw header metrics of `Window.xaml`; the READMEs' repository tree shows `src/`,
  `templates/`, `tests/`, `tools/` and `docs/`; `ReadmeLocalizationTests` now also compares the fenced code
  blocks and the file link targets of every translation with `README.md`; a `CONTRIBUTING.md` section on
  visual goldens and README translations; the golden comparison accepts a height drift of up to 2 px;
  `docs/LOCALIZATION.md` states that right-to-left languages are not supported; the CI runs on pushes to
  `upstream-pr`, keeps the `test-results` artifact for 14 days and caches NuGet in the pack job;
  `docs/COMPONENTS.md` documents `ShowPinButton`; the migration checklist names 1.1.0.
- The Revit plugin template ships as the `BIMSoftwareDev.Crystal.UI.Templates` NuGet template package
  (`templates/Crystal.UI.Templates.csproj`, `PackageType=Template`): `dotnet new install
  BIMSoftwareDev.Crystal.UI.Templates`. CI packs it and installs the template from the package for the
  smoke builds, and fails when the `BIMSoftwareDev.Crystal.UI` version the template pins differs from the
  library's `<Version>`; the release packs both packages; dependabot watches the template's packages.
- Localized defaults no longer freeze at type initialization: the dialog captions and the error dialog title,
  the dialog host captions, the progress cancel text, the action bar selection format and close tooltip, the
  ComboBox search hint / not-found text and the DataGrid empty text are `null` dependency property defaults
  coerced to the current culture's text when the control is created (a `null` assigned later is coerced to the
  current culture too), and the `{x:Static loc:CrystalStrings.*}` captions, tooltips and automation names in
  the themes moved into the control templates, where they resolve when the template is applied. The error
  dialog's "Close" accept label moved from the `Crystal.ErrorDialog` style to the `CrystalErrorDialog` type.
  Changing `CultureInfo.CurrentUICulture` after the library's types were touched now reaches every control
  created afterwards (`docs/LOCALIZATION.md`).
- Performance docs and budgets (`docs/PERF.md`): the recorded CI numbers (theme 290/529 ms, icons 145/121 ms
  for net8/net48), the 3x budgets in `StartupPerformanceTests` (icons 600 ms, theme 1000/1600 ms) and the
  summary file now written next to the test assembly instead of into the source tree; the Revit template
  creates one `CrystalTheme` per process. New `Crystal.Window.Square` style (non-layered window opt-out for
  large net48 windows) and the `<CrystalUI_IconsJson>` MSBuild property for a trimmed icon set
  (`dotnet pack -p:CrystalUI_IconsJson=...`; the full-set icon tests return early in such a build).
- Release process: the `pack` job refuses a tag when `<Version>` in `src/Crystal.UI/Crystal.UI.csproj` or
  the `CHANGELOG.md` `## [<version>]` section does not match the tag; the GitHub Release body is that
  CHANGELOG section instead of the auto-generated link; the NuGet push sends the `.snupkg` too and the
  attestation covers every artifact; a missing `NUGET_API_KEY` is a `::warning::` annotation instead of a
  silent green step; `concurrency` no longer cancels in-progress runs on tags.
- README (all 12): the install line is `dotnet add package BIMSoftwareDev.Crystal.UI` and the clone URL is
  the fork's; `README-nuget-eng.md` (the readme nuget.org shows) is generated from `README.md` by
  `tools/gen_nuget_readme.py` (absolute links, no language switcher) and checked in CI (`--check`).
- Accessibility: the 16 screen-reader names (`AutomationProperties.Name`) that were English literals in
  the theme XAML are now localized — `Control.Clear`, `ComboBox.ClearSearch`, `Dialog.CopyDetails`,
  `PasswordBox.ShowPassword`, `Snackbar.Dismiss`, `Tab.CloseTab`, `Tab.ScrollBackward`,
  `Tab.ScrollForward`, `Tab.NewTab`, `Window.Minimize`, `Window.Maximize`, `Window.Restore`,
  `Window.Close`, `Tag.Remove` (plus `Dialog.Close` for the dialog and banner close buttons), 14 new keys in
  all 21 languages and 14 new `CrystalStrings` properties; the new test
  `AccessibilityFocusTests.Screen_reader_names_come_from_CrystalStrings_not_literals` fails on any literal
  name left in a theme file.
- Contrast (WCAG 1.4.11, 3:1 for non-text): `Crystal.Brush.Input` raised in both themes (Light
  `Neutral.7`, Dark `Neutral.8`), new `Crystal.Brush.Border.Control` used by the Outline button frame, and
  new `Crystal.Brush.Link` (Light `Blue.5`, Dark `Blue.4`) used by `Crystal.Button.Link` — it was
  4.08:1 in Dark. `tools/contrast_audit.py` now also audits the non-text pairs at 3:1.

- The demo application screenshots in the READMEs (`docs/1.png`..`docs/6.png`) are now English renders of the
  demo pages (Home, Button, Card, Input, TreeView, Snackbar — the same images as the visual baselines), one
  set for every language.
- The default UI language is now **English**: the neutral resource is `Resources/Strings.resx` (English),
  Russian is the satellite `Resources/Strings.ru.resx`, and the assembly declares
  `[assembly: NeutralResourcesLanguage("en")]`. A culture without a satellite now gets English strings;
  an application that wants Russian sets `CultureInfo.CurrentUICulture` to `ru-RU` (see `docs/LOCALIZATION.md`).
- The visual regression test is now `Scene_matches_baseline(scene, variant, dpi)` over the three scenes
  (8 cases: showcase 4 + inputs 2 + content 2).
- Tests run without a shadow-copy AppDomain on .NET Framework (`xunit.runner.json`: `appDomain: denied`,
  `parallelizeTestCollections: false`) — the net48 test host no longer hangs after the last test.

### Added

- Windows High Contrast theme (round-4 `F4-DS-06`): `CrystalThemeVariant.HighContrast` and
  `Themes/Schemes/HighContrast.xaml` map all 209 `Crystal.Brush.*` keys to `SystemColors` entries
  (`Window`/`WindowText`, `Highlight`/`HighlightText`, `HotTrack`, `GrayText`, `WindowFrame`);
  `ThemeManager.GetSystemTheme()` returns `HighContrast` while `SystemParameters.HighContrast` is on and
  `Light` otherwise; parity tests for the key set and for the system-color-only values; a section in
  `docs/A11Y-FOCUS.md`.
- Tests: behaviour tests for `DialogHost` (defaults, `IsOpen`), `DrawerHost` (open/toggle/close-all
  bookkeeping), `DataGridAssist` and `TreeViewAssist` attached properties and `SideNavigation`
  (`ControlBehaviourTests`); CI gained a "Test gates" step that reads the trx counters into the job
  summary, fails on any skipped / failed / timed-out test and keeps the best of the coverage files above a 50 %
  line-coverage floor (measured: 54.4 % on net8, 47.6 % on net48).
- `docs/AUDIT-2026-12-round4.md` — the round-4 full by-role audit of the fork (`develop` at `170f69d`):
  seven role auditors (architect, designer/accessibility, QA, DevOps/security, technical writer, Revit
  consumer + performance, upstream PR reviewer), a fact inventory, a 48-row findings register with 4 P0,
  21 P1, 16 P2 and 7 P3 findings, and the round-5 plan; linked from every README.
- `CrystalWindow.ShowPinButton` — a pin toggle in the window header, **on by default** (`ShowPinButton="False"`
  hides it), bound to `Window.Topmost`: a pinned window stays above all other windows. When checked the toggle
  turns primary-colored and its icon switches from `Pin` to `PinOff`; the tooltip switches between
  "Keep the window on top" and "Stop keeping the window on top" (`CrystalStrings.WindowPinToolTip`,
  `CrystalStrings.WindowUnpinToolTip` — `Window.PinToolTip` / `Window.UnpinToolTip` in all 21 languages).
  The toggle is the one focusable caption button (Tab reaches it, Space toggles); a plain `Topmost="True"` also
  works without it.
- `ThemeManager.Subscribe(Action<CrystalThemeChangedEventArgs>)` — a theme-change subscription that holds
  the handler until its `IDisposable` token is disposed (an inline lambda keeps working);
  `ThemeManager.SubscribeWeak` is the weak variant (a forgotten unsubscribe does not keep a window or pane
  alive); tests and the API snapshot entries.
- `Microsoft.VisualStudio.Threading.Analyzers` with `VSTHRD100` (avoid `async void`) as a build error; the two
  existing event/command handlers carry a justified `#pragma warning disable VSTHRD100`; the other threading
  rules are `NoWarn`-ed (they target JoinableTaskFactory users).
- Two more visual scenes with baselines: "inputs" (TextBox, PasswordBox, switch, CheckBox, ComboBox, buttons)
  and "content" (Card, TabControl, ListView, ProgressBar), Light and Dark (`tests/Crystal.UI.Tests/VisualBaselines/`).
- `python tools/trim_icons.py --subset Name1,Name2 [--out FILE]` — a trimmed `Icons.json` with only the named
  icons for a size-sensitive private build; `docs/REVIT-PLUGIN.md` notes it in "Packaging the plugin".
- `.github/CODEOWNERS` (default owner).
- Translated READMEs: `README.ru.md`, `README.zh-Hans.md`, `README.zh-Hant.md`, `README.de.md`, `README.fr.md`,
  `README.es.md`, `README.it.md`, `README.ja.md`, `README.ko.md`, `README.pl.md` and `README.pt-BR.md` with a
  language switcher on every README
  (`ReadmeLocalizationTests` keeps the section structure in sync with `README.md`; `EnglishOnlyTests` allows
  `README.ru.md` as the second Russian file after `Strings.ru.resx`).
- Twenty UI languages besides English: the satellites `Resources/Strings.ru.resx`, `Strings.de.resx`,
  `Strings.fr.resx`, `Strings.it.resx`, `Strings.es.resx`, `Strings.pt.resx` (Portugal), `Strings.pt-BR.resx`
  (Brazil), `Strings.pl.resx`, `Strings.cs.resx`, `Strings.hu.resx`, `Strings.nl.resx`, `Strings.tr.resx`,
  `Strings.sv.resx`, `Strings.da.resx`, `Strings.nb.resx`, `Strings.fi.resx`, `Strings.ja.resx`, `Strings.ko.resx`,
  `Strings.zh-Hans.resx`, `Strings.zh-Hant.resx` (the full set of the 17 localized strings each); the culture
  switch is covered by `Satellite_culture_switches_the_strings`, the Brazil/Portugal difference by
  `Brazilian_portuguese_overrides_generic_portuguese`, the key parity of every satellite by
  `Every_satellite_declares_the_same_keys_as_the_neutral_resource`.
- Visual goldens for the 30 pages of the demo application (`tests/Crystal.UI.Tests/VisualBaselines/views/`,
  light theme) — a regression inside a single page is caught, not only in the three scenes; the demo app is
  net8.0-windows, so these cases run on that target framework only.
- `TypeInitializerTests` — the static constructor of every public type is run, and `Every_demo_view_has_a_scene`
  — a new demo page without a golden fails the test run.

### Fixed

- `DataGridAssist` threw `TypeInitializationException` when its static constructor ran: after the class was
  split into partial files, dependency-property registrations in `DataGridAssist.Chrome.cs` and
  `DataGridAssist.Columns.cs` read the boxed `_trueBox`/`_falseBox` fields before `DataGridAssist.cs`
  initialized them (boxed bool defaults are now literals).

## [1.1.0] — 2026-12-19

### Added

- XML `<param>` documentation for every public/protected method parameter (about 1,200 methods in 208 files);
  `CS1572`, `CS1573` and `CS1574` are now build errors together with `CS1591`, so a mismatched, missing or
  unresolved `cref`/`param` fails the build.
- `[assembly: NeutralResourcesLanguage("ru")]` (the `NeutralLanguage` property in the csproj) — the neutral
  resource is explicitly Russian; two tests pin the attribute and the `DefaultThreadCurrentUICulture` switch.
- `docs/LOCALIZATION.md` — the two languages, how to choose the UI language in an application or a Revit plugin
  (`CultureInfo.CurrentUICulture` / `DefaultThreadCurrentUICulture`), how to add a language; linked from the README.
- `docs/RELEASE.md` — the release checklist (CHANGELOG, version, tag, the `pack` job, NuGet); linked from the README.
- `dotnet new crystal-revit-plugin --revit2024` — the template now generates the Revit 2024 variant
  (`net48`, `Nice3point.Revit.Api.*` 2024.3.60) — on .NET Framework the shims for `init`/records are
  included, and `System.Text.Json` is added as a package; CI builds both variants; `docs/REVIT-PLUGIN.md` has
  a "Packaging the plugin" section.
- CI: the startup performance numbers (`Icons.json` parse, theme creation) are written to
  `TestResults/startup-perf-*.md` and shown in the job summary; budgets tightened 5000 → 2000 ms.
- CI: `pack` attests build provenance of the `.nupkg` (`actions/attest-build-provenance`) and pushes to NuGet
  when the `NUGET_API_KEY` repository secret is configured (skipped with a notice otherwise).
- `tools/contrast_audit.py` — a WCAG audit of text-on-background pairs for the Light/Dark tokens (a CI step, AA threshold 4.5:1).
- `docs/TOKENS.md` — the token glossary (all 207 `Crystal.Brush.*` brushes with hex for Light and Dark,
  the `Metrics.xaml` metrics, the `Shadows.xaml` shadows), generated by `tools/gen_tokens_doc.py`;
  a `--check` step in CI verifies that the document is not stale after a theme change.
- `docs/MIGRATION.md` — the migration guide: from upstream `Crystal.UI` 1.0.0 (the `BIMSoftwareDev.Crystal.UI` package,
  what changed in behavior: `Overlay`, `Destructive.Text`, `Logo`, localization, nullable annotations)
  and from your own styles; an update checklist inside the company.
- `Crystal.Brush.Destructive.Text` — a text/icon destructive color for the dark theme
  (Light: Red.5, Dark: Red.3). Text uses of `Crystal.Brush.Destructive` in the themes
  are switched to it (CheckBox, ComboBox, Menu, PasswordBox, RadioButton, TextBox, Window).
- `templates/crystal-revit-plugin` — the `dotnet new crystal-revit-plugin` template for a Revit plugin (Revit 2025, .NET 8):
  - `PluginApplication` (`IExternalApplication`): registering the DockablePane and a ribbon button;
  - `ClashPaneProvider` + `ClashPaneView`: a DockablePane on Crystal.UI, the theme in `UserControl.Resources`
    (Revit has no WPF `Application`, `Application.Current == null`);
  - `RevitThemeSync`: subscribing to `UIControlledApplication.ThemeChanged` (filtered by `ThemeType.UITheme`),
    Light/Dark from `UIThemeManager.CurrentTheme` → `ThemeManager.SetTheme`;
  - `ClashPaneViewModel` + `ClashScanService`: a long operation recipe via `SnackbarMessageQueue`
    (`SnackbarKind.Loading` → `Success` / `Error`), `ProgressBar`, `CancellationToken`;
  - `ClashResultsWindow`: a modeless `CrystalWindow` with a `DataGrid`;
  - `WindowPlacement`: saving the window position and size to `%LOCALAPPDATA%\<plugin>\window-state.json`;
  - the `.addin` manifest; the pane GUID and ClientId are generated by the template.
- `docs/REVIT-PLUGIN.md` — the "Crystal.UI in Revit plugins" guide: hosting the theme without an Application,
  syncing the theme with Revit, DockablePane, Snackbar for long operations, remembering the window.
- CI: a "Template smoke" step — `dotnet new install` + `dotnet new crystal-revit-plugin -n ClashCheck`
  + building the generated project (via `-p:CrystalUIProject=...`).
- `samples/CrystalClashRevitDemo` — demo windows of a fictional clash detection Revit plugin
  (ClashSearchWindow, ClashResultsWindow, ClashDetailWindow, ClashRulesWindow) on Crystal.UI:
  XAML windows, demo data, HTML previews and screenshots (`screenshots/01-search.png` … `04-rules-dark.png`).
  The project is added to the solution (`samples/`) and references `src/Crystal.UI` via ProjectReference —
  CI builds it together with the rest of the solution.
- Demo composites for plugins (demo application, `src/Crystal.UI.Demo/Views`):
  - `ModelBrowser` — a model browser: a category tree with cascading checkboxes and counters, search, a selection summary
    (Card + TextBox + TreeView + Tag);
  - `RulesEditor` — a check rules editor: enable switches, a severity tag, adding/removing rules
    (Card + ListView + CheckBox Switch + Tag + Button);
  - `ElementCard` — an item card: a header with a name and type, tags/badges, parameters, actions in the footer
    (Card + Tag + Badge + Button).
  Assembled only from existing controls — no new public types; `docs/COMPONENTS.md` regenerated.
- Showcase in the README — the "Showcase" section: 4 ClashCheck windows (`samples/CrystalClashRevitDemo/screenshots/*.png`)
  and 3 composites (`docs/composites/{model-browser,rules-editor,element-card}.png`, HTML previews —
  `docs/preview/composites/*.html`). The preview CSS tokens are synchronized with the fork theme
  (`--pale` = `Pale.Foreground`: #656C76 Light / #9198A1 Dark after the contrast fixes), the screenshots are re-rendered.
- Performance: `tools/trim_icons.py` — `Icons.json` coordinates are rounded to 1 decimal
  (7.17 → 2.92 MB, −59%), a `--check` step in CI; `IconDataTests` (every `PackIconKind` has path data and
  parses into a `Geometry`) and `StartupPerformanceTests` (a budget for icon parsing and theme creation).
- `docs/COMPANY-THEME.md` — a guide to overriding the brand via semantic brushes.
- `docs/SEMVER.md` — the versioning and public API policy.
- `docs/COMPONENTS.md` (generated by `tools/gen_components_doc.py`) — an index of the 121 demo sections by component.
- `PublicApiSnapshotTests` + `tests/Crystal.UI.Tests/PublicApi.snapshot.txt` — the public API snapshot (279 types),
  fails on any contract divergence; on divergence it writes `PublicApi.snapshot.actual.txt` for the CI artifact.
- `ru`/`en` localization: `Resources/Strings.resx` (neutral — Russian) + `Strings.en.resx`,
  the public class `Crystal.UI.Localization.CrystalStrings`; dialog, Actionbar, ComboBox, DataGrid and
  ProgressControl captions and the XAML strings `Copy text` (Window, DialogHost) were moved onto it.
  The language comes from `CultureInfo.CurrentUICulture`; `LocalizationTests` keep key parity.
- Visual regression (offscreen, no windows and no screen):
  - `tests/Crystal.UI.Tests/Visual/VisualTestHost.cs` — rendering a `FrameworkElement` into a `RenderTargetBitmap`,
    PNG encoding/decoding and pixel comparison with an anti-aliasing tolerance;
  - `tests/Crystal.UI.Tests/Visual/VisualScene.cs` — a fixed scene of controls (buttons of every variant,
    CheckBox/RadioButton, TextBox with Label/Hint, ComboBox, Badge, Tag, PackIcon, ProgressBar, Expander);
  - `VisualRegressionTests` — 4 baselines `VisualBaselines/showcase-{light,dark}-{100,150}.png`
    (Light/Dark × 100%/150% DPI); on divergence it writes `*.actual.png` for the CI artifact;
  - `ControlSmokeTests` — every public control from `Crystal.UI.Controls` is created, gets its template applied,
    is measured/arranged and rendered offscreen without exceptions (a safety net for themes/templates);
  - CI publishes `tests/Crystal.UI.Tests/VisualBaselines` as the `test-results` artifact.
- `EnglishOnlyTests` — a guard that scans every text file of the repository for Cyrillic characters:
  Russian text may live only in `src/Crystal.UI/Resources/Strings.resx` (the localization file).

- XML documentation for the entire public API (every public/protected type, member, enum value and interface member — about 4,250 doc blocks in 300 files). `<NoWarn>1591</NoWarn>` was replaced with `<WarningsAsErrors>$(WarningsAsErrors);CS1591</WarningsAsErrors>`: an undocumented public member is now a build error. The generated `PackIconKind` enum (Lucide icon names, each with a `[Description]`) is exempt via `#pragma warning disable CS1591`.

- `docs/AUDIT-2026-12-round2.md` — the second full by-role audit of the fork (`develop` at `c6ffefa`): fresh inventory,
  score table vs round 1, what the round-1 plan delivered, a findings register (F-01 … F-23, no P0) and the round-3 plan (P1–P3).
  `docs/AUDIT-2026-12.md` is marked as the round-1 historical baseline and linked from the README.

- `tests/Crystal.UI.Tests/SnackbarQueueTests.cs` — behavior of the snackbar queue (FIFO order, duplicate discard,
  promotion to the front, duration/kind configuration, clear, dispose, pause scope) and the item value semantics
  (equality, duplicates, always-show, action pair validation, persistence).
- `tests/Crystal.UI.Tests/ComboBoxAssistSearchTests.cs` — behavior of the ComboBox search filter (case-insensitive match,
  clearing restores all items, no-match hides everything, `DisplayMemberPath`, custom filter, `AutoFilter` off,
  search disabled clears the filter).
- The test project now targets `net48;net8.0-windows`: the net48 binary is executed in CI, not only compiled.
- Coverage: `coverlet.collector` in the test project, `--collect:"XPlat Code Coverage"` in CI (the report rides in the
  `test-results` artifact).
- Supply chain: GitHub Actions are pinned by commit SHA, a NuGet cache is enabled in `setup-dotnet`,
  a `dotnet list package --vulnerable --include-transitive` step fails the build on a vulnerable package,
  `.github/dependabot.yml` (GitHub Actions + NuGet, weekly) and `SECURITY.md` were added,
  and the workflow has a top-level `permissions: contents: read`.
- `global.json` pins SDK `9.0.200` (`rollForward: latestFeature`); `<LangVersion>` is pinned to `13.0`
  in `Directory.Build.props` and `Crystal.UI.csproj`; the six C# 14 `field`-keyword property accessors were
  rewritten with explicit backing fields so the build no longer depends on the newest SDK on the runner.

### Fixed

- Security: `Microsoft.SourceLink.GitHub` 8.0.0 → 10.0.405 (`Microsoft.Build.Tasks.Git` 8.0.0 carried advisory
  GHSA-23fw-v26w-5fgq, moderate); the new NuGet vulnerability-scan CI step found it and now reports all four
  solution projects clean.

- Token contrast (WCAG AA 4.5:1):
  - `Crystal.Brush.Pale.Foreground`: Light Neutral.7 → Neutral.8 (3.45 → 5.30), Dark Neutral.8 → Neutral.9 (3.57 → 6.50);
  - Light `Crystal.Brush.Warning.Foreground` → Neutral.0 (on `Warning`: 3.25 → 4.87);
  - Light `Crystal.Brush.Banner.Warning.Filled.Foreground` → Neutral.13 (3.14 → 5.03);
  - dark theme: destructive text via `Destructive.Text` (4.11 → 7.51).
- `Logo`: the default style now has `IconTemplate` = the built-in `CrystalLogoIcon`.
  Without it the template's `ContentPresenter` handed the control itself to itself as content and crashed with
  `ArgumentException: Must disconnect specified child from current parent Visual`
  (previously it worked only when `IconTemplate` was set explicitly, as in the demo).
- Visual tests host the theme like a real application: `StaRunner` creates one `Application`
  per STA thread, `VisualTestHost.UseTheme` puts `CrystalTheme` into `Application.Current.Resources`.
  Without an `Application` WPF does not enable implicit-style lookup (`ShouldLookupImplicitStyles`),
  the implicit `Tag` style is not applied, and rendering fails on the `ThemeStyle` from `Themes/Generic.xaml`.
  `ThemeManagerTests` are now on an STA thread too (`ThemeManager.VerifyAccess` checks the dispatcher).
- Compiler nullable warnings (29 unique lines in 14 files: CS8602/CS8603/CS8604/CS8612/
  CS8618/CS8622/CS8625/CS8765/CS8767) eliminated in `Crystal.UI` and the demo application:
  - `RelayCommand` brought to `ICommand` in a nullable context (`Execute`/`CanExecute` accept `object?`,
    the event is `EventHandler?`, the actions are `Action<object?>`);
  - `WillSelectNavigationItemEventArgs`, the `WillSelectNavigationItemCallbackAsync` delegate and the
    `WillSelectNavigationItemCallbackAsync` property allow `null` (the first selection, no current item);
  - `ShadowConverter.Convert(Elevation)` returns `DropShadowEffect?`; in `ShadowOpacityMaskConverter`
    the always-true `is var` check was removed — when there is no shadow the converter returns `null`
    instead of throwing a `NullReferenceException`;
  - `SnackbarMessageTypeConverter` and `BooleanAndConverter`/`BooleanOrConverter` match the signatures
    of their base classes/interfaces (`ITypeDescriptorContext?`, `CultureInfo?`, `object? parameter`);
  - `BooleanBoxes.Box(bool?)` returns `object?`, `NavigationRail` no longer fails on a `null` list item;
  - in the demo, the non-nullable `init` properties of `ColorsViewModel`/`TabViewModel` got default values.
- `Themes/SmartHint.xaml` is included in `Crystal.Defaults.xaml`: the dictionary was an orphan (included
  neither in Defaults nor in Generic), `SmartHint` got no template and the placeholder hint in
  `TextBox`/`ComboBox`/`PasswordBox` did not show up.
- `PopupBox.xaml` merges `Tokens/Metrics.xaml`: `{StaticResource Crystal.Motion.Normal}` inside
  the `ControlTemplate` could not be resolved from its own dictionary (a template load error).
- `CrystalStrings.DialogClose` (`Dialog.Close`: "Close" / "Close") instead of the hard-coded
  Russian string in `Crystal.ErrorDialog` (`Window.Dialog.xaml`).
- `ThemeDictionaryStructureTests`: added a check that every `{StaticResource Crystal.*}`
  resolves from its own dictionary and its `MergedDictionaries`; the `SmartHint.xaml` allowlist is gone.
  The single theme dictionary budget was tightened from 700 to 650 lines (the largest is `ComboBox.Template.xaml`, 631).
- `CrystalDialogBase.OnCopyTextClick`: the `async void` handler is wrapped in `try/catch` with `Trace.TraceError`
  (as in `SideNavigation`) — an exception during copying no longer takes the process down.
- Keyboard focus: `Crystal.Banner.CloseButton` (`Focusable`/`IsTabStop` = True) no longer
  hides the focus adorner (`FocusVisualStyle={x:Null}` removed) — it inherits `Crystal.FocusVisual`
  from `Crystal.Button` (for `IconXs` — `.Compact`). The focus audit is `docs/A11Y-FOCUS.md`, the test is
  `AccessibilityFocusTests.No_tabbable_style_hides_the_focus_visual_without_own_focus_ring`.
- Localization: the last hard-coded Cyrillic in XAML — "Copied" on the copy button of
  `Crystal.Dialog` — moved to `CrystalStrings.DialogCopied` (`Dialog.Copied`, ru/en);
  the `PublicApi.snapshot.txt` snapshot updated (+1 property on `CrystalStrings`).
- Added `CODE_OF_CONDUCT.md` (Contributor Covenant 2.1).
- Accessibility: `AutomationProperties.Name` on icon-only buttons — clear in `TextBox`/`ComboBox`/`PasswordBox`,
  password reveal, closing `Snackbar`/`TabItem`/`Actionbar`, scrolling and adding tabs in
  `TabControl`, the window buttons of `CrystalWindow`; on `Actionbar` the name comes from
  the localized `CloseButtonToolTip`. The test is
  `AccessibilityFocusTests.Icon_only_buttons_have_automation_name`, the section is in `docs/A11Y-FOCUS.md`.

### Changed

- The repository is English-only: code comments and XML docs, exception/`[Obsolete]` messages,
  the demo application texts, tests, tools docstrings, templates, samples, HTML previews,
  documentation and GitHub templates were translated to English; the showcase screenshots
  were re-rendered from the translated previews. Russian remains only in `Resources/Strings.resx`.
- Decomposition of the god classes into partial files (no change to the public API or behavior):
  - `DrawerHost`: `DrawerHost.cs` (core, 916) + `DrawerHost.Drawers.cs` (Top/Left/Right/Bottom properties, 529)
    + `DrawerHost.Animation.cs` (the animation engine, 534);
  - `DialogHost`: `DialogHost.cs` (core, 529) + `DialogHost.Properties.cs` (DPs + RestoreFocus, 371)
    + `DialogHost.StaticApi.cs` (the static Show/Close API, 240) + `DialogHost.Input.cs` (Input & Commands, 167);
  - `ComboBoxAssist`: 1780 → `ComboBoxAssist.cs` (206) + `.Properties.cs` (603) + `.Search.cs` (456) + `.Handlers.cs` (578);
  - `DataGridAssist`: 1317 → `DataGridAssist.cs` (428) + `.Columns.cs` (368) + `.Properties.cs` (277) + `.Chrome.cs` (301);
  - `ExpanderAssist`: 1258 → `ExpanderAssist.cs` (60) + `.Properties.cs` (504) + `.Header.cs` (499) + `.Motion.cs` (231);
  - `PopupBox`: 1127 → `PopupBox.cs` (270, including `PopupBoxAutomationPeer`) + `.Properties.cs` (333)
    + `.Input.cs` (131) + `.Placement.cs` (318) + `.Capture.cs` (159);
  - `TreeViewAssist`: 1096 → `TreeViewAssist.cs` (399) + `.Properties.cs` (342) + `.CheckBoxes.cs` (203) + `.Handlers.cs` (200);
  - `Tag`: 1067 → `Tag.cs` (193, including `TagAutomationPeer`) + `.Properties.cs` (399) + `.Interactive.cs` (326) + `.Input.cs` (203);
  - `ToolTipAssist`: 1061 → `ToolTipAssist.cs` (207) + `.Properties.cs` (332) + `.Lifecycle.cs` (403) + `.Resolution.cs` (182);
  - `Divider`: 1041 → `Divider.cs` (190) + `.Properties.cs` (243) + `DividerAutomationPeer.cs` (38)
    + `DividerLine.cs` (207) + `DividerPanel.cs` (408);
  - `TabAssist`: 1003 → `TabAssist.cs` (173) + `.Properties.cs` (341) + `.Closing.cs` (191)
    + `.Header.cs` (134) + `.Pipeline.cs` (232);
  - `Snackbar`: 848 → `Snackbar.cs` (454) + `.Properties.cs` (104) + `.Appearance.cs` (234) + `.Animation.cs` (96);
  - `ResizeGripAssist`: 803 → `ResizeGripAssist.cs` (102) + `.Properties.cs` (284) + `.Mouse.cs` (321) + `.Helpers.cs` (138);
  - `TextBoxAssist`: 764 → `TextBoxAssist.cs` (65) + `.Properties.cs` (230) + `.Chrome.cs` (219) + `.Behavior.cs` (177)
    + `TextBoxAssistConverters.cs` (118, five singleton converters);
  - `Actionbar`: 744 → `Actionbar.cs` (448) + `.Properties.cs` (302) + `ActionbarAutomationPeer.cs` (21);
  - `TreeViewItemAssist`: 742 → `TreeViewItemAssist.cs` (14) + `.Properties.cs` (209) + `.CheckBox.cs` (100)
    + `.Icons.cs` (207) + `.Content.cs` (129) + `.Counter.cs` (138);
  - `PackIconContainer`: 731 → `PackIconContainer.cs` (114) + `.Properties.cs` (189)
    + `PackIconContainerAutomationPeer.cs` (31) + `PackIconContainerSurface.cs` (423);
  - `TabItemAssist`: 676 → `TabItemAssist.cs` (12) + `.Properties.cs` (109) + `.Indicator.cs` (137) + `.Icons.cs` (159)
    + `.Content.cs` (94) + `.Counter.cs` (137) + `.Closing.cs` (90);
  - `ScrollViewerAssist`: 673 → `ScrollViewerAssist.cs` (67) + `.Properties.cs` (93) + `.Indicators.cs` (140)
    + `.HorizontalScroll.cs` (262) + `.Overscroll.cs` (154);
  - `GroupBoxAssist`: 565 → `GroupBoxAssist.cs` (12) + `.Properties.cs` (58) + `.Header.cs` (132) + `.Icon.cs` (114)
    + `.Description.cs` (122) + `.Action.cs` (147) + `.Validation.cs` (41);
  - `DrawerHost` (rest of the core): 916 → `DrawerHost.cs` (130) + `.Properties.cs` (113) + `.Events.cs` (97)
    + `.Lifecycle.cs` (222) + `.State.cs` (312) + `.Commands.cs` (102);
  - `DialogHost` (rest of the core): 529 → `DialogHost.cs` (88) + `.Events.cs` (158) + `.Lifecycle.cs` (308);
  - `DialogHostControlBase`: 565 → `DialogHostControlBase.cs` (93) + `.Properties.cs` (194) + `.Commands.cs` (173)
    + `.Template.cs` (146);
  - `Badge`: 495 → `Badge.cs` (222) + `.Properties.cs` (97) + `.Appearance.cs` (94) + `.Animation.cs` (55) + `.State.cs` (76);
  - `TabPrimitives`: 533 → `TabPrimitives.cs` (273, `CrystalTabStripPanel`) + `TabStripScrollViewer.cs` (269);
  - `TreeViewPrimitives`: 514 → `TreeViewPrimitives.cs` (253, `TreeViewIndentPresenter`) + `TreeItemsCollapseDecorator.cs` (270);
  - `SnackbarMessageQueue`: 536 → `SnackbarMessageQueue.cs` (235) + `.Processing.cs` (310, the queue processing loop);
  - `RadioButtonAssist`: 487 → `RadioButtonAssist.cs` (62) + `.Properties.cs` (107) + `.Indicator.cs` (114)
    + `.Content.cs` (114) + `.Validation.cs` (137, including the internal converters);
  - `PasswordBoxAssist`: 484 → `PasswordBoxAssist.cs` (63) + `.Properties.cs` (104) + `.Sync.cs` (203)
    + `.Commands.cs` (151, including Helpers);
  - `PackIcon`: 484 → `PackIcon.cs` (51) + `.Properties.cs` (204) + `.Spin.cs` (92) + `.Template.cs` (152)
    + `PackIconAutomationPeer.cs` (33);
  - `ComboBoxAssist.Properties.cs` (603) → `ComboBoxAssist.Chrome.cs` (106) + `.Header.cs` (146)
    + `.Addons.cs` (172) + `.States.cs` (231), the original file removed;
  - `DrawerHost.Drawers.cs` (529) → `DrawerHost.Drawer.Top.cs` / `.Left.cs` / `.Right.cs` / `.Bottom.cs` (141 each),
    the original file removed;
  - `ExpanderAssist.Properties.cs` (504) → `.Properties.cs` (73) + `ExpanderAssist.Surface.cs` (284)
    + `ExpanderAssist.Indicator.cs` (168);
  - `ExpanderAssist.Header.cs` (499) → `.Header.cs` (194) + `ExpanderAssist.Description.cs` (157)
    + `ExpanderAssist.HeaderAction.cs` (108) + `ExpanderAssist.HeaderDivider.cs` (71);
  - `CheckBoxAssist`: 471 → `CheckBoxAssist.cs` (28) + `.Properties.cs` (211) + `.Content.cs` (112)
    + `.Validation.cs` (150, including the internal converters);
  - `CrystalWindows`: 479 → `CrystalWindows.cs` (15) + `.Dialogs.cs` (123) + `.Error.cs` (88) + `.Hosting.cs` (294);
  - `CrystalWindow.Properties.cs`: 460 → `.Properties.cs` (93) + `CrystalWindow.Header.cs` (131)
    + `CrystalWindow.Overlays.cs` (66) + `CrystalWindow.Banner.cs` (185) + `CrystalWindow.Version.cs` (27);
  - `Snackbar` (remainder): 454 → `Snackbar.cs` (179) + `Snackbar.VisualState.cs` (290);
  - `ComboBoxAssist.Handlers.cs`: 578 → `.Handlers.cs` (257) + `ComboBoxAssist.Keyboard.cs` (278)
    + `ComboBoxAssist.HandlerHelpers.cs` (81);
  - `ComboBoxAssist.Search.cs`: 456 → `.Search.cs` (249) + `ComboBoxAssist.Search.Filtering.cs` (226);
  - `DrawerHost.Animation.cs`: 534 → `.Animation.cs` (446) + `DrawerHost.Animation.Helpers.cs` (100).
- Decomposition of the large theme XAML dictionaries (`src/Crystal.UI/Themes`) into parts while keeping every
  `x:Key`, style name and declaration order; each part is an independent `ResourceDictionary`
  with `MergedDictionaries` to the dictionaries whose keys it uses through `{StaticResource}`:
  - `Expander.xaml` 1138 → `Expander.xaml` (348) + `Expander.Header.xaml` (616) + `Expander.ToggleButton.xaml` (191);
  - `Tab.xaml` 1119 → `Tab.xaml` (357) + `Tab.Item.xaml` (512) + `Tab.Parts.xaml` (274);
  - `DataGrid.xaml` 1060 → `DataGrid.xaml` (253) + `DataGrid.Headers.xaml` (259)
    + `DataGrid.Cells.xaml` (370) + `DataGrid.ScrollViewer.xaml` (209);
  - `ComboBox.xaml` 934 → `ComboBox.xaml` (139) + `ComboBox.Parts.xaml` (187) + `ComboBox.Template.xaml` (631);
  - `CheckBox.xaml` 934 → `CheckBox.xaml` (13, aggregator) + `CheckBox.Primitives.xaml` (326)
    + `CheckBox.Switch.xaml` (283) + `CheckBox.SwitchGH.xaml` (348);
  - `Tag.xaml` 834 → `Tag.xaml` (523) + `Tag.Parts.xaml` (121) + `Tag.Template.xaml` (203);
  - `Snackbar.xaml` 723 → `Snackbar.xaml` (243) + `Snackbar.Parts.xaml` (262) + `Snackbar.Message.xaml` (243);
  - `TextBox.xaml` 622 → `TextBox.xaml` (126) + `TextBox.Parts.xaml` (89) + `TextBox.Template.xaml` (430);
  - `Window.xaml` 703 → `Window.xaml` (388) + `Window.Dialog.xaml` (331, `Crystal.Dialog` / `Crystal.ErrorDialog`).
  The public API, the entry file names (`Crystal.Defaults.xaml` / `Generic.xaml`) and the visuals do not change.
- Decomposition of the theme XAML, second wave (files of 400–615 lines → parts, same `x:Key`s, order and visuals):
  - `DialogHost.xaml` 610 → `DialogHost.xaml` (325) + `DialogHost.Parts.xaml` (23)
    + `DialogHost.Control.xaml` (284);
  - `PasswordBox.xaml` 604 → `PasswordBox.xaml` (103) + `PasswordBox.Parts.xaml` (108)
    + `PasswordBox.Template.xaml` (407);
  - `TreeView.xaml` 592 → `TreeView.xaml` (112) + `TreeView.Parts.xaml` (99) + `TreeView.Item.xaml` (402);
  - `Menu.xaml` 585 → `Menu.xaml` (141) + `Menu.Parts.xaml` (40) + `Menu.TopLevel.xaml` (159)
    + `Menu.Submenu.xaml` (270);
  - `RadioButton.xaml` 517 → `RadioButton.xaml` (275) + `RadioButton.Card.xaml` (248);
  - `ListView.xaml` 410 → `ListView.xaml` (127) + `ListView.Columns.xaml` (104) + `ListView.Item.xaml` (191);
  - `ProgressBar.xaml` 420 → `ProgressBar.xaml` (142) + `ProgressBar.Parts.xaml` (40)
    + `ProgressBar.Linear.xaml` (163) + `ProgressBar.Circular.xaml` (99);
  - `Tab.Item.xaml` 511 → `Tab.Item.xaml` (135) + `Tab.Item.Template.xaml` (387);
  - `Expander.Header.xaml` 615 → `Expander.Header.xaml` (413) + `Expander.Header.Vertical.xaml` (211).
  The largest theme dictionary is now `ComboBox.Template.xaml` (631), the rest are below 530.
- `ThemeDictionaryStructureTests`: a budget for theme dictionary size (≤ 700 lines), a check that every
  `Source` in `MergedDictionaries` exists, and that every theme file is included somewhere.

## [1.0.1] — 2026-12-17 — BIMSoftwareDev fork

The fork's first release. The base is upstream Crystal.UI 1.0.0 (commit db199fa).

### Added

- The test project `tests/Crystal.UI.Tests` (xUnit, net8.0-windows): Light/Dark key parity
  (palette and schemes), resolvability of every `{DynamicResource/StaticResource Crystal.*}` reference,
  a ban on raw hex colors outside Palette/Schemes/Tokens, converter tests, `ThemeManager` and `BaseRadius`.
- CI on GitHub Actions: building `net48` + `net8.0-windows` on Windows, tests, packing on a `v*` tag
  with a GitHub Release and `.snupkg`.
- `NOTICE.md` — attribution for Lucide (ISC) and the Inter / Comfortaa / Geist Mono fonts (OFL 1.1).
- `.editorconfig`, `Directory.Build.props` (`Deterministic`, `ContinuousIntegrationBuild` in CI).
- `CHANGELOG.md`, `CONTRIBUTING.md`, issue and pull request templates.
- XML documentation in the NuGet package (`GenerateDocumentationFile`), SourceLink, symbols (`snupkg`).

### Changed

- Fork package: `PackageId` → `BIMSoftwareDev.Crystal.UI`, `Authors` → `andreev777; BIMSoftwareDev`,
  `Company` → `BIMSoftwareDev`, `RepositoryUrl`/`PackageProjectUrl` → the fork, `Version` → 1.0.1.
- `GeneratePackageOnBuild` is off: the package is built only by an explicit `dotnet pack` (or in CI on a tag).
- `LICENSE.txt`: the copyright is filled in (`[year] [fullname]` → the actual rights holders).
- `DialogHost`: the overlay moved from the hard-coded `#000000` to the `Crystal.Brush.Overlay` token
  (`OverlayOpacity` in the style is 1.0, the transparency is already baked into the brush; in Light the look is unchanged,
  in Dark it matches `DrawerHost`).

### Fixed

- `CrystalDialogBase`: the clipboard retry no longer blocks the UI thread — `Thread.Sleep(20)` →
  `await Task.Delay(20)` (the `OnCopyTextClick` handler became async).
- `SideNavigation`: the `async void` command handler is wrapped in try/catch (the exception is written to `Trace`
  instead of taking the process down).

## [1.0.0] — 2025-12-15 (upstream andreev777)

The first public Crystal.UI release: the design system (Palette → Schemes → Metrics, `CrystalTheme`,
`BaseRadius`), 219 public types, `CrystalWindow` with `DialogHost`/`Snackbar`/`Banner`, 59 converters,
1540 Lucide icons, the demo application.
