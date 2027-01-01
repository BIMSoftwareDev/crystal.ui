"""Shared anchored parser for the PERF budget constants (round-27 F27-ARCH-07).

One anchored findall over the test sources: a budget constant is the
`const long|int <name> = <digits>;` declaration itself, never a bare
`name = N` usage. Fail-closed with a typed error; each caller formats it
its own way (the release gate appends a problem string, the recorder
asserts), but the parse lives in exactly one place.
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
