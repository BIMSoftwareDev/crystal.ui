#!/usr/bin/env python3
"""Regenerates README-nuget-eng.md from README.md — the readme nuget.org shows for the package.

Differences to the repository readme:
- the language-switcher line is dropped (NuGet shows one page);
- every relative link and image source becomes an absolute URL to the fork repository on GitHub,
  because on nuget.org the relative paths point at the package page, not at the repository.

Usage: python3 tools/gen_nuget_readme.py [--check]
  --check  exits with code 1 if README-nuget-eng.md is not the generated output, or if a
           rewritten link/image target does not exist on the main branch (round-19 F19-I18N-02).
"""

from __future__ import annotations

import re
import sys
import time
import urllib.error
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
REPO = "https://github.com/BIMSoftwareDev/crystal.ui"
BRANCH = "main"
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


def find_missing_targets(generated: str) -> list[tuple[str, str]]:
    """Every rewritten blob/raw target must exist on main — the generated file ships on
    nuget.org, where a target that exists only on develop is a dead link (F19-I18N-02).
    A target present in the checked-out tree needs no probe: at release time the checkout
    IS main (tag parity), and on develop a not-yet-merged docs target (e.g. a fresh audit
    round) is exactly the file being reviewed, not a dead link (round-20)."""
    paths = sorted({p.split("#", 1)[0] for p in re.findall(
        r"https://github\.com/BIMSoftwareDev/crystal\.ui/(?:blob|raw)/main/([^)\s\"']+)", generated)})
    missing = []
    for path in paths:
        if (ROOT / path).is_file():
            continue
        url = "https://raw.githubusercontent.com/BIMSoftwareDev/crystal.ui/main/" + path
        error = _head_with_retries(url)
        if error is not None:
            missing.append((path, error))
    return missing


def _head_with_retries(url: str) -> str | None:
    """HEAD with backoff: raw.githubusercontent.com answers 503 ("Backend.max_conn
    reached") under a burst of fresh connections — a transient that must not fail
    the check, while a persistent failure still fails closed after the retries."""
    last = "no attempt made"
    for attempt in range(5):
        request = urllib.request.Request(url, method="HEAD")
        try:
            with urllib.request.urlopen(request, timeout=20) as response:
                return None if response.status == 200 else f"HTTP {response.status}"
        except urllib.error.HTTPError as error:
            last = f"HTTP Error {error.code}: {error.reason}"
            if error.code not in (429, 503) or attempt == 4:
                return last
        except Exception as error:  # URLError, timeout, reset — retry, then fail closed
            last = str(error)
            if attempt == 4:
                return last
        time.sleep(2 ** attempt)
    return last


def main() -> int:
    generated = generate(SOURCE.read_text(encoding="utf-8-sig"))
    if "--check" in sys.argv:
        current = TARGET.read_text(encoding="utf-8-sig") if TARGET.exists() else ""
        if current.replace("\r\n", "\n") != generated:
            print("README-nuget-eng.md is stale: run python3 tools/gen_nuget_readme.py")
            return 1
        missing = find_missing_targets(generated)
        if missing:
            print("README-nuget-eng.md links to targets that do not exist on main:")
            for path, error in missing:
                print(f"  {path}: {error}")
            return 1
        print("README-nuget-eng.md is up to date and every linked target exists on main")
        return 0
    TARGET.write_text(generated, encoding="utf-8")
    print("wrote %s (%d chars)" % (TARGET.name, len(generated)))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
