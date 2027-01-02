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
  newline); --write-names without a LogicTests TRX fails instead of leaving
  the logic leg silently stale. Without it nothing in the repo is touched,
  and a pin diff exits 2;
- with --copy-goldens, copy actual-goldens PNGs over the committed
  VisualBaselines and sync the README screenshot copies from the refreshed
  baselines (pairs parsed from ReadmeScreenshotParityTests).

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
from collections import Counter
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


def trx_problems(trx_path):
    """Integrity problems in one TRX (round-27 F27-QA-06): duplicate testName values
    collapse in the sorted-distinct pin, and a Counters total disagreeing with the
    UnitTestResult row count means the file was truncated or merged. Failed results
    are deliberately not a problem: golden harvests legitimately come from a leg
    whose golden assertions failed, and its name set is still complete."""
    names = []
    counters_totals = []
    for element in ET.parse(trx_path).getroot().iter():
        tag = element.tag.rsplit("}", 1)[-1]
        if tag == "UnitTestResult":
            name = element.get("testName")
            if name:
                names.append(name)
        elif tag == "Counters":
            counters_totals.append(element.get("total"))
    problems = []
    distinct = len(set(names))
    if distinct != len(names):
        dups = sorted(name for name, count in Counter(names).items() if count > 1)
        problems.append(f"{len(names)} results collapse to {distinct} distinct names; duplicates: {', '.join(dups[:5])} (round-27 F27-QA-06)")
    # Round-28 F28-QA-01: exactly one Counters element - a missing or duplicated
    # counters block never passes silently (a truncated TRX must refuse).
    if len(counters_totals) != 1:
        problems.append(f"expected exactly one Counters element, found {len(counters_totals)} (round-28 F28-QA-01)")
    else:
        try:
            counters_total = int(counters_totals[0])
        except (TypeError, ValueError):
            problems.append(f"Counters total={counters_totals[0]!r} is not an integer (round-28 F28-QA-01)")
        else:
            if counters_total != len(names):
                problems.append(f"Counters total={counters_total} disagrees with {len(names)} UnitTestResult rows (round-27 F27-QA-06)")
    return problems


def find_trx(artifacts_dir, leg):
    leg_dir = Path(artifacts_dir) / f"test-results-{leg}"
    if not leg_dir.is_dir():
        return None
    candidates = sorted(leg_dir.rglob("*.trx"))
    if candidates:
        # Round-28 F28-QA-01 (supersedes the round-24 first-pick warning): refuse -
        # a harvest must never guess which TRX carries the leg's name set.
        if len(candidates) > 1:
            raise ValueError(f"{len(candidates)} TRX candidates under {leg_dir} ({', '.join(c.name for c in candidates)}) - refusing to pick one; keep exactly one TRX per leg artifact (round-28 F28-QA-01)")
        return candidates[0]
    return None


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
    # Round-23 F23-QA-04: the net10 name only - a non-net10 actual is a stale-leg
    # artifact and must never be harvested over the committed snapshot.
    preferred = sorted(Path(artifacts_dir).rglob(SNAPSHOT_NAME))
    if len(preferred) > 1:
        raise ValueError(f"{len(preferred)} {SNAPSHOT_NAME} candidates under {artifacts_dir} ({', '.join(str(_p) for _p in preferred)}) - refusing to pick one; keep exactly one net10 snapshot actual per artifacts tree (round-29 F29-QA-02)")
    return preferred[0] if preferred else None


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


