"""Claude Code hooks that require the skills a change needs, and a review of the staged files, before the work happens.

Usage (setup registers these hooks; each reads the hook JSON from standard input):
    python skill_gate.py pre-tool        PreToolUse: records loaded skills and briefed repositories, and denies edits,
                                         commits and pull requests that skip the required skills, edits in an
                                         unbriefed repository, and writes to the installed kit files
    python skill_gate.py subagent-stop   SubagentStop: records the files the commit reviewer reviewed
    python skill_gate.py reset           PostCompact, SessionStart (compact, clear): forgets the loaded skills
    python skill_gate.py remind          SessionStart: prints the rules of the session as additional context

Inputs: $CLAUDE_PROJECT_DIR/.agent-kit/config.json (`gates`), .agent-kit/digests/routing.json and the installed skills.
Side effects: appends to .agent-kit/state/sessions/<session>.jsonl and rewrites .agent-kit/state/reviews.json (atomic,
under a lock). A denial is a JSON object on standard output with exit code 0.
Failure policy: any unexpected error is written to standard error and the hook exits 0, so a bug never blocks work.
Human bypass: set the environment variable AGENT_KIT_GATE=off to turn every mode into a no-op.
"""
import contextlib
import fnmatch
import json
import os
import re
import subprocess
import sys
import time
from datetime import datetime, timezone
from pathlib import Path

import git_guard

BYPASS_VARIABLE = "AGENT_KIT_GATE"
MSYS_DRIVE = re.compile(r"^/([a-zA-Z])(?:/|$)")
KIT_FOLDER = ".agent-kit"
MANIFEST_FILE = "manifest.json"
EDIT_TOOLS = ("Edit", "Write", "MultiEdit", "NotebookEdit")
SHELL_TOOLS = ("Bash", "PowerShell")
KIT_PROTECTED = (".agent-kit/*", ".claude/settings.json", ".claude/settings.local.json", ".claude/skills/*",
                 ".claude/agents/*", ".claude/rules/*", ".agents/*", ".codex/agents/*", ".github/skills/*",
                 ".github/agents/*", ".github/instructions/*", ".git/hooks/*", ".git/info/exclude", ".git/config",
                 ".githooks/*")
KIT_REASON = "Kit files are installed by the collection's setup; change them in the collection."
PROTECTED_COMMAND_PATHS = (".agent-kit/state", ".claude/settings", ".git/hooks", ".git/info/exclude")
# The bypass and the Claude Code marker are read by the Git hooks from the command's environment, so a command that
# names them could switch the review check off; only a person sets them, before the session starts.
GATE_VARIABLES = re.compile(r"\b(?:AGENT_KIT_GATE|CLAUDECODE)\b")
GATE_VARIABLES_REASON = ("Only a person can switch the kit gate off, before starting the session; a command may not "
                         "set or clear AGENT_KIT_GATE or CLAUDECODE.")
# Moving into a protected folder would let a later write name its target without the folder.
ENTERS_PROTECTED = re.compile(r"(?:^|[;&|(]\s*)(?:cd|pushd|set-location|sl)\s+[\"']?[^\s;&|\"']*"
                              r"(?:\.agent-kit|\.claude|\.git/hooks|\.git/info)", re.IGNORECASE)
WRITE_OPERATORS = re.compile(r"(?<![\w.-])(?:tee|sed\s+-i|set-content|out-file|add-content|cp|mv|copy-item|move-item"
                             r"|rm|remove-item)\s|write_text|open\(|>>?\s*[\"']?[^\s;|&\"']*(?:\.agent-kit/state"
                             r"|\.claude/settings|\.git/hooks|\.git/info/exclude)", re.IGNORECASE)
SKILL_FILE = re.compile(r"/skills/([^/]+)/SKILL\.md$")
DIGEST_FILE = re.compile(r"/\.agent-kit/digests/([^/]+)\.md$")
REVIEW_SKIPPED = ("package-lock.json", "skill-catalog.json")
REVIEW_TOLERANCE = 40
LOCK_SECONDS = 2.0
STALE_LOCK_SECONDS = 15.0
REMINDER = (
    "Agent kit rules for this session: before editing a file, load the skills its type requires (Skill tool, or Read\n"
    "the digest in .agent-kit/digests/); before editing in another repository, Read its AGENTS.md; before git commit "
    "or a\npull request, load dev-git-docs-workflow and pr-and-branching-standards and have standards-reviewer "
    "review the\nstaged files. Ask before every commit, push and pull request. A hook refuses edits and commits that "
    "skip these.\nAfter a compaction, load the skills again.")


