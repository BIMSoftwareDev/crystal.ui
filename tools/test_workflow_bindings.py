#!/usr/bin/env python3
"""Semantic replay tests for the two SHA-512 local-artifact bindings (round-18 F18-OPS-02).

The publish.yml (bash) and ci.yml pack-publish (pwsh) confirm blocks bind the bytes served
by nuget.org to the attested local release artifact, so a pre-existing different-bytes
version on nuget.org cannot pass as a fresh publication. That binding was once present but
unreachable on the happy path (round-17 F17-OPS-01), and only bash -n / pwsh parse covered
it - these tests extract the exact workflow snippets and replay them offline with stubbed
transport: matching bytes pass, served-vs-sidecar mismatch fails, local-vs-served mismatch
fails, and a missing local artifact fails. Run by the pwsh-parse CI job. The stubs are id-aware (round-19 F19-OPS-06):
distinct served/sidecar bytes per package id, every requested id recorded and asserted
in order, and the index-never-lists-the-version liveness branch replayed on both shells.
"""
from __future__ import annotations

import base64
import hashlib
import os
import re
import shutil
import sys
import subprocess
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
VERSION = "9.9.9"
IDS = ("bimsoftwaredev.crystal.ui", "bimsoftwaredev.crystal.ui.templates")
SERVED = b"fixture package bytes served by the stubbed nuget.org\n"
OTHER = b"different fixture bytes entirely\n"


def _find_bash():
    # On Windows the PATH `bash` is usually the WSL shim, which fails when no distro is
    # installed (observed in CI, round-18 slice 18-B release run); the pwsh-parse job is
    # Windows, so resolve Git Bash explicitly there and fall back to a non-System32 bash.
    if os.name == "nt":
        for candidate in ("C:/Program Files/Git/bin/bash.exe", "C:/Program Files/Git/usr/bin/bash.exe"):
            if Path(candidate).exists():
                return candidate
        found = shutil.which("bash")
        if found and "system32" not in found.lower():
            return found
        return None
    return shutil.which("bash")


BASH_EXE = _find_bash()


def _read_lines(rel: str) -> list[str]:
    return (ROOT / rel).read_text(encoding="utf-8-sig").splitlines()


def _extract_bash_snippet() -> str:
    lines = _read_lines(".github/workflows/publish.yml")
    starts = [i for i, l in enumerate(lines) if 'version="$(printf' in l]
    assert len(starts) == 1, starts
    start = starts[0]
    hits = [i for i in range(start, len(lines)) if "do not re-push this version" in lines[i]]
    assert len(hits) == 1, hits
    fi = hits[0] + 2
    assert lines[fi].strip() == "fi", lines[fi]
    done = fi + 1
    assert lines[done].strip() == "done", lines[done]
    snippet = lines[start:done + 1]
    text = "\n".join(snippet)
    assert "local512=" in text and 'if [ -z "$localPkg" ]' in text
    assert text.index('[ -z "$localPkg" ]') < text.index("local512=")
    return text + "\n"


def _extract_pwsh_snippet() -> str:
    lines = _read_lines(".github/workflows/ci.yml")
    starts = [i for i, l in enumerate(lines) if "$liveVersion = ($env:GITHUB_REF_NAME" in l]
    assert len(starts) == 1, starts
    start = starts[0]
    hits = [i for i in range(start, len(lines))
            if "Release complete: GitHub Release created, both packages verified live" in lines[i]]
    assert len(hits) == 1, hits
    end = hits[0] - 1
    assert lines[end].strip() == "}", lines[end]
    snippet = lines[start:end + 1]
    text = "\n".join(snippet)
    assert "$local512" in text and "Test-Path $localPkg" in text
    assert text.index("Test-Path $localPkg") < text.index("$local512 =")
    return text + "\n"


def _sidecar(data: bytes) -> str:
    return base64.b64encode(hashlib.sha512(data).digest()).decode("ascii")


def _per_id(value, pkg_id):
    return value[pkg_id] if isinstance(value, dict) else value


