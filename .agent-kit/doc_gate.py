"""Documentation gate for staged changes, called by git_guard.py from the pre-commit and commit-msg hooks.

It applies the csharp-xml-documentation, csharp-regions and docs-root-files skills to the files a commit changes:
every staged C# file must be fully documented and regioned (touching a type means bringing the whole type up to the
standard), production changes need a changelog entry or a stated reason when the project keeps a changelog, and staged
Markdown must pass the repository's Markdownlint configuration when a Markdownlint runner is available.
Project-specific values come from .agent-kit/config.json, written by the ai-kit installer.
"""
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

GENERATED = re.compile(r"(\.g\.cs|\.Designer\.cs|\.feature\.cs|AssemblyInfo\.cs|GlobalUsings\.cs)$|/(Migrations|obj|bin)/")
TYPE_DECLARATION = re.compile(
    r"^(?:(?:public|private|protected|internal|static|sealed|abstract|partial|readonly|ref|unsafe|new|file)\s+)*"
    r"(?P<kind>class|struct|interface|enum|record(?:\s+(?:struct|class))?)\s+(?P<name>[A-Za-z_]\w*)")
DELEGATE_START = re.compile(r"^(?:(?:public|private|protected|internal|new)\s+)*delegate\s")
IDENTIFIER = re.compile(r"[A-Za-z_]\w*")
VISIBILITY = re.compile(r"\b(public|protected|internal)\b")
DECLARATION_END = re.compile(r"[(={]")
LEADING_ATTRIBUTES = re.compile(r"^(?:\[[^\]]*\]\s*)+")
# Multi-line constructs and the text that closes them: block comments, raw strings and verbatim strings.
OPENERS = ((re.compile(r"/\*"), "*/"), (re.compile(r'\$*"""'), '"""'), (re.compile(r'(?:\$@|@\$|@)"'), '"'))
VERBATIM_END = re.compile(r'(?<!")"(?!")')
STRING = re.compile(r'\$?"(?:\\.|[^"\\])*"')
CHARACTER = re.compile(r"'(?:\\.|[^'\\])+'")
HEADER_LABELS = {"Author": re.compile(r"\bAuthor\s*:\s*\S"), "Date": re.compile(r"\bDate\s*:\s*\d{2}-\d{4}\b"),
                 "Purpose": re.compile(r"\bPurpose\s*:\s*\S")}
AI_AUTHOR = re.compile(r"\bAuthor\s*:.*\b(claude|codex|copilot|anthropic|openai|chatgpt|ai|unknown)\b", re.IGNORECASE)
DEFAULT_CONFIG = {
    "default_branch": "master",
    "protected_branches": ["master", "main", "develop"],
    "production_paths": ["src/"],
    "excluded_paths": [".azdo/", ".github/", "src/.azdo/"],
    "test_path_pattern": "test",
    "production_suffixes": [".cs", ".razor", ".cshtml", ".css", ".js", ".ts", ".tsx", ".json", ".csproj", ".py",
                            ".sql"],
    "changelog": "CHANGELOG.md",
}
_config = None
CHANGELOG_EXEMPTION = re.compile(r"^Changelog:\s*none\b\s*[-—:]\s*\S.{4,}", re.IGNORECASE | re.MULTILINE)


# region Staged state

def git(*args):
    """Runs Git in the repository being committed to (hooks run from its top level)."""
    result = subprocess.run(["git", *args], capture_output=True, text=True, encoding="utf-8")
    return result.stdout if result.returncode == 0 else ""


def repo_root():
    return Path(git("rev-parse", "--show-toplevel").strip())


def load_config():
    """Returns the project's .agent-kit/config.json merged over the defaults."""
    global _config
    if _config is None:
        path = repo_root() / ".agent-kit" / "config.json"
        if not path.is_file():
            path = Path(__file__).resolve().parent / "config.json"  # a linked worktree runs the main checkout's kit
        overrides = json.loads(path.read_text(encoding="utf-8")) if path.is_file() else {}
        _config = {**DEFAULT_CONFIG, **overrides}
    return _config


def staged_files():
    """Returns the added, copied, modified and renamed paths of the commit being made."""
    return [line for line in git("diff", "--cached", "--name-only", "--diff-filter=ACMR").splitlines() if line]


