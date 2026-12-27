#!/usr/bin/env python3
"""Extract every PowerShell `run:` block from GitHub workflow files (round-14 F14-OPS-01).

Tag-only release steps (the SBOM script, release creation, publish verification) never run on
branch/PR CI, so a syntax error in them used to be discovered only by a tag run. The
`pwsh-parse` CI job runs this extractor, then parse-checks every extracted block with the
PowerShell parser, so a broken workflow script fails before a tag exists.

Stdlib-only mini-parser: it understands the `jobs:` -> job -> steps shape of this repository's
workflows (literal/folded block scalars and single-line runs, step/job indentation). A step is
PowerShell when it says `shell: pwsh`, or when it has no shell and its job runs on a Windows
runner (the GitHub default there). With --bash, the complementary set
(bash/sh steps and non-Windows defaults) is extracted as .sh instead (round-17 F17-OPS-03).

Usage: python tools/extract_workflow_pwsh.py [--bash] <output-dir> <workflow.yml> [<workflow2.yml> ...]
Writes <workflow-stem>-NNN.ps1 files plus manifest.txt; prints the extracted count.
"""
from __future__ import annotations

import re
import sys
from pathlib import Path


def _indent(line: str) -> int:
    return len(line) - len(line.lstrip(' '))


def _steps(lines: list[str]):
    """Yield (job_runs_on, step_lines) for every step of every job."""
    in_jobs = False
    runs_on = ''
    step: list[str] | None = None
    step_indent = -1

    def flush():
        nonlocal step
        if step is not None:
            yield (runs_on, step)
        step = None

    for line in lines:
        stripped = line.strip()
        indent = _indent(line)
        if not in_jobs:
            if stripped == 'jobs:':
                in_jobs = True
            continue
        if indent == 0 and stripped:
            break
        if indent == 2 and re.fullmatch(r'[A-Za-z0-9_-]+:\s*', stripped):
            yield from flush()
            runs_on = ''
            continue
        if indent == 4 and stripped.startswith('runs-on:'):
            runs_on = stripped.split(':', 1)[1].strip().strip('\'"')
            continue
        if stripped.startswith('- ') and (step is None or indent <= step_indent):
            yield from flush()
            step = [line]
            step_indent = indent
            continue
        if step is not None:
            step.append(line)
    yield from flush()


def _run_block(step_lines: list[str]) -> str | None:
    for i, line in enumerate(step_lines):
        m = re.match(r'^(\s*)run:\s*(.*)$', line)
        if not m:
            continue
        run_indent = len(m.group(1))
        rest = m.group(2).strip()
        if rest in ('|', '>', '|-', '>-', '|+', '>+'):
            folded = rest.startswith('>')
            block: list[str] = []
            base: int | None = None
            for follow in step_lines[i + 1:]:
                if follow.strip() == '':
                    block.append('')
                    continue
                if _indent(follow) <= run_indent:
                    break
                if base is None:
                    base = _indent(follow)
                block.append(follow[base:] if len(follow) >= base else '')
            while block and block[-1] == '':
                block.pop()
            if folded:
                out: list[str] = []
                for entry in block:
                    if entry == '':
                        out.append('')
                    elif out and out[-1] != '':
                        out[-1] += ' ' + entry.strip()
                    else:
                        out.append(entry)
                return '\n'.join(out)
            return '\n'.join(block)
        return rest
    return None


def _is_pwsh(step_lines: list[str], runs_on: str) -> bool:
    for line in step_lines:
        m = re.match(r'^\s*shell:\s*(\S+)', line)
        if m:
            return m.group(1).strip('\'"') == 'pwsh'
    return 'windows' in runs_on

def _is_bash(step_lines: list[str], runs_on: str) -> bool:
    for line in step_lines:
        m = re.match(r'^\s*shell:\s*(\S+)', line)
        if m:
            return m.group(1).strip('\'"') in ('bash', 'sh')
    return 'windows' not in runs_on


def extract(workflow: Path, out_dir: Path, bash: bool = False) -> int:
    lines = workflow.read_text(encoding='utf-8-sig').replace('\r\n', '\n').split('\n')
    count = 0
    manifest: list[str] = []
    for runs_on, step_lines in _steps(lines):
        if bash:
            if not _is_bash(step_lines, runs_on):
                continue
        elif not _is_pwsh(step_lines, runs_on):
            continue
        block = _run_block(step_lines)
        if block is None or block.strip() == '':
            continue
        count += 1
        name = f'{workflow.stem}-{count:03d}.' + ('sh' if bash else 'ps1')
        (out_dir / name).write_text(block + '\n', encoding='utf-8')
        manifest.append(name)
    return count, manifest


def main() -> int:
    args = sys.argv[1:]
    bash = bool(args and args[0] == '--bash')
    if bash:
        args.pop(0)
    if len(args) < 2:
        print(__doc__, file=sys.stderr)
        return 2
    out_dir = Path(args[0])
    out_dir.mkdir(parents=True, exist_ok=True)
    total = 0
    manifest: list[str] = []
    for arg in args[1:]:
        n, names = extract(Path(arg), out_dir, bash=bash)
        total += n
        manifest.extend(names)
    (out_dir / 'manifest.txt').write_text('\n'.join(manifest) + '\n', encoding='utf-8')
    print(f'extracted {total} {"bash" if bash else "pwsh"} run block(s) to {out_dir}')
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
