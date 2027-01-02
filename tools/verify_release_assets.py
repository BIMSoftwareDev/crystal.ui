#!/usr/bin/env python3
"""Verify downloaded release assets against the release record.

Moved out of publish.yml's inline heredoc (round-17 F17-OPS-03) so the verifier is covered by
tools/test_verify_release_assets.py instead of first running at dispatch time. Contract unchanged:
argv[1] is the version; release-assets.tsv and artifacts/ are read from the current directory.
"""
from __future__ import annotations
import datetime, hashlib, json, pathlib, re, sys, xml.etree.ElementTree as ET, zipfile
from urllib.parse import quote


def _expected_assets(version):
    return {
        f"BIMSoftwareDev.Crystal.UI.{version}.nupkg",
        f"BIMSoftwareDev.Crystal.UI.{version}.snupkg",
        f"BIMSoftwareDev.Crystal.UI.Templates.{version}.nupkg",
        f"Crystal.UI-{version}-sbom.cdx.json",
    }


def _read_digests(expected):
    digests = {}
    for line in open('release-assets.tsv'):
        name, _, digest = line.rstrip('\n').partition('\t')
        assert name not in digests, f"duplicate release asset name: {name}"
        assert digest.startswith('sha256:') and len(digest) == 71 and all(c in '0123456789abcdef' for c in digest[7:]), f"release asset {name} has no SHA-256 digest in the release record (got {digest!r})"
        digests[name] = digest.removeprefix('sha256:')
    assert set(digests) == expected, f"asset set mismatch (floor >= v2.0.0; keep in sync with ci.yml's release step): extra={sorted(set(digests)-expected)} missing={sorted(expected-set(digests))}"
    return digests


def _check_downloaded(expected, digests):
    for name in sorted(expected):
        p = pathlib.Path('artifacts') / name
        assert p.is_file(), f"missing downloaded asset {name}"
        actual = hashlib.sha256(p.read_bytes()).hexdigest()
        assert actual == digests[name], f"SHA-256 mismatch for {name} (release record {digests[name]}, downloaded {actual})"


def _load_sbom(version):
    # The SBOM file hashes must match the downloaded packages byte for byte.
    sbom = json.loads((pathlib.Path('artifacts') / f'Crystal.UI-{version}-sbom.cdx.json').read_text(encoding='utf-8'))
    assert sbom.get('bomFormat') == 'CycloneDX' and sbom.get('specVersion') == '1.5', f"SBOM format {sbom.get('bomFormat')!r}/{sbom.get('specVersion')!r} != CycloneDX 1.5 (F26-CON-02)"
    assert sbom.get('version') == 1, f"SBOM document version {sbom.get('version')!r} != 1 (F27-CON-04)"
    # Round-28 F28-CON-04: the metadata envelope ci generates (tools block, timestamp
    # shape) is pinned here too, not only at generation time.
    _tools = sbom.get('metadata', {}).get('tools', [])
    assert len(_tools) == 1 and _tools[0].get('vendor') == 'BIMSoftwareDev' and _tools[0].get('name') == 'Crystal.UI release pipeline' and str(_tools[0].get('version')) == version, f"SBOM metadata.tools {_tools!r} != one BIMSoftwareDev Crystal.UI release pipeline entry at {version} (F28-CON-04)"
    _ts = sbom.get('metadata', {}).get('timestamp')
    assert isinstance(_ts, str) and re.fullmatch(r'\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z', _ts), f"SBOM metadata.timestamp {_ts!r} != yyyy-MM-ddTHH:mm:ssZ shape (F28-CON-04)"
    # Round-29 F29-CON-02: shape alone admits 9999-99-99T99:99:99Z; the calendar
    # validity is pinned too (ci emits a real UTC instant).
    try:
        datetime.datetime.strptime(_ts, '%Y-%m-%dT%H:%M:%SZ')
    except ValueError:
        raise AssertionError(f"SBOM metadata.timestamp {_ts!r} is not a valid calendar date/time (F29-CON-02)")
    return sbom


