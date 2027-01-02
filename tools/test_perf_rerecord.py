#!/usr/bin/env python3
"""Unit tests for tools/perf_rerecord.py (round-26 F26-ARCH-05).

The recorder gained module-level formatters and a collect/validate/render split
in round-26 slice 26-D; these tests characterize the current output shape so
the split (and later edits) cannot silently change what a re-record writes.
They run against the repository's own PERF.md and StartupPerformanceTests.cs as
fixtures, mirroring the classifier suite's fixture-clone style.
"""

import contextlib
import importlib.util
import io
import json
import re
import pathlib
import shutil
import subprocess
import tempfile
import unittest
import unittest.mock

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
        self.assertEqual((label, date_str), ('the test', '2026-12-31'))
        for marker in ('first-ever HighContrast', 'first window in a fresh process',
                       "One 144-DPI resize rep", 'Allocation probe spreads at',
                       'Warm `PackIcon.Search` min-of-3', 'SetTheme reps recorded at',
                       'pumped reps recorded at'):
            self.assertEqual(t.count(marker), 1, marker)
        self.assertIn('run `12345678901` (commit `' + 'a' * 40 + '`', t)
        self.assertIn('watch: clear', t)
        self.assertIn('Dark theme builds recorded 1.0 ms and HighContrast 1.0 ms', t)

    def test_bare_label_gains_article_once(self):
        # Round-29 F29-PERF-05: a label without its article gains it once, so
        # no segment renders "the the ..." or drops the article.
        perf = (ROOT / 'docs' / 'PERF.md').read_text(encoding='utf-8-sig')
        t, label, _d = rr.apply_segments(
            perf, synthetic_data(), 'snapshot recording', '2026-12-31',
            'a' * 40, 12345678901, 75, pumped_watch=135, watch_state='watch: clear')
        self.assertEqual('the snapshot', label)
        self.assertNotIn('the the snapshot', t)
        self.assertIn('recorded at the snapshot (2026-12-31)', t)
        self.assertIn('at the snapshot recording', t)


class WatchTokenTests(unittest.TestCase):
    def test_watch_token_exactly_one(self):
        # Round-29 F29-PERF-01: the previous-recording watch read parses
        # through the shared exactly-one rule - a duplicated durable phrase
        # reads as no token (unverifiable), never a first-match pick.
        from perf_consts import watch_token
        one = 'durable state round-25 F25-PERF-01: watch: raised'
        self.assertEqual('watch: raised', watch_token(one))
        self.assertIsNone(watch_token(one + '; ' + one))
        self.assertIsNone(watch_token('no token here'))


class ValidateMeasurementsTests(unittest.TestCase):
    def setUp(self):
        self.tests_src = (ROOT / 'tests' / 'Crystal.UI.Tests'
                          / 'StartupPerformanceTests.cs').read_text(encoding='utf-8-sig')

    def test_happy_path_returns_headrooms_and_no_warnings(self):
        H, set_budget, pumped_watch, watch_raised, warnings, _watch_state = \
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
        H, _sb, _pw, raised, warnings, _watch_state = rr._validate_measurements(
            synthetic_data(set_reps=hot), self.tests_src)
        self.assertTrue(raised)
        self.assertTrue(any('F24-PERF-01 watch' in w for w in warnings), warnings)


