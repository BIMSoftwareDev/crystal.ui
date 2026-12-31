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
import re
import subprocess
import xml.etree.ElementTree as ET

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


def grab(text, pattern):
    m = re.search(pattern, text)
    assert m, pattern[:60]
    return m.groups()


def budget_const(src, name):
    m = re.search(rf'private const (?:long|int) {name} = ([\d_]+);', src)
    assert m, name
    return int(m.group(1).replace('_', ''))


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
            _m = re.search(label + r' Light->Dark \[([^\]]+)\] ms, Dark->Light \[([^\]]+)\] ms', sw)
            assert _m, label
            _r = [[float(v) for v in g.split(', ')] for g in _m.groups()]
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
        print(leg, d)
    return data


def apply_segments(t, data, label_arg, date_arg, full, run_id, set_budget, pumped_watch=135, watch_state='watch: clear'):
    """Rewrite the recording-line and report-only segments in PERF.md text (round-22 F22-PERF-01)."""
    def f1(v):
        return f"{v:.1f}"
    def f1a(v):
        return f"{v:.2f}" if v < 1 else f"{v:.1f}"

    def f1ms(v):
        # Sub-millisecond timings print at 2 dp (round-23 F23-PERF-05), like sub-1 MB allocations.
        return f"{v:.2f}" if v < 1 else f"{v:.1f}"

    # Recording line: previous label/date read from PERF.md itself.
    m = re.search(r'run `(\d+)` \(commit `[^`]+`, (.+?), (\d{4}-\d{2}-\d{2}); Dark theme builds recorded '
                  r'[\d.]+ ms and HighContrast [\d.]+ ms on net10\.0-windows '
                  r'against the same per-variant budget'
                  + SEG_RE, t)
    assert m, 'recording line'
    label = label_arg or m.group(2)
    date_str = date_arg or m.group(3)
    seg = (f"Dark theme builds recorded {f1(data['net10']['theme'][1])} ms "
           f"and HighContrast {f1(data['net10']['theme'][2])} ms "
           f"on net10.0-windows against the same per-variant budget; "
           f"first-ever HighContrast builds recorded {f1(data['net10']['hc_first'])} ms, "
           f"cache-hit Light builds {f1(data['net10']['cache_hit'])} ms (report only); "
           f"first window in a fresh process (report only): icons {f1ms(data['net10']['fresh'][0])} ms, "
           f"theme {f1ms(data['net10']['fresh'][1])} ms, show {f1ms(data['net10']['fresh'][2])} ms, "
           f"total {f1ms(data['net10']['fresh'][3])} ms (3-spawn ranges: icons {f1ms(data['net10']['fresh_ranges'][0])} ms, theme {f1ms(data['net10']['fresh_ranges'][1])} ms, show {f1ms(data['net10']['fresh_ranges'][2])} ms, total {f1ms(data['net10']['fresh_ranges'][3])} ms, round-24 F24-QA-07/F24-PERF-02 medians of 3 cold spawns, round-23 F23-PERF-02)")
    t, n = re.subn(r'run `\d+` \(commit `[^`]+`, .+?, \d{4}-\d{2}-\d{2}; Dark theme builds recorded '
                   r'[\d.]+ ms and HighContrast [\d.]+ ms on net10\.0-windows '
                   r'against the same per-variant budget'
                   + SEG_RE,
                   f'run `{run_id}` (commit `{full}`, {label}, {date_str}; {seg}', t, count=1)
    assert n == 1, 'recording line rewrite'
    assert t.count('first-ever HighContrast') == 1, t.count('first-ever HighContrast')
    assert t.count('first window in a fresh process') == 1, t.count('first window in a fresh process')

    # Worst-of-reps + first-ever switch beside the switch minima (F20-PERF-08/F20-PERF-07).
    _sr = data['net10']['set_reps']
    _pr = data['net10']['pumped_reps']
    # Round-25 F25-PERF-04: rep counts are asserted at transcription too, not only in collect.
    assert all(len(_d) == 5 for _d in _sr + _pr), (_sr, _pr)
    worst_seg = (f"worst-of-reps recorded at {label} ({date_str}): "
                 f"Light->Dark {f1ms(data['net10']['switch_worst'][0])} ms, "
                 f"Dark->Light {f1ms(data['net10']['switch_worst'][1])} ms "
                 f"(2x-budget tripwire asserted since round-20 F20-PERF-08); "
                 f"first-ever switch {f1ms(data['net10']['cold_switch'])} ms (report only); "
                 f"SetTheme-only minima vs the {set_budget} ms sub-budget: "
                 f"Light->Dark {f1ms(data['net10']['settheme'][0])} ms, "
                 f"Dark->Light {f1ms(data['net10']['settheme'][1])} ms "
                 f"(round-21 F21-PERF-05); large-shape (200 controls, report only): "
                 f"switch (SetTheme-only, min of 3) {f1ms(data['net10']['large_switch'])} ms, "
                 f"show (show+layout+render, min of 3) {f1ms(data['net10']['large_show'])} ms "
                 f"(round-22 F22-PERF-07; scopes labeled round-23 F23-PERF-06); "
                 f"SetTheme reps recorded at {label} ({date_str}): "
                 f"Light->Dark [{', '.join(f1ms(v) for v in _sr[0])}] ms, "
                 f"Dark->Light [{', '.join(f1ms(v) for v in _sr[1])}] ms; "
                 f"pumped reps recorded at {label} ({date_str}): "
                 f"Light->Dark [{', '.join(f1ms(v) for v in _pr[0])}] ms, "
                 f"Dark->Light [{', '.join(f1ms(v) for v in _pr[1])}] ms (round-23 F23-PERF-01; watch round-24 F24-PERF-01 durable state round-25 F25-PERF-01: {watch_state}; raised when 2+ of 5 SetTheme reps in a direction reach the {set_budget} ms sub-budget or a pumped minimum exceeds {pumped_watch} ms, and two consecutive raised recordings open a budget review)")
    # Wholesale segment replace anchored on the sanctioned-response tail, so segment
    # extensions (reps transcription, scope labels) cannot strand a stale suffix.
    pat = (r'recorded beside the minima in the summary'
           r'(?:; worst-of-reps recorded at .*?)?'
           r'\)(, the sanctioned response)')
    t, n = re.subn(pat, lambda mm: f'recorded beside the minima in the summary; {worst_seg})' + mm.group(1), t, count=1, flags=re.S)
    assert n == 1, 'switch worst segment'

    # 144-DPI Cards rep beside the resize budget (F20-PERF-07).
    seg144 = (f"One 144-DPI resize rep is reported in the summary but not asserted (round-20 F20-PERF-07; "
              f"at the {label} recording it took {f1ms(data['net10']['cards144'])} ms (net10.0-windows)).")
    pat144 = (r'One 144-DPI resize rep is reported in the summary but not asserted \(round-20 F20-PERF-07'
              r'(?:; at the [^;]+ recording it took [\d./]+ ms(?: per leg \(net8/net10/net48\)| \(net10\.0-windows\)))?\)\.')
    t, n = re.subn(pat144, lambda mm: seg144, t, count=1)
    assert n == 1, 'cards 144 segment'
    assert t.count("One 144-DPI resize rep") == 1, t.count("One 144-DPI resize rep")

    # Allocation spreads (round-21 F21-PERF-05): largest min-of-3 spread per leg.
    spread_seg = (f" Allocation probe spreads at the {label} recording (largest min-of-3 spread across the six probed scenarios): "
                  f"net10 {f1a(data['net10']['spread_max'])} MB (report only, round-21 F21-PERF-05).")
    pat_spread = r' Allocation probe spreads at the .*?round-21 F21-PERF-05\)\.'
    t, n = re.subn(pat_spread, lambda mm: spread_seg, t, count=1)
    assert n == 1, 'alloc spread segment'

    # Warm PackIcon.Search (round-21 F21-PERF-07): report-only min-of-3 beside the cold-search bullet.
    _warm_hits = data['net10']['warm_search'][0]
    warm_seg = (f" Warm `PackIcon.Search` min-of-3 for the same query at the {label} recording ({int(_warm_hits)} hits): "
                f"{f1ms(data['net10']['warm_search'][1])} ms (net10.0-windows, report only, round-21 F21-PERF-07).")
    pat_warm = r' Warm `PackIcon\.Search` min-of-3 .*?round-21 F21-PERF-07\)\.'
    t, n = re.subn(pat_warm, lambda mm: warm_seg, t, count=1)
    assert n == 1, 'warm search segment'
    assert t.count("Allocation probe spreads at") == 1, t.count("Allocation probe spreads at")
    assert t.count("Warm `PackIcon.Search` min-of-3") == 1, t.count("Warm `PackIcon.Search` min-of-3")
    assert t.count("SetTheme reps recorded at") == 1, t.count("SetTheme reps recorded at")
    assert t.count("pumped reps recorded at") == 1, t.count("pumped reps recorded at")
    return t, label, date_str