def download_leg(run, artifacts_dir, repo, expected_sha=None):
    # Round-26 F26-OPS-01: verify the id is a CI run (and at the expected SHA when
    # supplied) before downloading, so a same-SHA CodeQL run fails with guidance
    # instead of a raw artifact-missing traceback.
    import json as _json
    # Round-27 F27-OPS-01: a download without an expected SHA verifies only the
    # workflow name - refuse instead of failing open when HEAD cannot be resolved.
    if not expected_sha:
        raise SystemExit(f"error: refusing to download run {run} without an expected HEAD SHA (round-27 F27-OPS-01) - run from a git checkout so HEAD resolves")
    repo_name = repo or "BIMSoftwareDev/crystal.ui"
    try:
        _probe = subprocess.run(["gh", "run", "view", str(run), "--repo", repo_name,
                                 "--json", "workflowName,headSha"], capture_output=True, text=True, timeout=60)
    except subprocess.TimeoutExpired:
        raise SystemExit("error: gh probe timed out after 60 seconds (round-29 F29-OPS-04)")
    except OSError:
        raise SystemExit("error: gh not found on PATH - install GitHub CLI or download the test-results-net10 artifact manually (round-27 F27-OPS-01)")
    _wf, _sha = "", ""
    if _probe.returncode == 0:
        try:
            _data = _json.loads(_probe.stdout)
            _wf, _sha = str(_data.get("workflowName", "")), str(_data.get("headSha", ""))
        except ValueError:
            pass
    if "CI" not in _wf:
        raise SystemExit(f"error: run {run} is not a CI run (workflowName={_wf!r}); pick the CI run at the target SHA, not a same-SHA CodeQL run (round-26 F26-OPS-01)")
    if _sha.lower() != str(expected_sha).lower():
        raise SystemExit(f"error: run {run} headSha {_sha} != expected {expected_sha} (round-26 F26-OPS-01)")
    leg_dir = Path(artifacts_dir) / "test-results-net10"
    leg_dir.mkdir(parents=True, exist_ok=True)
    command = ["gh", "run", "download", str(run), "--repo", repo_name,
               "-n", "test-results-net10", "-D", str(leg_dir)]
    subprocess.run(command, check=True, timeout=60)
    return str(run)  # Round-27 F27-OPS-01: the probe-verified run id for the PERF hint


def read_parity_pairs(repo_root):
    """(docs image, golden baseline) pairs parsed from ReadmeScreenshotParityTests."""
    path = Path(repo_root) / "tests" / "Crystal.UI.LogicTests" / "ReadmeScreenshotParityTests.cs"
    if not path.is_file():
        return []
    text = path.read_text(encoding="utf-8-sig")
    return re.findall(r'\("((?:docs|tests)/[^"]+)",\s*"((?:docs|tests)/[^"]+)"\)', text)


def _plan_golden_copies(artifacts_dir, goldens_out, repo_root, substrs=None):
    """Plan the golden copies and validate the parity set without writing a byte (round-28 F28-QA-01 extraction - copy_goldens
    executes this plan, then syncs the README screenshot copies from the refreshed
    baselines, round-23 F23-QA-04).
    Round-26 F26-QA-01: the parity set is preflighted before any byte is written,
    so a failed harvest cannot leave a partially refreshed baseline tree.
    Round-27 F27-QA-06: an empty parity parse refuses fail-closed, the projected
    destination set is preflighted per folder against PinnedCounts before any
    write, and selective mode (substrs) copies only matching pockets while
    reporting differing skipped actuals instead of silently dropping them. """
    pairs = read_parity_pairs(repo_root)
    if not pairs:
        raise ValueError("cannot parse parity pairs from ReadmeScreenshotParityTests.cs - --copy-goldens refused (round-27 F27-QA-06)")
    source_root = Path(artifacts_dir) / "actual-goldens"
    dest_root = Path(goldens_out)
    planned_all = []
    for source in sorted(source_root.rglob("*.png")):
        rel = source.relative_to(source_root)
        # Round-23 harvest fix: CI actuals are named <baseline>.actual.png; copying
        # the name verbatim lands them beside the baselines as gitignored
        # *.actual.png files and refreshes nothing.
        if rel.name.endswith(".actual.png"):
            rel = rel.with_name(rel.name[: -len(".actual.png")] + ".png")
        planned_all.append((source, dest_root / rel))
    planned = []
    skipped = []
    for source, dest in planned_all:
        rel = dest.relative_to(dest_root)
        if substrs and not any(s in rel.as_posix() for s in substrs):
            if dest.is_file() and dest.read_bytes() != source.read_bytes():
                skipped.append(rel)
            continue
        planned.append((source, dest))
    # Round-28 F28-QA-01: a selective harvest matching zero baselines refuses -
    # silently copying nothing behind a success report is never a harvest.
    if substrs and not planned:
        raise ValueError(f"selective golden harvest matched zero baselines for substrings {list(substrs)} - refusing (round-28 F28-QA-01)")
    planned_dests = {dest for _src, dest in planned}
    prefix = "tests/Crystal.UI.Tests/VisualBaselines/"
    missing_parity = []
    for doc_rel, golden_rel in pairs:
        rel = golden_rel[len(prefix):] if golden_rel.startswith(prefix) else golden_rel
        if dest_root / rel not in planned_dests and not substrs:
            # Round-24 F24-QA-03: fail closed - a parity golden the artifact did not
            # refresh must not leave a stale README screenshot behind a success report.
            # Selective mode syncs only the pairs it actually copied.
            missing_parity.append(golden_rel)
    if missing_parity:
        raise ValueError(f"parity goldens not refreshed from actual-goldens: {', '.join(missing_parity)} (round-24 F24-QA-03)")
    return planned, pairs, skipped


