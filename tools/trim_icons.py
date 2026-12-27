#!/usr/bin/env python3
"""Trimming of Icons.json: the path data coordinates are rounded to 1 decimal digit.

Icons.json (the Lucide paths) weighs 7.2 MB and is embedded in the Crystal.UI assembly as an
EmbeddedResource; the first PackIcon parses it in full. Most of the
volume is 13-digit fractions like 367.0416666666667, which add nothing
visible to the eye: the viewBox of the paths is about 1024 units, so 0.05 units is
0.005% of the icon size.

The script rewrites the file as compact JSON (no whitespace) with coordinates
rounded to DECIMALS digits. Run:

    python tools/trim_icons.py           # rewrite Icons.json
    python tools/trim_icons.py --check   # verify that the file is trimmed already (CI)
    python tools/trim_icons.py --subset Search,Close --out Icons.subset.json   # only the named icons

The check in CI exists so that after updating the Lucide set you do not forget to run the
script again (the file size only tells you about it by accident).
"""
from __future__ import annotations

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ICONS = ROOT / "src" / "Crystal.UI" / "Themes" / "Resources" / "Icons.json"

DECIMALS = 1

# Numbers with a fractional part: int coordinates are left alone (they are short already).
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


def subset(names: list[str], output: Path) -> int:
    """Writes a trimmed Icons.json that contains only the named icons (for a size-sensitive build)."""
    icons: dict[str, str] = json.loads(ICONS.read_text(encoding="utf-8-sig"))
    unknown = [name for name in names if name not in icons]
    if unknown:
        print("Unknown icon names: " + ", ".join(unknown), file=sys.stderr)
        return 1
    chosen = {name: icons[name] for name in names}
    trimmed = {name: trim_path(path) if path else path for name, path in chosen.items()}
    output.write_text(json.dumps(trimmed, ensure_ascii=False, separators=(",", ":")), encoding="utf-8")
    print(f"Wrote {len(trimmed)} of {len(icons)} icons to {output} ({output.stat().st_size} bytes).")
    print(
        "Pack with the subset in a private build: dotnet pack src/Crystal.UI/Crystal.UI.csproj "
        "-p:CrystalUI_IconsJson=<path to that file>; keep the full set in the shared repository "
        "(the CI --check guard expects it)."
    )
    return 0


def main() -> int:
    if not ICONS.exists():
        print(f"Icons.json not found: {ICONS}", file=sys.stderr)
        return 1

    args = sys.argv[1:]
    if "--subset" in args:
        index = args.index("--subset")
        if index + 1 >= len(args):
            print("Usage: python tools/trim_icons.py --subset Name1,Name2 [--out FILE]", file=sys.stderr)
            return 2
        names = [name.strip() for name in args[index + 1].split(",") if name.strip()]
        out_index = args.index("--out") if "--out" in args else -1
        if out_index >= 0 and out_index + 1 >= len(args):
            print("Usage: python tools/trim_icons.py --subset Name1,Name2 [--out FILE]", file=sys.stderr)
            return 2
        output = Path(args[out_index + 1]) if out_index >= 0 else ROOT / "Icons.subset.json"
        return subset(names, output)

    expected = build()
    current = ICONS.read_text(encoding="utf-8-sig")

    if "--check" in sys.argv[1:]:
        if current != expected:
            print(
                "Icons.json is not trimmed: run `python tools/trim_icons.py` and commit the result.",
                file=sys.stderr,
            )
            return 1
        print(f"Icons.json is trimmed: {len(current.encode('utf-8'))} bytes.")
        return 0

    before = len(current.encode("utf-8"))
    ICONS.write_text(expected, encoding="utf-8")
    after = len(expected.encode("utf-8"))
    icons = json.loads(expected)
    print(f"Icons.json: {len(icons)} entries, {before} -> {after} bytes ({after / before:.1%}).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