def _sbom_file_hashes(sbom, digests):
    files = {}
    seen_refs = set()
    for c in sbom.get('components', []):
        ref = c.get('bom-ref')
        if ref is not None:
            assert ref not in seen_refs, f"duplicate SBOM component bom-ref: {ref}"
            seen_refs.add(ref)
        if c.get('type') != 'file':
            continue
        assert ref == f"file/{c.get('name')}", f"SBOM file component {c.get('name')} bom-ref {ref!r} != file/{c.get('name')} (F28-CON-04)"
        _hashes = c.get('hashes', [])
        assert len(_hashes) == 1 and _hashes[0].get('alg') == 'SHA-256', f"SBOM file component {c.get('name')} hashes {_hashes!r} != exactly one SHA-256 entry (F28-CON-04)"
        hashes = {'SHA-256': _hashes[0].get('content')}
        assert 'SHA-256' in hashes, f"SBOM file component {c.get('name')} has no SHA-256 hash"
        assert c['name'] not in files, f"duplicate SBOM file component: {c['name']}"
        files[c['name']] = hashes['SHA-256']
    expected_files = {name for name in digests if not name.endswith('.cdx.json')}
    assert set(files) == expected_files, f"SBOM file component set mismatch: extra={sorted(set(files)-expected_files)} missing={sorted(expected_files-set(files))}"
    for name, digest in digests.items():
        if name.endswith('.cdx.json'):
            continue
        assert files.get(name) == digest, f"SBOM hash mismatch for {name}"


def _check_third_party_set(sbom):
    """Third-party component-set pin (round-29 F29-ARCH-07 split of
    _check_third_party): returns the expected ref set."""
    third_party = {c.get('bom-ref') for c in sbom.get('components', []) if str(c.get('bom-ref', '')).startswith('third-party/')}
    expected_third_party = {'third-party/lucide-icons', 'third-party/inter-font', 'third-party/comfortaa-font', 'third-party/geist-mono-font'}
    assert third_party == expected_third_party, f"SBOM third-party component set mismatch: extra={sorted(third_party-expected_third_party)} missing={sorted(expected_third_party-third_party)}"
    return expected_third_party


def _check_third_party_licences(by_ref):
    """Per-ref licence/copyright/description pins (round-29 F29-ARCH-07
    split of _check_third_party)."""
    # Per-ref licence/copyright pins (round-20 F20-UP-01): a dropped licence or copyright in
    # the attested SBOM must fail verification, not just generation. Lucide is a superset
    # pin ({ISC, MIT} minimum); fonts are exact single-licence pins. Copyright bits are
    # checked against copyright+description combined (the Lucide Cole Bemis credit rides
    # in the description, the fonts in the copyright field).
    expected_licences = {
        'third-party/lucide-icons': {'ISC', 'MIT'},
        'third-party/inter-font': {'OFL-1.1'},
        'third-party/comfortaa-font': {'OFL-1.1'},
        'third-party/geist-mono-font': {'OFL-1.1'},
    }
    expected_copyright_bits = {
        'third-party/lucide-icons': ('Lucide Contributors', 'Cole Bemis'),
        'third-party/inter-font': ('Inter Project Authors',),
        'third-party/comfortaa-font': ('Comfortaa Project Authors',),
        'third-party/geist-mono-font': ('Geist Project Authors',),
    }
    for ref, expected_ids in expected_licences.items():
        comp = by_ref[ref]
        ids = {(e.get('license') or {}).get('id') for e in comp.get('licenses', [])}
        if ref == 'third-party/lucide-icons':
            assert expected_ids <= ids, f"SBOM component {ref} licence ids {sorted(str(i) for i in ids)} do not cover {sorted(expected_ids)}"
        else:
            assert ids == expected_ids, f"SBOM component {ref} licence ids {sorted(str(i) for i in ids)} != expected {sorted(expected_ids)}"
        text = (comp.get('copyright') or '') + ' ' + (comp.get('description') or '')
        for bit in expected_copyright_bits[ref]:
            assert bit in text, f"SBOM component {ref} copyright missing {bit!r}"
    # Round-27 F27-CON-04: the embedded third-party nodes carry identity too (ci fixes
    # type, proper name, pkg:generic purl, version and supplier at generation); pin it
    # here so a mislabelled or supplier-stripped node cannot ride the licence pins.
    # Lucide's version is a content-hash snapshot id, so its purl prefix pins the shape;
    # the font versions are upstream strings (the Inter purl escapes them), likewise
    # prefix-pinned rather than value-pinned.


