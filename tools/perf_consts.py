"""Shared anchored parser for the PERF budget constants (round-27 F27-ARCH-07).

One anchored findall over the test sources: a budget constant is the
`const long|int <name> = <digits>;` declaration itself, never a bare
`name = N` usage. Fail-closed with a typed error; each caller formats it
its own way (the release gate appends a problem string, the recorder
asserts), but the parse lives in exactly one place. The anchored
property parsers (theme budget, window ceiling divisor), the tree-builder
shape, the window floor and the shared PERF sentence shapes live here too
(round-28 F28-PERF-03/F28-PERF-06/F28-PERF-09, F28-ARCH-05).
"""

import re


class PerfConstError(ValueError):
    """A budget constant declaration is missing or duplicated."""


def budget_const_values(src, name):
    """Every anchored declaration value for name, underscores stripped."""
    return re.findall(rf"\bconst\s+(?:long|int)\s+{re.escape(name)}\s*=\s*([\d_]+)\s*;", src)


def budget_const(src, name):
    found = budget_const_values(src, name)
    if len(found) != 1:
        raise PerfConstError(f"expected exactly one const declaration for {name}, found {len(found)}")
    return int(found[0].replace("_", ""))

# Shared PERF sentence shapes (round-28 F28-ARCH-05): the recording
# coverage+branch sentence and the test-count sentence have exactly one
# pattern, used by both the release gate and the recorder.
COVERAGE_RE = r"([\d.]+) % \(net10\.0-windows; branch coverage ([\d.]+) %\)"
COUNTS_RE = r"\((\d+) net10\.0-windows at (?:the )?[^,]+ recording, plus the plain-net10\.0 LogicTests suite of (\d+) cases"
WATCH_RE = r"durable state round-25 F25-PERF-01: (watch: raised(?: \(second consecutive raised recording - open a budget review\))?|watch: clear)"
RUN_RE = r"run `(\d{6,})`"
COMMIT_RE = r"commit `([0-9a-f]{7,40})`"


def watch_token(text):
    """The durable-state watch token iff it matches exactly once, else None
    (round-29 F29-PERF-01: the previous-recording read parses through the
    same exactly-one rule as the current segment)."""
    found = re.findall(WATCH_RE, text)
    return found[0] if len(found) == 1 else None


def rep_lists(text, label_pat):
    """The exactly-one PERF rep-list pair for label_pat (round-29 F29-ARCH-02:
    the one rep-list shape shared by the gate and the recorder):
    [[Light->Dark reps], [Dark->Light reps]] as floats, or None when the
    segment matches zero or several times."""
    found = re.findall(label_pat + r" Light->Dark \[([^\]]+)\] ms, Dark->Light \[([^\]]+)\] ms", text)
    if len(found) != 1:
        return None
    return [[float(v) for v in g.split(', ')] for g in found[0]]


def _exactly_one(values, name):
    if len(values) != 1:
        raise PerfConstError(f"expected exactly one match for {name}, found {len(values)}")
    return values[0]


def property_budget_const(src, name):
    """Exactly-one anchored `name => N;` computed-property value (round-28 F28-PERF-03)."""
    return int(_exactly_one(
        re.findall(rf"\b{re.escape(name)}\s*=>\s*([\d_]+)\s*;", src), name).replace("_", ""))


def window_ceiling_divisor(src):
    """Exactly-one `WindowCeilingMs => ThemeBudgetMs / D;` divisor (round-28 F28-PERF-03)."""
    return int(_exactly_one(re.findall(
        r"WindowCeilingMs\s*=>\s*ThemeBudgetMs\s*/\s*(\d+)", src), "WindowCeilingMs divisor"))


def tree_shape(src):
    """(total nodes, realized nodes per root) from the tree builders (round-28 F28-PERF-09).

    Both builders loop roots r, children c, leaves l with the same bounds;
    one root realizes 1 + C * (1 + L) nodes and the forest totals
    R * (1 + C * (1 + L)). Fail-closed unless every builder shares one bound set.
    """
    roots = re.findall(r"for \(var r = 0; r < (\d+); r\+\+\)", src)
    children = re.findall(r"for \(var c = 0; c < (\d+); c\+\+\)", src)
    leaves = re.findall(r"for \(var l = 0; l < (\d+); l\+\+\)", src)
    if (not roots or len(set(roots)) != 1 or not children or len(set(children)) != 1
            or not leaves or len(set(leaves)) != 1):
        raise PerfConstError(f"tree builder bounds missing or divergent: roots={roots}, children={children}, leaves={leaves}")
    _r, _c, _l = int(roots[0]), int(children[0]), int(leaves[0])
    _per_root = 1 + _c * (1 + _l)
    return _r * _per_root, _per_root


def window_floor_ms(src):
    """Exactly-one window-budget floor from its Math.Max clamp (round-28 F28-PERF-09)."""
    return float(_exactly_one(re.findall(
        r"Math\.Max\(([\d.]+),\s*Math\.Min\(themeElapsed / WindowShareOfTheme, WindowCeilingMs / 2\.0\)\)",
        src), "window floor"))