# region Paths and files

def native_path(text):
    """Returns a path from the hook input in the form this platform's Python resolves. On Windows a Git Bash path
    such as /c/repo/file.cs is C:/repo/file.cs; read as it is, it would point to a folder under the current drive's
    root, outside every repository, and the gate would let the edit through."""
    text = str(text)
    if os.name == "nt":
        drive = MSYS_DRIVE.match(text.replace("\\", "/"))
        if drive:
            return f"{drive.group(1).upper()}:/{text[len(drive.group(0)):].lstrip('/')}"
    return text


def project_dir():
    """Returns the folder of the project the session works in."""
    configured = os.environ.get("CLAUDE_PROJECT_DIR")
    if configured:
        return Path(native_path(configured))
    top = git_guard.git("rev-parse", "--show-toplevel")
    return Path(top) if top else Path.cwd()


def state_dir(project):
    """Returns the folder that holds the session records and the review record."""
    return Path(project) / KIT_FOLDER / "state"


def load_json(path, default):
    """Reads a JSON file, returning the default when it is missing or unreadable."""
    try:
        return json.loads(Path(path).read_text(encoding="utf-8"))
    except (OSError, ValueError):
        return default


def run_git(root, *args):
    """Runs Git in a folder and returns its trimmed output, or an empty string on failure. The folder comes from
    the hook input, so it is the process's working directory, never a Git argument."""
    try:
        result = subprocess.run(["git", *args], cwd=Path(root), capture_output=True, text=True, encoding="utf-8",
                                errors="replace", check=False)
    except OSError:
        return ""  # The folder does not exist or is not a folder: no repository there.
    return result.stdout.strip() if result.returncode == 0 else ""


def repo_root_of(path):
    """Returns the root of the Git work tree holding a path (which need not exist), or None outside any."""
    folder = Path(path).resolve() if Path(path).exists() else Path(os.path.abspath(path))
    while not folder.exists() or folder.is_file():
        folder = folder.parent
    folder = folder.resolve()
    for candidate in (folder, *folder.parents):
        if (candidate / ".git").exists():
            return candidate
    return None


def common_dir(root):
    """Returns the Git directory shared by a repository and its linked work trees."""
    output = run_git(root, "rev-parse", "--git-common-dir")
    if not output:
        return None
    path = Path(output)
    return (path if path.is_absolute() else Path(root) / path).resolve()


def relative_posix(path, root):
    """Returns a path relative to a root with forward slashes, or just its name when it lies outside the root."""
    try:
        return Path(os.path.abspath(path)).resolve().relative_to(Path(root).resolve()).as_posix()
    except ValueError:
        return Path(path).name


def matches(path, patterns):
    """Tells whether a repository-relative path matches a pattern, also when the pattern sits in a subfolder."""
    return any(fnmatch.fnmatch(path, pattern) or fnmatch.fnmatch(path, "*/" + pattern) for pattern in patterns)

# endregion


# region Required skills

def has_own_kit(root):
    """Tells whether a repository carries its own gate configuration or routing."""
    return (Path(root) / KIT_FOLDER / "config.json").is_file() or \
        (Path(root) / KIT_FOLDER / "digests" / "routing.json").is_file()


def rules_root(root, project):
    """Returns the folder whose gate rules apply to a repository: its own kit, else the project's."""
    return Path(root) if has_own_kit(root) else Path(project)


def gates_of(root):
    """Returns the `gates` configuration of an installed project."""
    gates = load_json(Path(root) / KIT_FOLDER / "config.json", {}).get("gates", {})
    return gates if isinstance(gates, dict) else {}


def is_installed(root, skill):
    """Tells whether a skill is installed in a project, as a skill folder or as a digest."""
    return (Path(root) / ".claude" / "skills" / skill).is_dir() or \
        (Path(root) / KIT_FOLDER / "digests" / f"{skill}.md").is_file()


def installed_only(root, skills):
    """Keeps the installed skills of a list, without duplicates and in order."""
    chosen = []
    for skill in skills:
        if skill not in chosen and is_installed(root, skill):
            chosen.append(skill)
    return chosen


