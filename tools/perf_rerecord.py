#!/usr/bin/env python3
"""Re-record docs/PERF.md from CI test artifacts (round-20 F20-PERF-05).

Replaces the ephemeral /tmp scripts used through round 20: every literal that
used to be hard-coded per re-record (previous run id, previous coverage triple,
previous test counts, budgets, slice labels) is now read from docs/PERF.md
itself or from the StartupPerformanceTests constants, the same way
bump_version.py reads them. The only inputs are the run whose artifacts were
downloaded and the directory holding them:

    python tools/perf_rerecord.py --run 52334535977 --artifacts /tmp/perf-<tag> \
        --label "the slice 20-G harvest CI run"

--artifacts must contain test-results-net10 (the per-leg artifact directory
as downloaded from the run; values come from the
startup-perf-*.md summary files). The recorded commit is `git rev-parse HEAD`
in this checkout, so run the recorder on the commit the run was made from
(the slice commit, before the PERF commit itself). Every parse fails closed:
a missing or ambiguous anchor aborts before anything is written.
"""

import argparse
import pathlib
import os
import re
import json
import subprocess
import xml.etree.ElementTree as ET
from typing import NamedTuple
import sys
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import perf_consts

ROOT = pathlib.Path(__file__).resolve().parent.parent
X = chr(215)  # multiplication sign used by the PERF.md headroom cells
NS = '{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}'
LEGS = ['net10']
SUFFIX = {'icons': 'icons', 'theme': 'theme', 'window': 'window', 'cards': 'cards',
          'switch': 'theme-switch', 'geometry': 'first-geometry', 'show': 'show-window',
          'treeview': 'treeview-pending', 'fset': 'full-icon-set',
          'isearch': 'icon-search', 'cascade': 'treeview-cascade', 'fresh': 'fresh-process'}
# The report-only first-ever/cache-hit segment as written in PERF.md: values are
# comma-joined inside one semicolon segment (round-21 F21-PERF-01; the previous
# [^;]+; cache-hit shape never matched, so re-records compounded stale segments).
SEG_RE = r'(?:; first-ever HighContrast builds recorded [^;]+ \(report only\)(?:; first window in a fresh process \(report only\): [^;]+)?)?'

def _f1(v):
    return f"{v:.1f}"


def _f1a(v):
    return f"{v:.2f}" if v < 1 else f"{v:.1f}"


def _f1ms(v):
    # Sub-millisecond timings print at 2 dp (round-23 F23-PERF-05), like sub-1 MB allocations.
    return f"{v:.2f}" if v < 1 else f"{v:.1f}"


def _hr(v):
    return f"{v:.1f}" + X


def _col(data, key):
    return [data[l][key] for l in LEGS]




def grab(text, pattern):
    m = re.search(pattern, text)
    assert m, pattern[:60]
    return m.groups()


def budget_const(src, name):
    try:
        return perf_consts.budget_const(src, name)
    except perf_consts.PerfConstError as exc:
        raise AssertionError(str(exc)) from exc


def scenario_text(artifacts, leg, key):
    d = artifacts / f'test-results-{leg}'
    suffix = SUFFIX[key]
    longer = [s for s in SUFFIX.values() if s != suffix and s.endswith(suffix)]
    matches = [f for f in d.glob('startup-perf-*.md')
               if f.name.endswith(f'-{suffix}.md')
               and not any(f.name.endswith(f'-{s}.md') for s in longer)]
    assert len(matches) == 1, (leg, key, matches)
    return matches[0].read_text(encoding='utf-8-sig')