def _check_third_party_identity(by_ref):
    """Third-party identity and hash pins (round-29 F29-ARCH-07 split of
    _check_third_party)."""
    _third_identity = {
        'third-party/lucide-icons': ('Lucide icons (embedded vector path data)', 'pkg:generic/lucide-icons@snapshot-', 'Lucide Contributors'),
        'third-party/inter-font': ('Inter font (embedded)', 'pkg:generic/inter@', 'The Inter Project Authors'),
        'third-party/comfortaa-font': ('Comfortaa font (embedded)', 'pkg:generic/comfortaa@', 'The Comfortaa Project Authors'),
        'third-party/geist-mono-font': ('Geist Mono font (embedded)', 'pkg:generic/geist-mono@', 'The Geist Project Authors'),
    }
    # Round-28 F28-CON-04: font versions are upstream strings ci parses from the TTF
    # name tables; pin the exact values and the EscapeDataString purl pairing here.
    # Each third-party node also carries exactly one SHA-256 hash (value recomputation
    # stays in publish.yml; presence, alg and hex shape pin here).
    _font_pins = {'third-party/inter-font': ('inter', '3.019;git-0a5106e0b'), 'third-party/comfortaa-font': ('comfortaa', '3.105'), 'third-party/geist-mono-font': ('geist-mono', '1.700')}
    # Round-29 F29-CON-02: the ci-emitted descriptions are pinned verbatim (the
    # copyright-bits scan above reads copyright+description combined, so a
    # description dropped or moved wholesale still passed), the Lucide
    # externalReferences url pair is pinned, and the Lucide snapshot id is
    # shape-pinned (ci derives it as 'snapshot-' + the first 12 lowercase hex
    # chars of the icons SHA-256; the value recomputation stays in publish.yml).
    _third_descriptions = {
        'third-party/lucide-icons': 'Copyright Lucide Contributors - https://lucide.dev; Feather-derived icon paths Copyright Cole Bemis (MIT) (see LICENSE-THIRD-PARTY.txt)',
        'third-party/inter-font': 'Copyright \u00a9 2020 The Inter Project Authors (see LICENSE-THIRD-PARTY.txt). SHA-256 of the source TTF (embedded via .g.resources)',
        'third-party/comfortaa-font': 'Copyright 2011 The Comfortaa Project Authors (https://github.com/alexeiva/comfortaa), with Reserved Font Name "Comfortaa". SHA-256 of the source TTF (embedded via .g.resources)',
        'third-party/geist-mono-font': 'Copyright 2024 The Geist Project Authors (https://github.com/vercel/geist-font.git). SHA-256 of the source TTF (embedded via .g.resources)',
    }
    for _ref, _exp_desc in _third_descriptions.items():
        assert by_ref[_ref].get('description') == _exp_desc, f"SBOM third-party component {_ref} description {by_ref[_ref].get('description')!r} != pinned ci description (F29-CON-02)"
    _lucide_ext = [(e.get('type'), e.get('url')) for e in by_ref['third-party/lucide-icons'].get('externalReferences') or []]
    assert _lucide_ext == [('website', 'https://lucide.dev'), ('website', 'https://feathericons.com')], f"SBOM Lucide externalReferences {_lucide_ext!r} != pinned website pair (F29-CON-02)"
    assert re.fullmatch(r'snapshot-[0-9a-f]{12}', str(by_ref['third-party/lucide-icons'].get('version'))), f"SBOM Lucide version {by_ref['third-party/lucide-icons'].get('version')!r} != snapshot-<12 lowercase hex> (F29-CON-02)"
    for _ref, (_exp_name, _exp_purl_prefix, _exp_supplier) in _third_identity.items():
        _comp = by_ref[_ref]
        _supplier = _comp.get('supplier') or {}
        _purl = str(_comp.get('purl') or '')
        _lucide_ok = _ref != 'third-party/lucide-icons' or _purl == f"pkg:generic/lucide-icons@{_comp.get('version')}"
        _font_ok = _ref not in _font_pins or (str(_comp.get('version')) == _font_pins[_ref][1] and _purl == f"pkg:generic/{_font_pins[_ref][0]}@{quote(_font_pins[_ref][1], safe='')}")
        _th = _comp.get('hashes', [])
        assert len(_th) == 1 and _th[0].get('alg') == 'SHA-256' and len(str(_th[0].get('content'))) == 64 and all(ch in '0123456789abcdef' for ch in str(_th[0].get('content'))), f"SBOM third-party component {_ref} hashes {_th!r} != exactly one lowercase 64-hex SHA-256 entry (F28-CON-04)"
        assert _comp.get('type') == 'library' and _comp.get('name') == _exp_name and _purl.startswith(_exp_purl_prefix) and _lucide_ok and _font_ok and bool(_comp.get('version')) and _supplier.get('type') == 'organization' and _supplier.get('name') == _exp_supplier, f"SBOM third-party component {_ref} identity/type/name/version/purl/supplier {_comp!r} != library {_exp_name} {_exp_purl_prefix}... {_exp_supplier} (F27-CON-04, F28-CON-04)"