def _make_case(case_dir: Path, *, served, sidecar_for, local, index_versions=None) -> None:
    for pkg_id in IDS:
        (case_dir / f"served-{pkg_id}").write_bytes(_per_id(served, pkg_id))
        (case_dir / f"sidecar-{pkg_id}").write_text(_sidecar(_per_id(sidecar_for, pkg_id)), encoding="ascii")
    versions = [VERSION] if index_versions is None else index_versions
    (case_dir / "index-versions").write_text(",".join(f'"{v}"' for v in versions), encoding="ascii")
    artifacts = case_dir / "artifacts"
    artifacts.mkdir()
    for pkg_id in IDS:
        data = _per_id(local, pkg_id)
        if data is not None:
            (artifacts / f"{pkg_id}.{VERSION}.nupkg").write_bytes(data)


# The stub is a bash FUNCTION, not a PATH shim: Git Bash prepends its own /usr/bin to
# PATH at startup, so a stub `curl` in a prepended directory loses to the real curl
# (observed in CI: the release-run replay hit nuget.org for real). A function wins.
CURL_FUNCTION = """curl() {
  local out="" url="" prev="" a="" rest="" pkg_id=""
  for a in "$@"; do
    if [ "$prev" = "-o" ]; then out="$a"; fi
    case "$a" in http*) url="$a" ;; esac
    prev="$a"
  done
  case "$url" in
    *index.json*) printf '{"versions":[%s]}' "$(cat "$STUB_DIR/index-versions")" ;;
    *.sha512)
      rest="${url##*flatcontainer/}"; pkg_id="${rest%%/*}"
      printf '%s\n' "$pkg_id" >> "$STUB_DIR/requested.log"
      cat "$STUB_DIR/sidecar-$pkg_id" ;;
    *)
      rest="${url##*flatcontainer/}"; pkg_id="${rest%%/*}"
      printf '%s\n' "$pkg_id" >> "$STUB_DIR/requested.log"
      cp "$STUB_DIR/served-$pkg_id" "$out" ;;
  esac
}
sleep() { :; }
"""


@unittest.skipUnless(BASH_EXE, "bash not available")
class PublishBashBindingReplayTests(unittest.TestCase):
    def _run(self, *, served, sidecar_for, local, index_versions=None):
        with tempfile.TemporaryDirectory() as td:
            case_dir = Path(td)
            _make_case(case_dir, served=served, sidecar_for=sidecar_for, local=local, index_versions=index_versions)
            for pkg_id in IDS:
                try:
                    Path(f"/tmp/{pkg_id}.{VERSION}.nupkg").unlink()
                except FileNotFoundError:
                    pass
            env = dict(os.environ)
            env["TAG"] = "v" + VERSION
            env["STUB_VERSION"] = VERSION
            env["STUB_DIR"] = str(case_dir).replace(chr(92), "/")
            result = subprocess.run(
                [BASH_EXE, "-c", "set -euo pipefail\n" + CURL_FUNCTION + _extract_bash_snippet()],
                cwd=str(case_dir), env=env, capture_output=True, text=True, timeout=120)
            for pkg_id in IDS:
                try:
                    Path(f"/tmp/{pkg_id}.{VERSION}.nupkg").unlink()
                except FileNotFoundError:
                    pass
            log = case_dir / "requested.log"
            requested = log.read_text(encoding="ascii").splitlines() if log.exists() else []
            return result, requested

    def test_bash_binding_accepts_matching_bytes(self):
        served = {IDS[0]: SERVED + IDS[0].encode(), IDS[1]: SERVED + IDS[1].encode()}
        result, requested = self._run(served=served, sidecar_for=served, local=served)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertEqual(requested, [IDS[0], IDS[0], IDS[1], IDS[1]])

    def test_bash_binding_rejects_sidecar_mismatch(self):
        result, _requested = self._run(served=SERVED, sidecar_for=OTHER, local=SERVED)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("package hash mismatch", result.stdout + result.stderr)

    def test_bash_binding_rejects_local_mismatch(self):
        result, _requested = self._run(served=SERVED, sidecar_for=SERVED, local=OTHER)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("different bytes than the release asset", result.stdout + result.stderr)

    def test_bash_binding_rejects_missing_local_artifact(self):
        result, _requested = self._run(served=SERVED, sidecar_for=SERVED, local=None)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("not found in artifacts", result.stdout + result.stderr)

    def test_bash_binding_rejects_unlisted_version(self):
        result, requested = self._run(served=SERVED, sidecar_for=SERVED, local=SERVED, index_versions=[])
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("does not list version", result.stdout + result.stderr)
        self.assertEqual(requested, [])