class CollectCoverageTests(unittest.TestCase):
    def _write_cov(self, artifacts, name, line, branch):
        d = artifacts / 'test-results-net10'
        d.mkdir(parents=True, exist_ok=True)
        (d / name).write_text(f'<coverage line-rate="{line}" branch-rate="{branch}"/>', encoding='utf-8')

    def test_collect_coverage_takes_min_across_duplicates(self):
        # Round-27 F27-PERF-02: duplicate coverage reports must agree within
        # 0.1 and the minimum is transcribed.
        with tempfile.TemporaryDirectory() as tmp:
            artifacts = pathlib.Path(tmp)
            self._write_cov(artifacts, 'coverage-net10.xml', 0.674, 0.465)
            self._write_cov(artifacts, 'coverage-net10-2.xml', 0.673, 0.464)
            cov, branch = rr._collect_coverage(artifacts)
            self.assertAlmostEqual(67.3, cov[0], places=6)
            self.assertAlmostEqual(46.4, branch[0], places=6)

    def test_collect_coverage_disagreement_asserts(self):
        with tempfile.TemporaryDirectory() as tmp:
            artifacts = pathlib.Path(tmp)
            self._write_cov(artifacts, 'coverage-net10.xml', 0.674, 0.465)
            self._write_cov(artifacts, 'coverage-net10-2.xml', 0.600, 0.464)
            with self.assertRaises(AssertionError):
                rr._collect_coverage(artifacts)


class ScenarioTextTests(unittest.TestCase):
    def test_scenario_text_excludes_longer_suffixes(self):
        # Round-27 F27-PERF-02: a file whose suffix merely extends the wanted
        # scenario suffix must not be picked (or make the pick ambiguous).
        with tempfile.TemporaryDirectory() as tmp:
            artifacts = pathlib.Path(tmp)
            d = artifacts / 'test-results-net10'
            d.mkdir(parents=True)
            suffix = rr.SUFFIXES['icons'] if hasattr(rr, 'SUFFIXES') else rr.SUFFIX['icons']
            (d / f'startup-perf-plain-{suffix}.md').write_text('WANT', encoding='utf-8')
            (d / f'startup-perf-plain-{suffix}-extra.md').write_text('NOPE', encoding='utf-8')
            self.assertEqual('WANT', rr.scenario_text(artifacts, 'net10', 'icons'))


class RenderPerfTests(unittest.TestCase):
    def _fixture_root(self, root, perf_text=None):
        (root / 'docs').mkdir(parents=True)
        src_perf = (ROOT / 'docs' / 'PERF.md').read_text(encoding='utf-8-sig') if perf_text is None else perf_text
        (root / 'docs' / 'PERF.md').write_text(src_perf, encoding='utf-8')
        names = root / '.github' / 'test-names'
        names.mkdir(parents=True)
        for leg in ('net10', 'logic'):
            shutil.copyfile(ROOT / '.github' / 'test-names' / f'test-results-{leg}.txt', names / f'test-results-{leg}.txt')
        subprocess.run(['git', 'init', '-q'], cwd=root, check=True)
        subprocess.run(['git', 'add', '-A'], cwd=root, check=True)
        subprocess.run(['git', '-c', 'user.email=t@t', '-c', 'user.name=t', 'commit', '-qm', 'fixture'], cwd=root, check=True)
        return root

    def _render(self, root):
        tests_src = (ROOT / 'tests' / 'Crystal.UI.Tests'
                     / 'StartupPerformanceTests.cs').read_text(encoding='utf-8-sig')
        H, set_budget, pumped_watch, _raised, _w, _watch_state = rr._validate_measurements(synthetic_data(), tests_src)
        with unittest.mock.patch.object(rr, 'ROOT', root):
            return rr._render_perf(synthetic_data(), H, tests_src, [70.0], [50.0],
                                   set_budget, pumped_watch, 'watch: clear',
                                   'the test recording', '2027-01-01', '12345678901')

    def test_render_updates_only_the_anchored_recording_sentence(self):
        # Round-27 F27-PERF-01/02: _render_perf rewrites the anchored
        # coverage+branch recording sentence and the counts sentence, and
        # never the historical 1.10.0 quote.
        with tempfile.TemporaryDirectory() as tmp:
            root = self._fixture_root(pathlib.Path(tmp))
            text, _bom, _p, _label, _date, counts, logic_count = self._render(root)
            self.assertIn('58.0 % (net10.0-windows); the floor was raised', text)
            self.assertIn('70.0 % (net10.0-windows; branch coverage 50.0 %)', text)
            # Round-27 27-C fix (run 53152143245: lists differ [846] != [850]): the
            # counts come from the pinned name lists, so derive them instead of
            # hardcoding totals that move at every harvest.
            net10_count = len((ROOT / '.github' / 'test-names' / 'test-results-net10.txt').read_text(encoding='utf-8').splitlines())
            logic_count_expected = len((ROOT / '.github' / 'test-names' / 'test-results-logic.txt').read_text(encoding='utf-8').splitlines())
            self.assertEqual([net10_count], counts)
            self.assertEqual(logic_count_expected, logic_count)
            self.assertIn(f'({net10_count} net10.0-windows at the test recording, plus the plain-net10.0 LogicTests suite of {logic_count_expected} cases', text)
            self.assertNotRegex(text, r'\bthe the\b')
            self.assertNotIn('recording recording', text)

    def test_render_refuses_duplicate_recording_sentence(self):
        # Round-27 F27-PERF-01: two anchored recording sentences refuse.
        with tempfile.TemporaryDirectory() as tmp:
            perf = (ROOT / 'docs' / 'PERF.md').read_text(encoding='utf-8-sig')
            sentence = re.search(r'[\d.]+ % \(net10\.0-windows; branch coverage [\d.]+ %\)', perf).group(0)
            dup = perf.replace(sentence, sentence + ' ' + sentence, 1)
            root = self._fixture_root(pathlib.Path(tmp), perf_text=dup)
            with self.assertRaises(AssertionError):
                self._render(root)


