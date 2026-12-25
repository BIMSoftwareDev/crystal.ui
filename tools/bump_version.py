#!/usr/bin/env python3
"""Bump the version of the fork's packages and open the CHANGELOG section for it.

    python3 tools/bump_version.py 1.2.0     # set the version everywhere, date the CHANGELOG section
    python3 tools/bump_version.py --check   # verify the version files agree and [Unreleased] exists

The version lives in:

    src/Crystal.UI/Crystal.UI.csproj                           <Version>
    templates/Crystal.UI.Templates.csproj                      <Version>
    templates/crystal-revit-plugin/CrystalRevitPlugin.csproj   the PackageReference to the library
    samples/CrystalClashRevitDemo/README.md                    the copied PackageReference snippet
    samples/CrystalClashRevitDemo/CrystalClashRevitDemo.csproj every BIMSoftwareDev.Crystal.UI pin (incl. the commented one)
    docs/MIGRATION.md                                          the install example pin
    src/Crystal.UI.Demo announcement strings                 the pinned version copy in SnackbarViewModel, CardView, DialogHostView, DialogHostViewModel

CI runs `--check` before the build, so a release cannot ship a library whose version differs from
the template's pin. `--check` also fails when docs/PERF.md cites no recording run/commit or library
sources changed since that commit, when the MIGRATION walkthrough misses a released version, and when `## [Unreleased]` still has notes while the current
version's CHANGELOG section is already dated — those notes belong to a version that was not bumped.
"""
from __future__ import annotations

import datetime
import os
import pathlib
import re
import subprocess
import sys
from collections import Counter

ROOT = pathlib.Path(__file__).resolve().parent.parent
LIBRARY_CSPROJ = ROOT / "src" / "Crystal.UI" / "Crystal.UI.csproj"
TEMPLATES_CSPROJ = ROOT / "templates" / "Crystal.UI.Templates.csproj"
TEMPLATE_PROJECT_CSPROJ = ROOT / "templates" / "crystal-revit-plugin" / "CrystalRevitPlugin.csproj"
SAMPLE_README = ROOT / "samples" / "CrystalClashRevitDemo" / "README.md"
SAMPLE_CSPROJ = ROOT / "samples" / "CrystalClashRevitDemo" / "CrystalClashRevitDemo.csproj"
MIGRATION = ROOT / "docs" / "MIGRATION.md"
CHANGELOG = ROOT / "CHANGELOG.md"
DEMO_SNACKBAR_VM = ROOT / "src" / "Crystal.UI.Demo" / "ViewModels" / "SnackbarViewModel.cs"
DEMO_CARD_VIEW = ROOT / "src" / "Crystal.UI.Demo" / "Views" / "CardView.xaml"
DEMO_DIALOGHOST_VIEW = ROOT / "src" / "Crystal.UI.Demo" / "Views" / "DialogHostView.xaml"
DEMO_DIALOGHOST_VM = ROOT / "src" / "Crystal.UI.Demo" / "ViewModels" / "DialogHostViewModel.cs"

VERSION_RE = re.compile(r"<Version>([^<]+)</Version>")
PIN_RE = re.compile(r'Include="(?:BIMSoftwareDev\.)?Crystal\.UI" Version="([^"]+)"')
MIGRATION_FORK_PIN_RE = re.compile(r'Include="BIMSoftwareDev\.Crystal\.UI" Version="([^"]+)"')
MIGRATION_UPSTREAM_PIN_RE = re.compile(r'Include="Crystal\.UI" Version="([^"]+)"')
VERSION_ARG_RE = re.compile(r"^\d+\.\d+\.\d+$")
# Demo announcement copy pins (round-9 F9-UXW-04): the demo announces the current library
# version in four places; --check fails when they drift from the csproj pins again.
DEMO_UPDATE_RE = re.compile(r"to version (\d+\.\d+\.\d+)")
DEMO_CARD_RE = re.compile(r"Crystal\.UI (\d+\.\d+\.\d+)")
DEMO_DIALOG_RE = re.compile(r"component library (\d+\.\d+\.\d+)")
DEMO_RELEASE_RE = re.compile(r"Release publishing v(\d+\.\d+\.\d+)")


def read(path: pathlib.Path, pattern: re.Pattern[str]) -> str:
    match = pattern.search(path.read_text(encoding="utf-8-sig"))
    if not match:
        raise SystemExit(f"{path.relative_to(ROOT)} has no match for {pattern.pattern}")
    return match.group(1)


def read_all(path: pathlib.Path, pattern: re.Pattern[str]) -> str:
    """The single distinct version pinned anywhere in a file (a comment pin counts too)."""
    values = pattern.findall(path.read_text(encoding="utf-8-sig"))
    if not values or len(set(values)) != 1:
        raise SystemExit(f"{path.relative_to(ROOT)}: expected one distinct pinned version, found {sorted(set(values))}")
    return values[0]


