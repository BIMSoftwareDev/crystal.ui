"""Public-API snapshot classifier (round-28 F28-ARCH-07 extraction from
tools/bump_version.py): single-pass snapshot parsing with payload maps
(F28-ARCH-03) through classify_snapshot_diff. bump_version.py re-exports
the bv.* surface from here so call sites and tests are unchanged.
"""

import re
from collections import Counter
from typing import NamedTuple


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


class SnapshotParse(NamedTuple):
    """Typed single-pass parse result (round-29 F29-ARCH-03): the four payload
    maps _parse_snapshot builds, so adding a fifth channel breaks call sites
    by attribute name instead of silently truncating at a tuple slice."""
    headers: dict
    members: dict
    type_obsolete: dict
    lhs_segments: dict


def _parse_snapshot(text: str):
    """(headers, members, type_obsolete, lhs_segments) per owning type lhs.

    'type X :: R' -> headers[X]=R, in the same single pass (round-28
    F28-ARCH-03): type_obsolete maps the stripped lhs to its obsolete
    payload ('' when none, LHS or RHS kind segment) and lhs_segments maps
    it to the raw lhs [dp:]/[attr:]/[gpa:] payload, so the classifier no
    longer re-scans the raw text per map.
    """
    headers = {}
    members = {}
    type_obsolete = {}
    lhs_segments = {}
    current = None
    for line in text.splitlines():
        if line.startswith("type ") and " :: " in line:
            lhs, rhs = line.split(" :: ", 1)
            current = lhs.strip()
            if current.startswith("type "):
                current = current[5:].strip()
            _lhs_kind = current
            # Type identity ignores the mid-line segments ([obsolete:]/[attr:] sit in the
            # LHS), or a pure deprecation/annotation transition reads as remove+add type.
            current = _strip_obsolete(current)
            headers[current] = rhs
            members.setdefault(current, [])
            type_obsolete.setdefault(current, _obsolete_payload(lhs) or _obsolete_payload(rhs))
            lhs_segments.setdefault(current, _segment_payload(_lhs_kind))
        elif current is not None and line.strip():
            members[current].append(line)
    return SnapshotParse(headers, members, type_obsolete, lhs_segments)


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



def _member_obsolete_transitions(lhs, old_m, new_m):
    """Per-member [Obsolete] transitions for one type (round-29 F29-ARCH-03
    split of _obsolete_transitions): returns (count, names, reasons) in the
    original scan order."""
    count = 0
    names = []
    reasons = []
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
            count += len(_new_live)
            names.extend([_member_name(_key, lhs)] * len(_new_live))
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
                        count += 1
                        names.append(_member_name(_key, lhs))
            if len(_new_live) > len(_old_live):
                count += len(_new_live) - len(_old_live)
                names.extend([_member_name(_key, lhs)] * (len(_new_live) - len(_old_live)))
    return count, names, reasons


def _obsolete_transitions(old_h, new_h, old_m, new_m, old_type_obs, new_type_obs):
    """Type/member [Obsolete] transitions (round-27 F27-ARCH-03 extraction):
    returns (deprecated count, deprecated names, error-flip reasons) in the
    original scan order."""
    deprecated = 0
    deprecated_names = []
    reasons = []
    for lhs in old_h:
        if lhs not in new_h:
            continue
        _old_pay = old_type_obs.get(lhs, "")
        _new_pay = new_type_obs.get(lhs, "")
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
        _m_count, _m_names, _m_reasons = _member_obsolete_transitions(lhs, old_m, new_m)
        deprecated += _m_count
        deprecated_names.extend(_m_names)
        reasons.extend(_m_reasons)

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


def _segment_payload_map(lines):
    """Stripped member line -> [dp:]/[attr:]/[gpa:] payload (round-28 F28-ARCH-03)."""
    _map = {}
    for _line in lines:
        _map.setdefault(_strip_obsolete(_line), _segment_payload(_line))
    return _map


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
        _old_seg, _new_seg = _segment_payload_map(old_m[lhs]), _segment_payload_map(new_m[lhs])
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


def _header_diff(old_h, new_h, old_lhs_seg, new_lhs_seg):
    """Type segment appearances + header token diffs (round-27 F27-ARCH-03
    extraction): returns (reasons, sealed, additions) through the shared
    _segment_changes loop."""
    reasons = []
    sealed = []
    additions = []
    for _lhs, _seg_label in _segment_changes(old_lhs_seg, new_lhs_seg):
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
    _old_parse = _parse_snapshot(old_text)
    old_h, old_m = _old_parse.headers, _old_parse.members
    _old_type_obs, _old_lhs_seg = _old_parse.type_obsolete, _old_parse.lhs_segments
    _new_parse = _parse_snapshot(new_text)
    new_h, new_m = _new_parse.headers, _new_parse.members
    _new_type_obs, _new_lhs_seg = _new_parse.type_obsolete, _new_parse.lhs_segments
    deprecated, deprecated_names, reasons = _obsolete_transitions(old_h, new_h, old_m, new_m, _old_type_obs, _new_type_obs)
    _removal_reasons, removed_names, removed_lines = _member_removals(old_m, new_m)
    reasons.extend(_removal_reasons)
    if removed_lines and not any(r.startswith("type removed") for r in reasons):
        reasons.insert(0, f"removed members: {len(removed_lines)}")
    additions, _addition_reasons = _member_additions(old_h, new_h, old_m, new_m)
    reasons.extend(_addition_reasons)
    _header_reasons, sealed, _header_additions = _header_diff(old_h, new_h, _old_lhs_seg, _new_lhs_seg)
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
