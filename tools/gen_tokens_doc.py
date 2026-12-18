#!/usr/bin/env python3
"""Генерирует docs/TOKENS.md — глоссарий дизайн-токенов Crystal.UI.

Источники (файлы темы — единственная правда):
  - Themes/Schemes/Light.xaml, Schemes/Dark.xaml — семантические кисти Crystal.Brush.*
    (группируются по комментариям-разделам, например <!-- Surfaces -->);
  - Themes/Palette/Palette.Light.xaml, Palette.Dark.xaml — шкалы Crystal.Palette.*
    (используются, чтобы показать итоговый цвет кисти в каждой теме);
  - Themes/Tokens/Metrics.xaml — размеры, отступы, типографика, движение;
  - Themes/Tokens/Shadows.xaml — тени Crystal.Shadow.*.

Запуск:
    python tools/gen_tokens_doc.py           # перегенерировать docs/TOKENS.md
    python tools/gen_tokens_doc.py --check   # проверить, что документ актуален (CI)
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
THEMES = ROOT / "src" / "Crystal.UI" / "Themes"
OUT = ROOT / "docs" / "TOKENS.md"

_SCHEME_FILE = {name: THEMES / "Schemes" / f"{name}.xaml" for name in ("Light", "Dark")}
_PALETTE_FILE = {name: THEMES / "Palette" / f"Palette.{name}.xaml" for name in ("Light", "Dark")}
_METRICS = THEMES / "Tokens" / "Metrics.xaml"
_SHADOWS = THEMES / "Tokens" / "Shadows.xaml"

_COMMENT = re.compile(r"<!--\s*(.*?)\s*-->")
_PALETTE_COLOR = re.compile(r'<Color\s+x:Key="([^"]+)">([^<]+)</Color>')
_BRUSH = re.compile(r'<SolidColorBrush\s+x:Key="([^"]+)"\s+Color="([^"]+)"([^/]*)/>')
_OPACITY = re.compile(r'Opacity="([^"]+)"')
_METRIC = re.compile(r'<(sys:\w+|Thickness|Duration|FontFamily|x:Static)\s+x:Key="([^"]+)"\s*(?:Member="([^"]+)")?\s*>?([^<]*)')
_SHADOW = re.compile(r'<DropShadowEffect\s+x:Key="([^"]+)"(.*?)/>', re.S)
_ATTR = re.compile(r'#?\b(\w+)="([^"]+)"')


def _escape_md(text: str) -> str:
    return text.replace("|", "\\|")


def parse_palette(path: Path) -> dict[str, str]:
    text = path.read_text(encoding="utf-8-sig")
    return {key: value.strip().upper() for key, value in _PALETTE_COLOR.findall(text)}


def parse_scheme(path: Path) -> list[tuple[str, str, str, str | None]]:
    """Список (раздел, ключ, цвет, прозрачность) в порядке файла."""
    rows: list[tuple[str, str, str, str | None]] = []
    section = "Прочее"
    for line in path.read_text(encoding="utf-8-sig").splitlines():
        comment = _COMMENT.search(line)
        if comment:
            section = comment.group(1).strip()
            continue
        brush = _BRUSH.search(line)
        if not brush:
            continue
        key, color, tail = brush.group(1), brush.group(2), brush.group(3)
        opacity_match = _OPACITY.search(tail)
        rows.append((section, key, color, opacity_match.group(1) if opacity_match else None))
    return rows


def resolve_color(value: str, palette: dict[str, str]) -> str:
    """{StaticResource Crystal.Palette.X.Y} -> #RRGGBB (или исходный литерал)."""
    match = re.fullmatch(r"\{StaticResource\s+([^}]+)\}", value.strip())
    if not match:
        return value.strip().upper()
    return palette.get(match.group(1).strip(), value.strip())


def format_brush_cell(color: str, opacity: str | None, palette: dict[str, str]) -> str:
    hex_value = resolve_color(color, palette)
    return f"{hex_value} ×{opacity}" if opacity else hex_value


def parse_metrics(path: Path) -> list[tuple[str, str, str]]:
    """(тип элемента, ключ, значение) из Metrics.xaml."""
    rows: list[tuple[str, str, str]] = []
    text = path.read_text(encoding="utf-8-sig")
    for match in _METRIC.finditer(text):
        tag, key, member, body = match.group(1), match.group(2), match.group(3), match.group(4)
        value = member.strip() if member else body.strip()
        value = value.split("pack://")[-1].split("#")[-1] if "pack://" in value else value
        rows.append((tag, key, value))
    return rows


def parse_shadows(path: Path) -> list[tuple[str, dict[str, str]]]:
    rows: list[tuple[str, dict[str, str]]] = []
    text = path.read_text(encoding="utf-8-sig")
    for match in _SHADOW.finditer(text):
        attrs = {name: value for name, value in _ATTR.findall(match.group(2))}
        rows.append((match.group(1), attrs))
    return rows


