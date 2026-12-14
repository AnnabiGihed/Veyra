"""Builds the project and runs its tests, printing a short summary instead of the full logs, so verification needs no
agent and costs no model tokens.

Usage:
    python verify.py [--artifacts-path <dir>]

The commands come from the "verify" list in .agent-kit/config.json, each a shell command run from the repository root.
Without it, a .NET solution (.slnx or .sln) at the root is built and tested. Prerequisites such as containers, databases
or package feed credentials are the caller's: export them before running.

--artifacts-path builds the detected solution into that folder instead of each project's bin and obj, so a running copy
of the app, which locks its own output, does not fail the build. Configured commands are run as written.

Exit codes: 0 when every command succeeded, 1 when one failed, 2 when no command is configured or detected.
"""
import argparse
import json
import re
import subprocess
import sys
from pathlib import Path

# Lines worth showing from build and test output: errors, failures and per-project test totals.
SUMMARY_LINE = re.compile(r"(\berror\b|\bFailed\b|Failed!|Passed!|\bSkipped\b|\bFAIL(ED)?\b|\bpassed\b|\bfailed\b)",
                          re.IGNORECASE)
MAX_SUMMARY_LINES = 40
TAIL_LINES = 20


def repo_root():
    result = subprocess.run(["git", "rev-parse", "--show-toplevel"], capture_output=True, text=True, check=False)
    return Path(result.stdout.strip()) if result.returncode == 0 else Path.cwd()


def configured_commands(root):
    """Returns the project's own verify commands, or None when it configures none."""
    path = root / ".agent-kit" / "config.json"
    try:
        commands = json.loads(path.read_text(encoding="utf-8")).get("verify")
    except (OSError, ValueError):
        return None
    return [str(command) for command in commands] if isinstance(commands, list) and commands else None


def detected_commands(root, artifacts_path=None):
    """Detects a .NET solution at the root; other stacks configure their commands."""
    solutions = sorted(root.glob("*.slnx")) + sorted(root.glob("*.sln"))
    if not solutions:
        return None
    solution = solutions[0].name
    # Both commands need the same folder: the tests run from the build output.
    isolated = f' --artifacts-path "{Path(artifacts_path).resolve()}"' if artifacts_path else ""
    return [f'dotnet build "{solution}" -nologo -v q{isolated}',
            f'dotnet test "{solution}" --no-build -nologo{isolated}']


def summary(output):
    """Keeps the lines that say what happened; falls back to the end of the output when none match."""
    lines = [line.rstrip() for line in output.splitlines() if line.strip()]
    matches = list(dict.fromkeys(line for line in lines if SUMMARY_LINE.search(line)))
    return matches[:MAX_SUMMARY_LINES] if matches else lines[-TAIL_LINES:]


def run(root, commands):
    """Runs the commands until one fails; returns the exit code and the summary lines."""
    report = []
    for command in commands:
        result = subprocess.run(command, cwd=root, shell=True, capture_output=True, text=True,
                                encoding="utf-8", errors="replace", check=False)
        status = "ok" if result.returncode == 0 else f"FAILED (exit {result.returncode})"
        report.append(f"$ {command}: {status}")
        report += [f"  {line}" for line in summary(result.stdout + "\n" + result.stderr)]
        if result.returncode != 0:
            return 1, report
    return 0, report


def main(argv=()):
    parser = argparse.ArgumentParser(description="Build and test the project, printing a short summary.")
    parser.add_argument("--artifacts-path", help="build the detected .NET solution into this folder")
    arguments = parser.parse_args(argv)
    root = repo_root()
    commands = configured_commands(root) or detected_commands(root, arguments.artifacts_path)
    if not commands:
        print('verify: no command configured (add a "verify" list to .agent-kit/config.json) and no solution detected.')
        return 2
    code, report = run(root, commands)
    print("\n".join(report))
    # Kept for the review packet, so agents get the result without running anything.
    state = root / ".agent-kit" / "state"
    state.mkdir(parents=True, exist_ok=True)
    (state / "verify-summary.txt").write_text("\n".join(report) + "\n", encoding="utf-8")
    return code


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