class CollectTests(unittest.TestCase):
    """Round-28 F28-PERF-07: collect()'s artifact regexes and derivations pinned."""

    def test_collect_synthetic_artifacts(self):
        with tempfile.TemporaryDirectory() as tmp:
            leg_dir = pathlib.Path(tmp) / "test-results-net10"
            leg_dir.mkdir(parents=True)
            texts = {
                'icons': "parsed in 12.5 ms allocated 3.2 MB spread 0.4 MB",
                'theme': ("Light created in 10.0 ms, Dark 11.0 ms, HighContrast 12.0 ms "
                          "Light allocated 1.0 MB Dark allocated 2.0 MB HighContrast allocated 3.0 MB "
                          "first HighContrast build 9.0 ms (report only), cache-hit Light build 8.0 ms spread 0.1 MB"),
                'window': "1.5 ms per window",
                'cards': "created+rendered in 2.0 ms, resized+re-rendered in 3.0 ms allocated 4.0 MB 144-DPI resize rep 2.5 ms",
                'theme-switch': ("Light->Dark 1.0 ms, Dark->Light 2.0 ms allocated 5.0 MB (budget 9 MB), reversed allocated 7.0 MB "
                                 "pumped max-of-reps Light->Dark 1.1 ms, Dark->Light 2.1 ms "
                                 "first-ever switch over the populated window 6.0 ms SetTheme-only 0.5/0.6 ms "
                                 "SetTheme reps Light->Dark [0.1, 0.2, 0.3, 0.4, 0.5] ms, Dark->Light [0.6, 0.7, 0.8, 0.9, 1.0] ms "
                                 "pumped reps Light->Dark [1.0, 1.1, 1.2, 1.3, 1.4] ms, Dark->Light [1.5, 1.6, 1.7, 1.8, 1.9] ms "
                                 "large-shape switch (SetTheme-only, min of 3, report only): 4.4 ms spread 0.9 MB"),
                'first-geometry': "18 sampled kinds in 3.3 ms",
                'show-window': "best 4.4 ms large-shape show (show+layout+render, min of 3, report only): 5.5 ms",
                'treeview-pending': "best 6.6 ms",
                'full-icon-set': "kinds in 7.7 ms",
                'icon-search': "hits in 8.8 ms warm search (report only): 12 hits in 9.9 ms",
                'treeview-cascade': "best 10.1 ms",
                'fresh-process': ("icons 1.0 ms, theme 2.0 ms, show 3.0 ms, total 6.0 ms "
                                  "ranges over 3 cold spawns: icons 1.1 ms, theme 2.2 ms, show 3.3 ms, total 6.6 ms"),
            }
            for suffix, body in texts.items():
                (leg_dir / f"startup-perf-x-{suffix}.md").write_text(body, encoding="utf-8")
            with contextlib.redirect_stdout(io.StringIO()):
                data = rr.collect(pathlib.Path(tmp))
            d = data["net10"]
            self.assertEqual(12.5, d["icons"])
            self.assertEqual([10.0, 11.0, 12.0], d["theme"])
            self.assertEqual(7.0, d["switch_alloc"])  # max of the two directions
            self.assertEqual(0.9, d["spread_max"])
            self.assertEqual([[0.1, 0.2, 0.3, 0.4, 0.5], [0.6, 0.7, 0.8, 0.9, 1.0]], d["set_reps"])
            self.assertEqual([12.0, 9.9], d["warm_search"])
            self.assertEqual([1.0, 2.0, 3.0, 6.0], d["fresh"])
            self.assertEqual(4.4, d["large_switch"])
            # Round-29 F29-PERF-04: the whole collected dict is pinned - a
            # dropped or renamed measurement fails here, not downstream.
            self.assertEqual({
                'icons': 12.5, 'icons_alloc': 3.2, 'theme': [10.0, 11.0, 12.0],
                'theme_alloc': [1.0, 2.0], 'hc_alloc': 3.0, 'hc_first': 9.0,
                'cache_hit': 8.0, 'window': 1.5, 'ccreate': 2.0, 'cresize': 3.0,
                'cards_alloc': 4.0, 'cards144': 2.5, 'switch': [1.0, 2.0],
                'switch_alloc': 7.0, 'switch_worst': [1.1, 2.1], 'cold_switch': 6.0,
                'settheme': [0.5, 0.6],
                'set_reps': [[0.1, 0.2, 0.3, 0.4, 0.5], [0.6, 0.7, 0.8, 0.9, 1.0]],
                'pumped_reps': [[1.0, 1.1, 1.2, 1.3, 1.4], [1.5, 1.6, 1.7, 1.8, 1.9]],
                'large_switch': 4.4, 'geo': 3.3, 'show': 4.4, 'large_show': 5.5,
                'tree': 6.6, 'fset': 7.7, 'isearch': 8.8, 'warm_search': [12.0, 9.9],
                'cascade': 10.1, 'fresh': [1.0, 2.0, 3.0, 6.0],
                'fresh_ranges': [1.1, 2.2, 3.3, 6.6], 'spread_max': 0.9,
            }, d)


