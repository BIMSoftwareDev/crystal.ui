#!/usr/bin/env python3
"""Characterization suite for tools/contrast_audit.py (round-29 F29-ARCH-07).

The contrast auditor produces the repo's accessibility contrast evidence yet
had no suite of its own: audit()/audit_states() drift surfaced only as a CI
contrast failure (or a silent pass). These tests pin the pure helpers and the
audit derivations on synthetic palettes/schemes - ok/WARN/FAIL/missing-key and
non-opaque handling in audit(), the translucent-overlay composite in
audit_states(), the derived pair lists, the coverage classification, and the
palette/scheme parsers (including the blind-spot refusal).

Run: python3 tools/test_contrast_audit.py
"""
from __future__ import annotations

import contextlib
import io
import pathlib
import sys
import tempfile
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

import contrast_audit as ca


def _quiet(fn, *args):
    with contextlib.redirect_stdout(io.StringIO()):
        return fn(*args)


class ContrastAuditTests(unittest.TestCase):
    def setUp(self):
        self._warn_save = set(ca._OBSERVED_WARN_PAIRS)
        self._cov_save = dict(ca._OBSERVED_COVERAGE)
        ca._OBSERVED_WARN_PAIRS.clear()
        ca._OBSERVED_COVERAGE.clear()

    def tearDown(self):
        ca._OBSERVED_WARN_PAIRS.clear()
        ca._OBSERVED_WARN_PAIRS.update(self._warn_save)
        ca._OBSERVED_COVERAGE.clear()
        ca._OBSERVED_COVERAGE.update(self._cov_save)

    def test_luminance_and_contrast_known_values(self):
        self.assertEqual(0.0, ca.luminance('#000000'))
        self.assertAlmostEqual(1.0, ca.luminance('#FFFFFF'))
        self.assertAlmostEqual(21.0, ca.contrast('#000000', '#FFFFFF'))
        self.assertAlmostEqual(21.0, ca.contrast('#FFFFFF', '#000000'))
        self.assertAlmostEqual(1.0, ca.contrast('#123456', '#123456'))

    def test_blend_composites_channels(self):
        self.assertEqual('#808080', ca.blend('#FFFFFF', 0.5, '#000000'))
        self.assertEqual('#AABBCC', ca.blend('#aabbcc', 1.0, '#000000'))
        self.assertEqual('#000000', ca.blend('#FFFFFF', 0.0, '#000000'))

    def test_resolve_literal_palette_and_transparent(self):
        self.assertEqual('#AABBCC', ca._resolve({}, '#AABBCC'))
        self.assertEqual('#112233', ca._resolve({'Ink': '#112233'}, 'Ink'))
        self.assertIsNone(ca._resolve({}, 'Transparent'))
        self.assertIsNone(ca._resolve({}, 'NoSuchKey'))

    def test_audit_ok_warn_fail_missing_and_nonopaque(self):
        palette = {'Ink': '#000000', 'Paper': '#FFFFFF', 'Mid': '#777777', 'Warn': '#767676'}
        scheme = {
            'Crystal.Brush.Ink': ('Ink', 1.0),
            'Crystal.Brush.Paper': ('Paper', 1.0),
            'Crystal.Brush.Mid': ('Mid', 1.0),
            'Crystal.Brush.Warn': ('Warn', 1.0),
            'Crystal.Brush.Ghost': ('Paper', 0.5),
        }
        pairs = [('Ink', 'Paper'), ('Warn', 'Paper'), ('Mid', 'Paper'), ('Ink', 'Nope'), ('Ink', 'Ghost')]
        problems = _quiet(ca.audit, 'Light text', palette, scheme, pairs, ca.AA_TEXT)
        self.assertEqual(3, len(problems), problems)
        joined = '\n'.join(problems)
        self.assertIn('Mid on Paper: 4.48 < 4.5', joined)
        self.assertIn('missing key: Crystal.Brush.Nope', joined)
        self.assertIn('non-opaque background brush cannot be audited deterministically: Ghost', joined)
        self.assertNotIn('Ink on Paper', joined)
        # #767676 on white is ~4.54: passes at 4.5 but inside the WARN headroom.
        self.assertEqual({('Light', 'Warn', 'Paper')}, ca._OBSERVED_WARN_PAIRS)

    def test_audit_translucent_foreground_blends_over_background(self):
        palette = {'Ink': '#000000', 'Paper': '#FFFFFF'}
        scheme = {
            'Crystal.Brush.Faded': ('Ink', 0.0),
            'Crystal.Brush.Paper': ('Paper', 1.0),
        }
        problems = _quiet(ca.audit, 'Dark text', palette, scheme, [('Faded', 'Paper')], ca.AA_TEXT)
        self.assertEqual(1, len(problems), problems)
        self.assertIn('Faded on Paper: 1.00 < 4.5', problems[0])

    def test_derived_text_and_state_pairs(self):
        dummy = ('#000000', 1.0)
        scheme = {f'Crystal.Brush.{k}': dummy for k in
                  ('A', 'A.Foreground', 'A.Hover', 'A.Pressed', 'B.Foreground', 'C', 'C.Foreground', 'C.Selected')}
        self.assertEqual([('A.Foreground', 'A'), ('C.Foreground', 'C')],
                         ca.derived_text_pairs(scheme))
        self.assertEqual([('A.Foreground', 'A.Hover', 'A'),
                          ('A.Foreground', 'A.Pressed', 'A'),
                          ('C.Foreground', 'C.Selected', 'C')],
                         ca.derived_state_pairs(scheme))

    def test_audit_states_composites_overlay_and_reports_missing(self):
        palette = {'Ink': '#000000', 'Paper': '#FFFFFF'}
        scheme = {
            'Crystal.Brush.Fg': ('Ink', 1.0),
            'Crystal.Brush.Overlay': ('Paper', 0.5),
            'Crystal.Brush.Base': ('Ink', 1.0),
            'Crystal.Brush.WFg': ('Paper', 1.0),
            'Crystal.Brush.WOverlay': ('Paper', 1.0),
            'Crystal.Brush.WBase': ('Paper', 1.0),
        }
        pairs = [('Fg', 'Overlay', 'Base'), ('WFg', 'WOverlay', 'WBase'), ('Fg', 'Missing', 'Base')]
        problems = _quiet(ca.audit_states, 'Dark', palette, scheme, pairs, ca.AA_TEXT)
        self.assertEqual(2, len(problems), problems)
        joined = '\n'.join(problems)
        self.assertIn('WFg on WOverlay over WBase: 1.00 < 4.5', joined)
        self.assertIn('missing key: Crystal.Brush.Missing', joined)

    def test_audit_coverage_uncovered_and_exempt(self):
        exempt = sorted(ca._EXEMPT_BRUSHES)[0]
        dummy = ('#000000', 1.0)
        scheme = {f'Crystal.Brush.{k}': dummy for k in ('Used1', 'Orphan', exempt)}
        problems = _quiet(ca.audit_coverage, 'Light', scheme, {'Used1'})
        self.assertEqual(['[Light] brush in no audited pair and not exempt: Orphan'], problems)
        self.assertEqual((1, 1), ca._OBSERVED_COVERAGE['Light'])

    def test_parse_palette(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = pathlib.Path(tmp) / 'Palette.xaml'
            path.write_text('<Color x:Key="Ink"> #aabbcc </Color>\n<Color x:Key="Paper">#FFFFFF</Color>\n',
                            encoding='utf-8')
            self.assertEqual({'Ink': '#AABBCC', 'Paper': '#FFFFFF'}, ca.parse_palette(path))

    def test_parse_scheme_refs_opacity_and_transparent(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = pathlib.Path(tmp) / 'Scheme.xaml'
            path.write_text(
                '<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"'
                ' xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">\n'
                '  <SolidColorBrush x:Key="Crystal.Brush.Ink" Color="{StaticResource Palette.Ink}" />\n'
                '  <SolidColorBrush x:Key="Crystal.Brush.Paper" Color="#FFFFFF" Opacity="0.5" />\n'
                '  <SolidColorBrush x:Key="Crystal.Brush.Ghost" Color="Transparent" />\n'
                '</ResourceDictionary>\n', encoding='utf-8')
            self.assertEqual({
                'Crystal.Brush.Ink': ('Palette.Ink', 1.0),
                'Crystal.Brush.Paper': ('#FFFFFF', 0.5),
                'Crystal.Brush.Ghost': ('Transparent', 1.0),
            }, ca.parse_scheme(path))

    def test_parse_scheme_blind_spot_refuses(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = pathlib.Path(tmp) / 'Scheme.xaml'
            path.write_text(
                '<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"'
                ' xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">\n'
                '  <SolidColorBrush x:Key="Crystal.Brush.Ink" Color="{StaticResource Palette.Ink}" />\n'
                '  <SolidColorBrush x:Key="Crystal.Brush.NoColor" />\n'
                '</ResourceDictionary>\n', encoding='utf-8')
            with self.assertRaises(RuntimeError) as ctx:
                ca.parse_scheme(path)
            self.assertIn('parser blind spot', str(ctx.exception))


if __name__ == '__main__':
    unittest.main()
