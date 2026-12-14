---
name: dev-git-docs-workflow
description: Day-to-day Git and documentation hygiene for any repository - inspecting the working tree before acting,
  staging only the task's files, honest commit messages with real validation results, line-ending normalization on
  Windows, confirming outward or hard-to-reverse actions, and keeping documentation accurate and measured. Use when
  committing, pushing, merging, cleaning up branches or files, or updating project documentation. Branch, commit and
  pull request formats come from pr-and-branching-standards.
---

# Git and documentation workflow

Branch naming, Conventional Commits, the pull request template and the no-attribution rule are defined in
`pr-and-branching-standards`; this skill covers the working habits around them.

## Before touching Git

- Run `git status --short` and `git branch --show-current` first. Other sessions or people may have left staged,
  unstaged or untracked work in the checkout: leave every file you did not create alone, and preserve its staged state.
- Check again after any pause (a usage limit, the user merging a pull request). A Git client such as GitHub Desktop
  can stash uncommitted work when the user pulls or switches branches: look at `git stash list` before recreating
  anything, and restore with `git stash pop`. Run switch, commit and push as separate steps, checking the branch and
  `HEAD` between them, so a moved `HEAD` stops the sequence instead of pushing the wrong commit.
- Start each task on its own new branch (`pr-and-branching-standards`). Never commit to the default branch or to a
  branch someone else owns or shares.

## Commits

- Commit in coherent steps (one fix, one feature slice, one docs pass). Don't mix an unverified change with verified
  ones.
- Stage the task's files by explicit path; never `git add -A` or `git add .`. Review `git diff --cached` before
  committing and the resulting commit afterwards.
- Messages state what changed and why, any bug found or fixed (including one introduced by your own earlier work), and
  the actual validation: test counts, which builds ran, and what was skipped and why.
- On Windows, enforce line endings through `.gitattributes`, mark binary data as `binary`, and renormalize with
  `git add --renormalize <paths>` when a rule changes.
- Never skip hooks or signing unless explicitly told to.

## Outward or hard-to-reverse actions

- Ask before pushing, opening or merging pull requests, rewriting history or deleting branches, unless the user asked
  for that exact action. Authorization for one push or merge does not carry over to the next.
- Check the target first: the current branch, `git log <base>..HEAD`, the merge base, and that the branch is up to date.
- When the user reports a merge, check that your last pushed commit is in the base
  (`git merge-base --is-ancestor <sha> origin/<base>`). A pull request merged while you were pushing leaves that
  commit out; bring it in through the next pull request (cherry-pick it) rather than leaving it on a deleted branch.
- Prefer `--no-ff` merges for a milestone so the merge commit records what was integrated.
- Force-push only your own branch, with `--force-with-lease=<branch>:<expected sha>`, and only when the user asked for
  the rewrite.
- Before deleting files, branches, containers or data, look at what is there. Delete only what is clearly obsolete and
  rebuildable; back up anything that is not versioned.
- To clean up local branches after merges, fetch with `--prune`, confirm each one is in the base
  (`git merge-base --is-ancestor <branch> origin/<base>`; a squash merge needs the pull request state instead), and
  delete with `git branch -d`, never `-D`. Remove a finished worktree only when `git -C <worktree> status --short` is
  empty. On Windows, `git worktree remove` can stop with "Filename too long" after it has already unregistered the
  worktree; delete the leftover folder through the long-path prefix
  (`Remove-Item -LiteralPath "\\?\<absolute path>" -Recurse -Force`) or set `core.longpaths`, then
  `git worktree prune`.
- A new worktree has no git-excluded files: an agent kit, installed skills or local settings are missing there, and
  commit hooks that call them fail. Copy what the hooks need into the worktree (or point the brief at the main
  checkout's skills) before working in it.
- When the main checkout holds someone else's uncommitted work, do not switch or stash it: add a worktree from
  `origin/<base>` for your branch.
- Before a migration or one-time data upgrade first runs against a database that holds real data, take a backup (for
  example `pg_dump -Fc`) and record row counts. Compare them afterwards. Guard the upgrade so a second run, or a run on
  data already in the new shape, changes nothing.

## Documentation

- Keep documentation current with the code in the same change: README (purpose, start, layout), `docs/` (architecture,
  development, operations), API contracts, diagrams, ADRs, CHANGELOG and the agent instructions
  (`docs-as-code`, `docs-api-contracts`, `docs-diagrams-as-code`, `docs-adr`, `docs-root-files`).
- When files move or are renamed, update every path that refers to them, then run the link and Markdown checks
  (`docs-quality-gates`).
- Status and results records are history: add a new dated section rather than rewriting old results.
- Write only measured claims. Numbers come from runs, unknowns stay labeled, and limitations and failures are stated.
- Use relative links so link checkers can verify them.

## Scripted edits

Shell heredocs and PowerShell 5.1 argument passing mangle quotes, apostrophes and backslashes. Put multi-line commit
messages in a file (`git commit -F <file>`) and multi-line edit scripts in a file, assert that every replacement target
was found, and check edited string literals afterwards. Inside a Python edit script that writes C++, spell a
backslash as `chr(92)`, or keep the snippet in a separate file, rather than nesting escapes in string literals.

## Experiments and pre-registration

For experimental work, such as evaluating a learning system:

- Commit a pre-registration (design, seeds, sealed commitments, primary test) **before** a confirming run.
  Commit the result afterwards as its own commit, so history shows the order.
- Results go into a new dated status section with a table, the exact statistics and their limits. Negative and
  null results are recorded with the same care as positive ones. When a later run contradicts an earlier
  "gain", say so in the new section rather than editing the old one.
