#!/usr/bin/env python3
"""Bump the version of the fork's packages and open the CHANGELOG section for it.

    python3 tools/bump_version.py 1.2.0     # set the version everywhere, date the CHANGELOG section
    python3 tools/bump_version.py --check   # verify the version files agree and [Unreleased] exists

The version lives in:

    src/Crystal.UI/Crystal.UI.csproj                           <Version>
    templates/Crystal.UI.Templates.csproj                      <Version>
    templates/crystal-revit-plugin/CrystalRevitPlugin.csproj   the PackageReference to the library
    samples/CrystalClashRevitDemo/README.md                    the copied PackageReference snippet
    samples/CrystalClashRevitDemo/CrystalClashRevitDemo.csproj every BIMSoftwareDev.Crystal.UI pin (incl. the commented one)
    docs/MIGRATION.md                                          the install example pin
    src/Crystal.UI.Demo announcement strings                 the pinned version copy in SnackbarViewModel, CardView, DialogHostView, DialogHostViewModel (announcement changes require a golden refresh, see docs/RELEASE.md step 3)

CI runs `--check` before the build, so a release cannot ship a library whose version differs from
the template's pin. `--check` also fails when docs/PERF.md cites no recording run/commit or library
sources changed since that commit, when the MIGRATION walkthrough misses a released version, and when `## [Unreleased]` still has notes while the current
version's CHANGELOG section is already dated — those notes belong to a version that was not bumped.
"""
from __future__ import annotations

import datetime
import json
import os
import pathlib
import sys
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import perf_consts
import re
import shutil
import subprocess
import sys
import urllib.error
import urllib.request
from collections import Counter

ROOT = pathlib.Path(__file__).resolve().parent.parent
LIBRARY_CSPROJ = ROOT / "src" / "Crystal.UI" / "Crystal.UI.csproj"
TEMPLATES_CSPROJ = ROOT / "templates" / "Crystal.UI.Templates.csproj"
TEMPLATE_PROJECT_CSPROJ = ROOT / "templates" / "crystal-revit-plugin" / "CrystalRevitPlugin.csproj"
SAMPLE_README = ROOT / "samples" / "CrystalClashRevitDemo" / "README.md"
SAMPLE_CSPROJ = ROOT / "samples" / "CrystalClashRevitDemo" / "CrystalClashRevitDemo.csproj"
MIGRATION = ROOT / "docs" / "MIGRATION.md"
CHANGELOG = ROOT / "CHANGELOG.md"
DEMO_SNACKBAR_VM = ROOT / "src" / "Crystal.UI.Demo" / "ViewModels" / "SnackbarViewModel.cs"
DEMO_CARD_VIEW = ROOT / "src" / "Crystal.UI.Demo" / "Views" / "CardView.xaml"
DEMO_DIALOGHOST_VIEW = ROOT / "src" / "Crystal.UI.Demo" / "Views" / "DialogHostView.xaml"
DEMO_DIALOGHOST_VM = ROOT / "src" / "Crystal.UI.Demo" / "ViewModels" / "DialogHostViewModel.cs"

VERSION_RE = re.compile(r"<Version>([^<]+)</Version>")
PIN_RE = re.compile(r'Include="(?:BIMSoftwareDev\.)?Crystal\.UI" Version="([^"]+)"')
MIGRATION_FORK_PIN_RE = re.compile(r'Include="BIMSoftwareDev\.Crystal\.UI" Version="([^"]+)"')
MIGRATION_UPSTREAM_PIN_RE = re.compile(r'Include="Crystal\.UI" Version="([^"]+)"')
VERSION_ARG_RE = re.compile(r"^\d+\.\d+\.\d+$")
# Demo announcement copy pins (round-9 F9-UXW-04): the demo announces the current library
# version in four places; --check fails when they drift from the csproj pins again.
DEMO_UPDATE_RE = re.compile(r"to version (\d+\.\d+\.\d+)")
DEMO_CARD_RE = re.compile(r"Crystal\.UI (\d+\.\d+\.\d+)")
DEMO_DIALOG_RE = re.compile(r"component library (\d+\.\d+\.\d+)")
DEMO_RELEASE_RE = re.compile(r"Release publishing v(\d+\.\d+\.\d+)")

# Card golden refresh gate (round-26 F26-UXW-01): when an announcement string
# changes vs the previous tag, the card baselines in all three theme sets and
# docs/3.png must change in the same train, or the README screenshot keeps
# showing the previous version text (the runbook sentence alone regressed).
CARD_GOLDEN_PATHS = (
    "tests/Crystal.UI.Tests/VisualBaselines/views/card.png",
    "tests/Crystal.UI.Tests/VisualBaselines/views-dark/card.png",
    "tests/Crystal.UI.Tests/VisualBaselines/views-highcontrast/card.png",
    "docs/3.png",
)
ANNOUNCEMENT_FILES = (
    ("src/Crystal.UI.Demo/Views/CardView.xaml", DEMO_CARD_RE),
    ("src/Crystal.UI.Demo/ViewModels/SnackbarViewModel.cs", DEMO_UPDATE_RE),
    ("src/Crystal.UI.Demo/Views/DialogHostView.xaml", DEMO_DIALOG_RE),
    ("src/Crystal.UI.Demo/ViewModels/DialogHostViewModel.cs", DEMO_RELEASE_RE),
)


def _single_matching_line(text, marker):
    """Exactly-one matching table row (round-18 F18-PERF-03): the fail-closed form of the
    PERF budget-cell lookups - zero or duplicate rows yield "" so the caller's drift
    check fails instead of silently taking the first match."""
    rows = [line for line in text.splitlines()
            if line.strip().startswith("|") and marker in line]
    return rows[0] if len(rows) == 1 else ""


def _coverage_floor_margin_error(floors, recorded):
    """Floors within five points under the recording (round-18 F18-PERF-02): the agreement
    check proves ci.yml floors and the PERF quote match, which a synced lowering passes
    by design, so the recorded-to-floor margin itself is asserted here."""
    # Round-28 F28-QA-08: the single-leg shape is asserted, never silently truncated by zip.
    if len(floors) != 1 or len(recorded) != 1:
        return (f"coverage floor margin check expects exactly one (net10) leg, got floors={list(floors)} recorded={list(recorded)} (round-28 F28-QA-08)")
    for leg, floor, rec in zip(("net10",), floors, recorded):
        if floor < rec - 5.0:
            return (f"{leg} floor {floor:.1f} % sits more than 5 points under the recorded "
                    f"{rec:.1f} % - ratchet the floor toward the recording instead of letting it drift")
    return None


def _flaky_expiry_problems(allowlist_text, head_version, changelog_section=None, prev_allowlist_text=None):
    """Flaky zero-hit exemptions expire (round-22 F22-QA-01): every flaky row in
    .github/coverage-allowlist.txt carries an until-version
    (flaky<TAB><until-version><TAB><class>); HEAD reaching that version without a
    deliberate renewal (or removal of the row) fails the check, so a recovered or
    permanently-zero class cannot keep a silent exemption forever. Round-25
    F25-PM-01: at a MINOR/MAJOR train, rows renewed to the next MINOR need an
    observing-run-id citation in that train's CHANGELOG section."""
    try:
        head = tuple(int(part) for part in head_version.split("."))
    except ValueError:
        return [f"head version {head_version!r} is not parseable for the flaky-expiry check"]
    problems = []
    for line in allowlist_text.splitlines():
        if not line.startswith("flaky\t"):
            continue
        parts = line.split("\t")
        if len(parts) != 3 or not re.fullmatch(r"\d+\.\d+\.\d+", parts[1] or ""):
            problems.append(
                f"coverage-allowlist flaky row must be flaky<TAB><until-version><TAB><class> "
                f"(round-22 F22-QA-01): {line!r}")
            continue
        until = tuple(int(part) for part in parts[1].split("."))
        if head >= until:
            problems.append(
                f"coverage-allowlist flaky exemption for {parts[2]} expired at {parts[1]} "
                f"(HEAD {head_version}): renew the until-version deliberately or remove the row "
                f"(round-22 F22-QA-01)")
    if changelog_section is not None:
        # Round-25 F25-PM-01, widened round-26 F26-PM-01, per-group round-27
        # F27-PM-07 (incl. F27-CON-06/F27-QA-03): a citation is due at a .0 train
        # for every future cohort AND on any train kind whose allowlist renews an
        # until-version vs the previous tag - one citing line per (until, group),
        # where a group is the class prefix before the first dot; the line must
        # carry the until string, a run id, renewal wording (flaky/renew) and the
        # group name or its exact row count.
        _rows = []
        _groups = {}
        for _line in allowlist_text.splitlines():
            if not _line.startswith("flaky\t"):
                continue
            _parts = _line.split("\t")
            if len(_parts) != 3 or not re.fullmatch(r"\d+\.\d+\.\d+", _parts[1] or ""):
                continue
            _rows.append((_parts[1], _parts[2]))
            if tuple(int(_part) for _part in _parts[1].split(".")) > head:
                _group = _parts[2].split(".")[0]
                _groups[(_parts[1], _group)] = _groups.get((_parts[1], _group), 0) + 1
        _until_changed = False
        if prev_allowlist_text is not None:
            _prev_map = {}
            for _line in prev_allowlist_text.splitlines():
                if _line.startswith("flaky\t"):
                    _pp = _line.split("\t")
                    if len(_pp) == 3:
                        _prev_map[_pp[2]] = _pp[1]
            # Round-28 F28-CON-06: a row absent from the previous allowlist is a new
            # exemption, not an unchanged one - it carries the citation duty too.
            _until_changed = any(_cls not in _prev_map or _prev_map[_cls] != _until for _until, _cls in _rows)
        else:
            # Round-28 F28-CON-06: without the previous allowlist the gate cannot prove
            # no renewal happened, so it fails closed and demands the citation.
            _until_changed = bool(_rows)
        def _line_cites(_l):
            if _until_str not in _l:
                return False
            if not re.search(r"\brun\s+`?\d{9,}`?", _l):
                return False
            if not re.search(r"flaky|renew", _l, re.I):
                return False
            # Round-28 F28-QA-03/F28-PM-03: the group token matches on a non-alphanumeric
            # boundary, so a CrystalRevitPlugin line never cites the Crystal group.
            if re.search(rf"(?<![A-Za-z0-9_]){re.escape(_group)}(?![A-Za-z0-9_])", _l):
                return True
            if _count == 1:
                return False
            # Round-28 F28-CON-06: digits inside the until-version itself never count.
            return bool(re.search(rf"\b{_count}\b", _l.replace(_until_str, " ")))
        if (len(head) == 3 and head[2] == 0) or _until_changed:
            for (_until_str, _group), _count in sorted(_groups.items()):
                _cited = any(_line_cites(_l) for _l in changelog_section.splitlines())
                if not _cited:
                    problems.append(
                        f"coverage-allowlist flaky rows renewed to {_until_str} ({_group} group, {_count} rows) at the {head_version} train "
                        f"carry no per-group observing run id citation in the CHANGELOG section (round-25 F25-PM-01, round-26 F26-PM-01, round-27 F27-PM-07): "
                        f"record one 'flaky renewed ... run <id>' line per group naming the group or its row count, or remove the rows")
    return problems




def _living_doc_rels():
    """Living documentation set (round-26 F26-DOCS-05, completed round-27
    F27-ARCH-06/F27-I18N-02): the English top-level docs/*.md by glob (audit
    journals excluded), plus the pinned English root docs and template READMEs
    below. Localized README satellites are excluded: the spelling and licence
    gates are English-only. The tail is membership-pinned by test, and a missing
    rel fails the living-doc gate instead of unenrolling silently."""
    docs = sorted(p.name for p in (ROOT / "docs").glob("*.md") if not p.name.startswith("AUDIT-"))
    return [f"docs/{name}" for name in docs] + ["README.md", "README-nuget-eng.md", "CONTRIBUTING.md", "SECURITY.md", "NOTICE.md", "CODE_OF_CONDUCT.md", ".github/SUPPORT.md", ".github/pull_request_template.md", "templates/README.md", "templates/crystal-revit-plugin/README.md", "samples/CrystalClashRevitDemo/README.md"]


def _support_window_problems(today) -> list:
    """Final-1.x support-window expiry (round-25 F25-PM-04): after 2027-03-29 the
    living docs must stop promising final-1.x security fixes; a stale promise is
    a problem to update deliberately, never a silent carry-over."""
    if today <= datetime.date(2027, 3, 29):
        return []
    problems = []
    for _rel in _living_doc_rels():
        if _rel == "docs/MIGRATION.md":
            continue  # targeted bullet check below (historical bullets stay exempt)
        _path = ROOT / _rel
        if _path.exists() and "2027-03-29" in _path.read_text(encoding="utf-8-sig"):
            problems.append(
                f"{_rel} still promises final-1.x security fixes until 2027-03-29 after the "
                f"support window expired (round-25 F25-PM-04): update the support dates deliberately")
    # Round-26 F26-DOCS-04: the MIGRATION support-end bullet is a current-tense
    # promise too, but a whole-file scan would flag the historical per-version
    # bullets, so only that bullet's line is checked.
    _mig = ROOT / "docs" / "MIGRATION.md"
    if _mig.exists():
        for _line in _mig.read_text(encoding="utf-8-sig").splitlines():
            if "Support end date for 1.x" in _line and "2027-03-29" in _line:
                problems.append(
                    "docs/MIGRATION.md support-end bullet still promises final-1.x security fixes until 2027-03-29 after the "
                    "support window expired (round-26 F26-DOCS-04): update the support dates deliberately")
                break
    return problems


def read(path: pathlib.Path, pattern: re.Pattern[str]) -> str:
    match = pattern.search(path.read_text(encoding="utf-8-sig"))
    if not match:
        raise SystemExit(f"{path.relative_to(ROOT)} has no match for {pattern.pattern}")
    return match.group(1)


def read_all(path: pathlib.Path, pattern: re.Pattern[str]) -> str:
    """The single distinct version pinned anywhere in a file (a comment pin counts too)."""
    values = pattern.findall(path.read_text(encoding="utf-8-sig"))
    if not values or len(set(values)) != 1:
        raise SystemExit(f"{path.relative_to(ROOT)}: expected one distinct pinned version, found {sorted(set(values))}")
    return values[0]


def versions() -> dict[str, str]:
    return {
        LIBRARY_CSPROJ.relative_to(ROOT).as_posix(): read(LIBRARY_CSPROJ, VERSION_RE),
        TEMPLATES_CSPROJ.relative_to(ROOT).as_posix(): read(TEMPLATES_CSPROJ, VERSION_RE),
        TEMPLATE_PROJECT_CSPROJ.relative_to(ROOT).as_posix(): read(TEMPLATE_PROJECT_CSPROJ, PIN_RE),
        SAMPLE_README.relative_to(ROOT).as_posix(): read_all(SAMPLE_README, PIN_RE),
        SAMPLE_CSPROJ.relative_to(ROOT).as_posix(): read_all(SAMPLE_CSPROJ, PIN_RE),
        MIGRATION.relative_to(ROOT).as_posix(): read(MIGRATION, MIGRATION_FORK_PIN_RE),
        DEMO_SNACKBAR_VM.relative_to(ROOT).as_posix(): read_all(DEMO_SNACKBAR_VM, DEMO_UPDATE_RE),
        DEMO_CARD_VIEW.relative_to(ROOT).as_posix(): read_all(DEMO_CARD_VIEW, DEMO_CARD_RE),
        DEMO_DIALOGHOST_VIEW.relative_to(ROOT).as_posix(): read_all(DEMO_DIALOGHOST_VIEW, DEMO_DIALOG_RE),
        DEMO_DIALOGHOST_VM.relative_to(ROOT).as_posix(): read_all(DEMO_DIALOGHOST_VM, DEMO_RELEASE_RE),
    }


def write_all(path: pathlib.Path, pattern: re.Pattern[str], version: str) -> None:
    raw = path.read_bytes()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = (raw[3:] if bom else raw).decode("utf-8")
    updated, count = pattern.subn(lambda m: m.group(0).replace(m.group(1), version), text)
    if count < 1:
        raise SystemExit(f"{path.relative_to(ROOT)}: no version pin to replace")
    path.write_bytes((b"\xef\xbb\xbf" if bom else b"") + updated.encode("utf-8"))


def write(path: pathlib.Path, pattern: re.Pattern[str], version: str) -> None:
    raw = path.read_bytes()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = (raw[3:] if bom else raw).decode("utf-8")
    updated, count = pattern.subn(lambda m: m.group(0).replace(m.group(1), version), text, count=1)
    if count != 1:
        raise SystemExit(f"{path.relative_to(ROOT)}: the version to replace was not found")
    path.write_bytes((b"\xef\xbb\xbf" if bom else b"") + updated.encode("utf-8"))


def section(changelog: str, header: str) -> str:
    """The body of the section that starts with the given header line, up to the next '## ['."""
    start = changelog.find(header)
    if start < 0:
        return ""
    body = changelog.find("\n", start) + 1
    end = changelog.find("\n## [", body)
    return changelog[body: end if end >= 0 else len(changelog)]


_SEGMENT_PREFIXES = (("[obsolete: ", "obsolete"), ("[dp: ", "dp"), ("[attr: ", "attr"), ("[gpa: ", "gpa"))


def _snapshot_segments(line: str):
    """[(start, end, kind, inner)] for the [obsolete:]/[dp:]/[attr:]/[gpa:] segments.

    Round-21 F21-CON-06: the scan is quote-aware. A ']' inside a double-quoted
    fragment (a DP string default, a quoted obsolete message) no longer ends
    the segment early and leaves phantom residue behind; the previous regex
    stopped at the first ']' unconditionally. Escapes inside quotes are
    honoured so an escaped quote cannot toggle the state. An unterminated
    segment runs to the end of the line.
    """
    segments = []
    pos = 0
    while pos < len(line):
        best = None
        for prefix, kind in _SEGMENT_PREFIXES:
            found = line.find(prefix, pos)
            if found != -1 and (best is None or found < best[0]):
                best = (found, kind, len(prefix))
        if best is None:
            break
        start, kind, prefix_len = best
        inner_start = start + prefix_len
        in_quote = False
        i = inner_start
        while i < len(line):
            ch = line[i]
            if in_quote and ch == "\\":
                i += 2
                continue
            if ch == '"':
                in_quote = not in_quote
            elif ch == "]" and not in_quote:
                break
            i += 1
        end = i + 1 if i < len(line) else len(line)
        segments.append((start, end, kind, line[inner_start:i]))
        pos = end
    return segments


def _segment_payload(line: str) -> str:
    """The [dp: ...]/[attr: ...]/[gpa: ...] segment text of a snapshot line ('' when absent).

    Round-20 F20-CON-01: a retarget (both sides carry a segment, contents
    differ) reaches the classifier as a reported addition. Round-21
    F21-CON-02: mere appearance/disappearance of a segment is level-visible
    too (also a reported addition, xor-aware in classify_snapshot_diff).
    Round-22 generator harvest: the [gpa:] segment (raw
    GenericParameterAttributes bitmask, F21-CON-09) joins the family.
    """
    return " ".join(line[s:e] for s, e, kind, _inner in _snapshot_segments(line) if kind in ("dp", "attr", "gpa"))


def _obsolete_payload(line: str) -> str:
    """Inner text of the first [obsolete: ...] segment ('' when absent)."""
    for _s, _e, kind, inner in _snapshot_segments(line):
        if kind == "obsolete":
            return inner
    return ""


def _obsolete_is_error(payload: str) -> bool:
    """True when an obsolete payload carries the ', error' rendering suffix."""
    return payload.endswith(", error")


def _obsolete_message(payload: str) -> str:
    """Message part of an obsolete payload, without the ', error' suffix."""
    return payload[:-7] if _obsolete_is_error(payload) else payload


def _strip_obsolete(line: str) -> str:
    """Snapshot line without its [obsolete: ...], [dp: ...], [attr: ...] and [gpa: ...] segments,
    whitespace-normalized.

    The segments sit mid-line (after the modifiers), so removing them must also
    collapse the gap they leave, or a pure deprecation/metadata transition reads as a
    removal plus an addition (round-15 F15-PM-02; the [dp:]/[attr:] segments are
    round-19 F19-QA-01, the [gpa:] segment joins them in the round-22 generator
    harvest - the snapshot test compares them verbatim, this strip only
    governs break-labelling). Segment boundaries come from the quote-aware
    _snapshot_segments scan (round-21 F21-CON-06).
    """
    segments = _snapshot_segments(line)
    if not segments:
        return " ".join(line.split())
    parts = []
    prev = 0
    for start, end, _kind, _inner in segments:
        parts.append(line[prev:start])
        prev = end
    parts.append(line[prev:])
    return " ".join("".join(parts).split())


def _parse_snapshot(text: str):
    """(headers, members) per owning type lhs: 'type X :: R' -> headers[X]=R."""
    headers = {}
    members = {}
    current = None
    for line in text.splitlines():
        if line.startswith("type ") and " :: " in line:
            lhs, rhs = line.split(" :: ", 1)
            current = lhs.strip()
            if current.startswith("type "):
                current = current[5:].strip()
            # Type identity ignores the mid-line segments ([obsolete:]/[attr:] sit in the
            # LHS), or a pure deprecation/annotation transition reads as remove+add type.
            current = _strip_obsolete(current)
            headers[current] = rhs
            members.setdefault(current, [])
        elif current is not None and line.strip():
            members[current].append(line)
    return headers, members


def _member_name(stripped_line: str, owner_lhs: str) -> str:
    line = stripped_line.strip()
    if line.startswith("ctor"):
        return owner_lhs.rsplit(".", 1)[-1]
    if "{" in line and (" prop " in line or line.startswith("prop ")):
        words = line.split("{", 1)[0].split()
        token = words[-1]
        if "[" in token:
            # Indexer name carries its index parameters (round-21 F21-CON-06).
            bare = token.split("[", 1)[0]
            if bare:
                return bare
            token = words[-2] if len(words) > 1 else token
        elif token.endswith("]") and len(words) > 1 and "[" in words[-2]:
            return words[-2].split("[", 1)[0]
        return token
    if "(" in line:
        token = line.split("(", 1)[0].split()[-1]
        return token.split("[", 1)[0] or token
    if "=" in line:
        token = line.split("=", 1)[0].split()[-1]
        return token.split("[", 1)[0] or token
    token = line.split()[-1]
    return token.split("[", 1)[0] or token


