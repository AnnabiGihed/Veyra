"""Enforces the agent instructions' Git rules for every tool: Git hooks call it for commits and pushes, and Claude Code calls it
before running a shell command.

Usage:
    python git_guard.py commit-msg <message file>
    python git_guard.py pre-commit
    python git_guard.py pre-push            (ref lines on stdin, as Git passes them)
    python git_guard.py claude-hook         (PreToolUse JSON on stdin)
    python git_guard.py claude-stop         (Stop JSON on stdin: asks for verification and the specialist agents on
                                             the files changed since they were last asked for)
"""
import hashlib
import json
import os
import re
import subprocess
import sys
from pathlib import Path

import doc_gate
import review_packet

# A tool name used as a path segment (`.claude/skills`, `ai-kit/.codex`) is a folder, and one in an instruction file
# name (`CLAUDE.md`, `copilot-instructions.md`) is a file: neither is an attribution.
AI_MENTION = re.compile(
    r"co-authored-by:.*\b(claude|codex|copilot|anthropic|openai|chatgpt|gpt)\b|\bgenerated with\b"
    r"|(?<![./\\\w-])(claude|codex|copilot|anthropic|openai|chatgpt)\b(?![/\\]|\.md\b|-instructions\.md\b)"
    r"|\bgpt-\d", re.IGNORECASE)
# Options carrying commit or pull request text, for git, az repos, gh and curl.
TEXT_OPTIONS = r"(?:-m|--message|--title|--description|--body|--data|--data-binary|--data-raw|-d)"
OPTION_VALUE = re.compile(TEXT_OPTIONS + r"""(?:=|\s+)("(?:\\.|[^"\\])*"|'[^']*'|\S+)""")
# Text read from a file: `-F msg.txt`, `--body-file body.md`, or curl's `--data-binary @pr.json`.
FILE_OPTION = re.compile(r"""(?:-F|--file|--body-file)(?:=|\s+)("[^"]*"|'[^']*'|\S+)""")
AT_FILE = re.compile(r"""@("[^"]*"|'[^']*'|[^\s"']+)""")
# Shell command separators; each piece between them is one simple command.
COMMAND_SEGMENT = re.compile(r"[^;&|\n(]+")
# Git global options that take a separate value (`-c key=value`, `-C dir`).
GIT_VALUE_OPTIONS = ("-c", "-C")
HEREDOC_START = re.compile(r"<<-?\s*['\"]?(\w+)")
PULL_REQUEST = re.compile(r"pullrequest|\bpr create\b|\brepos pr\b")
ZERO_SHA = "0" * 40


def git(*args):
    result = subprocess.run(["git", *args], capture_output=True, text=True, encoding="utf-8")
    return result.stdout.strip() if result.returncode == 0 else ""


def ai_mention(text):
    # Comment lines are stripped by Git before committing, so they never reach the history.
    content = "\n".join(line for line in text.splitlines() if not line.startswith("#"))
    match = AI_MENTION.search(content)
    return match.group(0) if match else None


def is_own(author):
    """Tells whether an 'name <email>' author is the person configured in this checkout."""
    name, email = git("config", "user.name").lower(), git("config", "user.email").lower()
    author = author.lower()
    return bool((email and f"<{email}>" in author) or (name and author.startswith(name)))


def foreign_authors(revision_range):
    authors = git("log", "--format=%an <%ae>", revision_range).splitlines()
    return sorted({author for author in authors if author and not is_own(author)})


def base_ref():
    default = doc_gate.load_config()["default_branch"]
    for ref in (f"origin/{default}", default, "origin/master", "master", "origin/main", "main"):
        if git("rev-parse", "--verify", "--quiet", ref):
            return ref
    return None


def branch_problem(branch, head="HEAD"):
    """Returns why committing or pushing to the branch is forbidden, or None when it is allowed."""
    if head == "HEAD" and not git("rev-parse", "--verify", "--quiet", "HEAD"):
        return None  # The first commit of a new repository creates its default branch.
    if branch in doc_gate.load_config()["protected_branches"]:
        return (f"'{branch}' is a protected branch. Create a task branch first: "
                "git switch -c feature/<WORKITEM-ID>-<description> (agent instructions, section 3).")
    base = base_ref()
    others = foreign_authors(f"{base}..{head}") if base else []
    if others:
        return (f"'{branch}' contains commits by {', '.join(others)}, so it is not your branch. Create your own branch "
                "from it and open a pull request into it (agent instructions, section 3).")
    return None