def versions() -> dict[str, str]:
    return {
        LIBRARY_CSPROJ.relative_to(ROOT).as_posix(): read(LIBRARY_CSPROJ, VERSION_RE),
        TEMPLATES_CSPROJ.relative_to(ROOT).as_posix(): read(TEMPLATES_CSPROJ, VERSION_RE),
        TEMPLATE_PROJECT_CSPROJ.relative_to(ROOT).as_posix(): read(TEMPLATE_PROJECT_CSPROJ, PIN_RE),
        SAMPLE_README.relative_to(ROOT).as_posix(): read_all(SAMPLE_README, PIN_RE),
        SAMPLE_CSPROJ.relative_to(ROOT).as_posix(): read_all(SAMPLE_CSPROJ, PIN_RE),
        MIGRATION.relative_to(ROOT).as_posix(): read(MIGRATION, MIGRATION_FORK_PIN_RE),
        DEMO_SNACKBAR_VM.relative_to(ROOT).as_posix(): read_all(DEMO_SNACKBAR_VM, DEMO_UPDATE_RE),
        DEMO_CARD_VIEW.relative_to(ROOT).as_posix(): read_all(DEMO_CARD_VIEW, DEMO_CARD_RE),
        DEMO_DIALOGHOST_VIEW.relative_to(ROOT).as_posix(): read_all(DEMO_DIALOGHOST_VIEW, DEMO_DIALOG_RE),
        DEMO_DIALOGHOST_VM.relative_to(ROOT).as_posix(): read_all(DEMO_DIALOGHOST_VM, DEMO_RELEASE_RE),
    }


def write_all(path: pathlib.Path, pattern: re.Pattern[str], version: str) -> None:
    raw = path.read_bytes()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = (raw[3:] if bom else raw).decode("utf-8")
    updated, count = pattern.subn(lambda m: m.group(0).replace(m.group(1), version), text)
    if count < 1:
        raise SystemExit(f"{path.relative_to(ROOT)}: no version pin to replace")
    path.write_bytes((b"\xef\xbb\xbf" if bom else b"") + updated.encode("utf-8"))


def write(path: pathlib.Path, pattern: re.Pattern[str], version: str) -> None:
    raw = path.read_bytes()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = (raw[3:] if bom else raw).decode("utf-8")
    updated, count = pattern.subn(lambda m: m.group(0).replace(m.group(1), version), text, count=1)
    if count != 1:
        raise SystemExit(f"{path.relative_to(ROOT)}: the version to replace was not found")
    path.write_bytes((b"\xef\xbb\xbf" if bom else b"") + updated.encode("utf-8"))


def section(changelog: str, header: str) -> str:
    """The body of the section that starts with the given header line, up to the next '## ['."""
    start = changelog.find(header)
    if start < 0:
        return ""
    body = changelog.find("\n", start) + 1
    end = changelog.find("\n## [", body)
    return changelog[body: end if end >= 0 else len(changelog)]


