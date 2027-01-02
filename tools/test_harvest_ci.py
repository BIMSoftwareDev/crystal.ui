#!/usr/bin/env python3
"""Unit tests for tools/harvest_ci.py (round-22 F22-QA-09, round-23 F23-QA-04)."""

import contextlib
import importlib.util
import io
import os
import json
import pathlib
import subprocess
import sys
import tempfile
import unittest
import unittest.mock

_spec = importlib.util.spec_from_file_location(
    "harvest_ci", pathlib.Path(__file__).with_name("harvest_ci.py"))
harvest = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(harvest)

TRX = """<?xml version="1.0" encoding="utf-8"?>
<TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
  <Results>
    <UnitTestResult testName="Zeta.Test" />
    <UnitTestResult testName="Alpha.Test" />
    <UnitTestResult testName="Alpha.Test" />
  </Results>
  <ResultSummary><Counters total="3" executed="3" /></ResultSummary>
</TestRun>
"""


def write_trx(path, body=TRX):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(body, encoding="utf-8")
    return path


def write_clean_trx(path):
    # Round-27 F27-QA-06: main() refuses duplicate testName rows, so the MainTests
    # fixtures use a TRX without the deliberate duplicate the ExtractTests keep.
    return write_trx(path, TRX.replace('    <UnitTestResult testName="Alpha.Test" />\n', "", 1).replace('total="3"', 'total="2"'))


class ExtractTests(unittest.TestCase):
    def test_extract_test_names_sorted_distinct(self):
        with tempfile.TemporaryDirectory() as tmp:
            trx = write_trx(pathlib.Path(tmp) / "x.trx")
            self.assertEqual(["Alpha.Test", "Zeta.Test"], harvest.extract_test_names(trx))

    def test_diff_names(self):
        added, removed = harvest.diff_names(["A", "B"], ["B", "C"])
        self.assertEqual(["C"], added)
        self.assertEqual(["A"], removed)

    def test_ci_total(self):
        text = "'test-results-net10' = 795\n'test-results-logic' = 9\n"
        self.assertEqual(795, harvest.ci_total(text, "net10"))
        self.assertIsNone(harvest.ci_total(text, "net48"))

    def test_trx_problems_counters_mismatch(self):
        # Round-27 F27-QA-06: a Counters total disagreeing with the row count refuses.
        with tempfile.TemporaryDirectory() as tmp:
            trx = write_trx(pathlib.Path(tmp) / "x.trx",
                            '<?xml version="1.0"?><TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">'
                            '<Results><UnitTestResult testName="A.Test" /><UnitTestResult testName="B.Test" /></Results>'
                            '<ResultSummary><Counters total="5" executed="2" /></ResultSummary></TestRun>')
            problems = harvest.trx_problems(trx)
            self.assertEqual(1, len(problems))
            self.assertIn("Counters total=5", problems[0])

    def test_trx_problems_missing_counters(self):
        # Round-28 F28-QA-01: no Counters element (truncated TRX shape) refuses.
        with tempfile.TemporaryDirectory() as tmp:
            trx = write_trx(pathlib.Path(tmp) / "x.trx",
                            '<?xml version="1.0"?><TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">'
                            '<Results><UnitTestResult testName="A.Test" /></Results></TestRun>')
            problems = harvest.trx_problems(trx)
            self.assertEqual(1, len(problems))
            self.assertIn("exactly one Counters element, found 0", problems[0])

    def test_trx_problems_multiple_counters(self):
        # Round-28 F28-QA-01: two Counters elements refuse (never last-one-wins).
        with tempfile.TemporaryDirectory() as tmp:
            trx = write_trx(pathlib.Path(tmp) / "x.trx",
                            '<?xml version="1.0"?><TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">'
                            '<Results><UnitTestResult testName="A.Test" /></Results>'
                            '<ResultSummary><Counters total="1" /></ResultSummary>'
                            '<ResultSummary><Counters total="1" /></ResultSummary></TestRun>')
            problems = harvest.trx_problems(trx)
            self.assertEqual(1, len(problems))
            self.assertIn("exactly one Counters element, found 2", problems[0])

    def test_trx_problems_duplicate_names(self):
        with tempfile.TemporaryDirectory() as tmp:
            trx = write_trx(pathlib.Path(tmp) / "x.trx")
            problems = harvest.trx_problems(trx)
            self.assertEqual(1, len(problems))
            self.assertIn("duplicates: Alpha.Test", problems[0])


