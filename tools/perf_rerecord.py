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

--artifacts must contain test-results-net8, test-results-net10 and
test-results-net48 (the per-leg artifact directories as downloaded from the
run; net48 values come from its TRX StdOut, the others from the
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
LEGS = ['net8', 'net10', 'net48']
SUFFIX = {'icons': 'icons', 'theme': 'theme', 'window': 'window', 'cards': 'cards',
          'switch': 'theme-switch', 'geometry': 'first-geometry', 'show': 'show-window',
          'treeview': 'treeview-pending', 'fset': 'full-icon-set',
          'isearch': 'icon-search', 'cascade': 'treeview-cascade'}
NET48_NAMES = {'icons': 'Icon_data_parse', 'theme': 'Theme_creation',
               'window': 'Window_creation', 'cards': 'Cards_with_default',
               'switch': 'Theme_switch', 'geometry': 'Cache_cleared',
               'show': 'Showing_a_crystal', 'treeview': 'TreeView_absent',
               'fset': 'Full_icon_set_materialization',
               'isearch': 'Search_first_call_builds_index',
               'cascade': 'TreeView_checkbox_cascade'}
# The report-only first-ever/cache-hit segment as written in PERF.md: values are
# comma-joined inside one semicolon segment (round-21 F21-PERF-01; the previous
# [^;]+; cache-hit shape never matched, so re-records compounded stale segments).
SEG_RE = r'(?:; first-ever HighContrast builds recorded [^;]+ \(report only\))?'


def grab(text, pattern):
    m = re.search(pattern, text)
    assert m, pattern[:60]
    return m.groups()


def budget_const(src, name):
    m = re.search(rf'private const (?:long|int) {name} = ([\d_]+);', src)
    assert m, name
    return int(m.group(1).replace('_', ''))


def scenario_text(artifacts, leg, key):
    if leg in ('net8', 'net10'):
        d = artifacts / f'test-results-{leg}'
        suffix = SUFFIX[key]
        longer = [s for s in SUFFIX.values() if s != suffix and s.endswith(suffix)]
        matches = [f for f in d.glob('startup-perf-*.md')
                   if f.name.endswith(f'-{suffix}.md')
                   and not any(f.name.endswith(f'-{s}.md') for s in longer)]
        assert len(matches) == 1, (leg, key, matches)
        return matches[0].read_text(encoding='utf-8-sig')
    t = ET.parse(artifacts / 'test-results-net48' / 'test-results-net48.trx')
    for r in t.getroot().iter(NS + 'UnitTestResult'):
        if NET48_NAMES[key] in (r.get('testName') or ''):
            out = r.find(f'{NS}Output/{NS}StdOut')
            return out.text if out is not None and out.text else ''
    raise AssertionError(key)


def collect(artifacts):
    data = {}
    for leg in LEGS:
        d = {}
        icons_text = scenario_text(artifacts, leg, 'icons')
        if leg != 'net48':
            d['icons'], d['icons_alloc'] = [float(x) for x in grab(
                icons_text, r'parsed in ([\d.]+) ms.*allocated ([\d.]+) MB')]
        else:
            d['icons'] = float(grab(icons_text, r'parsed in ([\d.]+) ms')[0])
            d['icons_alloc'] = None
        th = scenario_text(artifacts, leg, 'theme')
        d['theme'] = [float(x) for x in grab(
            th, r'Light created in ([\d.]+) ms, Dark ([\d.]+) ms, HighContrast ([\d.]+) ms')]
        d['theme_alloc'] = [float(x) for x in grab(
            th, r'Light allocated ([\d.]+) MB.*Dark allocated ([\d.]+) MB')] if leg != 'net48' else None
        d['hc_alloc'] = float(grab(th, r'HighContrast allocated ([\d.]+) MB')[0]) if leg != 'net48' else None
        d['hc_first'], d['cache_hit'] = [float(x) for x in grab(
            th, r'first HighContrast build ([\d.]+) ms \(report only\), cache-hit Light build ([\d.]+) ms')]
        d['window'] = float(grab(scenario_text(artifacts, leg, 'window'),
                                 r'([\d.]+) ms per window')[0])
        ct = scenario_text(artifacts, leg, 'cards')
        d['ccreate'], d['cresize'] = [float(x) for x in grab(
            ct, r'created\+rendered in ([\d.]+) ms, resized\+re-rendered in ([\d.]+) ms')]
        d['cards_alloc'] = float(grab(ct, r'allocated ([\d.]+) MB')[0]) if leg != 'net48' else None
        d['cards144'] = float(grab(ct, r'144-DPI resize rep ([\d.]+) ms')[0])
        sw = scenario_text(artifacts, leg, 'switch')
        d['switch'] = [float(x) for x in grab(
            sw, r'Light->Dark ([\d.]+) ms, Dark->Light ([\d.]+) ms')]
        d['switch_alloc'] = max(float(x) for x in grab(
            sw, r'allocated ([\d.]+) MB \(budget \d+ MB(?:, min of 3, spread [\d.]+ MB)?\), reversed allocated ([\d.]+) MB')) if leg != 'net48' else None
        d['switch_worst'] = [float(x) for x in grab(
            sw, r'pumped max-of-reps Light->Dark ([\d.]+) ms, Dark->Light ([\d.]+) ms')]
        d['cold_switch'] = float(grab(
            sw, r'first-ever switch over the populated window ([\d.]+) ms')[0])
        d['settheme'] = [float(x) for x in grab(sw, r'SetTheme-only ([\d.]+)/([\d.]+) ms')]
        d['geo'] = float(grab(scenario_text(artifacts, leg, 'geometry'),
                              r'18 sampled kinds in ([\d.]+) ms')[0])
        d['show'] = float(grab(scenario_text(artifacts, leg, 'show'), r'best ([\d.]+) ms')[0])
        d['tree'] = float(grab(scenario_text(artifacts, leg, 'treeview'), r'best ([\d.]+) ms')[0])
        d['fset'] = float(grab(scenario_text(artifacts, leg, 'fset'), r'kinds in ([\d.]+) ms')[0])
        _isearch_text = scenario_text(artifacts, leg, 'isearch')
        d['isearch'] = float(grab(_isearch_text, r'hits in ([\d.]+) ms')[0])
        d['warm_search'] = [float(x) for x in grab(_isearch_text, r'warm search \(report only\): (\d+) hits in ([\d.]+) ms')]
        d['cascade'] = float(grab(scenario_text(artifacts, leg, 'cascade'), r'best ([\d.]+) ms')[0])
        _spreads = [float(x) for _t in (icons_text, th, ct, sw) for x in re.findall(r'spread ([\d.]+) MB', _t)]
        d['spread_max'] = max(_spreads) if _spreads else None
        data[leg] = d
        print(leg, d)
    return data


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument('--run', required=True, help='CI run id the artifacts came from')
    ap.add_argument('--artifacts', required=True, type=pathlib.Path,
                    help='directory holding test-results-net8/-net10/-net48')
    ap.add_argument('--label', default=None,
                    help='recording label, e.g. "the slice 20-G harvest CI run" (default: the label PERF.md already carries)')
    ap.add_argument('--date', default=None, help='recording date YYYY-MM-DD (default: the one PERF.md carries)')
    args = ap.parse_args()

    tests_src = (ROOT / 'tests' / 'Crystal.UI.Tests' / 'StartupPerformanceTests.cs').read_text(encoding='utf-8-sig')
    theme_m = re.search(r'ThemeBudgetMs => IsNetFramework \? (\d+) : Environment\.Version\.Major >= 10 \? (\d+) : (\d+)', tests_src)
    assert theme_m, 'ThemeBudgetMs property'
    theme_budgets = [int(theme_m.group(3)), int(theme_m.group(2)), int(theme_m.group(1))]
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

    for _k in ('icons_alloc', 'cards_alloc', 'switch_alloc'):
        assert max(data['net8'][_k], data['net10'][_k]) > 0, _k
    assert max(data['net8']['theme_alloc'][0], data['net10']['theme_alloc'][0]) > 0
    assert max(data['net8']['theme_alloc'][1], data['net10']['theme_alloc'][1]) > 0

    theme = [data[l]['theme'][0] for l in LEGS]
    window = col('window')
    H = {
        'icons': hr(budget_const(tests_src, 'IconBudgetMs') / max(col('icons'))),
        'theme': hr(min(b / t for b, t in zip(theme_budgets, theme))),
        'window': hr(min(min(theme[i] / 2, ceilings[i] / 2) / window[i] for i in range(3))),
        'ccreate': hr(budget_const(tests_src, 'CardCreationBudgetMs') / max(col('ccreate'))),
        'cresize': hr(budget_const(tests_src, 'CardResizeBudgetMs') / max(col('cresize'))),
        'switch': hr(budget_const(tests_src, 'ThemeSwitchBudgetMs') / max(sum((data[l]['switch'] for l in LEGS), []))),
        'geo': hr(budget_const(tests_src, 'FirstGeometryBudgetMs') / max(col('geo'))),
        'show': hr(budget_const(tests_src, 'ShowWindowBudgetMs') / max(col('show'))),
        'tree': hr(budget_const(tests_src, 'TreeViewCharterMs') / max(col('tree'))),
        'fset': hr(budget_const(tests_src, 'FullIconSetBudgetMs') / max(col('fset'))),
        'isearch': hr(budget_const(tests_src, 'IconSearchFirstCallBudgetMs') / max(col('isearch'))),
        'cascade': hr(budget_const(tests_src, 'TreeViewCascadeBudgetMs') / max(col('cascade'))),
        'a_icons': hr(budget_const(tests_src, 'IconAllocBudgetMb') / max(data['net8']['icons_alloc'], data['net10']['icons_alloc'])),
        'a_themeL': hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / max(data['net8']['theme_alloc'][0], data['net10']['theme_alloc'][0])),
        'a_themeD': hr(budget_const(tests_src, 'ThemeAllocBudgetMb') / max(data['net8']['theme_alloc'][1], data['net10']['theme_alloc'][1])),
        'a_cards': hr(budget_const(tests_src, 'CardsAllocBudgetMb') / max(data['net8']['cards_alloc'], data['net10']['cards_alloc'])),
        'a_switch': hr(budget_const(tests_src, 'ThemeSwitchAllocBudgetMb') / max(data['net8']['switch_alloc'], data['net10']['switch_alloc'])),
    }
    _offenders = [k for k, v in H.items() if float(v.replace(X, '')) < 1.0]
    _set_budget = budget_const(tests_src, 'ThemeSwitchSetThemeBudgetMs')
    for _l in LEGS:
        for _v in data[_l]['settheme']:
            if _v >= _set_budget:
                _offenders.append(f'settheme-{_l}')
    if max(data['net8']['hc_alloc'], data['net10']['hc_alloc']) >= budget_const(tests_src, 'ThemeAllocBudgetMb'):
        _offenders.append('hc_alloc')
    assert not _offenders, f'over-budget values in run artifacts (round-21 F21-PERF-04): {_offenders}'
    assert data['net8']['spread_max'] is not None and data['net10']['spread_max'] is not None, 'alloc spreads unparsed'
    print('headrooms:', H)

    cov = []
    for leg in LEGS:
        r = ET.parse(args.artifacts / f'test-results-{leg}' / f'coverage-{leg}.xml').getroot()
        cov.append(float(r.get('line-rate')) * 100)
    print('coverage:', cov)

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

    TRIPLE = r'\d+\.\d+ ms \| \d+\.\d+ ms \| \d+\.\d+ ms'
    PAIR = r'\d+\.\d+ ms / \d+\.\d+ ms \| \d+\.\d+ ms / \d+\.\d+ ms \| \d+\.\d+ ms / \d+\.\d+ ms'
    HRX = r'\d+\.\d+' + X

    def triple(label, vals, hrkey):
        sub_in_line(label, TRIPLE, ' | '.join(f'{f1(v)} ms' for v in vals))
        sub_in_line(label, HRX, H[hrkey])

    triple('`Icons.json` parsed', col('icons'), 'icons')
    triple('`CrystalTheme` + control styles built', theme, 'theme')
    sub_in_line('A `CrystalWindow` created and templated', TRIPLE,
                ' | '.join(f'{f1(v)} ms' for v in window))
    sub_in_line('A `CrystalWindow` created and templated', HRX, H['window'])
    triple('default (Medium) elevation: constructed + first rendered', col('ccreate'), 'ccreate')
    triple('`Card`s resized', col('cresize'), 'cresize')
    sub_in_line('Theme switch Light', PAIR,
                f"{f1(data['net8']['switch'][0])} ms / {f1(data['net8']['switch'][1])} ms | "
                f"{f1(data['net10']['switch'][0])} ms / {f1(data['net10']['switch'][1])} ms | "
                f"{f1(data['net48']['switch'][0])} ms / {f1(data['net48']['switch'][1])} ms")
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
            fresh.append(f"| {rowlabel} | {f1(vs[0])} ms | {f1(vs[1])} ms | {f1(vs[2])} ms "
                         f"| {budget_const(tests_src, hc)} ms | {H[key]} |")
        lines[i + 1:i + 1] = fresh

    MBPAIR = r'\d+\.\d+ MB \| \d+\.\d+ MB'

    def allocs(label, v1, v2, hrkey):
        sub_in_line(label, MBPAIR, f'{f1(v1)} MB | {f1(v2)} MB')
        sub_in_line(label, HRX, H[hrkey])

    allocs('| Icons parse |', data['net8']['icons_alloc'], data['net10']['icons_alloc'], 'a_icons')
    allocs('| Theme build (cache cleared) |', data['net8']['theme_alloc'][0], data['net10']['theme_alloc'][0], 'a_themeL')
    allocs('| Theme build Dark', data['net8']['theme_alloc'][1], data['net10']['theme_alloc'][1], 'a_themeD')
    allocs('| 50 Cards create+resize |', data['net8']['cards_alloc'], data['net10']['cards_alloc'], 'a_cards')
    allocs('| Theme switch (one warm', data['net8']['switch_alloc'], data['net10']['switch_alloc'], 'a_switch')

    t = chr(10).join(lines) + chr(10)

    # Recording line: previous label/date read from PERF.md itself.
    m = re.search(r'run `(\d+)` \(commit `[^`]+`, (.+?), (\d{4}-\d{2}-\d{2}); Dark theme builds recorded '
                  r'[\d.]+/[\d.]+/[\d.]+ ms and HighContrast [\d.]+/[\d.]+/[\d.]+ ms on net8/net10/net48 '
                  r'against the same per-variant budget'
                  + SEG_RE, t)
    assert m, 'recording line'
    label = args.label or m.group(2)
    date_str = args.date or m.group(3)
    seg = (f"Dark theme builds recorded {f1(data['net8']['theme'][1])}/{f1(data['net10']['theme'][1])}/{f1(data['net48']['theme'][1])} ms "
           f"and HighContrast {f1(data['net8']['theme'][2])}/{f1(data['net10']['theme'][2])}/{f1(data['net48']['theme'][2])} ms "
           f"on net8/net10/net48 against the same per-variant budget; "
           f"first-ever HighContrast builds recorded {f1(data['net8']['hc_first'])}/{f1(data['net10']['hc_first'])}/{f1(data['net48']['hc_first'])} ms, "
           f"cache-hit Light builds {f1(data['net8']['cache_hit'])}/{f1(data['net10']['cache_hit'])}/{f1(data['net48']['cache_hit'])} ms (report only)")
    t, n = re.subn(r'run `\d+` \(commit `[^`]+`, .+?, \d{4}-\d{2}-\d{2}; Dark theme builds recorded '
                   r'[\d.]+/[\d.]+/[\d.]+ ms and HighContrast [\d.]+/[\d.]+/[\d.]+ ms on net8/net10/net48 '
                   r'against the same per-variant budget'
                   + SEG_RE,
                   f'run `{args.run}` (commit `{full}`, {label}, {date_str}; {seg}', t, count=1)
    assert n == 1, 'recording line rewrite'
    assert t.count('first-ever HighContrast') == 1, t.count('first-ever HighContrast')

    # Worst-of-reps + first-ever switch beside the switch minima (F20-PERF-08/F20-PERF-07).
    worst_seg = (f"worst-of-reps recorded at {label} ({date_str}): "
                 f"Light->Dark {f1(data['net8']['switch_worst'][0])}/{f1(data['net10']['switch_worst'][0])}/{f1(data['net48']['switch_worst'][0])} ms, "
                 f"Dark->Light {f1(data['net8']['switch_worst'][1])}/{f1(data['net10']['switch_worst'][1])}/{f1(data['net48']['switch_worst'][1])} ms per leg "
                 f"(2x-budget tripwire asserted since round-20 F20-PERF-08); "
                 f"first-ever switch {f1(data['net8']['cold_switch'])}/{f1(data['net10']['cold_switch'])}/{f1(data['net48']['cold_switch'])} ms (report only); "
                 f"SetTheme-only minima vs the {_set_budget} ms sub-budget: "
                 f"Light->Dark {f1(data['net8']['settheme'][0])}/{f1(data['net10']['settheme'][0])}/{f1(data['net48']['settheme'][0])} ms, "
                 f"Dark->Light {f1(data['net8']['settheme'][1])}/{f1(data['net10']['settheme'][1])}/{f1(data['net48']['settheme'][1])} ms per leg "
                 f"(round-21 F21-PERF-05)")
    pat = (r'recorded beside the minima in the summary'
           r'(?:; worst-of-reps recorded at [^;]+; first-ever switch [\d./]+ ms \(report only\)(?:; SetTheme-only minima vs the \d+ ms sub-budget: Light->Dark [\d./]+ ms, Dark->Light [\d./]+ ms per leg \(round-21 F21-PERF-05\))?)?'
           r'\)(, the sanctioned response)')
    t, n = re.subn(pat, lambda mm: f'recorded beside the minima in the summary; {worst_seg})' + mm.group(1), t, count=1)
    assert n == 1, 'switch worst segment'

    # 144-DPI Cards rep beside the resize budget (F20-PERF-07).
    seg144 = (f"One 144-DPI resize rep is reported in the summary but not asserted (round-20 F20-PERF-07; "
              f"at the {label} recording it took {f1(data['net8']['cards144'])}/{f1(data['net10']['cards144'])}/{f1(data['net48']['cards144'])} ms per leg (net8/net10/net48)).")
    pat144 = (r'One 144-DPI resize rep is reported in the summary but not asserted \(round-20 F20-PERF-07'
              r'(?:; at the [^;]+ recording it took [\d./]+ ms per leg \(net8/net10/net48\))?\)\.')
    t, n = re.subn(pat144, lambda mm: seg144, t, count=1)
    assert n == 1, 'cards 144 segment'

    # Allocation spreads (round-21 F21-PERF-05): largest min-of-3 spread per leg.
    spread_seg = (f" Allocation probe spreads at the {label} recording (largest min-of-3 spread across the five probed scenarios): "
                  f"net8 {f1(data['net8']['spread_max'])} MB / net10 {f1(data['net10']['spread_max'])} MB (report only, round-21 F21-PERF-05).")
    pat_spread = r'(headroom recorded in the allocation table\)\.)(?: Allocation probe spreads at the .*?\(report only, round-21 F21-PERF-05\.)?'
    t, n = re.subn(pat_spread, lambda mm: mm.group(1) + spread_seg, t, count=1)
    assert n == 1, 'alloc spread segment'

    # Warm PackIcon.Search (round-21 F21-PERF-07): report-only min-of-3 beside the cold-search bullet.
    _warm_hits = data['net8']['warm_search'][0]
    assert all(data[_l]['warm_search'][0] == _warm_hits for _l in LEGS), 'warm search hit counts diverge'
    warm_seg = (f" Warm `PackIcon.Search` min-of-3 for the same query at the {label} recording ({int(_warm_hits)} hits): "
                f"{f1(data['net8']['warm_search'][1])}/{f1(data['net10']['warm_search'][1])}/{f1(data['net48']['warm_search'][1])} ms per leg (net8/net10/net48, report only, round-21 F21-PERF-07).")
    pat_warm = r'(both are recorded as table rows since round-20 F20-PERF-03\.)(?: Warm `PackIcon\.Search` min-of-3 .*?\(report only, round-21 F21-PERF-07\)\.)?'
    t, n = re.subn(pat_warm, lambda mm: mm.group(1) + warm_seg, t, count=1)
    assert n == 1, 'warm search segment'

    # Coverage sentence: the recording triple is the LAST match (the paragraph
    # also quotes a historical triple first).
    cov_matches = list(re.finditer(r'[\d.]+ % \(net8\.0-windows\), [\d.]+ % \(net10\.0-windows\)\nand [\d.]+ % \(net48\)', t))
    assert cov_matches, 'coverage sentence'
    mm = cov_matches[-1]
    t = t[:mm.start()] + f"{cov[0]:.1f} % (net8.0-windows), {cov[1]:.1f} % (net10.0-windows)\nand {cov[2]:.1f} % (net48)" + t[mm.end():]

    # Test-count sentence: counts read from the pinned test-name lists.
    def count_names(rel):
        lines_n = (ROOT / rel).read_text(encoding='utf-8-sig').splitlines()
        return len([l for l in lines_n if l.strip()])

    counts = [count_names(f'.github/test-names/test-results-{l}.txt') for l in LEGS]
    logic_count = count_names('.github/test-names/test-results-logic.txt')
    short_label = re.sub(r' harvest CI run$', '', label)
    cnt_matches = list(re.finditer(r'\(\d+ net8\.0-windows / \d+ net10\.0-windows / \d+ net48 at the [^,]+ recording, '
                                   r'plus the plain-net8\.0 LogicTests suite of \d+ cases', t))
    assert cnt_matches, 'test-count sentence'
    mm = cnt_matches[-1]
    t = t[:mm.start()] + (f"({counts[0]} net8.0-windows / {counts[1]} net10.0-windows / {counts[2]} net48 "
                          f"at {short_label} recording, plus the plain-net8.0 LogicTests suite of {logic_count} cases") + t[mm.end():]

    p.write_bytes(t.encode('utf-8-sig' if bom else 'utf-8'))
    print(f'PERF rewritten from run {args.run} ({label}, {date_str}); cov', cov, 'counts', counts, 'logic', logic_count)


if __name__ == '__main__':
    main()
