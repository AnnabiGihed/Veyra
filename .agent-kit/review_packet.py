"""Writes the review packet: everything a specialist agent needs for one review, in one file, so the agent reads that
file instead of exploring the branch, the conversation or the full skills.

Usage:
    python review_packet.py [--base <branch>] [path ...]

Without paths, the packet covers every file changed in the working tree; with --base, also the files committed since
that branch. The stop check writes the packet for the files changed since it last asked. The packet holds the branch
and its commit messages (for the branch and authorship rules), the last verify summary, the changed files, the skill
digests that apply to them, and their diffs. It is written to .agent-kit/state/review-packet.md.
"""
import argparse
import fnmatch
import json
import subprocess
import sys
from pathlib import Path

PACKET = Path(".agent-kit") / "state" / "review-packet.md"
VERIFY_SUMMARY = Path(".agent-kit") / "state" / "verify-summary.txt"
DIGESTS = Path(".agent-kit") / "digests"
MAX_FILE_LINES = 300
MAX_TOTAL_LINES = 2500
NEW_FILE_STATUSES = ("??", "A ", "AM", "AD")


def git(root, *args):
    result = subprocess.run(["git", *args], cwd=root, capture_output=True, text=True, encoding="utf-8",
                            errors="replace", check=False)
    return result.stdout if result.returncode == 0 else ""


def repo_root():
    output = git(Path.cwd(), "rev-parse", "--show-toplevel").strip()
    return Path(output) if output else Path.cwd()


def working_tree_changes(root):
    """Returns the changed and untracked paths with their status, as `git status` reports them."""
    changes = {}
    for line in git(root, "status", "--porcelain", "--untracked-files=all").splitlines():
        path = line[3:].split(" -> ")[-1].strip('"')
        if path and not path.startswith(".agent-kit/"):
            changes[path] = line[:2]
    return changes


def expand_paths(changes, paths):
    """Maps the given files, and the changed files under the given directories, to their status."""
    selected = {}
    for given in paths:
        folder = given.replace("\\", "/").rstrip("/") + "/"
        under = [path for path in changes if path.startswith(folder)]
        if under:
            selected.update({path: changes[path] for path in under})
        else:
            selected[given] = changes.get(given, "M ")
    return selected


def digests_for(root, paths):
    """Lists the installed skill digests whose routing patterns match the changed paths."""
    try:
        routing = json.loads((root / DIGESTS / "routing.json").read_text(encoding="utf-8"))
    except (OSError, ValueError):
        return []
    chosen = []
    for row in routing:
        if any(fnmatch.fnmatch(path, pattern) for path in paths for pattern in row["paths"]):
            chosen += [skill for skill in row["skills"] if skill not in chosen]
    return [skill for skill in chosen if (root / DIGESTS / f"{skill}.md").is_file()]


def file_diff(root, path, status, base):
    """Returns the change of one file: its diff, or its whole content when it is new."""
    if status in NEW_FILE_STATUSES and (root / path).is_file():
        try:
            text = (root / path).read_text(encoding="utf-8")
        except (UnicodeDecodeError, OSError):
            return ["(binary or unreadable file)"]
        return ["+" + line for line in text.splitlines()]
    if not (root / path).exists():
        return ["(deleted)"]
    diff = git(root, "diff", base or "HEAD", "--", path)
    return [line for line in diff.splitlines() if not line.startswith(("diff --git", "index "))]


def build(root, paths=None, base=None, log_base=None):
    """Builds the packet text for the given paths, or for every changed file. `base` widens the review to the files
    committed since that branch; `log_base` only adds the commit messages since it, for the authorship rules."""
    log_base = log_base or base
    changes = working_tree_changes(root)
    if base:
        for path in git(root, "diff", "--name-only", f"{base}...HEAD").splitlines():
            changes.setdefault(path, "M ")
    if paths:
        changes = expand_paths(changes, paths)
    selected = sorted(changes)
    branch = git(root, "branch", "--show-current").strip() or "(detached)"
    lines = ["# Review packet", "",
             "Review only what this packet shows. Open another file only to confirm a specific finding (a caller, a "
             "contract); do not explore the branch, rerun the build or tests, or read full skills unless a digest rule "
             "is unclear.", "", f"- Branch: `{branch}`" + (f", base `{base}`" if base else "")]
    if log_base:
        messages = git(root, "log", f"{log_base}..HEAD", "--format=%h %s%n%b").strip()
        lines += ["- Commit messages since the base:", "", "```text", messages or "(none)", "```"]
    summary_file = root / VERIFY_SUMMARY
    if summary_file.is_file():
        lines += ["", "## Last verify result", "", "```text", summary_file.read_text(encoding="utf-8").strip(), "```"]
    lines += ["", f"## Changed files ({len(selected)})", ""]
    lines += [f"- `{path}` ({changes[path].strip() or 'modified'})" for path in selected]
    digests = digests_for(root, selected)
    lines += ["", "## Rules to apply", ""]
    lines += ([f"- `{(DIGESTS / f'{skill}.md').as_posix()}`" for skill in digests]
              or ["- No digest matches these files; apply the project's AGENTS.md."])
    lines += ["", "## Changes", ""]
    used, omitted = len(lines), []
    for path in selected:
        diff = file_diff(root, path, changes[path], base)
        if used + min(len(diff), MAX_FILE_LINES) > MAX_TOTAL_LINES:
            omitted.append(path)
            continue
        shown = diff[:MAX_FILE_LINES]
        if len(diff) > MAX_FILE_LINES:
            shown.append(f"… {len(diff) - MAX_FILE_LINES} more lines: read the file for the rest")
        lines += [f"### `{path}`", "", "```diff", *shown, "```", ""]
        used += len(shown) + 5
    if omitted:
        lines += ["### Not shown (packet size limit)", "", *[f"- `{path}`: read its diff directly" for path in omitted]]
    return "\n".join(lines).rstrip() + "\n"


def write(root, paths=None, base=None, log_base=None):
    """Writes the packet and returns its path relative to the repository."""
    target = root / PACKET
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(build(root, paths, base, log_base), encoding="utf-8")
    return PACKET.as_posix()


def main():
    parser = argparse.ArgumentParser(description="Write the review packet for the specialist agents.")
    parser.add_argument("--base", help="also include the files committed since this branch")
    parser.add_argument("paths", nargs="*", help="the files to review (default: every changed file)")
    arguments = parser.parse_args()
    root = repo_root()
    try:
        default_branch = json.loads((root / ".agent-kit" / "config.json").read_text(encoding="utf-8")).get("default_branch")
    except (OSError, ValueError):
        default_branch = None
    packet = write(root, arguments.paths or None, arguments.base, log_base=default_branch)
    print(packet)
    omitted = omitted_paths((root / packet).read_text(encoding="utf-8"))
    if omitted:
        # A reviewer without a shell cannot fetch these diffs, so the caller hears it now rather than after the review.
        print(f"review_packet: {len(omitted)} file(s) left out by the size limit; write a second packet for them:\n"
              f"  python .agent-kit/review_packet.py {' '.join(omitted)}", file=sys.stderr)
    return 0


def omitted_paths(packet_text):
    """Lists the files a packet names under its size-limit section."""
    section = packet_text.partition("### Not shown (packet size limit)")[2]
    return [line.split("`")[1] for line in section.splitlines() if line.startswith("- `")]


if __name__ == "__main__":
    sys.exit(main())
