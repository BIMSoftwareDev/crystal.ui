#!/usr/bin/env python3
"""Unit tests for the release snapshot classifier in tools/bump_version.py (F15-PM-01/02).

Synthetic old/new snapshot pairs pin the classification contract: removals, header
token changes, and interface/abstract member additions are breaking; pure [Obsolete]
transitions are not (they are counted for the Deprecated-entry requirement), and a
pure interface addition stays legal.

Run: python3 tools/test_bump_version.py   (CI: the pwsh-parse job in ci.yml)
"""
from __future__ import annotations

import datetime
import pathlib
import sys
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

import bump_version as bv


def snap(*blocks: str) -> str:
    return "\n".join(blocks) + "\n"


BASE = snap(
    "type Ns.Widget :: class | base Ns.Base | implements Ns.IFoo",
    "  method System.Void Draw()",
    "  prop System.Boolean Enabled { get; set; }",
    "  field static readonly System.Int32 Count = 0",
    "type Ns.IFoo :: interface abstract",
    "  method System.Void Foo()",
    "type Ns.Base :: class abstract",
    "  method System.Void Hook()",
    "type Ns.Mode :: enum : int sealed",
    "  field const Ns.Mode Fast = 1",
)


class ClassifyTests(unittest.TestCase):
    def classify(self, new_text: str, old_text: str = BASE) -> dict:
        return bv.classify_snapshot_diff(old_text, new_text)

    def variant(self, old_line: str, new_line: str, text: str = BASE) -> str:
        self.assertEqual(text.count(old_line), 1, old_line)
        return text.replace(old_line, new_line, 1)

    def test_identical_is_clean(self):
        result = self.classify(BASE)
        self.assertFalse(result["breaking"])
        self.assertEqual(result["removed_names"], [])
        self.assertEqual(result["deprecated_transitions"], 0)

    def test_member_removal_is_breaking_and_named(self):
        result = self.classify(self.variant("  method System.Void Draw()\n", ""))
        self.assertTrue(result["breaking"])
        self.assertIn("Draw", result["removed_names"])

    def test_property_removal_is_breaking_and_named(self):
        result = self.classify(self.variant("  prop System.Boolean Enabled { get; set; }\n", ""))
        self.assertTrue(result["breaking"])
        self.assertIn("Enabled", result["removed_names"])

    def test_sealing_is_breaking(self):
        result = self.classify(self.variant(":: class | base Ns.Base", ":: class sealed | base Ns.Base"))
        self.assertTrue(result["breaking"])
        self.assertIn("Ns.Widget", result["sealed"])

    def test_base_change_is_breaking(self):
        result = self.classify(self.variant("base Ns.Base", "base Ns.OtherBase"))
        self.assertTrue(result["breaking"])

    def test_interface_dropped_is_breaking(self):
        result = self.classify(self.variant("implements Ns.IFoo", "implements Ns.IBar"))
        self.assertTrue(result["breaking"])

    def test_pure_interface_addition_is_clean(self):
        result = self.classify(self.variant("implements Ns.IFoo", "implements Ns.IFoo, Ns.IBar"))
        self.assertFalse(result["breaking"], result["reasons"])

    def test_abstractizing_is_breaking(self):
        result = self.classify(self.variant(":: class | base Ns.Base", ":: class abstract | base Ns.Base"))
        self.assertTrue(result["breaking"])

    def test_kind_change_is_breaking(self):
        result = self.classify(self.variant(":: class | base Ns.Base", ":: interface abstract | base Ns.Base"))
        self.assertTrue(result["breaking"])

    def test_constraint_word_added_is_breaking(self):
        result = self.classify(self.variant(":: class | base Ns.Base", ":: class where | base Ns.Base"))
        self.assertTrue(result["breaking"])

    def test_interface_member_addition_is_breaking(self):
        result = self.classify(self.variant(
            "  method System.Void Foo()\n", "  method System.Void Foo()\n  method System.Void Bar()\n"))
        self.assertTrue(result["breaking"])

    def test_abstract_member_addition_is_breaking(self):
        result = self.classify(self.variant(
            "  method System.Void Hook()\n", "  method System.Void Hook()\n  protected abstract method System.Void NewHook()\n"))
        self.assertTrue(result["breaking"])

    def test_concrete_member_addition_is_clean(self):
        result = self.classify(self.variant(
            "  method System.Void Draw()\n", "  method System.Void Draw()\n  method System.Void Extra()\n"))
        self.assertFalse(result["breaking"], result["reasons"])

    def test_enum_value_addition_is_clean(self):
        result = self.classify(self.variant(
            "  field const Ns.Mode Fast = 1\n", "  field const Ns.Mode Fast = 1\n  field const Ns.Mode Slow = 2\n"))
        self.assertFalse(result["breaking"], result["reasons"])

    def test_member_deprecation_transition_is_clean_but_counted(self):
        result = self.classify(self.variant(
            "  method System.Void Draw()\n",
            "  method [obsolete: Use Other. Removal in 2.0.] System.Void Draw()\n"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 1)

    def test_obsolete_reword_is_clean_and_not_counted(self):
        old = self.variant("  method System.Void Draw()\n",
                           "  method [obsolete: Use Other. Removal in 2.0.] System.Void Draw()\n")
        new = old.replace("Use Other.", "Use Another.", 1)
        result = self.classify(new, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 0)

    def test_undeprecation_is_clean(self):
        old = self.variant("  method System.Void Draw()\n",
                           "  method [obsolete: Use Other. Removal in 2.0.] System.Void Draw()\n")
        result = self.classify(BASE, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 0)

    def test_type_deprecation_transition_is_clean_but_counted(self):
        result = self.classify(self.variant(
            ":: class | base Ns.Base", ":: class [obsolete: Gone. Removal in 2.0.] | base Ns.Base"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertGreaterEqual(result["deprecated_transitions"], 1)

    def test_default_change_is_breaking_and_named(self):
        result = self.classify(self.variant("Count = 0", "Count = 1"))
        self.assertTrue(result["breaking"])
        self.assertIn("Count", result["removed_names"])

    def test_type_removal_is_breaking_and_named(self):
        new = BASE.replace("type Ns.IFoo :: interface abstract\n  method System.Void Foo()\n", "")
        result = self.classify(new)
        self.assertTrue(result["breaking"])
        self.assertIn("Ns.IFoo", result["removed_names"])
        self.assertIn("Foo", result["removed_names"])

    def test_strip_obsolete_midline(self):
        self.assertEqual(
            bv._strip_obsolete("  method static [obsolete: Use X. Removal in 2.0.] System.Void Close()"),
            "method static System.Void Close()")


class SegmentAndAdditionTests(unittest.TestCase):
    """Round-16 PM hardening: header segments, additions, deprecated names."""

    def classify(self, new_text: str, old_text: str = BASE) -> dict:
        return bv.classify_snapshot_diff(old_text, new_text)

    def variant(self, old_line: str, new_line: str, text: str = BASE) -> str:
        self.assertEqual(text.count(old_line), 1, old_line)
        return text.replace(old_line, new_line, 1)

    def test_constraint_gain_is_breaking(self):
        old = self.variant("implements Ns.IFoo", "implements Ns.IFoo | where T : Ns.IBase")
        new = old.replace("where T : Ns.IBase", "where T : Ns.IBase, Ns.IMarker", 1)
        result = self.classify(new, old_text=old)
        self.assertTrue(result["breaking"], result["reasons"])

    def test_base_segment_dotted_gain_is_breaking(self):
        result = self.classify(self.variant("base Ns.Base", "base Ns.Base, Ns.IExtra"))
        self.assertTrue(result["breaking"], result["reasons"])

    def test_member_addition_is_reported(self):
        result = self.classify(self.variant(
            "  method System.Void Draw()\n", "  method System.Void Draw()\n  method System.Void Extra()\n"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertIn("Extra", result["additions"])

    def test_enum_addition_is_reported(self):
        result = self.classify(self.variant(
            "  field const Ns.Mode Fast = 1\n", "  field const Ns.Mode Fast = 1\n  field const Ns.Mode Slow = 2\n"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertIn("Slow", result["additions"])

    def test_new_type_is_reported_as_addition(self):
        new = BASE + "type Ns.NewThing :: class sealed\n  method System.Void Ping()\n"
        result = self.classify(new)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertIn("Ns.NewThing", result["additions"])

    def test_interface_gain_is_reported_as_addition(self):
        result = self.classify(self.variant("implements Ns.IFoo", "implements Ns.IFoo, Ns.IBar"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertIn("Ns.IBar", result["additions"])

    def test_deprecated_names_are_reported(self):
        result = self.classify(self.variant(
            "  method System.Void Draw()\n",
            "  method [obsolete: Use Other. Removal in 2.0.] System.Void Draw()\n"))
        self.assertEqual(result["deprecated_transitions"], 1)
        self.assertEqual(result["deprecated_names"], ["Draw"])

    def test_type_deprecated_name_is_reported(self):
        result = self.classify(self.variant(
            ":: class | base Ns.Base", ":: class [obsolete: Gone. Removal in 2.0.] | base Ns.Base"))
        self.assertIn("Ns.Widget", result["deprecated_names"])


class HelperTests(unittest.TestCase):
    """Round-16 PM-01/02/03/07/08/09 + DOCS-06 pure helpers (check() contract)."""

    def test_step_kind(self):
        self.assertEqual(bv._step_kind((1, 33, 0), (1, 33, 1)), "patch")
        self.assertEqual(bv._step_kind((1, 33, 0), (1, 34, 0)), "minor")
        self.assertEqual(bv._step_kind((1, 33, 0), (2, 0, 0)), "major")
        self.assertIsNone(bv._step_kind((1, 31, 0), (1, 33, 0)))
        self.assertIsNone(bv._step_kind((1, 33, 0), (1, 33, 0)))

    def test_stamp_trains_between(self):
        trains = bv._stamp_trains_between((1, 33, 0))
        self.assertEqual(len(trains), 15)
        self.assertEqual(trains[0], (1, 19))
        self.assertEqual(trains[-1], (1, 33))
        self.assertEqual(bv._stamp_trains_between((1, 18, 0)), [])

    def test_current_expiry_ok(self):
        today = datetime.date(2026, 12, 27)
        self.assertFalse(bv._current_expiry_ok("2026-12-26", today))
        self.assertTrue(bv._current_expiry_ok("2026-12-27", today))
        self.assertTrue(bv._current_expiry_ok("2027-06-01", today))
        self.assertTrue(bv._current_expiry_ok("1.34.0", today))
        self.assertFalse(bv._current_expiry_ok("junk", today))

    def test_published_run_id(self):
        self.assertEqual(bv._published_run_id(" (nuget.org liveness checked) run 52082598535 until 1.34.0"), 52082598535)
        self.assertIsNone(bv._published_run_id("no run cited here"))

    def test_published_evidence_ok(self):
        good = {"workflowName": "Publish to NuGet", "headSha": "ABCDEF"}
        self.assertTrue(bv._published_evidence_ok(good, "abcdef", 200))
        self.assertFalse(bv._published_evidence_ok({"workflowName": "CI", "headSha": "abcdef"}, "abcdef", 200))
        self.assertFalse(bv._published_evidence_ok(good, "000000", 200))
        self.assertFalse(bv._published_evidence_ok(good, "abcdef", 404))
        self.assertFalse(bv._published_evidence_ok({}, "abcdef", 200))

    def test_perf_verify_decision(self):
        self.assertEqual(bv._perf_verify_decision({}, True), "verify")
        self.assertEqual(bv._perf_verify_decision({}, False), "skip-no-gh")
        self.assertEqual(bv._perf_verify_decision({"CRYSTAL_SKIP_PERF_VERIFY": "1"}, True), "skip-waived")
        self.assertEqual(bv._perf_verify_decision({"GITHUB_ACTIONS": "true"}, False), "fail-no-gh")
        self.assertEqual(bv._perf_verify_decision({"CRYSTAL_VERIFY_PERF_RUN": "1"}, True), "verify")

    def test_theme_keys_ignore_comments_and_xstatic(self):
        text = ('<!-- <Style x:Key="Crystal.Brush.Gone"/> -->'
                '<Style x:Key="Crystal.Brush.Live"/>'
                '<Style x:Key="{x:Static local:Foo}"/>')
        self.assertEqual(bv._theme_keys_in(text), {"Crystal.Brush.Live"})

    def test_migration_region_ends_at_equal_heading(self):
        text = ("### What each release changed (newest first)\n\n"
                "- **1.33.0** — current guidance here.\n\n"
                "#### A stray subsection\n"
                "- **1.32.0** — previous guidance here.\n\n"
                "## Next section\n- not part of the walkthrough\n")
        region, bad = bv._migration_region(text)
        self.assertIn("1.32.0", region)
        self.assertNotIn("Next section", region)
        self.assertEqual(bad, ["#### A stray subsection"])

    def test_migration_region_flags_prose_before_first_bullet(self):
        text = ("### What each release changed (newest first)\n\n"
                "Some intro prose.\n"
                "- **1.33.0** — guidance.\n")
        _region, bad = bv._migration_region(text)
        self.assertEqual(bad, ["Some intro prose."])

    def test_missing_names_ignores_comments(self):
        body = "- `Draw` removed. <!-- Gone is mentioned only here. -->"
        self.assertEqual(bv._missing_names(["Draw", "Gone"], [body]), ["Gone"])

    def test_subsection_body_is_scoped(self):
        text = ("### Changed\n- something else\n\n"
                "### Breaking (errata)\n- `Draw` removed\n\n### Fixed\n- other\n")
        body = bv._subsection_body(text, r"^###\s+Breaking\s*\(errata\).*$")
        self.assertIn("Draw", body)
        self.assertNotIn("something else", body)
        self.assertNotIn("other", body)

    def test_inventory_names_parsed(self):
        text = '- `BooleanAndConverter.BooleanAndConverter` - "msg"\n- `X.Y` - "m"\nno bullet here\n'
        self.assertEqual(bv._inventory_names(text), {"BooleanAndConverter.BooleanAndConverter", "X.Y"})


class ThemeValueAndErrataTests(unittest.TestCase):
    """Round-17 F17-PM-01/F17-PM-02: errata scope and theme-key value fingerprints."""

    def test_errata_cannot_carry_api_break_in_1x(self):
        self.assertFalse(bv._errata_may_carry(True, 1))

    def test_errata_may_carry_theme_key_removal_in_1x(self):
        self.assertTrue(bv._errata_may_carry(False, 1))

    def test_errata_scope_unrestricted_from_2x(self):
        self.assertTrue(bv._errata_may_carry(True, 2))

    def test_theme_value_change_changes_fingerprint(self):
        ns = 'xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"'
        old = bv._theme_key_fingerprints(f'<SolidColorBrush {ns} x:Key="Crystal.Brush.X">#FFFFFF</SolidColorBrush>')
        new = bv._theme_key_fingerprints(f'<SolidColorBrush {ns} x:Key="Crystal.Brush.X">#000000</SolidColorBrush>')
        self.assertIn('Crystal.Brush.X', old)
        self.assertNotEqual(old['Crystal.Brush.X'], new['Crystal.Brush.X'])

    def test_theme_formatting_only_edit_fingerprints_equal(self):
        ns = 'xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"'
        a = bv._theme_key_fingerprints(f'<SolidColorBrush {ns} x:Key="Crystal.Brush.X" Color="#FFFFFF" Opacity="0.5" />')
        b = bv._theme_key_fingerprints(f'<SolidColorBrush Opacity="0.5" Color="#FFFFFF" {ns} x:Key="Crystal.Brush.X"></SolidColorBrush>')
        self.assertEqual(a['Crystal.Brush.X'], b['Crystal.Brush.X'])



if __name__ == "__main__":
    unittest.main()
