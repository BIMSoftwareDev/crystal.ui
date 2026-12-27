#!/usr/bin/env python3
"""Offline tests for tools/verify_release_assets.py (round-17 F17-OPS-03).

The verifier used to live as an inline heredoc in publish.yml and first ran at
dispatch time; it now lives in tools/ and these tests pin its contract: exact
four-asset set, release-record digests match the downloaded bytes, SBOM file
hashes match every package, the third-party component set is exact, and the
library package carries exactly the three lib/ TFMs.
"""
from __future__ import annotations

import hashlib
import io
import json
import pathlib
import subprocess
import sys
import tempfile
import unittest
import zipfile

SCRIPT = pathlib.Path(__file__).resolve().parent / 'verify_release_assets.py'
VERSION = '1.35.0'
LIB = f'BIMSoftwareDev.Crystal.UI.{VERSION}.nupkg'
SNUPKG = f'BIMSoftwareDev.Crystal.UI.{VERSION}.snupkg'
TEMPLATES = f'BIMSoftwareDev.Crystal.UI.Templates.{VERSION}.nupkg'
SBOM = f'Crystal.UI-{VERSION}-sbom.cdx.json'
THIRD_PARTY = {'third-party/lucide-icons', 'third-party/inter-font', 'third-party/comfortaa-font', 'third-party/geist-mono-font'}


def _zip_bytes(names: list[str]) -> bytes:
    buffer = io.BytesIO()
    with zipfile.ZipFile(buffer, 'w') as archive:
        for name in names:
            archive.writestr(name, b'dll-bytes')
    return buffer.getvalue()


def build_fixture(root: pathlib.Path, *, lib_tfms=('net48', 'net8.0-windows7.0', 'net10.0-windows7.0'),
                  third_party=THIRD_PARTY, extra_asset=False, corrupt_lib_digest=False) -> None:
    artifacts = root / 'artifacts'
    artifacts.mkdir(parents=True)
    payloads = {
        LIB: _zip_bytes([f'lib/{tfm}/Crystal.UI.dll' for tfm in lib_tfms]),
        SNUPKG: b'symbols-bytes',
        TEMPLATES: b'templates-bytes',
    }
    digests = {}
    for name, data in payloads.items():
        (artifacts / name).write_bytes(data)
        digests[name] = hashlib.sha256(data).hexdigest()
    file_components = [
        {'type': 'file', 'name': name, 'hashes': [{'alg': 'SHA-256', 'content': digests[name]}]}
        for name in (LIB, SNUPKG, TEMPLATES)
    ]
    third = [{'type': 'library', 'bom-ref': ref} for ref in sorted(third_party)]
    sbom = {'components': file_components + third}
    (artifacts / SBOM).write_text(json.dumps(sbom), encoding='utf-8')
    digests[SBOM] = hashlib.sha256((artifacts / SBOM).read_bytes()).hexdigest()
    if corrupt_lib_digest:
        digests[LIB] = '0' * 64
    lines = [f'{name}\tsha256:{digest}' for name, digest in sorted(digests.items())]
    if extra_asset:
        lines.append('BIMSoftwareDev.Crystal.UI.9.9.9.nupkg\tsha256:' + 'a' * 64)
    (root / 'release-assets.tsv').write_text('\n'.join(lines) + '\n', encoding='utf-8')


def run_verifier(root: pathlib.Path) -> subprocess.CompletedProcess:
    return subprocess.run([sys.executable, str(SCRIPT), VERSION], cwd=root,
                          capture_output=True, text=True, timeout=60)


class VerifyReleaseAssetsTests(unittest.TestCase):
    def run_case(self, **kwargs) -> subprocess.CompletedProcess:
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            build_fixture(root, **kwargs)
            return run_verifier(root)

    def test_matching_fixture_verifies(self):
        result = self.run_case()
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertIn('assets verified', result.stdout)

    def test_extra_release_asset_fails(self):
        result = self.run_case(extra_asset=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('asset set mismatch', result.stderr)

    def test_digest_mismatch_fails(self):
        result = self.run_case(corrupt_lib_digest=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('SHA-256 mismatch', result.stderr)

    def test_missing_lib_tfm_fails(self):
        result = self.run_case(lib_tfms=('net48',))
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('net48', result.stderr)

    def test_third_party_set_drift_fails(self):
        result = self.run_case(third_party=THIRD_PARTY - {'third-party/inter-font'})
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('third-party', result.stderr)


if __name__ == '__main__':
    unittest.main(verbosity=2)