def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument('--run', required=True, help='CI run id the artifacts came from')
    ap.add_argument('--artifacts', required=True, type=pathlib.Path,
                    help='directory holding test-results-net10')
    ap.add_argument('--label', default=None,
                    help='recording label, e.g. "the slice 20-G harvest CI run" (default: the label PERF.md already carries)')
    ap.add_argument('--date', default=None, help='recording date YYYY-MM-DD (default: the one PERF.md carries)')
    args = ap.parse_args()

    tests_src = (ROOT / 'tests' / 'Crystal.UI.Tests' / 'StartupPerformanceTests.cs').read_text(encoding='utf-8-sig')
    theme_m = re.search(r'ThemeBudgetMs => (\d+);', tests_src)
    assert theme_m, 'ThemeBudgetMs property'
    theme_budgets = [int(theme_m.group(1))]
    ceil_m = re.search(r'WindowCeilingMs\s*=>\s*ThemeBudgetMs\s*/\s*(\d+)', tests_src)
    assert ceil_m, 'WindowCeilingMs divisor'
    ceilings = [b // int(ceil_m.group(1)) for b in theme_budgets]

    data = collect(args.artifacts)

    def col(key):
        return [data[l][key] for l in LEGS]

    def hr(v):
        return f"{v:.1f}" + X

    def f1(v):
        return f"{v:.1f}"

    def f1a(v):
        return f"{v:.2f}" if v < 1 else f"{v:.1f}"

    for _k in ('icons_alloc', 'cards_alloc', 'switch_alloc'):
        assert data['net10'][_k] > 0, _k
    assert data['net10']['theme_alloc'][0] > 0
    assert data['net10']['theme_alloc'][1] > 0
    assert data['net10']['hc_alloc'] > 0

    theme = [data[l]['theme'][0] for l in LEGS]
    window = col('window')
    H = {
        'icons': hr(budget_const(tests_src, 'IconBudgetMs') / max(col('icons'))),
        'theme': hr(min(b / t for b, t in zip(theme_budgets, theme))),
        'window': hr(min(min(theme[i] / 2, ceilings[i] / 2) / window[i] for i in range(len(theme)))),
        'ccreate': hr(budget_const(tests_src, 'CardCreationBudgetMs') / max(col('ccreate'))),
        'cresize': hr(budget_const(tests_src, 'CardResizeBudgetMs') / max(col('cresize'))),
        'switch': hr(budget_const(tests_src, 'ThemeSwitchBudgetMs') / max(sum((data[l]['switch'] for l in LEGS), []))),
        'geo': hr(budget_const(tests_src, 'FirstGeometryBudgetMs') / max(col('geo'))),
        'show': hr(budget_const(tests_src, 'ShowWindowBudgetMs') / max(col('show'))),
        'tree': hr(budget_const(tests_src, 'TreeViewCharterMs') / max(col('tree'))),
        'fset': hr(budget_const(tests_src, 'FullIconSetBudgetMs') / max(col('fset'))),
        'isearch': hr(budget_const(tests_src, 'IconSearchFirstCallBudgetMs') / max(col('isearch'))),
        'cascade': hr(budget_const(tests_src, 'TreeViewCascadeBudgetMs') / max(col('cascade'))),
        'a_icons': hr(budget_const(tests_src, 'IconAllocBudgetMb') / data['net10']['icons_alloc']),
        'a_themeL': hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / data['net10']['theme_alloc'][0]),
        'a_themeD': hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / data['net10']['theme_alloc'][1]),
        'a_themeHC': hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / data['net10']['hc_alloc']),
        'a_cards': hr(budget_const(tests_src, 'CardsAllocBudgetMb') / data['net10']['cards_alloc']),
        'a_switch': hr(budget_const(tests_src, 'ThemeSwitchAllocBudgetMb') / data['net10']['switch_alloc']),
    }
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
    _set_over = [sum(1 for _v in _dir if _v >= _set_budget) for _dir in data['net10']['set_reps']]
    _pumped_watch = int(0.9 * budget_const(tests_src, 'ThemeSwitchBudgetMs'))
    _watch_raised = any(_c >= 2 for _c in _set_over) or max(data['net10']['switch']) > _pumped_watch
    if any(_c >= 2 for _c in _set_over):
        print(f'WARNING (round-24 F24-PERF-01 watch): SetTheme reps over the {_set_budget} ms sub-budget per direction: {_set_over}')
    if max(data['net10']['switch']) > _pumped_watch:
        print(f"WARNING (round-24 F24-PERF-01 watch): pumped minimum {max(data['net10']['switch'])} ms exceeds {_pumped_watch} ms (budget {budget_const(tests_src, 'ThemeSwitchBudgetMs')} ms)")
    assert data['net10']['spread_max'] is not None, 'alloc spreads unparsed'
    print('headrooms:', H)

    cov = []
    branch_cov = []
    for leg in LEGS:
        _cov_files = sorted((args.artifacts / f'test-results-{leg}').glob(f'coverage-{leg}*.xml'))
        assert _cov_files, leg
        _rates = [float(ET.parse(_f).getroot().get('line-rate')) * 100 for _f in _cov_files]
        assert max(_rates) - min(_rates) <= 0.1, (leg, _rates)
        cov.append(min(_rates))
        # Round-26 F26-QA-05: the branch-rate recording rides beside the line rate.
        _brates = [float(ET.parse(_f).getroot().get('branch-rate')) * 100 for _f in _cov_files]
        assert max(_brates) - min(_brates) <= 0.1, (leg, _brates)
        branch_cov.append(min(_brates))
    print('coverage:', cov)
    print('branch coverage:', branch_cov)

    full = subprocess.run(['git', 'rev-parse', 'HEAD'], cwd=ROOT,
                          capture_output=True, text=True).stdout.strip()
    assert re.fullmatch(r'[0-9a-f]{40}', full), full

    p = ROOT / 'docs' / 'PERF.md'
    raw = p.read_bytes()
    bom = raw.startswith(bytes([0xEF, 0xBB, 0xBF]))
    lines = raw.decode('utf-8-sig').splitlines()

    def find1(substr):
        idx = [i for i, l in enumerate(lines) if substr in l]
        assert len(idx) == 1, (substr, idx)
        return idx[0]

    def sub_in_line(substr, pattern, repl):
        i = find1(substr)
        l2, n = re.subn(pattern, repl, lines[i], count=1)
        assert n == 1, (substr, pattern, lines[i][:120])
        lines[i] = l2

    TRIPLE = r'\d+\.\d+ ms'
    PAIR = r'\d+\.\d+ ms / \d+\.\d+ ms'
    HRX = r'\d+\.\d+' + X

    def triple(label, vals, hrkey):
        sub_in_line(label, TRIPLE, ' | '.join(f'{f1a(v)} ms' for v in vals))
        sub_in_line(label, HRX, H[hrkey])

    triple('`Icons.json` parsed', col('icons'), 'icons')
    triple('`CrystalTheme` + control styles built', theme, 'theme')
    sub_in_line('A `CrystalWindow` created and templated', TRIPLE,
                ' | '.join(f'{f1(v)} ms' for v in window))
    sub_in_line('A `CrystalWindow` created and templated', HRX, H['window'])
    triple('default (Medium) elevation: constructed + first rendered', col('ccreate'), 'ccreate')
    triple('`Card`s resized', col('cresize'), 'cresize')
    sub_in_line('Theme switch Light', PAIR,
                f"{f1a(data['net10']['switch'][0])} ms / {f1a(data['net10']['switch'][1])} ms")
    sub_in_line('Theme switch Light', HRX, H['switch'])
    triple('| Cache-cleared `PackIcon` geometry re-parse', col('geo'), 'geo')
    triple('`CrystalWindow` Show + render tick + close', col('show'), 'show')
    triple('TreeView absent pending selection settle', col('tree'), 'tree')

    # Round-19 scenarios (F20-PERF-03): update the rows when present, insert
    # them after the TreeView settle row when a PERF.md predates the rows.
    NEW_ROWS = [
        ('Full icon set materialized', 'fset', 'FullIconSetBudgetMs',
         'Full icon set materialized (every kind parsed, transformed and frozen once)'),
        ('PackIcon.Search` first call', 'isearch', 'IconSearchFirstCallBudgetMs',
         '`PackIcon.Search` first call (cold reflection index build)'),
        ('TreeView checkbox cascade on realized tree', 'cascade', 'TreeViewCascadeBudgetMs',
         'TreeView checkbox cascade on realized tree (610-node tree; one root, 61 realized nodes, per rep)'),
    ]
    text_now = chr(10).join(lines)
    missing = [(label, key, hc, rowlabel) for label, key, hc, rowlabel in NEW_ROWS if label not in text_now]
    for label, key, hc, rowlabel in NEW_ROWS:
        if label in text_now:
            triple(label, col(key), key)
    if missing:
        i = find1('TreeView absent pending selection settle')
        fresh = []
        for label, key, hc, rowlabel in missing:
            vs = col(key)
            fresh.append(f"| {rowlabel} | {f1a(vs[0])} ms "
                         f"| {budget_const(tests_src, hc)} ms | {H[key]} |")
        lines[i + 1:i + 1] = fresh

    MBPAIR = r'\d+\.\d+ MB'

    def allocs(label, v1, hrkey):
        sub_in_line(label, MBPAIR, f'{f1a(v1)} MB')
        sub_in_line(label, HRX, H[hrkey])

    allocs('| Icons parse |', data['net10']['icons_alloc'], 'a_icons')
    allocs('| Theme build (cache cleared) |', data['net10']['theme_alloc'][0], 'a_themeL')
    allocs('| Theme build Dark', data['net10']['theme_alloc'][1], 'a_themeD')
    if '| Theme build HighContrast (cache cleared) |' not in chr(10).join(lines):
        _hdi = find1('| Theme build Dark')
        lines.insert(_hdi + 1, f"| Theme build HighContrast (cache cleared) | {f1a(data['net10']['hc_alloc'])} MB | {budget_const(tests_src, 'ThemeAllocBudgetMb')} MB | {H['a_themeHC']} |")
    else:
        allocs('| Theme build HighContrast (cache cleared) |', data['net10']['hc_alloc'], 'a_themeHC')
    allocs('| 50 Cards create+resize |', data['net10']['cards_alloc'], 'a_cards')
    allocs('| Theme switch (one warm', data['net10']['switch_alloc'], 'a_switch')

    t = chr(10).join(lines) + chr(10)

    # Round-26 F26-PERF-02: previous state parses from the durable-state segment
    # anchor, not a whole-file substring any stray prose mention could flip.
    _pwm = re.search(r"durable state round-25 F25-PERF-01: (watch: raised|watch: clear)", t)
    _prev_watch_raised = bool(_pwm and _pwm.group(1) == 'watch: raised')
    _watch_state = ('watch: raised (second consecutive raised recording - open a budget review)'
                    if (_watch_raised and _prev_watch_raised)
                    else ('watch: raised' if _watch_raised else 'watch: clear'))
    if _watch_raised and _prev_watch_raised:
        print('WARNING (round-25 F25-PERF-01 watch): two consecutive raised recordings - open a budget review (docs/PERF.md records the state)')
    t, label, date_str = apply_segments(t, data, args.label, args.date, full, args.run, _set_budget,
                                        pumped_watch=_pumped_watch, watch_state=_watch_state)
    # Coverage sentence: the recording triple is the LAST match (the paragraph
    # also quotes a historical triple first).
    cov_matches = list(re.finditer(r'[\d.]+ % \(net10\.0-windows\)', t))
    assert cov_matches, 'coverage sentence'
    mm = cov_matches[-1]
    t = t[:mm.start()] + f"{cov[0]:.1f} % (net10.0-windows)" + t[mm.end():]
    _bm = re.search(r"branch coverage [\d.]+ %", t)
    assert _bm, 'branch coverage sentence'
    t = t[:_bm.start()] + f"branch coverage {branch_cov[0]:.1f} %" + t[_bm.end():]

    # Test-count sentence: counts read from the pinned test-name lists.
    def count_names(rel):
        lines_n = (ROOT / rel).read_text(encoding='utf-8-sig').splitlines()
        return len([l for l in lines_n if l.strip()])

    counts = [count_names(f'.github/test-names/test-results-{l}.txt') for l in LEGS]
    logic_count = count_names('.github/test-names/test-results-logic.txt')
    short_label = re.sub(r' harvest CI run$', '', label)
    cnt_matches = list(re.finditer(r'\(\d+ net10\.0-windows at (?:the )?[^,]+ recording, '
                                   r'plus the plain-net10\.0 LogicTests suite of \d+ cases', t))
    assert cnt_matches, 'test-count sentence'
    mm = cnt_matches[-1]
    t = t[:mm.start()] + (f"({counts[0]} net10.0-windows "
                          f"at {short_label} recording, plus the plain-net10.0 LogicTests suite of {logic_count} cases") + t[mm.end():]

    p.write_bytes(t.encode('utf-8-sig' if bom else 'utf-8'))
    print(f'PERF rewritten from run {args.run} ({label}, {date_str}); cov', cov, 'counts', counts, 'logic', logic_count)


if __name__ == '__main__':
    main()

