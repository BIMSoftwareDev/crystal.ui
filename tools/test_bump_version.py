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
import json
import pathlib
import re
import sys
import os
import shutil
import subprocess
import tempfile
import unittest
import unittest.mock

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

    def test_obsolete_de_novo_error_member_is_breaking(self):
        # Round-28 F28-CON-01: clean member -> [Obsolete(error: true)] in one step is
        # the same breaking flip as the already-obsolete path, never a plain transition.
        new = self.variant("  method System.Void Draw()\n",
                           "  method [obsolete: Use Other. Removal in 2.0., error] System.Void Draw()\n")
        result = self.classify(new)
        self.assertTrue(result["breaking"], result["reasons"])
        self.assertTrue(any("error flip" in r for r in result["reasons"]), result["reasons"])
        self.assertEqual(result["deprecated_transitions"], 1)

    def test_obsolete_de_novo_error_type_is_breaking(self):
        new = self.variant("type Ns.Widget :: class",
                           "type Ns.Widget [obsolete: Gone. Removal in 2.0., error] :: class")
        result = self.classify(new)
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
        # Round-23 F23-DOCS-06: plural UK stems are flagged too (the template README is gated).
        _uk = bv._uk_spelling_problems({"templates/crystal-revit-plugin/README.md": "Two behaviours and colours\nclean color behavior\n"})
        self.assertTrue(_uk and all(p.startswith("templates/crystal-revit-plugin/README.md:") for p in _uk))
        # Round-25 F25-I18N-02: widened stems flag UK forms, clean en-US forms stay clean.
        _uk2 = bv._uk_spelling_problems({"docs/LOCALIZATION.md": "organisation customised recognised minimised programme localisation organising localising favourable centred behavioural\norganization customized recognized minimized program localization organizing localizing favorable centered behavioral\n"})
        self.assertEqual(_uk2, ["docs/LOCALIZATION.md:1"])
        # Round-27 F27-I18N-01: colour/licenc word families gate too; US forms stay clean.
        _uk3 = bv._uk_spelling_problems({"docs/X.md": "coloured colouring\ncolor clean\n"})
        self.assertEqual(_uk3, ["docs/X.md:1"])
        # Round-28 F28-I18N-01: the labell.. family and the neighbouring -is-/-ence
        # stems gate; the en-US forms and 'priority' stay clean (prioritis, not priorit).
        _uk4 = bv._uk_spelling_problems({"docs/X.md": "labelled labelling summarised utilised finalising maximising prioritising specialising characterised defence offence aluminium storeys cheques practising\nlabeled labeling summarized utilized finalizing maximizing prioritizing specializing characterized defense offense aluminum stories checks practicing priority\n"})
        self.assertEqual(_uk4, ["docs/X.md:1"])
        self.assertEqual(bv._licence_spelling_problems({"NOTICE.md": "licenced software\nlicense licensed clean\n"}), ["NOTICE.md:1"])
        # Round-29 F29-I18N-01: honour/neighbour/artefact/acknowledgement and the wider
        # -our family gate, prefixed derivatives included; en-US forms, 'priority' and
        # the plural noun 'analyses' stay clean.
        _uk5 = bv._uk_spelling_problems({"docs/X.md": "honours neighbouring artefact acknowledgement labours rumours flavours harbours unorganised mislabelled dishonour\n"})
        self.assertEqual(_uk5, ["docs/X.md:1"])
        _uk6 = bv._uk_spelling_problems({"docs/X.md": "honors neighboring artifact acknowledgment labor flavor harbor unorganized mislabels relabeled priority analyses\n"})
        self.assertEqual(_uk6, [])
        self.assertEqual(bv._licence_spelling_problems({"NOTICE.md": "unlicenced software\nunlicensed license clean\n"}), ["NOTICE.md:1"])

    def test_living_doc_rels_pinned_and_present(self):
        # Round-27 F27-ARCH-06/F27-I18N-02: the tail is membership-pinned and every
        # rel exists (a missing rel fails _living_doc_problems instead of skipping).
        # Round-28 F28-I18N-03/F28-QA-05: the tail is glob-derived - root *.md minus
        # CHANGELOG.md and the dot-form README satellites (README.md stays), plus
        # .github, templates and samples globs - so a new English doc joins instead
        # of escaping. Round-29 F29-I18N-02: the derivation is recursive (docs and
        # .github trees; journals and release summaries excluded), hyphenated root
        # README-* topic docs join the tail, and every markdown file in the tree is
        # living or in a declared excluded bucket. Both derivation mirrors must agree.
        _tail = {p.name for p in bv.ROOT.glob("*.md") if p.name != "CHANGELOG.md"
                 and not (p.name.startswith("README.") and p.name != "README.md")}
        _tail |= {p.relative_to(bv.ROOT).as_posix() for p in (bv.ROOT / ".github").rglob("*.md")}
        _tail |= {p.relative_to(bv.ROOT).as_posix() for p in (bv.ROOT / "templates").rglob("*.md")}
        _tail |= {p.relative_to(bv.ROOT).as_posix() for p in (bv.ROOT / "samples").rglob("*.md")}
        _docs = {p.relative_to(bv.ROOT).as_posix() for p in (bv.ROOT / "docs").rglob("*.md")
                 if p.relative_to(bv.ROOT).parts[1] != "releases"
                 and not (len(p.relative_to(bv.ROOT).parts) == 2 and p.name.startswith("AUDIT-"))}
        self.assertEqual(set(bv._living_doc_rels()), _docs | _tail)
        self.assertEqual(bv._unclassified_md_rels(bv.ROOT), [])
        for _rel in bv._living_doc_rels():
            self.assertTrue((bv.ROOT / _rel).exists(), _rel)

    def test_headline_english_zero_anchor_fails(self):
        # Round-27 F27-QA-05: the English headline is the reference, so a zero
        # headline count there fails instead of moving every satellite to 0.
        import unittest.mock as _mock
        with tempfile.TemporaryDirectory() as _tmp:
            _root = pathlib.Path(_tmp)
            (_root / "docs").mkdir()
            (_root / "README.md").write_text("net10.0-windows headline\n[![CI] badge\n2025.5 below the segment\n", encoding="utf-8")
            with _mock.patch.object(bv, "ROOT", _root):
                _problems = "\n".join(bv._living_doc_problems())
            self.assertIn("README.md:headline-2025.5-count0", _problems)

    def test_living_doc_headline_and_topology_pins(self):
        # Round-25 F25-I18N-01/F25-DOCS-01/F25-CON-01: satellite headline token counts,
        # the PERF/EXECUTED plural-leg bans and the stale publish floor all fail locally.
        import unittest.mock as _mock
        with tempfile.TemporaryDirectory() as _tmp:
            _root = pathlib.Path(_tmp)
            (_root / "README.md").write_text("net10.0-windows net48 Revit 2024 2025.5\n", encoding="utf-8")
            (_root / "README.de.md").write_text("net10.0-windows net48 Revit 2024\n", encoding="utf-8")
            (_root / "docs").mkdir()
            (_root / "docs" / "PERF.md").write_text("The per-TFM test total\n", encoding="utf-8")
            (_root / "docs" / "EXECUTED-COVERAGE.md").write_text("on every leg\n", encoding="utf-8")
            (_root / "docs" / "RELEASE.md").write_text("supports releases >= v1.3.7\n", encoding="utf-8")
            with _mock.patch.object(bv, "ROOT", _root):
                _problems = "\n".join(bv._living_doc_problems())
            self.assertIn("README.de.md:2025.5-count", _problems)
            self.assertIn("docs/PERF.md (F25-DOCS-01)", _problems)
            self.assertIn("docs/EXECUTED-COVERAGE.md (F25-DOCS-01)", _problems)
            self.assertIn("stale publish floor in docs/RELEASE.md (F25-CON-01)", _problems)

    def test_recorder_segments_do_not_compound(self):
        # Round-22 F22-PERF-01: applying the recorder segment rewrites twice must
        # keep exactly one spread/warm/first-ever segment (no compounding); round-23
        # F23-PERF-01/03 extend the same count discipline to reps + 144-DPI segments;
        # round-25 F25-PERF-04 feeds len-5 rep fakes (recorder asserts at transcription).
        import importlib.util
        _root = pathlib.Path(__file__).resolve().parents[1]
        _spec = importlib.util.spec_from_file_location('perf_rerecord', _root / 'tools' / 'perf_rerecord.py')
        _mod = importlib.util.module_from_spec(_spec)
        _spec.loader.exec_module(_mod)
        _text = (_root / 'docs' / 'PERF.md').read_text(encoding='utf-8-sig')
        def _fake(spread, warm_ms):
            return {'net10': {'theme': [10.0, 9.0, 8.0], 'hc_first': 5.0, 'cache_hit': 6.0,
                             'switch_worst': [7.0, 8.0], 'cold_switch': 1.0, 'settheme': [2.0, 3.0],
                             'cards144': 4.0, 'large_switch': 11.0, 'large_show': 12.0,
                             'set_reps': [[2.0, 3.0, 4.0, 5.0, 6.0], [4.0, 5.0, 6.0, 7.0, 8.0]], 'pumped_reps': [[6.0, 7.0, 8.0, 9.0, 10.0], [8.0, 9.0, 10.0, 11.0, 12.0]], 'fresh': [1.0, 2.0, 3.0, 6.0], 'fresh_ranges': [0.1, 0.2, 0.3, 0.4],
                             'spread_max': spread, 'warm_search': [99.0, warm_ms]}}
        _t1, _, _ = _mod.apply_segments(_text, _fake(0.5, 1.5), 'the test recording', '2026-12-29', '0' * 40, '999999', 100, pumped_watch=135)
        _t2, _, _ = _mod.apply_segments(_t1, _fake(9.9, 9.9), 'the test recording', '2026-12-29', '0' * 40, '999999', 100, pumped_watch=135)
        self.assertEqual(_t2.count('Allocation probe spreads at'), 1)
        self.assertEqual(_t2.count('Warm `PackIcon.Search` min-of-3'), 1)
        self.assertEqual(_t2.count('first-ever HighContrast'), 1)
        self.assertEqual(_t2.count('One 144-DPI resize rep'), 1)
        self.assertEqual(_t2.count('SetTheme reps recorded at'), 1)
        self.assertEqual(_t2.count('pumped reps recorded at'), 1)
        self.assertEqual(_t2.count('first window in a fresh process'), 1)
        self.assertIn('9.9 MB', _t2)
        self.assertIn('large-shape', _t2)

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
        _line = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-12-28: conscious re-decision recorded (#25) on the count evidence for this train until 1.43.0\n"
        self.assertTrue(bv._trigger_review_ok(_line, "1.42.0", _today, 25))
        self.assertFalse(bv._trigger_review_ok("", "1.42.0", _today))
        _future = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2027-01-01: future-dated until 1.43.0\n"
        self.assertFalse(bv._trigger_review_ok(_future, "1.42.0", _today))
        _lapsed = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-01-01: lapsed until 2026-06-01\n"
        self.assertFalse(bv._trigger_review_ok(_lapsed, "1.42.0", _today))
        _wrong = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-12-28: wrong horizon until 1.44.0\n"
        self.assertFalse(bv._trigger_review_ok(_wrong, "1.42.0", _today))
        _unlabelled = "- **Trigger review** " + chr(8212) + " reviewed 2026-12-28: conscious re-decision recorded on the count evidence for this train until 1.43.0\n"
        self.assertFalse(bv._trigger_review_ok(_unlabelled, "1.42.0", _today))
        _other = "- **Trigger review for 1.41.0** " + chr(8212) + " reviewed 2026-12-28: conscious re-decision recorded on the count evidence for this train until 1.42.0\n"
        self.assertFalse(bv._trigger_review_ok(_other, "1.42.0", _today))
        # Round-26 F26-PM-02: a 1-char reason and postponement boilerplate never satisfy.
        _short = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-12-28: x until 1.43.0\n"
        self.assertFalse(bv._trigger_review_ok(_short, "1.42.0", _today))
        _boiler = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-12-28: the gate is re-reviewed before the next MINOR and the mandate simply rolls forward until 1.43.0\n"
        self.assertFalse(bv._trigger_review_ok(_boiler, "1.42.0", _today))
        # Round-27 F27-PM-02: the shipped #30 sentence skeleton, retargeted, is boilerplate.
        _skeleton = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-12-28: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train, so the publish-or-pause mandate is re-decided for this train on the recorded count evidence until 1.43.0\n"
        self.assertFalse(bv._trigger_review_ok(_skeleton, "1.42.0", _today))
        # Round-27 F27-PM-01: duplicate trigger lines for one train never validate.
        self.assertFalse(bv._trigger_review_ok(_line + _line, "1.42.0", _today))
        # Round-28 F28-PM-02: the computed count binds (#25, not any retargeted digits)
        # and a github-only reason must name the unprovisioned key.
        self.assertFalse(bv._trigger_review_ok(_line.replace("(#25) ", ""), "1.42.0", _today, 25))
        _bound = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-12-28: conscious re-decision recorded (#25) while NUGET_API_KEY remains unprovisioned for this train until 1.43.0\n"
        self.assertTrue(bv._trigger_review_ok(_bound, "1.42.0", _today, 25))
        self.assertFalse(bv._trigger_review_ok(_bound.replace("(#25)", "(#99)"), "1.42.0", _today, 25))
        _nokey = "- **Trigger review for 1.42.0** " + chr(8212) + " reviewed 2026-12-28: conscious re-decision (#25) github-only deferral of the fork decision again here until 1.43.0\n"
        self.assertFalse(bv._trigger_review_ok(_nokey, "1.42.0", _today, 25))
        # Round-29 F29-PM-01: omitting the computed count never validates,
        # even when the reason carries a count token.
        self.assertFalse(bv._trigger_review_ok(_bound, "1.42.0", _today))
        self.assertFalse(bv._trigger_review_ok(_line, "1.42.0", _today))

    def test_pause_decision_helper(self):
        # Round-23 F23-PM-01: from 2.3.0 a re-forgiven MINOR needs a dated per-train
        # decision record; a boilerplate trigger line and a 'pause' outcome never satisfy it.
        _today = bv.datetime.date(2026, 12, 30)
        _good = "- **Pause decision for 2.3.0** " + chr(8212) + " decided 2026-12-29: github-only for this train (#30); re-decided at the next MINOR while NUGET_API_KEY remains unprovisioned.\n"
        self.assertTrue(bv._pause_decision_ok(_good, "2.3.0", _today, 30))
        self.assertTrue(bv._pause_decision_ok(_good.replace("github-only for this train (#30); re-decided at the next MINOR while NUGET_API_KEY remains unprovisioned", "publish run 12345678901 once the key is provisioned for this train."), "2.3.0", _today, 30))
        self.assertFalse(bv._pause_decision_ok("", "2.3.0", _today, 30))
        _boiler = "- **Trigger review for 2.3.0** " + chr(8212) + " reviewed 2026-12-29: the gate is re-reviewed before the next MINOR until 2.4.0.\n"
        self.assertFalse(bv._pause_decision_ok(_boiler, "2.3.0", _today, 30))
        _pause = "- **Pause decision for 2.3.0** " + chr(8212) + " decided 2026-12-29: pause - no MINOR train ships until the first publish.\n"
        self.assertFalse(bv._pause_decision_ok(_pause, "2.3.0", _today, 30))
        self.assertFalse(bv._pause_decision_ok(_good.replace("2026-12-29", "2027-01-15"), "2.3.0", _today, 30))
        self.assertFalse(bv._pause_decision_ok(_good, "2.4.0", _today, 30))
        # Round-24 F24-PM-01 negatives: published outcome word, boilerplate reason, stale date.
        self.assertFalse(bv._pause_decision_ok(_good.replace("github-only", "published somewhere over the rainbow"), "2.3.0", _today, 30))
        self.assertFalse(bv._pause_decision_ok(_good.replace("github-only for this train (#30); re-decided at the next MINOR while NUGET_API_KEY remains unprovisioned", "github-only; the gate is re-reviewed before the next MINOR until 2.4.0."), "2.3.0", _today, 30))
        self.assertFalse(bv._pause_decision_ok(_good.replace("2026-12-29", "2020-01-01"), "2.3.0", _today, 30))
        # Round-25 F25-PM-02: freshness horizon - a decision older than 366 days is stale.
        self.assertFalse(bv._pause_decision_ok(_good, "2.3.0", bv.datetime.date(2027, 12, 31), 30))
        # Round-26 F26-PM-02: filler after the outcome (+11 chars) is not a reason.
        self.assertFalse(bv._pause_decision_ok(_good.replace("github-only for this train (#30); re-decided at the next MINOR while NUGET_API_KEY remains unprovisioned", "github-only xxxxxxxxxxx"), "2.3.0", _today, 30))
        # Round-27 F27-PM-01: duplicate pause lines for one train never validate.
        self.assertFalse(bv._pause_decision_ok(_good + _good, "2.3.0", _today, 30))
        # Round-28 F28-PM-02: a github-only outcome without the key named fails.
        self.assertFalse(bv._pause_decision_ok(_good.replace("while NUGET_API_KEY remains unprovisioned", "until the fork is re-decided again"), "2.3.0", _today, 30))
        # Round-29 F29-PM-02: github-only without the count token fails even
        # with the key named; publish without a run citation fails; omitting
        # the count never validates either outcome.
        self.assertFalse(bv._pause_decision_ok(_good.replace(" (#30)", ""), "2.3.0", _today, 30))
        _pub_norun = _good.replace("github-only for this train (#30); re-decided at the next MINOR while NUGET_API_KEY remains unprovisioned", "publish once the key is provisioned for this train.")
        self.assertFalse(bv._pause_decision_ok(_pub_norun, "2.3.0", _today, 30))
        self.assertFalse(bv._pause_decision_ok(_good, "2.3.0", _today))

    def test_patch_justification_helper(self):
        # Round-22 F22-PM-03: PATCH set-time rejection / throw wording needs a documented citation.
        self.assertTrue(bv._patch_justification_ok('- Fixed a crash in the loader.'))
        self.assertTrue(bv._patch_justification_ok('- Radius now rejects at set time, restoring the documented behavior.'))
        self.assertFalse(bv._patch_justification_ok('- Radius now rejects at set time.'))
        self.assertFalse(bv._patch_justification_ok('- The setter no longer throws; it falls back silently.'))
        # Round-27 F27-PM-03: the bare documented-noun alternative is gone - a
        # restorative verb in the same bullet is required.
        self.assertFalse(bv._patch_justification_ok('- The setter no longer throws and now uses the documented fallback.'))
        self.assertFalse(bv._patch_justification_ok('- Radius now rejects at set time; the documented behavior of the UI guide says blue.'))
        self.assertFalse(bv._patch_justification_ok('- Throws ArgumentException when a size is set below zero instead of collapsing.'))
        self.assertTrue(bv._patch_justification_ok('- Throws ArgumentException when a size is set below zero instead of collapsing, restoring the documented behavior.'))
        # Round-24 F24-PM-05: synonym paraphrases gate the same way.
        self.assertFalse(bv._patch_justification_ok('- Raises ArgumentException when a size is set below zero.'))
        self.assertFalse(bv._patch_justification_ok('- Invalid values are refused at assignment time.'))
        self.assertFalse(bv._patch_justification_ok('- The setter validates and fails fast on negative input.'))
        self.assertTrue(bv._patch_justification_ok('- The setter validates and fails fast, restoring the documented behavior.'))
        # Round-25 F25-PM-03: "documented" must sit in the same bullet as the trigger.
        self.assertFalse(bv._patch_justification_ok('- Radius now rejects at set time.\n- The documented behavior is restored.'))
        self.assertTrue(bv._patch_justification_ok('- Radius now rejects at set time, restoring the documented behavior.\n- Unrelated bullet.'))
        # Round-26 F26-PM-03: an unrelated "documented" noun in the trigger bullet is not a citation.
        self.assertFalse(bv._patch_justification_ok('- Radius now rejects at set time; the documented UI style guide says blue.'))
        self.assertTrue(bv._patch_justification_ok('- Fixed a crash.\n- Documented in the migration guide.'))
        # Round-28 F28-PM-05: the probed out-of-stem paraphrases gate the same way.
        self.assertFalse(bv._patch_justification_ok('- Invalid values are no longer accepted at assignment.'))
        self.assertFalse(bv._patch_justification_ok('- Assignment now fails fast for out-of-range values.'))
        self.assertTrue(bv._patch_justification_ok('- Assignment now fails fast for out-of-range values, restoring the documented behavior.'))
        # Round-29 F29-PM-03: blocked/denied and the errors-immediately and
        # guards-against/triggers-an-exception paraphrases gate too.
        self.assertFalse(bv._patch_justification_ok('- Negative radii are blocked at assignment time.'))
        self.assertFalse(bv._patch_justification_ok('- Negative values are denied at assignment time.'))
        self.assertFalse(bv._patch_justification_ok('- Assignment errors immediately on out-of-range input.'))
        self.assertFalse(bv._patch_justification_ok('- Invalid input will error at assignment time.'))
        self.assertFalse(bv._patch_justification_ok('- The setter guards against negative radii.'))
        self.assertFalse(bv._patch_justification_ok('- A negative radius triggers an exception at assignment.'))
        self.assertTrue(bv._patch_justification_ok('- A negative radius triggers an exception, restoring the documented behavior.'))

    def test_current_record_helpers(self):
        # Round-22 F22-PM-04: current-train summary format + analyzer record presence.
        self.assertTrue(bv._current_summary_ok(b'Plain paragraph summary text here.\n'))
        self.assertFalse(bv._current_summary_ok(b'# Crystal.UI 2.1.0\n\nBody text.\n'))
        self.assertFalse(bv._current_summary_ok(bytes([0xEF, 0xBB, 0xBF]) + b'Plain paragraph summary text here.\n'))
        self.assertTrue(bv._analyzer_record_ok('- Analyzer pin checked against the nuget.org flat-container, stays 18.13.4.', '18.13.4'))
        self.assertTrue(bv._analyzer_record_ok('- Analyzer pin verified against the nuget.org flat-container index, pin 18.13.4.', '18.13.4'))
        # Round-26 F26-PM-03: the record must name its flat-container source on the line.
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin checked, stays 18.13.4.'))
        self.assertFalse(bv._analyzer_record_ok('- Fixed a crash in the loader.'))
        # Round-25 F25-CON-04: a stated version must equal the props pin.
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin checked against the nuget.org flat-container, stays 0.0.1.', '18.13.4'))
        self.assertTrue(bv._analyzer_record_ok('- Analyzer pin checked against the nuget.org flat-container, stays 18.13.4.', '18.13.4'))
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin verified against the nuget.org flat-container index.', '18.13.4'))
        self.assertTrue(bv._analyzer_record_ok('- Analyzer pin verified against the nuget.org flat-container index, pin 18.13.4.', '18.13.4'))
        # Round-27 F27-CON-05: the pin value must live on an analyzer record line,
        # not on an unrelated line elsewhere in the section.
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin verified against the nuget.org flat-container index.\n- The demo preset is 18.13.4.', '18.13.4'))
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin checked against the nuget.org flat-container.\n- notes: the demo stays 18.13.4', '18.13.4'))
        # Round-28 F28-CON-09: phrase, source and version must cohabit ONE analyzer
        # line; spread across two analyzer lines they no longer compose a pass.
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin checked\n- Analyzer pin stays 18.13.4 nuget.org flat-container', '18.13.4'))
        self.assertTrue(bv._analyzer_record_ok('- Analyzer pin checked.\n- Analyzer pin verified against the nuget.org flat-container, stays 18.13.4.', '18.13.4'))
        # Round-26 F26-CON-04: substring-bound versions and an empty pin fail closed.
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin verified against the nuget.org flat-container index, pin 18.13.45.', '18.13.4'))
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin verified against the nuget.org flat-container index, pin 118.13.4.', '18.13.4'))
        self.assertFalse(bv._analyzer_record_ok('- Analyzer pin checked against the nuget.org flat-container, stays 18.13.4.', ''))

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
            "_n = 12 if _sh in _a else 42",
            "for _i in range(_n): (_out / f'b{_i}.{_ext}').write_text('')",
            "",
        ]), encoding='utf-8')
        (_root / ".github" / "test-names" / "test-results-net10.txt").write_text("a\nb\nc\n", encoding='utf-8')
        _ci = _root / ".github" / "workflows" / "ci.yml"
        _shell_pin_line = 'if [ "$count" -ne 12 ]; then\n'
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
            "docs/SEMVER.md",  # F22-DOCS-09 UK-spelling gate reads SEMVER from the clone
            "Directory.Build.props",  # F25-CON-04 analyzer-pin read from the clone (copy-list regex requires a slash)
            "README.md",  # F25-I18N-01 headline-token source read (copy-list regex requires a slash)
            "docs/RELEASE.md", "docs/releases", "samples/CrystalClashRevitDemo/",
            "samples/CrystalClashRevitDemo/CrystalClashRevitDemo.csproj",
            "samples/CrystalClashRevitDemo/README.md", "src/Crystal.UI.Demo/",
            "src/Crystal.UI.Demo/ViewModels/DialogHostViewModel.cs",
            "src/Crystal.UI.Demo/ViewModels/SnackbarViewModel.cs",
            "src/Crystal.UI.Demo/Views/CardView.xaml", "src/Crystal.UI.Demo/Views/DialogHostView.xaml",
            "src/Crystal.UI/", "src/Crystal.UI/Crystal.UI.csproj", "src/Crystal.UI/Themes",
            "tests/Crystal.UI.Tests/VisualBaselines",  # F21-DOCS-01 golden-topology enumeration reads the clone tree
            "tests/Crystal.UI.Tests/VisualBaselines/views/card.png", "tests/Crystal.UI.Tests/VisualBaselines/views-dark/card.png", "tests/Crystal.UI.Tests/VisualBaselines/views-highcontrast/card.png", "docs/3.png",  # F26-UXW-01 card golden refresh gate reads via git diff in the clone
            "templates/Crystal.UI.Templates.csproj",
            "templates/crystal-revit-plugin/CrystalRevitPlugin.csproj", "tests/Crystal.UI.TemplateHost/",
            "tests/Crystal.UI.Tests/", "tests/Crystal.UI.Tests/PublicApi.snapshot.txt",
            "tests/Crystal.UI.Tests/StartupPerformanceTests.cs",
            "tests/Crystal.UI.Tests/FreshProcessProbeTests.cs",  # F26-PERF-01 fresh-budget read from the clone
            "tests/Crystal.UI.Tests/xunit.runner.json", "tools/extract_workflow_pwsh.py",
            "tests/Crystal.UI.LogicTests/coverlet.runsettings",  # F25-PERF-03 counted-input name
            "tests/Crystal.UI.FreshProbe/", "tests/Crystal.UI.LogicCore/", "tests/Crystal.UI.LogicTests/",  # F25-PERF-03 counted prefixes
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
        self.assertIsNone(bv._coverage_floor_margin_error([60.0], [63.8]))
        self.assertIsNone(bv._coverage_floor_margin_error([58.8], [63.8]))
        self.assertIsNotNone(bv._coverage_floor_margin_error([57.0], [63.8]))
        # Round-28 F28-QA-08: a second leg is refused, never silently truncated by zip.
        self.assertIsNotNone(bv._coverage_floor_margin_error([60.0, 57.0], [63.8, 60.0]))
        self.assertIsNotNone(bv._coverage_floor_margin_error([60.0], [63.8, 60.0]))

    def test_flaky_expiry(self):
        # Round-29 F29-PM-04: stub the run-citation probe on for this test -
        # shape-only citations must not depend on a live gh in the suite env.
        bv._RUN_CITATION_CACHE.clear()
        _orig_verified = bv._run_citation_verified
        bv._run_citation_verified = lambda _i: True
        self.addCleanup(lambda: setattr(bv, '_run_citation_verified', _orig_verified))
        self.addCleanup(bv._RUN_CITATION_CACHE.clear)
        # Round-22 F22-QA-01: a flaky row is flaky<TAB><until-version><TAB><class>;
        # HEAD reaching the until-version without renewal fails, a renewed row passes,
        # and the pre-expiry two-field shape is malformed.
        renewed = "flaky\t2.3.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
        self.assertEqual([], bv._flaky_expiry_problems(renewed, "2.2.1"))
        self.assertEqual([], bv._flaky_expiry_problems(renewed, "2.2.0"))
        expired = bv._flaky_expiry_problems(renewed, "2.3.0")
        self.assertEqual(1, len(expired))
        self.assertIn("expired at 2.3.0", expired[0])
        self.assertIn("ModalScope", expired[0])
        malformed = bv._flaky_expiry_problems("flaky\tCrystal.UI.Controls.CrystalWindow/ModalScope\n", "2.2.0")
        self.assertEqual(1, len(malformed))
        self.assertIn("until-version", malformed[0])
        # Round-25 F25-PM-01: renewal at the reaching MINOR train needs observing
        # run id evidence in that train's CHANGELOG section; PATCH trains do not.
        _renewed = "flaky\t2.4.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
        _ev = bv._flaky_expiry_problems(_renewed, "2.3.0", "- Flaky rows renewed to 2.4.0 deliberately.\n")
        self.assertEqual(1, len(_ev))
        self.assertIn("observing run id", _ev[0])
        self.assertEqual([], bv._flaky_expiry_problems(_renewed, "2.3.0", "- Flaky rows renewed to 2.4.0 for the Crystal group after observing run 12345678901.\n"))
        self.assertEqual([], bv._flaky_expiry_problems(_renewed, "2.2.1", "- No citation needed on a PATCH train.\n", _renewed))
        # Round-26 F26-PM-01: off-canonical horizons (2.5.0, and a PATCH until 2.3.1)
        # need the same citation at the .0 train; the canonical blind roll stays caught.
        _far = "flaky\t2.5.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
        _ev2 = bv._flaky_expiry_problems(_far, "2.3.0", "- Flaky rows renewed to 2.5.0 deliberately.\n")
        self.assertEqual(1, len(_ev2))
        self.assertIn("observing run id", _ev2[0])
        self.assertEqual([], bv._flaky_expiry_problems(_far, "2.3.0", "- Flaky rows renewed to 2.5.0 for the Crystal group after observing run 12345678901.\n"))
        _patch_until = "flaky\t2.3.1\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
        self.assertEqual(1, len(bv._flaky_expiry_problems(_patch_until, "2.3.0", "- Flaky rows renewed to 2.3.1 deliberately.\n")))
        # Round-27 F27-PM-07: an until-change vs the previous tag triggers the
        # per-group citation on any train kind; renewal wording is required on
        # the citing line; an unchanged until needs no citation on a PATCH train.
        _prev_rows = "flaky\t2.3.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
        _cur_rows = "flaky\t2.5.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
        self.assertTrue(bv._flaky_expiry_problems(_cur_rows, "2.3.5", "- No citation yet.\n", _prev_rows))
        self.assertEqual([], bv._flaky_expiry_problems(_cur_rows, "2.3.5", "- Flaky rows renewed to 2.5.0 for the Crystal group after observing run 12345678901.\n", _prev_rows))
        self.assertTrue(bv._flaky_expiry_problems(_cur_rows, "2.3.5", "- Crystal rows to 2.5.0 observing run 12345678901.\n", _prev_rows))
        self.assertEqual([], bv._flaky_expiry_problems(_cur_rows, "2.3.5", "- Nothing.\n", _cur_rows))
        # Round-28 F28-QA-03/F28-PM-03: one group's citation never discharges the other -
        # a CrystalRevitPlugin-only line leaves the Crystal group problem standing.
        _two = ("flaky\t2.5.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
                "flaky\t2.5.0\tCrystalRevitPlugin.Foo\n"
                "flaky\t2.5.0\tCrystalRevitPlugin.Bar\n")
        _two_prev = _two.replace("2.5.0", "2.3.0")
        _only_plugin = bv._flaky_expiry_problems(_two, "2.3.5", "- Flaky rows renewed to 2.5.0 for the CrystalRevitPlugin rows after observing run 12345678901.\n", _two_prev)
        self.assertEqual(1, len(_only_plugin))
        self.assertIn("(Crystal group, 1 rows)", _only_plugin[0])
        self.assertEqual([], bv._flaky_expiry_problems(_two, "2.3.5", "- Flaky rows renewed to 2.5.0 for the Crystal and CrystalRevitPlugin rows after observing run 12345678901.\n", _two_prev))
        # Round-28 F28-CON-06: digits inside the until-version never discharge the count.
        _until_digits = bv._flaky_expiry_problems("flaky\t2.5.0\tCrystalRevitPlugin.Foo\nflaky\t2.5.0\tCrystalRevitPlugin.Bar\n", "2.3.5", "- Flaky rows renewed to 2.5.0 after observing run 12345678901.\n", "flaky\t2.3.0\tCrystalRevitPlugin.Foo\nflaky\t2.3.0\tCrystalRevitPlugin.Bar\n")
        self.assertEqual(1, len(_until_digits))
        self.assertIn("CrystalRevitPlugin group, 2 rows", _until_digits[0])
        # Round-28 F28-CON-06: a brand-new row (absent from the previous allowlist)
        # carries the duty on a PATCH train; the unchanged Crystal group is cited here.
        _new_row = bv._flaky_expiry_problems("flaky\t2.5.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\nflaky\t2.5.0\tCrystalRevitPlugin.New\n", "2.3.5", "- Flaky rows renewed to 2.5.0 for the Crystal group after observing run 12345678901.\n", "flaky\t2.5.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n")
        self.assertEqual(1, len(_new_row))
        self.assertIn("CrystalRevitPlugin group, 1 rows", _new_row[0])
        # Round-28 F28-CON-06: no previous allowlist fails closed (duty assumed).
        self.assertTrue(bv._flaky_expiry_problems(_cur_rows, "2.3.5", "- Nothing.\n"))

    def test_flaky_citation_unverified_run_fails(self):
        # Round-29 F29-PM-04: a citation whose run does not verify (run
        # missing, not CI, or headSha past the train) never counts.
        _orig = bv._run_citation_verified
        bv._run_citation_verified = lambda _i: False
        self.addCleanup(lambda: setattr(bv, '_run_citation_verified', _orig))
        _renewed = "flaky\t2.4.0\tCrystal.UI.Controls.CrystalWindow/ModalScope\n"
        _problems = bv._flaky_expiry_problems(_renewed, "2.3.0", "- Flaky rows renewed to 2.4.0 for the Crystal group after observing run 12345678901.\n", _renewed)
        self.assertTrue(any('no per-group observing run id citation' in _p for _p in _problems), _problems)

    def test_run_citation_verified_with_stubbed_gh(self):
        # Round-29 F29-PM-04: a CI run at/before HEAD verifies; a non-CI run
        # or a headSha past HEAD does not (stubbed gh + git, no network).
        bv._RUN_CITATION_CACHE.clear()
        self.addCleanup(bv._RUN_CITATION_CACHE.clear)
        _head = subprocess.run(['git', 'rev-parse', 'HEAD'], cwd=bv.ROOT, capture_output=True, text=True).stdout.strip()
        def _fake(payload, ancestor_rc=0):
            def run(args, **kw):
                if args and args[0].endswith('gh'):
                    return subprocess.CompletedProcess(args, 0, stdout=json.dumps(payload), stderr='')
                if args and args[0] == 'git':
                    return subprocess.CompletedProcess(args, ancestor_rc, stdout='', stderr='')
                return subprocess.CompletedProcess(args, 0, stdout='', stderr='')
            return run
        _ok = {'databaseId': 12345678901, 'workflowName': 'CI', 'headSha': _head}
        with unittest.mock.patch.object(bv.shutil, 'which', lambda _n: '/fake/gh'), \
                unittest.mock.patch.object(bv.subprocess, 'run', _fake(_ok)):
            self.assertTrue(bv._run_citation_verified(12345678901))
        bv._RUN_CITATION_CACHE.clear()
        with unittest.mock.patch.object(bv.shutil, 'which', lambda _n: '/fake/gh'), \
                unittest.mock.patch.object(bv.subprocess, 'run', _fake(dict(_ok, workflowName='CodeQL'))):
            self.assertFalse(bv._run_citation_verified(12345678901))
        bv._RUN_CITATION_CACHE.clear()
        with unittest.mock.patch.object(bv.shutil, 'which', lambda _n: '/fake/gh'), \
                unittest.mock.patch.object(bv.subprocess, 'run', _fake(_ok, ancestor_rc=1)):
            self.assertFalse(bv._run_citation_verified(12345678901))

    def test_support_window_gate(self):
        # Round-25 F25-PM-04: dormant inside the window, stale promises fail after 2027-03-29.
        self.assertEqual([], bv._support_window_problems(bv.datetime.date(2026, 12, 31)))
        _late = bv._support_window_problems(bv.datetime.date(2027, 4, 1))
        self.assertTrue(_late and all("2027-03-29" in _p for _p in _late))
        # Round-26 F26-DOCS-04: ROADMAP, the removals doc and the MIGRATION
        # support-end bullet are living promises too (6 stale sites in all).
        # Round-27 F27-PM-04: the RELEASE.md expiry step names 2027-03-29 too, so
        # the runbook flags itself for a deliberate update once the window lapses (7 sites).
        self.assertEqual(7, len(_late))