def _check_projected_golden_counts(dest_root, planned, repo_root):
    """Projected-count preflight (round-29 F29-ARCH-07 split of _plan_goldens):
    the projected destination set must match PinnedCounts per folder before
    any write; raises ValueError naming every divergent folder."""
    pinned_counts = pinned_golden_counts(repo_root)
    if pinned_counts is not None:
        projected_paths = set()
        if dest_root.is_dir():
            for existing in dest_root.rglob("*.png"):
                if existing.name.endswith(".actual.png"):
                    continue
                projected_paths.add(existing.relative_to(dest_root).as_posix())
        for _src, dest in planned:
            projected_paths.add(dest.relative_to(dest_root).as_posix())
        projected = {}
        for rel_posix in projected_paths:
            folder = rel_posix.rsplit("/", 1)[0] if "/" in rel_posix else ""
            projected[folder] = projected.get(folder, 0) + 1
        problems = []
        for folder, expected in pinned_counts.items():
            got = projected.get(folder, 0)
            if got != expected:
                problems.append(f"'{folder or '.'}': projected={got} pinned={expected}")
        for folder, got in sorted(projected.items()):
            if folder not in pinned_counts:
                problems.append(f"'{folder or '.'}': projected={got} pinned=0 (no PinnedCounts entry)")
        if problems:
            raise ValueError("projected golden counts differ from PinnedCounts before any write: " + "; ".join(problems) + " (round-27 F27-QA-06)")


def _plan_goldens(artifacts_dir, goldens_out, repo_root, substrs=None):
    """Plan a golden harvest fail-closed (round-29 F29-ARCH-07): the copies plan
    (parity + selective partition) first, the projected-count check second -
    no byte is written by either half."""
    planned, pairs, skipped = _plan_golden_copies(artifacts_dir, goldens_out, repo_root, substrs=substrs)
    _check_projected_golden_counts(Path(goldens_out), planned, repo_root)
    return planned, pairs, skipped


def copy_goldens(artifacts_dir, goldens_out, repo_root, substrs=None):
    """Execute a _plan_goldens harvest and sync the README screenshot copies."""
    planned, pairs, skipped = _plan_goldens(artifacts_dir, goldens_out, repo_root, substrs=substrs)
    planned_dests = {dest for _src, dest in planned}
    dest_root = Path(goldens_out)
    prefix = "tests/Crystal.UI.Tests/VisualBaselines/"
    baselines = []
    for source, dest in planned:
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(source.read_bytes())
        baselines.append(dest)
    parity_copied = []
    for doc_rel, golden_rel in pairs:
        rel = golden_rel[len(prefix):] if golden_rel.startswith(prefix) else golden_rel
        source = dest_root / rel
        if source not in planned_dests:
            continue
        dest = Path(repo_root) / doc_rel
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(source.read_bytes())
        parity_copied.append(dest)
    return baselines, parity_copied, skipped

def pinned_golden_counts(repo_root):
    """Per-folder BaselineInventoryTests.PinnedCounts, or None when absent/unparseable."""
    path = Path(repo_root) / "tests" / "Crystal.UI.Tests" / "BaselineInventoryTests.cs"
    if not path.is_file():
        return None
    text = path.read_text(encoding="utf-8-sig")
    m = re.search(r"PinnedCounts\s*=\s*new\(StringComparer\.Ordinal\)\s*\{(.*?)\};", text, re.S)
    if not m:
        return None
    pairs = re.findall(r'\[\s*"([^"]*)"\s*\]\s*=\s*(\d+)', m.group(1))
    return {folder: int(value) for folder, value in pairs} if pairs else None


def pinned_golden_total(repo_root):
    """Sum of BaselineInventoryTests.PinnedCounts, or None when the file/shape is absent."""
    counts = pinned_golden_counts(repo_root)
    return sum(counts.values()) if counts else None


