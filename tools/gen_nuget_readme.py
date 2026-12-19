#!/usr/bin/env python3
"""Regenerates README-nuget-eng.md from README.md — the readme nuget.org shows for the package.

Differences to the repository readme:
- the language-switcher line is dropped (NuGet shows one page);
- every relative link and image source becomes an absolute URL to the fork repository on GitHub,
  because on nuget.org the relative paths point at the package page, not at the repository.

Usage: python3 tools/gen_nuget_readme.py [--check]
  --check  exits with code 1 if README-nuget-eng.md is not the generated output.
"""

from __future__ import annotations

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
REPO = "https://github.com/BIMSoftwareDev/crystal.ui"
BRANCH = "develop"
SOURCE = ROOT / "README.md"
TARGET = ROOT / "README-nuget-eng.md"


def generate(readme: str) -> str:
    text = readme.replace("\ufeff", "")
    # the language switcher is a repository-only concern
    text = re.sub(r"^\*\*Language:\*\*.*\n\n", "", text, flags=re.M)

    def link(match: re.Match[str]) -> str:
        target = match.group(1)
        if re.match(r"[a-zA-Z][a-zA-Z0-9+.-]*:|#", target):
            return match.group(0)
        return "](%s/blob/%s/%s)" % (REPO, BRANCH, target)

    text = re.sub(r"\]\(([^)]+)\)", link, text)

    def src(match: re.Match[str]) -> str:
        target = match.group(2)
        if re.match(r"[a-zA-Z][a-zA-Z0-9+.-]*:|data:", target):
            return match.group(0)
        return match.group(1) + "%s/raw/%s/%s" % (REPO, BRANCH, target) + match.group(3)

    text = re.sub(r'(\bsrc=")([^"]+)(")', src, text)
    return text


def main() -> int:
    generated = generate(SOURCE.read_text(encoding="utf-8-sig"))
    if "--check" in sys.argv:
        current = TARGET.read_text(encoding="utf-8-sig") if TARGET.exists() else ""
        if current.replace("\r\n", "\n") != generated:
            print("README-nuget-eng.md is stale: run python3 tools/gen_nuget_readme.py")
            return 1
        print("README-nuget-eng.md is up to date")
        return 0
    TARGET.write_text(generated, encoding="utf-8")
    print("wrote %s (%d chars)" % (TARGET.name, len(generated)))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