def commit_msg(path):
    with open(path, encoding="utf-8", errors="replace") as handle:
        message = handle.read()
    mention = ai_mention(message)
    if mention:
        return f"The commit message mentions an AI tool ('{mention}'). Remove it (agent instructions, section 4)."
    problems = doc_gate.check_changelog(message, doc_gate.staged_files())
    return "\n".join(problems) or None


def stale_verification(files):
    """Warns, without blocking, when staged code changed after the last verify run: tools without a stop check get
    their only reminder here. Returns None when no code is staged or the project has no verify script."""
    root = Path(git("rev-parse", "--show-toplevel"))
    if not (root / ".agent-kit" / "verify.py").is_file():
        return None
    code = [root / path for path in files if path.lower().endswith(CODE_SUFFIXES) and (root / path).is_file()]
    if not code:
        return None
    summary = root / ".agent-kit" / "state" / "verify-summary.txt"
    if summary.is_file() and summary.stat().st_mtime >= max(path.stat().st_mtime for path in code):
        return None
    return ("the staged code changed after the last `python .agent-kit/verify.py` run; run it before committing "
            "(agent instructions, section 7).")


def pre_commit():
    branch = git("branch", "--show-current")
    problem = branch_problem(branch) if branch else None
    if problem:
        return problem
    files = doc_gate.staged_files()
    markdown_problems, warning = doc_gate.check_markdown(files)
    if warning:
        print(f"git guard (warning): {warning}", file=sys.stderr)
    stale = stale_verification(files)
    if stale:
        print(f"git guard (warning): {stale}", file=sys.stderr)
    problems = doc_gate.check_staged_csharp(files) + markdown_problems
    if problems:
        return ("documentation is incomplete in the staged files (agent instructions, section 5; skills "
                "csharp-xml-documentation, csharp-regions, docs-quality-gates):\n  " + "\n  ".join(problems))
    import skill_gate  # Imported here because skill_gate imports this module.
    try:
        return skill_gate.review_problem(files)
    except Exception as error:  # noqa: BLE001 - a bug in the review check must never block a commit
        print(f"git guard (warning): review check skipped: {error}", file=sys.stderr)
        return None


def pre_push(lines):
    for line in lines:
        parts = line.split()
        if len(parts) != 4 or parts[0] == "(delete)":
            continue
        _, local_sha, remote_ref, _ = parts
        if local_sha == ZERO_SHA:
            continue
        branch = remote_ref.removeprefix("refs/heads/")
        problem = branch_problem(branch, local_sha)
        if problem:
            return problem
        base = base_ref()
        for message in git("log", "--format=%B%x00", f"{base}..{local_sha}" if base else local_sha).split("\0"):
            mention = ai_mention(message)
            if mention:
                return f"A commit on '{branch}' mentions an AI tool ('{mention}'). Reword it before pushing."
    return None


def message_text(command):
    """Extracts the commit or pull request text a command sends: option values, files it reads the text from
    (`-F msg.txt`, `--data-binary @pr.json`) and heredoc bodies. Paths elsewhere in the command are ignored."""
    unquote = lambda value: value[1:-1] if value[:1] in "\"'" and value[-1:] == value[:1] else value
    parts = [unquote(value) for value in OPTION_VALUE.findall(command)]
    for quoted_path in FILE_OPTION.findall(command) + AT_FILE.findall(command):
        path = unquote(quoted_path)
        try:
            with open(path, encoding="utf-8", errors="replace") as handle:
                parts.append(handle.read())
        except OSError:
            continue
    parts.extend(heredoc_bodies(command))
    return "\n".join(parts)


def heredoc_bodies(command):
    """Returns the bodies of the here-documents in a shell command, read line by line."""
    lines, bodies, index = command.split("\n"), [], 0
    while index < len(lines):
        start = HEREDOC_START.search(lines[index])
        if start:
            end = next((i for i in range(index + 1, len(lines)) if lines[i].strip() == start.group(1)), len(lines))
            bodies.append("\n".join(lines[index + 1:end]))
            index = end
        index += 1
    return bodies