def build() -> str:
    palettes = {name: parse_palette(path) for name, path in _PALETTE_FILE.items()}
    schemes = {name: parse_scheme(path) for name, path in _SCHEME_FILE.items()}

    light_rows = schemes["Light"]
    dark_by_key = {key: (color, opacity) for _, key, color, opacity in schemes["Dark"]}

    lines: list[str] = [
        "# Глоссарий дизайн-токенов Crystal.UI",
        "",
        "Документ генерируется из файлов темы (`tools/gen_tokens_doc.py`); не редактируйте его вручную.",
        "",
        "Три слоя цвета:",
        "",
        "1. **Палитра** (`Crystal.Palette.*`) — сырые шкалы, одинаковые имена в Light и Dark.",
        "2. **Семантические кисти** (`Crystal.Brush.*`) — то, чем пользуются контролы и шаблоны.",
        "   Меняйте именно их (см. [COMPANY-THEME.md](COMPANY-THEME.md)).",
        "3. **Метрики и тени** (`Crystal.Radius.*`, `Crystal.Spacing.*`, `Crystal.FontSize.*`, `Crystal.Shadow.*`).",
        "",
        "Ключи в XAML берите через `{DynamicResource ...}`, чтобы тема и `BaseRadius` обновлялись на лету.",
        "",
        "## Состав токенов",
        "",
        "| Семейство | Кол-во ключей | Файл |",
        "| --- | ---: | --- |",
        f"| Кисти `Crystal.Brush.*` | {len(light_rows)} | `Themes/Schemes/Light.xaml`, `Dark.xaml` |",
        f"| Метрики (размеры, отступы, шрифты, движение) | {len(parse_metrics(_METRICS))} | `Themes/Tokens/Metrics.xaml` |",
        f"| Тени `Crystal.Shadow.*` | {len(parse_shadows(_SHADOWS))} | `Themes/Tokens/Shadows.xaml` |",
        f"| Палитра Light / Dark | {len(palettes['Light'])} / {len(palettes['Dark'])} | `Themes/Palette/Palette.Light.xaml`, `Palette.Dark.xaml` |",
        "",
        "## Семантические кисти (`Crystal.Brush.*`)",
        "",
        "В таблице имена без префикса `Crystal.Brush.`: ключ в XAML — `Crystal.Brush.<Имя>`. "
        "Значение — итоговый цвет палитры в теме; `×0.3` означает `Opacity=\"0.3\"` у кисти.",
        "",
    ]

    section: str | None = None
    for row_section, key, color, opacity in light_rows:
        if row_section != section:
            if section is not None:
                lines.append("")
            section = row_section
            lines.append(f"### {section}")
            lines.append("")
            lines.append("| Кисть | Light | Dark |")
            lines.append("| --- | --- | --- |")
        name = key.removeprefix("Crystal.Brush.")
        dark = dark_by_key.get(key)
        dark_cell = format_brush_cell(dark[0], dark[1], palettes["Dark"]) if dark else "—"
        light_cell = format_brush_cell(color, opacity, palettes["Light"])
        lines.append(f"| `{name}` | {light_cell} | {dark_cell} |")
    lines.append("")

    lines += [
        "## Метрики (`Themes/Tokens/Metrics.xaml`)",
        "",
        "| Ключ | Значение |",
        "| --- | --- |",
    ]
    for _, key, value in parse_metrics(_METRICS):
        lines.append(f"| `{key}` | {_escape_md(value)} |")
    lines.append("")

    lines += [
        "## Тени (`Themes/Tokens/Shadows.xaml`)",
        "",
        "| Ключ | BlurRadius | ShadowDepth | Opacity |",
        "| --- | ---: | ---: | ---: |",
    ]
    for key, attrs in parse_shadows(_SHADOWS):
        if "BlurRadius" not in attrs:
            continue
        lines.append(
            f"| `{key}` | {attrs.get('BlurRadius', '—')} | {attrs.get('ShadowDepth', '—')} | {attrs.get('Opacity', '—')} |"
        )
    lines += [
        "",
        "## Высота и тени по смыслу",
        "",
        "`Elevation` (`ElevationAssist.Elevation`) выбирает тень из шкалы `Crystal.Shadow.*`: "
        "`Sm` для карточек и всплывающих подсказок, `Md` для меню и поповеров, `Lg`/`Xl` для диалогов и шторок.",
        "Для контраста текст на `Primary`/`Destructive`/`Success`/`Warning` берёт парный `*.Foreground`, "
        "а текст-ошибка на поверхности — `Destructive.Text` (а не насыщенный `Destructive`).",
        "",
    ]
    return "\n".join(lines)


def main() -> int:
    expected = build()
    if "--check" in sys.argv[1:]:
        if not OUT.exists():
            print(f"docs/TOKENS.md отсутствует: запустите `python tools/gen_tokens_doc.py`.", file=sys.stderr)
            return 1
        current = OUT.read_text(encoding="utf-8").replace("\r\n", "\n")
        if current != expected:
            print(
                "docs/TOKENS.md устарел: запустите `python tools/gen_tokens_doc.py` и закоммитьте результат.",
                file=sys.stderr,
            )
            return 1
        print(f"docs/TOKENS.md актуален: {len(expected.splitlines())} строк.")
        return 0

    OUT.write_text(expected, encoding="utf-8")
    print(f"written {OUT} ({len(expected.splitlines())} lines)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