def _check_third_party(sbom, by_ref):
    """Third-party SBOM pins (round-29 F29-ARCH-07): set, licences, identity."""
    expected_third_party = _check_third_party_set(sbom)
    _check_third_party_licences(by_ref)
    _check_third_party_identity(by_ref)
    return expected_third_party


def _check_first_party(sbom, by_ref, version, _library_ref, _templates_ref):
    # First-party licence pins (round-21 F21-OPS-06/F21-UP-03): the library and the metadata
    # root derive from the packed nuspec expression (single id OR one compound expression);
    # Templates carries the packed Templates nuspec licence. A dropped first-party licence
    # must fail verification, not ride the generation-time derivation silently.
    _first_party = {
        'root-component': sbom.get('metadata', {}).get('component', {}) or None,
        _library_ref: by_ref.get(_library_ref),
        _templates_ref: by_ref.get(_templates_ref),
    }
    for _ref, _comp in _first_party.items():
        assert _comp is not None, f"SBOM first-party component {_ref} missing"
        _ids = {(e.get('license') or {}).get('id') for e in _comp.get('licenses', [])}
        _exprs = {(e.get('expression') or '') for e in _comp.get('licenses', []) if e.get('expression')}
        if _ref == _templates_ref:
            assert (_ids == {'MIT'} and not _exprs) or _exprs == {'MIT'}, f"SBOM component {_ref} licences ids={sorted(str(i) for i in _ids)} expressions={sorted(_exprs)} != expected MIT (F21-UP-03)"
        else:
            assert (_ids == {'MIT', 'ISC', 'OFL-1.1'} and not _exprs) or _exprs == {'MIT AND ISC AND OFL-1.1'}, f"SBOM component {_ref} licences ids={sorted(str(i) for i in _ids)} expressions={sorted(_exprs)} != expected MIT AND ISC AND OFL-1.1 (F21-UP-03)"