def git_invocations(command):
    """Returns (subcommand, global options, arguments, offset) for each `git` command of a shell command line. `git`
    must be the command word itself, so paths such as `.git/hooks/pre-commit` never count."""
    invocations = []
    for segment in COMMAND_SEGMENT.finditer(command):
        tokens = segment.group().split()
        if not tokens or tokens[0] != "git":
            continue
        index = 1
        while index < len(tokens) and tokens[index].startswith("-"):
            index += 2 if tokens[index] in GIT_VALUE_OPTIONS else 1
        if index < len(tokens):
            invocations.append((tokens[index].lower(), tokens[1:index], tokens[index + 1:], segment.start()))
    return invocations


def command_directory(command, invocations):
    """Returns the folder a Git command runs in when the command changes it (`git -C dir`, or `cd dir` before it)."""
    unquote = lambda value: value[1:-1] if value[:1] in "\"'" else value
    for _, options, _, _ in invocations:
        if "-C" in options[:-1]:
            return unquote(options[options.index("-C") + 1])
    commit = next((offset for subcommand, _, _, offset in invocations if subcommand in ("commit", "push")), None)
    moves = re.findall(r"""(?:^|[;&|(\n]\s*)cd\s+("[^"]*"|'[^']*'|[^\s;&|]+)""",
                       command[:commit] if commit is not None else "", re.MULTILINE)
    return unquote(moves[-1]) if moves else None


def bypass_problem(invocations):
    """Refuses skipping hooks (`--no-verify`, or `-n` on a commit, where it is not a dry run) and hooks-path changes."""
    for subcommand, options, arguments, _ in invocations:
        skips_hooks = "--no-verify" in arguments or (subcommand == "commit" and "-n" in arguments)
        if subcommand in ("commit", "push") and skips_hooks:
            return "Skipping Git hooks with --no-verify is not allowed (agent instructions, section 3)."
        if any("core.hookspath" in token.lower() for token in options + arguments):
            return "Changing core.hooksPath would bypass the repository's Git guard."
    return None


def attribution_problem(command, invocations):
    """Refuses commit or pull request text that mentions an AI tool."""
    commits = any(subcommand == "commit" for subcommand, _, _, _ in invocations)
    if not commits and not PULL_REQUEST.search(command.lower()):
        return None
    mention = ai_mention(message_text(command))
    if mention:
        return f"The commit or pull request text mentions an AI tool ('{mention}') (agent instructions, section 4)."
    return None


def claude_hook(payload):
    command = (payload.get("tool_input") or {}).get("command") or ""
    invocations = git_invocations(command)
    directory = command_directory(command, invocations)
    # Judge the repository the command acts on, not the session's folder. When that folder can't be known before the
    # command runs (a shell variable, a folder the command creates), the pre-commit hook judges it at commit time.
    target_known = not directory or os.path.isdir(directory)
    if directory and target_known:
        os.chdir(directory)
    problem = bypass_problem(invocations) or attribution_problem(command, invocations)
    if problem or not target_known or not any(subcommand == "commit" for subcommand, _, _, _ in invocations):
        return problem
    # Only the branch rule here: the documentation gate runs in the pre-commit hook on the staged content.
    branch = git("branch", "--show-current")
    return branch_problem(branch) if branch else None


AGENT_STATE_PATHS = (".agent-kit/", ".claude/", ".agents/", ".codex/", ".github/skills/", ".github/instructions/",
                     ".github/agents/", ".github/copilot-instructions.md", "AGENTS.md")
CODE_SUFFIXES = (".cs", ".razor", ".cshtml", ".ts", ".tsx", ".js", ".py", ".ps1", ".cpp", ".hpp", ".h", ".lua", ".axaml",
                 ".sql", ".csproj", ".props", ".json", ".yml", ".yaml", ".tf", ".scss", ".css", ".feature")
MARKDOWN_SUFFIXES = (".md", ".markdown")
MAX_LISTED_PATHS = 12
SENSITIVE = re.compile(r"(auth|identity|security|secret|token|password|migration|appsettings|program\.cs$|startup\.cs$|"
                       r"\.sql$|\.tf$|dockerfile|\.github/workflows/|\.azdo/|pipeline|\.csproj$|directory\.\w+\.props$)",
                       re.IGNORECASE)


