---
name: automation-scripts
description: Write, test and review repository automation scripts in Python and PowerShell - documentation generators, validators, CI helpers, release and maintenance tools - with argument parsing, exit codes, cross-platform paths, safe file and process handling, dependency pinning and unit tests. Use when creating or changing a .py or .ps1 script that a developer or pipeline runs.
---

# Automation scripts

## Applicability

Scripts are production code for the repository: they get documentation, tests and review like application code.
Follow the language the repository already uses for automation. Keep each script focused on one task.

## Shape of a script

- Start with a docstring or comment-based help stating what it does, its inputs and its side effects.
- Parse arguments explicitly (`argparse`; PowerShell `param()` with `[CmdletBinding()]` and typed, validated
  parameters); provide `--help` and safe defaults. Destructive actions need an explicit flag, and a dry-run option
  when they change files or remote state.
- Return meaningful exit codes: 0 on success, non-zero on any failure, so pipelines fail correctly. In PowerShell set
  `$ErrorActionPreference = 'Stop'` and check `$LASTEXITCODE` after native commands.
- Write results to standard output and diagnostics to standard error; keep output stable for tools that parse it.
- Put logic in functions and guard the entry point (`if __name__ == "__main__":`), so tests can import it.

## Portability and safety

- Use `pathlib` (or `Join-Path`) for paths and resolve them relative to the script or repository root, never to the
  current directory by assumption. Read and write text with an explicit encoding (UTF-8) and newline policy.
- Run processes with argument lists (`subprocess.run([...], check=True)`), never shell strings built from input; in
  PowerShell call native tools with the call operator and separate arguments.
- Constrain paths to the repository when the input could escape it; validate inputs before acting.
- Never print or log secrets; read them from environment variables or the platform's secret store.
- Write files atomically when partial output would break a consumer (write a temporary file, then replace).
- Keep the line endings a file needs on its target: scripts that run on Linux stay LF in every checkout
  (`.gitattributes` `eol=lf`), and scripted edits keep them too. Python's `write_text` on Windows writes CRLF unless
  you pass `newline="\n"`; a CRLF shell script fails on the server.
- Windows PowerShell 5.1 decodes a native command's output as text, so `>` or `Out-File` corrupts binary output
  (`adb exec-out`, `pg_dump -Fc`, archives). Redirect binary output from bash or `cmd /c`, or use
  `Start-Process -RedirectStandardOutput`, and check the result (a database file opens, a hash matches).
- `python -I` implies `-E`, so `PYTHONIOENCODING` and other `PYTHON*` variables are ignored. A script run that way
  sets its own output encoding: `sys.stdout.reconfigure(encoding="utf-8")`.

## Shell scripts in strict mode

With `set -euo pipefail`, a status nobody meant as an error still stops the script:

- A function returns the status of its last command. A final `[[ cond ]] && cmd`, or a pipeline whose `grep` selects
  nothing, fails the caller when nothing went wrong. Use `if` for conditional steps, wrap a `grep` that may
  legitimately match nothing as `{ grep … || true; }`, and end functions with `return 0` where every step may find
  nothing.
- Piping into `grep -q` under `pipefail` lets the early-exiting `grep` kill the writer with SIGPIPE, so a
  membership test can report "absent" for a present item. Test membership with a loop or `case` instead.
- An `EXIT` trap runs after the function that set it has returned, so it cannot read that function's locals
  (`set -u` stops the trap and its clean-up never runs). Keep trap state in script-level variables and clean up in a
  named function.
- Prove each such fix with a regression test that runs the function under the same strict mode, with external
  commands (`docker`, `curl`) stubbed as functions, and show that the test fails on the old code.

## Scripts that run with privileges

A script run as root (through `sudo`, a forced SSH command or a timer) on input someone else controls, such as files
from a repository or an image, is a privilege boundary:

- Install the privileged script itself from a trusted path (a provisioning step), never from the input it checks.
- Read the input on standard input rather than opening paths named in arguments; static analysers report
  argument-supplied paths as path traversal.
- Copy the input into a staging folder, refuse anything that is not a regular file or folder (a symlink lets root
  write elsewhere), and move it into place only after every check passed.
- Check the input against an allow-list of what is needed, not a deny-list of what is dangerous; a deny-list misses
  the next key.
- Give each outcome a caller must tell apart its own exit code (for example "refused", "failed", "rolled back"), so
  an automated caller never reads one failure as another.

## Dependencies

- Prefer the standard library. When packages are needed, pin them in a requirements file (or `pyproject.toml`) and
  document how to install them; pin the interpreter version used in CI.
- In pipelines without registry access, use checksum-verified standalone tools instead of fetching packages on the
  fly.

## Tests

- Unit-test functions with temporary directories and fixtures (`unittest` or `pytest` for Python, Pester for
  PowerShell); cover failure paths and exit codes, not only the happy path.
- Run the script tests in CI; a script that guards a pipeline must have a test proving it fails on bad input.

## Review checklist

- Documented, argument-parsed, with correct exit codes and a dry run for destructive work.
- Portable paths and encodings; no shell injection; no secrets in output.
- Pinned dependencies and tests that run in CI.