def _check_identities(sbom, by_ref, version, _library_ref, _templates_ref):
    # SBOM identity pins (round-26 F26-CON-02): the graph refs are pinned above; the
    # document identities ci generated (root, library, Templates, Nice nodes) pin here.
    _root_comp = sbom.get('metadata', {}).get('component', {}) or {}
    assert _root_comp.get('bom-ref') == 'root-component' and _root_comp.get('type') == 'library' and _root_comp.get('name') == 'BIMSoftwareDev.Crystal.UI' and str(_root_comp.get('version')) == version and _root_comp.get('purl') == _library_ref and _root_comp.get('publisher') == 'BIMSoftwareDev', f"SBOM root component identity {_root_comp!r} != root-component library {_library_ref} publisher BIMSoftwareDev (F26-CON-02, F27-CON-04)"
    for _ref, _exp_name in ((_library_ref, 'BIMSoftwareDev.Crystal.UI'), (_templates_ref, 'BIMSoftwareDev.Crystal.UI.Templates')):
        _comp = by_ref.get(_ref) or {}
        assert _comp.get('type') == 'library' and _comp.get('name') == _exp_name and str(_comp.get('version')) == version and _comp.get('purl') == _ref, f"SBOM component {_ref} identity {_comp!r} != {_exp_name} {_ref} (F26-CON-02)"
    # Round-28 F28-CON-04: ci fixes the Templates description at generation; pin it
    # verbatim so a reworded or dropped description cannot ride the identity pin.
    _tpl_desc = 'Template package (content only): a generated project references BIMSoftwareDev.Crystal.UI plus the pinned packages declared in templates/crystal-revit-plugin/CrystalRevitPlugin.csproj (derived in this step - every non-library PackageReference, all conditional groups)'
    assert (by_ref.get(_templates_ref) or {}).get('description') == _tpl_desc, f"SBOM Templates component description {(by_ref.get(_templates_ref) or {}).get('description')!r} != pinned content-only description (F28-CON-04)"
    # Round-27 F27-CON-01: ci sets the Nice name to the csproj Include verbatim (proper
    # case) and lower-cases only the purl, so the expected name is the proper-case map,
    # never the lower-case bom-ref id a genuine ci SBOM fails against.
    _nice_names = {'nice3point.revit.api.revitapi': 'Nice3point.Revit.Api.RevitAPI', 'nice3point.revit.api.revitapiui': 'Nice3point.Revit.Api.RevitAPIUI'}
    _nice_refs = sorted(r for r in by_ref if str(r).startswith('pkg:nuget/nice3point.'))
    for _ref in _nice_refs:
        _comp = by_ref.get(_ref) or {}
        _rid, _rver = _ref[len('pkg:nuget/'):].rsplit('@', 1)
        _nids = {(e.get('license') or {}).get('id') for e in _comp.get('licenses', [])}
        assert _comp.get('type') == 'library' and _comp.get('name') == _nice_names.get(_rid) and str(_comp.get('version')) == _rver and _comp.get('purl') == _ref and _nids == {'MIT'}, f"SBOM Nice component {_ref} identity/licences {_comp!r} != library {_nice_names.get(_rid)} {_rver} MIT (F26-CON-02, F27-CON-01)"


def _check_graph(sbom, by_ref, _library_ref, _templates_ref, expected_third_party):
    # Generated-graph shape pins (round-22 F22-OPS-09): generation pins this shape in
    # ci.yml; the publish gate asserts it too, so an attenuated SBOM cannot ride through.
    _nice = sorted(r for r in by_ref if str(r).startswith('pkg:nuget/nice3point.'))
    _nice_ids = {r.rsplit('@', 1)[0] for r in _nice}
    assert len(_nice) == 4 and _nice_ids == {'pkg:nuget/nice3point.revit.api.revitapi', 'pkg:nuget/nice3point.revit.api.revitapiui'}, f"SBOM Nice3point generated components {_nice} != 2 ids x 2 Revit versions (F22-OPS-09)"
    _nice_versions = {r.rsplit('@', 1)[1] for r in _nice}
    assert _nice_versions == {'2025.4.60', '2027.4.0'}, f"SBOM Nice3point versions {sorted(_nice_versions)} != pinned Revit matrix {{'2025.4.60', '2027.4.0'}} (F25-CON-02)"
    _deps = {d.get('ref'): d.get('dependsOn') or [] for d in sbom.get('dependencies', [])}
    assert len(_deps.get(_library_ref, [])) == 4 and set(_deps.get(_library_ref, [])) == expected_third_party, f"SBOM library dependsOn {_deps.get(_library_ref)} != embedded third-party set (F22-OPS-09)"
    _tpl_deps = _deps.get(_templates_ref, [])
    assert len(_tpl_deps) == 5 and _tpl_deps[0] == _library_ref and set(_tpl_deps[1:]) == set(_nice), f"SBOM Templates dependsOn {_tpl_deps} != [library] + Nice3point set (F22-OPS-09)"
    # Total shape (round-24 F24-CON-02): the subsets above are pinned exactly, and so is
    # their sum - an inserted component or dependency entry cannot ride through.
    assert len(sbom.get('components', [])) == 13, f"SBOM components {len(sbom.get('components', []))} != 13 (3 files + 4 third-party + library + Templates + 4 Nice3point) (F24-CON-02)"
    assert len(sbom.get('dependencies', [])) == 2 and set(_deps) == {_library_ref, _templates_ref}, f"SBOM dependency entries {sorted(str(r) for r in _deps)} != library + Templates (F24-CON-02)"


