#!/usr/bin/env python3
"""Unit tests for the release snapshot classifier in tools/bump_version.py (F15-PM-01/02).

Synthetic old/new snapshot pairs pin the classification contract: removals, header
token changes, and interface/abstract member additions are breaking; pure [Obsolete]
transitions are not (they are counted for the Deprecated-entry requirement), and a
pure interface addition stays legal.

Run: python3 tools/test_bump_version.py   (CI: the pwsh-parse job in ci.yml)
"""
from __future__ import annotations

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


if __name__ == "__main__":
    unittest.main()
