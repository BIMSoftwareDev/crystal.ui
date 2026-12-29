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
import re
import sys
import os
import shutil
import subprocess
import tempfile
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

import bump_version as bv
import perf_rerecord as _prr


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

    def test_new_implements_segment_is_clean(self):
        # Round-19: gaining a whole implements segment (segment label plus a dotted
        # interface token) is a pure interface addition, not a header token gain.
        old = self.variant("type Ns.Widget :: class | base Ns.Base | implements Ns.IFoo",
                           "type Ns.Widget :: class | base Ns.Base")
        result = self.classify(BASE, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertIn("Ns.IFoo", result["additions"])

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

    def test_dp_segment_appearance_is_reported_not_breaking(self):
        # Round-21 F21-CON-02: appearance is level-visible like a retarget.
        result = self.classify(self.variant(
            "  prop System.Boolean Enabled { get; set; }\n",
            "  prop System.Boolean Enabled { get; set; } [dp: AffectsMeasure; changed=OnEnabled]\n"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["removed_names"], [])
        self.assertTrue(any("segment appeared" in a for a in result["additions"]), result["additions"])

    def test_attr_segment_appearance_is_reported_not_breaking(self):
        # Round-21 F21-CON-02: appearance is level-visible like a retarget.
        result = self.classify(self.variant(
            "type Ns.Widget :: class",
            "type Ns.Widget [attr: ContentProperty(\"Child\")] :: class"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertTrue(any("segment appeared" in a for a in result["additions"]), result["additions"])

    def test_dp_segment_retarget_is_reported_not_breaking(self):
        # Round-20 F20-CON-01: a coerce retarget inside an existing [dp:] segment
        # is level-visible (reported addition) without being breaking by itself.
        old = self.variant(
            "  prop System.Boolean Enabled { get; set; }\n",
            "  prop System.Boolean Enabled { get; set; } [dp: changed=OnEnabled; coerce=CoerceA]\n")
        result = self.classify(old.replace("coerce=CoerceA", "coerce=CoerceB", 1), old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertTrue(any("segment retargeted" in a for a in result["additions"]), result["additions"])

    def test_attr_segment_retarget_is_reported_not_breaking(self):
        old = self.variant(
            "type Ns.Widget :: class",
            "type Ns.Widget [attr: ContentProperty(\"Child\")] :: class")
        result = self.classify(self.variant(
            "ContentProperty(\"Child\")", "ContentProperty(\"Header\")", text=old), old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertTrue(any("segment retargeted" in a for a in result["additions"]), result["additions"])

    def test_gpa_segment_appearance_is_reported_not_breaking(self):
        # Round-22 generator harvest (F21-CON-09): the raw bitmask rides a [gpa:]
        # segment, stripped for identity like [dp:]/[attr:].
        result = self.classify(self.variant(
            "  method System.Void Draw()\n",
            "  method System.Void Draw() [gpa: TValue=80]\n"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertTrue(any("segment appeared" in a for a in result["additions"]), result["additions"])

    def test_gpa_segment_retarget_is_reported_not_breaking(self):
        old = self.variant(
            "  method System.Void Draw()\n",
            "  method System.Void Draw() [gpa: TValue=16]\n")
        result = self.classify(old.replace("[gpa: TValue=16]", "[gpa: TValue=80]", 1), old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertTrue(any("segment retargeted" in a for a in result["additions"]), result["additions"])

    def test_interface_inherits_is_breaking(self):
        # Round-20 F20-CON-02: an interface gaining an inherited interface burdens
        # existing implementers exactly like a member addition.
        result = self.classify(self.variant(
            "type Ns.IFoo :: interface abstract",
            "type Ns.IFoo :: interface abstract | implements System.ICloneable"))
        self.assertTrue(result["breaking"], result["reasons"])

    def test_operator_addition_is_reported_not_breaking(self):
        result = self.classify(self.variant(
            "  method System.Void Draw()\n",
            "  method System.Void Draw()\n  method static Ns.Widget op_Addition(Ns.Widget a, Ns.Widget b)\n"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertIn("op_Addition", result["additions"])

    def test_obsolete_reword_counts_as_transition(self):
        # Round-21 F21-CON-01: a reworded message on an already-obsolete member
        # counts as a deprecated transition so the Deprecated gate fires.
        old = self.variant("  method System.Void Draw()\n",
                           "  method [obsolete: Use Other. Removal in 2.0.] System.Void Draw()\n")
        new = old.replace("Use Other.", "Use Another.", 1)
        result = self.classify(new, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 1)
        self.assertEqual(result["deprecated_names"], ["Draw"])

    def test_undeprecation_is_clean(self):
        old = self.variant("  method System.Void Draw()\n",
                           "  method [obsolete: Use Other. Removal in 2.0.] System.Void Draw()\n")
        result = self.classify(BASE, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 0)

    def test_obsolete_error_flip_is_breaking(self):
        # Round-21 F21-CON-01: error:true on an already-obsolete member turns
        # consumer warnings into compile errors; the gate must call it breaking.
        old = self.variant("  method System.Void Draw()\n",
                           "  method [obsolete: Use Other. Removal in 2.0.] System.Void Draw()\n")
        new = old.replace("Removal in 2.0.]", "Removal in 2.0., error]", 1)
        result = self.classify(new, old_text=old)
        self.assertTrue(result["breaking"], result["reasons"])
        self.assertTrue(any("error flip" in r for r in result["reasons"]), result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 0)

    def test_obsolete_error_flip_on_type_is_breaking(self):
        old = self.variant("type Ns.Widget :: class",
                           "type Ns.Widget [obsolete: Gone. Removal in 2.0.] :: class")
        new = old.replace("Removal in 2.0.]", "Removal in 2.0., error]", 1)
        result = self.classify(new, old_text=old)
        self.assertTrue(result["breaking"], result["reasons"])
        self.assertTrue(any("error flip" in r for r in result["reasons"]), result["reasons"])

    def test_obsolete_error_downgrade_counts_as_transition(self):
        old = self.variant("  method System.Void Draw()\n",
                           "  method [obsolete: Use Other. Removal in 2.0., error] System.Void Draw()\n")
        new = old.replace(", error]", "]", 1)
        result = self.classify(new, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 1)
        self.assertEqual(result["deprecated_names"], ["Draw"])

    def test_dp_segment_disappearance_is_reported_not_breaking(self):
        old = self.variant("  prop System.Boolean Enabled { get; set; }\n",
                           "  prop System.Boolean Enabled { get; set; } [dp: changed=OnEnabled]\n")
        result = self.classify(BASE, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertTrue(any("segment disappeared" in a for a in result["additions"]), result["additions"])

    def test_attr_segment_disappearance_is_reported_not_breaking(self):
        old = self.variant("type Ns.Widget :: class",
                           "type Ns.Widget [attr: ContentProperty(\"Child\")] :: class")
        result = self.classify(BASE, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertTrue(any("Ns.Widget" in a and "disappeared" in a for a in result["additions"]), result["additions"])

    def test_header_array_rank_gain_is_breaking(self):
        # Round-21 F21-CON-04: punctuation participates in header tokens.
        result = self.classify(self.variant("base Ns.Base", "base Ns.Base[]"))
        self.assertTrue(result["breaking"], result["reasons"])
        result = self.classify(self.variant("implements Ns.IFoo", "implements Ns.IFoo[]"))
        self.assertTrue(result["breaking"], result["reasons"])

    def test_header_generic_argument_array_rank_is_breaking(self):
        old = self.variant("implements Ns.IFoo", "implements Ns.IFoo<Ns.IBar>")
        new = old.replace("Ns.IBar>", "Ns.IBar[]>", 1)
        result = self.classify(new, old_text=old)
        self.assertTrue(result["breaking"], result["reasons"])

    def test_nested_interface_gain_is_clean_addition(self):
        result = self.classify(self.variant("implements Ns.IFoo", "implements Ns.IFoo, Ns.Outer+Inner"))
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertIn("Ns.Outer+Inner", result["additions"])

    def test_nested_interface_inherit_is_breaking(self):
        result = self.classify(self.variant(
            "type Ns.IFoo :: interface abstract",
            "type Ns.IFoo :: interface abstract | implements System.Outer+Inner"))
        self.assertTrue(result["breaking"], result["reasons"])

    def test_indexer_deprecated_name_is_bare_indexer_name(self):
        # Round-21 F21-CON-06: bracket tails must not leak into member names.
        old = self.variant("  prop System.Boolean Enabled { get; set; }\n",
                           "  prop System.String Item[System.Int32] { get; set; }\n")
        new = old.replace("  prop System.String Item[",
                          "  prop [obsolete: Use Other. Removal in 2.0.] System.String Item[", 1)
        result = self.classify(new, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["deprecated_names"], ["Item"])

    def test_quoted_bracket_in_obsolete_message_does_not_truncate(self):
        # Round-21 F21-CON-06: a ']' inside quotes must not end the segment.
        old = self.variant('  method System.Void Draw()\n',
                           '  method [obsolete: Use "x]y" instead. Removal in 2.0.] System.Void Draw()\n')
        new = old.replace("instead.", "instead now.", 1)
        result = self.classify(new, old_text=old)
        self.assertFalse(result["breaking"], result["reasons"])
        self.assertEqual(result["removed_names"], [])
        self.assertEqual(result["deprecated_names"], ["Draw"])
        self.assertEqual(bv._strip_obsolete(
            '  method [obsolete: Use "x]y" instead. Removal in 2.0.] System.Void Draw()'),
            "method System.Void Draw()")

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

    def test_golden_topology_problems(self):
        # Round-21 F21-DOCS-01: the PERF intro counts must match the enumeration.
        self.assertEqual(bv._golden_topology_problems("The 21 scene goldens and 70 non-scene goldens per set", 21, 70), [])
        self.assertEqual(bv._golden_topology_problems("The 8 scene goldens and 42 page goldens", 21, 70), ["scene-count", "non-scene-count"])

    def test_licence_spelling_problems(self):
        # Round-21 F21-DOCS-03: British licence noun flagged, license/licensed clean.
        problems = bv._licence_spelling_problems({
            "NOTICE.md": "MIT licence (Cole Bemis)\nAll license text here\nLicensed under the MIT license\n",
            "docs/MIGRATION.md": "library licences derived\n",
        })
        self.assertEqual(problems, ["NOTICE.md:1", "docs/MIGRATION.md:1"])

    def test_errata_document_problems_complete(self):
        # Round-21 F21-CON-07: keys named in the bullets and in the release notes.
        problems = bv._errata_document_problems(
            ["Crystal.Brush.Dead"], "- `Crystal.Brush.Dead` removed\n", "- `Crystal.Brush.Dead` removed\n",
            "# Crystal.UI 1.44.0\n\n`Crystal.Brush.Dead` is removed.\n")
        self.assertEqual(problems, [])

    def test_errata_document_problems_missing_everywhere(self):
        problems = bv._errata_document_problems(
            ["Crystal.Brush.Dead"], "- something else\n", "", "# notes\n\nNothing here.\n")
        self.assertIn("keys-not-named", problems)
        self.assertIn("removed-section-missing", problems)
        self.assertIn("notes-silent", problems)

    def test_errata_document_problems_notes_missing_and_fail_fast_wording(self):
        self.assertIn("notes-missing", bv._errata_document_problems(
            ["Crystal.Brush.Dead"], "- `Crystal.Brush.Dead`\n", "- `Crystal.Brush.Dead`\n", None))
        # Condition (d) accepts the fail-fast wording without naming every key.
        self.assertNotIn("notes-silent", bv._errata_document_problems(
            ["Crystal.Brush.Dead"], "- `Crystal.Brush.Dead`\n", "- `Crystal.Brush.Dead`\n",
            "# notes\n\nExternal XAML referencing the removed key fail-fast at load.\n"))

    def test_stamp_trains_between(self):
        trains = bv._stamp_trains_between((1, 33, 0))
        self.assertEqual(len(trains), 15)
        self.assertEqual(trains[0], (1, 19))
        self.assertEqual(trains[-1], (1, 33))
        self.assertEqual(bv._stamp_trains_between((1, 18, 0)), [])

    def test_stamp_trains_cross_major_boundary_at_last_tagged_train(self):
        trains = bv._stamp_trains_between((2, 0, 0), known={(1, 19), (1, 44)})
        self.assertEqual(trains[-2:], [(1, 44), (2, 0)])
        self.assertNotIn((1, 45), trains)
        self.assertEqual(bv._stamp_trains_between((2, 1, 0), known={(1, 44), (2, 0)})[-3:], [(1, 44), (2, 0), (2, 1)])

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
        # Round-20 F20-PM-07: a CI tag run with a successful pack-publish job
        # counts; with per-id statuses every probed id must be live.
        _ci_tag = {"workflowName": "CI", "headSha": "abcdef", "jobs": [{"name": "pack-publish", "conclusion": "success"}]}
        self.assertTrue(bv._published_evidence_ok(_ci_tag, "abcdef", {"lib": 200, "templates": 200}))
        _ci_tag_fail = {"workflowName": "CI", "headSha": "abcdef", "jobs": [{"name": "pack-publish", "conclusion": "failure"}]}
        self.assertFalse(bv._published_evidence_ok(_ci_tag_fail, "abcdef", {"lib": 200, "templates": 200}))
        self.assertFalse(bv._published_evidence_ok(good, "abcdef", {"lib": 200, "templates": 404}))
        self.assertFalse(bv._published_evidence_ok(_ci_tag, "abcdef", {}))

    def test_trigger_helpers(self):
        # Round-20 F20-PM-02: triggers at count 25 or 2027-06-28; the review line
        # validates like a waiver (real non-future date, sane expiry).
        _today = bv.datetime.date(2026, 12, 28)
        self.assertFalse(bv._trigger_required(24, _today))
        self.assertTrue(bv._trigger_required(25, _today))
        self.assertTrue(bv._trigger_required(3, bv.datetime.date(2027, 6, 28)))
        _line = "- **Trigger review** " + chr(8212) + " reviewed 2026-12-28: conscious re-decision recorded until 1.43.0\n"
        self.assertTrue(bv._trigger_review_ok(_line, "1.42.0", _today))
        self.assertFalse(bv._trigger_review_ok("", "1.42.0", _today))
        _future = "- **Trigger review** " + chr(8212) + " reviewed 2027-01-01: future-dated until 1.43.0\n"
        self.assertFalse(bv._trigger_review_ok(_future, "1.42.0", _today))
        _lapsed = "- **Trigger review** " + chr(8212) + " reviewed 2026-01-01: lapsed until 2026-06-01\n"
        self.assertFalse(bv._trigger_review_ok(_lapsed, "1.42.0", _today))
        _wrong = "- **Trigger review** " + chr(8212) + " reviewed 2026-12-28: wrong horizon until 1.44.0\n"
        self.assertFalse(bv._trigger_review_ok(_wrong, "1.42.0", _today))

    def test_gate_totals_problems(self):
        # Round-20 F20-OPS-02 + round-21 F21-QA-04/F21-OPS-01: literals must equal
        # pinned list lengths, no numeric LogicTests total may remain, and a
        # MISSING leg pin or shell-block pin is a problem, never a silent skip.
        _root = pathlib.Path(tempfile.mkdtemp(prefix='gate-totals-'))
        self.addCleanup(shutil.rmtree, _root, True)
        (_root / ".github" / "workflows").mkdir(parents=True)
        (_root / ".github" / "test-names").mkdir(parents=True)
        (_root / "tools").mkdir(parents=True)
        (_root / "tools" / "extract_workflow_pwsh.py").write_text(chr(10).join([
            "import pathlib, sys",
            "_a = sys.argv[1:]",
            "_sh = '--' + 'ba' + 'sh'",
            "_out = pathlib.Path(_a[_a.index(_sh) + 1] if _sh in _a else _a[0])",
            "_ext = 'sh' if _sh in _a else 'ps1'",
            "_n = 11 if _sh in _a else 42",
            "for _i in range(_n): (_out / f'b{_i}.{_ext}').write_text('')",
            "",
        ]), encoding='utf-8')
        (_root / ".github" / "test-names" / "test-results-net10.txt").write_text("a\nb\nc\n", encoding='utf-8')
        _ci = _root / ".github" / "workflows" / "ci.yml"
        _shell_pin_line = 'if [ "$count" -ne 11 ]; then\n'
        _valid = ("'test-results-net10' = 3\n"
                  "if ($files.Count -ne 42) { throw 'x' }\n" + _shell_pin_line +
                  "$expectedTotal = $expectedNames.Count\n")
        _ci.write_text(_valid, encoding='utf-8')
        self.assertEqual(bv._gate_totals_problems(_root), [])
        _ci.write_text(_valid.replace("'test-results-net10' = 3", "'test-results-net10' = 4"), encoding='utf-8')
        _problems = bv._gate_totals_problems(_root)
        self.assertTrue(any("test-results-net10" in _p for _p in _problems), _problems)
        _ci.write_text(_valid.replace("'test-results-net10' = 3\n", ""), encoding='utf-8')
        _problems = bv._gate_totals_problems(_root)
        self.assertTrue(any("test-results-net10" in _p and "missing" in _p for _p in _problems), _problems)
        _ci.write_text(_valid.replace("if ($files.Count -ne 42) { throw 'x' }\n", ""), encoding='utf-8')
        _problems = bv._gate_totals_problems(_root)
        self.assertTrue(any("pwsh block pin" in _p for _p in _problems), _problems)
        _ci.write_text(_valid.replace(_shell_pin_line, ""), encoding='utf-8')
        _problems = bv._gate_totals_problems(_root)
        self.assertTrue(any("shell block pin" in _p for _p in _problems), _problems)
        _ci.write_text(_valid.replace("$expectedTotal = $expectedNames.Count", "$expectedTotal = 3"), encoding='utf-8')
        _problems = bv._gate_totals_problems(_root)
        self.assertTrue(any("LogicTests" in _p for _p in _problems), _problems)

    def test_perf_recording_segment_replaces_existing(self):
        # Round-21 F21-PERF-01: a PERF.md already carrying the report-only segment
        # must have it replaced, never compounded beside a stale copy.
        _fixture = ("The table below is transcribed from run `1` (commit `abc`, label, 2026-01-01; "
                    "Dark theme builds recorded 1.0 ms and HighContrast 1.0 ms on net10.0-windows "
                    "against the same per-variant budget; first-ever HighContrast builds recorded 9.0 ms, "
                    "cache-hit Light builds 9.0 ms (report only)); tail")
        _pat = (r'run `\d+` \(commit `[^`]+`, .+?, \d{4}-\d{2}-\d{2}; Dark theme builds recorded [\d.]+ ms and HighContrast [\d.]+ ms on net10\.0-windows against the same per-variant budget' + _prr.SEG_RE)
        _t, _n = re.subn(_pat, "run `2` (commit `def`, label2, 2026-01-02; Dark theme builds recorded 2.0 ms and HighContrast 2.0 ms on net10.0-windows against the same per-variant budget; first-ever HighContrast builds recorded 8.0 ms, cache-hit Light builds 8.0 ms (report only)", _fixture, count=1)
        self.assertEqual(_n, 1)
        self.assertEqual(_t.count("first-ever HighContrast"), 1)
        self.assertNotIn("recorded 9.0 ms", _t)

    def test_perf_recording_segment_inserts_when_absent(self):
        _fixture = ("run `1` (commit `abc`, label, 2026-01-01; Dark theme builds recorded 1.0 ms and "
                    "HighContrast 1.0 ms on net10.0-windows against the same per-variant budget); tail")
        _pat = (r'run `\d+` \(commit `[^`]+`, .+?, \d{4}-\d{2}-\d{2}; Dark theme builds recorded [\d.]+ ms and HighContrast [\d.]+ ms on net10\.0-windows against the same per-variant budget' + _prr.SEG_RE)
        _t, _n = re.subn(_pat, "run `2` (commit `def`, label2, 2026-01-02; Dark theme builds recorded 2.0 ms and HighContrast 2.0 ms on net10.0-windows against the same per-variant budget; first-ever HighContrast builds recorded 8.0 ms, cache-hit Light builds 8.0 ms (report only)", _fixture, count=1)
        self.assertEqual(_n, 1)
        self.assertEqual(_t.count("first-ever HighContrast"), 1)

    def test_fixture_copy_list_covers_checker_reads(self):
        # Round-21 F21-QA-04: every repo path bump_version.py reads must be either
        # copied into the fixture clone from the working tree (the copy list in
        # _make_valid_fixture) or read from the clone at HEAD / edited inside the
        # clone; a new checker read outside both sets fails here instead of
        # silently testing against the stale clone.
        _src = (bv.ROOT / "tools" / "bump_version.py").read_text(encoding="utf-8-sig")
        _captured = set(re.findall(r"[\"\']((?:\.github|docs|tools|tests|src|samples|templates)[\w.\-/]*)[\"\']", _src))
        for _m in re.finditer(r'(?:root|ROOT)\s*((?:\s*/\s*"[^"]+")+)', _src):
            _captured.add("/".join(re.findall(r'\"([^\"]+)\"', _m.group(1))))
        _test_src = pathlib.Path(__file__).read_text(encoding="utf-8-sig")
        _fix_at = _test_src.rindex("def _make_valid_fixture(cls")
        _tuple_m = re.search(r"for rel in \(([^)]*)\)", _test_src[_fix_at:_fix_at + 3000])
        self.assertIsNotNone(_tuple_m)
        _copied = set(re.findall(r"[\"\']([^\"\']+/[^\"\']+)[\"\']", _tuple_m.group(1)))
        _clone_ok = {
            ".github", ".github/test-names", ".github/workflows", "docs", "samples",
            "src", "src/", "templates", "tests", "tools", "CHANGELOG.md", "docs/MIGRATION.md",  # "src/" is the F21-CON-07 errata prev-tree scan (git objects in the clone)
            "docs/RELEASE.md", "docs/releases", "samples/CrystalClashRevitDemo/",
            "samples/CrystalClashRevitDemo/CrystalClashRevitDemo.csproj",
            "samples/CrystalClashRevitDemo/README.md", "src/Crystal.UI.Demo/",
            "src/Crystal.UI.Demo/ViewModels/DialogHostViewModel.cs",
            "src/Crystal.UI.Demo/ViewModels/SnackbarViewModel.cs",
            "src/Crystal.UI.Demo/Views/CardView.xaml", "src/Crystal.UI.Demo/Views/DialogHostView.xaml",
            "src/Crystal.UI/", "src/Crystal.UI/Crystal.UI.csproj", "src/Crystal.UI/Themes",
            "tests/Crystal.UI.Tests/VisualBaselines",  # F21-DOCS-01 golden-topology enumeration reads the clone tree
            "templates/Crystal.UI.Templates.csproj",
            "templates/crystal-revit-plugin/CrystalRevitPlugin.csproj", "tests/Crystal.UI.TemplateHost/",
            "tests/Crystal.UI.Tests/", "tests/Crystal.UI.Tests/PublicApi.snapshot.txt",
            "tests/Crystal.UI.Tests/StartupPerformanceTests.cs",
            "tests/Crystal.UI.Tests/xunit.runner.json", "tools/extract_workflow_pwsh.py",
        }
        _unknown = sorted(_captured - _copied - _clone_ok)
        self.assertEqual(_unknown, [], "checker reads not covered by the fixture copy list or the clone set - extend _make_valid_fixture deliberately")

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


    def test_single_matching_line_exactly_one(self):
        self.assertEqual(bv._single_matching_line("| a |\n| b x |\n", "x"), "| b x |")
        self.assertEqual(bv._single_matching_line("| a |\n", "x"), "")
        self.assertEqual(bv._single_matching_line("| x 1 |\n| x 2 |\n", "x"), "")
        self.assertEqual(bv._single_matching_line("not a row x\n", "x"), "")

    def test_coverage_floor_margin(self):
        self.assertIsNone(bv._coverage_floor_margin_error([60.0, 57.0, 56.5], [63.8, 60.0, 59.6]))
        self.assertIsNone(bv._coverage_floor_margin_error([58.8, 55.0, 54.6], [63.8, 60.0, 59.6]))
        self.assertIsNotNone(bv._coverage_floor_margin_error([57.0, 52.0, 52.5], [63.8, 60.0, 59.6]))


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



class DeprecationFloorHelperTests(unittest.TestCase):
    def test_bullet_states_removal_version(self):
        body = "- `Tag.Click` is deprecated (removal version 2.0.0).\n"
        self.assertTrue(bv._bullet_states_removal(body, "Tag.Click"))

    def test_bullet_without_version_fails_and_next_bullet_does_not_leak(self):
        body = "- `Tag.Click` is deprecated.\n- `Tag.Hover` goes away (removal version 2.0.0).\n"
        self.assertFalse(bv._bullet_states_removal(body, "Tag.Click"))
        self.assertTrue(bv._bullet_states_removal(body, "Tag.Hover"))

    def test_bullet_wrapped_continuation_counts(self):
        body = "- `Tag.Click` is deprecated and\n  will be removed in 2.0.0.\n"
        self.assertTrue(bv._bullet_states_removal(body, "Tag.Click"))


class CheckEndToEndTests(unittest.TestCase):
    """Execute check() end-to-end on a cloned fixture tree (F17-PM-03)."""

    @classmethod
    def setUpClass(cls):
        if not shutil.which('git'):
            raise unittest.SkipTest('git not available')
        cls._tmp = tempfile.mkdtemp(prefix='bump-fixture-')
        cls.addClassCleanup(shutil.rmtree, cls._tmp, True)
        cls.base = cls._make_valid_fixture(pathlib.Path(cls._tmp) / 'base')

    @staticmethod
    def _git(cwd, *args):
        subprocess.run(['git', '-c', 'user.email=fixture@example.com', '-c', 'user.name=Fixture', *args], cwd=cwd, check=True, capture_output=True, text=True)

    @staticmethod
    def _clone_repo(dest):
        attempts = [
            ['git', 'clone', '--local', '--no-hardlinks', str(bv.ROOT), str(dest)],
            ['git', 'clone', '--no-hardlinks', bv.ROOT.as_uri(), str(dest)],
            ['git', 'clone', '--local', str(bv.ROOT), str(dest)],
        ]
        errors = []
        for args in attempts:
            if dest.exists():
                shutil.rmtree(dest, ignore_errors=True)
            run = subprocess.run(args, capture_output=True, text=True)
            if run.returncode == 0:
                return
            errors.append(' '.join(args[1:]) + '\n' + (run.stderr or run.stdout))
        raise AssertionError('git clone of the fixture source failed:\n' + '\n---\n'.join(errors))

    @classmethod
    def _make_valid_fixture(cls, dest):
        cls._clone_repo(dest)
        for rel in ('tools/bump_version.py', 'tools/gen_2_0_removals.py', 'docs/2.0-REMOVALS.md', 'docs/PERF.md', '.github/workflows/ci.yml', '.github/test-names/test-results-net10.txt', '.github/test-names/test-results-logic.txt'):
            (dest / rel).write_bytes((bv.ROOT / rel).read_bytes())
        # A clone of a release commit predates its tag: create the tree version's tag
        # locally so the single-step gate sees the previous release a later train would
        # (round-17 slice 17-D: the 1.36.0 release commit itself tripped this).
        _csproj = (dest / 'src/Crystal.UI/Crystal.UI.csproj').read_text(encoding='utf-8-sig')
        _tree_version = re.search(r'<Version>([^<]+)</Version>', _csproj).group(1)
        _tags = subprocess.run(['git', 'tag', '-l', f'v{_tree_version}'], cwd=dest, capture_output=True, text=True).stdout.split()
        if f'v{_tree_version}' not in _tags:
            cls._git(dest, 'tag', f'v{_tree_version}')
        release = dest / 'docs/RELEASE.md'
        text = release.read_text(encoding='utf-8-sig')
        stamp = '- **2.0.0** — reviewed 2026-12-28: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 2.1.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #27 (since 1.19.0).\n'
        anchor = '- **1.37.0** — reviewed'
        at = text.index(anchor)
        line_end = text.index('\n', at) + 1
        text = text[:line_end] + stamp + text[line_end:]
        waiver = '- **Waiver for 2.0.0** — granted 2026-12-28: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 2.0.0 train continues under this waiver until 2.1.0.\n'
        anchor = '- **Waiver for 1.37.0** — granted'
        at = text.index(anchor)
        line_end = text.index('\n', at) + 1
        text = text[:line_end] + waiver + text[line_end:]
        trigger = '- **Trigger review** ' + chr(8212) + ' reviewed 2026-12-28: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train, so the gate is re-reviewed before the next MINOR until 2.1.0.\n'
        at = text.index(waiver)
        line_end = text.index('\n', at) + 1
        text = text[:line_end] + trigger + text[line_end:]
        _fact_count = len(re.findall(r"^- \*\*\d+\.\d+\.0\*\* " + chr(8212) + r" reviewed [^\n]*: re-forgiven", text, re.M))
        text = re.sub(r"(unpublished trains since 1\.19\.0 \(the fact\): )\d+", rf"\g<1>{_fact_count}", text)
        release.write_text(text, encoding='utf-8')
        mig = dest / 'docs/MIGRATION.md'
        mtext = mig.read_text(encoding='utf-8-sig')
        bullet = '- **2.0.0** ' + chr(8212) + ' Fixture MAJOR for end-to-end checker coverage: breaking removals ride this train, this bullet exists so the fixture tree satisfies the migration gate exactly like a real release train would. Port guidance sentence for length. Port guidance sentence for length.\n'
        head_at = mtext.lower().index('what each release changed')
        midx = head_at + re.search(r'^- \*\*\d+\.\d+\.\d+\*\*', mtext[head_at:], re.M).start()
        mig.write_text(mtext[:midx] + bullet + mtext[midx:], encoding='utf-8')
        changelog = dest / 'CHANGELOG.md'
        ctext = changelog.read_text(encoding='utf-8-sig')
        ctext = ctext.replace('## [Unreleased]\n', '## [Unreleased]\n\n### Breaking\n\n- Fixture breaking entry for the end-to-end checker tests: inventoried removals ride this MAJOR train. Removed members: Close; GetDialogSession; IsDialogOpen; AnimationDurationProperty; IsAnimatedProperty; SetAnimationDuration; GetAnimationDuration; GetIsAnimated; SetIsAnimated; ShowUnderlineProperty; GetShowUnderline; SetShowUnderline; IconForegroundProperty; SelectionBackgroundOpacityProperty; SelectionBackgroundOpacity; IconForeground; Crystal.UI.Converters.BooleanAndConverter; BooleanAndConverter; Convert; ConvertBack; Crystal.UI.Converters.BooleanAndToVisibilityConverter; BooleanAndToVisibilityConverter; FalseValue; TrueValue; Crystal.UI.Converters.BooleanOrConverter; BooleanOrConverter; Crystal.UI.Converters.BooleanOrToVisibilityConverter; BooleanOrToVisibilityConverter; Crystal.UI.Converters.BrushOpacityConverter; BrushOpacityConverter; Crystal.UI.Converters.BrushRoundConverter; BrushRoundConverter; HighValue; LowValue; Crystal.UI.Converters.ComboBoxDropdownMenuWidthConverter; ComboBoxDropdownMenuWidthConverter; Crystal.UI.Converters.CountToVisibilityConverter; CountToVisibilityConverter; Crystal.UI.Converters.CursorConverter; CursorConverter; FallbackCursor; Crystal.UI.Converters.DrawerOffsetConverter; DrawerOffsetConverter; Instance; Crystal.UI.Converters.EmptyEnumerableToBoolConverter; EmptyEnumerableToBoolConverter; EmptyValue; Crystal.UI.Converters.EmptyEnumerableVisibilityConverter; EmptyEnumerableVisibilityConverter; EmptyVisibility; NotEmptyVisibility; Crystal.UI.Converters.EqualityToVisibilityConverter; EqualityToVisibilityConverter; Crystal.UI.Converters.HeightToUniformCornerRadiusConverter; HeightToUniformCornerRadiusConverter; Crystal.UI.Converters.HintProxyFabricConverter; HintProxyFabricConverter; Crystal.UI.Converters.HorizontalThicknessConverter; HorizontalThicknessConverter; Crystal.UI.Converters.IsNotNullConverter; IsNotNullConverter; Crystal.UI.Converters.IsTransparentBrushConverter; IsTransparentBrushConverter; Crystal.UI.Converters.MathConverter; MathConverter; Operation; Crystal.UI.Converters.MathMultipleConverter; MathMultipleConverter; Crystal.UI.Converters.NotConverter; NotConverter; Crystal.UI.Converters.NotNullBooleanConverter; NotNullBooleanConverter; Crystal.UI.Converters.NotNullToVisibilityConverter; NotNullToVisibilityConverter; NullValue; Crystal.UI.Converters.NotZeroConverter; NotZeroConverter; Crystal.UI.Converters.NotZeroToVisibilityConverter; NotZeroToVisibilityConverter; Crystal.UI.Converters.NullableToVisibilityConverter; NullableToVisibilityConverter; NotNullValue; Crystal.UI.Converters.ObjectCollectionToVisibilityConverter; ObjectCollectionToVisibilityConverter; Crystal.UI.Converters.PointValueConverter; PointValueConverter; Crystal.UI.Converters.RangeLengthConverter; RangeLengthConverter; Crystal.UI.Converters.SnackbarActionButtonPlacementModeConverter; SnackbarActionButtonPlacementModeConverter; Crystal.UI.Converters.TextFieldHelperTextVisibilityConverter; TextFieldHelperTextVisibilityConverter; IsEmptyValue; IsNotEmptyValue; Crystal.UI.Converters.TextFieldHintVisibilityConverter; TextFieldHintVisibilityConverter; Crystal.UI.Converters.TextFieldPrefixTextVisibilityConverter; TextFieldPrefixTextVisibilityConverter; Crystal.UI.Converters.ThicknessCloneConverter; ThicknessCloneConverter; CloneEdges; AdditionalOffsetBottom; AdditionalOffsetLeft; AdditionalOffsetRight; AdditionalOffsetTop; FixedBottom; FixedLeft; FixedRight; FixedTop; NonClonedEdgeValue; Crystal.UI.Converters.ThicknessEdges; ThicknessEdges; All; Bottom; Left; None; Right; Top; Crystal.UI.Converters.ToolBarOverflowButtonVisibilityConverter; ToolBarOverflowButtonVisibilityConverter; DialogConfirm; DialogCopyDetails; DialogCopyTextToolTip; SnackbarDismiss; FontSizeDisplay; FontSizeLarge; FontSizeMicro; FontSizeSmall; FontWeightBold; FontWeightMedium; FontWeightNormal; FontWeightSemiBold; EasingAccelerate; EasingDecelerate; EasingQuadratic; EasingSmartHint; EasingStandard; MarginLg; MarginMd; MarginSm; MarginXl; MarginXs; PaddingToolTip; PaddingToolTipExtended; IconStrokeThicknessBold; IconStrokeThicknessHeavy; IconStrokeThicknessLight; IconStrokeThicknessMedium; IconStrokeThicknessStrong; IconStrokeThicknessThin; WindowHeaderHeight; WindowHeaderPadding; WindowLogoSize; method static System.Void Close(System.Object dialogIdentifier); method static System.Void Close(System.Object dialogIdentifier, System.Object parameter); method static Crystal.UI.Controls.DialogSession GetDialogSession(System.Object dialogIdentifier); method static System.Boolean IsDialogOpen(System.Object dialogIdentifier); field static readonly System.Windows.DependencyProperty AnimationDurationProperty = default 00:00:00.2000000; field static readonly System.Windows.DependencyProperty IsAnimatedProperty = default true; method static System.Void SetAnimationDuration(System.Windows.DependencyObject element, System.Windows.Duration value); method static System.Windows.Duration GetAnimationDuration(System.Windows.DependencyObject element); method static System.Boolean GetIsAnimated(System.Windows.DependencyObject element); method static System.Void SetIsAnimated(System.Windows.DependencyObject element, System.Boolean value); field static readonly System.Windows.DependencyProperty ShowUnderlineProperty = default false; method static System.Boolean GetShowUnderline(System.Windows.DependencyObject element); method static System.Void SetShowUnderline(System.Windows.DependencyObject element, System.Boolean value); field static readonly System.Windows.DependencyProperty IconForegroundProperty = default null; field static readonly System.Windows.DependencyProperty SelectionBackgroundOpacityProperty = default 0.08; prop System.Double SelectionBackgroundOpacity { get; set; }; prop System.Windows.Media.Brush IconForeground { get; set; }; ctor (); method virtual System.Object Convert(System.Object[] values, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); method virtual System.Object[] ConvertBack(System.Object value, System.Type[] targetTypes, System.Object parameter, System.Globalization.CultureInfo culture); prop System.Windows.Visibility FalseValue { get; set; }; prop System.Windows.Visibility TrueValue { get; set; }; method virtual System.Object Convert(System.Object value, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); method virtual System.Object ConvertBack(System.Object value, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); prop System.Windows.Media.Brush HighValue { get; set; }; prop System.Windows.Media.Brush LowValue { get; set; }; prop System.Windows.Input.Cursor FallbackCursor { get; set; }; prop Crystal.UI.Converters.DrawerOffsetConverter Instance { static get; }; prop System.Boolean EmptyValue { get; set; }; prop System.Windows.Visibility EmptyVisibility { get; set; }; prop System.Windows.Visibility NotEmptyVisibility { get; set; }; prop Crystal.UI.Converters.HintProxyFabricConverter Instance { static get; }; prop Crystal.UI.Converters.MathOperation Operation { get; set; }; method virtual System.Object Convert(System.Object[] value, System.Type targetType, System.Object parameter, System.Globalization.CultureInfo culture); prop System.Windows.Visibility NullValue { get; set; }; prop System.Windows.Visibility NotNullValue { get; set; }; prop System.Windows.Visibility EmptyValue { get; set; }; prop System.Windows.Visibility IsEmptyValue { get; set; }; prop System.Windows.Visibility IsNotEmptyValue { get; set; }; prop Crystal.UI.Converters.ThicknessEdges CloneEdges { get; set; }; prop System.Double AdditionalOffsetBottom { get; set; }; prop System.Double AdditionalOffsetLeft { get; set; }; prop System.Double AdditionalOffsetRight { get; set; }; prop System.Double AdditionalOffsetTop { get; set; }; prop System.Double FixedBottom { get; set; }; prop System.Double FixedLeft { get; set; }; prop System.Double FixedRight { get; set; }; prop System.Double FixedTop { get; set; }; prop System.Double NonClonedEdgeValue { get; set; }; field const Crystal.UI.Converters.ThicknessEdges All = 15; field const Crystal.UI.Converters.ThicknessEdges Bottom = 8; field const Crystal.UI.Converters.ThicknessEdges Left = 1; field const Crystal.UI.Converters.ThicknessEdges None = 0; field const Crystal.UI.Converters.ThicknessEdges Right = 4; field const Crystal.UI.Converters.ThicknessEdges Top = 2; prop System.String DialogConfirm { static get; }; prop System.String DialogCopyDetails { static get; }; prop System.String DialogCopyTextToolTip { static get; }; prop System.String SnackbarDismiss { static get; }; field const System.String FontSizeDisplay = Crystal.FontSize.Display; field const System.String FontSizeLarge = Crystal.FontSize.Large; field const System.String FontSizeMicro = Crystal.FontSize.Micro; field const System.String FontSizeSmall = Crystal.FontSize.Small; field const System.String FontWeightBold = Crystal.FontWeight.Bold; field const System.String FontWeightMedium = Crystal.FontWeight.Medium; field const System.String FontWeightNormal = Crystal.FontWeight.Normal; field const System.String FontWeightSemiBold = Crystal.FontWeight.SemiBold; field const System.String EasingAccelerate = Crystal.Easing.Accelerate; field const System.String EasingDecelerate = Crystal.Easing.Decelerate; field const System.String EasingQuadratic = Crystal.Easing.Quadratic; field const System.String EasingSmartHint = Crystal.Easing.SmartHint; field const System.String EasingStandard = Crystal.Easing.Standard; field const System.String MarginLg = Crystal.Margin.Lg; field const System.String MarginMd = Crystal.Margin.Md; field const System.String MarginSm = Crystal.Margin.Sm; field const System.String MarginXl = Crystal.Margin.Xl; field const System.String MarginXs = Crystal.Margin.Xs; field const System.String PaddingToolTip = Crystal.Padding.ToolTip; field const System.String PaddingToolTipExtended = Crystal.Padding.ToolTip.Extended; field const System.String IconStrokeThicknessBold = Crystal.Icon.StrokeThickness.Bold; field const System.String IconStrokeThicknessHeavy = Crystal.Icon.StrokeThickness.Heavy; field const System.String IconStrokeThicknessLight = Crystal.Icon.StrokeThickness.Light; field const System.String IconStrokeThicknessMedium = Crystal.Icon.StrokeThickness.Medium; field const System.String IconStrokeThicknessStrong = Crystal.Icon.StrokeThickness.Strong; field const System.String IconStrokeThicknessThin = Crystal.Icon.StrokeThickness.Thin; field const System.String WindowHeaderHeight = Crystal.Window.HeaderHeight; field const System.String WindowHeaderPadding = Crystal.Window.HeaderPadding; field const System.String WindowLogoSize = Crystal.Window.LogoSize\n\n### Changed\n\n- Executed removals (formerly inventoried): BooleanAndConverter, BooleanAndToVisibilityConverter, BooleanOrConverter, BooleanOrToVisibilityConverter, BrushOpacityConverter, BrushRoundConverter, ComboBoxDropdownMenuWidthConverter, CountToVisibilityConverter, DialogConfirm, DialogCopyDetails, DialogCopyTextToolTip, SnackbarDismiss, FontSizeDisplay, FontSizeLarge, FontSizeMicro, FontSizeSmall, FontWeightBold, FontWeightMedium, FontWeightNormal, FontWeightSemiBold, EasingAccelerate, EasingDecelerate, EasingQuadratic, EasingSmartHint, EasingStandard, MarginLg, MarginMd, MarginSm, MarginXl, MarginXs, PaddingToolTip, PaddingToolTipExtended, IconStrokeThicknessBold, IconStrokeThicknessHeavy, IconStrokeThicknessLight, IconStrokeThicknessMedium, IconStrokeThicknessStrong, IconStrokeThicknessThin, WindowHeaderHeight, WindowHeaderPadding, WindowLogoSize, CursorConverter, Object dialogIdentifier), Object parameter), Object dialogIdentifier), Object dialogIdentifier), DrawerOffsetConverter, EmptyEnumerableToBoolConverter, EmptyEnumerableVisibilityConverter, EqualityToVisibilityConverter, AnimationDurationProperty, DependencyObject element), DependencyObject element), IsAnimatedProperty, Duration value), Boolean value), DependencyObject element), Boolean value), ShowUnderlineProperty, HeightToUniformCornerRadiusConverter, HintProxyFabricConverter, HorizontalThicknessConverter, IsNotNullConverter, IsTransparentBrushConverter, MathConverter, MathMultipleConverter, NotConverter, NotNullBooleanConverter, NotNullToVisibilityConverter, NotZeroConverter, NotZeroToVisibilityConverter, NullableToVisibilityConverter, ObjectCollectionToVisibilityConverter, PointValueConverter, RangeLengthConverter, IconForeground, SelectionBackgroundOpacity, SnackbarActionButtonPlacementModeConverter, TextFieldHelperTextVisibilityConverter, TextFieldHintVisibilityConverter, TextFieldPrefixTextVisibilityConverter, ThicknessCloneConverter, ToolBarOverflowButtonVisibilityConverter\n', 1)
        changelog.write_text(ctext, encoding='utf-8')
        subprocess.run([sys.executable, str(dest / 'tools/bump_version.py'), '2.0.0'], cwd=dest, check=True, capture_output=True, text=True)
        (dest / 'docs/releases/2.0.0.md').write_text('# Crystal.UI 2.0.0\n\nFixture human summary for the end-to-end checker tests, deliberately longer than forty characters.\n', encoding='utf-8')
        cls._git(dest, 'add', '-A')
        cls._git(dest, 'commit', '-m', 'fixture 2.0.0')
        # Simulate the PERF re-record a real train lands before its release
        # commit (round-20 F20-PERF-06): the fake bump rewrites Demo/sample
        # version pins, and those projects count as measurement inputs now,
        # so the recording line must cite the fixture bump commit itself or
        # the currency gate trips on the fixture's own bump.
        _head_sha = subprocess.run(['git', 'rev-parse', 'HEAD'], cwd=dest, capture_output=True, text=True).stdout.strip()
        _perf = dest / 'docs/PERF.md'
        _raw = _perf.read_bytes()
        _m = re.search(rb'\(commit `([0-9a-f]{40})`', _raw)
        assert _m and _raw.count(_m.group(1)) == 1
        _perf.write_bytes(_raw.replace(_m.group(1), _head_sha.encode(), 1))
        cls._git(dest, 'add', '-A')
        cls._git(dest, 'commit', '-m', 'fixture PERF re-record')
        return dest

    @staticmethod
    def _run_check(root):
        env = dict(os.environ)
        env['CRYSTAL_SKIP_PERF_VERIFY'] = '1'
        return subprocess.run([sys.executable, str(root / 'tools/bump_version.py'), '--check'], cwd=root, env=env, capture_output=True, text=True, timeout=300)

    def _case_copy(self, name):
        dest = pathlib.Path(self._tmp) / name
        shutil.copytree(self.base, dest)
        return dest

    def test_valid_fixture_passes(self):
        result = self._run_check(self.base)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_missing_waiver_fails(self):
        root = self._case_copy('nowaiver')
        rel = root / 'docs/RELEASE.md'
        kept = [l for l in rel.read_text(encoding='utf-8-sig').splitlines() if not l.startswith('- **Waiver for 2.0.0**')]
        rel.write_text('\n'.join(kept) + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('Waiver for 2.0.0', result.stdout + result.stderr)

    def test_missing_historical_summary_fails(self):
        # Round-21 F21-PM-04: deleting an older release summary must fail --check
        # even though only the current version's summary was gated before.
        root = self._case_copy('missingsummary')
        (root / 'docs/releases/1.43.0.md').unlink()
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('1.43.0', result.stdout + result.stderr)

    def test_short_migration_bullet_fails(self):
        root = self._case_copy('shortmig')
        mig = root / 'docs/MIGRATION.md'
        edited = [('- **2.0.0** ' + chr(8212) + ' short.') if l.startswith('- **2.0.0**') else l for l in mig.read_text(encoding='utf-8-sig').splitlines()]
        mig.write_text('\n'.join(edited) + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('120', result.stdout + result.stderr)

    def test_undated_section_fails(self):
        root = self._case_copy('undated')
        changelog = root / 'CHANGELOG.md'
        edited = [('## [2.0.0]') if l.startswith('## [2.0.0]') else l for l in changelog.read_text(encoding='utf-8-sig').splitlines()]
        changelog.write_text('\n'.join(edited) + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('has no date', result.stdout + result.stderr)

    def test_wrong_gate_total_literal_fails(self):
        # Round-20 F20-OPS-02: a per-TFM literal drifting from its pinned list
        # must fail --check before it can fail a release run.
        root = self._case_copy('wrongpin')
        ci = root / '.github/workflows/ci.yml'
        _text = ci.read_text(encoding='utf-8-sig')
        _old = "'test-results-net10' = 786"
        self.assertEqual(_text.count(_old), 1)
        ci.write_text(_text.replace(_old, "'test-results-net10' = 785", 1), encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('test-results-net10', result.stdout + result.stderr)


class ThemeDiffSetTests(unittest.TestCase):
    def test_collect_merges_scheme_variants(self):
        values = {}
        bv._collect_fingerprints(values, {"K": ("Brush", (("Color", "red"),), "", ())})
        bv._collect_fingerprints(values, {"K": ("Brush", (("Color", "blue"),), "", ())})
        self.assertEqual(len(values["K"]), 2)

    def test_value_changes_ignore_traversal_order(self):
        old = {"K": {("Brush", (("Color", "red"),), "", ()), ("Brush", (("Color", "blue"),), "", ())}}
        new = {"K": {("Brush", (("Color", "blue"),), "", ()), ("Brush", (("Color", "red"),), "", ())}}
        self.assertEqual(bv._theme_value_changes(old, new), [])

    def test_value_changes_detect_real_change(self):
        old = {"K": {("Brush", (("Color", "red"),), "", ())}}
        new = {"K": {("Brush", (("Color", "green"),), "", ())}}
        self.assertEqual(bv._theme_value_changes(old, new), ["K"])

    def test_fingerprints_ignore_leading_bom(self):
        ns = 'xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"'
        plain = f"<SolidColorBrush {ns} x:Key=\"K\" Color=\"#FFF\" />"
        self.assertEqual(bv._theme_key_fingerprints(chr(65279) + plain), bv._theme_key_fingerprints(plain))
        self.assertIn("K", bv._theme_key_fingerprints(chr(65279) + plain))


if __name__ == "__main__":
    unittest.main()