def collect(artifacts):
    data = {}
    for leg in LEGS:
        d = {}
        icons_text = scenario_text(artifacts, leg, 'icons')
        d['icons'], d['icons_alloc'] = [float(x) for x in grab(
            icons_text, r'parsed in ([\d.]+) ms.*allocated ([\d.]+) MB')]
        th = scenario_text(artifacts, leg, 'theme')
        d['theme'] = [float(x) for x in grab(
            th, r'Light created in ([\d.]+) ms, Dark ([\d.]+) ms, HighContrast ([\d.]+) ms')]
        d['theme_alloc'] = [float(x) for x in grab(
            th, r'Light allocated ([\d.]+) MB.*Dark allocated ([\d.]+) MB')]
        d['hc_alloc'] = float(grab(th, r'HighContrast allocated ([\d.]+) MB')[0])
        d['hc_first'], d['cache_hit'] = [float(x) for x in grab(
            th, r'first HighContrast build ([\d.]+) ms \(report only\), cache-hit Light build ([\d.]+) ms')]
        d['window'] = float(grab(scenario_text(artifacts, leg, 'window'),
                                 r'([\d.]+) ms per window')[0])
        ct = scenario_text(artifacts, leg, 'cards')
        d['ccreate'], d['cresize'] = [float(x) for x in grab(
            ct, r'created\+rendered in ([\d.]+) ms, resized\+re-rendered in ([\d.]+) ms')]
        d['cards_alloc'] = float(grab(ct, r'allocated ([\d.]+) MB')[0])
        d['cards144'] = float(grab(ct, r'144-DPI resize rep ([\d.]+) ms')[0])
        sw = scenario_text(artifacts, leg, 'switch')
        d['switch'] = [float(x) for x in grab(
            sw, r'Light->Dark ([\d.]+) ms, Dark->Light ([\d.]+) ms')]
        d['switch_alloc'] = max(float(x) for x in grab(
            sw, r'allocated ([\d.]+) MB \(budget \d+ MB(?:, min of 3, spread [\d.]+ MB)?\), reversed allocated ([\d.]+) MB'))
        d['switch_worst'] = [float(x) for x in grab(
            sw, r'pumped max-of-reps Light->Dark ([\d.]+) ms, Dark->Light ([\d.]+) ms')]
        d['cold_switch'] = float(grab(
            sw, r'first-ever switch over the populated window ([\d.]+) ms')[0])
        d['settheme'] = [float(x) for x in grab(sw, r'SetTheme-only ([\d.]+)/([\d.]+) ms')]
        def _reps(label):
            _r = perf_consts.rep_lists(sw, label)
            assert _r is not None, label
            # Round-24 F24-PERF-04: rep counts are asserted here, not carried by labels.
            assert all(len(_d) == 5 for _d in _r), (label, _r)
            return _r
        d['set_reps'] = _reps(r'SetTheme reps')
        d['pumped_reps'] = _reps(r'pumped reps')
        d['large_switch'] = float(grab(sw, r'large-shape switch \(SetTheme-only, min of 3, report only\): ([\d.]+) ms')[0])
        d['geo'] = float(grab(scenario_text(artifacts, leg, 'geometry'),
                              r'18 sampled kinds in ([\d.]+) ms')[0])
        d['show'] = float(grab(scenario_text(artifacts, leg, 'show'), r'best ([\d.]+) ms')[0])
        d['large_show'] = float(grab(scenario_text(artifacts, leg, 'show'), r'large-shape show \(show\+layout\+render, min of 3, report only\): ([\d.]+) ms')[0])
        d['tree'] = float(grab(scenario_text(artifacts, leg, 'treeview'), r'best ([\d.]+) ms')[0])
        d['fset'] = float(grab(scenario_text(artifacts, leg, 'fset'), r'kinds in ([\d.]+) ms')[0])
        _isearch_text = scenario_text(artifacts, leg, 'isearch')
        d['isearch'] = float(grab(_isearch_text, r'hits in ([\d.]+) ms')[0])
        d['warm_search'] = [float(x) for x in grab(_isearch_text, r'warm search \(report only\): (\d+) hits in ([\d.]+) ms')]
        d['cascade'] = float(grab(scenario_text(artifacts, leg, 'cascade'), r'best ([\d.]+) ms')[0])
        d['fresh'] = [float(x) for x in grab(
            scenario_text(artifacts, leg, 'fresh'), r'icons ([\d.]+) ms, theme ([\d.]+) ms, show ([\d.]+) ms, total ([\d.]+) ms')]
        d['fresh_ranges'] = [float(x) for x in grab(
            scenario_text(artifacts, leg, 'fresh'), r'ranges over 3 cold spawns: icons ([\d.]+) ms, theme ([\d.]+) ms, show ([\d.]+) ms, total ([\d.]+) ms')]
        _spreads = [float(x) for _t in (icons_text, th, ct, sw) for x in re.findall(r'spread ([\d.]+) MB', _t)]
        d['spread_max'] = max(_spreads) if _spreads else None
        data[leg] = d
    return data


def _rewrite_switch_segment(t, data, label, date_str, set_budget, pumped_watch, watch_state):
    """Worst-of-reps / reps segment rewrite (round-28 F28-ARCH-04 extraction)."""
    # Worst-of-reps + first-ever switch beside the switch minima (F20-PERF-08/F20-PERF-07).
    _sr = data['net10']['set_reps']
    _pr = data['net10']['pumped_reps']
    # Round-25 F25-PERF-04: rep counts are asserted at transcription too, not only in collect.
    assert all(len(_d) == 5 for _d in _sr + _pr), (_sr, _pr)
    worst_seg = (f"worst-of-reps recorded at {label} ({date_str}): "
                 f"Light->Dark {_f1ms(data['net10']['switch_worst'][0])} ms, "
                 f"Dark->Light {_f1ms(data['net10']['switch_worst'][1])} ms "
                 f"(2x-budget tripwire asserted since round-20 F20-PERF-08); "
                 f"first-ever switch {_f1ms(data['net10']['cold_switch'])} ms (report only); "
                 f"SetTheme-only minima vs the {set_budget} ms sub-budget: "
                 f"Light->Dark {_f1ms(data['net10']['settheme'][0])} ms, "
                 f"Dark->Light {_f1ms(data['net10']['settheme'][1])} ms "
                 f"(round-21 F21-PERF-05); large-shape (200 controls, report only): "
                 f"switch (SetTheme-only, min of 3) {_f1ms(data['net10']['large_switch'])} ms, "
                 f"show (show+layout+render, min of 3) {_f1ms(data['net10']['large_show'])} ms "
                 f"(round-22 F22-PERF-07; scopes labeled round-23 F23-PERF-06); "
                 f"SetTheme reps recorded at {label} ({date_str}): "
                 f"Light->Dark [{', '.join(_f1ms(v) for v in _sr[0])}] ms, "
                 f"Dark->Light [{', '.join(_f1ms(v) for v in _sr[1])}] ms; "
                 f"pumped reps recorded at {label} ({date_str}): "
                 f"Light->Dark [{', '.join(_f1ms(v) for v in _pr[0])}] ms, "
                 f"Dark->Light [{', '.join(_f1ms(v) for v in _pr[1])}] ms (round-23 F23-PERF-01; watch round-24 F24-PERF-01 durable state round-25 F25-PERF-01: {watch_state}; raised when 2+ of 5 SetTheme reps in a direction reach the {set_budget} ms sub-budget or a pumped minimum exceeds {pumped_watch} ms, and two consecutive raised recordings open a budget review)")
    # Wholesale segment replace anchored on the sanctioned-response tail, so segment
    # extensions (reps transcription, scope labels) cannot strand a stale suffix.
    pat = (r'recorded beside the minima in the summary'
           r'(?:; worst-of-reps recorded at .*?)?'
           r'\)(, the sanctioned response)')
    t, n = re.subn(pat, lambda mm: f'recorded beside the minima in the summary; {worst_seg})' + mm.group(1), t, count=1, flags=re.S)
    assert n == 1, 'switch worst segment'

    return t