def staged_content(path):
    return git("show", f":{path}")

# endregion


# region C# scanning

class CodeScanner:
    """Blanks strings, characters and comments out of C# lines, carrying multi-line comments and strings from one
    line to the next, so braces and parentheses can be counted."""

    def __init__(self):
        self.closer = None  # The text that ends the open multi-line construct, if any.

    def scan(self, line):
        code, index = [], 0
        while index < len(line):
            index = self._close(line, index) if self.closer else self._advance(line, index, code)
        return "".join(code)

    def _close(self, line, index):
        """Skips to the end of the open construct, or to the end of the line when it continues."""
        rest = line[index:]
        if self.closer == '"':
            match = VERBATIM_END.search(rest)
            end = match.end() if match else -1
        else:
            found = rest.find(self.closer)
            end = found + len(self.closer) if found >= 0 else -1
        if end < 0:
            return len(line)
        self.closer = None
        return index + end

    def _advance(self, line, index, code):
        """Consumes one token outside any construct and returns the next index."""
        rest = line[index:]
        if rest.startswith("//"):
            return len(line)
        for opener, closer in OPENERS:
            match = opener.match(rest)
            if match:
                self.closer = closer
                return index + match.end()
        if rest.startswith(('"', '$"')):
            match = STRING.match(rest)
            code.append('""')
            return index + (match.end() if match else len(rest))
        if rest.startswith("'"):
            match = CHARACTER.match(rest)
            code.append("' '")
            return index + (match.end() if match else 1)
        code.append(line[index])
        return index + 1


def code_lines(text):
    """Yields (line, code) pairs where code has strings, characters and comments blanked out. XML documentation lines
    keep their text in `line`."""
    scanner = CodeScanner()
    for line in text.splitlines():
        yield line, scanner.scan(line)


def delegate_name(declaration):
    """Returns the name of a delegate declared on this line (`delegate Task<int> Load<T>(...)` gives `Load`)."""
    start = DELEGATE_START.match(declaration)
    if not start or "(" not in declaration:
        return None
    head = declaration[start.end():].split("(", 1)[0].rstrip()
    if head.endswith(">") and "<" in head:
        head = head[:head.rfind("<")]  # Drop the delegate's own type parameters.
    names = IDENTIFIER.findall(head)
    return names[-1] if len(names) >= 2 else None  # A return type, then the name.


def is_visible(code):
    """Tells whether a member declaration is public, protected or internal (keywords before its body or value)."""
    return bool(VISIBILITY.search(DECLARATION_END.split(code, maxsplit=1)[0]))


def is_attribute_line(stripped):
    """Tells whether a line belongs to an attribute list, including the last line of a multi-line attribute."""
    return not stripped.startswith("///") and (stripped.startswith("[") or stripped.endswith("]"))


def is_directive_line(stripped):
    """Tells whether a line is a conditional-compilation directive; regions are not skipped."""
    return stripped.startswith(("#if", "#elif", "#else", "#endif"))


def preceding_documentation(lines, index):
    """Returns the `///` block directly above the declaration at `index`, skipping its attribute lines and the
    preprocessor lines (`#if`, `#else`, `#endif`) that make an attribute conditional."""
    position = index - 1
    while position >= 0 and (is_attribute_line(lines[position].strip()) or is_directive_line(lines[position].strip())):
        position -= 1
    block = []
    while position >= 0 and lines[position].strip().startswith("///"):
        block.insert(0, lines[position].strip())
        position -= 1
    return "\n".join(block)


