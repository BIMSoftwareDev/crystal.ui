#!/usr/bin/env python3
"""Offline tests for tools/verify_release_assets.py (round-17 F17-OPS-03).

The verifier used to live as an inline heredoc in publish.yml and first ran at
dispatch time; it now lives in tools/ and these tests pin its contract: exact
four-asset set, release-record digests match the downloaded bytes, SBOM file
hashes match every package, the third-party component set is exact, and the
library package carries exactly the one net10.0-windows7.0 lib/ TFM and all 20 satellite resource assemblies since 2.0.0 (round-22 F22-CON-01, round-23 F23-I18N-01).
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
VERSION = '2.2.10'
LIB = f'BIMSoftwareDev.Crystal.UI.{VERSION}.nupkg'
SNUPKG = f'BIMSoftwareDev.Crystal.UI.{VERSION}.snupkg'
TEMPLATES = f'BIMSoftwareDev.Crystal.UI.Templates.{VERSION}.nupkg'
SBOM = f'Crystal.UI-{VERSION}-sbom.cdx.json'
THIRD_PARTY = {'third-party/lucide-icons', 'third-party/inter-font', 'third-party/comfortaa-font', 'third-party/geist-mono-font'}
# Round-27 F27-CON-04: ci-twin third-party identities (proper name, pkg:generic purl,
# version, supplier) mirrored from the ci.yml generation table.
THIRD_IDENTITY = {
    'third-party/lucide-icons': ('Lucide icons (embedded vector path data)', 'snapshot-0123456789ab', 'pkg:generic/lucide-icons@snapshot-0123456789ab', 'Lucide Contributors'),
    'third-party/inter-font': ('Inter font (embedded)', '3.019;git-0a5106e0b', 'pkg:generic/inter@3.019%3Bgit-0a5106e0b', 'The Inter Project Authors'),
    'third-party/comfortaa-font': ('Comfortaa font (embedded)', '3.105', 'pkg:generic/comfortaa@3.105', 'The Comfortaa Project Authors'),
    'third-party/geist-mono-font': ('Geist Mono font (embedded)', '1.700', 'pkg:generic/geist-mono@1.700', 'The Geist Project Authors'),
}
NICE_PROPER_NAMES = {'nice3point.revit.api.revitapi': 'Nice3point.Revit.Api.RevitAPI', 'nice3point.revit.api.revitapiui': 'Nice3point.Revit.Api.RevitAPIUI'}
CULTURES = ('cs', 'da', 'de', 'es', 'fi', 'fr', 'hu', 'it', 'ja', 'ko', 'nb', 'nl',
            'pl', 'pt', 'pt-BR', 'ru', 'sv', 'tr', 'zh-Hans', 'zh-Hant')


def _zip_bytes(names: list[str]) -> bytes:
    buffer = io.BytesIO()
    with zipfile.ZipFile(buffer, 'w') as archive:
        for name in names:
            archive.writestr(name, b'dll-bytes')
    return buffer.getvalue()


def build_fixture(root: pathlib.Path, *, lib_tfms=('net10.0-windows7.0',),
                  third_party=THIRD_PARTY, extra_asset=False, corrupt_lib_digest=False,
                  corrupt_sbom_hash=False, duplicate_file_component=False,
                  extra_file_component=False, missing_downloaded=False,
                  drop_third_party_licence=False, drop_third_party_copyright=False,
                  drop_first_party_licence=False, drop_nice3point_component=False,
                  drop_satellite=False, drop_library_depends_edge=False,
                  drop_templates_depends_head=False, extra_library_component=False,
                  extra_dependency_entry=False, duplicate_tsv_name=False,
                  malformed_digest=False, duplicate_bom_ref=False,
                  drop_root_licence=False, wrong_nice_versions=False,
                  duplicate_library_depends_edge=False,
                  templates_lib_entry=False, drop_main_dll=False,
                  empty_templates=False, stray_artifact=False,
                  rename_root=False, drop_nice_licence=False,
                  wrong_spec_version=False, lower_nice_name=False,
                  templates_dummy_only=False, duplicate_library_entry=False,
                  stray_directory=False, wrong_third_party_identity=False,
                  wrong_root_publisher=False, wrong_sbom_document_version=False) -> None:
    artifacts = root / 'artifacts'
    artifacts.mkdir(parents=True)
    if drop_main_dll:
        lib_tfms = tuple(t for t in lib_tfms if t != 'net10.0-windows7.0') or lib_tfms
    _lib_entries = [f'lib/{tfm}/Crystal.UI.dll' for tfm in lib_tfms
                    if not (drop_main_dll and tfm == 'net10.0-windows7.0')]
    _lib_entries += [f'lib/{tfm}/{c}/Crystal.UI.resources.dll' for tfm in lib_tfms for c in CULTURES
                     if not (drop_satellite and c == 'cs')]
    _lib_entries.append('BIMSoftwareDev.Crystal.UI.nuspec')
    if duplicate_library_entry:
        _lib_entries.append('lib/net10.0-windows7.0/Crystal.UI.dll')
    payloads = {
        LIB: _zip_bytes(_lib_entries),
        SNUPKG: b'symbols-bytes',
        TEMPLATES: _zip_bytes([] if empty_templates else ['lib/net10.0-windows7.0/Crystal.UI.Templates.dll'] if templates_lib_entry else ['dummy.txt'] if templates_dummy_only else ['content/readme.md']),
    }
    digests = {}
    for name, data in payloads.items():
        (artifacts / name).write_bytes(data)
        digests[name] = hashlib.sha256(data).hexdigest()
    if stray_artifact:
        (artifacts / 'extra.txt').write_text('stray\n', encoding='utf-8')
    if stray_directory:
        _stray_dir = artifacts / 'straydir'
        _stray_dir.mkdir()
        (_stray_dir / 'x.txt').write_text('stray\n', encoding='utf-8')
    file_components = [
        {'type': 'file', 'name': name, 'hashes': [{'alg': 'SHA-256', 'content': digests[name]}]}
        for name in (LIB, SNUPKG, TEMPLATES)
    ]
    if corrupt_sbom_hash:
        file_components[0] = {'type': 'file', 'name': LIB, 'hashes': [{'alg': 'SHA-256', 'content': '0' * 64}]}
    if duplicate_bom_ref:
        file_components[0]['bom-ref'] = 'dup-ref'
        file_components[1]['bom-ref'] = 'dup-ref'
    if duplicate_file_component:
        file_components.append(dict(file_components[0]))
    if extra_file_component:
        file_components.append({'type': 'file', 'name': 'phantom.nupkg',
                                'hashes': [{'alg': 'SHA-256', 'content': '0' * 64}]})
    def _third(ref):
        _tname, _tver, _tpurl, _tsupplier = THIRD_IDENTITY[ref]
        node = {'type': 'library', 'bom-ref': ref, 'name': _tname, 'version': _tver, 'purl': _tpurl,
                'supplier': {'type': 'organization', 'name': _tsupplier}}
        if wrong_third_party_identity:
            node.update({'type': 'application', 'name': 'WrongName', 'version': '9.9.9', 'purl': 'pkg:nuget/wrong@9.9.9', 'supplier': {'type': 'organization', 'name': 'Wrong Supplier'}})
        if ref == 'third-party/lucide-icons':
            node['licenses'] = [{'license': {'id': 'ISC'}}, {'license': {'id': 'MIT'}}]
            node['copyright'] = 'Copyright Lucide Contributors'
            node['description'] = 'Feather-derived icon paths Copyright Cole Bemis (MIT)'
            if drop_third_party_licence:
                node['licenses'] = [{'license': {'id': 'ISC'}}]
            if drop_third_party_copyright:
                node['copyright'] = ''
                node['description'] = ''
        else:
            node['licenses'] = [{'license': {'id': 'OFL-1.1'}}]
            node['copyright'] = {'third-party/inter-font': 'Copyright \u00a9 2020 The Inter Project Authors',
                                 'third-party/comfortaa-font': 'Copyright 2011 The Comfortaa Project Authors',
                                 'third-party/geist-mono-font': 'Copyright 2024 The Geist Project Authors'}[ref]
            if drop_third_party_licence:
                node['licenses'] = []
            if drop_third_party_copyright:
                node['copyright'] = ''
        return node

    third = [_third(ref) for ref in sorted(third_party)]
    library_node = {'type': 'library', 'bom-ref': f"pkg:nuget/bimsoftwaredev.crystal.ui@{VERSION}",
                    'name': 'BIMSoftwareDev.Crystal.UI', 'version': VERSION,
                    'purl': f"pkg:nuget/bimsoftwaredev.crystal.ui@{VERSION}",
                    'licenses': [{'expression': 'MIT AND ISC AND OFL-1.1'}]}
    templates_node = {'type': 'library', 'bom-ref': f"pkg:nuget/bimsoftwaredev.crystal.ui.templates@{VERSION}",
                      'name': 'BIMSoftwareDev.Crystal.UI.Templates', 'version': VERSION,
                      'purl': f"pkg:nuget/bimsoftwaredev.crystal.ui.templates@{VERSION}",
                      'licenses': [{'license': {'id': 'MIT'}}]}
    if drop_first_party_licence:
        library_node['licenses'] = [{'expression': 'MIT AND ISC'}]
        templates_node['licenses'] = []
    _nice_ids = ['nice3point.revit.api.revitapi', 'nice3point.revit.api.revitapiui']
    _nice_versions = ('2099.9.8', '2099.9.9') if wrong_nice_versions else ('2025.4.60', '2027.4.0')
    nice_refs = [f'pkg:nuget/{i}@{v}' for i in _nice_ids for v in _nice_versions]
    if drop_nice3point_component:
        nice_refs = nice_refs[:-1]
    _extra = [{'type': 'library', 'bom-ref': 'pkg:nuget/evil@1.0.0'}] if extra_library_component else []
    nice_nodes = [{'type': 'library', 'bom-ref': r, 'name': r[len('pkg:nuget/'):].rsplit('@', 1)[0] if lower_nice_name else NICE_PROPER_NAMES[r[len('pkg:nuget/'):].rsplit('@', 1)[0]],
                   'version': r.rsplit('@', 1)[1], 'purl': r,
                   'licenses': [{'license': {'id': 'MIT'}}]} for r in nice_refs]
    if drop_nice_licence:
        for _n in nice_nodes:
            _n.pop('licenses', None)
    sbom = {'bomFormat': 'CycloneDX', 'specVersion': ('9.9' if wrong_spec_version else '1.5'), 'version': (999 if wrong_sbom_document_version else 1),
            'metadata': {'component': {'type': 'library', 'bom-ref': 'root-component',
                                       'name': 'BIMSoftwareDev.Crystal.UI',
                                       'licenses': [{'expression': 'MIT AND ISC AND OFL-1.1'}]}},
            'components': file_components + third + [library_node, templates_node] + nice_nodes + _extra, 'dependencies': [{'ref': library_node['bom-ref'], 'dependsOn': (sorted(THIRD_PARTY)[1:] if drop_library_depends_edge else sorted(THIRD_PARTY) + [sorted(THIRD_PARTY)[0]] if duplicate_library_depends_edge else sorted(THIRD_PARTY))}, {'ref': templates_node['bom-ref'], 'dependsOn': ([] if drop_templates_depends_head else [library_node['bom-ref']]) + nice_refs}] + ([{'ref': 'pkg:nuget/evil@1.0.0', 'dependsOn': []}] if extra_dependency_entry else [])}
    sbom['metadata']['component'].update({'version': VERSION, 'purl': library_node['bom-ref'], 'publisher': ('Evil' if wrong_root_publisher else 'BIMSoftwareDev')})
    if rename_root:
        sbom['metadata']['component']['bom-ref'] = 'renamed-root'
    if drop_root_licence:
        sbom['metadata']['component']['licenses'] = [{'expression': 'MIT'}]
    (artifacts / SBOM).write_text(json.dumps(sbom), encoding='utf-8')
    digests[SBOM] = hashlib.sha256((artifacts / SBOM).read_bytes()).hexdigest()
    if corrupt_lib_digest:
        digests[LIB] = '0' * 64
    lines = [f'{name}\tsha256:{digest}' for name, digest in sorted(digests.items())]
    if malformed_digest:
        lines[0] = lines[0].split('\t')[0] + '\tsha256:ABCD'
    if duplicate_tsv_name:
        lines.append(lines[0])
    if extra_asset:
        lines.append('BIMSoftwareDev.Crystal.UI.9.9.9.nupkg\tsha256:' + 'a' * 64)
    if missing_downloaded:
        (artifacts / LIB).unlink()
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

    def test_triple_lib_nupkg_rejected(self):
        # Round-22 F22-CON-01: the pre-2.0 triple-lib shape must fail, not verify.
        result = self.run_case(lib_tfms=('net48', 'net8.0-windows7.0', 'net10.0-windows7.0'))
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('net48', result.stderr)

    def test_dropped_nice3point_component_fails(self):
        # Round-22 F22-OPS-09: a dropped generated Revit API component must fail.
        result = self.run_case(drop_nice3point_component=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F22-OPS-09', result.stdout + result.stderr)

    def test_missing_satellite_fails(self):
        # Round-23 F23-I18N-01: a library package stripped of a satellite resource
        # assembly must fail at publish time, not ship English-only silently.
        result = self.run_case(drop_satellite=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('satellite', result.stderr)

    def test_attenuated_library_depends_on_fails(self):
        # Round-23 F23-CON-03: dropping a library SBOM dependency edge must fail.
        result = self.run_case(drop_library_depends_edge=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F22-OPS-09', result.stdout + result.stderr)

    def test_attenuated_templates_depends_on_fails(self):
        # Round-23 F23-CON-03: dropping the Templates dependsOn library head must fail.
        result = self.run_case(drop_templates_depends_head=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F22-OPS-09', result.stdout + result.stderr)

    def test_extra_library_component_fails(self):
        # Round-24 F24-CON-02: an inserted SBOM component must fail the total-shape pin.
        result = self.run_case(extra_library_component=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F24-CON-02', result.stdout + result.stderr)

    def test_extra_dependency_entry_fails(self):
        # Round-24 F24-CON-02: an inserted SBOM dependency entry must fail the total-shape pin.
        result = self.run_case(extra_dependency_entry=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F24-CON-02', result.stdout + result.stderr)

    def test_third_party_set_drift_fails(self):
        result = self.run_case(third_party=THIRD_PARTY - {'third-party/inter-font'})
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('third-party', result.stderr)

    def test_dropped_first_party_licence_fails(self):
        # Round-21 F21-UP-03: a truncated library expression and a licence-less
        # Templates component must fail verification, not ride derivation.
        result = self.run_case(drop_first_party_licence=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F21-UP-03', result.stdout + result.stderr)

    def test_dropped_third_party_licence_fails(self):
        result = self.run_case(drop_third_party_licence=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('licence', result.stderr)

    def test_dropped_third_party_copyright_fails(self):
        result = self.run_case(drop_third_party_copyright=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('copyright', result.stderr)

    def test_sbom_hash_mismatch_fails(self):
        result = self.run_case(corrupt_sbom_hash=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('SBOM hash mismatch', result.stderr)

    def test_duplicate_sbom_file_component_fails(self):
        result = self.run_case(duplicate_file_component=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('duplicate SBOM file component', result.stderr)

    def test_extra_sbom_file_component_fails(self):
        result = self.run_case(extra_file_component=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('SBOM file component set mismatch', result.stderr)

    def test_wrong_nice3point_versions_fail(self):
        # Round-25 F25-CON-02: a distinct-version swap must fail, not verify.
        result = self.run_case(wrong_nice_versions=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F25-CON-02', result.stdout + result.stderr)

    def test_duplicate_tsv_name_fails(self):
        # Round-25 F25-CON-03: the duplicate release-record name assert needs a mutant.
        result = self.run_case(duplicate_tsv_name=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('duplicate release asset name', result.stderr)

    def test_malformed_digest_fails(self):
        # Round-25 F25-CON-03: a short/uppercase digest must fail the format assert.
        result = self.run_case(malformed_digest=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('no SHA-256 digest', result.stderr)

    def test_duplicate_bom_ref_fails(self):
        # Round-25 F25-CON-03: duplicate bom-ref on file components must fail.
        result = self.run_case(duplicate_bom_ref=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('duplicate SBOM component bom-ref', result.stderr)

    def test_dropped_root_licence_fails(self):
        # Round-25 F25-CON-03: truncating only the root-component licence must fail.
        result = self.run_case(drop_root_licence=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('root-component', result.stdout + result.stderr)

    def test_duplicate_library_depends_edge_fails(self):
        # Round-25 F25-CON-03: a duplicated library dependsOn edge must fail the len pin.
        result = self.run_case(duplicate_library_depends_edge=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('F22-OPS-09', result.stdout + result.stderr)

    def test_templates_lib_entry_fails(self):
        # Round-25 F25-CON-03: a stray lib/ entry in Templates must fail.
        result = self.run_case(templates_lib_entry=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('content-only', result.stdout + result.stderr)

    def test_drop_main_dll_fails(self):
        # Round-26 F26-CON-01: satellites alone must not pass as the library package.
        result = self.run_case(drop_main_dll=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('missing main assembly', result.stderr)

    def test_empty_templates_fails(self):
        # Round-26 F26-CON-01: an empty Templates package must fail.
        result = self.run_case(empty_templates=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('is empty', result.stderr)

    def test_stray_artifact_fails(self):
        # Round-26 F26-CON-03: a stray file in artifacts/ breaks the exact inventory.
        result = self.run_case(stray_artifact=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('artifacts/ inventory', result.stderr)

    def test_renamed_root_fails(self):
        # Round-26 F26-CON-02: the root component identity is pinned.
        result = self.run_case(rename_root=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('root component identity', result.stderr)

    def test_dropped_nice_licence_fails(self):
        # Round-26 F26-CON-02: Nice components carry exactly the MIT licence pin.
        result = self.run_case(drop_nice_licence=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('Nice component', result.stderr)

    def test_wrong_spec_version_fails(self):
        # Round-26 F26-CON-02: bomFormat/specVersion are pinned at the document head.
        result = self.run_case(wrong_spec_version=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('CycloneDX 1.5', result.stderr)

    def test_lowercase_nice_name_fails(self):
        # Round-27 F27-CON-01: the ci twin emits proper-case Nice names; the lower-case
        # bom-ref id as name must fail (and the baseline fixture now uses proper case).
        result = self.run_case(lower_nice_name=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('Nice component', result.stderr)

    def test_dummy_only_templates_fails(self):
        # Round-27 F27-CON-02: a single junk entry must not satisfy the content-only shape.
        result = self.run_case(templates_dummy_only=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('content/', result.stderr)

    def test_duplicate_library_entry_fails(self):
        # Round-27 F27-CON-02: a duplicated zip entry must fail, not verify with a warning.
        result = self.run_case(duplicate_library_entry=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('duplicate zip entries', result.stderr)

    def test_stray_directory_fails(self):
        # Round-27 F27-CON-03: a stray directory in artifacts/ breaks the exact inventory.
        result = self.run_case(stray_directory=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('artifacts/ inventory', result.stderr)

    def test_wrong_third_party_identity_fails(self):
        # Round-27 F27-CON-04: third-party type/name/version/purl/supplier are pinned.
        result = self.run_case(wrong_third_party_identity=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('third-party component', result.stderr)

    def test_wrong_root_publisher_fails(self):
        # Round-27 F27-CON-04: the root publisher is part of the identity pin.
        result = self.run_case(wrong_root_publisher=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('root component identity', result.stderr)

    def test_wrong_sbom_document_version_fails(self):
        # Round-27 F27-CON-04: the top-level CycloneDX document version is pinned to 1.
        result = self.run_case(wrong_sbom_document_version=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('document version', result.stderr)

    def test_optimized_mode_refused(self):
        # Round-26 F26-CON-05: under -O the asserts compile away, so the verifier refuses.
        with tempfile.TemporaryDirectory() as tmp:
            root = pathlib.Path(tmp)
            build_fixture(root, corrupt_lib_digest=True)
            result = subprocess.run([sys.executable, '-O', str(SCRIPT), VERSION], cwd=root,
                                    capture_output=True, text=True, timeout=60)
            self.assertNotEqual(result.returncode, 0)
            self.assertIn('without -O', result.stderr)

    def test_missing_downloaded_asset_fails(self):
        result = self.run_case(missing_downloaded=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('missing downloaded asset', result.stderr)


if __name__ == '__main__':
    unittest.main(verbosity=2)
