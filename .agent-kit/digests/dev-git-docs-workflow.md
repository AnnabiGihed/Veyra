# dev-git-docs-workflow (digest)

Day-to-day Git and documentation hygiene for any repository - inspecting the working tree before acting, staging only the task's files, honest commit messages with real validation results, line-ending normalization on Windows, confirming outward or hard-to-reverse actions, and keeping documentation accurate and measured. Use when committing, pushing, merging, cleaning up branches or files, or updating project documentation. Branch, commit and pull request formats come from pr-and-branching-standards.


## Before touching Git
- Run `git status --short` and `git branch --show-current` first.
- Check again after any pause (a usage limit, the user merging a pull request).
- Start each task on its own new branch (`pr-and-branching-standards`).

## Commits
- Commit in coherent steps (one fix, one feature slice, one docs pass).
- Stage the task's files by explicit path; never `git add -A` or `git add .`.
- Messages state what changed and why, any bug found or fixed (including one introduced by your own earlier work), and
- On Windows, enforce line endings through `.gitattributes`, mark binary data as `binary`, and renormalize with
- Never skip hooks or signing unless explicitly told to.

## Outward or hard-to-reverse actions
- Ask before pushing, opening or merging pull requests, rewriting history or deleting branches, unless the user asked
- Check the target first: the current branch, `git log <base>..HEAD`, the merge base, and that the branch is up to date.
- When the user reports a merge, check that your last pushed commit is in the base
- Prefer `--no-ff` merges for a milestone so the merge commit records what was integrated.
- Force-push only your own branch, with `--force-with-lease=<branch>:<expected sha>`, and only when the user asked for
- Before deleting files, branches, containers or data, look at what is there.
- To clean up local branches after merges, fetch with `--prune`, confirm each one is in the base
- A new worktree has no git-excluded files: an agent kit, installed skills or local settings are missing there, and
- When the main checkout holds someone else's uncommitted work, do not switch or stash it: add a worktree from
- Before a migration or one-time data upgrade first runs against a database that holds real data, take a backup (for

## Documentation
- Keep documentation current with the code in the same change: README (purpose, start, layout), `docs/` (architecture,
- When files move or are renamed, update every path that refers to them, then run the link and Markdown checks
- Status and results records are history: add a new dated section rather than rewriting old results.
- Write only measured claims.
- Use relative links so link checkers can verify them.


## Experiments and pre-registration
- Commit a pre-registration (design, seeds, sealed commitments, primary test) **before** a confirming run.
- Results go into a new dated status section with a table, the exact statistics and their limits.

Full skill with explanations and examples: `dev-git-docs-workflow/SKILL.md` in the installed skill folder.