def required_skills(path, root):
    """Returns the installed skills a repository-relative path needs before it is edited."""
    rows = list(gates_of(root).get("edit", []))
    rows += load_json(Path(root) / KIT_FOLDER / "digests" / "routing.json", [])
    wanted = [skill for row in rows if matches(path, row.get("paths", [])) for skill in row.get("skills", [])]
    return installed_only(root, wanted)


def commit_skills(root, with_markdown):
    """Returns the installed skills required before a commit or pull request."""
    gates = gates_of(root)
    wanted = list(gates.get("commit", [])) + (list(gates.get("commit_markdown", [])) if with_markdown else [])
    return installed_only(root, wanted)

# endregion


# region Session record

@contextlib.contextmanager
def file_lock(lock):
    """Holds a lock file (created exclusively) for the block, waiting up to two seconds for another holder."""
    lock.parent.mkdir(parents=True, exist_ok=True)
    deadline = time.monotonic() + LOCK_SECONDS
    while True:
        try:
            os.close(os.open(lock, os.O_CREAT | os.O_EXCL | os.O_WRONLY))
            break
        # Windows refuses to create a file another process is still deleting with PermissionError, not
        # FileExistsError; both mean the lock is held.
        except (FileExistsError, PermissionError):
            with contextlib.suppress(OSError):
                if time.time() - lock.stat().st_mtime > STALE_LOCK_SECONDS:
                    lock.unlink()
            if time.monotonic() > deadline:
                raise TimeoutError(f"{lock.name} is locked")
            time.sleep(0.01)
    try:
        yield
    finally:
        with contextlib.suppress(OSError):
            lock.unlink()


def session_file(project, payload):
    """Returns the append-only record of the session."""
    name = re.sub(r"[^\w.-]", "_", str(payload.get("session_id") or "unknown"))
    return state_dir(project) / "sessions" / f"{name}.jsonl"


def append_event(project, payload, kind, name, **extra):
    """Appends one event of the calling agent as a single line, under a lock so parallel hooks never overwrite each
    other."""
    path = session_file(project, payload)
    path.parent.mkdir(parents=True, exist_ok=True)
    event = {"agent": payload.get("agent_id") or "", "kind": kind, "name": name,
             "at": datetime.now(timezone.utc).isoformat(), **extra}
    # A Windows append handle seeks to the end before it writes, so two writers can overwrite each other.
    with file_lock(path.with_suffix(".lock")), open(path, "a", encoding="utf-8", newline="\n") as handle:
        handle.write(json.dumps(event) + "\n")


def read_events(project, payload):
    """Returns the events of the session after its last reset."""
    events = []
    try:
        lines = session_file(project, payload).read_text(encoding="utf-8").splitlines()
    except OSError:
        return events
    for line in lines:
        try:
            event = json.loads(line)
        except ValueError:
            continue
        if event.get("kind") == "reset":
            events = [kept for kept in events if kept.get("kind") == "baseline"]
        else:
            events.append(event)
    return events


def loaded_skills(events, agent_id="", agent_type=""):
    """Returns the skills an agent has loaded: its own, plus the main session's when the agent is a fork."""
    agents = {agent_id, ""} if agent_type == "fork" else {agent_id}
    return {event["name"] for event in events if event.get("kind") == "skill" and event.get("agent", "") in agents}


def baselines(events):
    """Returns {repository root: {path: digest}}: the changes each repository held when the session first saw it."""
    found = {}
    for event in events:
        if event.get("kind") == "baseline" and event.get("name") not in found:
            found[event["name"]] = event.get("paths", {})
    return found


def record_baseline(project, payload, root, events):
    """Records once per session the changes a repository already held, so the Stop check never asks about work that
    was there before the session started."""
    if str(root) in baselines(events):
        return
    paths = git_guard.changed_paths(root)
    snapshot = {changed: git_guard.file_digest(Path(root), changed) for changed in paths}
    append_event(project, payload, "baseline", str(root), paths=snapshot)


def briefed_roots(events, agent_id=""):
    """Returns the repository roots the agent, or the main session, has read the instructions of."""
    return {event["name"] for event in events if event.get("kind") == "brief" and event.get("agent", "") in
            {agent_id, ""}}