def _parse_args(argv=None):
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
    parser.add_argument("--copy-goldens", action="store_true",
                        help="copy actual-goldens PNGs over the committed VisualBaselines and sync the README screenshot copies")
    parser.add_argument("--goldens-out",
                        help="baselines destination (default: <repo-root>/tests/Crystal.UI.Tests/VisualBaselines)")
    parser.add_argument("--golden-substr", action="append",
                        help="selective goldens mode: copy only actuals whose relative path contains any given substring (repeatable); differing skipped actuals are reported (round-27 F27-QA-06)")
    args = parser.parse_args(argv)
    return args


def _download_verified(args, artifacts, root, out):
    _verified_run = None
    if args.download:
        if not args.run:
            out.write("error: --download needs --run\n")
            return _verified_run, 2
        _expected_sha = None
        try:
            _expected_sha = subprocess.run(["git", "-C", str(root), "rev-parse", "HEAD"],
                                           capture_output=True, text=True, check=True).stdout.strip() or None
        except Exception:
            _expected_sha = None
        if not _expected_sha:
            out.write(f"error: cannot resolve HEAD under {root} - --download refused (round-27 F27-OPS-01)\n")
            return _verified_run, 2
        _verified_run = download_leg(args.run, artifacts, args.repo, _expected_sha)

    return _verified_run, None


def _collect_and_report(args, artifacts, root, out):
    # Round-28 F28-QA-01: BOTH legs are extracted and integrity-checked before any
    # pin write, so a refusal never leaves a rewritten pin behind it.
    try:
        trx = find_trx(artifacts, "net10")
    except ValueError as ex:
        out.write(f"error: {ex}\n")
        return False, 2
    if trx is None:
        out.write(f"error: no TRX under {artifacts / 'test-results-net10'} - download the artifact first\n")
        return False, 2
    try:
        actual = extract_test_names(trx)
    except (ET.ParseError, OSError) as ex:
        out.write(f"error: cannot parse {trx}: {ex}\n")
        return False, 2
    # Round-27 F27-QA-06: duplicate/counters integrity refuses before any pin write;
    # failed results alone do not refuse (golden legs are legitimately red).
    _problems = trx_problems(trx)
    if _problems:
        out.write(f"error: TRX integrity problems in {trx}: {'; '.join(_problems)} - refused before any pin write (round-27 F27-QA-06)\n")
        return False, 2
    try:
        logic_trx = Path(args.logic_trx) if args.logic_trx else find_trx(artifacts, "logic")
    except ValueError as ex:
        out.write(f"error: {ex}\n")
        return False, 2
    if args.write_names and logic_trx is None:
        out.write("error: --write-names needs a LogicTests TRX (--logic-trx or "
                  f"{artifacts / 'test-results-logic'}) - the logic leg would silently stay stale "
                  "(round-23 F23-QA-04)\n")
        return False, 2
    logic_actual = None
    if logic_trx is not None:
        try:
            logic_actual = extract_test_names(logic_trx)
        except (ET.ParseError, OSError) as ex:
            out.write(f"error: cannot parse {logic_trx}: {ex}\n")
            return False, 2
        _lproblems = trx_problems(logic_trx)
        if _lproblems:
            out.write(f"error: TRX integrity problems in {logic_trx}: {'; '.join(_lproblems)} - refused before any pin write (round-27 F27-QA-06)\n")
            return False, 2
    _added, _removed = report_leg("net10", actual, root / ".github" / "test-names" / "test-results-net10.txt",
               root / ".github" / "workflows" / "ci.yml", args.write_names, out)
    diffs = bool(_added or _removed)
    if logic_trx is not None:
        _ladded, _lremoved = report_leg("logic", logic_actual, root / ".github" / "test-names" / "test-results-logic.txt",
                   root / ".github" / "workflows" / "ci.yml", args.write_names, out)
        diffs = diffs or bool(_ladded or _lremoved)
    return diffs, None


def _harvest_snapshot(args, artifacts, root, out):
    snapshot = find_snapshot_actual(artifacts)
    if snapshot is not None:
        out.write(f"snapshot actual: {snapshot}\n")
        if args.copy_snapshot:
            dest = Path(args.snapshot_out) if args.snapshot_out else \
                root / "tests" / "Crystal.UI.Tests" / "PublicApi.snapshot.txt"
            had_bom = copy_snapshot(snapshot, dest)
            out.write(f"  copied to {dest} (BOM kept: {had_bom})\n")