def _rewrite_144_segment(t, data, label):
    """144-DPI resize rep segment rewrite (round-28 F28-ARCH-04 extraction)."""
    # 144-DPI Cards rep beside the resize budget (F20-PERF-07).
    seg144 = (f"One 144-DPI resize rep is reported in the summary but not asserted (round-20 F20-PERF-07; "
              f"at {label} recording it took {_f1ms(data['net10']['cards144'])} ms (net10.0-windows)).")
    pat144 = (r'One 144-DPI resize rep is reported in the summary but not asserted \(round-20 F20-PERF-07'
              r'(?:; at the [^;]+ recording it took [\d./]+ ms(?: per leg \(net8/net10/net48\)| \(net10\.0-windows\)))?\)\.')
    t, n = re.subn(pat144, lambda mm: seg144, t, count=1)
    assert n == 1, 'cards 144 segment'
    assert t.count("One 144-DPI resize rep") == 1, t.count("One 144-DPI resize rep")

    return t


def _rewrite_spread_segment(t, data, label):
    """Allocation-probe spreads segment rewrite (round-28 F28-ARCH-04 extraction)."""
    # Allocation spreads (round-21 F21-PERF-05): largest min-of-3 spread per leg.
    spread_seg = (f" Allocation probe spreads at {label} recording (largest min-of-3 spread across the six probed scenarios): "
                  f"net10 {_f1a(data['net10']['spread_max'])} MB (report only, round-21 F21-PERF-05).")
    pat_spread = r' Allocation probe spreads at the .*?round-21 F21-PERF-05\)\.'
    t, n = re.subn(pat_spread, lambda mm: spread_seg, t, count=1)
    assert n == 1, 'alloc spread segment'

    return t


def _rewrite_warm_segment(t, data, label):
    """Warm PackIcon.Search segment rewrite (round-28 F28-ARCH-04 extraction)."""
    # Warm PackIcon.Search (round-21 F21-PERF-07): report-only min-of-3 beside the cold-search bullet.
    _warm_hits = data['net10']['warm_search'][0]
    warm_seg = (f" Warm `PackIcon.Search` min-of-3 for the same query at {label} recording ({int(_warm_hits)} hits): "
                f"{_f1ms(data['net10']['warm_search'][1])} ms (net10.0-windows, report only, round-21 F21-PERF-07).")
    pat_warm = r' Warm `PackIcon\.Search` min-of-3 .*?round-21 F21-PERF-07\)\.'
    t, n = re.subn(pat_warm, lambda mm: warm_seg, t, count=1)
    assert n == 1, 'warm search segment'
    return t