_HEADER_TOKEN_RE = re.compile(r"[A-Za-z_][A-Za-z0-9_.]*(?:\+[A-Za-z_][A-Za-z0-9_.]*)*|[\[\]<>,?*&+\-]")


def _header_token_counter(text: str) -> Counter:
    """Word tokens (nested '+' names stay whole) plus punctuation tokens.

    Round-21 F21-CON-04: '[]', '<>', '?', '*', '&' and variance '+'/'-' now
    count, so an array-rank or variance change in a base/implements/where
    segment is classifier-visible instead of tokenizing away. Commas count
    only inside '<...>' or '[...]' (generic arguments, multi-dim rank);
    top-level commas are list separators already judged by their word tokens.
    """
    tokens = Counter()
    angle = 0
    bracket = 0
    for match in _HEADER_TOKEN_RE.finditer(_strip_obsolete(text)):
        token = match.group(0)
        if token == "," and angle == 0 and bracket == 0:
            continue
        tokens[token] += 1
        if token == "<":
            angle += 1
        elif token == ">":
            angle = max(0, angle - 1)
        elif token == "[":
            bracket += 1
        elif token == "]":
            bracket = max(0, bracket - 1)
    return tokens


def _header_tokens(rhs: str) -> Counter:
    return _header_token_counter(rhs)


def _header_segments(rhs: str):
    """(kind, tokens) per ' | '-separated header segment (F16-PM-06).

    Kind is the segment's first word when it is base/implements/where, else
    'kind' (the type-kind segment: class/interface/enum and modifiers). A
    dotted token gained inside the implements segment is a pure interface
    addition; the same gain in any other segment (a tightened generic
    constraint, a changed base list) is breaking.
    """
    segments = []
    for part in rhs.split(" | "):
        tokens = _header_token_counter(part)
        words = part.strip().split()
        kind = words[0] if words and words[0] in ("base", "implements", "where") else "kind"
        segments.append((kind, tokens))
    return segments


def _segment_tokens(rhs: str, kind: str) -> Counter:
    total = Counter()
    for segment_kind, tokens in _header_segments(rhs):
        if segment_kind == kind:
            total += tokens
    return total


def _type_obsolete_payloads(text: str) -> dict:
    """Stripped type lhs -> obsolete payload ('' when the type carries none).

    Real types render the segment in the LHS (before ' :: '); the classifier
    historically also accepted it in the kind segment of the RHS (unit
    fixtures), so both sides of the split are scanned (round-21 F21-CON-01).
    """
    payloads = {}
    for line in text.splitlines():
        if line.startswith("type ") and " :: " in line:
            lhs_raw, rhs = line.split(" :: ", 1)
            lhs = lhs_raw.strip()
            if lhs.startswith("type "):
                lhs = lhs[5:].strip()
            key = _strip_obsolete(lhs)
            payloads.setdefault(key, _obsolete_payload(lhs_raw) or _obsolete_payload(rhs))
    return payloads


def _obsolete_transition(name: str, old_payload: str, new_payload: str):
    """One obsolete payload change (round-21 F21-CON-01; extracted round-27
    F27-ARCH-03): returns (error-flip reason or None, counts as a deprecated
    transition). Flipping the error flag on is breaking; a message reword or
    an error downgrade counts as a deprecated transition."""
    old_err = _obsolete_is_error(old_payload)
    new_err = _obsolete_is_error(new_payload)
    reason = None
    if new_err and not old_err:
        reason = f"obsolete error flip on {name}: [Obsolete(error: true)] turns consumer warnings into compile errors (round-21 F21-CON-01)"
    counts = _obsolete_message(old_payload) != _obsolete_message(new_payload) or (old_err and not new_err)
    return reason, counts



def _segment_changes(old_map, new_map):
    """Yield (key, label) for [dp:]/[attr:] segment appearances, disappearances
    and retargets between two stripped-line -> payload maps (round-27
    F27-ARCH-03: the one shared loop for member and type segment payloads)."""
    for key, new_payload in new_map.items():
        old_payload = old_map.get(key)
        if old_payload is None or old_payload == new_payload:
            continue
        label = "retargeted" if old_payload and new_payload else ("appeared" if new_payload else "disappeared")
        yield key, label



def _obsolete_transitions(old_h, new_h, old_m, new_m, old_text, new_text):
    """Type/member [Obsolete] transitions (round-27 F27-ARCH-03 extraction):
    returns (deprecated count, deprecated names, error-flip reasons) in the
    original scan order."""
    deprecated = 0
    deprecated_names = []
    reasons = []
    _old_type_obs = _type_obsolete_payloads(old_text)
    _new_type_obs = _type_obsolete_payloads(new_text)
    for lhs in old_h:
        if lhs not in new_h:
            continue
        _old_pay = _old_type_obs.get(lhs, "")
        _new_pay = _new_type_obs.get(lhs, "")
        if not _old_pay and _new_pay:
            deprecated += 1
            deprecated_names.append(lhs)
            # Round-28 F28-CON-01: a de novo error-obsolete is the same breaking flip
            # as the already-obsolete path below, never a plain deprecated transition.
            _reason, _counts = _obsolete_transition(lhs, "", _new_pay)
            if _reason:
                reasons.append(_reason)
        elif _old_pay and _new_pay and _old_pay != _new_pay:
            _reason, _counts = _obsolete_transition(lhs, _old_pay, _new_pay)
            if _reason:
                reasons.append(_reason)
            if _counts:
                deprecated += 1
                deprecated_names.append(lhs)
        # Obsolete removal (payload gone) stays silent in the classifier: the
        # 2.0-removals inventory-lift gate owns naming an un-obsoleted member.
        _old_by_key = {}
        for _l in old_m[lhs]:
            _old_by_key.setdefault(_strip_obsolete(_l), []).append(_obsolete_payload(_l))
        _new_by_key = {}
        for _l in new_m[lhs]:
            _new_by_key.setdefault(_strip_obsolete(_l), []).append(_obsolete_payload(_l))
        for _key, _new_payloads in _new_by_key.items():
            _old_payloads = _old_by_key.get(_key)
            if _old_payloads is None:
                continue
            _old_live = sorted(q for q in _old_payloads if q)
            _new_live = sorted(q for q in _new_payloads if q)
            if not _old_live and _new_live:
                deprecated += len(_new_live)
                deprecated_names.extend([_member_name(_key, lhs)] * len(_new_live))
                # Round-28 F28-CON-01: de novo error-obsolete members flip to errors.
                for _n in _new_live:
                    _reason, _counts = _obsolete_transition(_member_name(_key, lhs), "", _n)
                    if _reason:
                        reasons.append(_reason)
            elif _old_live and _new_live and _old_live != _new_live:
                for _o, _n in zip(_old_live, _new_live):
                    if _o != _n:
                        _reason, _counts = _obsolete_transition(_member_name(_key, lhs), _o, _n)
                        if _reason:
                            reasons.append(_reason)
                        if _counts:
                            deprecated += 1
                            deprecated_names.append(_member_name(_key, lhs))
                if len(_new_live) > len(_old_live):
                    deprecated += len(_new_live) - len(_old_live)
                    deprecated_names.extend([_member_name(_key, lhs)] * (len(_new_live) - len(_old_live)))

    return deprecated, deprecated_names, reasons


def _member_removals(old_m, new_m):
    """Type/member removals (round-27 F27-ARCH-03 extraction): returns
    (reasons, removed_names, removed_lines); the removed-members count
    insertion stays in the caller, which owns the combined reasons order."""
    reasons = []
    removed_names = []
    removed_lines = []

    def _collect(lhs, lines):
        for line in lines:
            stripped = _strip_obsolete(line)
            removed_lines.append(stripped)
            removed_names.append(_member_name(stripped, lhs))

    for lhs, lines in old_m.items():
        if lhs not in new_m:
            reasons.append(f"type removed: {lhs}")
            removed_names.append(lhs)
            removed_names.append(lhs.rsplit(".", 1)[-1])
            _collect(lhs, lines)
        else:
            gone = (Counter(_strip_obsolete(l) for l in lines)
                    - Counter(_strip_obsolete(l) for l in new_m[lhs])).elements()
            _collect(lhs, list(gone))
    return reasons, removed_names, removed_lines


def _member_additions(old_h, new_h, old_m, new_m):
    """New types, segment appearances and added members (round-27
    F27-ARCH-03 extraction): returns (additions, reasons)."""
    additions = []
    reasons = []

    for lhs in new_m:
        if lhs not in old_m:
            additions.append(lhs)
            continue
        added = (Counter(_strip_obsolete(l) for l in new_m[lhs])
                 - Counter(_strip_obsolete(l) for l in old_m[lhs])).elements()
        _old_seg, _new_seg = {}, {}
        for _line in old_m[lhs]:
            _old_seg.setdefault(_strip_obsolete(_line), _segment_payload(_line))
        for _line in new_m[lhs]:
            _new_seg.setdefault(_strip_obsolete(_line), _segment_payload(_line))
        for _stripped, _seg_label in _segment_changes(_old_seg, _new_seg):
            additions.append(_member_name(_stripped, lhs) + f" [dp/attr/gpa segment {_seg_label}]")
        if not added:
            continue
        tokens = _header_tokens(new_h[lhs])
        is_interface = tokens.get("interface", 0) > 0
        is_abstract = tokens.get("abstract", 0) > 0
        for line in added:
            additions.append(_member_name(line, lhs))
            if is_interface:
                reasons.append(f"member added to interface {lhs}: {line}")
            elif is_abstract and re.search(r"\babstract\b", line):
                reasons.append(f"abstract member added to abstract type {lhs}: {line}")

    return additions, reasons


def _lhs_segment_payloads(text: str) -> dict:
    """Stripped type lhs -> [dp:]/[attr:]/[gpa:] segment payload of the raw lhs
    (round-27 F27-ARCH-03 extraction of the former nested scan): the parsed
    header keys strip every segment, so the payload survives only on the raw
    lhs text."""
    _map = {}
    for _line in text.splitlines():
        if _line.startswith("type ") and " :: " in _line:
            _lhs = _line.split(" :: ", 1)[0].strip()
            if _lhs.startswith("type "):
                _lhs = _lhs[5:].strip()
            _map.setdefault(_strip_obsolete(_lhs), _segment_payload(_lhs))
    return _map


def _header_diff(old_h, new_h, old_text, new_text):
    """Type segment appearances + header token diffs (round-27 F27-ARCH-03
    extraction): returns (reasons, sealed, additions) through the shared
    _segment_changes loop."""
    reasons = []
    sealed = []
    additions = []
    _old_lhs_seg = _lhs_segment_payloads(old_text)
    _new_lhs_seg = _lhs_segment_payloads(new_text)
    for _lhs, _seg_label in _segment_changes(_old_lhs_seg, _new_lhs_seg):
        additions.append(f"{_lhs} [dp/attr/gpa segment {_seg_label}]")

    sealed = []
    for lhs in old_h:
        if lhs not in new_h:
            continue
        old_tok, new_tok = _header_tokens(old_h[lhs]), _header_tokens(new_h[lhs])
        gone = old_tok - new_tok
        gained = new_tok - old_tok
        if "sealed" in gained:
            sealed.append(lhs)
        if gone:
            reasons.append(f"header tokens removed for {lhs}: {', '.join(sorted(gone.elements()))}")
        bad_gain = set()
        _owner_is_interface = new_tok.get("interface", 0) > 0
        for segment_kind in ("kind", "base", "implements", "where"):
            segment_gained = (_segment_tokens(new_h[lhs], segment_kind)
                              - _segment_tokens(old_h[lhs], segment_kind))
            for token in segment_gained.elements():
                if token == segment_kind:
                    # Segment labels are structural: a whole segment appearing or
                    # disappearing is judged by its dotted tokens, not its label
                    # (round-19: core-interface lineage adds whole implements segments).
                    continue
                if token in ("<", ">") and segment_kind == "implements":
                    # Angle brackets wrapping an implements type name are judged
                    # by the name tokens inside them (round-21 F21-CON-04);
                    # array/nullable/variance punctuation still counts as a gain.
                    continue
                if "." in token and segment_kind == "implements":
                    if _owner_is_interface:
                        reasons.append(f"interface {lhs} inherits {token}: member-added equivalent for existing implementers (round-20 F20-CON-02)")
                    else:
                        additions.append(token)
                else:
                    bad_gain.add(token)
        if bad_gain:
            reasons.append(f"header tokens added for {lhs} (not a pure interface addition): {', '.join(sorted(bad_gain))}")

    return reasons, sealed, additions

def classify_snapshot_diff(old_text: str, new_text: str) -> dict:
    """Classify a public-API snapshot diff (round-15 F15-PM-01/F15-PM-02).

    Breaking: a member/type removal, any header token removal, a header token
    addition that is not a qualified (dotted) type name (sealing, abstract-izing,
    kind or constraint changes), a member added to an interface, or an abstract
    member added to an abstract type. Pure [Obsolete] transitions (added, removed
    or reworded with membership unchanged) are not breaking; they are counted in
    deprecated_transitions so the caller can require a Deprecated entry.
    Pure interface additions (dotted tokens landing in the implements segment) stay
    legal; dotted gains in the base/where/kind segments are breaking (F16-PM-06).
    Additions and newly deprecated names are reported for the level-vs-diff and
    Deprecated-entry gates (F16-PM-04/F16-PM-05).
    Round-21 F21-CON-01/02/04: obsolete payloads compare per member/type (an
    error-flag flip to true is breaking; a message reword or an error
    downgrade counts as a deprecated transition), [dp:]/[attr:] segment
    appearance, disappearance and retargeting are all reported additions, and
    header punctuation (array rank, variance, nested '+' names) participates
    in the token comparison. Conservative false positives stay deliberate
    (F21-CON-08): unsealing, visibility widening and generic-parameter
    renames classify as breaking; see docs/SEMVER.md.
    """
    old_h, old_m = _parse_snapshot(old_text)
    new_h, new_m = _parse_snapshot(new_text)
    deprecated, deprecated_names, reasons = _obsolete_transitions(old_h, new_h, old_m, new_m, old_text, new_text)
    _removal_reasons, removed_names, removed_lines = _member_removals(old_m, new_m)
    reasons.extend(_removal_reasons)
    if removed_lines and not any(r.startswith("type removed") for r in reasons):
        reasons.insert(0, f"removed members: {len(removed_lines)}")
    additions, _addition_reasons = _member_additions(old_h, new_h, old_m, new_m)
    reasons.extend(_addition_reasons)
    _header_reasons, sealed, _header_additions = _header_diff(old_h, new_h, old_text, new_text)
    reasons.extend(_header_reasons)
    additions.extend(_header_additions)

    return {
        "breaking": bool(reasons),
        "reasons": reasons,
        "sealed": sealed,
        "removed_names": removed_names,
        "removed_lines": removed_lines,
        "deprecated_transitions": deprecated,
        "additions": additions,
        "deprecated_names": deprecated_names,
    }


def _step_kind(prev: tuple[int, int, int], cur: tuple[int, int, int]):
    """Bump level from prev to cur, or None when cur is not a single step (F16-PM-01)."""
    if cur == (prev[0], prev[1], prev[2] + 1):
        return "patch"
    if cur == (prev[0], prev[1] + 1, 0):
        return "minor"
    if cur == (prev[0] + 1, 0, 0):
        return "major"
    return None


def _allowed_steps(prev: tuple[int, int, int]) -> set[tuple[int, int, int]]:
    return {(prev[0], prev[1], prev[2] + 1), (prev[0], prev[1] + 1, 0), (prev[0] + 1, 0, 0)}


def _stamp_trains_between(cur: tuple[int, int, int], floor: tuple[int, int] = (1, 19), known=None) -> list[tuple[int, int]]:
    """Every (major, minor) train from the floor train to cur's train inclusive (F16-PM-01).

    A skipped train has no tag, so deriving required stamp trains from tags alone
    never asks for its stamp; enumerating the range does. Crossing into a higher
    major stops the closed major at its highest tagged train (known), so a 2.0.0
    train never demands stamps for never-shipped 1.x minors.
    """
    if (cur[0], cur[1]) < floor:
        return []
    caps = {}
    if known:
        for _m in known:
            caps[_m[0]] = max(caps.get(_m[0], -1), _m[1])
    trains = []
    major, minor = floor
    while True:
        trains.append((major, minor))
        if (major, minor) == (cur[0], cur[1]):
            return trains
        minor += 1
        if minor > caps.get(major, 99) and major < cur[0]:
            major += 1
            minor = 0
        if len(trains) > 10000:
            return trains


def _current_expiry_ok(expiry: str, today) -> bool:
    """A current-train expiry must still be in the future (F16-PM-03).

    A MINOR-form expiry (until <next train>) is future by construction once the
    next-train equality holds; a date-form expiry must be today or later.
    """
    if re.fullmatch(r"\d+\.\d+\.0", expiry):
        return True
    try:
        return datetime.date.fromisoformat(expiry) >= today
    except ValueError:
        return False


def _published_run_id(rest: str):
    """The publish run id cited by a published stamp, or None (F16-PM-02)."""
    found = re.search(r"\brun (\d{5,})\b", rest)
    return int(found.group(1)) if found else None


def _published_evidence_ok(run_data, expected_sha: str, nuget_status) -> bool:
    """Pure predicate for published-stamp evidence (F16-PM-02, extended round-20
    F20-PM-07): the cited run is a manual Publish workflow run OR a CI tag run with
    a successful pack-publish job, at the train tag's peeled commit, and the
    package(s) are live on nuget.org. nuget_status is an int (library only; legacy
    fixtures) or a {package_id: flat-container status} dict requiring every probed
    id live."""
    if not run_data or not expected_sha:
        return False
    _wf = str(run_data.get("workflowName", "")).lower()
    _run_ok = "publish" in _wf
    if not _run_ok and "ci" in _wf:
        _run_ok = any(isinstance(_job, dict)
                      and "pack-publish" in str(_job.get("name", "")).lower()
                      and str(_job.get("conclusion", "")).lower() == "success"
                      for _job in (run_data.get("jobs") or []))
    if not _run_ok:
        return False
    if str(run_data.get("headSha", "")).lower() != expected_sha.lower():
        return False
    if isinstance(nuget_status, dict):
        return bool(nuget_status) and all(_st == 200 for _st in nuget_status.values())
    return nuget_status == 200

def _trigger_required(cur_count: int, today) -> bool:
    """Gate re-decision trigger reached (round-19 F19-PM-03, enforced round-20
    F20-PM-02): the consecutive re-forgiven count reaches 25 or the date reaches
    2027-06-28, whichever comes first."""
    return cur_count >= 25 or today >= datetime.date(2027, 6, 28)


def _trigger_review_ok(release_md: str, cur_name: str, today, cur_count=None) -> bool:
    """Dated, train-labelled trigger-review record validated like a waiver
    (round-20 F20-PM-02, per-train labelled round-22 F22-PM-05):
    '- **Trigger review for X.Y.0** <em-dash> reviewed YYYY-MM-DD: <reason> until
    <next MINOR or a date within 366 days>', real non-future date, expiry not
    lapsed. An unlabelled or other-train line never satisfies the current train."""
    # Round-27 F27-PM-01: exactly one trigger line per train - order must never
    # decide validity between duplicates.
    if len(re.findall(r"^- \*\*Trigger review for " + re.escape(cur_name) + r"\*\*", release_md, re.M)) != 1:
        return False
    _m = re.search(r"^- \*\*Trigger review for " + re.escape(cur_name) + r"\*\* " + chr(8212) + r" reviewed (\d{4}-\d{2}-\d{2}): (.*)$", release_md, re.M)
    if not _m:
        return False
    try:
        _reviewed = datetime.date.fromisoformat(_m.group(1))
    except ValueError:
        return False
    if _reviewed > today:
        return False
    _exp = re.search(r"\buntil (\d+\.\d+\.0|\d{4}-\d{2}-\d{2})\b", _m.group(2))
    if not _exp:
        return False
    # Round-26 F26-PM-02: the reason needs substance (40+ chars) and must not be
    # the postponement boilerplate the RELEASE paragraph disowns.
    _reason = _m.group(2)[:_exp.start()].strip().lower()
    # Round-27 F27-PM-02: the shipped #30 sentence skeleton (retargetable by a
    # date/number swap alone) never satisfies a later train either.
    if len(_reason) < 40 or any(_stem in _reason for _stem in ("re-reviewed before the next minor", "gate is re-reviewed", "mandate is re-decided", "re-decided for this train on the recorded count evidence")):
        return False
    # Round-28 F28-PM-02: the computed consecutive count and the unprovisioned key are
    # bound into the reason - a retargeted skeleton with a wrong count or no key fails.
    if cur_count is not None and f"#{cur_count}" not in _reason:
        return False
    if "github-only" in _reason and "nuget_api_key" not in _reason:
        return False
    if re.fullmatch(r"\d+\.\d+\.0", _exp.group(1)):
        _parts = [int(x) for x in cur_name.split(".")]
        return _exp.group(1) == f"{_parts[0]}.{_parts[1] + 1}.0"
    try:
        _exp_date = datetime.date.fromisoformat(_exp.group(1))
    except ValueError:
        return False
    return _reviewed <= _exp_date <= _reviewed + datetime.timedelta(days=366) and _current_expiry_ok(_exp.group(1), today)