def _harvest_goldens(args, artifacts, root, out):
    if args.copy_goldens:
        if not (artifacts / "actual-goldens").is_dir():
            out.write(f"error: no actual-goldens under {artifacts} - --copy-goldens needs the downloaded net10 artifact\n")
            return 2
        # Round-26 F26-QA-01/F26-OPS-02: an unparseable golden-total pin refuses the
        # harvest before any byte is copied, instead of passing silently.
        if pinned_golden_total(root) is None:
            out.write("error: cannot parse PinnedCounts from BaselineInventoryTests.cs - --copy-goldens refused (round-26 F26-QA-01)\n")
            return 2
        dest_root = Path(args.goldens_out) if args.goldens_out else root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
        try:
            baselines_copied, parity_copied, skipped = copy_goldens(artifacts, dest_root, root, substrs=args.golden_substr)
        except ValueError as exc:
            out.write(f"error: {exc}\n")
            return 2
        for dest in baselines_copied + parity_copied:
            out.write(f"  golden copied to {dest}\n")
        for rel in skipped:
            out.write(f"  golden skipped (selective): {rel.as_posix()}\n")
        on_disk = len([p for p in dest_root.rglob("*.png") if not p.name.endswith(".actual.png")])
        pinned = pinned_golden_total(root)
        out.write(f"goldens: baselines-copied={len(baselines_copied)} parity-copied={len(parity_copied)} skipped={len(skipped)} baselines-on-disk={on_disk} pinned={pinned} (round-25 F25-QA-02)\n")
        if pinned is not None and (on_disk != pinned or (not args.golden_substr and len(baselines_copied) < pinned)):
            out.write(f"error: golden total mismatch (round-25 F25-QA-02): baselines-on-disk={on_disk} baselines-copied={len(baselines_copied)} pinned={pinned} - the baseline tree drifted from BaselineInventoryTests.PinnedCounts\n")
            return 2

    return None


def _goldens_preflight(args, artifacts, root, out):
    """Round-28 F28-QA-01: every golden refusal fires before the first write -
    names, snapshot and goldens land only after the plan validates."""
    if not args.copy_goldens:
        return None
    if not (artifacts / "actual-goldens").is_dir():
        out.write(f"error: no actual-goldens under {artifacts} - --copy-goldens needs the downloaded net10 artifact\n")
        return 2
    if pinned_golden_total(root) is None:
        out.write("error: cannot parse PinnedCounts from BaselineInventoryTests.cs - --copy-goldens refused (round-26 F26-QA-01)\n")
        return 2
    dest_root = Path(args.goldens_out) if args.goldens_out else root / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
    try:
        _plan_goldens(artifacts, dest_root, root, substrs=args.golden_substr)
    except ValueError as exc:
        out.write(f"error: {exc}\n")
        return 2
    return None


def main(argv=None):
    args = _parse_args(argv)
    out = sys.stdout
    artifacts = Path(args.artifacts)
    root = Path(args.repo_root)
    _verified_run, _err = _download_verified(args, artifacts, root, out)
    if _err is not None:
        return _err
    _err = _goldens_preflight(args, artifacts, root, out)
    if _err is not None:
        return _err
    try:
        find_snapshot_actual(artifacts)
    except ValueError as exc:
        out.write(f"error: {exc}\n")
        return 2
    diffs, _err = _collect_and_report(args, artifacts, root, out)
    if _err is not None:
        return _err
    _harvest_snapshot(args, artifacts, root, out)
    _err = _harvest_goldens(args, artifacts, root, out)
    if _err is not None:
        return _err
    # Round-27 F27-OPS-01: hint only for a probe-verified run id, never the raw CLI value.
    if _verified_run:
        out.write(f"PERF re-record (same run): python3 tools/perf_rerecord.py --run {_verified_run} "
                  f"--artifacts {artifacts}\n")
    if diffs and not args.write_names:
        out.write("error: pinned name lists differ from the TRX sets - rerun with --write-names to rewrite them deliberately (round-23 F23-QA-04)\n")
        return 2
    return 0




if __name__ == "__main__":
    sys.exit(main())