# endregion


# region Review record

def running_kit():
    """Returns the kit folder this guard was installed into, which the Git hooks of the repository run."""
    return Path(__file__).resolve().parent


def kit_state_of(root, project):
    """Returns the state folder of the kit whose Git hooks guard a repository: the kit of its main checkout when
    it has one, else the project's."""
    shared = common_dir(root)
    main_checkout = shared.parent if shared else Path(root)
    if (main_checkout / KIT_FOLDER / MANIFEST_FILE).is_file():
        return main_checkout / KIT_FOLDER / "state"
    return state_dir(project)


def record_reviews(state, entries):
    """Merges {root: {branch: {path: blob}}} into the reviews.json of a state folder with an atomic replace."""
    state.mkdir(parents=True, exist_ok=True)
    path = state / "reviews.json"
    with file_lock(state / "reviews.json.lock"):
        records = load_json(path, {})
        for root, branches in entries.items():
            for branch, blobs in branches.items():
                records.setdefault(root, {}).setdefault(branch, {}).update(blobs)
        temporary = path.with_name(f"reviews.json.{os.getpid()}.tmp")
        temporary.write_text(json.dumps(records, indent=2), encoding="utf-8", newline="\n")
        os.replace(temporary, path)


def blobs_of_changes(root):
    """Returns the current branch of a repository and the blob sha of each of its changed files."""
    paths = git_guard.changed_paths(root)
    blobs = {}
    for path in paths:
        if (Path(root) / path).is_file():
            blob = run_git(root, "hash-object", "-w", "--", path)
            if blob:
                blobs[path] = blob
    return run_git(root, "branch", "--show-current"), blobs


def subagent_stop(payload):
    """Records the files a finished commit reviewer saw, for the project and every briefed repository."""
    project = project_dir()
    reviewer = gates_of(project).get("commit_reviewer", "standards-reviewer")
    if payload.get("agent_type") != reviewer:
        return None
    roots = {str(repo_root_of(project) or project.resolve())} | briefed_roots(read_events(project, payload), "")
    current = repo_root_of(native_path(payload.get("cwd") or os.getcwd()))
    if current:
        roots.add(str(current))
    by_state = {}
    for root in sorted(roots):
        if Path(root).is_dir():
            branch, blobs = blobs_of_changes(root)
            if branch and blobs:
                by_state.setdefault(kit_state_of(root, project), {})[root] = {branch: blobs}
    for state, entries in by_state.items():
        record_reviews(state, entries)
    return None


def diff_size(root, recorded, staged):
    """Returns how many lines differ between two blobs; binary content counts as infinite."""
    fields = run_git(root, "diff", "--numstat", recorded, staged).split("\t")
    if len(fields) < 2 or not (fields[0].isdigit() and fields[1].isdigit()):
        return float("inf")
    return int(fields[0]) + int(fields[1])


def operation_in_progress():
    """Tells whether Git is in the middle of a merge, rebase, cherry-pick or revert."""
    git_dir = git_guard.git("rev-parse", "--absolute-git-dir")
    markers = ("MERGE_HEAD", "CHERRY_PICK_HEAD", "REVERT_HEAD", "rebase-merge", "rebase-apply")
    return bool(git_dir) and any((Path(git_dir) / marker).exists() for marker in markers)


def review_problem(files):
    """Returns why the staged files may not be committed yet from a Claude Code session, or None when they may.
    Outside Claude Code, and with the bypass variable set, nothing is checked."""
    if os.environ.get("CLAUDECODE") != "1" or os.environ.get(BYPASS_VARIABLE, "").lower() == "off":
        return None
    kit = running_kit()
    if not (kit / MANIFEST_FILE).is_file():
        return None
    root = Path(git_guard.git("rev-parse", "--show-toplevel")).resolve()
    branch = git_guard.git("branch", "--show-current")
    if not branch or operation_in_progress():
        return None  # A detached HEAD, merge, rebase or cherry-pick commits work that was not authored as a change.
    project = kit.parent
    records = load_json(kit / "state" / "reviews.json", {}).get(str(root), {}).get(branch, {})
    reviewer = gates_of(project).get("commit_reviewer", "standards-reviewer")
    unreviewed, changed = [], []
    for path in files:
        if path.endswith(".lock") or Path(path).name in REVIEW_SKIPPED:
            continue
        recorded = records.get(path)
        if not recorded:
            unreviewed.append(path)
        elif recorded != git_guard.git("rev-parse", f":{path}") and \
                diff_size(root, recorded, git_guard.git("rev-parse", f":{path}")) > REVIEW_TOLERANCE:
            changed.append(path)
    if unreviewed:
        return f"Run {reviewer} on the staged files before committing: {', '.join(unreviewed)}"
    if changed:
        return f"Changed since its review: {', '.join(changed)}; run {reviewer} on these files again."
    return None