PWSH_HARNESS = """$ErrorActionPreference = 'Stop'
function Invoke-RestMethod { param($Uri, $TimeoutSec) if ($Uri -like '*index.json') { $versions = @(); if ($env:STUB_INDEX_VERSIONS) { $versions = @($env:STUB_INDEX_VERSIONS -split ';') }; return [pscustomobject]@{ versions = $versions } } elseif ($Uri -like '*.sha512') { $pkgId = ($Uri -split '/')[-3]; Add-Content -Path (Join-Path $env:STUB_DIR 'requested.log') -Value $pkgId; return (Get-Content -Raw (Join-Path $env:STUB_DIR "sidecar-$pkgId")).Trim() } else { throw "unexpected uri $Uri" } }
function Invoke-WebRequest { param($Uri, $OutFile, $TimeoutSec) $pkgId = ($Uri -split '/')[-3]; Add-Content -Path (Join-Path $env:STUB_DIR 'requested.log') -Value $pkgId; Copy-Item (Join-Path $env:STUB_DIR "served-$pkgId") $OutFile -Force }
function Start-Sleep { param($Seconds) }
$env:RUNNER_TEMP = $env:STUB_DIR
$env:GITHUB_REF_NAME = 'v' + $env:STUB_VERSION
__SNIPPET__
Write-Host 'REPLAY_OK'
"""


@unittest.skipUnless(shutil.which("pwsh"), "pwsh not available")
class CiPwshBindingReplayTests(unittest.TestCase):
    def _run(self, *, served, sidecar_for, local, index_versions=None):
        with tempfile.TemporaryDirectory() as td:
            case_dir = Path(td)
            _make_case(case_dir, served=served, sidecar_for=sidecar_for, local=local, index_versions=index_versions)
            harness = case_dir / "harness.ps1"
            harness.write_text(PWSH_HARNESS.replace("__SNIPPET__", _extract_pwsh_snippet()), encoding="utf-8")
            env = dict(os.environ)
            env["STUB_VERSION"] = VERSION
            env["STUB_INDEX_VERSIONS"] = VERSION if index_versions is None else ";".join(index_versions)
            env["STUB_DIR"] = str(case_dir).replace(chr(92), "/")
            result = subprocess.run(
                ["pwsh", "-NoProfile", "-File", str(harness)],
                cwd=str(case_dir), env=env, capture_output=True, text=True, timeout=180)
            log = case_dir / "requested.log"
            requested = log.read_text(encoding="ascii").splitlines() if log.exists() else []
            return result, requested

    def test_pwsh_binding_accepts_matching_bytes(self):
        served = {IDS[0]: SERVED + IDS[0].encode(), IDS[1]: SERVED + IDS[1].encode()}
        result, requested = self._run(served=served, sidecar_for=served, local=served)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertIn("REPLAY_OK", result.stdout)
        self.assertEqual(requested, [IDS[0], IDS[0], IDS[1], IDS[1]])

    def test_pwsh_binding_rejects_sidecar_mismatch(self):
        result, _requested = self._run(served=SERVED, sidecar_for=OTHER, local=SERVED)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("package hash mismatch", result.stdout + result.stderr)

    def test_pwsh_binding_rejects_local_mismatch(self):
        result, _requested = self._run(served=SERVED, sidecar_for=SERVED, local=OTHER)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("different bytes than the release asset", result.stdout + result.stderr)

    def test_pwsh_binding_rejects_missing_local_artifact(self):
        result, _requested = self._run(served=SERVED, sidecar_for=SERVED, local=None)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("not found", result.stdout + result.stderr)

    def test_pwsh_binding_rejects_unlisted_version(self):
        result, requested = self._run(served=SERVED, sidecar_for=SERVED, local=SERVED, index_versions=[])
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("does not list", result.stdout + result.stderr)
        self.assertEqual(requested, [])