def _pause_decision_ok(release_md: str, cur_name: str, today) -> bool:
    """Dated per-train pause decision (round-23 F23-PM-01): from train 2.3.0 a
    re-forgiven MINOR ships only with '- **Pause decision for X.Y.0** — decided
    YYYY-MM-DD: publish|github-only <reason>' on record; a 'pause' outcome (the
    PATCH-only pause stands, so no MINOR ships) or a boilerplate trigger line
    never satisfies it. The decision itself is the account owner's; the gate
    only forces the dated artefact to exist before the train."""
    # Round-27 F27-PM-01: exactly one pause-decision line per train.
    if len(re.findall(r"^- \*\*Pause decision for " + re.escape(cur_name) + r"\*\*", release_md, re.M)) != 1:
        return False
    _m = re.search(r"^- \*\*Pause decision for " + re.escape(cur_name) + r"\*\* " + chr(8212) + r" decided (\d{4}-\d{2}-\d{2}): (.*)$", release_md, re.M)
    if not _m:
        return False
    try:
        _decided = datetime.date.fromisoformat(_m.group(1))
    except ValueError:
        return False
    # Round-24 F24-PM-01: the decision cannot predate the 2026-12-29 resumption
    # instruction, the outcome enum matches the docs (publish|github-only; a
    # 'published' claim belongs to a probed published stamp, not this line), and
    # trigger-review boilerplate never counts as decision content.
    if _decided > today or _decided < datetime.date(2026, 12, 29):
        return False
    # Round-25 F25-PM-02: freshness horizon (366 days, the waiver-window pattern):
    # a decision older than that at bump time needs a fresh dated line.
    if (today - _decided).days > 366:
        return False
    _rest = _m.group(2).strip().lower()
    _om = re.match(r"(github-only|publish|pause)\b", _rest)
    if not _om or _om.group(1) == "pause":
        return False
    if any(_stem in _rest for _stem in ("re-reviewed before the next minor", "gate is re-reviewed")):
        return False
    # Round-28 F28-PM-02: a github-only outcome must name the unprovisioned key.
    if _om.group(1) == "github-only" and "nuget_api_key" not in _rest:
        return False
    # Round-26 F26-PM-02: the reason floor rises from filler (+10) to substance (+40).
    return len(_rest) > len(_om.group(1)) + 40


def _patch_justification_ok(section: str) -> bool:
    """PATCH citation duty (round-22 F22-PM-03, stems widened round-23 F23-PM-06): a
    PATCH CHANGELOG section carrying set-time rejection or throw/reject wording
    (stem-matched, so paraphrases cannot walk around the phrase list) must name
    the documented behavior it restores (the word "documented" in the same bullet, round-25 F25-PM-03); quiet PATCH
    sections pass unchecked."""
    _low = section.lower()
    _trig = ("rejects at set time", "rejected at set time", "rejection at set time",
             "no longer throws", "now throws", "starts throwing", "stops throwing",
             "throw", "reject", "set time",
             # Round-24 F24-PM-05: synonym paraphrases (raises/refused/validates) gate too.
             "rais", "refus", "validat",
             # Round-28 F28-PM-05: the two probed out-of-stem paraphrases gate too.
             "fails fast", "no longer accepted")
    if not any(_t in _low for _t in _trig):
        return True
    # Round-25 F25-PM-03: the citation must sit in the same bullet as the trigger
    # wording; an unrelated "documented" elsewhere in the section no longer counts.
    # Round-26 F26-PM-03: the citation must be restorative in form (restoring the
    # documented behavior/contract/fallback/default), not any "documented".
    _bullets = [""]
    for _line in section.splitlines():
        if _line.startswith("- "):
            _bullets.append(_line)
        else:
            _bullets[-1] += "\n" + _line
    for _bullet in _bullets:
        _bl = _bullet.lower()
        if any(_t in _bl for _t in _trig) and not re.search(r"restor\w*\s+the\s+documented", _bl):  # Round-27 F27-PM-03: the bare "documented <noun>" alternative is gone
            return False
    return True


def _analyzer_record_ok(section: str, pin: str = "") -> bool:
    """Current-train analyzer-pin record (round-22 F22-PM-04): the section must
    record the pin check outcome. Shipped 2.0.1-2.0.3 sections used the
    "verified" wording; both record forms satisfy the gate."""
    if re.search(r"Analyzer pin (checked|verified)", section) is None:
        return False
    # Round-26 F26-PM-03: the record must name its source (flat-container /
    # nuget.org) on the analyzer line itself, not somewhere in the section.
    _record_lines = [_l for _l in section.splitlines() if "Analyzer pin" in _l]
    if not any("flat-container" in _l or "nuget.org" in _l for _l in _record_lines):
        return False
    # Round-25 F25-CON-04, hardened round-26 F26-CON-04: a stated version must equal
    # the props pin exactly (boundary-anchored, never a substring), and an empty pin
    # (failed extraction) fails closed instead of downgrading to phrase-only.
    if not pin:
        return False
    # Round-27 F27-CON-05: the version must live on an analyzer record line too -
    # searching the whole section let an unrelated bullet carry the pin while the
    # record line itself omitted or misstated it.
    _record_text = '\n'.join(_record_lines)
    _stays = re.search(r"stays\s+(\d+\.\d+\.\d+)", _record_text)
    if _stays:
        return _stays.group(1) == pin
    return re.search(r"(?<![0-9.])" + re.escape(pin) + r"(?![0-9]|\.[0-9])", _record_text) is not None


def _current_summary_ok(raw: bytes) -> bool:
    """Current-train summary format (round-22 F22-PM-04): a plain paragraph with
    no heading and no BOM. Historical files stand as shipped."""
    if raw.startswith(bytes([0xEF, 0xBB, 0xBF])):
        return False
    return not raw.decode("utf-8-sig", errors="replace").lstrip().startswith("#")


def _gate_totals_problems(root) -> list:
    """Single-source guard for the CI gate totals (round-20 F20-OPS-02/F20-PM-01):
    the two LogicTests gates carry no numeric total literal (both derive the total
    from the pinned list); each per-TFM literal in the Test gates dict equals its
    pinned list length; the workflow shell-block pins equal the extractor counts."""
    problems = []
    ci_path = root / ".github" / "workflows" / "ci.yml"
    if not ci_path.is_file():
        return [f"{ci_path} is missing: gate totals cannot be verified"]
    ci = ci_path.read_text(encoding="utf-8-sig")
    if re.search(r"\$expectedTotal = \d+", ci) or re.search(r"expected_total = \d+", ci):
        problems.append("ci.yml carries a numeric LogicTests total literal; both LogicTests gates must derive the total from .github/test-names/test-results-logic.txt (round-20 F20-OPS-02)")
    _found = {}
    for _tfm, _lit in re.findall(r"'(test-results-net\w+)'\s+=\s+(\d+)", ci):
        _found.setdefault(_tfm, []).append(_lit)
    for _leg in ('test-results-net10',):
        if _leg not in _found:
            problems.append(f"ci.yml no longer pins {_leg}: the gate-total literal is missing, so the pinned-list length cannot be verified (round-21 F21-QA-04/F21-OPS-01)")
            continue
        if len(_found[_leg]) != 1:
            problems.append(f"ci.yml pins {_leg} {len(_found[_leg])} times: exactly one literal per leg is required (round-21 F21-QA-04/F21-OPS-01)")
        _lit = _found[_leg][0]
        _names = root / ".github" / "test-names" / f"{_leg}.txt"
        if not _names.is_file():
            problems.append(f"ci.yml pins {_leg} = {_lit} but {_names} is missing")
            continue
        _count = len([_l for _l in _names.read_text(encoding="utf-8-sig").splitlines() if _l])
        if _count != int(_lit):
            problems.append(f"ci.yml pins {_leg} = {_lit} but .github/test-names/{_leg}.txt has {_count} names (round-20 F20-OPS-02): move the literal and the pinned list together")
    _pins = []
    _pwsh_pin = re.search(r"if \(\$files\.Count -ne (\d+)\)", ci)
    if _pwsh_pin:
        _pins.append(([], ".ps1", int(_pwsh_pin.group(1)), "pwsh"))
    else:
        problems.append("ci.yml pwsh block pin (if ($files.Count -ne N)) not found: the shell-block count cannot be verified (round-21 F21-QA-04/F21-OPS-01)")
    _shell_pin = re.search(r'if \[ "\$count" -ne (\d+) \]', ci)
    if _shell_pin:
        _pins.append((["--" + "ba" + "sh"], ".sh", int(_shell_pin.group(1)), "shell"))
    else:
        problems.append("ci.yml shell block pin not found: the shell-block count cannot be verified (round-21 F21-QA-04/F21-OPS-01)")
    if len(_pins) == 2:
        import tempfile
        _wf_files = [str(_p) for _p in sorted((root / ".github" / "workflows").glob("*.yml"))]
        _py = shutil.which("python") or shutil.which("python3") or "python"
        _extractor = str(root / "tools" / "extract_workflow_pwsh.py")
        for _args, _ext, _pin, _label in _pins:
            with tempfile.TemporaryDirectory() as _tmp:
                _run = subprocess.run([_py, _extractor, *_args, _tmp, *_wf_files], capture_output=True, text=True, encoding="utf-8-sig")
                if _run.returncode != 0:
                    problems.append(f"workflow extractor failed for the {_label} block pin: {(_run.stderr or _run.stdout).strip()[:200]}")
                    continue
                _count = len(list(pathlib.Path(_tmp).glob(f"*{_ext}")))
                if _count != _pin:
                    problems.append(f"ci.yml pins {_pin} {_label} run blocks across .github/workflows but the extractor found {_count} (round-20 F20-OPS-02): update the pin deliberately")
    return problems


def _perf_verify_decision(env, gh_found: bool) -> str:
    """verify | skip-waived | skip-no-gh | fail-no-gh (F16-PM-09).

    Verification is the default whenever gh is available and a run is cited, so
    local and CI run the same gate; a local skip is loud, and CI without gh fails.
    """
    if env.get("CRYSTAL_SKIP_PERF_VERIFY") == "1":
        return "skip-waived"
    if env.get("CRYSTAL_VERIFY_PERF_RUN") == "1" or env.get("GITHUB_ACTIONS") == "true":
        return "verify" if gh_found else "fail-no-gh"
    return "verify" if gh_found else "skip-no-gh"


def _strip_html_comments(text: str) -> str:
    return re.sub(r"<!--.*?-->", "", text, flags=re.S)


def _bullet_states_removal(body: str, name: str) -> bool:
    """True when a bullet naming `name` also states a removal version (F17-PM-06)."""
    for m in re.finditer(rf"(?<![A-Za-z0-9_.]){re.escape(name)}(?![A-Za-z0-9_.])", body):
        window = body[m.end():m.end() + 400]
        nxt = window.find("\n- ")
        if nxt != -1:
            window = window[:nxt]
        if re.search(r"(removal version|removed in|earliest removal)\s*v?\d+\.\d+\.\d+", window, re.I):
            return True
    return False


def _missing_names(names, texts) -> list:
    """Names not found (word-boundary) in the comment-stripped texts (F16-PM-07)."""
    haystack = _strip_html_comments("\n".join(texts))
    missing = []
    for name in dict.fromkeys(names):
        if not re.search(rf"(?<![A-Za-z0-9_.]){re.escape(name)}(?![A-Za-z0-9_.])", haystack):
            missing.append(name)
    return missing


def _subsection_body(text: str, heading_re: str) -> str:
    """Body under the first heading matching heading_re, up to the next ##/### heading."""
    head = re.search(heading_re, text, re.M)
    if not head:
        return ""
    tail = text[head.end():]
    stop = re.search(r"^#{2,3}\s", tail, re.M)
    return tail[:stop.start()] if stop else tail


def _inventory_names(text: str) -> set:
    """Entry names (`Type.Member`) listed in docs/2.0-REMOVALS.md bullets."""
    return set(re.findall(r"^- `([^`]+)`", text, re.M))


def _migration_region(text: str):
    """(region, offending_lines) of the MIGRATION walkthrough (F16-DOCS-06).

    The region ends at the next heading of equal-or-higher level than the
    walkthrough heading. Offending lines are headings inside the region and
    prose before the first bullet; wrapped bullet continuations stay allowed,
    so a stray subsection fails loudly instead of silently truncating bullets.
    """
    head = re.search(r"^(#{2,4})\s+.*what each release changed", text, re.M | re.I)
    if not head:
        return "", []
    level = len(head.group(1))
    tail = text[head.end():]
    newline_at = tail.find("\n")
    tail = tail[newline_at:] if newline_at >= 0 else ""
    nxt = re.search(rf"^#{{1,{level}}}\s", tail, re.M)
    region = tail[:nxt.start()] if nxt else tail
    bad = []
    seen_bullet = False
    for line in region.splitlines():
        if not line.strip():
            continue
        if line.startswith("- "):
            seen_bullet = True
            continue
        if line.lstrip().startswith("#") or not seen_bullet:
            bad.append(line.strip())
    return region, bad