# endregion


# region Hook modes

def deny_reason(missing):
    """Words the refusal for skills that were not loaded."""
    return ("Load these skills first (Skill tool, or Read their digest in .agent-kit/digests/): "
            f"{', '.join(missing)}. Then retry.")


def record_read(project, payload, file_path):
    """Records a Read of a skill, a skill digest or a repository's instructions."""
    file_path = native_path(file_path)
    posix = file_path.replace("\\", "/")
    found = SKILL_FILE.search(posix) or DIGEST_FILE.search(posix)
    if found:
        append_event(project, payload, "skill", found.group(1))
        return
    root = repo_root_of(file_path)
    if root is None or Path(os.path.abspath(file_path)).parent.resolve() != root:
        return
    name = Path(posix).name
    if name == "AGENTS.md" or (name == "CLAUDE.md" and not (root / "AGENTS.md").is_file()):
        record_baseline(project, payload, root, read_events(project, payload))
        append_event(project, payload, "brief", str(root))


def target_path(payload):
    """Returns the absolute path an edit tool writes to, or None."""
    tool_input = payload.get("tool_input") or {}
    target = tool_input.get("file_path") or tool_input.get("notebook_path")
    if not target:
        return None
    path = Path(native_path(target))
    return path if path.is_absolute() else Path(native_path(payload.get("cwd") or os.getcwd())) / path


def check_edit(project, payload):
    """Returns why an edit is refused, or None when it may go ahead."""
    target = target_path(payload)
    root = repo_root_of(target) if target else None
    if root is None:
        return None
    project_root = repo_root_of(project) or Path(project).resolve()
    same = root == project_root or common_dir(root) == common_dir(project_root)
    relative = relative_posix(target, root)
    kit_owner = project_root if same else root
    if (kit_owner / KIT_FOLDER / MANIFEST_FILE).is_file() and matches(relative.casefold(), KIT_PROTECTED):
        return KIT_REASON
    events = read_events(project, payload)
    agent_id = payload.get("agent_id") or ""
    if not same and str(root) not in briefed_roots(events, agent_id):
        return (f"This file is in {root.as_posix()}. Use the Read tool on {root.as_posix()}/AGENTS.md (or CLAUDE.md) "
                "first, then retry.")
    owner = rules_root(root, project)
    missing = [skill for skill in required_skills(relative, owner)
               if skill not in loaded_skills(events, agent_id, payload.get("agent_type") or "")]
    return deny_reason(missing) if missing else None


def command_repository(payload, folder):
    """Returns the root of the repository a shell command works in, as Git reports it, or None outside any."""
    start = native_path(payload.get("cwd") or os.getcwd())
    location = Path(start) / native_path(folder) if folder else Path(start)
    top = run_git(location, "rev-parse", "--show-toplevel")
    return Path(top) if top else None


def check_shell(project, payload):
    """Returns why a shell command is refused, or None: kit writes, and commits or pull requests without skills."""
    command = (payload.get("tool_input") or {}).get("command") or ""
    normalised = command.replace("\\", "/")
    manifest = (Path(project) / KIT_FOLDER / MANIFEST_FILE).is_file()
    if GATE_VARIABLES.search(command):
        return GATE_VARIABLES_REASON
    if manifest and ENTERS_PROTECTED.search(normalised):
        return KIT_REASON
    if manifest and any(path in normalised for path in PROTECTED_COMMAND_PATHS) and WRITE_OPERATORS.search(normalised):
        return KIT_REASON
    invocations = git_guard.git_invocations(command)
    commits = any(subcommand == "commit" for subcommand, _, _, _ in invocations)
    if not commits and not git_guard.PULL_REQUEST.search(command.lower()):
        return None
    root = command_repository(payload, git_guard.command_directory(command, invocations))
    markdown = bool(root) and any(path.lower().endswith(".md") for path in git_guard.changed_paths(root))
    events = read_events(project, payload)
    loaded = loaded_skills(events, payload.get("agent_id") or "", payload.get("agent_type") or "")
    missing = [skill for skill in commit_skills(project, markdown) if skill not in loaded]
    return deny_reason(missing) if missing else None