def _check_artifacts_inventory(expected):
    # Round-26 F26-CON-03: the directory the push glob consumes is inventoried exactly.
    _on_disk = sorted(p.name for p in pathlib.Path('artifacts').iterdir())  # Round-27 F27-CON-03: directories count too, not only files
    assert _on_disk == sorted(expected), f"artifacts/ inventory {_on_disk} != expected exact set {sorted(expected)} (F26-CON-03)"


def _pin_nuspec(zf, entry, expected_id, version):
    # Round-29 F29-CON-01: the root nuspec is opened and its id/version pinned
    # against the package identity - garbage bytes or a mismatched identity
    # must fail here, not only at nuget push time.
    try:
        _root = ET.fromstring(zf.read(entry))
    except ET.ParseError as _exc:
        raise AssertionError(f"nuspec entry {entry} is not well-formed XML ({_exc}) (F29-CON-01)")
    assert _root.tag.rsplit('}', 1)[-1] == 'package', f"nuspec entry {entry} root element != package (F29-CON-01)"
    _vals = {}
    for _el in _root.iter():
        _ln = _el.tag.rsplit('}', 1)[-1]
        if _ln in ('id', 'version') and _ln not in _vals:
            _vals[_ln] = _el.text
    assert _vals.get('id') == expected_id and _vals.get('version') == version, f"nuspec entry {entry} id/version {_vals!r} != {expected_id}@{version} (F29-CON-01)"


