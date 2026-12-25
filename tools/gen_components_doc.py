#!/usr/bin/env python3
"""Generates docs/COMPONENTS.md from the demo views (DemoSection Title/Description).

Run:   python tools/gen_components_doc.py           — rewrite the document
       python tools/gen_components_doc.py --check   — exit 1 when the document is out of date (CI)
"""
from __future__ import annotations

import html
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
VIEWS = ROOT / "src" / "Crystal.UI.Demo" / "Views"
OUT = ROOT / "docs" / "COMPONENTS.md"

_SECTION_TAG = re.compile(r'<localcontrols:DemoSection(?:\s[^>]*)?>', re.S)
_TITLE = re.compile(r'\bTitle="([^"]*)"', re.S)
_DESCRIPTION = re.compile(r'\bDescription="([^"]*)"', re.S)


def _sections(text: str, view_name: str) -> list[tuple[str, str]]:
    # Tolerant tag parse (F14-DOCS-01): attributes may precede Title (e.g. Grid.Column)
    # and Title/Description order may vary. A DemoSection without both attributes fails
    # loudly here instead of silently vanishing from the index while --check stays green.
    out: list[tuple[str, str]] = []
    for match in _SECTION_TAG.finditer(text):
        tag = match.group(0)
        title = _TITLE.search(tag)
        description = _DESCRIPTION.search(tag)
        if title is None or description is None:
            raise SystemExit(
                f"{view_name}: a DemoSection without Title/Description would be silently "
                f"omitted from docs/COMPONENTS.md: {tag[:200]!r}"
            )
        out.append((title.group(1), description.group(1)))
    return out


def build() -> str:
    lines = [
        "# Crystal.UI Components",
        "",
        "The index is assembled from the demo application (`src/Crystal.UI.Demo/Views`) — every section",
        "of a demo view becomes a list item. Live examples and XAML snippets are in the demo itself.",
        "",
    ]
    total_sections = 0
    for view in sorted(VIEWS.glob("*.xaml")):
        text = view.read_text(encoding="utf-8-sig")
        sections = _sections(text, view.name)
        if not sections:
            continue
        name = view.stem.replace("View", "")
        lines.append(f"## {name}")
        lines.append("")
        for title, description in sections:
            total_sections += 1
            title = html.unescape(title).strip()
            description = html.unescape(description).strip().replace("\n", " ")
            lines.append(f"- **{title}** — {description}")
        lines.append("")

    return "\n".join(lines)


def main() -> int:
    expected = build()
    if "--check" in sys.argv[1:]:
        if not OUT.exists():
            print("docs/COMPONENTS.md is missing: run `python tools/gen_components_doc.py`.", file=sys.stderr)
            return 1
        current = OUT.read_text(encoding="utf-8").replace("\r\n", "\n")
        if current != expected:
            print(
                "docs/COMPONENTS.md is out of date: run `python tools/gen_components_doc.py` and commit the result.",
                file=sys.stderr,
            )
            return 1
        print(f"docs/COMPONENTS.md is up to date: {len(expected.splitlines())} lines.")
        return 0

    OUT.write_text(expected, encoding="utf-8")
    print(f"written {OUT} ({len(expected.splitlines())} lines)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
