#!/usr/bin/env python3
"""Unit tests for tools/perf_rerecord.py (round-26 F26-ARCH-05).

The recorder gained module-level formatters and a collect/validate/render split
in round-26 slice 26-D; these tests characterize the current output shape so
the split (and later edits) cannot silently change what a re-record writes.
They run against the repository's own PERF.md and StartupPerformanceTests.cs as
fixtures, mirroring the classifier suite's fixture-clone style.
"""

import importlib.util
import pathlib
import unittest

_spec = importlib.util.spec_from_file_location(
    "perf_rerecord", pathlib.Path(__file__).with_name("perf_rerecord.py"))
rr = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(rr)

ROOT = pathlib.Path(__file__).resolve().parent.parent


def synthetic_data(**overrides):
    d = {
        'icons': 1.0, 'icons_alloc': 0.1,
        'theme': [1.0, 1.0, 1.0], 'theme_alloc': [0.1, 0.1], 'hc_alloc': 0.1,
        'hc_first': 2.0, 'cache_hit': 3.0,
        'window': 0.1, 'ccreate': 1.0, 'cresize': 1.0, 'cards_alloc': 0.1,
        'cards144': 4.0, 'switch': [1.0, 1.0], 'switch_alloc': 0.1,
        'switch_worst': [1.0, 1.0], 'cold_switch': 5.0, 'settheme': [1.0, 1.0],
        'set_reps': [[1.0] * 5, [1.0] * 5], 'pumped_reps': [[1.0] * 5, [1.0] * 5],
        'large_switch': 6.0, 'geo': 1.0, 'show': 1.0, 'large_show': 7.0,
        'tree': 1.0, 'fset': 1.0, 'isearch': 1.0, 'warm_search': [3.0, 8.0],
        'cascade': 1.0, 'fresh': [1.0, 1.0, 1.0, 1.0],
        'fresh_ranges': [0.1, 0.1, 0.1, 0.1], 'spread_max': 0.25,
    }
    d.update(overrides)
    return {'net10': d}


class FormatterTests(unittest.TestCase):
    def test_f1_one_decimal(self):
        self.assertEqual(rr._f1(2.34), '2.3')
        self.assertEqual(rr._f1(2.0), '2.0')

    def test_f1a_sub_one_two_decimals(self):
        self.assertEqual(rr._f1a(0.5), '0.50')
        self.assertEqual(rr._f1a(1.5), '1.5')

    def test_f1ms_sub_millisecond_two_decimals(self):
        self.assertEqual(rr._f1ms(0.5), '0.50')
        self.assertEqual(rr._f1ms(12.34), '12.3')

    def test_hr_multiplication_sign(self):
        self.assertEqual(rr._hr(2.34), '2.3' + chr(215))

    def test_col_reads_every_leg_in_order(self):
        self.assertEqual(rr._col(synthetic_data(icons=9.0), 'icons'), [9.0])


class BudgetConstTests(unittest.TestCase):
    def test_budget_const_strips_underscores(self):
        src = 'private const long IconBudgetMs = 1_234;'
        self.assertEqual(rr.budget_const(src, 'IconBudgetMs'), 1234)

    def test_budget_const_missing_asserts(self):
        with self.assertRaises(AssertionError):
            rr.budget_const('nothing here', 'IconBudgetMs')


class ApplySegmentsTests(unittest.TestCase):
    def test_segments_rewrite_exactly_once_each(self):
        perf = (ROOT / 'docs' / 'PERF.md').read_text(encoding='utf-8-sig')
        t, label, date_str = rr.apply_segments(
            perf, synthetic_data(), 'the test recording', '2026-12-31',
            'a' * 40, 12345678901, 75, pumped_watch=135, watch_state='watch: clear')
        self.assertEqual((label, date_str), ('the test recording', '2026-12-31'))
        for marker in ('first-ever HighContrast', 'first window in a fresh process',
                       "One 144-DPI resize rep", 'Allocation probe spreads at',
                       'Warm `PackIcon.Search` min-of-3', 'SetTheme reps recorded at',
                       'pumped reps recorded at'):
            self.assertEqual(t.count(marker), 1, marker)
        self.assertIn('run `12345678901` (commit `' + 'a' * 40 + '`', t)
        self.assertIn('watch: clear', t)
        self.assertIn('Dark theme builds recorded 1.0 ms and HighContrast 1.0 ms', t)


class ValidateMeasurementsTests(unittest.TestCase):
    def setUp(self):
        self.tests_src = (ROOT / 'tests' / 'Crystal.UI.Tests'
                          / 'StartupPerformanceTests.cs').read_text(encoding='utf-8-sig')

    def test_happy_path_returns_headrooms_and_no_warnings(self):
        H, set_budget, pumped_watch, watch_raised, warnings = \
            rr._validate_measurements(synthetic_data(), self.tests_src)
        self.assertTrue(H['icons'].endswith(chr(215)), H)
        self.assertGreater(set_budget, 0)
        self.assertGreater(pumped_watch, 0)
        self.assertFalse(watch_raised)
        self.assertEqual(warnings, [])

    def test_over_budget_settheme_is_an_offender(self):
        with self.assertRaises(AssertionError) as ctx:
            rr._validate_measurements(synthetic_data(settheme=[10_000.0, 1.0]),
                                      self.tests_src)
        self.assertIn('settheme-net10', str(ctx.exception))

    def test_watch_raises_without_offending(self):
        hot = [[10_000.0, 10_000.0, 1.0, 1.0, 1.0], [1.0] * 5]
        # SetTheme reps over the sub-budget trip the watch (2+ in a direction)
        # but the recorder surfaces them as warnings, not offenders: the pumped
        # minima (switch) stay under budget and settheme values stay low.
        H, _sb, _pw, raised, warnings = rr._validate_measurements(
            synthetic_data(set_reps=hot), self.tests_src)
        self.assertTrue(raised)
        self.assertTrue(any('F24-PERF-01 watch' in w for w in warnings), warnings)


if __name__ == '__main__':
    unittest.main()
