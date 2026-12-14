# pr-and-branching-standards (digest)

Apply the organization's mandatory branching, commit, pull request, and changelog standards: GitFlow branch model (main/develop/feature/fix/release) with work-item IDs in branch names, Conventional Commits titles and commits, the five-section PR description, the author self-review checklist, PR size limits, and the same-PR rule for docs, CHANGELOG, diagrams, and API contracts. Use whenever creating a branch, writing commits, opening or updating a pull request, or deciding what must ship together in one PR.



## Branch model (GitFlow)
- Only these branch types exist: `main` (production, protected, tag `vX.Y.Z` on every commit), `develop` (integration, protected, always stable), `feature/WORKITEM-ID-short-desc`, `fix/WORKITEM-ID-short-desc` (from `devel…
- Every `feature/` and `fix/` branch name carries the originating work-item/ticket identifier in upper case, then a short kebab-case description: `feature/AFSCA-1423-supplier-export`.
- Branch from `develop`; **pull requests target `develop`**, never `main` directly (release branches are the only path to `main`).
- **One work item, one new branch.** Start every task on a new branch created for it from the up-to-date base
- Before creating or switching branches, check `git status --short` and the current branch; never carry or commit
- Keep branches short-lived (target ≤3 working days) and rebased on `develop` before the PR goes ready — merge commits from `develop` into the branch are forbidden.
- Direct pushes to `main`/`develop`, force pushes, and self-merges without external review are forbidden for everyone, including automation and the Technical Lead.

## Commits and PR title (Conventional Commits)
- The PR title (which becomes the squash commit) and every commit follow:
- Summary in the imperative mood, under 72 characters, no trailing period.
- Commits are atomic (each compiles and represents one logical step); no "wip"/"fix" noise in the final history.
- Commit messages, PR titles and descriptions, work-item comments and code comments never mention an AI
- A commit message reports real validation: the tests and builds that ran with their results, and what was

## PR scope and size
- One PR = exactly one work item and one concern.
- Target ≤400 changed lines of production code (excluding generated files).

## Personal data in Git and PR text
- Commit messages, branch names, PR titles and descriptions, review comments and work-item comments never contain
- Bundling a second concern into a PR is allowed only when the owner asks for it; then say so in **What changed** and

## The five-section description
1. **What changed** — functional terms, not code terms ("Suppliers can export their dossier as PDF", not "Added PdfExporter class").
2. **Why it changed** — work-item link and the business reason.
3. **How it was tested** — tests added, scenarios verified (including unhappy paths), manual checks.
4. **What to review carefully** — where the author is uncertain, constrained decisions, unusual patterns; file and line-range specific.
5. **Migration or deployment notes** — migrations, config changes, flags, deployment order, rollback — or `none`.

## Same-PR artifacts (nothing ships separately)
- the documentation update under `/docs` — a "docs follow-up PR" is not accepted;
- a **CHANGELOG entry under `[Unreleased]`** (Keep a Changelog sections: Added/Changed/Deprecated/Removed/Fixed/Security; human-readable, referencing the work item; breaking changes explicitly called out) — or the explici…
- the regenerated/updated **API contract** (`openapi.yaml` or equivalent) when the API surface changed;
- updated **diagrams** when the structure they depict changed;
- the **ADR** (or a link to it) when the change implements a decision worth recording.

## Author self-review checklist
Complete before the PR is ready (include it, checked, in the PR):
- A PR with red or skipped required checks is never ready — "flaky test" is a reason to fix the test, not to merge.
- During review, respond to every comment (address or explain the decline); `blocking:` comments must be resolved before merge; push review fixes as new commits, not force-pushed amendments.

## Completion criteria
- Branch name carries the work-item ID and correct prefix; PR targets `develop` (or the deviation is flagged).
- PR title and commits are Conventional Commits with the work-item ID.
- All five description sections are present and substantive.
- Docs, CHANGELOG `[Unreleased]`, contract, diagrams, and ADR ship in this same PR wherever applicable.
- The self-review checklist is present and every line is genuinely satisfied.

## Pivot.Framework repository specifics
- The default and protected branch is **`master`**; there is no `develop` branch yet.
- **Releases are tags, not release branches:** pushing `vX.Y.Z` runs `.github/workflows/publish.yml`, which rewrites `<Version>` in *every* `.csproj`, packs and pushes all `Pivot.Framework.*` packages to GitHub Packages w…
- **SemVer is per framework, not per package:** a breaking change in any package (public signature, DI behaviour, persisted schema such as outbox/event-history columns, wire format of RabbitMQ messages) is a MAJOR bump fo…
- CI (`test.yml`, `sonarqube.yml`) runs on PRs to `master`/`main`/`develop`; both must be green.
- Work-item IDs: use the tracker key of the work item (e.g. `feature/PIVOT-42-preserve-event-ids`).
- Same-PR artifacts additionally include the affected `pivot-*` skill in both `.agents/skills/` and `.claude/skills/` when a change alters behaviour or API described there, and the README drift table in `pivot-framework`…


Full skill with explanations and examples: `pr-and-branching-standards/SKILL.md` in the installed skill folder.