def _rewrite_recording_segment(t, data, label_arg, date_arg, full, run_id):
    """The recording-line segment rewrite (round-29 F29-ARCH-04 extraction
    beside its four segment siblings): previous label/date read from PERF.md
    itself; returns (text, label, date_str)."""
    m = re.search(r'run `(\d+)` \(commit `[^`]+`, (.+?), (\d{4}-\d{2}-\d{2}); Dark theme builds recorded '
                  r'[\d.]+ ms and HighContrast [\d.]+ ms on net10\.0-windows '
                  r'against the same per-variant budget'
                  + SEG_RE, t)
    assert m, 'recording line'
    label = label_arg or m.group(2)
    label = re.sub(r'\s+recording$', '', label)
    if label and not label.startswith('the '):
        label = 'the ' + label
    date_str = date_arg or m.group(3)
    seg = (f"Dark theme builds recorded {_f1(data['net10']['theme'][1])} ms "
           f"and HighContrast {_f1(data['net10']['theme'][2])} ms "
           f"on net10.0-windows against the same per-variant budget; "
           f"first-ever HighContrast builds recorded {_f1(data['net10']['hc_first'])} ms, "
           f"cache-hit Light builds {_f1(data['net10']['cache_hit'])} ms (report only); "
           f"first window in a fresh process (report only): icons {_f1ms(data['net10']['fresh'][0])} ms, "
           f"theme {_f1ms(data['net10']['fresh'][1])} ms, show {_f1ms(data['net10']['fresh'][2])} ms, "
           f"total {_f1ms(data['net10']['fresh'][3])} ms (3-spawn ranges: icons {_f1ms(data['net10']['fresh_ranges'][0])} ms, theme {_f1ms(data['net10']['fresh_ranges'][1])} ms, show {_f1ms(data['net10']['fresh_ranges'][2])} ms, total {_f1ms(data['net10']['fresh_ranges'][3])} ms, round-24 F24-QA-07/F24-PERF-02 medians of 3 cold spawns, round-23 F23-PERF-02)")
    t, n = re.subn(r'run `\d+` \(commit `[^`]+`, .+?, \d{4}-\d{2}-\d{2}; Dark theme builds recorded '
                   r'[\d.]+ ms and HighContrast [\d.]+ ms on net10\.0-windows '
                   r'against the same per-variant budget'
                   + SEG_RE,
                   f'run `{run_id}` (commit `{full}`, {label}, {date_str}; {seg}', t, count=1)
    assert n == 1, 'recording line rewrite'
    assert t.count('first-ever HighContrast') == 1, t.count('first-ever HighContrast')
    assert t.count('first window in a fresh process') == 1, t.count('first window in a fresh process')
    return t, label, date_str


def apply_segments(t, data, label_arg, date_arg, full, run_id, set_budget, pumped_watch, watch_state='watch: clear'):
    """Rewrite the recording-line and report-only segments in PERF.md text (round-22 F22-PERF-01; round-29 F29-ARCH-04: pumped_watch is required - the caller passes the derived threshold, never the old hard-coded default)."""
    t, label, date_str = _rewrite_recording_segment(t, data, label_arg, date_arg, full, run_id)
    t = _rewrite_switch_segment(t, data, label, date_str, set_budget, pumped_watch, watch_state)
    t = _rewrite_144_segment(t, data, label)
    t = _rewrite_spread_segment(t, data, label)
    t = _rewrite_warm_segment(t, data, label)
    assert t.count("Allocation probe spreads at") == 1, t.count("Allocation probe spreads at")
    assert t.count("Warm `PackIcon.Search` min-of-3") == 1, t.count("Warm `PackIcon.Search` min-of-3")
    assert t.count("SetTheme reps recorded at") == 1, t.count("SetTheme reps recorded at")
    assert t.count("pumped reps recorded at") == 1, t.count("pumped reps recorded at")
    return t, label, date_str

def _headroom_map(data, tests_src, theme_budgets, ceilings):
    """Headroom map from the collected timings (round-28 F28-ARCH-04 extraction)."""
    theme = [data[l]['theme'][0] for l in LEGS]
    window = _col(data, 'window')
    H = {
        'icons': _hr(budget_const(tests_src, 'IconBudgetMs') / max(_col(data, 'icons'))),
        'theme': _hr(min(b / t for b, t in zip(theme_budgets, theme))),
        'window': _hr(min(min(theme[i] / 2, ceilings[i] / 2) / window[i] for i in range(len(theme)))),
        'ccreate': _hr(budget_const(tests_src, 'CardCreationBudgetMs') / max(_col(data, 'ccreate'))),
        'cresize': _hr(budget_const(tests_src, 'CardResizeBudgetMs') / max(_col(data, 'cresize'))),
        'switch': _hr(budget_const(tests_src, 'ThemeSwitchBudgetMs') / max(sum((data[l]['switch'] for l in LEGS), []))),
        'geo': _hr(budget_const(tests_src, 'FirstGeometryBudgetMs') / max(_col(data, 'geo'))),
        'show': _hr(budget_const(tests_src, 'ShowWindowBudgetMs') / max(_col(data, 'show'))),
        'tree': _hr(budget_const(tests_src, 'TreeViewCharterMs') / max(_col(data, 'tree'))),
        'fset': _hr(budget_const(tests_src, 'FullIconSetBudgetMs') / max(_col(data, 'fset'))),
        'isearch': _hr(budget_const(tests_src, 'IconSearchFirstCallBudgetMs') / max(_col(data, 'isearch'))),
        'cascade': _hr(budget_const(tests_src, 'TreeViewCascadeBudgetMs') / max(_col(data, 'cascade'))),
        'a_icons': _hr(budget_const(tests_src, 'IconAllocBudgetMb') / data['net10']['icons_alloc']),
        'a_themeL': _hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / data['net10']['theme_alloc'][0]),
        'a_themeD': _hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / data['net10']['theme_alloc'][1]),
        'a_themeHC': _hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / data['net10']['hc_alloc']),
        'a_cards': _hr(budget_const(tests_src, 'CardsAllocBudgetMb') / data['net10']['cards_alloc']),
        'a_switch': _hr(budget_const(tests_src, 'ThemeSwitchAllocBudgetMb') / data['net10']['switch_alloc']),
    }
    return H


