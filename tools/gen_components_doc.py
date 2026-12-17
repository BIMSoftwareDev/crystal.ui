#!/usr/bin/env python3
"""Генерирует docs/COMPONENTS.md из демо-вьюх (DemoSection Title/Description).

Запуск:  python tools/gen_components_doc.py
"""
from __future__ import annotations

import html
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
VIEWS = ROOT / "src" / "Crystal.UI.Demo" / "Views"
OUT = ROOT / "docs" / "COMPONENTS.md"

_SECTION = re.compile(
    r'<localcontrols:DemoSection\s+Title="([^"]*)"\s*\n?\s*Description="([^"]*)"',
    re.S,
)


def main() -> None:
    lines = [
        "# Компоненты Crystal.UI",
        "",
        "Индекс собран из демо-приложения (`src/Crystal.UI.Demo/Views`) — каждый раздел",
        "демо-вьюхи становится пунктом списка. Живые примеры и XAML-сниппеты — в самом демо.",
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

    OUT.write_text("\n".join(lines), encoding="utf-8")
    print(f"written {OUT} ({len(lines)} lines, {total_sections} sections)")


if __name__ == "__main__":
    main()
