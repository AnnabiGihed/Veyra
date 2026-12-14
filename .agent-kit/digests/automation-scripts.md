# automation-scripts (digest)

Write, test and review repository automation scripts in Python and PowerShell - documentation generators, validators, CI helpers, release and maintenance tools - with argument parsing, exit codes, cross-platform paths, safe file and process handling, dependency pinning and unit tests. Use when creating or changing a .py or .ps1 script that a developer or pipeline runs.


## Shape of a script
- Start with a docstring or comment-based help stating what it does, its inputs and its side effects.
- Parse arguments explicitly (`argparse`; PowerShell `param()` with `[CmdletBinding()]` and typed, validated
- Return meaningful exit codes: 0 on success, non-zero on any failure, so pipelines fail correctly.
- Write results to standard output and diagnostics to standard error; keep output stable for tools that parse it.
- Put logic in functions and guard the entry point (`if __name__ == "__main__":`), so tests can import it.

## Portability and safety
- Use `pathlib` (or `Join-Path`) for paths and resolve them relative to the script or repository root, never to the
- Run processes with argument lists (`subprocess.run([...], check=True)`), never shell strings built from input; in
- Constrain paths to the repository when the input could escape it; validate inputs before acting.
- Never print or log secrets; read them from environment variables or the platform's secret store.
- Write files atomically when partial output would break a consumer (write a temporary file, then replace).
- Keep the line endings a file needs on its target: scripts that run on Linux stay LF in every checkout
- Windows PowerShell 5.1 decodes a native command's output as text, so `>` or `Out-File` corrupts binary output
- `python -I` implies `-E`, so `PYTHONIOENCODING` and other `PYTHON*` variables are ignored.

## Shell scripts in strict mode
- A function returns the status of its last command.
- Piping into `grep -q` under `pipefail` lets the early-exiting `grep` kill the writer with SIGPIPE, so a
- An `EXIT` trap runs after the function that set it has returned, so it cannot read that function's locals
- Prove each such fix with a regression test that runs the function under the same strict mode, with external

## Scripts that run with privileges
- Install the privileged script itself from a trusted path (a provisioning step), never from the input it checks.
- Read the input on standard input rather than opening paths named in arguments; static analysers report
- Copy the input into a staging folder, refuse anything that is not a regular file or folder (a symlink lets root
- Check the input against an allow-list of what is needed, not a deny-list of what is dangerous; a deny-list misses
- Give each outcome a caller must tell apart its own exit code (for example "refused", "failed", "rolled back"), so

## Dependencies
- Prefer the standard library.
- In pipelines without registry access, use checksum-verified standalone tools instead of fetching packages on the

## Tests
- Unit-test functions with temporary directories and fixtures (`unittest` or `pytest` for Python, Pester for
- Run the script tests in CI; a script that guards a pipeline must have a test proving it fails on bad input.

## Review checklist
- Documented, argument-parsed, with correct exit codes and a dry run for destructive work.
- Portable paths and encodings; no shell injection; no secrets in output.
- Pinned dependencies and tests that run in CI.

Full skill with explanations and examples: `automation-scripts/SKILL.md` in the installed skill folder.