class PwshParseVerifierGuardTests(unittest.TestCase):
    """The pwsh-parse step must run both suites under Invoke-Checked (round-20 F20-OPS-01):
    a pwsh step's exit code is only the last command's, so a bare verifier invocation
    followed by a passing bindings replay would mask a verifier regression."""

    def test_workflow_concurrency_groups_pinned(self):
        # Round-29 F29-OPS-03: the per-tag CI group (F28-OPS-03) and its
        # workflow twins pin as exact strings, so a workflow tidy-up cannot
        # silently revert the tag serialisation.
        ci = ROOT.joinpath(".github/workflows/ci.yml").read_text(encoding="utf-8-sig")
        self.assertIn("group: ${{ startsWith(github.ref, 'refs/tags/') && format('ci-{0}', github.ref) || format('ci-{0}-{1}', github.event_name, github.ref) }}", ci)
        self.assertIn("cancel-in-progress: ${{ !startsWith(github.ref, 'refs/tags/') }}", ci)
        codeql = ROOT.joinpath(".github/workflows/codeql.yml").read_text(encoding="utf-8-sig")
        self.assertIn("group: codeql-${{ github.event_name }}-${{ github.ref }}", codeql)
        self.assertIn("cancel-in-progress: ${{ github.event_name == 'push' || github.event_name == 'pull_request' }}", codeql)
        locks = ROOT.joinpath(".github/workflows/gen-locks.yml").read_text(encoding="utf-8-sig")
        self.assertIn("group: gen-locks", locks)
        self.assertIn("cancel-in-progress: false", locks)
        publish = ROOT.joinpath(".github/workflows/publish.yml").read_text(encoding="utf-8-sig")
        self.assertIn("group: publish-${{ inputs.tag }}", publish)
        self.assertIn("cancel-in-progress: false", publish)

    def test_pwsh_parse_and_classifier_topology_pinned(self):
        # Round-29 F29-OPS-01: the classifier suite runs in its own job with a
        # 30-minute budget; pwsh-parse keeps the parse gate plus the four tool
        # suites at 15 minutes, and the aggregator needs both.
        lines = _read_lines(".github/workflows/ci.yml")
        pwsh_at = lines.index("  pwsh-parse:")
        classifier_at = lines.index("  classifier:")
        build_test_at = lines.index("  build-test:")
        self.assertLess(pwsh_at, classifier_at)
        self.assertLess(classifier_at, build_test_at)
        pwsh_segment = "\n".join(lines[pwsh_at:classifier_at])
        self.assertIn("timeout-minutes: 15", pwsh_segment)
        self.assertNotIn("test_bump_version.py", pwsh_segment)
        classifier_segment = "\n".join(lines[classifier_at:build_test_at])
        self.assertIn("timeout-minutes: 30", classifier_segment)
        self.assertIn("run: python tools/test_bump_version.py", classifier_segment)
        aggregator = "\n".join(lines[build_test_at:build_test_at + 16])
        self.assertIn("needs: [build, logic, test, gates, smoke, pwsh-parse, classifier]", aggregator)
        self.assertIn("needs.classifier.result", aggregator)

    def test_release_asset_step_runs_both_suites_under_invoke_checked(self):
        lines = _read_lines(".github/workflows/ci.yml")
        starts = [i for i, l in enumerate(lines) if "Release asset verifier and workflow binding replay tests" in l]
        self.assertEqual(len(starts), 1, starts)
        block = []
        for line in lines[starts[0] + 1:]:
            if line.startswith("      - name:"):
                break
            block.append(line)
        text = "\n".join(block)
        self.assertIn("function Invoke-Checked", text)
        self.assertIn("Invoke-Checked { python tools/test_verify_release_assets.py }", text)
        self.assertIn("Invoke-Checked { python tools/test_workflow_bindings.py }", text)
        bare = [l.strip() for l in block if l.strip().startswith("python tools/test_")]
        self.assertEqual(bare, [], bare)

    def test_sbom_generation_and_verifier_messages_pinned(self):
        # Round-23 F23-OPS-04/F23-CON-03: the SBOM generation diagnostics in ci.yml
        # and the verifier's generated-graph messages are pinned so a stale-string
        # regression (the round-22 F22-OPS-06 class) fails offline, not at publish.
        ci_text = ROOT.joinpath(".github/workflows/ci.yml").read_text(encoding="utf-8-sig")
        self.assertIn("expected exactly 2 (2025/2027 pins", ci_text)
        self.assertIn("expected exactly 4 (Nice3point.Revit.Api.RevitAPI and .RevitAPIUI x 2 RevitApiVersions", ci_text)
        verifier_text = ROOT.joinpath("tools/verify_release_assets.py").read_text(encoding="utf-8-sig")
        self.assertIn("SBOM Nice3point generated components", verifier_text)
        self.assertIn("SBOM library dependsOn", verifier_text)
        self.assertIn("SBOM Templates dependsOn", verifier_text)
        # Round-28 F28-CON-08: the twin values are parsed and compared, not just
        # substring-pinned - a one-sided edit to the cultures, the asset-name
        # templates, the Nice versions, the third-party identity tuples or the
        # file bom-ref form fails offline here instead of at publish dispatch.
        _ci_cultures = re.findall(r"'([^']+)'", re.search(r"\$cultures = @\(([^)]*)\)", ci_text).group(1))
        _verifier_cultures = re.findall(r"'([^']+)'", re.search(r"_cultures = \(([^)]*)\)", verifier_text).group(1))
        self.assertEqual(_ci_cultures, _verifier_cultures)
        _verifier_assets = set(re.findall(r'f"([^"]*\{version\}[^"]*)"', verifier_text.split("def _read_digests")[0]))
        _ci_assets = {m.replace("$env:VERSION", "{version}").replace("$version", "{version}") for m in re.findall(r'"((?:BIMSoftwareDev|Crystal\.UI-)[^"]*\.(?:nupkg|snupkg|json))"', ci_text)}
        self.assertEqual(_verifier_assets, _ci_assets)
        # Round-29 F29-CON-03: each ci exact-set block individually (the union
        # above would stay green if one step dropped/renamed an asset line).
        _ci_blocks = re.findall(r"\$expected = @\(\s*((?:\"[^\"]+\"\s*)+)\)", ci_text)
        self.assertEqual(len(_ci_blocks), 3, _ci_blocks)
        for _block in _ci_blocks:
            _names = [m.replace("$env:VERSION", "{version}").replace("$version", "{version}") for m in re.findall(r'"([^"]+)"', _block)]
            self.assertEqual(sorted(_names), sorted(_verifier_assets), _names)
        # Round-29 F29-CON-03: publish.yml's download patterns are pinned exactly
        # (they decide which release assets the manual publish path can see).
        _pub_text = ROOT.joinpath(".github/workflows/publish.yml").read_text(encoding="utf-8-sig")
        self.assertEqual(re.findall(r"--pattern '([^']+)'", _pub_text),
                         ['*.nupkg', '*.snupkg', 'Crystal.UI-*-sbom.cdx.json'])
        _template_versions = set(re.findall(r"<RevitApiVersion>([^<]+)</RevitApiVersion>", ROOT.joinpath("templates/crystal-revit-plugin/CrystalRevitPlugin.csproj").read_text(encoding="utf-8-sig")))
        _verifier_versions = set(re.search(r"_nice_versions == \{([^}]*)\}", verifier_text).group(1).replace("'", "").split(", "))
        self.assertEqual(_template_versions, _verifier_versions)
        _verifier_third = {ref: (name, supplier) for ref, name, _purl, supplier in re.findall(r"'(third-party/[^']+)': \(\s*'([^']+)',\s*'([^']+)',\s*'([^']+)'\)", verifier_text)}
        _ci_third = {}
        for _m in re.finditer(r"'bom-ref' = '(third-party/[^']+)'", ci_text):
            _seg = ci_text[_m.start():_m.start() + 900]
            _ci_third[_m.group(1)] = (re.search(r"name = '([^']+)'", _seg).group(1), re.search(r"supplier = @\{ type = 'organization'; name = '([^']+)'", _seg).group(1))
        self.assertEqual(_verifier_third, _ci_third)
        _verifier_purl_stems = {ref: purl.split("@")[0] + "@" for ref, _name, purl, _supplier in re.findall(r"'(third-party/[^']+)': \(\s*'([^']+)',\s*'([^']+)',\s*'([^']+)'\)", verifier_text)}
        _ci_purl_stems = {}
        for _ref in _verifier_third:
            _at = ci_text.index(f"'bom-ref' = '{_ref}'")
            _ci_purl_stems[_ref] = re.search(r'purl = "(pkg:generic/[^"]*?)@', ci_text[_at:_at + 900]).group(1) + "@"
        self.assertEqual(_verifier_purl_stems, _ci_purl_stems)
        # Round-29 F29-CON-03: the ci third-party table is parsed per-field
        # (type, licence ids, supplier) against the verifier's pinned tables,
        # not only (name, supplier) + purl stems - a one-sided ci licence/type
        # edit now fails offline instead of at publish dispatch.
        _ci_third_full = {}
        for _m in re.finditer(r"'bom-ref' = '(third-party/[^']+)'", ci_text):
            _next = ci_text.find("'bom-ref'", _m.end())
            _seg = ci_text[_m.start():(_next if _next != -1 else _m.start() + 900)]
            _pre = ci_text[max(0, _m.start() - 40):_m.start()]
            _ci_third_full[_m.group(1)] = (
                re.search(r"type = '([^']+)'", _pre + _seg).group(1),
                frozenset(re.findall(r"license = @\{ id = '([^']+)' \}", _seg)),
                re.search(r"supplier = @\{ type = 'organization'; name = '([^']+)'", _seg).group(1))
        _verifier_licences = {ref: frozenset(re.findall(r"'([^']+)'", ids)) for ref, ids in re.findall(r"'(third-party/[^']+)': \{([^}]*)\}", verifier_text)}
        _expected_third_full = {ref: ('library', _verifier_licences[ref], _verifier_third[ref][1]) for ref in _verifier_third}
        self.assertEqual(_expected_third_full, _ci_third_full)
        self.assertEqual(re.findall(r"'bom-ref' = \"(file/[^\"]*)\"", ci_text), ["file/$($file.Name)"])


