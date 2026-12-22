#!/usr/bin/env python3
"""Bump the version of the fork's packages and open the CHANGELOG section for it.

    python3 tools/bump_version.py 1.2.0     # set the version everywhere, date the CHANGELOG section
    python3 tools/bump_version.py --check   # verify the version files agree and [Unreleased] exists

The version lives in three files:

    src/Crystal.UI/Crystal.UI.csproj                           <Version>
    templates/Crystal.UI.Templates.csproj                      <Version>
    templates/crystal-revit-plugin/CrystalRevitPlugin.csproj   the PackageReference to the library

CI runs `--check` before the build, so a release cannot ship a library whose version differs from
the template's pin. `--check` also fails when `## [Unreleased]` still has notes while the current
version's CHANGELOG section is already dated — those notes belong to a version that was not bumped.
"""
from __future__ import annotations

import datetime
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
LIBRARY_CSPROJ = ROOT / "src" / "Crystal.UI" / "Crystal.UI.csproj"
TEMPLATES_CSPROJ = ROOT / "templates" / "Crystal.UI.Templates.csproj"
TEMPLATE_PROJECT_CSPROJ = ROOT / "templates" / "crystal-revit-plugin" / "CrystalRevitPlugin.csproj"
CHANGELOG = ROOT / "CHANGELOG.md"

VERSION_RE = re.compile(r"<Version>([^<]+)</Version>")
PIN_RE = re.compile(r'Include="(?:BIMSoftwareDev\.)?Crystal\.UI" Version="([^"]+)"')
VERSION_ARG_RE = re.compile(r"^\d+\.\d+\.\d+$")


def read(path: pathlib.Path, pattern: re.Pattern[str]) -> str:
    match = pattern.search(path.read_text(encoding="utf-8-sig"))
    if not match:
        raise SystemExit(f"{path.relative_to(ROOT)} has no match for {pattern.pattern}")
    return match.group(1)


def versions() -> dict[str, str]:
    return {
        LIBRARY_CSPROJ.relative_to(ROOT).as_posix(): read(LIBRARY_CSPROJ, VERSION_RE),
        TEMPLATES_CSPROJ.relative_to(ROOT).as_posix(): read(TEMPLATES_CSPROJ, VERSION_RE),
        TEMPLATE_PROJECT_CSPROJ.relative_to(ROOT).as_posix(): read(TEMPLATE_PROJECT_CSPROJ, PIN_RE),
    }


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

    changelog = CHANGELOG.read_text(encoding="utf-8-sig")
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
    text = text.replace("## [Unreleased]", f"## [Unreleased]\n\n## [{new_version}] — {today}", 1)

    write(LIBRARY_CSPROJ, VERSION_RE, new_version)
    write(TEMPLATES_CSPROJ, VERSION_RE, new_version)
    write(TEMPLATE_PROJECT_CSPROJ, PIN_RE, new_version)
    CHANGELOG.write_bytes((b"\xef\xbb\xbf" if bom else b"") + text.encode("utf-8"))

    print(f"version set to {new_version}; CHANGELOG section '## [{new_version}] — {today}' opened")
    print("next: fill the CHANGELOG section, commit, tag v" + new_version)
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
