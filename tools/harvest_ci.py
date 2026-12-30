#!/usr/bin/env python3
"""Harvest a CI run's artifacts into the pinned gate lists (round-22 F22-QA-09).

The harvest choreography (docs/RELEASE.md step 7) used to be five-plus manual
steps across artifacts, XML extraction, sorting, BOM/CRLF rules and three
literal locations. This script does the mechanical half and prints the rest:

- extract the sorted UnitTestResult testName set from the net10 leg TRX (and the
  LogicTests TRX when supplied) and diff it against the pinned lists in
  .github/test-names/;
- print the ci.yml test-total literal move each diff implies (literals are
  printed, never silently edited - the PERF re-record and the ci.yml totals
  stay explicit, reviewable edits in the harvest commit);
- locate PublicApi.snapshot.actual-net10.txt in the artifacts and, only with
  --copy-snapshot, copy it over the committed snapshot with CRLF normalized to
  LF and the destination's BOM presence kept;
- with --write-names, rewrite the pinned name lists (sorted, LF, trailing
  newline). Without it nothing in the repo is touched.

Usage:
    python3 tools/harvest_ci.py --run 52704057470 --download
    python3 tools/harvest_ci.py --artifacts artifacts --logic-trx logic.trx --write-names

--artifacts is the directory holding test-results-net10 (the gh-download layout
used by tools/perf_rerecord.py). --download fetches that one artifact with gh
into <artifacts>/test-results-net10 (a single-artifact download is flat, which
is exactly that layout). Exit code 0 means the harvest report printed; 2 means
the inputs were missing or unparseable.
"""

import argparse
import re
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

SNAPSHOT_NAME = "PublicApi.snapshot.actual-net10.txt"
BOM = b"\xef\xbb\xbf"


def extract_test_names(trx_path):
    """Sorted distinct UnitTestResult testName values from one TRX file."""
    names = set()
    for element in ET.parse(trx_path).getroot().iter():
        if element.tag.rsplit("}", 1)[-1] == "UnitTestResult":
            name = element.get("testName")
            if name:
                names.add(name)
    return sorted(names)


def find_trx(artifacts_dir, leg):
    leg_dir = Path(artifacts_dir) / f"test-results-{leg}"
    if not leg_dir.is_dir():
        return None
    candidates = sorted(leg_dir.rglob("*.trx"))
    return candidates[0] if candidates else None


def read_pinned(path):
    path = Path(path)
    if not path.is_file():
        return []
    return [line.strip() for line in path.read_text(encoding="utf-8-sig").splitlines() if line.strip()]


def diff_names(pinned, actual):
    return sorted(set(actual) - set(pinned)), sorted(set(pinned) - set(actual))


def ci_total(ci_text, leg):
    match = re.search(rf"'test-results-{leg}'\s*=\s*(\d+)", ci_text)
    return int(match.group(1)) if match else None


def find_snapshot_actual(artifacts_dir):
    artifacts_dir = Path(artifacts_dir)
    preferred = sorted(artifacts_dir.rglob(SNAPSHOT_NAME))
    if preferred:
        return preferred[0]
    generic = sorted(artifacts_dir.rglob("PublicApi.snapshot.actual-*.txt"))
    return generic[0] if generic else None


def copy_snapshot(source, dest):
    """Copy a snapshot actual over the committed snapshot: CRLF normalized to LF,
    the destination's BOM presence kept (the committed file carries no BOM)."""
    dest = Path(dest)
    had_bom = dest.is_file() and dest.read_bytes().startswith(BOM)
    text = Path(source).read_bytes().decode("utf-8-sig")
    text = text.replace("\r\n", "\n").replace("\r", "\n")
    dest.write_bytes((BOM if had_bom else b"") + text.encode("utf-8"))
    return had_bom


def write_pinned(path, names):
    Path(path).write_bytes(("\n".join(names) + "\n").encode("utf-8"))