def changed_paths(root=None):
    """Lists changed and untracked paths of a work tree (default: the current one), excluding installed agent
    configuration."""
    # NUL-separated output: the shared git() helper strips the leading space of " M path", which shifted the first
    # path by one character, and -z also leaves names unquoted.
    result = subprocess.run(["git", "status", "--porcelain", "-z", "--untracked-files=all"],
                            capture_output=True, text=True, encoding="utf-8", cwd=root)
    entries = result.stdout.split("\0") if result.returncode == 0 else []
    paths, index = [], 0
    while index < len(entries):
        status, path = entries[index][:2], entries[index][3:]
        index += 2 if "R" in status or "C" in status else 1  # a rename's original path is the next entry
        if path and not path.startswith(AGENT_STATE_PATHS):
            paths.append(path)
    return paths


def file_digest(root, path):
    """Returns the content hash of a changed path, or a marker when the change deleted it."""
    target = root / path
    return hashlib.sha256(target.read_bytes()).hexdigest() if target.is_file() else "deleted"


def claude_stop(payload):
    """Asks, before Claude Code finishes a turn, for verification and the specialist agents on the files changed since
    they were last asked for. Files already handed over keep their hash, so a later edit elsewhere never sends the
    whole branch back; a commit removes its files from the change; Markdown-only edits are left to the commit gate and
    the review before the pull request."""
    if payload.get("stop_hook_active"):
        return None  # Claude is already continuing because of this check.
    import skill_gate  # Imported here because skill_gate imports this module.
    # Claude Code allows one block per stop, so the skill ask and the review ask travel in the same message.
    asks = [ask for ask in (skill_gate.missing_for_changes(payload), review_ask()) if ask]
    return " Also: ".join(asks) if asks else None


def review_ask():
    """Returns the ask for verification and the specialist agents on the files changed since they were last asked
    for, or None when nothing is due."""
    paths = changed_paths()
    if not paths:
        return None
    root = Path(git("rev-parse", "--show-toplevel"))
    current = {path: file_digest(root, path) for path in paths}
    state_file = root / ".agent-kit" / "state" / "stop-check.json"
    try:
        reviewed = json.loads(state_file.read_text(encoding="utf-8")).get("reviewed", {})
    except (OSError, ValueError, AttributeError):
        reviewed = {}
    delta = sorted(path for path, digest in current.items() if reviewed.get(path) != digest)
    state_file.parent.mkdir(parents=True, exist_ok=True)
    state_file.write_text(json.dumps({"reviewed": current}), encoding="utf-8")
    if not delta or all(path.lower().endswith(MARKDOWN_SUFFIXES) for path in delta):
        return None
    steps = []
    if any(path.lower().endswith(CODE_SUFFIXES) for path in delta):
        steps.append("run `python .agent-kit/verify.py` (build and tests, no agent needed) and report its summary")
    sensitive = [path for path in delta if SENSITIVE.search(path)]
    if sensitive:
        steps.append(f"`independent-reviewer` (sensitive: {', '.join(sensitive[:3])})")
    steps.append("`standards-reviewer`")
    listed = ", ".join(delta[:MAX_LISTED_PATHS]) + (f" and {len(delta) - MAX_LISTED_PATHS} more"
                                                    if len(delta) > MAX_LISTED_PATHS else "")
    packet = review_packet.write(root, delta, log_base=doc_gate.load_config().get("default_branch"))
    return ("Before finishing, for the files changed since the last check (" + listed + "): " + "; ".join(steps)
            + f". Brief each agent with `{packet}` (rerun `python .agent-kit/review_packet.py` after verify so it "
            "holds the result) plus the specific risks to check, and nothing else: no conversation history, no "
            "whole-branch review. Fix its blocking findings. If the edits only apply findings an agent already "
            "reported on these files, or the agents already reviewed exactly these files in this conversation, say "
            "so and finish.")


def main():
    mode = sys.argv[1] if len(sys.argv) > 1 else ""
    if mode == "claude-stop":
        reason = claude_stop(json.load(sys.stdin))
        if reason:
            print(json.dumps({"decision": "block", "reason": reason}))
        return 0
    if mode == "claude-hook":
        problem = claude_hook(json.load(sys.stdin))
        if problem:
            print(json.dumps({"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "deny",
                                                     "permissionDecisionReason": problem}}))
        return 0
    problem = {"commit-msg": lambda: commit_msg(sys.argv[2]), "pre-commit": pre_commit,
               "pre-push": lambda: pre_push(sys.stdin.read().splitlines())}.get(mode, lambda: f"Unknown mode '{mode}'.")()
    if problem:
        print(f"git guard: {problem}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