def _watch_state_and_warnings(data, tests_src, _set_budget):
    """Watch warnings + durable watch state (round-28 F28-ARCH-04 extraction)."""
    warnings = []
    _set_over = [sum(1 for _v in _dir if _v >= _set_budget) for _dir in data['net10']['set_reps']]
    _pumped_watch = int(0.9 * budget_const(tests_src, 'ThemeSwitchBudgetMs'))
    _watch_raised = any(_c >= 2 for _c in _set_over) or max(data['net10']['switch']) > _pumped_watch
    if any(_c >= 2 for _c in _set_over):
        warnings.append(f'WARNING (round-24 F24-PERF-01 watch): SetTheme reps over the {_set_budget} ms sub-budget per direction: {_set_over}')
    if max(data['net10']['switch']) > _pumped_watch:
        warnings.append(f"WARNING (round-24 F24-PERF-01 watch): pumped minimum {max(data['net10']['switch'])} ms exceeds {_pumped_watch} ms (budget {budget_const(tests_src, 'ThemeSwitchBudgetMs')} ms)")
    # Round-26 F26-PERF-02: previous state parses from the durable-state
    # segment anchor in PERF.md itself, so the consecutive-raised state and
    # its warning are computed here with the other watch warnings instead
    # of printing inside the render tail (round-27 F27-ARCH-04).
    _perf_text = (ROOT / 'docs' / 'PERF.md').read_text(encoding='utf-8-sig')
    _pw_all = re.findall(r"durable state round-25 F25-PERF-01: (watch: raised|watch: clear)", _perf_text)
    assert len(_pw_all) == 1, ('prev watch state', len(_pw_all))
    _prev_watch_raised = _pw_all[0] == 'watch: raised'
    _watch_state = ('watch: raised (second consecutive raised recording - open a budget review)'
                    if (_watch_raised and _prev_watch_raised)
                    else ('watch: raised' if _watch_raised else 'watch: clear'))
    if _watch_raised and _prev_watch_raised:
        warnings.append('WARNING (round-25 F25-PERF-01 watch): two consecutive raised recordings - open a budget review (docs/PERF.md records the state)')
    return warnings, _pumped_watch, _watch_raised, _watch_state


class ValidationResult(NamedTuple):
    """Typed validation outcome (round-29 F29-ARCH-04): replaces the positional
    six-tuple so a reorder breaks by field name, not by silent swap."""
    headrooms: dict
    set_budget: int
    pumped_watch: float
    watch_raised: bool
    warnings: list
    watch_state: str


