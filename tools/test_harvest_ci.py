#!/usr/bin/env python3
"""Unit tests for tools/harvest_ci.py (round-22 F22-QA-09)."""

import contextlib
import importlib.util
import io
import pathlib
import tempfile
import unittest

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
</TestRun>
"""


def write_trx(path, body=TRX):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(body, encoding="utf-8")
    return path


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


class MainTests(unittest.TestCase):
    def _fixture(self, root):
        artifacts = root / "artifacts"
        write_trx(artifacts / "test-results-net10" / "test-results-net10.trx")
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
            self.assertEqual(0, code)
            text = out.getvalue()
            self.assertIn("net10: actual=2 pinned=1 added=1 removed=0", text)
            self.assertIn("+ Zeta.Test", text)
            self.assertIn("'test-results-net10' literal: 1 -> 2", text)
            self.assertIn("perf_rerecord.py --run 42", text)
            self.assertEqual("Alpha.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))

    def test_main_write_names_rewrites_pinned_list(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            artifacts = self._fixture(root)
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", str(artifacts), "--repo-root", str(root), "--write-names"])
            self.assertEqual(0, code)
            self.assertEqual("Alpha.Test\nZeta.Test\n",
                             (root / ".github" / "test-names" / "test-results-net10.txt").read_text(encoding="utf-8"))

    def test_main_missing_trx_fails(self):
        with tempfile.TemporaryDirectory() as tmp:
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = harvest.main(["--artifacts", tmp, "--repo-root", tmp])
            self.assertEqual(2, code)
            self.assertIn("no TRX", out.getvalue())


if __name__ == "__main__":
    unittest.main()