def check() -> int:
    found = versions()
    distinct = sorted(set(found.values()))
    ok = True

    if len(distinct) != 1:
        print("The version files disagree:")
        for name, value in found.items():
            print(f"  {name}: {value}")
        ok = False

    # The managed MIGRATION pin is the fork ("after") example; the upstream ("before") example must
    # stay at the upstream baseline (round-8 F8-PM-02: the guard used to read the first pin, so it
    # happily bumped the upstream example to the fork version and left the instruction stale).
    upstream_pin = read(MIGRATION, MIGRATION_UPSTREAM_PIN_RE)
    if upstream_pin != "1.0.0":
        print(f"docs/MIGRATION.md: the upstream 'before' example pin is {upstream_pin}, expected the upstream baseline 1.0.0")
        ok = False

    # The MIGRATION walkthrough must carry an entry for every released version from the
    # pinned floor onward (round-11 F11-PM-03, floor pinned in round 12 F12-DOCS-06): the
    # old check verified only the current version as a bare substring anywhere in the file,
    # so historical gaps (the missing 1.10.4 entry) were grandfathered forever. The floor is
    # the constant 1.3.0 (the first walkthrough bullet), NOT derived from the file itself:
    # deleting the oldest bullet must not silently lower the floor and grandfather it too.
    # Versions below 1.3.0 (1.0.0-1.2.0) predate the walkthrough and stay out of scope.
    changelog = CHANGELOG.read_text(encoding="utf-8-sig")
    bullet_versions = [tuple(int(p) for p in t.split(".")) for t in re.findall(r"^- \*\*(\d+\.\d+\.\d+)\*\*", MIGRATION.read_text(encoding="utf-8-sig"), re.M)]
    if len(bullet_versions) != len(set(bullet_versions)):
        _dupes = sorted({v for v in bullet_versions if bullet_versions.count(v) > 1})
        print(f"docs/MIGRATION.md walkthrough has duplicate version bullets: {", ".join(".".join(str(p) for p in v) for v in _dupes)} — merge them into one bullet per version (F13-DOCS-05)")
        ok = False
    if distinct and not bullet_versions:
        print("docs/MIGRATION.md has no walkthrough bullets (- **X.Y.Z**) at or above the pinned 1.3.0 floor")
        ok = False
    elif distinct:
        def vkey(text: str) -> tuple[int, ...]:
            return tuple(int(p) for p in text.split("."))

        bullet_set = set(bullet_versions)
        released = [vkey(t) for t in re.findall(r"^## \[(\d+\.\d+\.\d+)\]", changelog, re.M)]
        missing = [v for v in released if v >= (1, 3, 0) and v not in bullet_set]
        current = vkey(distinct[0])
        if current not in bullet_set and current not in missing:
            missing.append(current)
        if missing:
            names = ", ".join(".".join(str(p) for p in v) for v in sorted(missing))
            print(f"docs/MIGRATION.md walkthrough is missing entries for released versions: {names} (see docs/RELEASE.md)")
            ok = False
    # Forgiven-gate review stamp (round-12 F12-PM-01, mechanized): every MINOR train must
    # carry a stamped publish-or-re-forgive decision in docs/RELEASE.md ("- **X.Y.0** —
    # reviewed ..."). PATCH releases ride on their MINOR's stamp. Without a stamp the
    # check fails, so the train cannot silently ship another forgiven MINOR.
    if distinct:
        _cur = tuple(int(part) for part in distinct[0].split("."))
        _release_md = (ROOT / "docs" / "RELEASE.md").read_text(encoding="utf-8-sig")
        # Stamp contract (round-13 F13-PM-02, expiry/count semantics round-14 F14-PM-03):
        # "- **X.Y.0** — reviewed YYYY-MM-DD: (published|re-forgiven) ... until <next MINOR
        # or a date not before the review>", with a re-forgiven stamp naming NUGET_API_KEY,
        # no duplicate stamp per train, and - from train 1.29.0 - the consecutive
        # re-forgiven count in the line. Validated for EVERY MINOR train from 1.19.0 to the
        # current one (a stamp for a future train, written ahead of its release, must match too).
        import datetime as _dt

        def _stamp_valid(_name, _m):
            _date_s, _verb, _rest = _m.group(3), _m.group(4), _m.group(5)
            try:
                _date = _dt.date.fromisoformat(_date_s)
            except ValueError:
                _date = None
            if _date is None or _date > _dt.date.today():
                print(f"docs/RELEASE.md stamp for {_name} has an invalid or future date '{_date_s}' (F14-PM-03)")
                return False
            _exp = re.search(r"\buntil (\d+\.\d+\.0|\d{4}-\d{2}-\d{2})\b", _rest)
            if not _exp:
                print(f"docs/RELEASE.md stamp for {_name} names no expiry ('until <next MINOR or date>') (F14-PM-03)")
                return False
            _expiry = _exp.group(1)
            if re.fullmatch(r"\d+\.\d+\.0", _expiry):
                _parts = [int(x) for x in _name.split(".")]
                _next = f"{_parts[0]}.{_parts[1] + 1}.0"
                if _expiry != _next:
                    print(f"docs/RELEASE.md stamp for {_name} expires at {_expiry}, not the next MINOR {_next} (F14-PM-03): a stamp expiring at its own train is a rubber stamp")
                    return False
            elif _dt.date.fromisoformat(_expiry) < _date:
                print(f"docs/RELEASE.md stamp for {_name} expires ({_expiry}) before it was reviewed ({_date_s}) (F14-PM-03)")
                return False
            if _verb == "re-forgiven" and "NUGET_API_KEY" not in _rest:
                print(f"docs/RELEASE.md stamp for {_name} re-forgives without naming NUGET_API_KEY (F14-PM-03)")
                return False
            return True

        _stamp_re = re.compile(r"^- \*\*(\d+)\.(\d+)\.0\*\* — reviewed (\d{4}-\d{2}-\d{2}): (published|re-forgiven)\b(.*)$", re.M)
        _found = {}
        _verbs = {}
        for _m in _stamp_re.finditer(_release_md):
            _k = (int(_m.group(1)), int(_m.group(2)))
            if _k in _found:
                print(f"docs/RELEASE.md carries duplicate forgiven-gate stamps for {_k[0]}.{_k[1]}.0 (F14-PM-03)")
                ok = False
                continue
            _found[_k] = _m
            _verbs[_k] = _m.group(4)
        for _t, _m in sorted(_found.items()):
            if not _stamp_valid(f"{_t[0]}.{_t[1]}.0", _m):
                ok = False
            elif _t >= (1, 29) and _verbs.get(_t) == "re-forgiven":
                _count = 0
                _walk = _t
                while _verbs.get(_walk) == "re-forgiven":
                    _count += 1
                    _walk = (_walk[0], _walk[1] - 1) if _walk[1] > 0 else (_walk[0] - 1, 99)
                if not re.search(rf"consecutive re-forgiven #{_count}\b", _m.group(5)):
                    print(f"docs/RELEASE.md stamp for {_t[0]}.{_t[1]}.0 must record 'consecutive re-forgiven #{_count}' (F14-PM-03): the forgiven train rolls only with a counted, visible decision")
                    ok = False
        _t = (1, 19)
        while _t <= (_cur[0], _cur[1]):
            if _t not in _found:
                _name = f"{_t[0]}.{_t[1]}.0"
                print(f"docs/RELEASE.md has no forgiven-gate review stamp for {_name} (round-13 F13-PM-02): record the publish-or-re-forgive decision for the {_name} train before releasing")
                ok = False
            _t = (_t[0], _t[1] + 1) if _t[1] < 99 else (_t[0] + 1, 0)

    if "## [Unreleased]" not in changelog:
        print("CHANGELOG.md has no '## [Unreleased]' section")
        ok = False
    elif distinct and f"## [{distinct[0]}]" not in changelog:
        print(f"CHANGELOG.md has no '## [{distinct[0]}]' section for the current version")
        ok = False
    elif distinct:
        # The current version's section is dated (published or about to be tagged) while [Unreleased] still
        # carries notes: the next version has to be opened by a bump first (round-5 F5-ARCH-02).
        dated = re.search(r"^## \[" + re.escape(distinct[0]) + r"\] — \d{4}-\d{2}-\d{2}", changelog, re.M)
        if dated and section(changelog, "## [Unreleased]").strip():
            print(
                f"CHANGELOG.md has pending notes under '## [Unreleased]' while '## [{distinct[0]}]' is already "
                "dated — bump the version to open the next section"
            )
            ok = False

        # A dated current-version section means the release is being cut: its human summary must exist
        # and say something. ROOT-relative: the gate must not depend on the caller's CWD (F9-PM-04).
        summary_path = ROOT / "docs" / "releases" / f"{distinct[0]}.md"
        if dated and (not summary_path.exists() or len(summary_path.read_text(encoding="utf-8-sig").strip()) < 40):
            print(f"docs/releases/{distinct[0]}.md is missing or effectively empty — a release needs its human summary (see docs/RELEASE.md)")
            ok = False

    # Breaking-change classification (round-13 F13-PM-01/F13-PM-03, blocking round-14
    # F14-PM-01/F14-PM-02): in 1.x a MINOR/PATCH whose public snapshot seals a type or
    # removes a member (multiset diff per owning type header, so duplicated member lines
    # cannot hide a removal), or whose CHANGELOG section uses ### Removed, FAILS - a
    # plain "Breaking" word no longer labels it through. The only deliberate exception is
    # a "### Breaking (errata)" heading (recorded errata); a >=2.0 MAJOR must carry a
    # "### Breaking" heading for the same diff. When no previous tag/snapshot is reachable
    # the check FAILS instead of skipping, unless CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT=1
    # waives it explicitly (shallow/tagless clones); full-history checkouts (CI fetch-depth: 0) need no waiver.
    if distinct:
        _cur_t = tuple(int(p) for p in distinct[0].split("."))
        _section_m = re.search(rf"^## \[{re.escape(distinct[0])}\].*?(?=^## \[|\Z)", changelog, re.M | re.S)
        _section = _section_m.group(0) if _section_m else ""
        _has_breaking = bool(re.search(r"^###\s+Breaking\b", _section, re.M))
        _has_errata = bool(re.search(r"^###\s+Breaking\s*\(errata\)", _section, re.M))
        if "### Removed" in _section and not _has_breaking:
            print(f"CHANGELOG.md [{distinct[0]}] uses ### Removed without a ### Breaking heading (F14-PM-02): removals must be labelled with the heading, and in 1.x only a deliberate ### Breaking (errata) heading may carry them")
            ok = False
        _prev_tag = None
        _tags_run = subprocess.run(["git", "tag", "--merged", "HEAD", "--list", "v*.*.*"], cwd=ROOT, capture_output=True, text=True)
        if _tags_run.returncode == 0:
            _cands = []
            for _tag in _tags_run.stdout.splitlines():
                _vm = re.fullmatch(r"v(\d+)\.(\d+)\.(\d+)", _tag.strip())
                if _vm:
                    _vt = tuple(int(x) for x in _vm.groups())
                    if _vt < _cur_t and (_cur_t[0] > 1 or _vt[0] == _cur_t[0]):
                        _cands.append((_vt, _tag.strip()))
            if _cands:
                _prev_tag = max(_cands)[1]
        _snap_path = "tests/Crystal.UI.Tests/PublicApi.snapshot.txt"
        _show = subprocess.run(["git", "show", f"{_prev_tag}:{_snap_path}"], cwd=ROOT, capture_output=True, text=True) if _prev_tag else None
        if _prev_tag and _show is not None and _show.returncode == 0:
            _old_text = _show.stdout[1:] if _show.stdout.startswith(chr(65279)) else _show.stdout
            _old_lines = _old_text.splitlines()
            _new_lines = (ROOT / _snap_path).read_text(encoding="utf-8-sig").splitlines()

            def _headers(lines):
                out = {}
                for _l in lines:
                    if _l.startswith("type ") and " :: " in _l:
                        _lhs, _rhs = _l.split(" :: ", 1)
                        out[_lhs.strip()] = _rhs
                return out

            def _by_type(lines):
                out = {}
                cur = None
                for _l in lines:
                    if _l.startswith("type ") and " :: " in _l:
                        cur = _l.split(" :: ", 1)[0].strip()
                        out.setdefault(cur, [])
                    elif cur is not None and _l.strip():
                        out[cur].append(_l)
                return out

            _old_h, _new_h = _headers(_old_lines), _headers(_new_lines)
            _sealed = [k for k in _new_h if k in _old_h and "sealed" in _new_h[k] and "sealed" not in _old_h[k]]
            _old_by, _new_by = _by_type(_old_lines), _by_type(_new_lines)
            _removed = []
            for _lhs, _olines in _old_by.items():
                if _lhs not in _new_by:
                    _removed.extend(_olines)
                else:
                    _removed.extend((Counter(_olines) - Counter(_new_by[_lhs])).elements())
            _breaking_diff = bool(_sealed or _removed)
            if _cur_t[0] == 1:
                if _breaking_diff and not _has_errata:
                    print(f"public API snapshot vs {_prev_tag}: sealed={_sealed or None}, removed members={len(_removed)} (first: {_removed[:3]}) - 1.x MINOR/PATCH releases must not break the public API (F14-PM-01); only a deliberate '### Breaking (errata)' heading may label such a diff, and a plain Breaking marker no longer suffices")
                    ok = False
            elif _breaking_diff and not _has_breaking:
                print(f"public API snapshot vs {_prev_tag}: sealed={_sealed or None}, removed members={len(_removed)} (first: {_removed[:3]}) - a MAJOR with this diff must carry a '### Breaking' heading in its CHANGELOG section (F14-PM-02)")
                ok = False
        elif os.environ.get("CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT") == "1":
            print("note: snapshot classification check skipped by CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT=1 waiver (no reachable previous tag/snapshot)")
        else:
            print(f"snapshot classification check could not run: no reachable previous vX.Y.Z tag or its {_snap_path} is unavailable (F14-PM-02) - run --check from a full-history checkout with tags, or set CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT=1 to waive explicitly")
            ok = False

    # PERF.md must cite the CI run and commit its table was recorded from (round-9 F9-PERF-01),
    # and the citation must be current (round-11 F11-PERF-01, widened in round 12 F12-PERF-02):
    # if any MEASUREMENT INPUT changed since the recording commit — library sources, the test
    # projects compiling into the measured legs, csprojs beyond the <Version> line, or the CI
    # test/coverage step lines — the recorded numbers describe a measurement system that no
    # longer exists, even when src/Crystal.UI itself is untouched. The Budgets column must
    # also agree with the test constants. Requires a full-history checkout (CI uses
    # fetch-depth: 0 at both --check call sites).
    perf = (ROOT / "docs" / "PERF.md").read_text(encoding="utf-8-sig")
    if not re.search(r"run `\d{6,}`", perf[:4000]):
        print("docs/PERF.md does not cite the CI run its performance table was recorded from")
        ok = False
    commit_match = re.search(r"commit `([0-9a-f]{7,40})`", perf[:4000])
    if not commit_match:
        print("docs/PERF.md does not cite the recording commit next to the run id")
        ok = False
    else:
        recorded = commit_match.group(1)
        verified = subprocess.run(["git", "rev-parse", "--verify", recorded + "^{commit}"],
                                  cwd=ROOT, capture_output=True, text=True)
        if verified.returncode != 0:
            print(f"docs/PERF.md records commit {recorded}, which is not in this checkout's history (full history required)")
            ok = False
        else:
            def _diff_names(*paths):
                run = subprocess.run(["git", "diff", "--name-only", recorded, "HEAD", "--", *paths],
                                     cwd=ROOT, capture_output=True, text=True)
                return [line for line in run.stdout.splitlines() if line]

            def _diff_lines(path):
                run = subprocess.run(["git", "diff", "-U0", recorded, "HEAD", "--", path],
                                     cwd=ROOT, capture_output=True, text=True)
                return [line for line in run.stdout.splitlines()
                        if line.startswith(("+", "-")) and not line.startswith(("+++", "---"))]

            def _csproj_content_changed(path):
                # A pure <Version> bump (the release commit) must not force a re-record;
                # anything else in a csproj (defines, references, packages) changes what
                # is measured.
                return any("<Version>" not in line and "<VersionPrefix>" not in line
                           and "<VersionSuffix>" not in line for line in _diff_lines(path))

            changed = []
            for name in _diff_names():
                if name in ("Directory.Build.props", "global.json",
                            "tests/Crystal.UI.Tests/xunit.runner.json"):
                    # Build/restore/test-runner inputs: they change what is built and
                    # measured even though no measured source changed (F13-PERF-01).
                    changed.append(name)
                elif name.endswith("packages.lock.json"):
                    changed.append(name)
                elif name.startswith(("src/Crystal.UI/", "tests/Crystal.UI.Tests/",
                                       "tests/Crystal.UI.TemplateHost/")):
                    if (name.endswith((".cs", ".xaml", ".resx"))
                            or "/Themes/Resources/" in name
                            or name.endswith((".props", ".targets"))):
                        changed.append(name)
                    elif name.endswith(".csproj") and _csproj_content_changed(name):
                        changed.append(name)
            # ci.yml counts only through its measurement-defining lines: totals/floors edits
            # in the harvest commit must not invalidate the recording they describe, but the
            # runner/SDK/matrix/topology lines define the measurement system too
            # (F13-PERF-01), so they are patterns now.
            _ci_patterns = ("dotnet test", "--collect:", "coverage.cobertura", "coverage-${{",
                            "coverage-$short", "startup-perf", "PublicApi.snapshot.actual-",
                            "runs-on", "dotnet-version", "setup-dotnet", "fetch-depth",
                            "matrix", "fail-fast", "actions/checkout", "cache:", "concurrency")
            if any(pattern in line for line in _diff_lines(".github/workflows/ci.yml")
                   for pattern in _ci_patterns):
                changed.append(".github/workflows/ci.yml (test/coverage step lines)")
            if changed:
                print("docs/PERF.md performance table predates measurement-input changes since the recording commit:")
                for line in changed[:10]:
                    print(f"  {line}")
                print("re-record the table from the latest CI run's startup-perf summaries (see docs/PERF.md and docs/RELEASE.md)")
                ok = False

    # The Budgets column must agree with the constants the tests assert (round-12
    # F12-PERF-02): nothing previously checked the two sides against each other.
    _perf_tests = (ROOT / "tests" / "Crystal.UI.Tests" / "StartupPerformanceTests.cs").read_text(encoding="utf-8-sig")

    def _budget_const(name):
        found = re.search(rf"{name} = ([\d_]+)", _perf_tests)
        return int(found.group(1).replace("_", "")) if found else None

    def _perf_cell_ints(marker):
        for line in perf.splitlines():
            if line.strip().startswith("|") and marker in line:
                cells = line.split("|")
                return [int(x) for x in re.findall(r"\d+", cells[5])] if len(cells) > 5 else []
        return []

    for _label, _const_name, _marker in [
        ("icons budget", "IconBudgetMs", "Icons.json` parsed"),
        ("card creation budget", "CardCreationBudgetMs", "constructed + first rendered"),
        ("card resize budget", "CardResizeBudgetMs", "50 `Card`s resized"),
        ("theme switch budget", "ThemeSwitchBudgetMs", "Theme switch Light"),
        ("geometry re-parse budget", "FirstGeometryBudgetMs", "geometry re-parse,"),
        ("show-window budget", "ShowWindowBudgetMs", "Show + render tick"),
    ]:
        _expected = _budget_const(_const_name)
        _cell = _perf_cell_ints(_marker)
        if _expected is None or not _cell or _cell[0] != _expected:
            print(f"docs/PERF.md {_label} drift: StartupPerformanceTests.{_const_name}={_expected}, PERF table={_cell[:1] or None} — keep the table and the test constants in sync")
            ok = False

    # Round-14 additions (F14-PERF-01/F14-PERF-04): the SetTheme-only sub-budget and the
    # allocation budgets must be quoted in PERF.md so constants and doc cannot drift apart.
    _sub_budget = _budget_const("ThemeSwitchSetThemeBudgetMs")
    if _sub_budget is None or "SetTheme-only" not in perf or f"{_sub_budget} ms" not in perf:
        print(f"docs/PERF.md theme-switch sub-budget drift: StartupPerformanceTests.ThemeSwitchSetThemeBudgetMs={_sub_budget}, PERF.md lacks the SetTheme-only {_sub_budget} ms sub-budget \u2014 keep the table and the test constants in sync")
        ok = False
    for _alloc_label, _alloc_const in [
        ("icons", "IconAllocBudgetMb"),
        ("theme", "ThemeAllocBudgetMb"),
        ("cards", "CardsAllocBudgetMb"),
        ("theme switch", "ThemeSwitchAllocBudgetMb"),
    ]:
        _alloc = _budget_const(_alloc_const)
        if _alloc is None or f"{_alloc} MB" not in perf:
            print(f"docs/PERF.md {_alloc_label} allocation budget drift: StartupPerformanceTests.{_alloc_const}={_alloc}, PERF.md lacks '{_alloc} MB' \u2014 keep the table and the test constants in sync")
            ok = False

    _theme_m = re.search(r"ThemeBudgetMs => IsNetFramework \? (\d+) : Environment\.Version\.Major >= 10 \? (\d+) : (\d+)", _perf_tests)
    _theme_row = next((line for line in perf.splitlines()
                       if line.strip().startswith("|") and "control styles built" in line), "")
    _theme_cell_m = re.search(r"\| (\d+) ms net8/net48, (\d+) ms net10 \|", _theme_row)
    _theme_perf = [int(_theme_cell_m.group(1)), int(_theme_cell_m.group(2))] if _theme_cell_m else []
    if (not _theme_m or len(_theme_perf) < 2 or _theme_perf[0] != int(_theme_m.group(1))
            or _theme_perf[0] != int(_theme_m.group(3)) or _theme_perf[1] != int(_theme_m.group(2))):
        print(f"docs/PERF.md theme budget drift: StartupPerformanceTests.ThemeBudgetMs={_theme_m.groups() if _theme_m else None}, PERF table={_theme_perf[:2] or None} — keep the table and the test constants in sync")
        ok = False

    # Icon-index memory budget and the window share/ceiling the table quotes
    # (F13-PERF-02): the list above covered the millisecond constants only.
    _icon_chars = _budget_const("IconCharsBudget")
    if _icon_chars is None or f"< {_icon_chars / 1_000_000:.1f}M chars" not in perf:
        print(f"docs/PERF.md icon-index budget drift: StartupPerformanceTests.IconCharsBudget={_icon_chars}, PERF table lacks '< {_icon_chars / 1_000_000:.1f}M chars' \u2014 keep the table and the test constants in sync")
        ok = False

    _window_share = _budget_const("WindowShareOfTheme")
    _window_row = next((line for line in perf.splitlines()
                        if line.strip().startswith("|") and "created and templated" in line), "")
    _share_m = re.search(r"< theme/(\d+)", _window_row)
    _ceiling_m = re.search(r"ThemeBudget/(\d+) absolute \((\d+)/(\d+)/(\d+) ms\)", _window_row)
    _theme_budgets = [int(_theme_m.group(3)), int(_theme_m.group(2)), int(_theme_m.group(1))] if _theme_m else []
    _ceilings = [b // 4 for b in _theme_budgets]
    if (_window_share is None or not _share_m or int(_share_m.group(1)) != _window_share
            or not _ceiling_m or int(_ceiling_m.group(1)) != 4
            or [int(_ceiling_m.group(i)) for i in (2, 3, 4)] != _ceilings):
        print(f"docs/PERF.md window budget drift: StartupPerformanceTests.WindowShareOfTheme={_window_share}, PERF table share/ceiling={_share_m.groups() if _share_m else None}/{_ceiling_m.groups() if _ceiling_m else None}, expected ceilings {_ceilings} \u2014 keep the table and the test constants in sync")
        ok = False

    # Coverage floors quoted in PERF.md must equal the gates step's $floors (F13-PERF-01):
    # the harvest carve-out exempts floors edits from the currency guard, so without this
    # agreement a lowered floor would leave the PERF paragraph silently stale.
    _ci_text = (ROOT / ".github" / "workflows" / "ci.yml").read_text(encoding="utf-8-sig")
    _floors_m = re.search(r"\$floors = @\{ 'net8' = ([\d.]+); 'net10' = ([\d.]+); 'net48' = ([\d.]+) \}", _ci_text)
    _floors_quoted = re.findall(r"to ([\d.]+)/([\d.]+)/([\d.]+) %", perf)
    if (not _floors_m or not _floors_quoted
            or [f"{float(_floors_m.group(i)) * 100:.1f}" for i in (1, 2, 3)] != list(_floors_quoted[-1])):
        print(f"docs/PERF.md coverage-floor drift: ci.yml $floors={_floors_m.groups() if _floors_m else None}, PERF paragraph quotes {_floors_quoted[-1] if _floors_quoted else None} \u2014 keep them in sync")
        ok = False

    # Headroom column recomputation (F13-PERF-02): every printed headroom must reproduce
    # from the table's own printed timings and budgets (tightest leg wins; the window row
    # binds at min(theme/share, ceiling) per leg, not at the absolute ceiling alone).
    def _row(marker):
        return next((line.split("|") for line in perf.splitlines()
                     if line.strip().startswith("|") and marker in line), [])

    def _timings(marker):
        cells = _row(marker)
        return [float(x) for x in re.findall(r"\d+\.\d+|\d+", " ".join(cells[2:5]))] if len(cells) > 5 else []

    def _check_headroom(label, marker, recomputed):
        cells = _row(marker)
        found = re.search(r"([\d.]+)\u00d7", cells[6]) if len(cells) > 6 else None
        printed = found.group(1) if found else None
        if printed is None or f"{recomputed:.1f}" != printed:
            print(f"docs/PERF.md {label} headroom drift: printed {printed}, recomputed {recomputed:.1f} from the table's own timings \u2014 recompute the Headroom column, do not hand-write it")
            return False
        return True

    _icons_budget = _budget_const("IconBudgetMs")
    _icons_vals = _timings("Icons.json` parsed")
    if (_icons_budget is None or not _icons_vals
            or not _check_headroom("icons", "Icons.json` parsed", _icons_budget / max(_icons_vals))):
        ok = False

    _theme_timings = _timings("control styles built")
    if len(_theme_timings) == 3 and len(_theme_budgets) == 3:
        if not _check_headroom("theme", "control styles built",
                               min(b / t for b, t in zip(_theme_budgets, _theme_timings))):
            ok = False

    _window_timings = _timings("created and templated")
    if len(_window_timings) == 3 and len(_theme_timings) == 3 and _window_share:
        _binding = min(min(t / _window_share, c) / w
                       for t, c, w in zip(_theme_timings, _ceilings, _window_timings))
        if not _check_headroom("window", "created and templated", _binding):
            ok = False

    for _label, _marker, _const in [
        ("card creation", "constructed + first rendered", "CardCreationBudgetMs"),
        ("card resize", "50 `Card`s resized", "CardResizeBudgetMs"),
        ("theme switch", "Theme switch Light", "ThemeSwitchBudgetMs"),
        ("geometry re-parse", "geometry re-parse,", "FirstGeometryBudgetMs"),
        ("show window", "Show + render tick", "ShowWindowBudgetMs"),
    ]:
        _budget = _budget_const(_const)
        _vals = _timings(_marker)
        if _budget is None or not _vals:
            print(f"docs/PERF.md {_label} drift: StartupPerformanceTests.{_const}={_budget}, PERF timings={_vals or None} \u2014 keep the table and the test constants in sync")
            ok = False
        elif not _check_headroom(_label, _marker, _budget / max(_vals)):
            ok = False

    if ok:
        print(f"version {distinct[0]} agrees in the library, the template package and the template pin")
    return 0 if ok else 1


def bump(new_version: str) -> int:
    if not VERSION_ARG_RE.match(new_version):
        print(f"'{new_version}' is not a major.minor.patch version")
        return 1

    raw = CHANGELOG.read_bytes()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = (raw[3:] if bom else raw).decode("utf-8")
    if "## [Unreleased]" not in text:
        print("CHANGELOG.md has no '## [Unreleased]' section")
        return 1
    if f"## [{new_version}]" in text:
        print(f"CHANGELOG.md already has a '## [{new_version}]' section")
        return 1

    today = datetime.date.today().isoformat()
    heading = f"## [{new_version}] — {today}"
    newline = "\r\n" if "\r\n" in text else "\n"
    lines = text.split(newline)
    unreleased_at = next(i for i, line in enumerate(lines) if line.strip() == "## [Unreleased]")
    section_end = next((i for i in range(unreleased_at + 1, len(lines)) if lines[i].startswith("## [")), len(lines))
    notes = lines[unreleased_at + 1:section_end]
    while notes and not notes[0].strip():
        notes.pop(0)
    while notes and not notes[-1].strip():
        notes.pop()
    # The notes move under the new dated heading; [Unreleased] starts empty (round-7 F7-DOCS-02).
    text = newline.join(lines[:unreleased_at + 1] + ["", heading, ""] + notes + ([""] if notes else []) + lines[section_end:])

    write(LIBRARY_CSPROJ, VERSION_RE, new_version)
    write(TEMPLATES_CSPROJ, VERSION_RE, new_version)
    write(TEMPLATE_PROJECT_CSPROJ, PIN_RE, new_version)
    write_all(SAMPLE_README, PIN_RE, new_version)
    write_all(SAMPLE_CSPROJ, PIN_RE, new_version)
    write(MIGRATION, MIGRATION_FORK_PIN_RE, new_version)
    write_all(DEMO_SNACKBAR_VM, DEMO_UPDATE_RE, new_version)
    write_all(DEMO_CARD_VIEW, DEMO_CARD_RE, new_version)
    write_all(DEMO_DIALOGHOST_VIEW, DEMO_DIALOG_RE, new_version)
    write_all(DEMO_DIALOGHOST_VM, DEMO_RELEASE_RE, new_version)
    CHANGELOG.write_bytes((b"\xef\xbb\xbf" if bom else b"") + text.encode("utf-8"))

    print(f"version set to {new_version}; CHANGELOG section '## [{new_version}] — {today}' opened")
    print(f"next: the notes moved under the new heading \u2014 create docs/releases/{new_version}.md with the human summary, commit, tag v{new_version}")
    return 0


def main(argv: list[str]) -> int:
    if len(argv) == 2 and argv[1] == "--check":
        return check()
    if len(argv) == 2:
        return bump(argv[1])
    print(__doc__)
    return 2


if __name__ == "__main__":
    sys.exit(main(sys.argv))