def _merged_tag_versions() -> list[tuple[int, int, int]]:
    run = subprocess.run(["git", "tag", "--merged", "HEAD", "--list", "v*.*.*"],
                         cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    if run.returncode != 0:
        return []
    out = []
    for tag in run.stdout.splitlines():
        m = re.fullmatch(r"v(\d+)\.(\d+)\.(\d+)", tag.strip())
        if m:
            out.append(tuple(int(x) for x in m.groups()))
    return out


def _obsolete_bases(snapshot_text: str) -> set:
    """Label bases carrying [Obsolete]: `Short.Short` for types, `Short.Member` for members (F17-PM-06)."""
    headers, members = _parse_snapshot(snapshot_text)
    bases = set()
    for lhs, rhs in headers.items():
        if _obsolete_payload(rhs):
            short = lhs.rsplit(".", 1)[-1]
            bases.add(f"{short}.{short}")
    for lhs, member_lines in members.items():
        for line in member_lines:
            if _obsolete_payload(line):
                bases.add(lhs.rsplit(".", 1)[-1] + "." + _member_name(_strip_obsolete(line), lhs))
    return bases


def _first_deprecated_versions(current_text=None, current_version=None) -> dict:
    """First merged-tag version whose snapshot already carried each obsolete label (F17-PM-06)."""
    found = {}
    for ver in sorted(set(_merged_tag_versions())):
        run = subprocess.run(["git", "show", f"v{ver[0]}.{ver[1]}.{ver[2]}:tests/Crystal.UI.Tests/PublicApi.snapshot.txt"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if run.returncode != 0:
            continue
        for base in _obsolete_bases(run.stdout):
            found.setdefault(base, f"{ver[0]}.{ver[1]}.{ver[2]}")
    if current_text is not None and current_version:
        for base in _obsolete_bases(current_text):
            found.setdefault(base, current_version)
    return found


_XKEY_RE = re.compile(r"""x:Key\s*=\s*["']([^"']+)["']""")


def _theme_keys_in(text: str) -> set:
    # Comment-stripped first (F16-PM-08): a key mentioned only inside an XML
    # comment is not shipped, and {x:Static ...} values are markup extensions,
    # not key names - they are skipped explicitly instead of tracked literally.
    stripped = _strip_html_comments(text)
    return {value for value in _XKEY_RE.findall(stripped) if not value.startswith("{")}


def _errata_may_carry(api_breaking: bool, major: int) -> bool:
    """Whether a '### Breaking (errata)' heading may carry this diff (round-17
    F17-PM-01): in 1.x errata may label only removed theme keys (the dead-XAML-token
    exception in docs/SEMVER.md), never a public-API break; from 2.0 a Breaking
    heading is the normal MAJOR vehicle."""
    return major != 1 or not api_breaking


def _breaking_step_problem(breaking_diff, kind, major, reasons, removed_keys, prev_tag, cur_version):
    """Step-based breaking gate (round-22 F22-ARCH-02): from 2.0 a breaking diff is
    legal only on a MAJOR step, whatever heading labels it; the 1.x theme-key errata
    stays with _errata_may_carry. Returns the problem string or None."""
    if not breaking_diff or major == 1 or kind == "major":
        return None
    return (f"public API diff vs {prev_tag}: reasons={list(reasons)[:3] or None}, "
            f"removed theme keys={list(removed_keys)[:5] or None} - a breaking diff on the "
            f"{cur_version} train requires a MAJOR step (F22-ARCH-02, docs/SEMVER.md): a "
            f"'### Breaking' heading may label a MAJOR only, never a MINOR or PATCH")


def _golden_topology_problems(perf_text: str, scene_count: int, non_scene_count: int) -> list:
    """PERF.md golden-topology counts vs the enumerated baseline tree (F21-DOCS-01)."""
    problems = []
    if f"{scene_count} scene" not in perf_text:
        problems.append("scene-count")
    if f"{non_scene_count} non-scene" not in perf_text:
        problems.append("non-scene-count")
    return problems


_LICENCE_SPELLING_RE = re.compile(r"\blicenc\w+", re.I)  # Round-27 F27-I18N-01: licenced/licencing gate too
_UK_SPELLING_RE = re.compile(r"\b(behaviour\w*|colour\w*|organis\w*|localis\w*|favour\w*|centres?|centred|centring|centralis\w+|customis\w+|recognis\w+|minimis\w+|programmes?)\b", re.I)


def _uk_spelling_problems(texts: dict) -> list:
    """British spellings in living consumer docs (round-22 F22-DOCS-09)."""
    return [f"{name}:{lineno}" for name, text in texts.items()
            for lineno, line in enumerate(text.splitlines(), 1) if _UK_SPELLING_RE.search(line)]


def _licence_spelling_problems(texts: dict) -> list:
    """British 'licence' noun sites in living consumer docs (round-21 F21-DOCS-03)."""
    return [f"{name}:{lineno}" for name, text in texts.items()
            for lineno, line in enumerate(text.splitlines(), 1) if _LICENCE_SPELLING_RE.search(line)]


def _errata_document_problems(keys, errata_body, removed_body, notes_text) -> list:
    """Missing dead-XAML-token errata documentation (round-21 F21-CON-07).

    Codes: keys-not-named (condition b: the keys named in the Breaking
    (errata) or Removed bullets), removed-section-missing (condition b: a
    ### Removed subsection must exist in the release section), notes-missing
    and notes-silent (condition d: the release notes name the keys or state
    the fail-fast consequence). Returns [] when the documentation is complete.
    """
    problems = []
    if _missing_names(keys, [errata_body, removed_body]):
        problems.append("keys-not-named")
    if not (removed_body or "").strip():
        problems.append("removed-section-missing")
    if notes_text is None:
        problems.append("notes-missing")
    elif _missing_names(keys, [notes_text]) and "fail-fast" not in notes_text.lower():
        problems.append("notes-silent")
    return problems


def _theme_key_referenced(prev_tag: str, key: str):
    """True when shipped prev-tag src references `key` outside its definition.

    Round-21 F21-CON-07, condition (a) of the dead-XAML-token exception: the
    key must be unreferenced at the previous tag. The x:Key definition itself
    (XML comments stripped) and the paired CrystalThemeKeys const line do not
    count as references. Returns None when the prev tree cannot be walked, so
    callers fail closed instead of waving an unverifiable errata through.
    """
    listed = subprocess.run(["git", "ls-tree", "-r", "--name-only", prev_tag, "--", "src/"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    if listed.returncode != 0:
        return None
    definition_re = re.compile(r"x:Key\s*=\s*[\"']" + re.escape(key) + r"[\"']")
    for path in listed.stdout.splitlines():
        if not (path.endswith(".xaml") or path.endswith(".cs")):
            continue
        shown = subprocess.run(["git", "show", f"{prev_tag}:{path}"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if shown.returncode != 0:
            return None
        text = shown.stdout
        if key not in text:
            continue
        if path.endswith(".xaml"):
            stripped = _strip_html_comments(text)
            if stripped.count(key) > len(definition_re.findall(stripped)):
                return True
        else:
            for line in text.splitlines():
                if key in line and "const" not in line:
                    return True
    return False


def _theme_key_fingerprints(text: str):
    """{x:Key: value fingerprint} for one XAML text (round-17 F17-PM-02).

    The fingerprint is the element tag, its attributes (minus x:Key) and text with
    whitespace normalized, recursively for children (depth-capped), so a
    formatting-only edit fingerprints identically while a changed value (a
    recoloured brush, a new margin) does not. Returns {} when the text does not
    parse - callers then simply never report that key as value-changed (presence
    diffs still come from the regex key sets, so nothing is hidden)."""
    import xml.etree.ElementTree as ET

    def local(name):
        return name.rsplit('}', 1)[-1].rsplit(':', 1)[-1]

    def fingerprint(elem, depth=0):
        attrs = tuple(sorted((local(k), ' '.join(v.split())) for k, v in elem.attrib.items() if local(k) != 'Key'))
        body = ' '.join((elem.text or '').split())
        children = tuple(fingerprint(c, depth + 1) for c in elem) if depth < 3 else ()
        return (local(elem.tag), attrs, body, children)

    try:
        root = ET.fromstring(_strip_html_comments(text).lstrip(chr(65279)).encode('utf-8'))
    except ET.ParseError:
        return {}
    values = {}
    for elem in root.iter():
        for attr_name, attr_value in elem.attrib.items():
            if local(attr_name) == 'Key' and attr_value:
                values[attr_value] = fingerprint(elem)
    return values


def _collect_fingerprints(values: dict, fingerprints: dict) -> None:
    """Merge one file's fingerprints into per-key sets (round-17 F17-PM-02 fix).

    Scheme files (Light/Dark/HighContrast) redefine the same keys with
    scheme-specific values, so a key maps to a SET of fingerprints and
    comparison must never depend on file traversal order.
    """
    for key, fp in fingerprints.items():
        values.setdefault(key, set()).add(fp)


def _theme_value_changes(old_by_key: dict, new_by_key: dict) -> list:
    return sorted(k for k in (set(old_by_key) & set(new_by_key)) if old_by_key[k] != new_by_key[k])


def _theme_key_diff(prev_tag: str):
    """(removed, added, changed) x:Key diff vs prev_tag; None when the tag tree cannot
    be listed (caller fails closed). changed = keys present on both sides whose value
    fingerprint differs (round-17 F17-PM-02: a recoloured token is consumer-observable,
    so it counts at bump level like an addition)."""
    listed = subprocess.run(["git", "ls-tree", "-r", "--name-only", prev_tag, "--", "src/Crystal.UI/Themes"],
                            cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    if listed.returncode != 0:
        return None
    old_keys = set()
    old_values = {}
    for path in listed.stdout.splitlines():
        path = path.strip()
        if not path.endswith(".xaml"):
            continue
        shown = subprocess.run(["git", "show", f"{prev_tag}:{path}"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if shown.returncode == 0:
            old_keys |= _theme_keys_in(shown.stdout)
            _collect_fingerprints(old_values, _theme_key_fingerprints(shown.stdout))
    new_keys = set()
    new_values = {}
    for xaml in sorted((ROOT / "src" / "Crystal.UI" / "Themes").rglob("*.xaml")):
        text = xaml.read_text(encoding="utf-8-sig")
        new_keys |= _theme_keys_in(text)
        _collect_fingerprints(new_values, _theme_key_fingerprints(text))
    changed = _theme_value_changes(old_values, new_values)
    return sorted(old_keys - new_keys), sorted(new_keys - old_keys), changed


def _removed_theme_keys(prev_tag: str):
    diff = _theme_key_diff(prev_tag)
    return None if diff is None else diff[0]


def _living_doc_problems() -> list:
    """Living consumer-doc spelling/topology claims (round-22 F22-ARCH-03 phase
    extraction from check()): British licence/UK spellings, stale README target
    claims and retired three-leg topology prose in RELEASE.md. Returns the exact
    problem strings check() prints."""
    problems = []
    # Round-27 F27-ARCH-06: the living set is read once and shared by the licence,
    # plural-leg and UK scans; a missing rel is a problem, never a silent unenrollment.
    _texts = {}
    for _rel in _living_doc_rels():
        _lp = ROOT / _rel
        if _lp.exists():
            _texts[_rel] = _lp.read_text(encoding="utf-8-sig")
        else:
            problems.append(f"living doc missing: {_rel} (round-27 F27-ARCH-06) - restore the file or remove the rel from _living_doc_rels deliberately")
    _licence_problems = _licence_spelling_problems(_texts)
    if _licence_problems:
        problems.append(f"British 'licence' noun in living consumer docs (F21-DOCS-03): {', '.join(_licence_problems[:12])} - use en-US 'license' in living docs")
    _readme_bad = []
    # Round-25 F25-I18N-01: headline/target token counts ride the same equality pin as the
    # WPF ReadmeLocalizationTests counterpart, so a satellite dropping 2025.5 fails locally.
    _en_readme = ROOT / "README.md"
    _en_text = _en_readme.read_text(encoding="utf-8-sig") if _en_readme.exists() else ""
    _en_tokens = {tok: _en_text.count(tok) for tok in ("net48", "Revit 2024", "net10.0-windows", "2025.5")}
    _en_headline = {tok: _en_text.split("[![CI]", 1)[0].count(tok) for tok in ("net10.0-windows", "2025.5")}
    # Round-27 F27-QA-05: the English headline is the anchor, so it must itself be nonzero.
    for _tok, _count in _en_headline.items():
        if _count == 0:
            _readme_bad.append(f"README.md:headline-{_tok}-zero")
    for _rp in sorted(ROOT.glob("README*.md")):
        _rt = _rp.read_text(encoding="utf-8-sig")
        for _bad in ("NET%20Framework-4.8", ".NET-8.0--windows", "-f net8.0-windows", "Framework 4.8"):
            if _bad in _rt:
                _readme_bad.append(f"{_rp.name}:{_bad}")
        # Round-23 F23-DOCS-01: the ClashCheck screenshot alt must not claim the retired Revit 2024 host.
        if re.search(r'alt="[^"]*Revit 2024', _rt):
            _readme_bad.append(f"{_rp.name}:alt-Revit2024")
        # Round-26 F26-I18N-01: headline-segment token counts (pre-[![CI]) are pinned for
        # every README including the generated nuget file, not just net10.0-windows presence.
        _segment = _rt.split("[![CI]", 1)[0]
        for _tok in ("net10.0-windows", "2025.5"):
            if _segment.count(_tok) != _en_headline[_tok]:
                _readme_bad.append(f"{_rp.name}:headline-{_tok}")
        if _rp.name not in ("README.md", "README-nuget-eng.md"):
            for _tok, _expected in _en_tokens.items():
                if _rt.count(_tok) != _expected:
                    _readme_bad.append(f"{_rp.name}:{_tok}-count")
        if _rp.name not in ("README.md", "README-nuget-eng.md") and ".NET 8" in _rt:
            _readme_bad.append(f"{_rp.name}:.NET 8 (satellite)")
    if _readme_bad:
        problems.append(f"stale target-framework claims in root READMEs (F22-DOCS-01/F22-I18N-02): {', '.join(_readme_bad[:12])} - badges and the demo run fence must state the single net10.0-windows target; About, headline and alts must not drift from it (F23-DOCS-01)")
    _rel_text = _texts.get("docs/RELEASE.md", "")
    # Round-27 F27-DOCS-02/F27-QA-04: one plural-leg phrase tuple over the whole
    # living set - the PERF/EXECUTED/RELEASE dedicated bans are retired into it;
    # RELEASE keeps its extra legacy tokens as additions, not replacements.
    for _rel, _lt in _texts.items():
        _leg_bad = [p for p in ("per-TFM", "every leg", "each leg") if p in _lt]
        if _rel == "docs/RELEASE.md":
            _leg_bad += [p for p in ("test-results-net48", "all three per-TFM", "net8.0-windows7.0", "duplicates must agree", "coverage-<leg>") if p in _lt]
        if _leg_bad:
            problems.append(f"retired plural-leg topology in {_rel} (F25-DOCS-01): {', '.join(_leg_bad)} - the living docs describe the single net10 leg")
    if ">= v1.3.7" in _rel_text or ">= v1.2.0" in _rel_text:
        problems.append("stale publish floor in docs/RELEASE.md (F25-CON-01): the manual Publish floor is >= v2.0.0 - keep the stated floor in sync with publish.yml")
    _uk_problems = _uk_spelling_problems(_texts)
    if _uk_problems:
        problems.append(f"British spellings in living consumer docs (F22-DOCS-09): {', '.join(_uk_problems[:12])} - use en-US spelling")
    return problems



def _emit_notes(notes) -> None:
    """Single waiver-note channel (round-26 F26-ARCH-03): phases return notes in a
    list; check() emits them through here so no phase prints behind its list."""
    for _note in notes:
        print(_note)


def _stamp_validity_problem(_name, _m, _cur, _today) -> str | None:
    """One validity problem for a stamp match, or None when valid (round-26
    F26-ARCH-04 lift of the former nested _stamp_valid; exact strings preserved)."""
    _date_s, _verb, _rest = _m.group(3), _m.group(4), _m.group(5)
    try:
        _date = datetime.date.fromisoformat(_date_s)
    except ValueError:
        _date = None
    if _date is None or _date > _today:
        return f"docs/RELEASE.md stamp for {_name} has an invalid or future date '{_date_s}' (F14-PM-03)"
    _exp = re.search(r"\buntil (\d+\.\d+\.0|\d{4}-\d{2}-\d{2})\b", _rest)
    if not _exp:
        return f"docs/RELEASE.md stamp for {_name} names no expiry ('until <next MINOR or date>') (F14-PM-03)"
    _expiry = _exp.group(1)
    if re.fullmatch(r"\d+\.\d+\.0", _expiry):
        _parts = [int(x) for x in _name.split(".")]
        _next = f"{_parts[0]}.{_parts[1] + 1}.0"
        if _expiry != _next:
            return f"docs/RELEASE.md stamp for {_name} expires at {_expiry}, not the next MINOR {_next} (F14-PM-03): a stamp expiring at its own train is a rubber stamp"
    elif datetime.date.fromisoformat(_expiry) < _date:
        return f"docs/RELEASE.md stamp for {_name} expires ({_expiry}) before it was reviewed ({_date_s}) (F14-PM-03)"
    elif _name == f"{_cur[0]}.{_cur[1]}.0" and not _current_expiry_ok(_expiry, _today):
        return f"docs/RELEASE.md stamp for {_name} expired ({_expiry}) before today (F16-PM-03): a current-train stamp whose validity has lapsed is a rubber stamp - re-review the train or publish"
    elif (datetime.date.fromisoformat(_expiry) - _date).days > 366:
        return f"docs/RELEASE.md stamp for {_name} expires ({_expiry}) more than 366 days after its review ({_date_s}) (F15-PM-05): cap date expiries at 366 days"
    if _verb == "re-forgiven" and "NUGET_API_KEY" not in _rest:
        return f"docs/RELEASE.md stamp for {_name} re-forgives without naming NUGET_API_KEY (F14-PM-03)"
    if _verb == "published" and ("nuget.org" not in _rest or not re.search(r"\brun \d{5,}\b", _rest)):
        return f"docs/RELEASE.md stamp for {_name} claims published without nuget.org + publish run evidence (F15-PM-05): a published stamp must cite the liveness probe result and the run id"
    _train_parts = [int(x) for x in _name.split(".")]
    _is_retro = bool(re.search(r"retroactiv|unstamped", _rest, re.I))
    if (_train_parts[0], _train_parts[1]) < (1, 25) and not _is_retro:
        return f"docs/RELEASE.md stamp for {_name} is retroactively documented but does not say so (F15-PM-05): pre-1.25.0 trains must carry a 'retroactively'/'unstamped' marker"
    if (_train_parts[0], _train_parts[1]) >= (1, 25) and _is_retro:
        return f"docs/RELEASE.md stamp for {_name} carries a retroactive marker (F15-PM-05): trains from 1.25.0 are stamped contemporaneously with the full contract - a retroactive stamp means the decision was not recorded at release"
    return None


def _stamp_forgiven_count(_verbs, _required_trains, _train):
    _count = 0
    for _candidate in reversed(_required_trains):
        if _candidate > _train:
            continue
        if _verbs.get(_candidate) == "re-forgiven":
            _count += 1
        else:
            break
    return _count


def _stamp_train_problems(_release_md, _cur, _dt, problems):
    """Stamp build/validity/required/fact segment (round-26 F26-ARCH-04
    extraction from _stamp_problems): appends to problems; returns
    (_found, _verbs, _required_trains) for the evidence/decision segments."""
    _stamp_re = re.compile(r"^- \*\*(\d+)\.(\d+)\.0\*\* — reviewed (\d{4}-\d{2}-\d{2}): (published|re-forgiven)\b(.*)$", re.M)
    _found = {}
    _verbs = {}
    for _m in _stamp_re.finditer(_release_md):
        _k = (int(_m.group(1)), int(_m.group(2)))
        if _k in _found:
            problems.append(f"docs/RELEASE.md carries duplicate forgiven-gate stamps for {_k[0]}.{_k[1]}.0 (F14-PM-03)")
            continue
        _found[_k] = _m
        _verbs[_k] = _m.group(4)
    # Every train from 1.19.0 to the current train needs its stamp (F16-PM-01):
    # deriving the set from tags alone never asks for a skipped train's stamp.
    _required_trains = _stamp_trains_between(_cur, known={(t[0], t[1]) for t in _merged_tag_versions()})

    for _t, _m in sorted(_found.items()):
        _validity_problem = _stamp_validity_problem(f"{_t[0]}.{_t[1]}.0", _m, _cur, _dt.date.today())
        if _validity_problem is not None:
            problems.append(_validity_problem)
        elif _t >= (1, 29) and _verbs.get(_t) == "re-forgiven":
            _count = _stamp_forgiven_count(_verbs, _required_trains, _t)
            if not re.search(rf"consecutive re-forgiven #{_count}\b", _m.group(5)):
                problems.append(f"docs/RELEASE.md stamp for {_t[0]}.{_t[1]}.0 must record 'consecutive re-forgiven #{_count}' (F14-PM-03): the forgiven train rolls only with a counted, visible decision")
    for _t in _required_trains:
        if _t not in _found:
            _name = f"{_t[0]}.{_t[1]}.0"
            problems.append(f"docs/RELEASE.md has no forgiven-gate review stamp for {_name} (round-13 F13-PM-02): record the publish-or-re-forgive decision for the {_name} train before releasing")
    _fact = re.search(r"unpublished trains since 1\.19\.0 \(the fact\): (\d+)", _release_md)
    if _fact:
        _counted = sum(1 for _t in _found if _verbs.get(_t) == "re-forgiven")
        if int(_fact.group(1)) != _counted:
            problems.append(f"docs/RELEASE.md publish-or-pause fact says {int(_fact.group(1))} unpublished trains since 1.19.0 but {_counted} re-forgiven stamps are recorded (round-20 F20-PM-04): update the fact line together with the stamp lines")
    return _found, _verbs, _required_trains


def _stamp_evidence_problems(_cur, _found, _verbs, problems, notes) -> None:
    """Published-stamp evidence probing (round-26 F26-ARCH-04 extraction
    from _stamp_problems): appends problems; the waiver note returns
    through notes for check()'s single emit channel."""
    for _t, _m in sorted(_found.items()):
        if _verbs.get(_t) != "published":
            continue
        if _t != (_cur[0], _cur[1]):
            continue  # round-20 F20-PM-07: historical stamps were probed at their release; only the current train re-probes
        _tname = f"{_t[0]}.{_t[1]}.0"
        _run_id = _published_run_id(_m.group(5))
        if os.environ.get("CRYSTAL_ALLOW_UNVERIFIED_PUBLISHED_STAMP") == "1":
            notes.append(f"note: published-stamp evidence for {_tname} not probed - CRYSTAL_ALLOW_UNVERIFIED_PUBLISHED_STAMP=1 waiver (F16-PM-02)")
            continue
        _peeled = subprocess.run(["git", "rev-list", "-n", "1", f"v{_tname}"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        _expected_sha = _peeled.stdout.strip() if _peeled.returncode == 0 else ""
        _run_data = {}
        _gh_path = shutil.which("gh")
        if _gh_path and _run_id:
            _gr = subprocess.run([_gh_path, "run", "view", str(_run_id), "--repo", "BIMSoftwareDev/crystal.ui", "--json", "databaseId,headSha,workflowName,jobs"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
            if _gr.returncode == 0:
                try:
                    _run_data = json.loads(_gr.stdout)
                except ValueError:
                    _run_data = {}
        _nuget_status = {}
        for _pkg in ("bimsoftwaredev.crystal.ui", "bimsoftwaredev.crystal.ui.templates"):
            try:
                _req = urllib.request.Request(f"https://api.nuget.org/v3-flatcontainer/{_pkg}/{_tname.lower()}/{_pkg}.{_tname.lower()}.nupkg", method="GET")
                with urllib.request.urlopen(_req, timeout=15) as _resp:
                    _nuget_status[_pkg] = _resp.status
                    _resp.read(1)
            except Exception:
                _nuget_status[_pkg] = None
        if not _published_evidence_ok(_run_data, _expected_sha, _nuget_status):
            problems.append(f"docs/RELEASE.md stamp for {_tname} claims published but the evidence does not probe green (F16-PM-02): gh run {_run_id} workflow={_run_data.get('workflowName')!r} headSha={str(_run_data.get('headSha', ''))[:12]!r} (expected {_expected_sha[:12]!r}), nuget.org flat-container status={_nuget_status} - a published stamp must bind to its publish run at the train tag commit and to the live nuget.org package, or set CRYSTAL_ALLOW_UNVERIFIED_PUBLISHED_STAMP=1 to waive explicitly")


def _stamp_problems(distinct: list) -> tuple[list, list]:
    """Forgiven-gate review stamps (round-23 F23-ARCH-01 phase extraction from
    check(); round-26 F26-ARCH-04: train/evidence segments are separate helpers
    and the waiver note returns through the notes list instead of printing):
    returns (problems, notes) for check()'s aggregation + _emit_notes."""
    problems = []
    notes = []
    # Forgiven-gate review stamp (round-12 F12-PM-01, mechanized): every MINOR train must
    # carry a stamped publish-or-re-forgive decision in docs/RELEASE.md ("- **X.Y.0** —
    # reviewed ..."). PATCH releases ride on their MINOR's stamp. Without a stamp the
    # check fails, so the train cannot silently ship another forgiven MINOR.
    if distinct:
        _cur = tuple(int(part) for part in distinct[0].split("."))
        _release_md = (ROOT / "docs" / "RELEASE.md").read_text(encoding="utf-8-sig")
        # Stamp contract (round-13 F13-PM-02, expiry/count semantics round-14 F14-PM-03):
        # "- **X.Y.0** — reviewed YYYY-MM-DD: (published|re-forgiven) ... until <next MINOR
        # or a date not before the review>", with a re-forgiven stamp naming NUGET_API_KEY,
        # no duplicate stamp per train, and - from train 1.29.0 - the consecutive
        # re-forgiven count in the line. Validated for EVERY MINOR train from 1.19.0 to the
        # current one (a stamp for a future train, written ahead of its release, must match too).
        import datetime as _dt

        _found, _verbs, _required_trains = _stamp_train_problems(_release_md, _cur, _dt, problems)
        _stamp_evidence_problems(_cur, _found, _verbs, problems, notes)
        _cur_count = _stamp_forgiven_count(_verbs, _required_trains, (_cur[0], _cur[1])) if (_cur[0], _cur[1]) in _required_trains else 0
        if _cur_count > 12:
            _cur_name = f"{_cur[0]}.{_cur[1]}.0"
            # Round-28 F28-PM-01: exactly one waiver line per train - file position never decides.
            _waiver_lines = re.findall(rf"^- \*\*Waiver for {re.escape(_cur_name)}\*\*", _release_md, re.M)
            _waiver = re.search(rf"^- \*\*Waiver for {re.escape(_cur_name)}\*\* " + chr(8212) + rf" granted (\d{{4}}-\d{{2}}-\d{{2}}): (.*)$", _release_md, re.M) if len(_waiver_lines) == 1 else None
            _waiver_ok = False
            if _waiver:
                try:
                    _granted = _dt.date.fromisoformat(_waiver.group(1))
                except ValueError:
                    _granted = None
                _wexp = re.search(r"\buntil (\d+\.\d+\.0|\d{4}-\d{2}-\d{2})\b", _waiver.group(2))
                # Round-26 F26-PM-02: waiver reasons carry the same substance floor
                # and postponement-stem ban as trigger reviews.
                _wreason = _waiver.group(2)[:_wexp.start()].strip().lower() if _wexp else ""
                _wreason_ok = len(_wreason) >= 40 and not any(_stem in _wreason for _stem in ("re-reviewed before the next minor", "gate is re-reviewed"))
                if _granted is not None and _granted <= _dt.date.today() and _wexp and _wreason_ok:
                    if re.fullmatch(r"\d+\.\d+\.0", _wexp.group(1)):
                        _waiver_ok = _wexp.group(1) == f"{_cur[0]}.{_cur[1] + 1}.0"
                    else:
                        _wexp_date = _dt.date.fromisoformat(_wexp.group(1))
                        _waiver_ok = (_granted <= _wexp_date <= _granted + _dt.timedelta(days=366)
                                      and _current_expiry_ok(_wexp.group(1), _dt.date.today()))
            if not _waiver_ok:
                problems.append(f"docs/RELEASE.md: {_cur_name} would be consecutive re-forgiven #{_cur_count}, past the publish-or-pause decision point at 12 (F15-PM-04): publish (a 'published' stamp with nuget.org + run evidence resets the count) or record a dated waiver '- **Waiver for {_cur_name}** — granted YYYY-MM-DD: <reason> until <next MINOR or a date within 366 days>' - PATCH-only releases ride their own MINOR train's stamp")
        _cur_name_trig = f"{_cur[0]}.{_cur[1]}.0"
        if (_verbs.get((_cur[0], _cur[1])) == "re-forgiven"
                and _trigger_required(_cur_count, _dt.date.today())
                and not _trigger_review_ok(_release_md, _cur_name_trig, _dt.date.today(), _cur_count)):
            problems.append(f"docs/RELEASE.md: {_cur_name_trig} is past a gate re-decision trigger (consecutive re-forgiven #{_cur_count} / 2027-06-28, round-19 F19-PM-03) (round-20 F20-PM-02): publish (a 'published' stamp resets the count) or record a dated, train-labelled trigger review '- **Trigger review for {_cur_name_trig}** — reviewed YYYY-MM-DD: <reason> until <next MINOR or a date within 366 days>'")
        if ((_cur[0], _cur[1]) >= (2, 3)
                and _verbs.get((_cur[0], _cur[1])) == "re-forgiven"
                and not _pause_decision_ok(_release_md, _cur_name_trig, _dt.date.today())):
            problems.append(f"docs/RELEASE.md: {_cur_name_trig} is a MINOR train at or past 2.3.0 shipping re-forgiven without a dated pause decision (round-23 F23-PM-01; a decision older than 366 days is stale and needs a fresh dated line, round-26 F26-PM-02): the 2026-12-29 round-22 supersession is exhausted and the PATCH-only pause stands until the first publish or a fresh dated owner decision - record '- **Pause decision for {_cur_name_trig}** " + chr(8212) + " decided YYYY-MM-DD: publish|github-only <reason>' (a 'pause' outcome does not ship a MINOR; a published stamp exempts the train)")
    return problems, notes


def _diff_names(recorded, *paths):
    run = subprocess.run(["git", "diff", "--name-only", recorded, "HEAD", "--", *paths],
                         cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    return [line for line in run.stdout.splitlines() if line]

def _diff_lines(recorded, path):
    run = subprocess.run(["git", "diff", "-U0", recorded, "HEAD", "--", path],
                         cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    return [line for line in run.stdout.splitlines()
            if line.startswith(("+", "-")) and not line.startswith(("+++", "---"))]

def _pin_only_changed(recorded, path):
    # A pure version bump (the release commit) rewrites version pins -
    # <Version> elements, PackageReference Version attributes, the Demo
    # announcement strings - and must not force a re-record; anything
    # else in a counted file changes what is measured. Pin-only means
    # the removed and added lines are identical in order once every semver (round-28 F28-PERF-08: a pure line
    # reordering is a measurement change, not a pin-only bump)
    # literal is normalized away (round-20 F20-PERF-06 follow-up: with
    # Demo/sample counted as inputs, the bump itself tripped the gate).
    def _normalized(marker):
        return [re.sub(r"\d+\.\d+\.\d+", "#", line[1:])
                for line in _diff_lines(recorded, path) if line.startswith(marker)]
    return _normalized("-") == _normalized("+")


def _rep_lists(perf, label_pat):
    _m = re.search(label_pat + r" Light->Dark \[([^\]]+)\] ms, Dark->Light \[([^\]]+)\] ms", perf)
    if not _m:
        return None
    return [[float(v) for v in _g.split(', ')] for _g in _m.groups()]


def _pinned_name_count(rel):
    _p = ROOT / rel
    if not _p.is_file():
        return None
    return len([_l for _l in _p.read_text(encoding='utf-8-sig').splitlines() if _l.strip()])


def _ci_job_ranges(_text):
    _ranges = []
    _job = None
    _start = None
    _in_jobs = False
    _ls = _text.splitlines()
    for _i, _l in enumerate(_ls):
        if _l == "jobs:":
            _in_jobs = True
            continue
        if not _in_jobs:
            continue
        _m = re.match(r"^  ([A-Za-z0-9_-]+):\s*$", _l)
        if _m:
            if _job in ("test", "gates"):
                _ranges.append((_start, _i))
            _job = _m.group(1)
            _start = _i
    if _job in ("test", "gates") and _start is not None:
        _ranges.append((_start, len(_ls)))
    return _ranges


def _ci_in_ranges(_pos, _ranges):
    return any(_a <= _pos < _b for _a, _b in _ranges)


def _ci_tripped_in_test_jobs(recorded):
    # ci.yml counts only through its measurement-defining lines: totals/floors edits
    # in the harvest commit must not invalidate the recording they describe, but the
    # runner/SDK/matrix/topology lines define the measurement system too
    # (F13-PERF-01), so they are patterns now.
    _ci_patterns = ("dotnet test", "--collect:", "coverage.cobertura", "coverage-${{",
                    "coverage-$short", "startup-perf", "PublicApi.snapshot.actual-",
                    "runs-on", "dotnet-version", "setup-dotnet", "fetch-depth",
                    "matrix.tfm", "matrix.short", "fail-fast", "actions/checkout", "cache:", "concurrency")
    _new_ranges = _ci_job_ranges((ROOT / ".github" / "workflows" / "ci.yml").read_text(encoding="utf-8-sig"))
    _old_run = subprocess.run(["git", "show", f"{recorded}:.github/workflows/ci.yml"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    _old_ranges = _ci_job_ranges(_old_run.stdout) if _old_run.returncode == 0 else []
    _diff_run = subprocess.run(["git", "diff", "-U0", recorded, "HEAD", "--", ".github/workflows/ci.yml"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    _old_no = _new_no = 0
    for _dl in _diff_run.stdout.splitlines():
        _hm = re.match(r"@@ -(\d+)(?:,\d+)? \+(\d+)(?:,\d+)? @@", _dl)
        if _hm:
            _old_no = int(_hm.group(1)) - 1
            _new_no = int(_hm.group(2)) - 1
            continue
        if _dl.startswith("+") and not _dl.startswith("++"):
            _new_no += 1
            if _ci_in_ranges(_new_no - 1, _new_ranges) and any(p in _dl[1:] for p in _ci_patterns):
                return True
        elif _dl.startswith("-") and not _dl.startswith("--"):
            _old_no += 1
            if _ci_in_ranges(_old_no - 1, _old_ranges) and any(p in _dl[1:] for p in _ci_patterns):
                return True
        elif _dl.startswith(" "):
            _old_no += 1
            _new_no += 1
    return False


def _perf_ci_problems(recorded) -> list:
    """CI test/coverage step-line currency (round-26 F26-ARCH-02 extraction
    from _perf_currency_problems; round-27 F27-ARCH-01 return-list contract):
    returns the ci.yml marker list (0 or 1 entries) when a
    measurement-defining line moved inside the test/gates jobs."""
    if _ci_tripped_in_test_jobs(recorded):
        return [".github/workflows/ci.yml (test/coverage step lines)"]
    return []


def _perf_rep_problems(perf, recorded, changed) -> tuple[list, list]:
    """Recorded-segment integrity + rep lists + counts sentence + PERF run
    verification (round-26 F26-ARCH-02 extraction from
    _perf_currency_problems; round-27 F27-ARCH-01 return-list contract):
    returns (problems, notes); exact strings and order preserved,
    currency-changed block last."""
    problems = []
    notes = []
    # Round-25 F25-PERF-04: the prose numbers inside the recorded segments must
    # agree with each other - rep-list minima/maxima vs the quoted minima and
    # worst-of-reps, the fresh segment medians+ranges shape, and the counts
    # sentence vs the pinned name lists (the gate previously parsed none of it).
    _set_lists = _rep_lists(perf, r"SetTheme reps recorded at [^:]+:")
    _pumped_lists = _rep_lists(perf, r"pumped reps recorded at [^:]+:")
    for _lbl, _lists in (("SetTheme reps", _set_lists), ("pumped reps", _pumped_lists)):
        if _lists is None or any(len(_d) != 5 for _d in _lists):
            problems.append(f"docs/PERF.md {_lbl} lists must parse as two 5-rep lists (round-25 F25-PERF-04): {_lists}")
    _minima_m = re.search(r"SetTheme-only minima vs the \d+ ms sub-budget: Light->Dark ([\d.]+) ms, Dark->Light ([\d.]+) ms", perf)
    if not _minima_m:
        problems.append("docs/PERF.md SetTheme-only minima segment missing (round-25 F25-PERF-04)")
    elif _set_lists is not None and len(_set_lists) == 2:
        _mins = [float(_minima_m.group(1)), float(_minima_m.group(2))]
        _calc = [min(_d) for _d in _set_lists]
        if _calc != _mins:
            problems.append(f"docs/PERF.md SetTheme-only minima drift vs the rep lists (round-25 F25-PERF-04): quoted {_mins}, lists give {_calc}")
    _worst_m = re.search(r"worst-of-reps recorded at [^:]+: Light->Dark ([\d.]+) ms, Dark->Light ([\d.]+) ms", perf)
    if not _worst_m:
        problems.append("docs/PERF.md worst-of-reps segment missing (round-25 F25-PERF-04)")
    elif _pumped_lists is not None and len(_pumped_lists) == 2:
        _worsts = [float(_worst_m.group(1)), float(_worst_m.group(2))]
        _calc_w = [max(_d) for _d in _pumped_lists]
        if _calc_w != _worsts:
            problems.append(f"docs/PERF.md worst-of-reps drift vs the pumped rep lists (round-25 F25-PERF-04): quoted {_worsts}, lists give {_calc_w}")
    if not re.search(r"first window in a fresh process \(report only\): icons [\d.]+ ms, theme [\d.]+ ms, show [\d.]+ ms, total [\d.]+ ms \(3-spawn ranges: icons [\d.]+ ms, theme [\d.]+ ms, show [\d.]+ ms, total [\d.]+ ms,", perf):
        problems.append("docs/PERF.md fresh-process segment lacks the medians+ranges shape (round-25 F25-PERF-04)")
    # Round-27 F27-PERF-01: exactly-one anchored counts sentence (same shape as
    # the recorder's in tools/perf_rerecord.py); _cnt_m stays None on 0 or 2+
    # matches so the drift problem below fires either way.
    _cnt_all = list(re.finditer(perf_consts.COUNTS_RE, perf))
    _cnt_m = _cnt_all[0] if len(_cnt_all) == 1 else None
    _exp_counts = (_pinned_name_count(".github/test-names/test-results-net10.txt"),
                   _pinned_name_count(".github/test-names/test-results-logic.txt"))
    if not _cnt_m or _exp_counts[0] is None or _exp_counts[1] is None or (int(_cnt_m.group(1)), int(_cnt_m.group(2))) != _exp_counts:
        problems.append(f"docs/PERF.md test-count sentence drift (round-25 F25-PERF-04): quoted {(_cnt_m.groups() if _cnt_m else None)}, pinned name lists give {_exp_counts}")
    _run_all = list(re.finditer(perf_consts.RUN_RE, perf[:4000]))
    _run_m = _run_all[0] if len(_run_all) == 1 else None
    if len(_run_all) > 1:
        problems.append(f"docs/PERF.md run citation must match exactly once in the opening (round-28 F28-PERF-06): found {len(_run_all)}")
    _perf_decision = _perf_verify_decision(os.environ, shutil.which("gh") is not None)
    if _run_m and _perf_decision == "skip-waived":
        notes.append("note: PERF run verification skipped by CRYSTAL_SKIP_PERF_VERIFY=1 waiver (F16-PM-09) - the cited run/commit pair is taken on trust")
    elif _run_m and _perf_decision == "skip-no-gh":
        notes.append("note: PERF run verification skipped - gh is not on PATH locally (F16-PM-09); CI verifies the cited run/headSha pair, and CRYSTAL_VERIFY_PERF_RUN=1 verifies locally once gh is available")
    elif _run_m and _perf_decision == "fail-no-gh":
        problems.append("docs/PERF.md cites a run that cannot be verified: gh is required to probe the run/headSha pair, or set CRYSTAL_SKIP_PERF_VERIFY=1 to waive explicitly (F16-PM-09)")
    if _run_m and _perf_decision == "verify":
        _gh_args = ["gh", "run", "view", _run_m.group(1), "--json", "databaseId,headSha,workflowName,jobs"]
        _repo_slug = os.environ.get("GITHUB_REPOSITORY") or None
        if not _repo_slug:
            _remote = subprocess.run(["git", "remote", "get-url", "origin"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
            _slug_m = re.search(r"github\.com[:/]([^/\s]+)/([^/\s]+?)(?:\.git)?$", _remote.stdout.strip())
            if _slug_m:
                _repo_slug = f"{_slug_m.group(1)}/{_slug_m.group(2)}"
        if _repo_slug:
            _gh_args += ["--repo", _repo_slug]
        _gh = subprocess.run(_gh_args, cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        _gh_ok = False
        if _gh.returncode == 0:
            try:
                _gh_data = json.loads(_gh.stdout)
                _test_jobs = [j for j in (_gh_data.get("jobs") or []) if str(j.get("name", "")).startswith("Test (")]
                _gh_ok = (_gh_data.get("databaseId") == int(_run_m.group(1))
                          and str(_gh_data.get("headSha", "")).startswith(recorded)
                          and "CI" in str(_gh_data.get("workflowName", ""))
                          and len(_test_jobs) >= 1
                          and all(str(j.get("conclusion", "")).lower() == "success" for j in _test_jobs))
            except ValueError:
                _gh_ok = False
        if not _gh_ok:
            problems.append(f"docs/PERF.md cites run {_run_m.group(1)} at commit {recorded}, but gh cannot verify that run/headSha/workflowName/Test-jobs (F15-PM-11; the per-leg Test jobs of the cited run must be green since round-21 F21-PERF-04 - the workflow conclusion itself is red by design on harvest runs): {(_gh.stderr or _gh.stdout).strip()[:200]}")
    if changed:
        problems.append("docs/PERF.md performance table predates measurement-input changes since the recording commit:")
        for line in changed[:10]:
            problems.append(f"  {line}")
        problems.append("re-record the table from the latest CI run's startup-perf summaries (see docs/PERF.md and docs/RELEASE.md)")
    return problems, notes


def _perf_currency_problems(perf) -> tuple[list, list]:
    """Recording citation + diff currency (round-25 F25-ARCH-02 split of
    _perf_problems; round-26 F26-ARCH-02: the CI-range tripped check and the
    recorded-segment/rep/run-verification tail are _perf_ci_problems and
    _perf_rep_problems; round-27 F27-ARCH-01 return-list contract): returns
    (problems, notes); check() prints the notes before the problems."""
    problems = []
    notes = []
    # PERF.md must cite the CI run and commit its table was recorded from (round-9 F9-PERF-01),
    # and the citation must be current (round-11 F11-PERF-01, widened in round 12 F12-PERF-02):
    # if any MEASUREMENT INPUT changed since the recording commit — library sources, the test
    # projects compiling into the measured legs, csprojs beyond the <Version> line, or the CI
    # test/coverage step lines — the recorded numbers describe a measurement system that no
    # longer exists, even when src/Crystal.UI itself is untouched. The Budgets column must
    # also agree with the test constants. Requires a full-history checkout (CI uses
    # fetch-depth: 0 at both --check call sites).
    _run_cites = list(re.finditer(perf_consts.RUN_RE, perf[:4000]))
    if not _run_cites:
        problems.append("docs/PERF.md does not cite the CI run its performance table was recorded from")
    elif len(_run_cites) != 1:
        problems.append(f"docs/PERF.md run citation must match exactly once in the opening (round-28 F28-PERF-06): found {len(_run_cites)}")
    _commit_cites = list(re.finditer(perf_consts.COMMIT_RE, perf[:4000]))
    if len(_commit_cites) != 1:
        problems.append("docs/PERF.md does not cite the recording commit next to the run id" if not _commit_cites else f"docs/PERF.md commit citation must match exactly once in the opening (round-28 F28-PERF-06): found {len(_commit_cites)}")
    else:
        recorded = _commit_cites[0].group(1)
        verified = subprocess.run(["git", "rev-parse", "--verify", recorded + "^{commit}"],
                                  cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if verified.returncode != 0:
            problems.append(f"docs/PERF.md records commit {recorded}, which is not in this checkout's history (full history required)")
        else:
            changed = []
            for name in _diff_names(recorded):
                if name in ("Directory.Build.props", "global.json", "nuget.config",
                            "tests/Crystal.UI.Tests/xunit.runner.json",
                            "tests/Crystal.UI.LogicTests/coverlet.runsettings"):
                    # Build/restore/test-runner inputs: they change what is built and
                    # measured even though no measured source changed (F13-PERF-01);
                    # the root nuget.config has counted since round-20 F20-PERF-06.
                    changed.append(name)
                elif name.endswith("packages.lock.json"):
                    changed.append(name)
                # Demo and the clash sample compile into the measured test process
                # (ProjectReferences in the Tests csproj), so their sources count as
                # measurement inputs too (round-20 F20-PERF-06).
                elif name.startswith(("src/Crystal.UI/", "src/Crystal.UI.Demo/",
                                       "samples/CrystalClashRevitDemo/",
                                       "tests/Crystal.UI.Tests/",
                                       "tests/Crystal.UI.TemplateHost/",
                                       "tests/Crystal.UI.LogicTests/",
                                       "tests/Crystal.UI.LogicCore/",
                                       "tests/Crystal.UI.FreshProbe/")):
                    if (name.endswith((".cs", ".xaml", ".resx"))
                            or "/Themes/Resources/" in name
                            or name.endswith((".props", ".targets"))):
                        if not _pin_only_changed(recorded, name):
                            changed.append(name)
                    elif name.endswith(".csproj") and not _pin_only_changed(recorded, name):
                        changed.append(name)
            changed.extend(_perf_ci_problems(recorded))
            if perf.count("first-ever HighContrast") != 1:
                problems.append(f"docs/PERF.md recording line carries {perf.count('first-ever HighContrast')} first-ever HighContrast segments, expected exactly 1 (round-21 F21-PERF-01): the recorder replaces the segment, it never appends beside it")
            if perf.count("Allocation probe spreads at") != 1:
                problems.append(f"docs/PERF.md allocation-spread segments: {perf.count('Allocation probe spreads at')}, expected exactly 1 (round-22 F22-PERF-01): the recorder replaces the segment, it never appends")
            if perf.count("Warm `PackIcon.Search` min-of-3") != 1:
                problems.append(f"docs/PERF.md warm-search segments: {perf.count('Warm `PackIcon.Search` min-of-3')}, expected exactly 1 (round-22 F22-PERF-01): the recorder replaces the segment, it never appends")
            if perf.count("One 144-DPI resize rep") != 1:
                problems.append(f"docs/PERF.md 144-DPI segments: {perf.count('One 144-DPI resize rep')}, expected exactly 1 (round-23 F23-PERF-03): the recorder replaces the segment, it never appends")
            if perf.count("SetTheme reps recorded at") != 1:
                problems.append(f"docs/PERF.md SetTheme-reps segments: {perf.count('SetTheme reps recorded at')}, expected exactly 1 (round-23 F23-PERF-01): the recorder replaces the segment, it never appends")
            if perf.count("pumped reps recorded at") != 1:
                problems.append(f"docs/PERF.md pumped-reps segments: {perf.count('pumped reps recorded at')}, expected exactly 1 (round-23 F23-PERF-01): the recorder replaces the segment, it never appends")
            if perf.count("first window in a fresh process") != 1:
                problems.append(f"docs/PERF.md fresh-process segments: {perf.count('first window in a fresh process')}, expected exactly 1 (round-23 F23-PERF-02): the recorder replaces the segment, it never appends")
            _rep_problems, _rep_notes = _perf_rep_problems(perf, recorded, changed)
            problems.extend(_rep_problems)
            notes.extend(_rep_notes)
    return problems, notes


def _perf_cell_ints(perf, marker):
    rows = [line for line in perf.splitlines() if line.strip().startswith("|") and marker in line]
    if len(rows) != 1:
        return []
    cells = rows[0].split("|")
    if len(cells) <= 3:
        return []
    return [int(x) for x in re.findall(r"\d+", cells[3])]


def _perf_lists2(perf, label_pat):
    _m = re.search(label_pat + r" Light->Dark \[([^\]]+)\] ms, Dark->Light \[([^\]]+)\] ms", perf)
    return [[float(v) for v in _g.split(', ')] for _g in _m.groups()] if _m else None


def _perf_ms_budget_problems(perf, _budget_const) -> list:
    """Millisecond budget table vs test constants, treeview absent ceiling
    and the SetTheme-only sub-budget anchor (round-27 F27-ARCH-02 split of
    _perf_budget_problems; exact strings and order preserved)."""
    problems = []
    for _label, _const_name, _marker in [
        ("icons budget", "IconBudgetMs", "Icons.json` parsed"),
        ("card creation budget", "CardCreationBudgetMs", "constructed + first rendered"),
        ("card resize budget", "CardResizeBudgetMs", "50 `Card`s resized"),
        ("theme switch budget", "ThemeSwitchBudgetMs", "Theme switch Light"),
        ("geometry re-parse budget", "FirstGeometryBudgetMs", "geometry re-parse,"),
        ("show-window budget", "ShowWindowBudgetMs", "Show + render tick"),
        ("treeview settle budget", "TreeViewCharterMs", "610-node tree, armed/quiescent"),
        ("full icon set budget", "FullIconSetBudgetMs", "Full icon set materialized"),
        ("icon search budget", "IconSearchFirstCallBudgetMs", "PackIcon.Search` first call"),
        ("treeview cascade budget", "TreeViewCascadeBudgetMs", "TreeView checkbox cascade on realized tree"),
    ]:
        _expected = _budget_const(_const_name)
        _cell = _perf_cell_ints(perf, _marker)
        if _expected is None or not _cell or _cell[0] != _expected:
            problems.append(f"docs/PERF.md {_label} drift: StartupPerformanceTests.{_const_name}={_expected}, PERF table={_cell[:1] or None} — keep the table and the test constants in sync")

    _tree_absent = _budget_const("TreeViewAbsentBudgetMs")
    _tree_cell = _perf_cell_ints(perf, "610-node tree, armed/quiescent")
    if _tree_absent is None or len(_tree_cell) < 2 or _tree_cell[1] != _tree_absent:
        problems.append(f"docs/PERF.md treeview absent ceiling drift: StartupPerformanceTests.TreeViewAbsentBudgetMs={_tree_absent}, PERF table cell={_tree_cell or None} \u2014 keep the table and the test constants in sync (round-17 F17-PERF-03)")

    # Round-14 additions (F14-PERF-01/F14-PERF-04): the SetTheme-only sub-budget and the
    # allocation budgets must be quoted in PERF.md so constants and doc cannot drift apart.
    _sub_budget = _budget_const("ThemeSwitchSetThemeBudgetMs")
    _sub_budget_anchored = _sub_budget is not None and any(
        f"SetTheme-only minima vs the {_sub_budget} ms sub-budget" in _line for _line in perf.splitlines())
    if _sub_budget is None or not _sub_budget_anchored:
        problems.append(f"docs/PERF.md theme-switch sub-budget drift: StartupPerformanceTests.ThemeSwitchSetThemeBudgetMs={_sub_budget}, PERF.md lacks the segment phrase 'SetTheme-only minima vs the {_sub_budget} ms sub-budget' - keep the table and the test constants in sync")
    return problems


def _perf_alloc_budget_problems(perf, _budget_const) -> list:
    """Allocation budget rows vs test constants (round-27 F27-ARCH-02 split
    of _perf_budget_problems; exact strings and order preserved)."""
    problems = []
    for _alloc_label, _alloc_const, _alloc_marker in [
        ("icons", "IconAllocBudgetMb", "Icons parse"),
        ("theme", "ThemeAllocBudgetMb", "Theme build (cache cleared)"),
        ("theme dark", "ThemeAllocBudgetMb", "Theme build Dark (cache cleared)"),
        ("theme highcontrast", "ThemeAllocBudgetMb", "Theme build HighContrast (cache cleared)"),
        ("cards", "CardsAllocBudgetMb", "50 Cards create+resize"),
        ("theme switch", "ThemeSwitchAllocBudgetMb", "Theme switch (one warm SetTheme"),
    ]:
        _alloc = _budget_const(_alloc_const)
        _alloc_rows = [line for line in perf.splitlines() if line.strip().startswith("|") and _alloc_marker in line]
        _alloc_row = _alloc_rows[0] if len(_alloc_rows) == 1 else ""
        _alloc_cells = _alloc_row.split("|")
        _alloc_budget_m = re.search(r"\d+", _alloc_cells[3]) if len(_alloc_cells) > 3 else None
        if _alloc is None or not _alloc_budget_m or int(_alloc_budget_m.group(0)) != _alloc:
            problems.append(f"docs/PERF.md {_alloc_label} allocation budget drift: StartupPerformanceTests.{_alloc_const}={_alloc}, PERF allocation row budget={_alloc_budget_m.group(0) if _alloc_budget_m else None} - keep the table and the test constants in sync (F16-PERF-02: row-anchored, not substring-anywhere)")

    return problems


def _perf_window_problems(perf, _perf_tests, _budget_const):
    """Theme budget, icon-index budget and the window share/ceiling the table
    quotes (round-27 F27-ARCH-02 split of _perf_budget_problems): returns
    (problems, (_theme_budgets, _ceilings, _window_share)) for the fresh and
    headroom sub-phases; exact strings and order preserved."""
    problems = []
    try:
        _theme_budget = perf_consts.property_budget_const(_perf_tests, "ThemeBudgetMs")
    except perf_consts.PerfConstError:
        _theme_budget = None
    _theme_row = _single_matching_line(perf, "control styles built")
    _theme_cell_m = re.search(r"\| (\d+) ms \|", _theme_row)
    _theme_perf = [int(_theme_cell_m.group(1))] if _theme_cell_m else []
    if _theme_perf != ([_theme_budget] if _theme_budget is not None else []):
        problems.append(f"docs/PERF.md theme budget drift: StartupPerformanceTests.ThemeBudgetMs={(_theme_budget,) if _theme_budget is not None else None}, PERF table={_theme_perf[:2] or None} — keep the table and the test constants in sync")

    # Icon-index memory budget and the window share/ceiling the table quotes
    # (F13-PERF-02): the list above covered the millisecond constants only.
    _icon_chars = _budget_const("IconCharsBudget")
    _icons_row_line = _single_matching_line(perf, "Icons.json` parsed")
    if _icon_chars is None or f"< {_icon_chars / 1_000_000:.1f}M chars" not in _icons_row_line:
        problems.append(f"docs/PERF.md icon-index budget drift: StartupPerformanceTests.IconCharsBudget={_icon_chars}, PERF icons row lacks '< {_icon_chars / 1_000_000:.1f}M chars' - keep the table and the test constants in sync")

    _window_share = _budget_const("WindowShareOfTheme")
    _window_row = _single_matching_line(perf, "created and templated")
    _share_m = re.search(r"< theme/(\d+)", _window_row)
    _ceiling_m = re.search(r"ThemeBudget/(\d+) absolute \((\d+) ms\)", _window_row)
    _theme_budgets = [_theme_budget] if _theme_budget is not None else []
    try:
        _divisor = perf_consts.window_ceiling_divisor(_perf_tests)
    except perf_consts.PerfConstError:
        _divisor = None
    _ceilings = [b // _divisor for b in _theme_budgets] if _divisor else []
    if (_window_share is None or not _share_m or int(_share_m.group(1)) != _window_share
            or not _ceiling_m or _divisor is None or int(_ceiling_m.group(1)) != _divisor
            or [int(_ceiling_m.group(2))] != _ceilings):
        problems.append(f"docs/PERF.md window budget drift: StartupPerformanceTests.WindowShareOfTheme={_window_share}, PERF table share/ceiling={_share_m.groups() if _share_m else None}/{_ceiling_m.groups() if _ceiling_m else None}, expected ceilings {_ceilings} \u2014 keep the table and the test constants in sync")

    try:
        _tree_total, _tree_realized = perf_consts.tree_shape(_perf_tests)
        _floor_ms = perf_consts.window_floor_ms(_perf_tests)
    except perf_consts.PerfConstError:
        problems.append("docs/PERF.md tree-shape/window-floor drift: StartupPerformanceTests builder bounds or window floor unparseable (round-28 F28-PERF-09)")
    else:
        if f"{_tree_total}-node tree" not in perf or f"{_tree_realized} realized nodes" not in perf:
            problems.append(f"docs/PERF.md tree-shape drift: builders in StartupPerformanceTests give {_tree_total}-node trees with {_tree_realized} realized nodes per root, PERF.md quotes mismatch (round-28 F28-PERF-09) - keep the table labels in sync")
        if f"{_floor_ms:g} ms floor" not in perf:
            problems.append(f"docs/PERF.md window floor drift: StartupPerformanceTests window floor is {_floor_ms:g} ms, PERF.md lacks '{_floor_ms:g} ms floor' (round-28 F28-PERF-09)")

    return problems, (_theme_budgets, _ceilings, _window_share)


def _perf_fresh_problems(perf, _budget_const, _theme_budgets) -> list:
    """Fresh-process budgets/watch token/pumped minima/Dark-HC recording line
    (round-27 F27-ARCH-02 split of _perf_budget_problems; exact strings and
    order preserved)."""
    problems = []
    # Round-26 F26-PERF-01/02/03: fresh budgets bind both PERF quotes and the
    # recorded medians/ranges; the watch token recomputes from the rep lists;
    # pumped table minima and recording-line Dark/HC values cross-check.
    _fresh_path = ROOT / "tests" / "Crystal.UI.Tests" / "FreshProcessProbeTests.cs"
    _fresh_src = _fresh_path.read_text(encoding="utf-8-sig") if _fresh_path.exists() else ""
    _fresh_budgets = []
    for _fname in ("FreshIconsBudgetMs", "FreshThemeBudgetMs", "FreshShowBudgetMs", "FreshTotalBudgetMs"):
        try:
            _fresh_budgets.append(perf_consts.budget_const(_fresh_src, _fname))
        except perf_consts.PerfConstError:
            _fresh_budgets.append(None)
    if any(_b is None for _b in _fresh_budgets):
        problems.append(f"docs/PERF.md fresh-budget drift: FreshProcessProbeTests constants unparseable ({_fresh_budgets}) - keep them in sync (round-26 F26-PERF-01)")
    else:
        _fquote = f"icons {_fresh_budgets[0]} ms, theme {_fresh_budgets[1]} ms, show {_fresh_budgets[2]} ms, total {_fresh_budgets[3]} ms"
        # Round-27 F27-PERF-04: anchored - exactly one quote in the opening
        # caveat (before the Budgets heading) and one in the Budgets section,
        # so a duplicated quote elsewhere cannot mask a missing canonical one.
        _head, _, _tail = perf.partition("## Budgets")
        _budgets_tail = _tail.split("\n## ", 1)[0] if _tail else ""
        if _head.count(_fquote) != 1 or _budgets_tail.count(_fquote) != 1:
            problems.append(f"docs/PERF.md fresh-budget quotes drift: expected one anchored quote in the opening caveat and one in the Budgets bullet carrying '{_fquote}', found opening={_head.count(_fquote)}, budgets={_budgets_tail.count(_fquote)} (round-27 F27-PERF-04)")
        _fresh_m = re.search(r"first window in a fresh process \(report only\): icons ([\d.]+) ms, theme ([\d.]+) ms, show ([\d.]+) ms, total ([\d.]+) ms \(3-spawn ranges: icons ([\d.]+) ms, theme ([\d.]+) ms, show ([\d.]+) ms, total ([\d.]+) ms,", perf)
        if _fresh_m:
            _meds = [float(_fresh_m.group(i)) for i in range(1, 5)]
            _rngs = [float(_fresh_m.group(i)) for i in range(5, 9)]
            if any(_meds[i] >= _fresh_budgets[i] for i in range(4)) or any(_rngs[i] > _fresh_budgets[i] for i in range(4)):
                problems.append(f"docs/PERF.md fresh medians/ranges vs Fresh*BudgetMs: medians {_meds}, ranges {_rngs}, budgets {_fresh_budgets} (round-26 F26-PERF-01)")
    _set2 = _perf_lists2(perf, r"SetTheme reps recorded at [^:]+:")
    _pumped2 = _perf_lists2(perf, r"pumped reps recorded at [^:]+:")
    _sub2 = _budget_const("ThemeSwitchSetThemeBudgetMs")
    _sw2 = _budget_const("ThemeSwitchBudgetMs")
    if _set2 and _pumped2 and _sub2 and _sw2:
        _raised = any(sum(1 for _v in _d if _v >= _sub2) >= 2 for _d in _set2) or any(min(_d) > 0.9 * _sw2 for _d in _pumped2)
        # Round-27 F27-PERF-05: parse the full token incl. the escalation suffix
        # and require the suffix iff this and the previous recording both raised.
        _watch_all = list(re.finditer(perf_consts.WATCH_RE, perf))
        _watch_m = _watch_all[0] if len(_watch_all) == 1 else None
        _watch_token = _watch_m.group(1) if _watch_m else None
        _watch_base = "watch: raised" if (_watch_token or "").startswith("watch: raised") else "watch: clear"
        if len(_watch_all) != 1:
            problems.append(f"docs/PERF.md watch token must match exactly once in the durable-state segment (round-28 F28-PERF-06): found {len(_watch_all)}")
        elif _watch_base != ("watch: raised" if _raised else "watch: clear"):
            problems.append(f"docs/PERF.md watch token drift: segment carries {_watch_token!r}, rep lists recompute {'raised' if _raised else 'clear'} (round-26 F26-PERF-02)")
        elif _raised:
            _prev_token = None
            _rec_all = list(re.finditer(perf_consts.COMMIT_RE, perf[:4000]))
            _rec_m = _rec_all[0] if len(_rec_all) == 1 else None
            if _rec_m:
                _prev = subprocess.run(["git", "show", f"{_rec_m.group(1)}:docs/PERF.md"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
                if _prev.returncode == 0:
                    _pm = re.search(r"durable state round-25 F25-PERF-01: (watch: raised|watch: clear)", _prev.stdout)
                    _prev_token = _pm.group(1) if _pm else None
            if _prev_token is None:
                problems.append("docs/PERF.md watch escalation suffix unverifiable: previous recording segment unreadable via git show (round-27 F27-PERF-05)")
            elif (_watch_token != "watch: raised") != (_prev_token == "watch: raised"):
                problems.append(f"docs/PERF.md watch escalation suffix drift: segment carries {_watch_token!r}, previous recording {_prev_token!r} (round-27 F27-PERF-05)")
        _trow = [line for line in perf.splitlines() if line.strip().startswith("|") and "Theme switch Light" in line]
        _tcells = _trow[0].split("|") if len(_trow) == 1 else []
        _tvals = [float(x) for x in re.findall(r"[\d.]+", _tcells[2])] if len(_tcells) > 2 else []
        _pmins = [min(_d) for _d in _pumped2]
        if _tvals != _pmins:
            problems.append(f"docs/PERF.md pumped table minima drift: table {_tvals}, pumped lists give {_pmins} (round-26 F26-PERF-03)")
    _dark_m = re.search(r"Dark theme builds recorded ([\d.]+) ms and HighContrast ([\d.]+) ms on net10\.0-windows against the same per-variant budget", perf)
    if not _dark_m:
        problems.append("docs/PERF.md recording-line Dark/HC values missing (round-26 F26-PERF-03)")
    elif _theme_budgets and (float(_dark_m.group(1)) >= _theme_budgets[0] or float(_dark_m.group(2)) >= _theme_budgets[0]):
        problems.append(f"docs/PERF.md recording-line Dark/HC builds {_dark_m.groups()} not under ThemeBudgetMs={_theme_budgets[0]} (round-26 F26-PERF-03)")
    return problems

def _perf_floor_problems(perf) -> list:
    """Coverage floors + margin honesty (round-25 F25-ARCH-02 split;
    round-27 F27-ARCH-01 return-list contract)."""
    problems = []
    # Coverage floors quoted in PERF.md must equal the gates step's $floors (F13-PERF-01):
    # the harvest carve-out exempts floors edits from the currency guard, so without this
    # agreement a lowered floor would leave the PERF paragraph silently stale.
    _ci_text = (ROOT / ".github" / "workflows" / "ci.yml").read_text(encoding="utf-8-sig")
    _floors_m = re.search(r"\$floors = @\{ 'net10' = ([\d.]+) \}", _ci_text)
    _floor_head, _floor_sep, _floor_tail = perf.partition("## Test coverage floors")
    _floor_section = _floor_tail.split("\n## ", 1)[0] if _floor_sep else ""
    _floors_quoted = re.findall(r"raised to ([\d.]+) %", _floor_section)
    _floor_str = f"{float(_floors_m.group(1)) * 100:.1f}" if _floors_m else None
    if (not _floors_m or not _floors_quoted
            or _floor_section.count(f"raised to {_floor_str} %") != 1
            or [_floor_str] != [_floors_quoted[-1]]):
        problems.append(f"docs/PERF.md coverage-floor drift: ci.yml $floors={_floors_m.groups() if _floors_m else None}, PERF paragraph quotes {_floors_quoted[-1] if _floors_quoted else None} \u2014 keep them in sync")

    # Margin honesty (round-18 F18-PERF-02): floors must sit within five points under the
    # recorded coverage quoted in the same paragraph, or the gate tolerates a silent
    # multi-point coverage regression. Round-27 F27-PERF-01: the recording sentence is
    # the single anchored coverage+branch shape below (byte-identical to the
    # recorder's pattern in tools/perf_rerecord.py); the paragraph's historical
    # 1.10.0 quote has a different shape and is never margin-checked or rewritten.
    _cov_rec = list(re.finditer(perf_consts.COVERAGE_RE, perf))
    if len(_cov_rec) != 1 or not _floors_m:
        problems.append(f"docs/PERF.md recorded coverage sentence must match exactly once (round-27 F27-PERF-01): found {len(_cov_rec)} - keep the recording sentence in the anchored coverage+branch shape next to the floors paragraph")
    else:
        _margin_error = _coverage_floor_margin_error(
            [float(_floors_m.group(1)) * 100],
            [float(_cov_rec[0].group(1))])
        if _margin_error is not None:
            problems.append(f"docs/PERF.md coverage-floor margin drift: {_margin_error}")

    # Round-28 F28-QA-08: the floors hashtables parse exactly once each; a second leg in
    # ci.yml must fail here instead of being silently ignored by the single-match reads.
    if len(re.findall(r"\$floors = @\{", _ci_text)) != 1 or len(re.findall(r"\$branchFloors = @\{", _ci_text)) != 1:
        problems.append("docs/PERF.md coverage-floor drift: ci.yml $floors/$branchFloors hashtables must parse exactly once each (round-28 F28-QA-08) - the gate is single-leg (net10) by design")
    # Round-26 F26-QA-05: the branch floor is margin-checked against the transcribed
    # branch recording exactly like the line floor above (same anchored sentence).
    _branch_m = re.search(r"\$branchFloors = @\{ net10 = ([\d.]+) \}", _ci_text)
    if not _branch_m or len(_cov_rec) != 1:
        problems.append("docs/PERF.md branch-coverage recording missing or ci.yml branch floor unparseable (round-26 F26-QA-05): transcribe the recording branch rate next to the line recording")
    else:
        _berr = _coverage_floor_margin_error(
            [float(_branch_m.group(1)) * 100],
            [float(_cov_rec[0].group(2))])
        if _berr is not None:
            problems.append(f"docs/PERF.md branch-coverage floor margin drift: {_berr}")
    _vb_root = ROOT / "tests" / "Crystal.UI.Tests" / "VisualBaselines"
    _scene_count = len(list(_vb_root.glob("*.png"))) if _vb_root.is_dir() else -1
    _non_scene_count = (sum(len(list(_d.glob("*.png"))) for _d in _vb_root.iterdir() if _d.is_dir() and _d.name != "net10") if _vb_root.is_dir() else -1)
    for _code in _golden_topology_problems(perf, _scene_count, _non_scene_count):
        problems.append(f"docs/PERF.md golden-topology drift (F21-DOCS-01): {_code} - the intro sentence must quote the enumerated counts ({_scene_count} scene, {_non_scene_count} non-scene per set) from tests/Crystal.UI.Tests/VisualBaselines")

    # Round-27 F27-PERF-06: source-derivable Assembly-size literals are gate-bound
    # (Icons.json bytes/keys and font bytes from the files themselves, the snapshot
    # cache cap from its constant); the dll total and satellite size stay labeled
    # hand-maintained approximations in the section text.
    _icons_path = ROOT / "src" / "Crystal.UI" / "Themes" / "Resources" / "Icons.json"
    _asm_m = re.search(r"`Icons\.json` ([\d.]+) MB \((\d+) icons\) and the fonts \(Inter, Comfortaa,\s+Geist Mono\) ([\d.]+) MB", perf)
    if not _asm_m or not _icons_path.is_file():
        problems.append("docs/PERF.md Assembly-size Icons/fonts figures missing or Icons.json unavailable (round-27 F27-PERF-06)")
    else:
        _icons_mb = f"{_icons_path.stat().st_size / 1e6:.2f}"
        _icons_keys = len(json.loads(_icons_path.read_text(encoding="utf-8-sig")))
        _fonts_mb = f"{sum(_f.stat().st_size for _f in _icons_path.parent.glob(chr(42) + ".ttf")) / 1e6:.2f}"
        if (_asm_m.group(1), int(_asm_m.group(2)), _asm_m.group(3)) != (_icons_mb, _icons_keys, _fonts_mb):
            problems.append(f"docs/PERF.md Assembly-size drift (round-27 F27-PERF-06): quoted Icons {_asm_m.group(1)} MB ({_asm_m.group(2)} icons), fonts {_asm_m.group(3)} MB; sources give Icons {_icons_mb} MB ({_icons_keys} icons), fonts {_fonts_mb} MB")
    _cache_all = re.findall(r"\(hit-refresh, (\d+) entries\)", perf)
    _cache_q = _cache_all[0] if len(_cache_all) == 1 else None
    _cache_src = (ROOT / "src" / "Crystal.UI" / "Theming" / "SharedResourceDictionary.cs").read_text(encoding="utf-8-sig") if (ROOT / "src" / "Crystal.UI" / "Theming" / "SharedResourceDictionary.cs").is_file() else ""
    _cache_c = re.search(r"MaxCachedSnapshots = (\d+)", _cache_src)
    if not _cache_q or not _cache_c or _cache_q != _cache_c.group(1):
        problems.append(f"docs/PERF.md snapshot-cache entry count drift (round-27 F27-PERF-06): quoted {_cache_all}, MaxCachedSnapshots constant {_cache_c.group(1) if _cache_c else None}")
    return problems


def _perf_table_row(perf, marker):
    """The single table row carrying marker, split on pipes (round-28 F28-ARCH-02 extraction)."""
    rows = [line.split("|") for line in perf.splitlines()
            if line.strip().startswith("|") and marker in line]
    return rows[0] if len(rows) == 1 else []


def _perf_table_timings(perf, marker):
    """Timing numbers from the single marker row (round-28 F28-ARCH-02 extraction)."""
    cells = _perf_table_row(perf, marker)
    return [float(x) for x in re.findall(r"\d+\.\d+|\d+", " ".join(cells[2:3]))] if len(cells) > 3 else []


def _perf_headroom_problems(perf, _budget_const, _theme_budgets, _ceilings, _window_share) -> list:
    """Headroom recomputation (round-25 F25-ARCH-02 split; round-27 F27-ARCH-01
    return-list contract)."""
    problems = []
    # Headroom column recomputation (F13-PERF-02): every printed headroom must reproduce
    # from the table's own printed timings and budgets (tightest leg wins; the window row
    # binds at min(theme/share, ceiling/2) per leg, not at the absolute ceiling alone).
    _row = lambda marker: _perf_table_row(perf, marker)
    _timings = lambda marker: _perf_table_timings(perf, marker)

    def _check_headroom(label, marker, recomputed):
        if recomputed < 1.0:
            problems.append(f"docs/PERF.md {label} headroom recomputes to {recomputed:.1f} from the table's own timings (over budget): a failed or over-budget run must never become the recording (round-21 F21-PERF-04)")
            return False
        cells = _row(marker)
        found = re.search(r"([\d.]+)\u00d7", cells[4]) if len(cells) > 4 else None
        printed = found.group(1) if found else None
        if printed is None or f"{recomputed:.1f}" != printed:
            problems.append(f"docs/PERF.md {label} headroom drift: printed {printed}, recomputed {recomputed:.1f} from the table's own timings \u2014 recompute the Headroom column, do not hand-write it")
            return False
        return True

    _icons_budget = _budget_const("IconBudgetMs")
    _icons_vals = _timings("Icons.json` parsed")
    if (_icons_budget is None or not _icons_vals
            or not _check_headroom("icons", "Icons.json` parsed", _icons_budget / max(_icons_vals))):
        pass

    _theme_timings = _timings("control styles built")
    if len(_theme_timings) == 1 and len(_theme_budgets) == 1:
        if not _check_headroom("theme", "control styles built",
                               min(b / t for b, t in zip(_theme_budgets, _theme_timings))):
            pass
    else:
        problems.append(f"docs/PERF.md theme headroom cannot be recomputed: timings={_theme_timings or None}, budgets={_theme_budgets or None} (F15-PM-11) - a skipped headroom check is a failed check")

    _window_timings = _timings("created and templated")
    if len(_window_timings) == 1 and len(_theme_timings) == 1 and _window_share:
        _binding = min(min(t / _window_share, c / 2) / w
                       for t, c, w in zip(_theme_timings, _ceilings, _window_timings))
        if not _check_headroom("window", "created and templated", _binding):
            pass
    else:
        problems.append(f"docs/PERF.md window headroom cannot be recomputed: theme timings={_theme_timings or None}, window timings={_window_timings or None}, share={_window_share} (F15-PM-11) - a skipped headroom check is a failed check")

    for _label, _marker, _const in [
        ("card creation", "constructed + first rendered", "CardCreationBudgetMs"),
        ("card resize", "50 `Card`s resized", "CardResizeBudgetMs"),
        ("theme switch", "Theme switch Light", "ThemeSwitchBudgetMs"),
        ("geometry re-parse", "geometry re-parse,", "FirstGeometryBudgetMs"),
        ("show window", "Show + render tick", "ShowWindowBudgetMs"),
        ("treeview settle", "610-node tree, armed/quiescent", "TreeViewCharterMs"),
        ("full icon set", "Full icon set materialized", "FullIconSetBudgetMs"),
        ("icon search first call", "PackIcon.Search` first call", "IconSearchFirstCallBudgetMs"),
        ("treeview cascade", "TreeView checkbox cascade on realized tree", "TreeViewCascadeBudgetMs"),
    ]:
        _budget = _budget_const(_const)
        _vals = _timings(_marker)
        if _budget is None or not _vals:
            problems.append(f"docs/PERF.md {_label} drift: StartupPerformanceTests.{_const}={_budget}, PERF timings={_vals or None} \u2014 keep the table and the test constants in sync")
        elif not _check_headroom(_label, _marker, _budget / max(_vals)):
            pass

    # Allocation headrooms (round-16 F16-PERF-02): the alloc table Headroom column must
    # reproduce from its own printed MB values and budget cells (the single net10.0-windows leg).
    for _alloc_h_label, _alloc_h_const, _alloc_h_marker in [
        ("icons allocation", "IconAllocBudgetMb", "Icons parse"),
        ("theme allocation", "ThemeAllocBudgetMb", "Theme build (cache cleared)"),
        ("theme dark allocation", "ThemeAllocBudgetMb", "Theme build Dark (cache cleared)"),
        ("theme highcontrast allocation", "ThemeAllocBudgetMb", "Theme build HighContrast (cache cleared)"),
        ("cards allocation", "CardsAllocBudgetMb", "50 Cards create+resize"),
        ("theme switch allocation", "ThemeSwitchAllocBudgetMb", "Theme switch (one warm SetTheme"),
    ]:
        _alloc_h_budget = _budget_const(_alloc_h_const)
        _alloc_h_vals = _timings(_alloc_h_marker)
        if _alloc_h_budget is None or not _alloc_h_vals:
            problems.append(f"docs/PERF.md {_alloc_h_label} headroom cannot be recomputed: budget={_alloc_h_budget}, PERF values={_alloc_h_vals or None} (F16-PERF-02) - a skipped headroom check is a failed check")
        elif not _check_headroom(_alloc_h_label, _alloc_h_marker, _alloc_h_budget / max(_alloc_h_vals)):
            pass
    return problems

def _perf_budget_const(_perf_tests, name):
    """Pure anchored budget reader (round-28 F28-ARCH-02): the exactly-one
    const declaration value, or None on any parse failure; each sub-phase
    drift problem fires on the None instead of a closure mutating a list."""
    try:
        return perf_consts.budget_const(_perf_tests, name)
    except perf_consts.PerfConstError:
        return None


def _perf_problems() -> tuple[list, list]:
    """PERF.md recording citation, currency, budgets, floors, golden topology and
    headroom recomputation (round-23 F23-ARCH-01 phase extraction from check();
    round-25 F25-ARCH-02 split into currency/budget/floor/headroom sub-phases;
    round-27 F27-ARCH-01/02: every sub-phase returns its list and this phase
    returns (problems, notes) in the original order - exact strings and order
    preserved; check() prints the notes before the problems."""
    problems = []
    notes = []
    perf = (ROOT / "docs" / "PERF.md").read_text(encoding="utf-8-sig")
    _perf_tests = (ROOT / "tests" / "Crystal.UI.Tests" / "StartupPerformanceTests.cs").read_text(encoding="utf-8-sig")

    # Anchored to the const declaration itself (round-15 F15-PERF-04): a bare
    # "{name} = N" search also matches usages and locals, so a drifted or
    # duplicated constant could silently read the wrong number.
    _budget_const = lambda name: _perf_budget_const(_perf_tests, name)

    _currency_problems, notes = _perf_currency_problems(perf)
    problems.extend(_currency_problems)
    problems.extend(_perf_ms_budget_problems(perf, _budget_const))
    problems.extend(_perf_alloc_budget_problems(perf, _budget_const))
    _window_problems, (_theme_budgets, _ceilings, _window_share) = _perf_window_problems(perf, _perf_tests, _budget_const)
    problems.extend(_window_problems)
    problems.extend(_perf_fresh_problems(perf, _budget_const, _theme_budgets))
    problems.extend(_perf_floor_problems(perf))
    problems.extend(_perf_headroom_problems(perf, _budget_const, _theme_budgets, _ceilings, _window_share))
    return problems, notes
def _errata_key_problems(_version, _prev_tag, _removed_keys, _section, _heading_re) -> list:
    """Removed-theme-key errata naming + dead-token conditions (round-25 F25-ARCH-03 split)."""
    problems = []
    _errata_body = _subsection_body(_section, _heading_re)
    _removed_body = _subsection_body(_section, r"^###\s+Removed\b.*$")
    _notes_path = ROOT / "docs" / "releases" / f"{_version}.md"
    _notes_text = _notes_path.read_text(encoding="utf-8-sig") if _notes_path.exists() else None
    for _code in _errata_document_problems(_removed_keys, _errata_body, _removed_body, _notes_text):
        if _code == "keys-not-named":
            problems.append(f"CHANGELOG.md [{_version}]: removed theme keys are not named in the Breaking (errata) or Removed bullets (F21-CON-07): {', '.join(_missing_names(_removed_keys, [_errata_body, _removed_body])[:8])} - condition (b) of the dead-XAML-token exception (docs/SEMVER.md)")
        elif _code == "removed-section-missing":
            problems.append(f"CHANGELOG.md [{_version}]: removed theme keys are not listed under a '### Removed' subsection (F21-CON-07) - condition (b) of the dead-XAML-token exception (docs/SEMVER.md)")
        elif _code == "notes-missing":
            problems.append(f"docs/releases/{_version}.md is missing (F21-CON-07): the dead-XAML-token errata release notes must name the removed keys or state the fail-fast consequence (condition d, docs/SEMVER.md)")
        else:
            problems.append(f"docs/releases/{_version}.md: removed theme keys are neither named nor covered by fail-fast wording (F21-CON-07): {', '.join(_missing_names(_removed_keys, [_notes_text or ''])[:8])} - condition (d) of the dead-XAML-token exception (docs/SEMVER.md)")
    _referenced_keys = []
    _unverifiable = False
    for _k in _removed_keys:
        _ref = _theme_key_referenced(_prev_tag, _k)
        if _ref is None:
            _unverifiable = True
        elif _ref:
            _referenced_keys.append(_k)
    if _referenced_keys:
        problems.append(f"removed theme keys are still referenced by shipped src at {_prev_tag} (F21-CON-07): {', '.join(_referenced_keys[:8])} - condition (a) of the dead-XAML-token exception (docs/SEMVER.md): only an unreferenced dead token may ride errata")
    if _unverifiable:
        problems.append(f"prev-tag src scan for removed theme keys could not run vs {_prev_tag} (F21-CON-07) - run --check from a full checkout with tags so errata condition (a) is verifiable")
    return problems

def _deprecated_problems(_version, _prev_tag, _result, _section) -> list:
    """Newly-[Obsolete] naming/removal-version gate (round-25 F25-ARCH-03 split)."""
    problems = []
    if _result["deprecated_transitions"]:
        _dep_missing = _missing_names(_result["deprecated_names"],
                                      [_subsection_body(_section, r"^###\s+Deprecated\b.*$")])
        if _dep_missing:
            problems.append(f"public API snapshot vs {_prev_tag}: {_result['deprecated_transitions']} existing member/type(s) newly marked [Obsolete] but not named under '### Deprecated' (F16-PM-05): {', '.join(_dep_missing[:8])} - name every newly deprecated member/type in the Deprecated subsection of CHANGELOG.md [{_version}]")
        _dep_body = _subsection_body(_section, r"^###\s+Deprecated\b.*$")
        _dep_noremoval = [n for n in _result["deprecated_names"] if not _bullet_states_removal(_dep_body, n)]
        if _dep_noremoval:
            problems.append(f"public API snapshot vs {_prev_tag}: newly deprecated member(s)/type(s) whose '### Deprecated' bullet states no removal version (F17-PM-06): {', '.join(_dep_noremoval[:8])} - state the removal version in the bullet (for example 'removal version 2.0.0') so the two-MINOR deprecation floor in docs/SEMVER.md is checkable")
    return problems

def _inventory_lift_problems(_version, _prev_tag, _result, _section, _new_text, _cur_t, _kind, _breaking_diff) -> list:
    """2.0 inventory drift, lift naming, MAJOR floor (round-25 F25-ARCH-03 split)."""
    problems = []
    _inv_path = ROOT / "docs" / "2.0-REMOVALS.md"
    if not _inv_path.exists():
        problems.append("docs/2.0-REMOVALS.md is missing (F15-PM-06): generate it with python3 tools/gen_2_0_removals.py")
    else:
        import importlib.util as _ilu
        _spec = _ilu.spec_from_file_location("gen_2_0_removals", ROOT / "tools" / "gen_2_0_removals.py")
        _gen_mod = _ilu.module_from_spec(_spec)
        _spec.loader.exec_module(_gen_mod)
        _expected_inv = _gen_mod.generate(_new_text, _first_deprecated_versions(_new_text, _version))
        _actual_inv = _inv_path.read_text(encoding="utf-8-sig").replace("\r\n", "\n")
        if _actual_inv != _expected_inv:
            problems.append("docs/2.0-REMOVALS.md has drifted from the snapshot [Obsolete] markers (F15-PM-06): regenerate with python3 tools/gen_2_0_removals.py")
        _old_inv_run = subprocess.run(["git", "show", f"{_prev_tag}:docs/2.0-REMOVALS.md"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if _old_inv_run.returncode != 0:
            problems.append(f"docs/2.0-REMOVALS.md at {_prev_tag} could not be read (F16-PM-05) - run --check from a full checkout with tags")
        else:
            _old_inv_text = _old_inv_run.stdout[1:] if _old_inv_run.stdout.startswith(chr(65279)) else _old_inv_run.stdout
            _lifted = sorted(_inventory_names(_old_inv_text) - _inventory_names(_actual_inv) - set(_result["removed_names"]))
            if _lifted:
                _lift_body = (_subsection_body(_section, r"^###\s+Deprecated\b.*$")
                              + "\n" + _subsection_body(_section, r"^###\s+Changed\b.*$"))
                _lift_missing = [n for n in _lifted
                                 if len(_missing_names([n, n.rsplit(".", 1)[-1]], [_lift_body])) == 2]
                if _lift_missing:
                    problems.append(f"docs/2.0-REMOVALS.md entries left the 2.0 inventory vs {_prev_tag} without being removed or named (F16-PM-05): {', '.join(_lift_missing[:8])} - an un-deprecation must be named under '### Deprecated' or '### Changed' in CHANGELOG.md [{_version}]")
        if _kind == "major" and not _breaking_diff and not (set(_result["removed_names"]) & _inventory_names(_actual_inv)):
            problems.append(f"MAJOR release {_version} carries no breaking diff vs {_prev_tag} (F16-PM-04): a 2.0.0 must remove inventoried [Obsolete] entries (docs/2.0-REMOVALS.md) or carry a breaking API diff")
        if _kind == "major":
            _dep_first = _first_deprecated_versions(_new_text, _version)
            _trains = sorted({(t[0], t[1]) for t in _merged_tag_versions()} | {_cur_t[:2]})
            _inv_now = _inventory_names(_actual_inv)
            _removed_set = set(_result["removed_names"])
            _floor_bad = []
            for _inv_name in sorted(_inv_now):
                _base = _inv_name.split("(")[0]
                if _inv_name not in _removed_set and _base not in _removed_set and _base.rsplit(".", 1)[-1] not in _removed_set:
                    continue
                _dep_s = _dep_first.get(_base)
                if not _dep_s:
                    continue
                _dep_t = tuple(int(p) for p in _dep_s.split("."))[:2]
                _elapsed = sum(1 for _t in _trains if _dep_t < _t < _cur_t[:2])
                if _elapsed < 2:
                    _floor_bad.append(_inv_name)
            if _floor_bad:
                problems.append(f"MAJOR release {_version} removes inventoried entries deprecated for fewer than two MINOR trains (F17-PM-06): {', '.join(_floor_bad[:8])} - the deprecation floor in docs/SEMVER.md requires at least two MINOR releases between first deprecation and removal")
    return problems


def _subsection_bullets(section_text, heading_re):
    return [l for l in _subsection_body(section_text, heading_re).splitlines()
            if re.match(r"\s*[-*]\s+\S", l)]


def _breaking_problems(problems, _version, _cur_t, _section, _result, _removed_keys,
                       _added_keys, _changed_keys, _prev_tag, _breaking_diff,
                       _heading_ok,
                       migration_current_bullet, _new_text) -> None:
    """Breaking classification + step gate + PATCH additions (round-26
    F26-ARCH-03 extraction from _snapshot_problems): appends to the shared
    ordered problems list; exact strings and order preserved."""
    _prev_ver = tuple(int(p) for p in _prev_tag[1:].split(".")) if _prev_tag.startswith("v") else None
    _step_problem = _breaking_step_problem(
        _breaking_diff,
        _step_kind(_prev_ver, _cur_t) if _prev_ver else None,
        _cur_t[0], _result["reasons"][:3], _removed_keys[:5],
        _prev_tag, _version)
    if _step_problem:
        problems.append(_step_problem)
    elif not _errata_may_carry(_result["breaking"], _cur_t[0]):
        problems.append(f"public API diff vs {_prev_tag}: the snapshot diff breaks the public API, which a '### Breaking (errata)' heading may not carry in 1.x (round-17 F17-PM-01) - errata may label only removed theme keys (the dead-XAML-token exception in docs/SEMVER.md); a public-API break requires a MAJOR step")
    elif _breaking_diff and not _heading_ok:
        if _cur_t[0] == 1:
            problems.append(f"public API diff vs {_prev_tag}: reasons={_result['reasons'][:3] or None}, removed theme keys={_removed_keys[:5] or None} - 1.x MINOR/PATCH releases must not break the public API (F14-PM-01/F15-PM-01/F15-PM-07); only a deliberate '### Breaking (errata)' heading may label such a diff, and a plain Breaking marker no longer suffices")
        else:
            problems.append(f"public API diff vs {_prev_tag}: reasons={_result['reasons'][:3] or None}, removed theme keys={_removed_keys[:5] or None} - a MAJOR with this diff must carry a '### Breaking' heading in its CHANGELOG section (F14-PM-02)")
    elif _breaking_diff:
        if not _subsection_bullets(_section, _heading_re):
            problems.append(f"CHANGELOG.md [{_version}]: the breaking heading carries no bullet (F15-PM-03) - name what was sealed/removed and what replaces it")
        _missing = _missing_names(_result["removed_names"] + _result["removed_lines"],
                                  [_subsection_body(_section, _heading_re), migration_current_bullet])
        if _missing:
            problems.append(f"CHANGELOG.md [{_version}] / MIGRATION bullet do not name removed API members (F15-PM-03): {', '.join(_missing[:8])} - name every removed member/type in the section or the migration bullet")
        _missing_keys = _missing_names(_removed_keys, [migration_current_bullet])
        if _missing_keys:
            problems.append(f"docs/MIGRATION.md bullet for {_version} does not name removed theme keys (F15-PM-07): {', '.join(_missing_keys[:8])} - the migration bullet must name every removed key so consumers learn of the fail-fast break before upgrading")
        if _cur_t[0] == 1 and _removed_keys:
            problems.extend(_errata_key_problems(_version, _prev_tag, _removed_keys, _section, _heading_re))
    problems.extend(_deprecated_problems(_version, _prev_tag, _result, _section))
    _prev_t = tuple(int(p) for p in _prev_tag[1:].split(".")) if _prev_tag.startswith("v") else None
    _kind = _step_kind(_prev_t, _cur_t) if _prev_t else None
    if _kind == "patch":
        _patch_additions = (list(_result["additions"])
                            + [f"theme key {k}" for k in _added_keys]
                            + [f"theme key value {k}" for k in _changed_keys])
        if _patch_additions:
            problems.append(f"PATCH release {_version} carries public-API additions or theme-key value changes vs {_prev_tag} (F16-PM-04/F17-PM-02): {', '.join(_patch_additions[:8])} - new types/members/enum values/theme keys and changed theme-key values are a MINOR (docs/SEMVER.md), not a PATCH")
    problems.extend(_inventory_lift_problems(_version, _prev_tag, _result, _section, _new_text, _cur_t, _kind, _breaking_diff))


def _golden_refresh_problems(prev_tag, old_versions, new_versions, changed_paths, announcement_changed=False):
    """Card golden refresh decision (round-26 F26-UXW-01): when any demo announcement
    string changed vs the previous tag, every card baseline and docs/3.png must have
    changed in the same train (working-tree diff vs the tag), or the README screenshot
    keeps showing the previous version text."""
    if old_versions == new_versions and not announcement_changed:
        return []
    missing = [p for p in CARD_GOLDEN_PATHS if p not in changed_paths]
    if not missing:
        return []
    return [f"demo announcement strings changed vs {prev_tag} but card golden(s) unchanged: {', '.join(missing)} - regenerate views/card, views-dark/card and views-highcontrast/card from the Windows golden leg and copy docs/3.png from views/card in a harvest commit after the bump commit (F26-UXW-01, F27-UXW-01, docs/RELEASE.md step 3)"]


def _announcement_versions_at(ref):
    """Announcement version per file at a git ref; None when the ref cannot be read."""
    versions = {}
    for rel, rx in ANNOUNCEMENT_FILES:
        shown = subprocess.run(["git", "show", f"{ref}:{rel}"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if shown.returncode != 0:
            return None
        m = rx.search(shown.stdout)
        versions[rel] = m.group(1) if m else None
    return versions



def _card_ancestry_problems(prev_tag):
    """Round-27 F27-UXW-01: a card harvest committed before the announcement change
    renders the previous version text, so each card path's last commit in the train
    must be at or after (descendant-or-equal) the last announcement commit. A card
    path with uncommitted changes skips the check: locally the harvest sits in the
    working tree before its commit exists, while CI --check runs on the clean pushed
    tree the tag will point at, where the ancestry order is fully visible."""
    def _last_touch(paths):
        shown = subprocess.run(["git", "log", "-1", "--format=%H", f"{prev_tag}..HEAD", "--", *paths], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        return shown.stdout.strip() if shown.returncode == 0 else ""

    announce_commit = _last_touch([rel for rel, _rx in ANNOUNCEMENT_FILES])
    if not announce_commit:
        return []
    problems = []
    for rel in CARD_GOLDEN_PATHS:
        dirty = subprocess.run(["git", "diff", "--name-only", "HEAD", "--", rel], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if dirty.returncode == 0 and dirty.stdout.strip():
            continue
        card_commit = _last_touch([rel])
        if not card_commit:
            continue
        ancestor = subprocess.run(["git", "merge-base", "--is-ancestor", announce_commit, card_commit], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if ancestor.returncode != 0:
            problems.append(f"card golden {rel} was last refreshed in {card_commit[:7]} before the announcement change in {announce_commit[:7]} - that harvest renders the previous version text; harvest the card goldens from a CI run at or after the bump commit and tag the harvest commit (F27-UXW-01, docs/RELEASE.md step 3)")
    return problems

def _announcement_golden_problems(prev_tag):
    old_versions = _announcement_versions_at(prev_tag)
    if old_versions is None:
        return [f"card golden refresh check could not run vs {prev_tag}: git show failed (F26-UXW-01) - run --check from a full checkout with tags"]
    new_versions = {}
    for rel, rx in ANNOUNCEMENT_FILES:
        m = rx.search((ROOT / rel).read_text(encoding="utf-8-sig"))
        new_versions[rel] = m.group(1) if m else None
    if old_versions == new_versions:
        # Round-28 F28-CON-07: a wording-only announcement change renders different
        # card text at the same version, so the refresh duty keys on the file diff too.
        _ann_diff = subprocess.run(["git", "diff", "--name-only", prev_tag, "--", *[rel for rel, _rx in ANNOUNCEMENT_FILES]], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if _ann_diff.returncode != 0:
            return [f"card golden refresh check could not run vs {prev_tag}: git diff failed (F26-UXW-01) - run --check from a full checkout with tags"]
        if not _ann_diff.stdout.split():
            return []
    diff = subprocess.run(["git", "diff", "--name-only", prev_tag, "--", *CARD_GOLDEN_PATHS], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
    if diff.returncode != 0:
        return [f"card golden refresh check could not run vs {prev_tag}: git diff failed (F26-UXW-01) - run --check from a full checkout with tags"]
    refresh = _golden_refresh_problems(prev_tag, old_versions, new_versions, set(diff.stdout.splitlines()), announcement_changed=True)
    if refresh:
        return refresh
    # Round-27 F27-UXW-01: changed-vs-tag alone is content-blind; the harvest must
    # also postdate the announcement change it claims to render.
    return _card_ancestry_problems(prev_tag)


def _snapshot_problems(distinct, changelog, migration_current_bullet) -> tuple[list, list]:
    """Breaking-change classification problems (round-24 F24-ARCH-01 extraction
    from check()): the snapshot/theme diff consumption formerly inline in check(),
    in the original print order. Round-25 F25-ARCH-03: the errata-naming,
    deprecated-transition and 2.0-inventory gates are separate helpers below
    (exact strings and order preserved); the unclassified-snapshot waiver note
    returns through the phase notes list (round-27 F27-ARCH-01 uniform phase
    contract: check() is the only printer)."""
    problems = []
    notes = []

    # Breaking-change classification (round-13 F13-PM-01/F13-PM-03, blocking round-14
    # F14-PM-01/F14-PM-02, classifier extended round-15 F15-PM-01..03): in 1.x a MINOR/PATCH
    # whose public snapshot diff is breaking per classify_snapshot_diff (removals, header
    # token changes, interface/abstract member additions; multiset per owning type after
    # [Obsolete]-segment normalization), or which removes a shipped theme x:Key, FAILS - a
    # plain "Breaking" word no longer labels it through. The only deliberate exception is
    # a "### Breaking (errata)" heading (recorded errata); a >=2.0 MAJOR must carry a
    # "### Breaking" heading for the same diff. When no previous tag/snapshot is reachable
    # the check FAILS instead of skipping, unless CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT=1
    # waives it explicitly (shallow/tagless clones); full-history checkouts (CI fetch-depth: 0) need no waiver. The card-golden gate waives separately on CRYSTAL_ALLOW_STALE_CARD_GOLDENS=1 (round-28 F28-QA-08).
    if distinct:
        _cur_t = tuple(int(p) for p in distinct[0].split("."))
        _section_m = re.search(rf"^## \[{re.escape(distinct[0])}\].*?(?=^## \[|\Z)", changelog, re.M | re.S)
        _section = _section_m.group(0) if _section_m else ""
        _has_breaking = bool(re.search(r"^###\s+Breaking\b", _section, re.M))
        _has_errata = bool(re.search(r"^###\s+Breaking\s*\(errata\)", _section, re.M))
        if "### Removed" in _section and not _has_breaking:
            problems.append(f"CHANGELOG.md [{distinct[0]}] uses ### Removed without a ### Breaking heading (F14-PM-02): removals must be labelled with the heading, and in 1.x only a deliberate ### Breaking (errata) heading may carry them")

        _prev_tag = None
        _tags_run = subprocess.run(["git", "tag", "--merged", "HEAD", "--list", "v*.*.*"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        if _tags_run.returncode == 0:
            _cands = []
            for _tag in _tags_run.stdout.splitlines():
                _vm = re.fullmatch(r"v(\d+)\.(\d+)\.(\d+)", _tag.strip())
                if _vm:
                    _vt = tuple(int(x) for x in _vm.groups())
                    if _vt < _cur_t and (_cur_t[0] > 1 or _vt[0] == _cur_t[0]):
                        _cands.append((_vt, _tag.strip()))
            if _cands:
                _prev_tag = max(_cands)[1]
        _snap_path = "tests/Crystal.UI.Tests/PublicApi.snapshot.txt"
        _show = subprocess.run(["git", "show", f"{_prev_tag}:{_snap_path}"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig") if _prev_tag else None
        if _prev_tag and _show is not None and _show.returncode == 0:
            _old_text = _show.stdout[1:] if _show.stdout.startswith(chr(65279)) else _show.stdout
            _new_text = (ROOT / _snap_path).read_text(encoding="utf-8-sig")
            _result = classify_snapshot_diff(_old_text, _new_text)
            _key_diff = _theme_key_diff(_prev_tag)
            if _key_diff is None:
                problems.append(f"theme-key diff vs {_prev_tag} could not run: git ls-tree failed (F15-PM-07) - run --check from a full checkout with tags")
                _removed_keys, _added_keys, _changed_keys = [], [], []
            else:
                _removed_keys, _added_keys, _changed_keys = _key_diff
            _breaking_diff = _result["breaking"] or bool(_removed_keys)
            _heading_re = r"^###\s+Breaking\s*\(errata\).*$" if _cur_t[0] == 1 else r"^###\s+Breaking\b.*$"
            _heading_ok = _has_errata if _cur_t[0] == 1 else _has_breaking
            _breaking_problems(problems, distinct[0], _cur_t, _section, _result,
                               _removed_keys, _added_keys, _changed_keys, _prev_tag,
                               _result["breaking"] or bool(_removed_keys), _heading_ok,
                               migration_current_bullet, _new_text)
            # Round-28 F28-QA-08: the card gate waives on its own env var only.
            if os.environ.get("CRYSTAL_ALLOW_STALE_CARD_GOLDENS") == "1":
                notes.append("note: card-golden refresh gate skipped by CRYSTAL_ALLOW_STALE_CARD_GOLDENS=1 waiver (round-28 F28-QA-08)")
            else:
                problems.extend(_announcement_golden_problems(_prev_tag))
        else:
            if os.environ.get("CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT") == "1":
                notes.append("note: snapshot classification check skipped by CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT=1 waiver (no reachable previous tag/snapshot)")
            else:
                problems.append(f"snapshot classification check could not run: no reachable previous vX.Y.Z tag or its {_snap_path} is unavailable (F14-PM-02) - run --check from a full-history checkout with tags, or set CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT=1 to waive explicitly")
            if _prev_tag:
                if os.environ.get("CRYSTAL_ALLOW_STALE_CARD_GOLDENS") == "1":
                    notes.append("note: card-golden refresh gate skipped by CRYSTAL_ALLOW_STALE_CARD_GOLDENS=1 waiver (round-28 F28-QA-08)")
                else:
                    problems.extend(_announcement_golden_problems(_prev_tag))
            elif os.environ.get("CRYSTAL_ALLOW_STALE_CARD_GOLDENS") != "1" and os.environ.get("CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT") != "1":
                problems.append("card-golden refresh check could not run: no reachable previous vX.Y.Z tag (F26-UXW-01) - run --check from a full-history checkout with tags, or set CRYSTAL_ALLOW_STALE_CARD_GOLDENS=1 to waive explicitly")
    return problems, notes

def _migration_problems(changelog, distinct):
    """MIGRATION walkthrough gate (round-25 F25-ARCH-01 extraction from check()):
    returns (problems, current_bullet) in the original print order."""
    problems = []
    _migration_bullets = {}
    _migration_current_bullet = ""
    _mig_text = MIGRATION.read_text(encoding="utf-8-sig")
    _mig_head = re.search(r"^#{2,4}\s+.*what each release changed", _mig_text, re.M | re.I)
    _mig_region, _mig_bad = _migration_region(_mig_text)
    if _mig_head and _mig_bad:
        problems.append(f"docs/MIGRATION.md walkthrough region carries {len(_mig_bad)} line(s) that are not version bullets or their continuations (F16-DOCS-06): {'; '.join(_mig_bad[:3])} - keep the region bullet-only so no stray subsection can silently truncate it")
    _bullet_rows = [(tuple(int(p) for p in m.groups()[:3]), m.group(4).strip(), m.group(0))
                    for m in re.finditer(r"^- \*\*(\d+)\.(\d+)\.(\d+)\*\*(.*)$", _mig_region, re.M)]
    bullet_versions = [row[0] for row in _bullet_rows]
    for _ver, _tail, _full in _bullet_rows:
        _migration_bullets[_ver] = _full
    if not _mig_head:
        problems.append("docs/MIGRATION.md has no 'What each release changed' walkthrough heading to parse bullets under (F15-PM-08)")
    if len(bullet_versions) != len(set(bullet_versions)):
        _dupes = sorted({v for v in bullet_versions if bullet_versions.count(v) > 1})
        problems.append(f"docs/MIGRATION.md walkthrough has duplicate version bullets: {', '.join('.'.join(str(p) for p in v) for v in _dupes)} — merge them into one bullet per version (F13-DOCS-05)")
    if any(a <= b for a, b in zip(bullet_versions, bullet_versions[1:])):
        problems.append("docs/MIGRATION.md walkthrough bullets are not newest-first (F15-PM-08): keep strictly descending version order under the walkthrough heading")
    _thin = [v for v, tail, _f in _bullet_rows if len(tail) < 40]
    if _thin:
        problems.append(f"docs/MIGRATION.md walkthrough bullets under 40 chars of guidance for {', '.join('.'.join(str(p) for p in v) for v in _thin)} (F15-PM-08): a placeholder bullet is not migration guidance")
    if distinct:
        def vkey(text: str) -> tuple[int, ...]:
            return tuple(int(p) for p in text.split("."))

        _bullet_set = set(bullet_versions)
        _released = {vkey(t) for t in re.findall(r"^## \[(\d+\.\d+\.\d+)\]", changelog, re.M)}
        _released |= set(_merged_tag_versions())
        _current = vkey(distinct[0])
        _migration_current_bullet = _migration_bullets.get(_current, "")
        _required = {v for v in _released if v >= (1, 3, 0)} | {_current}
        _missing = sorted(_required - _bullet_set)
        if _missing:
            problems.append(f"docs/MIGRATION.md walkthrough is missing entries for released versions: {', '.join('.'.join(str(p) for p in v) for v in _missing)} (see docs/RELEASE.md)")
        _extra = sorted(v for v in _bullet_set if v >= (1, 3, 0) and v not in _required)
        if _extra:
            problems.append(f"docs/MIGRATION.md walkthrough carries bullets for unreleased versions: {', '.join('.'.join(str(p) for p in v) for v in _extra)} (F15-PM-08): bullets track CHANGELOG sections and merged tags only")
        _summary_missing = []
        for _v in sorted(v for v in _released if v >= (1, 6, 0)):
            _vtext = '.'.join(str(p) for p in _v)
            _sp = ROOT / "docs" / "releases" / f"{_vtext}.md"
            if not _sp.exists() or len(_sp.read_text(encoding="utf-8-sig").strip()) < 40:
                _summary_missing.append(_vtext)
        if _summary_missing:
            problems.append(f"docs/releases/ summaries missing or effectively empty for released versions >= 1.6.0 (F21-PM-04): {', '.join(_summary_missing[:12])} - every released version from 1.6.0 upward needs its human summary file (see docs/RELEASE.md)")
        for _doc_problem in _living_doc_problems():
            problems.append(_doc_problem)
        _cur_tail = next((_t for _v, _t, _f in _bullet_rows if _v == _current), "")
        if _cur_tail and len(_cur_tail) < 120:
            problems.append(f"docs/MIGRATION.md bullet for {distinct[0]} has only {len(_cur_tail)} chars of guidance (F16-DOCS-06): the current release's bullet must carry at least 120 chars - a placeholder bullet is not migration guidance")
        _prev_version = None
        _below_tags = [v for v in _merged_tag_versions() if v < _current]
        if _below_tags:
            _prev_version = max(_below_tags)
        else:
            _below_sections = [v for v in _released if v < _current]
            if _below_sections:
                _prev_version = max(_below_sections)
        if _prev_version is not None and _step_kind(_prev_version, _current) is None:
            _allowed = ", ".join(".".join(str(p) for p in step) for step in sorted(_allowed_steps(_prev_version)))
            problems.append(f"version {distinct[0]} is not a single step from the previous release {'.'.join(str(p) for p in _prev_version)} (F16-PM-01): expected one of {_allowed} - a skipped train has no stamp, MIGRATION bullet or migration guidance and must not ship green")
    return problems, _migration_current_bullet

def _changelog_problems(changelog, distinct) -> list:
    """Dated CHANGELOG section gate (round-25 F25-ARCH-01 extraction from check())."""
    problems = []
    if "## [Unreleased]" not in changelog:
        problems.append("CHANGELOG.md has no '## [Unreleased]' section")
    elif distinct and f"## [{distinct[0]}]" not in changelog:
        problems.append(f"CHANGELOG.md has no '## [{distinct[0]}]' section for the current version")
    elif distinct:
        # The current version's section is dated (published or about to be tagged) while [Unreleased] still
        # carries notes: the next version has to be opened by a bump first (round-5 F5-ARCH-02).
        _heading_m = re.search(r"^## \[" + re.escape(distinct[0]) + r"\].*$", changelog, re.M)
        if _heading_m and not re.search(r"\d{4}-\d{2}-\d{2}\s*$", _heading_m.group(0)):
            problems.append(f"CHANGELOG.md section for [{distinct[0]}] has no date — heading must be '## [{distinct[0]}] — YYYY-MM-DD' (the tag job rejects undated sections, round-17 F17-PM-04)")

        dated = re.search(r"^## \[" + re.escape(distinct[0]) + r"\] — \d{4}-\d{2}-\d{2}", changelog, re.M)
        if dated and section(changelog, "## [Unreleased]").strip():
            problems.append(
                f"CHANGELOG.md has pending notes under '## [Unreleased]' while '## [{distinct[0]}]' is already "
                "dated — bump the version to open the next section"
            )

        # A dated current-version section means the release is being cut: its human summary must exist
        # and say something. ROOT-relative: the gate must not depend on the caller's CWD (F9-PM-04).
        summary_path = ROOT / "docs" / "releases" / f"{distinct[0]}.md"
        if dated and (not summary_path.exists() or len(summary_path.read_text(encoding="utf-8-sig").strip()) < 40):
            problems.append(f"docs/releases/{distinct[0]}.md is missing or effectively empty — a release needs its human summary (see docs/RELEASE.md)")
        if dated and summary_path.exists() and not _current_summary_ok(summary_path.read_bytes()):
            problems.append(f"docs/releases/{distinct[0]}.md must be a plain paragraph with no heading and no BOM (round-22 F22-PM-04) — the headed/BOM formats stand only in pre-1.43.5 files as shipped")

        _cur_section = section(changelog, f"## [{distinct[0]}]")
        _props_text = (ROOT / "Directory.Build.props").read_text(encoding="utf-8-sig")
        _analyzer_pin = ""
        _ai = _props_text.find("Threading.Analyzers")
        if _ai >= 0:
            _vm = re.search(r"Version=\"(\d+\.\d+\.\d+)\"", _props_text[_ai:_ai + 200])
            _analyzer_pin = _vm.group(1) if _vm else ""
        if dated and not _analyzer_pin:
            problems.append(f"CHANGELOG.md section for [{distinct[0]}]: analyzer pin extraction from Directory.Build.props yielded no version - the record gate fails closed instead of downgrading to phrase-only (round-26 F26-CON-04)")
        if dated and not _analyzer_record_ok(_cur_section, _analyzer_pin):
            problems.append(f"CHANGELOG.md section for [{distinct[0]}] carries no analyzer-pin check record (round-22 F22-PM-04): record 'Analyzer pin checked against the nuget.org flat-container, stays <pin>' (or the pin bump itself) in this release's bullets")
        _cur_parts = distinct[0].split(".")
        if dated and len(_cur_parts) == 3 and _cur_parts[2] != "0" and not _patch_justification_ok(_cur_section):
            problems.append(f"CHANGELOG.md section for [{distinct[0]}] is a PATCH carrying set-time rejection or throw wording without naming the documented behavior it restores (round-22 F22-PM-03): add the documented-behavior citation or bump MINOR")
    return problems


def _version_problems(found, distinct) -> list:
    """Version-file agreement + MIGRATION upstream 'before' pin (round-26
    F26-ARCH-01 extraction from check()): exact strings and print order preserved
    as list entries for check()'s aggregation loop."""
    problems = []
    if len(distinct) != 1:
        problems.append("The version files disagree:")
        for name, value in found.items():
            problems.append(f"  {name}: {value}")
    # The managed MIGRATION pin is the fork ("after") example; the upstream ("before") example must
    # stay at the upstream baseline (round-8 F8-PM-02: the guard used to read the first pin, so it
    # happily bumped the upstream example to the fork version and left the instruction stale).
    upstream_pin = read(MIGRATION, MIGRATION_UPSTREAM_PIN_RE)
    if upstream_pin != "1.0.0":
        problems.append(f"docs/MIGRATION.md: the upstream 'before' example pin is {upstream_pin}, expected the upstream baseline 1.0.0")
    return problems


def _flaky_expiry_phase(distinct, changelog) -> list:
    """Flaky exemptions expiry gate (round-27 F27-ARCH-01 extraction from
    check()): an expired coverage-allowlist row would otherwise keep silently
    exempting a class forever (round-22 F22-QA-01). Returns problem strings."""
    problems = []
    _allowlist_path = ROOT / ".github" / "coverage-allowlist.txt"
    if distinct and _allowlist_path.exists():
        _prev_allow = None
        # Previous tag recomputed here (the snapshot phase keeps its own local):
        # the highest released tag below HEAD versions the until-change diff.
        _tags_r = subprocess.run(["git", "tag", "--merged", "HEAD", "--list", "v*.*.*"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
        _cands = []
        _cur_t2 = tuple(int(_p) for _p in distinct[0].split("."))
        if _tags_r.returncode == 0:
            for _tag in _tags_r.stdout.split():
                _v = _tag[1:] if _tag.startswith("v") else _tag
                try:
                    _vt = tuple(int(_p) for _p in _v.split("."))
                except ValueError:
                    continue
                if len(_vt) == 3 and _vt < _cur_t2:
                    _cands.append((_vt, _tag))
        if _cands:
            _show = subprocess.run(["git", "show", f"{max(_cands)[1]}:.github/coverage-allowlist.txt"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8-sig")
            _prev_allow = _show.stdout if _show.returncode == 0 else None
        problems.extend(_flaky_expiry_problems(
                _allowlist_path.read_text(encoding="utf-8-sig"), distinct[0],
                section(changelog, f"## [{distinct[0]}]"), _prev_allow))
    return problems


def check() -> int:
    """Gate composition (round-27 F27-ARCH-01): one ordered phase table of
    (name, callable) entries returning (problems, notes) uniformly; check()
    is the only printer, emitting each phase's notes when the phase finishes
    (before its problems, as the stamp/snapshot/perf phases always did)."""
    found = versions()
    distinct = sorted(set(found.values()))
    ok = True

    changelog = CHANGELOG.read_text(encoding="utf-8-sig")
    _migration_current_bullet = None

    def _migration_phase() -> tuple[list, list]:
        nonlocal _migration_current_bullet
        _problems, _migration_current_bullet = _migration_problems(changelog, distinct)
        return _problems, []

    # The MIGRATION walkthrough ("### What each release changed (newest first)") must carry
    # an entry for every released version from the pinned floor onward (round-11 F11-PM-03,
    # floor pinned in round 12 F12-DOCS-06, hardened round-15 F15-PM-08): bullets are parsed
    # only under that heading, must be newest-first with a minimum content length, and the
    # required set is the union of CHANGELOG sections and merged v-tags (deleting a section
    # together with its bullet no longer deletes the requirement). The floor is the constant
    # 1.3.0 (the first walkthrough bullet), NOT derived from the file itself. Versions below
    # 1.3.0 (1.0.0-1.2.0) predate the walkthrough and stay out of scope.
    phases = [
        ("version", lambda: (_version_problems(found, distinct), [])),
        ("migration", _migration_phase),
        ("stamp", lambda: _stamp_problems(distinct)),
        ("gate totals", lambda: (_gate_totals_problems(ROOT), [])),
        ("flaky expiry", lambda: (_flaky_expiry_phase(distinct, changelog), [])),
        ("support window", lambda: (_support_window_problems(datetime.date.today()), [])),
        ("changelog", lambda: (_changelog_problems(changelog, distinct), [])),
        ("snapshot", lambda: _snapshot_problems(distinct, changelog, _migration_current_bullet)),
        ("perf", _perf_problems),
    ]
    for _phase_name, _phase in phases:
        _problems, _notes = _phase()
        _emit_notes(_notes)
        for _problem in _problems:
            print(_problem)
            ok = False

    if ok:
        print(f"version {distinct[0]} agrees in the library, the template package and the template pin")
    return 0 if ok else 1


def bump(new_version: str) -> int:
    if not VERSION_ARG_RE.match(new_version):
        print(f"'{new_version}' is not a major.minor.patch version")
        return 1

    raw = CHANGELOG.read_bytes()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = (raw[3:] if bom else raw).decode("utf-8")
    if "## [Unreleased]" not in text:
        print("CHANGELOG.md has no '## [Unreleased]' section")
        return 1
    if f"## [{new_version}]" in text:
        print(f"CHANGELOG.md already has a '## [{new_version}]' section")
        return 1
    _current = tuple(int(part) for part in read(LIBRARY_CSPROJ, VERSION_RE).split("."))
    _target = tuple(int(part) for part in new_version.split("."))
    _allowed = {(_current[0], _current[1], _current[2] + 1),
                (_current[0], _current[1] + 1, 0), (_current[0] + 1, 0, 0)}
    if _target not in _allowed:
        print(f"'{new_version}' is not a single step from the current version {'.'.join(str(part) for part in _current)}: expected "
              f"{_current[0]}.{_current[1]}.{_current[2] + 1} (PATCH), {_current[0]}.{_current[1] + 1}.0 (MINOR) or {_current[0] + 1}.0.0 (MAJOR) (F15-PM-09)")
        return 1
    _tags = _merged_tag_versions()
    if _tags and _target <= max(_tags):
        print(f"'{new_version}' is not greater than the latest merged tag v{'.'.join(str(part) for part in max(_tags))} (F15-PM-09)")
        return 1

    today = datetime.date.today().isoformat()
    heading = f"## [{new_version}] — {today}"
    newline = "\r\n" if "\r\n" in text else "\n"
    lines = text.split(newline)
    unreleased_at = next(i for i, line in enumerate(lines) if line.strip() == "## [Unreleased]")
    section_end = next((i for i in range(unreleased_at + 1, len(lines)) if lines[i].startswith("## [")), len(lines))
    notes = lines[unreleased_at + 1:section_end]
    while notes and not notes[0].strip():
        notes.pop(0)
    while notes and not notes[-1].strip():
        notes.pop()
    # The notes move under the new dated heading; [Unreleased] starts empty (round-7 F7-DOCS-02).
    text = newline.join(lines[:unreleased_at + 1] + ["", heading, ""] + notes + ([""] if notes else []) + lines[section_end:])

    write(LIBRARY_CSPROJ, VERSION_RE, new_version)
    write(TEMPLATES_CSPROJ, VERSION_RE, new_version)
    write(TEMPLATE_PROJECT_CSPROJ, PIN_RE, new_version)
    write_all(SAMPLE_README, PIN_RE, new_version)
    write_all(SAMPLE_CSPROJ, PIN_RE, new_version)
    write(MIGRATION, MIGRATION_FORK_PIN_RE, new_version)
    write_all(DEMO_SNACKBAR_VM, DEMO_UPDATE_RE, new_version)
    write_all(DEMO_CARD_VIEW, DEMO_CARD_RE, new_version)
    write_all(DEMO_DIALOGHOST_VIEW, DEMO_DIALOG_RE, new_version)
    write_all(DEMO_DIALOGHOST_VM, DEMO_RELEASE_RE, new_version)
    CHANGELOG.write_bytes((b"\xef\xbb\xbf" if bom else b"") + text.encode("utf-8"))

    print(f"version set to {new_version}; CHANGELOG section '## [{new_version}] — {today}' opened")
    print(f"next: follow docs/RELEASE.md steps 4-10 for {new_version} (summary file, MIGRATION bullet, green --check, commit, tag v{new_version})")
    return 0


def main(argv: list[str]) -> int:
    if len(argv) == 2 and argv[1] == "--check":
        return check()
    if len(argv) == 2:
        return bump(argv[1])
    print(__doc__)
    return 2


if __name__ == "__main__":
    sys.exit(main(sys.argv))