class CSharpChecker:
    """Walks one C# file line by line, tracking braces, parentheses, regions and the enclosing types, and records
    missing type headers, member documentation and regions."""

    def __init__(self, path, text):
        self.path, self.file_type = path, Path(path).name.split(".")[0]
        self.lines, self.codes = [], []
        for line, code in code_lines(text):
            self.lines.append(line)
            self.codes.append(code)
        self.depth = self.parens = self.regions = 0
        self.types = []  # Enclosing types: kind, name, body depth, region count at body start.
        self.pending = None  # A declared type whose body has not opened yet.
        self.statement_start = True
        self.problems = []

    def check(self):
        for number, (line, code) in enumerate(zip(self.lines, self.codes), start=1):
            self._line(number, line.strip(), code)
        return self.problems

    def _line(self, number, stripped, code):
        # Leading attributes on the declaration's own line don't change what is being declared.
        declaration = LEADING_ATTRIBUTES.sub("", code.strip())
        if not declaration and code.strip():
            self.statement_start = self.parens == 0
            return
        if stripped.startswith(("#region", "#endregion")):
            self.regions += 1 if stripped.startswith("#region") else -1
            return
        if not declaration or stripped.startswith("#"):
            return
        self._declaration(number, declaration)
        self._count(code)
        self.statement_start = declaration.endswith((";", "{", "}", "]")) and self.parens == 0

    def _declaration(self, number, declaration):
        current = self.types[-1] if self.types else None
        at_member_level = current is not None and self.depth == current["body"] and self.parens == 0
        can_declare = self.parens == 0 and self.statement_start
        type_match = TYPE_DECLARATION.match(declaration) if can_declare else None
        if type_match:
            name = type_match.group("name")
        elif can_declare:
            name = delegate_name(declaration)
        else:
            name = None
        if name:
            self._type(number, declaration, name, type_match)
            if at_member_level and current["kind"] != "enum" and self.regions <= current["regions"]:
                self._problem(number, f"nested type '{name}' is outside a #region (Nested Types).")
        elif at_member_level and (self.statement_start or current["kind"] == "enum") \
                and not declaration.startswith(("{", "}", ")", ",")):
            self._member(number, declaration, current)

    def _type(self, number, declaration, name, type_match):
        documentation = preceding_documentation(self.lines, number - 1)
        secondary_part = (type_match and " partial " in f" {declaration} " and name != self.file_type
                          and not self.path.endswith(".razor.cs"))
        if secondary_part:
            if "<summary>" not in documentation:
                self._problem(number, f"partial type '{name}' has no <summary>.")
        else:
            missing = [label for label, pattern in HEADER_LABELS.items() if not pattern.search(documentation)]
            if missing:
                self._problem(number, f"type '{name}' lacks the {'/'.join(missing)} header "
                                      "(Author : name, Date : MM-yyyy, Purpose : text).")
            if AI_AUTHOR.search(documentation):
                self._problem(number, f"type '{name}' names a tool or no one as Author; use the developer from "
                                      "git config user.name.")
        if type_match:
            self.pending = {"kind": type_match.group("kind").split()[0], "name": name}

    def _member(self, number, declaration, current):
        visible = current["kind"] in ("interface", "enum") or is_visible(declaration)
        if visible and "///" not in preceding_documentation(self.lines, number - 1):
            self._problem(number, f"member '{declaration[:60]}' of '{current['name']}' has no XML documentation.")
        if current["kind"] != "enum" and self.regions <= current["regions"]:
            self._problem(number, f"member '{declaration[:60]}' of '{current['name']}' is outside a #region.")

    def _count(self, code):
        for character in code:
            if character == "{":
                self._open_brace()
            elif character == "}":
                if self.types and self.depth == self.types[-1]["body"]:
                    self.types.pop()
                self.depth -= 1
            elif character in "()":
                self.parens = self.parens + 1 if character == "(" else max(self.parens - 1, 0)
            elif character == ";" and self.parens == 0 and self.depth == self._body_depth():
                self.pending = None  # A record or type without a body.

    def _open_brace(self):
        self.depth += 1
        if self.pending is not None:
            self.types.append({**self.pending, "body": self.depth, "regions": self.regions})
            self.pending = None

    def _body_depth(self):
        return self.types[-1]["body"] if self.types else self.depth

    def _problem(self, number, message):
        self.problems.append(f"{self.path}:{number}: {message}")


def check_csharp(path, text):
    """Returns the documentation and region problems of one C# file."""
    return [] if "<auto-generated" in text else CSharpChecker(path, text).check()

# endregion


# region Gate checks

def check_staged_csharp(files):
    problems = []
    for path in files:
        if path.endswith(".cs") and not GENERATED.search("/" + path):
            problems.extend(check_csharp(path, staged_content(path)))
    return problems


