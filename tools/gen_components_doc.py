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

_SECTION = re.compile(
    r'<localcontrols:DemoSection\s+Title="([^"]*)"\s*\n?\s*Description="([^"]*)"',
    re.S,
)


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
        sections = _SECTION.findall(text)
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