def setUpModule():
    # Round-27 F27-OPS-02, discovery-proof round-28 F28-OPS-01: every unittest entry
    # path (script, -m unittest, discover) announces the replay legs that did not run.
    _skipped = []
    if shutil.which('pwsh') is None:
        _legs = [m for m in dir(CiPwshBindingReplayTests) if m.startswith('test_')]
        _skipped.append(f"{len(_legs)} pwsh binding legs (no pwsh on PATH)")
    if not BASH_EXE:
        _legs = [m for m in dir(PublishBashBindingReplayTests) if m.startswith('test_')]
        _skipped.append(f"{len(_legs)} bash binding legs (no bash on PATH)")
    if _skipped:
        print(f"note: {', '.join(_skipped)} skipped locally; the CI pwsh-parse job is authoritative (round-27 F27-OPS-02, round-28 F28-OPS-01)", file=sys.stderr)
    if shutil.which('pwsh') is None and os.environ.get('CRYSTAL_REQUIRE_PWSH') == '1':
        print('error: CRYSTAL_REQUIRE_PWSH=1 but pwsh not found on PATH', file=sys.stderr)
        raise SystemExit(2)


if __name__ == "__main__":
    if shutil.which('pwsh') is None and os.environ.get('CRYSTAL_REQUIRE_PWSH') == '1':
        print('error: CRYSTAL_REQUIRE_PWSH=1 but pwsh not found on PATH', file=sys.stderr)
        raise SystemExit(2)
    unittest.main()