def is_production(path):
    """Tells whether a path is shipped code: under a production path, not excluded, not in a test folder."""
    config = load_config()
    if not path.endswith(tuple(config["production_suffixes"])):
        return False
    if not any(path.startswith(prefix) for prefix in config["production_paths"]):
        return False
    if any(path.startswith(prefix) for prefix in config["excluded_paths"]):
        return False
    folders = path.split("/")[:-1]
    return not any(re.search(config["test_path_pattern"], folder, re.IGNORECASE) for folder in folders)


def check_changelog(message, files):
    """Requires a changelog change, or a 'Changelog: none - <reason>' line, for production changes when the project
    keeps a changelog."""
    changelog = load_config()["changelog"]
    if not changelog or not (repo_root() / changelog).is_file():
        return []
    if Path(git("rev-parse", "--git-path", "MERGE_HEAD").strip()).exists() or changelog in files:
        return []
    production = [path for path in files if is_production(path)]
    if production and not CHANGELOG_EXEMPTION.search(message):
        return [f"Production files changed ({', '.join(production[:3])}{'…' if len(production) > 3 else ''}) without a "
                f"{changelog} entry under [Unreleased]. Add one, or explain in the commit message with a line such as "
                "'Changelog: none - internal refactoring without visible change'."]
    return []


def check_markdown(files):
    """Lints staged Markdown with the project's own runner, or markdownlint-cli2; returns (problems, warning)."""
    markdown = [path for path in files if path.lower().endswith(".md")]
    if not markdown:
        return [], None
    root = repo_root()
    if (root / "src/.azdo/documentation/lint_markdown.py").is_file():
        return lint_with_project_script(root, markdown)
    runner = shutil.which("markdownlint-cli2")
    if not runner:
        return [], ("No Markdownlint runner found, so staged Markdown was not linted. Install one with: "
                    "npm install --global markdownlint-cli2")
    # Windows npm launchers are batch files with a shorter command-line limit.
    problems = []
    batch = []
    command_length = len(runner) + 2
    for path in markdown:
        argument_length = len(path) + 3
        if batch and command_length + argument_length > 7000:
            problems.extend(lint_markdown_batch(root, runner, batch))
            batch = []
            command_length = len(runner) + 2
        batch.append(path)
        command_length += argument_length
    problems.extend(lint_markdown_batch(root, runner, batch))
    return problems, None


def lint_markdown_batch(root, runner, paths):
    """Runs Markdownlint for a batch of staged paths and returns any reported problems."""
    result = subprocess.run([runner, *paths], cwd=root, capture_output=True, text=True, encoding="utf-8",
                            errors="replace")
    if result.returncode == 0:
        return []
    output = "\n".join(part for part in (result.stdout.strip(), result.stderr.strip()) if part)
    return [f"Markdownlint found problems in staged Markdown:\n{output}"]


def lint_with_project_script(root, markdown):
    """Uses the repository's pinned Markdownlint bundle through its own lint script, as its pipeline does."""
    bundle = Path(os.environ.get("MARKDOWNLINT_BUNDLE", root / ".tmp/documentation-tools/markdownlint-action.mjs"))
    if not bundle.is_file():
        return [], ("Markdownlint is not installed locally, so staged Markdown was not linted. Install it with: "
                    "python src/.azdo/documentation/install_markdownlint.py --destination .tmp/documentation-tools")
    # The lint script only writes reports inside the checkout; .tmp/ is git-ignored.
    (root / ".tmp").mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(dir=root / ".tmp", prefix="doc-gate-") as directory:
        manifest, report = Path(directory) / "files.json", Path(directory) / "report.txt"
        manifest.write_text(json.dumps(markdown), encoding="utf-8")
        result = subprocess.run([sys.executable, "src/.azdo/documentation/lint_markdown.py", "--tool", "markdownlint",
                                 "--manifest", str(manifest), "--report", str(report)], cwd=root, capture_output=True,
                                text=True, encoding="utf-8", errors="replace",
                                env={**os.environ, "MARKDOWNLINT_BUNDLE": str(bundle)})
    if result.returncode != 0:
        output = "\n".join(part for part in (result.stdout.strip(), result.stderr.strip()) if part)
        return [f"Markdownlint found problems in staged Markdown:\n{output}"], None
    return [], None

# endregion