def _check_packages(version):
    for path in sorted(pathlib.Path('artifacts').glob('*.nupkg')):
        if 'Templates' in path.name:
            with zipfile.ZipFile(path) as z:
                _tnames = z.namelist()
                assert _tnames, f"Templates package {path.name} is empty (content-only shape needs content, F26-CON-01)"
                assert not [n for n in _tnames if n.startswith('lib/')], f"Templates package {path.name} carries lib/ entries (content-only shape, F25-CON-03)"
                assert len(_tnames) == len(set(_tnames)), f"Templates package {path.name} carries duplicate zip entries (F28-CON-02)"
                assert any(n.startswith('content/') and not n.endswith('/') for n in _tnames), f"Templates package {path.name} carries no content/ file entry (content-only shape needs content files, F28-CON-02)"
                assert 'BIMSoftwareDev.Crystal.UI.Templates.nuspec' in _tnames, f"Templates package {path.name} missing its root .nuspec entry (F28-CON-02)"
                # Round-29 F29-CON-01: deep content shape - a root-level content
                # file alone no longer satisfies the Templates branch.
                assert 'content/crystal-revit-plugin/.template.config/template.json' in _tnames, f"Templates package {path.name} missing content/crystal-revit-plugin/.template.config/template.json (deep content shape, F29-CON-01)"
                _pin_nuspec(z, 'BIMSoftwareDev.Crystal.UI.Templates.nuspec', 'BIMSoftwareDev.Crystal.UI.Templates', version)
            continue
        with zipfile.ZipFile(path) as z:
            _names = z.namelist()
            libs = sorted({p.split('/')[1] for p in _names if p.startswith('lib/') and p.count('/') >= 2})
            if 'BIMSoftwareDev.Crystal.UI.nuspec' in _names:
                _pin_nuspec(z, 'BIMSoftwareDev.Crystal.UI.nuspec', 'BIMSoftwareDev.Crystal.UI', version)
        # Single-TFM since 2.0.0; keep in sync with the pack-job lib check in ci.yml.
        assert libs == ['net10.0-windows7.0'], (path, libs)
        # Round-26 F26-CON-01: satellites alone must not satisfy the TFM derivation.
        assert 'lib/net10.0-windows7.0/Crystal.UI.dll' in _names, f"{path} missing main assembly lib/net10.0-windows7.0/Crystal.UI.dll (F26-CON-01)"
        assert len(_names) == len(set(_names)), f"{path} carries duplicate zip entries (F27-CON-02)"
        assert 'BIMSoftwareDev.Crystal.UI.nuspec' in _names, f"{path} missing its root .nuspec entry BIMSoftwareDev.Crystal.UI.nuspec (F28-CON-02)"
        # Every satellite resource assembly must ride along (round-23 F23-I18N-01; the
        # culture list mirrors the pack-job satellite check in ci.yml).
        _cultures = ('cs', 'da', 'de', 'es', 'fi', 'fr', 'hu', 'it', 'ja', 'ko', 'nb', 'nl',
                     'pl', 'pt', 'pt-BR', 'ru', 'sv', 'tr', 'zh-Hans', 'zh-Hant')
        _missing_sat = [c for c in _cultures
                        if f'lib/net10.0-windows7.0/{c}/Crystal.UI.resources.dll' not in _names]
        assert not _missing_sat, f"{path} missing satellite resource assemblies {_missing_sat} (F23-I18N-01)"
    # Round-28 F28-CON-03: the symbol package is a zip too; open it like the nupkgs
    # (non-empty, unique entries) instead of trusting its digest alone.
    # Round-29 F29-CON-01: mirror the library depth - a root nuspec file entry
    # (identity-pinned) and at least one .pdb under lib/ are required, so a
    # directory-only or dummy symbol package no longer verifies.
    for path in sorted(pathlib.Path('artifacts').glob('*.snupkg')):
        with zipfile.ZipFile(path) as z:
            _snames = z.namelist()
            assert _snames, f"symbol package {path.name} carries no zip entries (F28-CON-03)"
            assert len(_snames) == len(set(_snames)), f"symbol package {path.name} carries duplicate zip entries (F28-CON-03)"
            assert 'BIMSoftwareDev.Crystal.UI.nuspec' in _snames, f"symbol package {path.name} missing its root .nuspec file entry (F29-CON-01)"
            assert any(n.startswith('lib/') and n.endswith('.pdb') and not n.endswith('/') for n in _snames), f"symbol package {path.name} carries no .pdb entry under lib/ (F29-CON-01)"
            _pin_nuspec(z, 'BIMSoftwareDev.Crystal.UI.nuspec', 'BIMSoftwareDev.Crystal.UI', version)


def main() -> int:
    # Round-26 F26-CON-05: every check below is an assert; under -O/-OO they compile
    # away and a corrupt fixture would print "assets verified" - refuse to run.
    if not __debug__:
        raise SystemExit("verify_release_assets.py must run without -O/-OO (its publish checks are asserts)")
    version = sys.argv[1]
    expected = _expected_assets(version)
    digests = _read_digests(expected)
    _check_downloaded(expected, digests)
    sbom = _load_sbom(version)
    by_ref = {c.get('bom-ref'): c for c in sbom.get('components', [])}
    _sbom_file_hashes(sbom, digests)
    expected_third_party = _check_third_party(sbom, by_ref)
    _library_ref = f"pkg:nuget/bimsoftwaredev.crystal.ui@{version}"
    _templates_ref = f"pkg:nuget/bimsoftwaredev.crystal.ui.templates@{version}"
    _check_first_party(sbom, by_ref, version, _library_ref, _templates_ref)
    _check_identities(sbom, by_ref, version, _library_ref, _templates_ref)
    _check_graph(sbom, by_ref, _library_ref, _templates_ref, expected_third_party)
    _check_artifacts_inventory(expected)
    _check_packages(version)
    print('assets verified: exact set, digests, SBOM hashes, lib/ TFMs')
    return 0




if __name__ == '__main__':
    raise SystemExit(main())
