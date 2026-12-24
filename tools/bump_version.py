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
import pathlib
import re
import subprocess
import sys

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
    # walkthrough's first bullet onward (round-11 F11-PM-03): the old check verified only the
    # current version as a bare substring anywhere in the file, so historical gaps (the
    # missing 1.10.4 entry) were grandfathered forever. The floor is the oldest bullet already
    # present; versions below it predate the walkthrough and stay out of scope.
    changelog = CHANGELOG.read_text(encoding="utf-8-sig")
    bullet_versions = [tuple(int(p) for p in t.split(".")) for t in re.findall(r"^- \*\*(\d+\.\d+\.\d+)\*\*", MIGRATION.read_text(encoding="utf-8-sig"), re.M)]
    if distinct and not bullet_versions:
        print("docs/MIGRATION.md has no walkthrough bullets (- **X.Y.Z**) to derive the covered range from")
        ok = False
    elif distinct:
        def vkey(text: str) -> tuple[int, ...]:
            return tuple(int(p) for p in text.split("."))

        bullet_set = set(bullet_versions)
        released = [vkey(t) for t in re.findall(r"^## \[(\d+\.\d+\.\d+)\]", changelog, re.M)]
        missing = [v for v in released if v >= min(bullet_versions) and v not in bullet_set]
        current = vkey(distinct[0])
        if current not in bullet_set and current not in missing:
            missing.append(current)
        if missing:
            names = ", ".join(".".join(str(p) for p in v) for v in sorted(missing))
            print(f"docs/MIGRATION.md walkthrough is missing entries for released versions: {names} (see docs/RELEASE.md)")
            ok = False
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

    # PERF.md must cite the CI run and commit its table was recorded from (round-9 F9-PERF-01),
    # and the citation must be current (round-11 F11-PERF-01): if any library source under
    # src/Crystal.UI (*.cs, *.xaml, the icon index) changed since the recording commit, the
    # recorded numbers describe a library that no longer exists — re-record from the latest
    # CI run's summaries. Requires a full-history checkout (CI uses fetch-depth: 0 at both
    # --check call sites).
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
            diff = subprocess.run(["git", "diff", "--name-only", recorded, "HEAD", "--", "src/Crystal.UI"],
                                  cwd=ROOT, capture_output=True, text=True)
            changed = [line for line in diff.stdout.splitlines()
                       if line.endswith((".cs", ".xaml")) or line.endswith("Themes/Resources/Icons.json")]
            if changed:
                print("docs/PERF.md performance table predates library changes since the recording commit:")
                for line in changed[:10]:
                    print(f"  {line}")
                print("re-record the table from the latest CI run's startup-perf summaries (see docs/PERF.md)")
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