def pre_tool(payload):
    """Handles PreToolUse: records skill loads and briefings, and returns a refusal reason or None."""
    project = project_dir()
    tool, tool_input = payload.get("tool_name") or "", payload.get("tool_input") or {}
    project_root = repo_root_of(project)
    if project_root:
        record_baseline(project, payload, project_root, read_events(project, payload))
    if tool == "Skill":
        append_event(project, payload, "skill", str(tool_input.get("skill") or "").split(":")[-1])
        return None
    if tool == "Read":
        record_read(project, payload, tool_input.get("file_path") or "")
        return None
    if tool in EDIT_TOOLS:
        return check_edit(project, payload)
    if tool in SHELL_TOOLS:
        return check_shell(project, payload)
    return None


def reset(payload):
    """Handles PostCompact and SessionStart (compact, clear): the loaded skills are forgotten."""
    append_event(project_dir(), payload, "reset", "")


def unloaded_for(root, owner, loaded, untouched, prefix):
    """Lists "path (skills)" for each file of a repository changed during the session whose skills were not loaded;
    files whose content still matches the session's baseline predate the session and are skipped."""
    problems = []
    for path in git_guard.changed_paths(root):
        if untouched.get(path) == git_guard.file_digest(root, path):
            continue
        missing = [skill for skill in required_skills(path, owner) if skill not in loaded]
        if missing:
            problems.append(f"{prefix}{path} ({', '.join(missing)})")
    return problems


def missing_for_changes(payload):
    """Returns the Stop block reason for changed files whose required skills the main session never loaded."""
    if payload.get("stop_hook_active"):
        return None
    project = project_dir()
    events = read_events(project, payload)
    loaded = loaded_skills(events)
    project_root = repo_root_of(project) or Path(project).resolve()
    roots = [project_root] + sorted(Path(root) for root in briefed_roots(events) if Path(root) != project_root
                                    and Path(root).is_dir())
    before = baselines(events)
    problems = []
    for root in roots:
        prefix = "" if root == project_root else f"{root.name}/"
        problems += unloaded_for(root, rules_root(root, project), loaded, before.get(str(root), {}), prefix)
    if not problems:
        return None
    listed = ", ".join(problems[:git_guard.MAX_LISTED_PATHS])
    if len(problems) > git_guard.MAX_LISTED_PATHS:
        listed += f" and {len(problems) - git_guard.MAX_LISTED_PATHS} more"
    return (f"These changed files need skills that were not loaded: {listed}. Load them, re-check those files "
            "against them, then finish.")


def remind(_payload):
    """Returns the SessionStart output that restates the session rules."""
    return {"hookSpecificOutput": {"hookEventName": "SessionStart", "additionalContext": REMINDER}}


def run(mode, payload):
    """Runs one hook mode and returns the JSON object to print, or None."""
    if mode == "pre-tool":
        reason = pre_tool(payload)
        return {"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "deny",
                                       "permissionDecisionReason": reason}} if reason else None
    if mode == "subagent-stop":
        return subagent_stop(payload)
    if mode == "reset":
        return reset(payload)
    if mode == "remind":
        return remind(payload)
    raise ValueError(f"unknown mode '{mode}'")


def main():
    """Reads the hook JSON from standard input and prints any refusal or context. It never fails the process: a gate
    error must not block the session."""
    mode = sys.argv[1] if len(sys.argv) > 1 else ""
    if os.environ.get(BYPASS_VARIABLE, "").lower() == "off":
        return
    try:
        raw = sys.stdin.buffer.read()
        output = run(mode, json.loads(raw) if raw.strip() else {})
        if output:
            sys.stdout.buffer.write((json.dumps(output) + "\n").encode("utf-8"))
    except Exception as error:  # noqa: BLE001 - a gate bug must never block the session
        print(f"skill gate: {error}", file=sys.stderr)

# endregion


if __name__ == "__main__":
    main()