class SnapshotTests(unittest.TestCase):
    def test_copy_snapshot_normalizes_and_keeps_dest_bom(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            source = root / "actual.txt"
            source.write_bytes(b"\xef\xbb\xbfline1\r\nline2\rline3\n")
            plain = root / "snap.txt"
            plain.write_bytes(b"old\n")
            harvest.copy_snapshot(source, plain)
            self.assertEqual(b"line1\nline2\nline3\n", plain.read_bytes())

            bombed = root / "snap-bom.txt"
            bombed.write_bytes(b"\xef\xbb\xbfold\n")
            harvest.copy_snapshot(source, bombed)
            self.assertEqual(b"\xef\xbb\xbfline1\nline2\nline3\n", bombed.read_bytes())

    def test_find_snapshot_actual_prefers_net10(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            (root / "a").mkdir()
            (root / "a" / "PublicApi.snapshot.actual-net8.txt").write_text("x", encoding="utf-8")
            (root / "b").mkdir()
            want = root / "b" / "PublicApi.snapshot.actual-net10.txt"
            want.write_text("x", encoding="utf-8")
            self.assertEqual(want, harvest.find_snapshot_actual(root))

    def test_find_snapshot_actual_ignores_non_net10_only(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            (root / "a").mkdir()
            (root / "a" / "PublicApi.snapshot.actual-net8.txt").write_text("x", encoding="utf-8")
            self.assertIsNone(harvest.find_snapshot_actual(root))


class MainTests(unittest.TestCase):
    def test_find_snapshot_actual_refuses_multiple(self):
        # Round-29 F29-QA-02: two net10 snapshot actuals refuse instead of a
        # silent first pick - both candidates are named.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            (root / "a").mkdir()
            (root / "b").mkdir()
            (root / "a" / "PublicApi.snapshot.actual-net10.txt").write_text("x", encoding="utf-8")
            (root / "b" / "PublicApi.snapshot.actual-net10.txt").write_text("y", encoding="utf-8")
            with self.assertRaises(ValueError) as ctx:
                harvest.find_snapshot_actual(root)
            self.assertIn("refusing to pick one", str(ctx.exception))
            self.assertIn("a", str(ctx.exception))
            self.assertIn("b", str(ctx.exception))

    def test_main_multiple_snapshot_actuals_refused_before_writes(self):
        # Round-29 F29-QA-02: the snapshot selection runs in main's preflight,
        # before any report or write - the committed snapshot and both pins
        # stay byte-identical after the refusal.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            sub = artifacts / "second"
            sub.mkdir(parents=True)
            (artifacts / "PublicApi.snapshot.actual-net10.txt").write_text("one\n", encoding="utf-8")
            (sub / "PublicApi.snapshot.actual-net10.txt").write_text("two\n", encoding="utf-8")
            snap = root / "tests" / "Crystal.UI.Tests" / "PublicApi.snapshot.txt"
            snap.parent.mkdir(parents=True)
            snap.write_text("committed\n", encoding="utf-8")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--write-names", "--copy-snapshot"])
            self.assertEqual(2, code)
            self.assertIn("refusing to pick one", out.getvalue())
            self.assertEqual("committed\n", snap.read_text(encoding="utf-8"))
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))

    def _fixture(self, root):
        artifacts = root / "artifacts"
        write_clean_trx(artifacts / "test-results-net10" / "test-results-net10.trx")
        names = root / ".github" / "test-names"
        names.mkdir(parents=True)
        (names / "test-results-net10.txt").write_text("Alpha.Test\n", encoding="utf-8")
        ci = root / ".github" / "workflows"
        ci.mkdir(parents=True)
        (ci / "ci.yml").write_text("'test-results-net10' = 1\n", encoding="utf-8")
        return artifacts

    def test_main_dry_run_reports_without_writing(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--run", "42"])
            # Round-23 F23-QA-04: a pin diff in check mode exits 2 (was 0).
            self.assertEqual(2, code)
            self.assertIn("rerun with --write-names", out.getvalue())
            text = out.getvalue()
            self.assertIn("net10: actual=2 pinned=1 added=1 removed=0", text)
            self.assertIn("+ Zeta.Test", text)
            self.assertIn("'test-results-net10' literal: 1 -> 2", text)
            # Round-27 F27-OPS-01: an unverified --run prints no PERF hint.
            self.assertNotIn("perf_rerecord.py --run 42", text)
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))

    def test_main_write_names_rewrites_pinned_list(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            # Round-23 F23-QA-04: --write-names requires a LogicTests TRX.
            write_clean_trx(artifacts / "test-results-logic" / "test-results-logic.trx")
            (root / ".github" / "test-names" / "test-results-logic.txt").write_text("Alpha.Test\nZeta.Test\n", encoding="utf-8")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--write-names"])
            self.assertEqual(0, code)
            self.assertEqual("Alpha.Test\nZeta.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))

    def test_main_write_names_without_logic_trx_fails(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--write-names"])
            self.assertEqual(2, code)
            self.assertIn("needs a LogicTests TRX", out.getvalue())
            # Fail-closed before any write: the net10 pin is untouched.
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))

    def test_main_duplicate_trx_refused_before_writes(self):
        # Round-27 F27-QA-06: the deliberate-duplicate TRX refuses in main() before
        # any report or pin write, instead of collapsing silently into the pin.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            write_trx(artifacts / "test-results-net10" / "test-results-net10.trx")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--write-names"])
            self.assertEqual(2, code)
            self.assertIn("duplicates: Alpha.Test", out.getvalue())
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))

    def test_main_logic_trx_corrupt_refused_before_writes(self):
        # Round-28 F28-QA-01: a corrupt LogicTests TRX refuses before the net10 pin
        # write - both pins and the ci.yml literal stay byte-identical.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            write_trx(artifacts / "test-results-logic" / "test-results-logic.trx")
            (root / ".github" / "test-names" / "test-results-logic.txt").write_text("Alpha.Test\n", encoding="utf-8")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--write-names"])
            self.assertEqual(2, code)
            self.assertIn("duplicates: Alpha.Test", out.getvalue())
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-logic.txt").read_text(encoding="utf-8"))
            self.assertEqual("'test-results-net10' = 1\n",
                             (root / ".github" / "workflows" / "ci.yml").read_text(encoding="utf-8"))

    def test_main_golden_refusal_leaves_pins_untouched(self):
        # Round-28 F28-QA-01: the goldens preflight fires before any names/snapshot
        # write, so a golden refusal leaves both pins byte-identical.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            write_clean_trx(artifacts / "test-results-logic" / "test-results-logic.trx")
            (root / ".github" / "test-names" / "test-results-logic.txt").write_text("Alpha.Test\nZeta.Test\n", encoding="utf-8")
            golden = artifacts / "actual-goldens" / "views" / "home.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            inv = root / "tests" / "Crystal.UI.Tests" / "BaselineInventoryTests.cs"
            inv.parent.mkdir(parents=True)
            inv.write_text('private static readonly Dictionary<string, int> PinnedCounts = new(StringComparer.Ordinal)\n'
                           '    {\n        [""] = 2,\n    };\n', encoding="utf-8")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--write-names", "--copy-goldens"])
            self.assertEqual(2, code)
            self.assertIn("cannot parse parity pairs", out.getvalue())
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))
            self.assertEqual("'test-results-net10' = 1\n",
                             (root / ".github" / "workflows" / "ci.yml").read_text(encoding="utf-8"))

    def test_main_copy_goldens_missing_actuals_fails(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--copy-goldens"])
            self.assertEqual(2, code)
            self.assertIn("no actual-goldens", out.getvalue())

    def test_main_copy_goldens_pinned_mismatch_fails(self):
        # Round-25 F25-QA-02: on-disk vs PinnedCounts mismatch exits 2 (was print-only);
        # baselines and parity copies are reported separately.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            golden = artifacts / "actual-goldens" / "views" / "home.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            inv = root / "tests" / "Crystal.UI.Tests" / "BaselineInventoryTests.cs"
            inv.parent.mkdir(parents=True)
            inv.write_text('private static readonly Dictionary<string, int> PinnedCounts = new(StringComparer.Ordinal)\n'
                           '    {\n        [""] = 2,\n    };\n', encoding="utf-8")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--copy-goldens"])
            self.assertEqual(2, code)
            self.assertIn("cannot parse parity pairs", out.getvalue())
            self.assertFalse((root / "tests" / "Crystal.UI.Tests" / "VisualBaselines" / "views" / "home.png").exists())

    def test_main_copy_goldens_unparseable_pin_refused_before_writes(self):
        # Round-26 F26-QA-01: pinned=None refuses the harvest before any byte is copied.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            golden = artifacts / "actual-goldens" / "views" / "home.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--copy-goldens"])
            self.assertEqual(2, code)
            self.assertIn("cannot parse PinnedCounts", out.getvalue())
            self.assertFalse((root / "tests" / "Crystal.UI.Tests" / "VisualBaselines" / "views" / "home.png").exists())

    def test_main_copy_goldens_missing_parity_preflighted(self):
        # Round-26 F26-QA-01: a missing parity golden fails before any baseline write.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            golden = artifacts / "actual-goldens" / "views" / "home.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            inv = root / "tests" / "Crystal.UI.Tests" / "BaselineInventoryTests.cs"
            inv.parent.mkdir(parents=True)
            inv.write_text('private static readonly Dictionary<string, int> PinnedCounts = new(StringComparer.Ordinal)\n'
                           '    {\n        [""] = 1,\n    };\n', encoding="utf-8")
            parity_src = root / "tests" / "Crystal.UI.LogicTests" / "ReadmeScreenshotParityTests.cs"
            parity_src.parent.mkdir(parents=True, exist_ok=True)
            parity_src.write_text('("docs/3.png", "tests/Crystal.UI.Tests/VisualBaselines/views/card.png")\n', encoding="utf-8")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--copy-goldens"])
            self.assertEqual(2, code)
            self.assertIn("parity goldens not refreshed", out.getvalue())
            self.assertFalse((root / "tests" / "Crystal.UI.Tests" / "VisualBaselines" / "views" / "home.png").exists())

    def test_main_missing_trx_fails(self):
        with tempfile.TemporaryDirectory() as tmp:
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", tmp, "--repo-root", tmp])
            self.assertEqual(2, code)
            self.assertIn("no TRX", out.getvalue())


class GoldenCopyTests(unittest.TestCase):
    def test_find_trx_refuses_multiple_candidates(self):
        # Round-28 F28-QA-01 (supersedes the round-24 first-pick warning): refuse.
        with tempfile.TemporaryDirectory() as tmp:
            leg = pathlib.Path(tmp) / "test-results-net10"
            leg.mkdir()
            (leg / "b.trx").write_text("<x/>", encoding="utf-8")
            (leg / "a.trx").write_text("<x/>", encoding="utf-8")
            with self.assertRaises(ValueError) as ctx:
                harvest.find_trx(tmp, "net10")
            self.assertIn("refusing to pick one", str(ctx.exception))

    def test_plan_goldens_selective_zero_refused(self):
        # Round-28 F28-QA-01: a selective harvest matching nothing refuses in planning.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = root / "artifacts"
            golden = artifacts / "actual-goldens" / "views" / "home.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            parity = root / "tests" / "Crystal.UI.LogicTests" / "ReadmeScreenshotParityTests.cs"
            parity.parent.mkdir(parents=True)
            parity.write_text('("docs/1.png", "tests/Crystal.UI.Tests/VisualBaselines/views/home.png"),\n', encoding="utf-8")
            out_root = root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
            with self.assertRaises(ValueError) as ctx:
                harvest._plan_goldens(artifacts, out_root, root, substrs=["nomatch"])
            self.assertIn("matched zero baselines", str(ctx.exception))

    def test_copy_goldens_missing_parity_golden_raises(self):
        # Round-24 F24-QA-03: a parity pair whose golden the artifact did not refresh fails closed.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = root / "artifacts"
            golden = artifacts / "actual-goldens" / "views" / "other.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            parity = root / "tests" / "Crystal.UI.LogicTests" / "ReadmeScreenshotParityTests.cs"
            parity.parent.mkdir(parents=True)
            parity.write_text('("docs/1.png", "tests/Crystal.UI.Tests/VisualBaselines/views/home.png"),\n', encoding="utf-8")
            out_root = root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
            with self.assertRaises(ValueError):
                harvest.copy_goldens(artifacts, out_root, root)

    def test_copy_goldens_empty_parity_refused(self):
        # Round-27 F27-QA-06: no parseable parity pair refuses fail-closed, no writes.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = root / "artifacts"
            golden = artifacts / "actual-goldens" / "views" / "home.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            out_root = root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
            with self.assertRaises(ValueError) as ctx:
                harvest.copy_goldens(artifacts, out_root, root)
            self.assertIn("cannot parse parity pairs", str(ctx.exception))
            self.assertFalse((out_root / "views" / "home.png").exists())

    def test_copy_goldens_extra_png_preflight_refused_before_writes(self):
        # Round-27 F27-QA-06: an artifact PNG outside the pinned folder counts
        # refuses before any byte is written (dest tree unchanged).
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = root / "artifacts"
            for name in ("home", "extra"):
                golden = artifacts / "actual-goldens" / "views" / f"{name}.actual.png"
                golden.parent.mkdir(parents=True, exist_ok=True)
                golden.write_bytes(b"PNGDATA")
            parity = root / "tests" / "Crystal.UI.LogicTests" / "ReadmeScreenshotParityTests.cs"
            parity.parent.mkdir(parents=True)
            parity.write_text('("docs/1.png", "tests/Crystal.UI.Tests/VisualBaselines/views/home.png"),\n', encoding="utf-8")
            inv = root / "tests" / "Crystal.UI.Tests" / "BaselineInventoryTests.cs"
            inv.parent.mkdir(parents=True, exist_ok=True)
            inv.write_text('private static readonly Dictionary<string, int> PinnedCounts = new(StringComparer.Ordinal)\n'
                           '    {\n        ["views"] = 1,\n    };\n', encoding="utf-8")
            out_root = root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
            with self.assertRaises(ValueError) as ctx:
                harvest.copy_goldens(artifacts, out_root, root)
            self.assertIn("projected golden counts differ", str(ctx.exception))
            self.assertFalse((out_root / "views" / "home.png").exists())

    def test_copy_goldens_selective_copies_subset_and_reports_skipped(self):
        # Round-27 F27-QA-06: substrs copy only matching pockets; a differing
        # filtered-out actual is reported skipped and its baseline untouched.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = root / "artifacts"
            home = artifacts / "actual-goldens" / "views" / "home.actual.png"
            home.parent.mkdir(parents=True)
            home.write_bytes(b"NEW")
            inp = artifacts / "actual-goldens" / "views" / "input.actual.png"
            inp.write_bytes(b"NEWINPUT")
            parity = root / "tests" / "Crystal.UI.LogicTests" / "ReadmeScreenshotParityTests.cs"
            parity.parent.mkdir(parents=True)
            parity.write_text('("docs/1.png", "tests/Crystal.UI.Tests/VisualBaselines/views/home.png"),\n', encoding="utf-8")
            out_root = root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
            (out_root / "views").mkdir(parents=True)
            (out_root / "views" / "input.png").write_bytes(b"OLDINPUT")
            baselines, parity_copied, skipped = harvest.copy_goldens(artifacts, out_root, root, substrs=["home"])
            self.assertEqual(b"NEW", (out_root / "views" / "home.png").read_bytes())
            self.assertEqual(b"OLDINPUT", (out_root / "views" / "input.png").read_bytes())
            self.assertEqual([pathlib.Path("views/input.png")], skipped)
            self.assertEqual(1, len(baselines))
            self.assertEqual(1, len(parity_copied))

    def test_pinned_golden_total_sums_pinned_counts(self):
        # Round-24 F24-QA-03: the pinned topology total is read from BaselineInventoryTests.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            path = root / "tests" / "Crystal.UI.Tests" / "BaselineInventoryTests.cs"
            path.parent.mkdir(parents=True)
            path.write_text('private static readonly Dictionary<string, int> PinnedCounts = new(StringComparer.Ordinal)\n'
                            '    {\n        [""] = 25, ["views"] = 30, ["shell"] = 2,\n    };\n', encoding="utf-8")
            self.assertEqual(57, harvest.pinned_golden_total(root))

    def test_copy_goldens_copies_baselines_and_docs_parity(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = root / "artifacts"
            golden = artifacts / "actual-goldens" / "views" / "home.actual.png"
            golden.parent.mkdir(parents=True)
            golden.write_bytes(b"PNGDATA")
            parity = root / "tests" / "Crystal.UI.LogicTests" / "ReadmeScreenshotParityTests.cs"
            parity.parent.mkdir(parents=True)
            parity.write_text('("docs/1.png", "tests/Crystal.UI.Tests/VisualBaselines/views/home.png"),\n', encoding="utf-8")
            out_root = root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
            baselines, parity, skipped = harvest.copy_goldens(artifacts, out_root, root)
            self.assertEqual(b"PNGDATA", (out_root / "views" / "home.png").read_bytes())
            self.assertEqual(b"PNGDATA", (root / "docs" / "1.png").read_bytes())
            self.assertEqual(1, len(baselines))
            self.assertEqual(1, len(parity))
            self.assertEqual([], skipped)


class DownloadLegTests(unittest.TestCase):
    def _fake_run(self, workflow, sha, calls):
        def fake(cmd, **kwargs):
            calls.append(list(cmd))
            if cmd[1:3] == ["run", "view"]:
                return subprocess.CompletedProcess(cmd, 0, stdout=json.dumps(
                    {"workflowName": workflow, "headSha": sha}), stderr="")
            return subprocess.CompletedProcess(cmd, 0, stdout="", stderr="")
        return fake

    def test_codeql_run_refused_before_download(self):
        # Round-26 F26-OPS-01: a same-SHA CodeQL run fails with guidance, no download.
        calls = []
        with tempfile.TemporaryDirectory() as tmp:
            with unittest.mock.patch.object(harvest.subprocess, "run", self._fake_run("CodeQL", "abc123", calls)):
                with self.assertRaises(SystemExit) as cm:
                    harvest.download_leg("999", tmp, "BIMSoftwareDev/crystal.ui", "abc123")
            self.assertIn("not a CI run", str(cm.exception))
            self.assertEqual(1, len(calls))

    def test_ci_run_sha_mismatch_refused(self):
        calls = []
        with tempfile.TemporaryDirectory() as tmp:
            with unittest.mock.patch.object(harvest.subprocess, "run", self._fake_run("CI", "def456", calls)):
                with self.assertRaises(SystemExit) as cm:
                    harvest.download_leg("999", tmp, "BIMSoftwareDev/crystal.ui", "abc123")
            self.assertIn("headSha", str(cm.exception))
            self.assertEqual(1, len(calls))

    def test_ci_run_downloads_after_probe(self):
        calls = []
        with tempfile.TemporaryDirectory() as tmp:
            with unittest.mock.patch.object(harvest.subprocess, "run", self._fake_run("CI", "abc123", calls)):
                harvest.download_leg("999", tmp, "BIMSoftwareDev/crystal.ui", "abc123")
            self.assertEqual(2, len(calls))
            self.assertEqual(["run", "download"], calls[1][1:3])

class HarvestRunIdentityTests(unittest.TestCase):
    # Round-27 F27-OPS-01: run-identity probing on the residual paths.
    def test_download_leg_refuses_without_expected_sha(self):
        with self.assertRaises(SystemExit) as ctx:
            harvest.download_leg(123, 'artifacts', None, None)
        self.assertIn('expected HEAD SHA', str(ctx.exception))

    def test_download_leg_missing_gh_guidance(self):
        with unittest.mock.patch.dict(os.environ, {'PATH': ''}):
            with self.assertRaises(SystemExit) as ctx:
                harvest.download_leg(123, 'artifacts', None, 'abc123')
        self.assertIn('gh not found', str(ctx.exception))

    def test_main_download_refuses_unresolvable_head(self):
        with tempfile.TemporaryDirectory() as tmp:
            result = subprocess.run([sys.executable, harvest.__file__, '--download', '--run', '123', '--repo-root', tmp],
                                    cwd=tmp, capture_output=True, text=True, timeout=60)
            self.assertEqual(result.returncode, 2, result.stdout + result.stderr)
            self.assertIn('cannot resolve HEAD', result.stdout + result.stderr)

    def test_unverified_run_prints_no_perf_hint(self):
        with tempfile.TemporaryDirectory() as tmp:
            result = subprocess.run([sys.executable, harvest.__file__, '--run', '999', '--artifacts', tmp, '--repo-root', tmp],
                                    cwd=tmp, capture_output=True, text=True, timeout=60)
            self.assertEqual(result.returncode, 2, result.stdout + result.stderr)
            self.assertNotIn('PERF re-record', result.stdout + result.stderr)

if __name__ == "__main__":
    unittest.main()