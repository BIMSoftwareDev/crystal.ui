#!/usr/bin/env python3
"""Тримминг Icons.json: координаты path data округляются до 1 знака.

Icons.json (пути Lucide) весит 7.2 МБ и вшивается в сборку Crystal.UI как
EmbeddedResource; на первом PackIcon он парсится целиком. Большая часть
объёма — 13-значные дроби вида 367.0416666666667, которые не дают ничего
видимому глазу: viewBox путей — около 1024 единиц, 0.05 единицы — это
0.005% размера иконки.

Скрипт перезаписывает файл компактным JSON (без пробелов) с координатами,
округлёнными до DECIMALS знаков. Запуск:

    python tools/trim_icons.py           # перезаписать Icons.json
    python tools/trim_icons.py --check   # проверить, что файл уже триммирован (CI)

Проверка в CI нужна, чтобы после обновления Lucide-набора не забыть прогнать
скрипт снова (размер файла даёт об этом знать только случайно).
"""
from __future__ import annotations

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ICONS = ROOT / "src" / "Crystal.UI" / "Themes" / "Resources" / "Icons.json"

DECIMALS = 1

# Числа с дробной частью: int-координаты не трогаем (они и так короткие).
_NUMBER = re.compile(r"-?\d*\.\d+")


def _fmt(value: float) -> str:
    text = f"{value:.{DECIMALS}f}"
    if "." in text:
        text = text.rstrip("0").rstrip(".")
    if text in ("", "-0"):
        text = "0"
    return text


def _round_number(match: re.Match[str]) -> str:
    return _fmt(round(float(match.group()), DECIMALS))


def trim_path(data: str) -> str:
    return _NUMBER.sub(_round_number, data)


def build() -> str:
    raw = ICONS.read_text(encoding="utf-8-sig")
    icons: dict[str, str] = json.loads(raw)
    trimmed = {name: trim_path(path) if path else path for name, path in icons.items()}
    return json.dumps(trimmed, ensure_ascii=False, separators=(",", ":"))


def main() -> int:
    if not ICONS.exists():
        print(f"Icons.json не найден: {ICONS}", file=sys.stderr)
        return 1

    expected = build()
    current = ICONS.read_text(encoding="utf-8-sig")

    if "--check" in sys.argv[1:]:
        if current != expected:
            print(
                "Icons.json не триммирован: запустите `python tools/trim_icons.py` и закоммитьте результат.",
                file=sys.stderr,
            )
            return 1
        print(f"Icons.json триммирован: {len(current.encode('utf-8'))} байт.")
        return 0

    before = len(current.encode("utf-8"))
    ICONS.write_text(expected, encoding="utf-8")
    after = len(expected.encode("utf-8"))
    icons = json.loads(expected)
    print(f"Icons.json: {len(icons)} записей, {before} -> {after} байт ({after / before:.1%}).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