class ProbeRunTests(unittest.TestCase):
    """Round-28 F28-OPS-04: the standalone PERF probe (round-27 F27-OPS-01) is pinned."""

    def _head(self):
        return subprocess.run(["git", "rev-parse", "HEAD"], cwd=ROOT, capture_output=True, text=True).stdout.strip()

    def _fake_run(self, payload, head_sha, error=None):
        def run(args, **kw):
            if args and args[0] == "gh":
                if error is not None:
                    raise error
                return subprocess.CompletedProcess(args, 0, stdout=json.dumps(payload), stderr="")
            return subprocess.CompletedProcess(args, 0, stdout=head_sha + "\n", stderr="")
        return run

    def test_probe_accepts_ci_run_at_head(self):
        head = self._head()
        with unittest.mock.patch.object(subprocess, "run", self._fake_run({"databaseId": 12345678901, "workflowName": "CI", "headSha": head, "createdAt": "2027-01-02T03:04:05Z", "jobs": [{"name": "Test (net10.0-windows)", "conclusion": "success"}]}, head)):
            self.assertEqual("2027-01-02", rr._probe_run(12345678901))

    def test_probe_refuses_missing_created_at(self):
        # Round-29 F29-DOCS-02: without a usable createdAt the recording date
        # cannot derive from the cited run, so the probe refuses.
        head = self._head()
        with unittest.mock.patch.object(subprocess, "run", self._fake_run({"databaseId": 12345678901, "workflowName": "CI", "headSha": head, "jobs": [{"name": "Test (net10.0-windows)", "conclusion": "success"}]}, head)):
            with self.assertRaises(SystemExit) as ctx:
                rr._probe_run(12345678901)
        self.assertIn("createdAt", str(ctx.exception))

    def test_probe_refuses_non_ci_run(self):
        head = self._head()
        with unittest.mock.patch.object(subprocess, "run", self._fake_run({"workflowName": "CodeQL", "headSha": head}, head)):
            with self.assertRaises(SystemExit) as ctx:
                rr._probe_run(12345678901)
        self.assertIn("not a CI run", str(ctx.exception))

    def test_probe_refuses_sha_mismatch(self):
        head = self._head()
        with unittest.mock.patch.object(subprocess, "run", self._fake_run({"databaseId": 12345678901, "workflowName": "CI", "headSha": "0" * 40, "jobs": [{"name": "Test (net10.0-windows)", "conclusion": "success"}]}, head)):
            with self.assertRaises(SystemExit) as ctx:
                rr._probe_run(12345678901)
        self.assertIn("headSha", str(ctx.exception))

    def test_probe_refuses_wrong_database_id(self):
        head = self._head()
        with unittest.mock.patch.object(subprocess, "run", self._fake_run({"databaseId": 99999999999, "workflowName": "CI", "headSha": head, "jobs": [{"name": "Test (net10.0-windows)", "conclusion": "success"}]}, head)):
            with self.assertRaises(SystemExit) as ctx:
                rr._probe_run(12345678901)
        self.assertIn("databaseId", str(ctx.exception))

    def test_probe_refuses_failed_test_job(self):
        head = self._head()
        with unittest.mock.patch.object(subprocess, "run", self._fake_run({"databaseId": 12345678901, "workflowName": "CI", "headSha": head, "jobs": [{"name": "Test (net10.0-windows)", "conclusion": "failure"}]}, head)):
            with self.assertRaises(SystemExit) as ctx:
                rr._probe_run(12345678901)
        self.assertIn("Test jobs", str(ctx.exception))

    def test_probe_missing_gh_guidance(self):
        head = self._head()
        with unittest.mock.patch.object(subprocess, "run", self._fake_run({}, head, error=OSError("no gh"))):
            with self.assertRaises(SystemExit) as ctx:
                rr._probe_run(12345678901)
        self.assertIn("gh not found on PATH", str(ctx.exception))


class PerfConstsTests(unittest.TestCase):
    """Round-28 F28-PERF-03/09: the shared anchored parsers read the real sources."""

    def test_property_parsers_and_tree_shape_read_real_sources(self):
        startup = (ROOT / 'tests' / 'Crystal.UI.Tests' / 'StartupPerformanceTests.cs').read_text(encoding='utf-8-sig')
        self.assertEqual(350, rr.perf_consts.property_budget_const(startup, 'ThemeBudgetMs'))
        self.assertEqual(4, rr.perf_consts.window_ceiling_divisor(startup))
        self.assertEqual((610, 61), rr.perf_consts.tree_shape(startup))
        self.assertEqual(1.0, rr.perf_consts.window_floor_ms(startup))

    def test_property_parser_refuses_duplicate(self):
        with self.assertRaises(rr.perf_consts.PerfConstError):
            rr.perf_consts.property_budget_const('static long ThemeBudgetMs => 350; ThemeBudgetMs => 350;', 'ThemeBudgetMs')


if __name__ == '__main__':
    unittest.main()
