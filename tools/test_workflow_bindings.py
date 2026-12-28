#!/usr/bin/env python3
"""Semantic replay tests for the two SHA-512 local-artifact bindings (round-18 F18-OPS-02).

The publish.yml (bash) and ci.yml pack-publish (pwsh) confirm blocks bind the bytes served
by nuget.org to the attested local release artifact, so a pre-existing different-bytes
version on nuget.org cannot pass as a fresh publication. That binding was once present but
unreachable on the happy path (round-17 F17-OPS-01), and only bash -n / pwsh parse covered
it - these tests extract the exact workflow snippets and replay them offline with stubbed
transport: matching bytes pass, served-vs-sidecar mismatch fails, local-vs-served mismatch
fails, and a missing local artifact fails. Run by the pwsh-parse CI job.
"""
from __future__ import annotations

import base64
import hashlib
import os
import shutil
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


def _make_case(case_dir: Path, *, served: bytes, sidecar_for: bytes, local: bytes | None) -> None:
    (case_dir / "served").write_bytes(served)
    (case_dir / "sidecar").write_text(_sidecar(sidecar_for), encoding="ascii")
    if local is not None:
        artifacts = case_dir / "artifacts"
        artifacts.mkdir()
        for pkg_id in IDS:
            (artifacts / f"{pkg_id}.{VERSION}.nupkg").write_bytes(local)


# The stub is a bash FUNCTION, not a PATH shim: Git Bash prepends its own /usr/bin to
# PATH at startup, so a stub `curl` in a prepended directory loses to the real curl
# (observed in CI: the release-run replay hit nuget.org for real). A function wins.
CURL_FUNCTION = """curl() {
  local out="" url="" prev="" a=""
  for a in "$@"; do
    if [ "$prev" = "-o" ]; then out="$a"; fi
    case "$a" in http*) url="$a" ;; esac
    prev="$a"
  done
  case "$url" in
    *index.json*) printf '{"versions":["%s"]}' "$STUB_VERSION" ;;
    *.sha512) cat "$STUB_DIR/sidecar" ;;
    *) cp "$STUB_DIR/served" "$out" ;;
  esac
}
"""


@unittest.skipUnless(BASH_EXE, "bash not available")
class PublishBashBindingReplayTests(unittest.TestCase):
    def _run(self, *, served, sidecar_for, local):
        with tempfile.TemporaryDirectory() as td:
            case_dir = Path(td)
            _make_case(case_dir, served=served, sidecar_for=sidecar_for, local=local)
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
                [BASH_EXE, "-c", CURL_FUNCTION + _extract_bash_snippet()],
                cwd=str(case_dir), env=env, capture_output=True, text=True, timeout=120)
            try:
                Path(f"/tmp/{IDS[0]}.{VERSION}.nupkg").unlink()
            except FileNotFoundError:
                pass
            return result

    def test_bash_binding_accepts_matching_bytes(self):
        result = self._run(served=SERVED, sidecar_for=SERVED, local=SERVED)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_bash_binding_rejects_sidecar_mismatch(self):
        result = self._run(served=SERVED, sidecar_for=OTHER, local=SERVED)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("package hash mismatch", result.stdout + result.stderr)

    def test_bash_binding_rejects_local_mismatch(self):
        result = self._run(served=SERVED, sidecar_for=SERVED, local=OTHER)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("different bytes than the release asset", result.stdout + result.stderr)

    def test_bash_binding_rejects_missing_local_artifact(self):
        result = self._run(served=SERVED, sidecar_for=SERVED, local=None)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("not found in artifacts", result.stdout + result.stderr)


PWSH_HARNESS = """$ErrorActionPreference = 'Stop'
function Invoke-RestMethod { param($Uri, $TimeoutSec) if ($Uri -like '*index.json') { return [pscustomobject]@{ versions = @($env:STUB_VERSION) } } elseif ($Uri -like '*.sha512') { return (Get-Content -Raw (Join-Path $env:STUB_DIR 'sidecar')).Trim() } else { throw "unexpected uri $Uri" } }
function Invoke-WebRequest { param($Uri, $OutFile, $TimeoutSec) Copy-Item (Join-Path $env:STUB_DIR 'served') $OutFile -Force }
function Start-Sleep { param($Seconds) }
$env:RUNNER_TEMP = $env:STUB_DIR
$env:GITHUB_REF_NAME = 'v' + $env:STUB_VERSION
__SNIPPET__
Write-Host 'REPLAY_OK'
"""


@unittest.skipUnless(shutil.which("pwsh"), "pwsh not available")
class CiPwshBindingReplayTests(unittest.TestCase):
    def _run(self, *, served, sidecar_for, local):
        with tempfile.TemporaryDirectory() as td:
            case_dir = Path(td)
            _make_case(case_dir, served=served, sidecar_for=sidecar_for, local=local)
            harness = case_dir / "harness.ps1"
            harness.write_text(PWSH_HARNESS.replace("__SNIPPET__", _extract_pwsh_snippet()), encoding="utf-8")
            env = dict(os.environ)
            env["STUB_VERSION"] = VERSION
            env["STUB_DIR"] = str(case_dir).replace(chr(92), "/")
            return subprocess.run(
                ["pwsh", "-NoProfile", "-File", str(harness)],
                cwd=str(case_dir), env=env, capture_output=True, text=True, timeout=180)

    def test_pwsh_binding_accepts_matching_bytes(self):
        result = self._run(served=SERVED, sidecar_for=SERVED, local=SERVED)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertIn("REPLAY_OK", result.stdout)

    def test_pwsh_binding_rejects_sidecar_mismatch(self):
        result = self._run(served=SERVED, sidecar_for=OTHER, local=SERVED)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("package hash mismatch", result.stdout + result.stderr)

    def test_pwsh_binding_rejects_local_mismatch(self):
        result = self._run(served=SERVED, sidecar_for=SERVED, local=OTHER)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("different bytes than the release asset", result.stdout + result.stderr)

    def test_pwsh_binding_rejects_missing_local_artifact(self):
        result = self._run(served=SERVED, sidecar_for=SERVED, local=None)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("not found", result.stdout + result.stderr)


if __name__ == "__main__":
    unittest.main()