class ThemeValueAndErrataTests(unittest.TestCase):
    """Round-17 F17-PM-01/F17-PM-02: errata scope and theme-key value fingerprints."""

    def test_errata_cannot_carry_api_break_in_1x(self):
        self.assertFalse(bv._errata_may_carry(True, 1))

    def test_errata_may_carry_theme_key_removal_in_1x(self):
        self.assertTrue(bv._errata_may_carry(False, 1))

    def test_errata_scope_unrestricted_from_2x(self):
        self.assertTrue(bv._errata_may_carry(True, 2))

    def test_breaking_step_gate(self):
        # Round-22 F22-ARCH-02: a breaking diff on a 2.x MINOR or PATCH train fails
        # even with a ### Breaking heading; only a MAJOR step may carry it (1.x errata
        # semantics stay with _errata_may_carry above).
        self.assertIsNotNone(bv._breaking_step_problem(True, "minor", 2, ["removed member"], [], "v2.2.0", "2.3.0"))
        self.assertIsNotNone(bv._breaking_step_problem(True, "patch", 2, [], ["Crystal.Brush.Old"], "v2.2.0", "2.2.1"))
        self.assertIsNone(bv._breaking_step_problem(True, "major", 2, ["removed member"], [], "v2.2.0", "3.0.0"))
        self.assertIsNone(bv._breaking_step_problem(False, "minor", 2, [], [], "v2.2.0", "2.3.0"))
        self.assertIsNone(bv._breaking_step_problem(True, "minor", 1, ["removed member"], [], "v1.44.0", "1.45.0"))
        problem = bv._breaking_step_problem(True, "patch", 2, [], ["Crystal.Brush.Old"], "v2.2.0", "2.2.1")
        self.assertIn("requires a MAJOR step", problem)
        self.assertIn("Crystal.Brush.Old", problem)
        # Round-23 F23-ARCH-03: an absent/irregular step kind over a breaking diff
        # fails closed (never passes silently); a MAJOR may carry theme removals.
        self.assertIsNotNone(bv._breaking_step_problem(True, None, 2, ["removed member"], [], "v2.2.0", "2.3.0"))
        self.assertIsNone(bv._breaking_step_problem(True, "major", 2, [], ["Crystal.Brush.Old"], "v2.2.0", "3.0.0"))
        # Theme value changes (F23-ARCH-03, docs/SEMVER.md): not a breaking diff -
        # they block PATCH via the additions branch in check() and ride MINOR with
        # no key-naming requirement (unlike removed keys).
        self.assertEqual(bv._step_kind((2, 2, 0), (2, 3, 0)), "minor")
        self.assertEqual(bv._step_kind((2, 2, 0), (3, 0, 0)), "major")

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
                # Round-26 slice 26-F: disable background maintenance in the fixture clone -
                # a detached auto-gc from the builder commits packs and unlinks loose objects
                # while _case_copy is copying the tree, racing the copytree.
                subprocess.run(['git', '-C', str(dest), 'config', 'gc.auto', '0'], capture_output=True)
                subprocess.run(['git', '-C', str(dest), 'config', 'maintenance.auto', 'false'], capture_output=True)
                return
            errors.append(' '.join(args[1:]) + '\n' + (run.stderr or run.stdout))
        raise AssertionError('git clone of the fixture source failed:\n' + '\n---\n'.join(errors))

    @classmethod
    def _make_valid_fixture(cls, dest):
        cls._clone_repo(dest)
        for rel in ('README.md', 'README.de.md', 'README.es.md', 'README.fr.md', 'README.it.md', 'README.ja.md', 'README.ko.md', 'README.pl.md', 'README.pt-BR.md', 'README.ru.md', 'README.zh-Hans.md', 'README.zh-Hant.md', 'README-nuget-eng.md', 'templates/README.md', 'templates/crystal-revit-plugin/README.md', 'tools/bump_version.py', 'tools/perf_consts.py', 'tools/snapshot_diff.py', 'tools/gen_2_0_removals.py', 'tools/contrast_audit.py', 'tools/test_contrast_audit.py', 'docs/RELEASE.md', 'docs/2.0-REMOVALS.md', 'docs/PERF.md', 'docs/EXECUTED-COVERAGE.md', 'docs/MIGRATION.md', 'docs/SEMVER.md', 'docs/COMPONENTS.md', 'SECURITY.md', 'docs/LOCALIZATION.md', 'docs/README.md', 'docs/ROADMAP.md', 'docs/REVIT-PLUGIN.md', '.github/workflows/ci.yml', '.github/workflows/publish.yml', '.github/coverage-allowlist.txt', '.github/SUPPORT.md', '.github/pull_request_template.md', 'Directory.Build.props', '.github/test-names/test-results-net10.txt', '.github/test-names/test-results-logic.txt', 'src/Crystal.UI/Theming/SharedResourceDictionary.cs', 'src/Crystal.UI/Themes/Resources/Icons.json'):
            (dest / rel).write_bytes((bv.ROOT / rel).read_bytes())
        # A clone of a release commit predates its tag: create the tree version's tag
        # locally so the single-step gate sees the previous release a later train would
        # (round-17 slice 17-D: the 1.36.0 release commit itself tripped this).
        _csproj = (dest / 'src/Crystal.UI/Crystal.UI.csproj').read_text(encoding='utf-8-sig')
        _tree_version = re.search(r'<Version>([^<]+)</Version>', _csproj).group(1)
        # Round-27 F27-QA-02: the simulated train derives from the tree version
        # (next MINOR, then the one after) instead of a hardcoded 2.4.0/2.5.0 pair,
        # so the fixture never goes stale at a real 2.4.0 tree.
        _tv = tuple(int(_p) for _p in _tree_version.split('.'))
        _sim = '.'.join(str(_p) for _p in (_tv[0], _tv[1] + 1, 0))
        _next = '.'.join(str(_p) for _p in (_tv[0], _tv[1] + 2, 0))
        _tags = subprocess.run(['git', 'tag', '-l', f'v{_tree_version}'], cwd=dest, capture_output=True, text=True).stdout.split()
        if f'v{_tree_version}' not in _tags:
            cls._git(dest, 'tag', f'v{_tree_version}')
        release = dest / 'docs/RELEASE.md'
        text = release.read_text(encoding='utf-8-sig')
        _stamp_n = len(re.findall(r"^- \*\*\d+\.\d+\.0\*\* " + chr(8212) + r" reviewed [^\n]*: re-forgiven", text, re.M)) + 1
        # Round-26 slices 26-E/26-F: the fixture simulates the next MINOR train ({_sim} derived)
        # and inserts its stamp/waiver/trigger/pause lines only when the real RELEASE.md
        # has none of its own for that train (duplicates trip the gates).
        if f'- **{_sim}** ' + chr(8212) + ' reviewed' not in text:
            stamp = f'- **{_sim}** ' + chr(8212) + f' reviewed 2026-12-29: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until {_next}. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #{_stamp_n} (since 1.19.0).\n'
            anchor = '- **1.37.0** ' + chr(8212) + ' reviewed'
            at = text.index(anchor)
            line_end = text.index('\n', at) + 1
            text = text[:line_end] + stamp + text[line_end:]
        if f'- **Waiver for {_sim}**' not in text:
            waiver = f'- **Waiver for {_sim}** ' + chr(8212) + f' granted 2026-12-29: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the {_sim} train continues under this waiver until {_next}.\n'
            anchor = '- **Waiver for 1.37.0** ' + chr(8212) + ' granted'
            at = text.index(anchor)
            line_end = text.index('\n', at) + 1
            text = text[:line_end] + waiver + text[line_end:]
        if f'- **Trigger review for {_sim}**' not in text:
            trigger = f'- **Trigger review for {_sim}** ' + chr(8212) + f' reviewed 2026-12-28: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train (#{_stamp_n} fixture); this train re-decides github-only while NUGET_API_KEY remains unprovisioned in the fixture, until {_next}.\n'
            anchor = f'- **Waiver for {_sim}**'
            at = text.index(anchor)
            line_end = text.index('\n', at) + 1
            text = text[:line_end] + trigger + text[line_end:]
        if f'- **Pause decision for {_sim}**' not in text:
            decision = f'- **Pause decision for {_sim}** ' + chr(8212) + f' decided 2026-12-29: github-only for this fixture train (#{_stamp_n}) while NUGET_API_KEY remains unprovisioned in the fixture; the pause is re-decided at the next MINOR.\n'
            anchor = f'- **Trigger review for {_sim}**'
            at = text.index(anchor)
            line_end = text.index('\n', at) + 1
            text = text[:line_end] + decision + text[line_end:]
        _fact_count = len(re.findall(r"^- \*\*\d+\.\d+\.0\*\* " + chr(8212) + r" reviewed [^\n]*: re-forgiven", text, re.M))
        text = re.sub(r"(unpublished trains since 1\.19\.0 \(the fact\): )\d+", rf"\g<1>{_fact_count}", text)
        release.write_text(text, encoding='utf-8')
        mig = dest / 'docs/MIGRATION.md'
        mtext = mig.read_text(encoding='utf-8-sig')
        if f'- **{_sim}** ' + chr(8212) not in mtext:
            bullet = f'- **{_sim}** ' + chr(8212) + ' Fixture MINOR for end-to-end checker coverage: no API change, this bullet exists so the fixture tree satisfies the migration gate exactly like a real release train would. Port guidance sentence for length. Port guidance sentence for length.\n'
            head_at = mtext.lower().index('what each release changed')
            midx = head_at + re.search(r'^- \*\*\d+\.\d+\.\d+\*\*', mtext[head_at:], re.M).start()
            mig.write_text(mtext[:midx] + bullet + mtext[midx:], encoding='utf-8')
        changelog = dest / 'CHANGELOG.md'
        ctext = changelog.read_text(encoding='utf-8-sig')
        _fixture_entry = f'- Fixture entry for the end-to-end checker tests. Analyzer pin checked against the nuget.org flat-container, stays 18.13.4.\n- Flaky rows renewed to {_next} for the Crystal and CrystalRevitPlugin rows after observing run 12345678901 (fixture evidence, round-25 F25-PM-01, round-27 F27-PM-07).\n'
        # Round-27 F27-QA-02: tree != _sim by derivation (the tree is always one MINOR
        # behind the simulated train), so the entry always starts under [Unreleased]
        # and the bump subprocess below always runs to {_sim}.
        ctext = ctext.replace('## [Unreleased]\n', '## [Unreleased]\n\n### Fixed\n\n' + _fixture_entry, 1)
        changelog.write_text(ctext, encoding='utf-8')
        # The fixture release renews flaky expirations at its own train, exactly as a
        # real train reaching an until-version must (round-22 F22-QA-01).
        _allow = dest / '.github/coverage-allowlist.txt'
        _allow.write_text(_allow.read_text(encoding='utf-8-sig').replace(f'flaky\t{_sim}\t', f'flaky\t{_next}\t'), encoding='utf-8')
        # Round-28 F28-QA-02: a fixture train reaching a drift-ledger expiry
        # dispositions it in the simulation (re-date to the next train with the
        # fixture evidence), exactly like the flaky renewal above - otherwise
        # the mechanical expiry gate fires on the valid fixture itself.
        _ledger = dest / 'docs/EXECUTED-COVERAGE.md'
        _ledger.write_text(_ledger.read_text(encoding='utf-8-sig').replace(f'Expires at {_sim}', f'Expires at {_next}'), encoding='utf-8')
        subprocess.run([sys.executable, str(dest / 'tools/bump_version.py'), _sim], cwd=dest, check=True, capture_output=True, text=True)
        # Simulate the card golden refresh a real train lands with its announcement bump
        # (round-26 F26-UXW-01 gate): the fixture cannot render WPF, so each baseline and
        # docs/3.png gains a trailing byte (docs/3.png/views parity is preserved).
        for _rel in bv.CARD_GOLDEN_PATHS:
            _golden = dest / _rel
            _dims = cls._png_dims_ok(_golden)
            assert _dims and _dims[0] > 0 and _dims[1] > 0, _rel
            _golden.write_bytes(_golden.read_bytes() + b'\n')
            assert cls._png_dims_ok(_golden) == _dims, _rel
        (dest / f'docs/releases/{_sim}.md').write_text('Fixture human summary for the end-to-end checker tests, deliberately longer than forty characters.\n', encoding='utf-8')
        cls._git(dest, 'add', '-A')
        cls._git(dest, 'commit', '-m', f'fixture {_sim}')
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
    def _png_dims_ok(path):
        # Round-28 F28-QA-07: chunk-CRC walk + IHDR dimensions (the fixture cannot
        # render WPF pixels, but a truncated/garbage "golden" must not pass by bytes).
        import binascii
        import struct
        data = path.read_bytes()
        if not data.startswith(b'\x89PNG\r\n\x1a\n'):
            return None
        dims = None
        off = 8
        while off + 8 <= len(data):
            length = struct.unpack('>I', data[off:off + 4])[0]
            ctype = data[off + 4:off + 8]
            chunk = data[off + 8:off + 8 + length]
            stored = struct.unpack('>I', data[off + 8 + length:off + 12 + length])[0]
            if binascii.crc32(ctype + chunk) & 0xffffffff != stored:
                return None
            if ctype == b'IHDR':
                dims = struct.unpack('>II', chunk[:8])
            if ctype == b'IEND':
                return dims
            off += 12 + length
        # Round-29 F29-QA-07: no IEND reached - truncated golden, no pass.
        return None

    def test_png_dims_ok_requires_iend(self):
        # Round-29 F29-QA-07: a truncated golden (IHDR present, IEND missing or
        # a cut chunk) never passes by dimensions alone.
        import binascii
        import struct
        def _chunk(typ, payload):
            return struct.pack('>I', len(payload)) + typ + payload + struct.pack('>I', binascii.crc32(typ + payload) & 0xffffffff)
        _ihdr = _chunk(b'IHDR', struct.pack('>IIBBBBB', 3, 2, 8, 2, 0, 0, 0))
        with tempfile.TemporaryDirectory() as _tmp:
            _p = pathlib.Path(_tmp) / 'x.png'
            _p.write_bytes(b'\x89PNG\r\n\x1a\n' + _ihdr)
            self.assertIsNone(self._png_dims_ok(_p))
            _p.write_bytes(b'\x89PNG\r\n\x1a\n' + _ihdr + b'\x00\x00')
            self.assertIsNone(self._png_dims_ok(_p))
            _p.write_bytes(b'\x89PNG\r\n\x1a\n' + _ihdr + _chunk(b'IEND', b''))
            self.assertEqual((3, 2), self._png_dims_ok(_p))

    @staticmethod
    def _run_check(root):
        env = dict(os.environ)
        env['CRYSTAL_SKIP_PERF_VERIFY'] = '1'
        return subprocess.run([sys.executable, str(root / 'tools/bump_version.py'), '--check'], cwd=root, env=env, capture_output=True, text=True, timeout=300)

    def _case_copy(self, name):
        dest = pathlib.Path(self._tmp) / name
        shutil.copytree(self.base, dest)
        return dest

    @staticmethod
    def _sim_version(root):
        # Round-27 F27-QA-02: the fixture-built copy already sits at the simulated
        # train, so mutations derive it from the copy csproj instead of hardcoding.
        _cs = (root / 'src/Crystal.UI/Crystal.UI.csproj').read_text(encoding='utf-8-sig')
        return re.search(r'<Version>([^<]+)</Version>', _cs).group(1)

    @staticmethod
    def _prev_tag(root, sim):
        _sim_t = tuple(int(_p) for _p in sim.split('.'))
        _out = subprocess.run(['git', 'tag', '--merged', 'HEAD', '--list', 'v*.*.*'],
                              cwd=root, capture_output=True, text=True, check=True).stdout.split()
        _cands = []
        for _tag in _out:
            _v = _tag[1:] if _tag.startswith('v') else _tag
            try:
                _vt = tuple(int(_p) for _p in _v.split('.'))
            except ValueError:
                continue
            if len(_vt) == 3 and _vt < _sim_t:
                _cands.append((_vt, _tag))
        return max(_cands)[1]

    def test_valid_fixture_passes(self):
        result = self._run_check(self.base)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_flaky_renewal_without_observing_run_id_fails(self):
        # Round-25 F25-PM-01: removing the observing-run-id citation from the
        # fixture train's CHANGELOG section reddens --check on exactly that gate.
        root = self._case_copy('flakynorun')
        changelog = root / 'CHANGELOG.md'
        # Round-26 slices 26-E/26-F: the simulated 2.4.0 train section carries its own
        # observing-run citations, so the mutation strips every run-id citation line.
        kept = [l for l in changelog.read_text(encoding='utf-8-sig').splitlines() if not re.search(r"\brun\s+`?\d{5,}`?", l)]
        changelog.write_text('\n'.join(kept) + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('observing run id', result.stdout + result.stderr)

    def test_living_set_gates_cover_previously_uncovered_roadmap(self):
        # Round-26 F26-DOCS-05/F26-I18N-02: the derived living set feeds the UK,
        # licence and plural-leg scans, so a seeded violation in docs/ROADMAP.md
        # (previously outside every tuple) fails --check on all three gates.
        root = self._case_copy('livingroadmap')
        roadmap = root / 'docs/ROADMAP.md'
        roadmap.write_text(roadmap.read_text(encoding='utf-8-sig') + '\norganising the licence on every leg\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('docs/ROADMAP.md', out)
        self.assertIn('every leg', out)
        self.assertIn('licence', out)

    def test_headline_2025_5_outside_headline_segment_fails(self):
        # Round-26 F26-I18N-01: moving a 2025.5 token out of the headline segment
        # (whole-file count preserved) fails the headline-segment pin.
        root = self._case_copy('headlinemove')
        de = root / 'README.de.md'
        text = de.read_text(encoding='utf-8-sig')
        head, tail = text.split('[![CI]', 1)
        de.write_text(head.replace('2025.5', '', 1) + '[![CI]' + tail + '2025.5\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('README.de.md:headline-2025.5', out)
        self.assertNotIn('README.de.md:2025.5-count', out)

    def test_nuget_headline_segment_outside_fails(self):
        # Round-27 F27-QA-05: the generated nuget README headline segment is pinned too.
        root = self._case_copy('nugetheadline')
        nuget = root / 'README-nuget-eng.md'
        text = nuget.read_text(encoding='utf-8-sig')
        head, tail = text.split('[![CI]', 1)
        nuget.write_text(head.replace('2025.5', '', 1) + '[![CI]' + tail + '2025.5\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('README-nuget-eng.md:headline-2025.5', result.stdout + result.stderr)

    def test_living_set_uk_only_seed_fails_on_uk_gate(self):
        # Round-27 F27-QA-04: the UK gate is isolated - a UK-only seed fails on the
        # British-spellings problem text alone (leg/licence seeds stay out of it).
        root = self._case_copy('livingukonly')
        roadmap = root / 'docs/ROADMAP.md'
        roadmap.write_text(roadmap.read_text(encoding='utf-8-sig') + '\norganising the workshop\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('British spellings', out)
        self.assertIn('docs/ROADMAP.md', out)

    def test_living_set_new_docs_file_joins_the_set(self):
        # Round-27 F27-QA-04: a brand-new docs/*.md joins the derived living set.
        root = self._case_copy('livingzz')
        (root / 'docs' / 'ZZ1919.md').write_text('planned on every leg\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('docs/ZZ1919.md', out)
        self.assertIn('every leg', out)
        # Round-28 F28-I18N-03: a brand-new root *.md joins the glob-derived tail
        # and gates on UK spelling (CHANGELOG/satellites stay excluded).
        root = self._case_copy('livingrootzz')
        (root / 'ZZROOT1919.md').write_text('labelled in the new root doc\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('British spellings', out)
        self.assertIn('ZZROOT1919.md', out)
        # Round-29 F29-I18N-02: a nested docs guide and a hyphenated root README topic
        # doc join the living set and gate on UK spelling.
        root = self._case_copy('livingnestedzz')
        (root / 'docs' / 'guide').mkdir(parents=True, exist_ok=True)
        (root / 'docs' / 'guide' / 'ZZ1919.md').write_text('labelled in the nested doc\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('British spellings', out)
        self.assertIn('docs/guide/ZZ1919.md', out)
        root = self._case_copy('livingreadmetopiczz')
        (root / 'README-dev1919.md').write_text('labelled in the topic doc\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('British spellings', out)
        self.assertIn('README-dev1919.md', out)
        # Round-29 F29-I18N-02: a markdown doc in an unglobbed tree (tools/) is not
        # living - it fails loud as unclassified until classified deliberately.
        root = self._case_copy('livingtoolszz')
        (root / 'tools' / 'ZZ1919.md').write_text('planned on every leg\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('unclassified markdown', out)
        self.assertIn('tools/ZZ1919.md', out)
        # Round-28 F28-QA-02: a drift-ledger row expiring at the tree version fails
        # until it is dispositioned.
        root = self._case_copy('ledgerzz')
        _tree = re.search(r'<Version>([^<]+)</Version>', (root / 'src' / 'Crystal.UI' / 'Crystal.UI.csproj').read_text(encoding='utf-8-sig')).group(1)
        _ledger = root / 'docs' / 'EXECUTED-COVERAGE.md'
        _ledger.write_text(re.sub(r'Expires at \d+\.\d+\.\d+', f'Expires at {_tree}', _ledger.read_text(encoding='utf-8-sig')), encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0, result.stdout + result.stderr)
        out = result.stdout + result.stderr
        self.assertIn('golden drift ledger row expired', out)

    def test_plural_leg_bans_cover_perf_executed_release(self):
        # Round-27 F27-DOCS-02/F27-QA-04: one phrase tuple over the three flagship
        # files too - every leg in PERF/RELEASE and per-TFM in EXECUTED now fail.
        for _name, _rel, _seed in (('legperf', 'docs/PERF.md', 'every leg'),
                                   ('legexec', 'docs/EXECUTED-COVERAGE.md', 'per-TFM'),
                                   ('legrel', 'docs/RELEASE.md', 'every leg')):
            with self.subTest(case=_name):
                root = self._case_copy(_name)
                target = root / _rel
                target.write_text(target.read_text(encoding='utf-8-sig') + f'\n{_seed}\n', encoding='utf-8')
                result = self._run_check(root)
                self.assertNotEqual(result.returncode, 0, result.stdout + result.stderr)
                out = result.stdout + result.stderr
                self.assertIn(_rel, out)
                self.assertIn(_seed, out)

    def test_missing_waiver_fails(self):
        root = self._case_copy('nowaiver')
        _sim = self._sim_version(root)
        rel = root / 'docs/RELEASE.md'
        kept = [l for l in rel.read_text(encoding='utf-8-sig').splitlines() if not l.startswith(f'- **Waiver for {_sim}**')]
        rel.write_text('\n'.join(kept) + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn(f'Waiver for {_sim}', result.stdout + result.stderr)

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
        _sim = self._sim_version(root)
        edited = [(f'- **{_sim}** ' + chr(8212) + ' short.') if l.startswith(f'- **{_sim}**') else l for l in mig.read_text(encoding='utf-8-sig').splitlines()]
        mig.write_text('\n'.join(edited) + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('120', result.stdout + result.stderr)

    def test_undated_section_fails(self):
        root = self._case_copy('undated')
        changelog = root / 'CHANGELOG.md'
        _sim = self._sim_version(root)
        edited = [(f'## [{_sim}]') if l.startswith(f'## [{_sim}]') else l for l in changelog.read_text(encoding='utf-8-sig').splitlines()]
        changelog.write_text('\n'.join(edited) + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('has no date', result.stdout + result.stderr)

    def test_card_golden_gate_stale_goldens_fail(self):
        # Round-27 F27-QA-02: restoring the previous tag's card goldens after the
        # simulated announcement bump must redden --check on the card gate itself.
        root = self._case_copy('cardstale')
        _sim = self._sim_version(root)
        _prev = self._prev_tag(root, _sim)
        subprocess.run(['git', '-C', str(root), 'checkout', _prev, '--', *bv.CARD_GOLDEN_PATHS],
                       check=True, capture_output=True, text=True)
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('docs/3.png', out)
        self.assertIn('F26-UXW-01', out)

    def test_card_golden_gate_docs3_not_refreshed_fails(self):
        # Round-27 F27-QA-02: docs/3.png alone restored to the previous tag must
        # redden --check (the parity screenshot copy is part of the gate).
        root = self._case_copy('carddocs3')
        _sim = self._sim_version(root)
        _prev = self._prev_tag(root, _sim)
        subprocess.run(['git', '-C', str(root), 'checkout', _prev, '--', 'docs/3.png'],
                       check=True, capture_output=True, text=True)
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('docs/3.png', out)
        self.assertIn('F26-UXW-01', out)

    def test_card_gate_no_tag_snapshot_waiver_alone_fails(self):
        # Round-29 F29-QA-04: without a reachable previous tag, the snapshot
        # waiver alone no longer suppresses the card-gate problem - only
        # CRYSTAL_ALLOW_STALE_CARD_GOLDENS=1 waives the card gate.
        root = self._case_copy('cardnotag')
        _tags = subprocess.run(['git', '-C', str(root), 'tag', '--list', 'v*'], check=True, capture_output=True, text=True).stdout.split()
        for _tag in _tags:
            subprocess.run(['git', '-C', str(root), 'tag', '-d', _tag], check=True, capture_output=True, text=True)
        _prev_env = os.environ.get('CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT')
        os.environ['CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT'] = '1'
        try:
            result = self._run_check(root)
        finally:
            if _prev_env is None:
                os.environ.pop('CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT', None)
            else:
                os.environ['CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT'] = _prev_env
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('card-golden refresh check could not run', out)

    def _perf_case(self, name, mutate):
        # Round-27 F27-PERF-03: one clone-fixture PERF.md mutation per 26-C
        # hardening check, asserting the specific gate problem fires.
        root = self._case_copy(name)
        perf = root / 'docs/PERF.md'
        text = perf.read_text(encoding='utf-8-sig')
        text2 = mutate(text)
        self.assertNotEqual(text, text2)
        perf.write_text(text2, encoding='utf-8')
        return self._run_check(root)

    def test_perf_fresh_quote_removed_from_budgets_fails(self):
        def mutate(text):
            quote = 'icons 600 ms, theme 1500 ms, show 2000 ms, total 4000 ms'
            at = text.rfind(quote)
            assert at >= 0
            return text[:at] + text[at + len(quote):]
        result = self._perf_case('perffreshquote', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('fresh-budget quotes drift', result.stdout + result.stderr)

    def test_perf_fresh_median_over_budget_fails(self):
        def mutate(text):
            new, n = re.subn(r'first window in a fresh process \(report only\): icons [\d.]+ ms',
                             'first window in a fresh process (report only): icons 9999.0 ms', text, count=1)
            assert n == 1
            return new
        result = self._perf_case('perffreshmedian', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('fresh medians/ranges vs Fresh*BudgetMs', result.stdout + result.stderr)

    def test_perf_watch_token_flipped_fails(self):
        def mutate(text):
            assert text.count('watch: clear') >= 1
            return text.replace('watch: clear', 'watch: raised', 1)
        result = self._perf_case('perfwatchflip', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('watch token drift', result.stdout + result.stderr)

    def test_perf_pumped_table_pair_edited_fails(self):
        def mutate(text):
            new, n = re.subn(r'(\| Theme switch Light[^|]*\|) [\d.]+ ms / [\d.]+ ms', r'\1 1.1 ms / 1.1 ms', text, count=1)
            assert n == 1
            return new
        result = self._perf_case('perfpumpedtable', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('pumped table minima drift', result.stdout + result.stderr)

    def test_perf_dark_recording_over_budget_fails(self):
        def mutate(text):
            new, n = re.subn(r'Dark theme builds recorded [\d.]+ ms', 'Dark theme builds recorded 999.9 ms', text, count=1)
            assert n == 1
            return new
        result = self._perf_case('perfdarkbudget', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('not under ThemeBudgetMs', result.stdout + result.stderr)

    def test_perf_watch_suffix_without_raised_fails(self):
        # Round-28 F28-PERF-07: the escalation suffix without a raised recompute fails.
        def mutate(text):
            assert text.count('watch: clear') >= 1
            return text.replace('watch: clear', 'watch: raised (second consecutive raised recording - open a budget review)', 1)
        result = self._perf_case('perfwatchsuffix', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('watch token drift', result.stdout + result.stderr)

    def test_perf_rep_segment_duplicated_fails(self):
        # Round-29 F29-PERF-01: a duplicated SetTheme reps segment must parse
        # as exactly one pair of lists - the parser no longer takes the first.
        def mutate(text):
            _m = re.search(r'SetTheme reps recorded at [^:]+: Light->Dark \[[^\]]+\] ms, Dark->Light \[[^\]]+\] ms', text)
            assert _m, 'SetTheme reps segment not found'
            return text.replace(_m.group(0), _m.group(0) + ' ' + _m.group(0), 1)
        result = self._perf_case('perfreps2x', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('must parse as two 5-rep lists', result.stdout + result.stderr)

    def test_perf_coverage_sentence_duplicated_fails(self):
        # Round-28 F28-PERF-07: the anchored coverage sentence must match exactly once.
        def mutate(text):
            _m = re.search(r"[\d.]+ % \(net10\.0-windows; branch coverage [\d.]+ %\)", text)
            assert _m
            return text[:_m.end()] + ' ' + _m.group(0) + text[_m.end():]
        result = self._perf_case('perfcoverage2x', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('recorded coverage sentence must match exactly once', result.stdout + result.stderr)

    def test_perf_counts_sentence_edited_fails(self):
        # Round-28 F28-PERF-07: the anchored counts sentence binds the pinned lists.
        def mutate(text):
            new, n = re.subn(r"\((\d+) net10\.0-windows at", lambda m: f"({int(m.group(1)) + 1} net10.0-windows at", text, count=1)
            assert n == 1
            return new
        result = self._perf_case('perfcounts1', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('test-count sentence drift', result.stdout + result.stderr)

    def test_perf_icons_mb_edited_fails(self):
        # Round-28 F28-PERF-07: the Assembly-size Icons literal binds Icons.json bytes.
        def mutate(text):
            new, n = re.subn(r"`Icons\.json` [\d.]+ MB", '`Icons.json` 9.99 MB', text, count=1)
            assert n == 1
            return new
        result = self._perf_case('perficonsmb', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('Assembly-size drift', result.stdout + result.stderr)

    def test_perf_floor_quote_second_in_section_fails(self):
        # Round-28 F28-PERF-06: the floor quote anchors to the coverage-floors
        # section - a later raised-to value inside it is no longer the floor.
        def mutate(text):
            _old = 'raised to 64.0 % at the slice 23-B re-record'
            assert _old in text
            return text.replace(_old, _old + ' and raised to 99.0 % later', 1)
        result = self._perf_case('perffloorquote', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('coverage-floor drift', result.stdout + result.stderr)

    def test_perf_cache_entries_duplicate_fails(self):
        # Round-28 F28-PERF-06: the snapshot-cache entry count anchors exactly once.
        def mutate(text):
            _old = '(hit-refresh, 64 entries)'
            assert text.count(_old) == 1, text.count(_old)
            return text.replace(_old, _old + ' ' + _old, 1)
        result = self._perf_case('perfcache2x', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('snapshot-cache entry count drift', result.stdout + result.stderr)

    def test_perf_watch_token_duplicate_fails(self):
        # Round-28 F28-PERF-06: the durable watch token anchors exactly once.
        def mutate(text):
            _old = 'durable state round-25 F25-PERF-01: watch: clear'
            assert text.count(_old) == 1, text.count(_old)
            return text.replace(_old, _old + '; ' + _old, 1)
        result = self._perf_case('perfwatch2x', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('watch token must match exactly once', result.stdout + result.stderr)

    def test_perf_run_citation_duplicate_fails(self):
        # Round-28 F28-PERF-06: the opening run citation anchors exactly once.
        def mutate(text):
            _new, _n = re.subn(r'run `(\d{6,})`', r'run `\1` run `\1`', text, count=1)
            assert _n == 1
            return _new
        result = self._perf_case('perfrun2x', mutate)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('run citation must match exactly once', result.stdout + result.stderr)

    def test_pin_only_reorder_is_not_pin_only(self):
        # Round-28 F28-PERF-08: the pin-only comparison is ordered - swapped
        # lines are a measurement change, only semver bumps ride free.
        _orig = bv._diff_lines
        try:
            bv._diff_lines = lambda recorded, path: ['-Foo();', '-Bar();', '+Bar();', '+Foo();']
            self.assertFalse(bv._pin_only_changed('deadbeef', 'src/Crystal.UI.Demo/Views/CardView.xaml'))
            bv._diff_lines = lambda recorded, path: ['-<Version>2.3.9</Version>', '+<Version>2.3.10</Version>']
            self.assertTrue(bv._pin_only_changed('deadbeef', 'src/Crystal.UI/Crystal.UI.csproj'))
        finally:
            bv._diff_lines = _orig

    def test_pin_only_semver_scope_is_pin_contexts(self):
        # Round-29 F29-PERF-02: semver normalization rides only on pin shapes
        # (Version= attributes) and the Demo announcement surfaces - a bare
        # semver literal change in ordinary counted code is a measurement
        # change, while a genuine bump line still rides free.
        _orig = bv._diff_lines
        try:
            bv._diff_lines = lambda recorded, path: ['-        Assert.Contains("1.1.0", english);', '+        Assert.Contains("1.1.1", english);']
            self.assertFalse(bv._pin_only_changed('deadbeef', 'tests/Crystal.UI.Tests/ReadmeLocalizationTests.cs'))
            bv._diff_lines = lambda recorded, path: ['-Text="Crystal.UI 2.3.21"', '+Text="Crystal.UI 2.3.22"']
            self.assertTrue(bv._pin_only_changed('deadbeef', 'src/Crystal.UI.Demo/Views/CardView.xaml'))
            bv._diff_lines = lambda recorded, path: ['-    <PackageReference Include="X" Version="1.2.3" />', '+    <PackageReference Include="X" Version="1.2.4" />']
            self.assertTrue(bv._pin_only_changed('deadbeef', 'tests/Crystal.UI.Tests/Crystal.UI.Tests.csproj'))
        finally:
            bv._diff_lines = _orig

    def test_card_golden_ancestry_pre_bump_harvest_fails_e2e(self):
        # Round-28 F28-QA-07: goldens committed before the announcement change redden
        # --check on the ancestry gate through the full subprocess path.
        root = self._case_copy('cardancestry')
        _sim = self._sim_version(root)
        _prev = self._prev_tag(root, _sim)
        def _git(*args):
            subprocess.run(['git', '-C', str(root), '-c', 'user.email=t@t', '-c', 'user.name=t', *args], check=True, capture_output=True, text=True)
        _git('reset', '--soft', _prev)
        _git('commit', '-qm', 'pre-bump harvest', '--', *bv.CARD_GOLDEN_PATHS)
        _git('add', '-A')
        _git('commit', '-qm', 'fixture bump split')
        _head_sha = subprocess.run(['git', '-C', str(root), 'rev-parse', 'HEAD'], capture_output=True, text=True).stdout.strip()
        _perf = root / 'docs/PERF.md'
        _raw = _perf.read_bytes()
        _m = re.search(rb'\(commit `([0-9a-f]{40})`', _raw)
        assert _m and _raw.count(_m.group(1)) == 1
        _perf.write_bytes(_raw.replace(_m.group(1), _head_sha.encode(), 1))
        _git('add', '-A')
        _git('commit', '-qm', 'fixture PERF re-record split')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        out = result.stdout + result.stderr
        self.assertIn('before the announcement change', out)
        self.assertIn('F27-UXW-01', out)

    def test_duplicate_waiver_line_fails(self):
        # Round-28 F28-PM-01: two waiver lines for one train never validate (first-match
        # order must not decide), through the full --check path.
        root = self._case_copy('dupwaiver')
        _sim = self._sim_version(root)
        release = root / 'docs/RELEASE.md'
        text = release.read_text(encoding='utf-8-sig')
        _lines = [l for l in text.splitlines() if l.startswith(f'- **Waiver for {_sim}**')]
        self.assertEqual(1, len(_lines))
        release.write_text(text + _lines[0] + '\n', encoding='utf-8')
        result = self._run_check(root)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('past the publish-or-pause decision point', result.stdout + result.stderr)

    def _run_check_perf_stubbed(self, root, payload):
        # Round-28 F28-QA-07: PERF run verification exercised end-to-end (no blanket
        # waiver) against a sitecustomize gh stub carrying the recorded payload.
        stub_dir = pathlib.Path(self._tmp) / f"ghstub-{root.name}"
        stub_dir.mkdir(parents=True, exist_ok=True)
        (stub_dir / 'sitecustomize.py').write_text(
            "import json, os, shutil, subprocess\n"
            "_orig_run = subprocess.run\n"
            "_orig_which = shutil.which\n"
            "def _run(args, *a, **kw):\n"
            "    if args and args[0] == 'gh':\n"
            "        _payload = json.loads(os.environ.get('CRYSTAL_STUB_GH_JSON', '{}'))\n"
            "        _view_at = list(args).index('view') if 'view' in args else -1\n"
            "        _want = args[_view_at + 1] if 0 <= _view_at < len(args) - 1 else None\n"
            "        if _want and str(_want).isdigit():\n"
            "            _payload['databaseId'] = int(_want)\n"
            "        return subprocess.CompletedProcess(args, 0, stdout=json.dumps(_payload), stderr='')\n"
            "    return _orig_run(args, *a, **kw)\n"
            "def _which(cmd, *a, **kw):\n"
            "    if cmd == 'gh':\n"
            "        return 'gh'\n"
            "    return _orig_which(cmd, *a, **kw)\n"
            "subprocess.run = _run\n"
            "shutil.which = _which\n", encoding='utf-8')
        env = dict(os.environ)
        env.pop('CRYSTAL_SKIP_PERF_VERIFY', None)
        env['CRYSTAL_VERIFY_PERF_RUN'] = '1'
        env['PYTHONPATH'] = str(stub_dir) + os.pathsep + env.get('PYTHONPATH', '')
        env['CRYSTAL_STUB_GH_JSON'] = json.dumps(payload)
        return subprocess.run([sys.executable, str(root / 'tools/bump_version.py'), '--check'], cwd=root, env=env, capture_output=True, text=True, timeout=300)

    def test_perf_verify_exercised_with_stubbed_gh(self):
        # Round-28 F28-QA-07: without the waiver, the cited run/commit pair verifies
        # against the stubbed gh payload - and a wrong headSha reddens the gate.
        root = self._case_copy('perfstub')
        _perf = (root / 'docs/PERF.md').read_text(encoding='utf-8-sig')
        _sha = re.search(r"\(commit `([0-9a-f]{40})`", _perf).group(1)
        _run_id = int(re.search(r"run `(\d{6,})`", _perf[:4000]).group(1))
        _ok = {"databaseId": _run_id, "headSha": _sha, "workflowName": "CI",
               "jobs": [{"name": "Test (net10.0-windows)", "conclusion": "success"}]}
        result = self._run_check_perf_stubbed(root, _ok)
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)
        _bad = dict(_ok, headSha="0" * 40)
        result = self._run_check_perf_stubbed(root, _bad)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('cannot verify that run', result.stdout + result.stderr)

    def test_wrong_gate_total_literal_fails(self):
        # Round-20 F20-OPS-02: a per-TFM literal drifting from its pinned list
        # must fail --check before it can fail a release run.
        root = self._case_copy('wrongpin')
        ci = root / '.github/workflows/ci.yml'
        _text = ci.read_text(encoding='utf-8-sig')
        # Round-27 F27-QA-08: derive the mutant from the live ci.yml literal
        # instead of pinning 846 here (the harvest moves the literal deliberately).
        _m = re.search(r"'test-results-net10'\s*=\s*(\d+)", _text)
        self.assertIsNotNone(_m, 'ci.yml net10 total literal not found')
        _old = _m.group(0)
        self.assertEqual(_text.count(_old), 1)
        _new = re.sub(r'\d+$', str(int(_m.group(1)) + 1), _old)
        ci.write_text(_text.replace(_old, _new, 1), encoding='utf-8')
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


class AnnouncementGoldenGateTests(unittest.TestCase):
    # Round-26 F26-UXW-01: the pure decision core of the card golden refresh gate.
    def test_unchanged_announcements_need_no_golden_change(self):
        versions = {"a": "2.3.0", "b": "2.3.0"}
        self.assertEqual(bv._golden_refresh_problems("v2.3.0", versions, dict(versions), set()), [])

    def test_changed_announcements_with_all_goldens_changed_pass(self):
        self.assertEqual(bv._golden_refresh_problems("v2.3.0", {"a": "2.3.0"}, {"a": "2.3.1"}, set(bv.CARD_GOLDEN_PATHS)), [])

    def test_changed_announcements_with_stale_golden_fail(self):
        changed = set(bv.CARD_GOLDEN_PATHS) - {"docs/3.png"}
        problems = bv._golden_refresh_problems("v2.3.0", {"a": "2.3.0"}, {"a": "2.3.1"}, changed)
        self.assertEqual(len(problems), 1)
        self.assertIn("docs/3.png", problems[0])
        self.assertIn("F26-UXW-01", problems[0])

    def test_wording_only_change_with_stale_goldens_fails(self):
        # Round-28 F28-CON-07: same versions, announcement_changed=True -> refresh duty.
        versions = {"a": "2.3.0", "b": "2.3.0"}
        problems = bv._golden_refresh_problems("v2.3.0", versions, dict(versions), set(), announcement_changed=True)
        self.assertEqual(1, len(problems))
        self.assertIn("docs/3.png", problems[0])
        self.assertEqual([], bv._golden_refresh_problems("v2.3.0", versions, dict(versions), set(bv.CARD_GOLDEN_PATHS), announcement_changed=True))

    # Round-27 F27-UXW-01: ancestry tests over a scratch git repo. The four
    # announcement files carry the regexed version strings at 2.3.0; the card
    # paths start as v1 payloads. bv.ROOT is patched to the scratch repo.
    _ANNOUNCE_TEXTS = {
        'src/Crystal.UI.Demo/Views/CardView.xaml': 'A new version of Crystal.UI {v} is available.',
        'src/Crystal.UI.Demo/ViewModels/SnackbarViewModel.cs': '// update to version {v}',
        'src/Crystal.UI.Demo/Views/DialogHostView.xaml': 'the component library {v} dialog',
        'src/Crystal.UI.Demo/ViewModels/DialogHostViewModel.cs': '// Release publishing v{v}',
    }

    def _ancestry_repo(self, root):
        def git(*args):
            subprocess.run(['git', '-C', str(root), *args], check=True, capture_output=True, text=True)

        def write_announcements(version):
            for rel, template in self._ANNOUNCE_TEXTS.items():
                target = root / rel
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_text(template.format(v=version) + '\n', encoding='utf-8')

        def write_cards(payload):
            for rel in bv.CARD_GOLDEN_PATHS:
                target = root / rel
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_bytes(payload)

        def commit(message, *extra):
            git('add', '-A')
            git('-c', 'user.email=t@t', '-c', 'user.name=t', 'commit', '-qm', message, *extra)

        git('init', '-q')
        write_announcements('2.3.0')
        write_cards(b'v1')
        commit('base')
        git('tag', 'vPrev')
        return write_announcements, write_cards, commit

    def test_pre_bump_harvest_fails_ancestry_and_post_bump_passes(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            write_announcements, write_cards, commit = self._ancestry_repo(root)
            write_cards(b'harvest-before-bump')
            commit('pre-bump harvest')
            write_announcements('2.3.1')
            commit('bump announcements')
            with unittest.mock.patch.object(bv, 'ROOT', root):
                problems = bv._announcement_golden_problems('vPrev')
            self.assertEqual(len(problems), len(bv.CARD_GOLDEN_PATHS), problems)
            self.assertIn('before the announcement change', problems[0])
            self.assertIn('F27-UXW-01', problems[0])
            write_cards(b'harvest-after-bump')
            commit('post-bump harvest')
            with unittest.mock.patch.object(bv, 'ROOT', root):
                self.assertEqual(bv._announcement_golden_problems('vPrev'), [])

    def test_wording_only_announcement_change_needs_refresh(self):
        # Round-28 F28-CON-07: wording changes at the same version redden the gate;
        # a post-change harvest settles it (scratch repo like the ancestry tests).
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            write_announcements, write_cards, commit = self._ancestry_repo(root)
            card_view = root / 'src/Crystal.UI.Demo/Views/CardView.xaml'
            card_view.write_text('A new version of Crystal.UI 2.3.0 is available now.\n', encoding='utf-8')
            commit('wording polish')
            with unittest.mock.patch.object(bv, 'ROOT', root):
                problems = bv._announcement_golden_problems('vPrev')
            self.assertEqual(1, len(problems), problems)
            self.assertIn('F26-UXW-01', problems[0])
            write_cards(b'v2')
            commit('post-wording harvest')
            with unittest.mock.patch.object(bv, 'ROOT', root):
                self.assertEqual(bv._announcement_golden_problems('vPrev'), [])

    def test_uncommitted_harvest_skips_ancestry_locally(self):
        # Local release prep holds the harvest in the working tree before its
        # commit exists; only the clean pushed tree (CI) is ancestry-checked.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            write_announcements, write_cards, commit = self._ancestry_repo(root)
            write_announcements('2.3.1')
            commit('bump announcements')
            write_cards(b'uncommitted-harvest')
            with unittest.mock.patch.object(bv, 'ROOT', root):
                self.assertEqual(bv._announcement_golden_problems('vPrev'), [])


if __name__ == "__main__":
    unittest.main()