def _validate_measurements(data, tests_src):
    """Budget/offender validation + watch state (round-26 F26-ARCH-05
    extraction from main; round-27 F27-ARCH-04: the consecutive-raised
    watch state and its warning live here too): returns a ValidationResult;
    main prints warnings and headrooms in the original order."""
    try:
        theme_budgets = [perf_consts.property_budget_const(tests_src, 'ThemeBudgetMs')]
        ceilings = [b // perf_consts.window_ceiling_divisor(tests_src) for b in theme_budgets]
    except perf_consts.PerfConstError as exc:
        raise AssertionError(str(exc)) from exc


    for _k in ('icons_alloc', 'cards_alloc', 'switch_alloc'):
        assert data['net10'][_k] > 0, _k
    assert data['net10']['theme_alloc'][0] > 0
    assert data['net10']['theme_alloc'][1] > 0
    assert data['net10']['hc_alloc'] > 0

    H = _headroom_map(data, tests_src, theme_budgets, ceilings)
    _offenders = [k for k, v in H.items() if float(v.replace(X, '')) < 1.0]
    _set_budget = budget_const(tests_src, 'ThemeSwitchSetThemeBudgetMs')
    for _l in LEGS:
        for _v in data[_l]['settheme']:
            if _v >= _set_budget:
                _offenders.append(f'settheme-{_l}')
    if data['net10']['hc_alloc'] >= budget_const(tests_src, 'ThemeAllocBudgetMb'):
        _offenders.append('hc_alloc')
    if data['net10']['theme'][1] >= theme_budgets[0]:
        _offenders.append('theme-dark')
    if data['net10']['theme'][2] >= theme_budgets[0]:
        _offenders.append('theme-hc')
    if any(_v >= 2 * budget_const(tests_src, 'ThemeSwitchBudgetMs') for _v in data['net10']['switch_worst']):
        _offenders.append('switch_worst')
    # Round-25 F25-PERF-05 sanity backstop: the probe fact's own Fresh*BudgetMs
    # constants (tightened in F25-QA-06), replacing the detached 30 s/60 s literals;
    # ranges are sanity-checked against the same budgets (range <= budget).
    _fresh_src = (ROOT / 'tests' / 'Crystal.UI.Tests' / 'FreshProcessProbeTests.cs').read_text(encoding='utf-8-sig')
    _fresh_budgets = [budget_const(_fresh_src, _n) for _n in
                      ('FreshIconsBudgetMs', 'FreshThemeBudgetMs', 'FreshShowBudgetMs', 'FreshTotalBudgetMs')]
    if any(data['net10']['fresh'][_i] >= _fresh_budgets[_i] for _i in range(4)):
        _offenders.append('fresh_sanity')
    if any(data['net10']['fresh_ranges'][_i] > _fresh_budgets[_i] for _i in range(4)):
        _offenders.append('fresh_range_sanity')
    assert not _offenders, f'over-budget values in run artifacts (round-21 F21-PERF-04): {_offenders}'
    # Round-24 F24-PERF-01 watch (warning, not an offender): tail pressure the
    # minima-based budgets cannot see. Round-25 F25-PERF-01: the state is recorded
    # in the PERF.md segment itself (watch: clear/raised) so the consecutive row
    # survives segment replacement; two consecutive raised recordings open a
    # budget-review slice; budgets are never raised for slow pools. The pumped
    # threshold derives from the switch budget (0.9x = 135 ms at 150 ms).
    warnings, _pumped_watch, _watch_raised, _watch_state = _watch_state_and_warnings(data, tests_src, _set_budget)
    assert data['net10']['spread_max'] is not None, 'alloc spreads unparsed'
    
    return ValidationResult(H, _set_budget, _pumped_watch, _watch_raised, warnings, _watch_state)


def _collect_coverage(artifacts):
    """Line + branch coverage transcription inputs (round-26 F26-ARCH-05
    extraction from main): returns (cov, branch_cov); prints both lists."""
    cov = []
    branch_cov = []
    for leg in LEGS:
        _cov_files = sorted((artifacts / f'test-results-{leg}').glob(f'coverage-{leg}*.xml'))
        assert _cov_files, leg
        _rates = [float(ET.parse(_f).getroot().get('line-rate')) * 100 for _f in _cov_files]
        assert max(_rates) - min(_rates) <= 0.1, (leg, _rates)
        cov.append(min(_rates))
        # Round-26 F26-QA-05: the branch-rate recording rides beside the line rate.
        _brates = [float(ET.parse(_f).getroot().get('branch-rate')) * 100 for _f in _cov_files]
        assert max(_brates) - min(_brates) <= 0.1, (leg, _brates)
        branch_cov.append(min(_brates))
    return cov, branch_cov


def _find_line(lines, substr):
    idx = [i for i, l in enumerate(lines) if substr in l]
    assert len(idx) == 1, (substr, idx)
    return idx[0]


def _sub_in_line(lines, substr, pattern, repl):
    i = _find_line(lines, substr)
    l2, n = re.subn(pattern, repl, lines[i], count=1)
    assert n == 1, (substr, pattern, lines[i][:120])
    lines[i] = l2


def _render_rows(lines, data, H, tests_src):
    """Ms table rows + round-19 scenario rows (round-27 F27-ARCH-04 split
    of _render_perf): mutates the PERF.md lines in place."""
    theme = [data[l]['theme'][0] for l in LEGS]
    window = _col(data, 'window')

    TRIPLE = r'\d+\.\d+ ms'
    PAIR = r'\d+\.\d+ ms / \d+\.\d+ ms'
    HRX = r'\d+\.\d+' + X

    def triple(label, vals, hrkey):
        _sub_in_line(lines, label, TRIPLE, ' | '.join(f'{_f1a(v)} ms' for v in vals))
        _sub_in_line(lines, label, HRX, H[hrkey])

    triple('`Icons.json` parsed', _col(data, 'icons'), 'icons')
    triple('`CrystalTheme` + control styles built', theme, 'theme')
    _sub_in_line(lines, 'A `CrystalWindow` created and templated', TRIPLE,
                ' | '.join(f'{_f1(v)} ms' for v in window))
    _sub_in_line(lines, 'A `CrystalWindow` created and templated', HRX, H['window'])
    triple('default (Medium) elevation: constructed + first rendered', _col(data, 'ccreate'), 'ccreate')
    triple('`Card`s resized', _col(data, 'cresize'), 'cresize')
    _sub_in_line(lines, 'Theme switch Light', PAIR,
                f"{_f1a(data['net10']['switch'][0])} ms / {_f1a(data['net10']['switch'][1])} ms")
    _sub_in_line(lines, 'Theme switch Light', HRX, H['switch'])
    triple('| Cache-cleared `PackIcon` geometry re-parse', _col(data, 'geo'), 'geo')
    triple('`CrystalWindow` Show + render tick + close', _col(data, 'show'), 'show')
    triple('TreeView absent pending selection settle', _col(data, 'tree'), 'tree')

    # Round-19 scenarios (F20-PERF-03): update the rows when present, insert
    # them after the TreeView settle row when a PERF.md predates the rows.
    _tree_total, _tree_realized = perf_consts.tree_shape(tests_src)
    NEW_ROWS = [
        ('Full icon set materialized', 'fset', 'FullIconSetBudgetMs',
         'Full icon set materialized (every kind parsed, transformed and frozen once)'),
        ('PackIcon.Search` first call', 'isearch', 'IconSearchFirstCallBudgetMs',
         '`PackIcon.Search` first call (cold reflection index build)'),
        ('TreeView checkbox cascade on realized tree', 'cascade', 'TreeViewCascadeBudgetMs',
         f'TreeView checkbox cascade on realized tree ({_tree_total}-node tree; one root, {_tree_realized} realized nodes, per rep)'),
    ]
    text_now = chr(10).join(lines)
    missing = [(label, key, hc, rowlabel) for label, key, hc, rowlabel in NEW_ROWS if label not in text_now]
    for label, key, hc, rowlabel in NEW_ROWS:
        if label in text_now:
            triple(label, _col(data, key), key)
    if missing:
        i = _find_line(lines, 'TreeView absent pending selection settle')
        fresh = []
        for label, key, hc, rowlabel in missing:
            vs = _col(data, key)
            fresh.append(f"| {rowlabel} | {_f1a(vs[0])} ms "
                         f"| {budget_const(tests_src, hc)} ms | {H[key]} |")
        lines[i + 1:i + 1] = fresh



def _render_allocs(lines, data, H, tests_src):
    """Allocation table rows (round-27 F27-ARCH-04 split of _render_perf):
    mutates the PERF.md lines in place."""
    HRX = r'\d+\.\d+' + X

    MBPAIR = r'\d+\.\d+ MB'

    def allocs(label, v1, hrkey):
        _sub_in_line(lines, label, MBPAIR, f'{_f1a(v1)} MB')
        _sub_in_line(lines, label, HRX, H[hrkey])

    allocs('| Icons parse |', data['net10']['icons_alloc'], 'a_icons')
    allocs('| Theme build (cache cleared) |', data['net10']['theme_alloc'][0], 'a_themeL')
    allocs('| Theme build Dark', data['net10']['theme_alloc'][1], 'a_themeD')
    if '| Theme build HighContrast (cache cleared) |' not in chr(10).join(lines):
        _hdi = _find_line(lines, '| Theme build Dark')
        lines.insert(_hdi + 1, f"| Theme build HighContrast (cache cleared) | {_f1a(data['net10']['hc_alloc'])} MB | {budget_const(tests_src, 'ThemeAllocBudgetMb')} MB | {H['a_themeHC']} |")
    else:
        allocs('| Theme build HighContrast (cache cleared) |', data['net10']['hc_alloc'], 'a_themeHC')
    allocs('| 50 Cards create+resize |', data['net10']['cards_alloc'], 'a_cards')
    allocs('| Theme switch (one warm', data['net10']['switch_alloc'], 'a_switch')



def _render_counts(t, cov, branch_cov, label):
    """Coverage recording sentence + test-count sentence (round-27
    F27-ARCH-04 split of _render_perf): returns (t, counts, logic_count)."""
    # Coverage sentence (round-27 F27-PERF-01): the recording sentence carries
    # both rates in one anchored shape and must match exactly once; the
    # paragraph's historical 1.10.0 quote has a different shape and is never
    # rewritten. Keep this pattern byte-identical to the gate's in
    # tools/bump_version.py (_perf_floor_problems).
    _cov_matches = list(re.finditer(perf_consts.COVERAGE_RE, t))
    assert len(_cov_matches) == 1, ('coverage recording sentence', len(_cov_matches))
    mm = _cov_matches[0]
    t = t[:mm.start()] + f"{cov[0]:.1f} % (net10.0-windows; branch coverage {branch_cov[0]:.1f} %)" + t[mm.end():]

    # Test-count sentence: counts read from the pinned test-name lists.
    def count_names(rel):
        lines_n = (ROOT / rel).read_text(encoding='utf-8-sig').splitlines()
        return len([l for l in lines_n if l.strip()])

    counts = [count_names(f'.github/test-names/test-results-{l}.txt') for l in LEGS]
    logic_count = count_names('.github/test-names/test-results-logic.txt')
    short_label = re.sub(r' (?:harvest CI run|recording)$', '', label)
    # Round-27 F27-PERF-01: exactly-one anchored counts sentence, same pattern
    # shape as the gate's in tools/bump_version.py (_perf_rep_problems).
    cnt_matches = list(re.finditer(perf_consts.COUNTS_RE, t))
    assert len(cnt_matches) == 1, ('test-count sentence', len(cnt_matches))
    mm = cnt_matches[0]
    t = t[:mm.start()] + (f"({counts[0]} net10.0-windows "
                          f"at {short_label} recording, plus the plain-net10.0 LogicTests suite of {logic_count} cases") + t[mm.end():]
    return t, counts, logic_count


def _render_perf(data, H, tests_src, cov, branch_cov, _set_budget,
               _pumped_watch, _watch_state, _label_arg, _date_arg, _run_id):
    """PERF.md table/segment/coverage/count rendering (round-26
    F26-ARCH-05 extraction from main): returns (text, bom, path, label,
    date_str, counts, logic_count); main writes the file and prints."""
    full = subprocess.run(['git', 'rev-parse', 'HEAD'], cwd=ROOT,
                          capture_output=True, text=True).stdout.strip()
    assert re.fullmatch(r'[0-9a-f]{40}', full), full

    p = ROOT / 'docs' / 'PERF.md'
    raw = p.read_bytes()
    bom = raw.startswith(bytes([0xEF, 0xBB, 0xBF]))
    lines = raw.decode('utf-8-sig').splitlines()

    _render_rows(lines, data, H, tests_src)
    _render_allocs(lines, data, H, tests_src)

    t = chr(10).join(lines) + chr(10)
    t, label, date_str = apply_segments(t, data, _label_arg, _date_arg, full, _run_id, _set_budget,
                                        pumped_watch=_pumped_watch, watch_state=_watch_state)
    t, counts, logic_count = _render_counts(t, cov, branch_cov, label)
    return t, bom, p, label, date_str, counts, logic_count


def _repo_slug():
    """The gh --repo slug the way the gate derives it (round-28 F28-PERF-05):
    GITHUB_REPOSITORY env first, then the origin remote; None if neither."""
    slug = os.environ.get('GITHUB_REPOSITORY') or None
    if not slug:
        remote = subprocess.run(['git', 'remote', 'get-url', 'origin'], cwd=ROOT,
                                capture_output=True, text=True).stdout.strip()
        slug_m = re.search(r'github\.com[:/]([^/\s]+)/([^/\s]+?)(?:\.git)?$', remote)
        if slug_m:
            slug = f'{slug_m.group(1)}/{slug_m.group(2)}'
    return slug


def _probe_run(run_id):
    """Round-27 F27-OPS-01 probe, strengthened round-28 F28-PERF-05 to mirror
    the gate's run verification: databaseId equality, CI workflow, headSha at
    HEAD, and at least one Test job with every Test job concluded success."""
    _args = ['gh', 'run', 'view', str(run_id), '--json', 'databaseId,headSha,workflowName,jobs,createdAt']
    _slug = _repo_slug()
    if _slug:
        _args += ['--repo', _slug]
    try:
        _probe = subprocess.run(_args, capture_output=True, text=True, timeout=60)
    except subprocess.TimeoutExpired:
        raise SystemExit('error: gh probe timed out after 60 seconds - the PERF re-record run id is probed with gh before anything is written (round-29 F29-OPS-04)')
    except OSError:
        raise SystemExit('error: gh not found on PATH - the PERF re-record run id is probed with gh before anything is written (round-27 F27-OPS-01)')
    _data = {}
    if _probe.returncode == 0:
        try:
            _data = json.loads(_probe.stdout)
        except ValueError:
            _data = {}
    _wf = str(_data.get('workflowName', ''))
    if 'CI' not in _wf:
        raise SystemExit(f'error: run {run_id} is not a CI run (workflowName={_wf!r}); re-record from the CI run at HEAD (round-27 F27-OPS-01)')
    _head = subprocess.run(['git', 'rev-parse', 'HEAD'], cwd=ROOT, capture_output=True, text=True).stdout.strip()
    _sha = str(_data.get('headSha', ''))
    if not _head or _sha.lower() != _head.lower():
        raise SystemExit(f'error: run {run_id} headSha {_sha} != HEAD {_head} - re-record from the CI run at HEAD (round-27 F27-OPS-01)')
    if _data.get('databaseId') != int(run_id):
        raise SystemExit(f'error: run {run_id} databaseId {_data.get("databaseId")} != the requested run id - re-record from the CI run at HEAD (round-28 F28-PERF-05)')
    _test_jobs = [j for j in (_data.get('jobs') or []) if str(j.get('name', '')).startswith('Test (')]
    if not _test_jobs or not all(str(j.get('conclusion', '')).lower() == 'success' for j in _test_jobs):
        raise SystemExit(f'error: run {run_id} Test jobs are not all green ({[(j.get("name"), j.get("conclusion")) for j in _test_jobs]}); the gate refuses a recording whose Test leg failed (round-28 F28-PERF-05)')
    _created = str(_data.get('createdAt', ''))
    if not re.fullmatch(r"\d{4}-\d{2}-\d{2}T.*", _created):
        raise SystemExit(f'error: run {run_id} carries no usable createdAt ({_created!r}); the recording date derives from the cited run (round-29 F29-DOCS-02) - pass --date YYYY-MM-DD explicitly only for a run the probe cannot date')
    return _created[:10]


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument('--run', required=True, help='CI run id the artifacts came from')
    ap.add_argument('--artifacts', required=True, type=pathlib.Path,
                    help='directory holding test-results-net10')
    ap.add_argument('--label', default=None,
                    help='recording label, e.g. "the slice 20-G harvest CI run" (default: the label PERF.md already carries)')
    ap.add_argument('--date', default=None, help='recording date YYYY-MM-DD (default: the cited run createdAt, UTC)')
    args = ap.parse_args()
    _run_date = _probe_run(args.run)

    tests_src = (ROOT / 'tests' / 'Crystal.UI.Tests' / 'StartupPerformanceTests.cs').read_text(encoding='utf-8-sig')
    data = collect(args.artifacts)
    for _leg in LEGS:
        print(f'{_leg}: collected {len(data[_leg])} measurements')
    H, _set_budget, _pumped_watch, _watch_raised, _warnings, _watch_state = _validate_measurements(data, tests_src)
    for _warning in _warnings:
        print(_warning)
    print('headrooms:', H)
    cov, branch_cov = _collect_coverage(args.artifacts)
    print('coverage:', cov)

    t, bom, p, label, date_str, counts, logic_count = _render_perf(
        data, H, tests_src, cov, branch_cov, _set_budget, _pumped_watch,
        _watch_state, args.label, args.date or _run_date, args.run)
    p.write_bytes(t.encode('utf-8-sig' if bom else 'utf-8'))
    print(f'PERF rewritten from run {args.run} ({label}, {date_str}); cov', cov, 'counts', counts, 'logic', logic_count)


if __name__ == '__main__':
    main()

