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


def _zip_bytes(names: list[str], garbage_nuspec: bool = False) -> bytes:
    buffer = io.BytesIO()
    with zipfile.ZipFile(buffer, 'w') as archive:
        for name in names:
            if name.endswith('.nuspec'):
                # Round-29 F29-CON-01: the verifier opens the root nuspec, so the
                # fixture writes a well-formed minimal one (id from the file stem).
                _stem = name.rsplit('/', 1)[-1][:-len('.nuspec')]
                _content = b'GARBAGE not xml' if garbage_nuspec else f'<package><metadata><id>{_stem}</id><version>{VERSION}</version></metadata></package>'.encode('utf-8')
                archive.writestr(name, _content)
            else:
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
                  wrong_root_publisher=False, wrong_sbom_document_version=False,
                  templates_dir_only=False, templates_duplicate_entry=False,
                  templates_no_nuspec=False, nested_library_nuspec=False,
                  empty_snupkg=False, garbage_snupkg=False,
                  drop_third_party_hashes=False, wrong_font_version=False,
                  wrong_font_purl=False, drop_metadata_tools=False,
                  wrong_metadata_timestamp=False, wrong_templates_description=False,
                  wrong_file_bom_ref=False, duplicate_file_hash=False,
                  garbage_nuspec=False, snupkg_dir_only=False, snupkg_no_pdb=False,
                  templates_shallow_content=False, wrong_lucide_snapshot=False,
                  invalid_timestamp=False, drop_third_party_description=False) -> None:
    artifacts = root / 'artifacts'
    artifacts.mkdir(parents=True)
    if drop_main_dll:
        lib_tfms = tuple(t for t in lib_tfms if t != 'net10.0-windows7.0') or lib_tfms
    _lib_entries = [f'lib/{tfm}/Crystal.UI.dll' for tfm in lib_tfms
                    if not (drop_main_dll and tfm == 'net10.0-windows7.0')]
    _lib_entries += [f'lib/{tfm}/{c}/Crystal.UI.resources.dll' for tfm in lib_tfms for c in CULTURES
                     if not (drop_satellite and c == 'cs')]
    _lib_entries.append('nested/Other.nuspec' if nested_library_nuspec else 'BIMSoftwareDev.Crystal.UI.nuspec')
    if duplicate_library_entry:
        _lib_entries.append('lib/net10.0-windows7.0/Crystal.UI.dll')
    payloads = {
        LIB: _zip_bytes(_lib_entries, garbage_nuspec=garbage_nuspec),
        SNUPKG: b'' if empty_snupkg else b'not-a-zip' if garbage_snupkg else _zip_bytes(['lib/net10.0-windows7.0/']) if snupkg_dir_only else _zip_bytes(['BIMSoftwareDev.Crystal.UI.nuspec', 'foo.txt']) if snupkg_no_pdb else _zip_bytes(['BIMSoftwareDev.Crystal.UI.nuspec', 'lib/net10.0-windows7.0/Crystal.UI.pdb']),
        TEMPLATES: _zip_bytes([] if empty_templates else ['lib/net10.0-windows7.0/Crystal.UI.Templates.dll'] if templates_lib_entry else ['dummy.txt'] if templates_dummy_only else ['BIMSoftwareDev.Crystal.UI.Templates.nuspec', 'content/'] if templates_dir_only else ['BIMSoftwareDev.Crystal.UI.Templates.nuspec', 'content/readme.md', 'content/readme.md'] if templates_duplicate_entry else ['content/readme.md'] if templates_no_nuspec else ['BIMSoftwareDev.Crystal.UI.Templates.nuspec', 'content/readme.md'] if templates_shallow_content else ['BIMSoftwareDev.Crystal.UI.Templates.nuspec', 'content/crystal-revit-plugin/.template.config/template.json']),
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
        {'type': 'file', 'bom-ref': f'file/{name}', 'name': name, 'hashes': [{'alg': 'SHA-256', 'content': digests[name]}]}
        for name in (LIB, SNUPKG, TEMPLATES)
    ]
    if corrupt_sbom_hash:
        file_components[0] = {'type': 'file', 'bom-ref': f'file/{LIB}', 'name': LIB, 'hashes': [{'alg': 'SHA-256', 'content': '0' * 64}]}
    if duplicate_bom_ref:
        file_components[1]['bom-ref'] = f'file/{LIB}'
    if wrong_file_bom_ref:
        file_components[0]['bom-ref'] = 'file/WRONG-payload'
    if duplicate_file_hash:
        file_components[0]['hashes'] = [{'alg': 'SHA-256', 'content': '0' * 64}, {'alg': 'SHA-256', 'content': digests[LIB]}]
    if duplicate_file_component:
        file_components.append(dict(file_components[0]))
    if extra_file_component:
        file_components.append({'type': 'file', 'bom-ref': 'file/phantom.nupkg', 'name': 'phantom.nupkg',
                                'hashes': [{'alg': 'SHA-256', 'content': '0' * 64}]})
    def _third(ref):
        _tname, _tver, _tpurl, _tsupplier = THIRD_IDENTITY[ref]
        node = {'type': 'library', 'bom-ref': ref, 'name': _tname, 'version': _tver, 'purl': _tpurl,
                'hashes': [{'alg': 'SHA-256', 'content': hashlib.sha256(ref.encode('utf-8')).hexdigest()}],
                'supplier': {'type': 'organization', 'name': _tsupplier}}
        if drop_third_party_hashes:
            node['hashes'] = []
        if wrong_font_version and ref == 'third-party/inter-font':
            node.update({'version': '9.9.9', 'purl': 'pkg:generic/inter@9.9.9'})
        if wrong_font_purl and ref == 'third-party/inter-font':
            node['purl'] = 'pkg:generic/inter@3.019'
        if wrong_third_party_identity:
            node.update({'type': 'application', 'name': 'WrongName', 'version': '9.9.9', 'purl': 'pkg:nuget/wrong@9.9.9', 'supplier': {'type': 'organization', 'name': 'Wrong Supplier'}})
        if ref == 'third-party/lucide-icons':
            node['licenses'] = [{'license': {'id': 'ISC'}}, {'license': {'id': 'MIT'}}]
            node['copyright'] = 'Copyright Lucide Contributors'
            node['description'] = 'Copyright Lucide Contributors - https://lucide.dev; Feather-derived icon paths Copyright Cole Bemis (MIT) (see LICENSE-THIRD-PARTY.txt)'
            node['externalReferences'] = [{'type': 'website', 'url': 'https://lucide.dev'}, {'type': 'website', 'url': 'https://feathericons.com'}]
            if wrong_lucide_snapshot:
                node.update({'version': 'snapshot-X', 'purl': 'pkg:generic/lucide-icons@snapshot-X'})
            if drop_third_party_description:
                node.pop('externalReferences', None)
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
            node['description'] = {'third-party/inter-font': 'Copyright \u00a9 2020 The Inter Project Authors (see LICENSE-THIRD-PARTY.txt). SHA-256 of the source TTF (embedded via .g.resources)',
                                   'third-party/comfortaa-font': 'Copyright 2011 The Comfortaa Project Authors (https://github.com/alexeiva/comfortaa), with Reserved Font Name "Comfortaa". SHA-256 of the source TTF (embedded via .g.resources)',
                                   'third-party/geist-mono-font': 'Copyright 2024 The Geist Project Authors (https://github.com/vercel/geist-font.git). SHA-256 of the source TTF (embedded via .g.resources)'}[ref]
            if drop_third_party_description:
                node.pop('description', None)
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
                      'description': 'Template package (content only): a generated project references BIMSoftwareDev.Crystal.UI plus the pinned packages declared in templates/crystal-revit-plugin/CrystalRevitPlugin.csproj (derived in this step - every non-library PackageReference, all conditional groups)',
                      'licenses': [{'license': {'id': 'MIT'}}]}
    if wrong_templates_description:
        templates_node['description'] = 'WRONG'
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
                                       'licenses': [{'expression': 'MIT AND ISC AND OFL-1.1'}]},
                         'tools': [] if drop_metadata_tools else [{'vendor': 'BIMSoftwareDev', 'name': 'Crystal.UI release pipeline', 'version': VERSION}],
                         'timestamp': '9999-99-99T99:99:99Z' if invalid_timestamp else 'not-a-date' if wrong_metadata_timestamp else '2027-01-02T00:00:00Z'},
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
        self.assertIn('duplicate SBOM component bom-ref', result.stderr)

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
        # Round-29 F29-CON-02: the shared wrong-identity mutant also breaks the
        # Lucide version, so the snapshot-shape assert fires first on it.
        result = self.run_case(wrong_third_party_identity=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('SBOM Lucide version', result.stderr)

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

    def test_templates_dir_only_fails(self):
        # Round-28 F28-CON-02: a directory entry named content/ is not a content file.
        result = self.run_case(templates_dir_only=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('content/ file entry', result.stderr)

    def test_templates_duplicate_entry_fails(self):
        # Round-28 F28-CON-02: duplicate Templates zip entries must fail.
        result = self.run_case(templates_duplicate_entry=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('duplicate zip entries', result.stderr)

    def test_templates_no_nuspec_fails(self):
        # Round-28 F28-CON-02: a nuspec-less Templates zip must fail.
        result = self.run_case(templates_no_nuspec=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('root .nuspec entry', result.stderr)

    def test_nested_library_nuspec_fails(self):
        # Round-28 F28-CON-02: only the root library nuspec satisfies the pin.
        result = self.run_case(nested_library_nuspec=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('root .nuspec entry', result.stderr)

    def test_empty_snupkg_fails(self):
        # Round-28 F28-CON-03: an empty symbol package is not a zip and must fail.
        result = self.run_case(empty_snupkg=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('not a zip', result.stderr)

    def test_garbage_snupkg_fails(self):
        # Round-28 F28-CON-03: non-zip symbol bytes must fail, not ride the digest.
        result = self.run_case(garbage_snupkg=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('not a zip', result.stderr)

    def test_dropped_third_party_hashes_fail(self):
        # Round-28 F28-CON-04: third-party nodes carry exactly one SHA-256 hash.
        result = self.run_case(drop_third_party_hashes=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('SHA-256 entry', result.stderr)

    def test_wrong_font_version_fails(self):
        # Round-28 F28-CON-04: font versions are pinned values, not any string.
        result = self.run_case(wrong_font_version=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('third-party component', result.stderr)

    def test_wrong_font_purl_fails(self):
        # Round-28 F28-CON-04: the font purl pairs with the escaped version.
        result = self.run_case(wrong_font_purl=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('third-party component', result.stderr)

    def test_dropped_metadata_tools_fails(self):
        # Round-28 F28-CON-04: the metadata.tools envelope is pinned.
        result = self.run_case(drop_metadata_tools=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('metadata.tools', result.stderr)

    def test_snupkg_directory_only_fails(self):
        # Round-29 F29-CON-01: a directory-only symbol package is not a symbol package.
        result = self.run_case(snupkg_dir_only=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('symbol package', result.stderr)

    def test_snupkg_without_pdb_fails(self):
        result = self.run_case(snupkg_no_pdb=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('.pdb', result.stderr)

    def test_templates_shallow_content_fails(self):
        result = self.run_case(templates_shallow_content=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('template.json', result.stderr)

    def test_garbage_nuspec_bytes_fail(self):
        result = self.run_case(garbage_nuspec=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('not well-formed XML', result.stderr)

    def test_lucide_snapshot_shape_fails(self):
        # Round-29 F29-CON-02: snapshot-X / empty / upper-case suffixes do not verify.
        result = self.run_case(wrong_lucide_snapshot=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('SBOM Lucide version', result.stderr)

    def test_invalid_calendar_timestamp_fails(self):
        result = self.run_case(invalid_timestamp=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('valid calendar', result.stderr)

    def test_dropped_third_party_description_fails(self):
        result = self.run_case(drop_third_party_description=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('description', result.stderr)

    def test_wrong_metadata_timestamp_fails(self):
        # Round-28 F28-CON-04: the timestamp carries the ci shape.
        result = self.run_case(wrong_metadata_timestamp=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('metadata.timestamp', result.stderr)

    def test_wrong_templates_description_fails(self):
        # Round-28 F28-CON-04: the Templates description is pinned verbatim.
        result = self.run_case(wrong_templates_description=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('Templates component description', result.stderr)

    def test_wrong_file_bom_ref_fails(self):
        # Round-28 F28-CON-04: file bom-refs carry the file/<name> form.
        result = self.run_case(wrong_file_bom_ref=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('bom-ref', result.stderr)

    def test_duplicate_file_hash_fails(self):
        # Round-28 F28-CON-04: exactly one hash entry; a decoy first entry fails.
        result = self.run_case(duplicate_file_hash=True)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn('exactly one SHA-256 entry', result.stderr)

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