def report_leg(leg, actual, pinned_path, ci_path, write_names, out):
    added, removed = diff_names(read_pinned(pinned_path), actual)
    out.write(f"{leg}: actual={len(actual)} pinned={len(read_pinned(pinned_path))} "
              f"added={len(added)} removed={len(removed)}\n")
    for name in added[:20]:
        out.write(f"  + {name}\n")
    for name in removed[:20]:
        out.write(f"  - {name}\n")
    if Path(ci_path).is_file():
        current = ci_total(Path(ci_path).read_text(encoding="utf-8-sig"), leg)
        if current is not None and current != len(actual):
            out.write(f"  ci.yml 'test-results-{leg}' literal: {current} -> {len(actual)} (edit deliberately)\n")
    if write_names:
        write_pinned(pinned_path, actual)
        out.write(f"  wrote {pinned_path}\n")
    return added, removed


def download_leg(run, artifacts_dir, repo):
    leg_dir = Path(artifacts_dir) / "test-results-net10"
    leg_dir.mkdir(parents=True, exist_ok=True)
    command = ["gh", "run", "download", str(run), "--repo", repo or "BIMSoftwareDev/crystal.ui",
               "-n", "test-results-net10", "-D", str(leg_dir)]
    subprocess.run(command, check=True)


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--run", help="CI run id (required with --download; printed for the PERF re-record hint)")
    parser.add_argument("--artifacts", default="artifacts",
                        help="directory holding test-results-net10 (default: artifacts)")
    parser.add_argument("--download", action="store_true",
                        help="download test-results-net10 for --run into <artifacts>/test-results-net10 via gh")
    parser.add_argument("--repo", help="GitHub repo for --download (default: BIMSoftwareDev/crystal.ui)")
    parser.add_argument("--repo-root", default=".",
                        help="checkout root holding .github/test-names (default: .)")
    parser.add_argument("--logic-trx", help="LogicTests TRX from a local LogicTests run (optional)")
    parser.add_argument("--write-names", action="store_true",
                        help="rewrite the pinned test-name lists from the extracted sets")
    parser.add_argument("--copy-snapshot", action="store_true",
                        help="copy the found snapshot actual over the committed snapshot")
    parser.add_argument("--snapshot-out",
                        help="snapshot destination (default: <repo-root>/tests/Crystal.UI.Tests/PublicApi.snapshot.txt)")
    args = parser.parse_args(argv)
    out = sys.stdout
    artifacts = Path(args.artifacts)
    root = Path(args.repo_root)

    if args.download:
        if not args.run:
            out.write("error: --download needs --run\n")
            return 2
        download_leg(args.run, artifacts, args.repo)

    trx = find_trx(artifacts, "net10")
    if trx is None:
        out.write(f"error: no TRX under {artifacts / 'test-results-net10'} - download the artifact first\n")
        return 2
    try:
        actual = extract_test_names(trx)
    except (ET.ParseError, OSError) as ex:
        out.write(f"error: cannot parse {trx}: {ex}\n")
        return 2
    report_leg("net10", actual, root / ".github" / "test-names" / "test-results-net10.txt",
               root / ".github" / "workflows" / "ci.yml", args.write_names, out)

    logic_trx = Path(args.logic_trx) if args.logic_trx else find_trx(artifacts, "logic")
    if logic_trx is not None:
        try:
            logic_actual = extract_test_names(logic_trx)
        except (ET.ParseError, OSError) as ex:
            out.write(f"error: cannot parse {logic_trx}: {ex}\n")
            return 2
        report_leg("logic", logic_actual, root / ".github" / "test-names" / "test-results-logic.txt",
                   root / ".github" / "workflows" / "ci.yml", args.write_names, out)

    snapshot = find_snapshot_actual(artifacts)
    if snapshot is not None:
        out.write(f"snapshot actual: {snapshot}\n")
        if args.copy_snapshot:
            dest = Path(args.snapshot_out) if args.snapshot_out else \
                root / "tests" / "Crystal.UI.Tests" / "PublicApi.snapshot.txt"
            had_bom = copy_snapshot(snapshot, dest)
            out.write(f"  copied to {dest} (BOM kept: {had_bom})\n")

    if args.run:
        out.write(f"PERF re-record (same run): python3 tools/perf_rerecord.py --run {args.run} "
                  f"--artifacts {artifacts}\n")
    return 0


if __name__ == "__main__":
    sys.exit(main())
