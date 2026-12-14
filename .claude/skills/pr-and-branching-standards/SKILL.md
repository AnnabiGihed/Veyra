---
name: pr-and-branching-standards
description: 'Apply the organization''s mandatory branching, commit, pull request, and changelog standards: GitFlow
  branch model (main/develop/feature/fix/release) with work-item IDs in branch names, Conventional Commits titles
  and commits, the five-section PR description, the author self-review checklist, PR size limits, and the same-PR
  rule for docs, CHANGELOG, diagrams, and API contracts. Use whenever creating a branch, writing commits, opening
  or updating a pull request, or deciding what must ship together in one PR.'
---

# Pr and branching standards

## Policy adoption

This profile reflects a DevStandards source snapshot. Some source pages are in Target Standards or Work in progress;
source presence alone does not establish organization-wide approval. Apply its mandatory markers where the active
project explicitly adopts that profile, and preserve a different approved repository policy elsewhere.
See the collection source-evidence record for revision and verification scope.

## Applicability

Style rules apply to both selected families. Pivot-specific examples are illustrative for Pivot only; for Bricks use its actual equivalent contracts without importing Pivot. Framework-repository and project-specific branch/test rules apply only in that repository.

Apply `framework-selection` before framework-dependent work. A concrete Pivot or Bricks API below is conditional on that family being selected; it is never permission to import the other family.

Apply this skill whenever a change is being branched, committed, or turned into a pull request. It encodes the organization's *Branching and Team Workflow* and *Pull Request Standards* pages; rule IDs below reference those pages. These are mandatory (🔴) unless marked recommended.

## Branch model (GitFlow)

- Only these branch types exist: `main` (production, protected, tag `vX.Y.Z` on every commit), `develop` (integration, protected, always stable), `feature/WORKITEM-ID-short-desc`, `fix/WORKITEM-ID-short-desc` (from `develop`; from `main` only for hotfixes), `release/vX.Y.Z`. Any other type needs prior Technical Lead approval.
- Every `feature/` and `fix/` branch name carries the originating work-item/ticket identifier in upper case, then a short kebab-case description: `feature/AFSCA-1423-supplier-export`. Never open a branch without a ticket reference.
- Branch from `develop`; **pull requests target `develop`**, never `main` directly (release branches are the only path to `main`). If the repository has no `develop` branch, target the default branch and flag the missing branch model in the PR.
- **One work item, one new branch.** Start every task on a new branch created for it from the up-to-date base
  branch. Never commit or push to the default branch (`master`/`main`), `develop`, or a branch another person
  created or shares; when the work belongs on such a branch, create your own branch from it and open a pull request
  into it. If the user confirms a task has no work item, use `chore/<short-kebab-description>` and say so in the PR.
- Before creating or switching branches, check `git status --short` and the current branch; never carry or commit
  someone else's uncommitted work onto the task branch.
- Keep branches short-lived (target ≤3 working days) and rebased on `develop` before the PR goes ready — merge commits from `develop` into the branch are forbidden.
- Direct pushes to `main`/`develop`, force pushes, and self-merges without external review are forbidden for everyone, including automation and the Technical Lead. Urgency never bypasses review; a force-merge requires an active incident, explicit Technical Lead authorization, and a post-mortem within 48 hours.

## Commits and PR title (Conventional Commits)

- The PR title (which becomes the squash commit) and every commit follow:
  `type(scope): imperative summary (WORKITEM-ID)` — types: `feat`, `fix`, `docs`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`; breaking changes add `!` (`feat(api)!: …`).
- Summary in the imperative mood, under 72 characters, no trailing period. Scope names the domain/module touched.
- Commits are atomic (each compiles and represents one logical step); no "wip"/"fix" noise in the final history.
- Commit messages, PR titles and descriptions, work-item comments and code comments never mention an AI
  assistant or tool (Claude, Codex, Copilot, Anthropic, OpenAI): no `Co-Authored-By` trailer for a tool and no
  "Generated with" line, even when an environment suggests one. The human author owns the change.
- A commit message reports real validation: the tests and builds that ran with their results, and what was
  skipped and why. Never describe a skipped, failing or unverified check as passed.

## PR scope and size

- One PR = exactly one work item and one concern. Never bundle tickets; never mix a feature with opportunistic refactoring of unrelated code.
- Target ≤400 changed lines of production code (excluding generated files). When a delivery would exceed it, prefer splitting or flag the size with a justification under Risks.

## Personal data in Git and PR text

- Commit messages, branch names, PR titles and descriptions, review comments and work-item comments never contain
  personal data from testing or support: home or work addresses, positions, plate numbers, names, e-mail addresses,
  screenshots that show them. Describe the case instead ("a customer address abroad"). Such text is public to everyone
  with repository access and stays in history after a fix.
- Bundling a second concern into a PR is allowed only when the owner asks for it; then say so in **What changed** and
  name the concern, so a reviewer can tell the two apart.

## The five-section description

Every PR description contains, in order, each filled substantively or with `none` plus a one-line justification:

1. **What changed** — functional terms, not code terms ("Suppliers can export their dossier as PDF", not "Added PdfExporter class").
2. **Why it changed** — work-item link and the business reason.
3. **How it was tested** — tests added, scenarios verified (including unhappy paths), manual checks.
4. **What to review carefully** — where the author is uncertain, constrained decisions, unusual patterns; file and line-range specific.
5. **Migration or deployment notes** — migrations, config changes, flags, deployment order, rollback — or `none`.

## Same-PR artifacts (nothing ships separately)

A change that modifies observable behavior (public API, endpoints, CLI, configuration, build output) ships **in the same PR** with:

- the documentation update under `/docs` — a "docs follow-up PR" is not accepted;
- a **CHANGELOG entry under `[Unreleased]`** (Keep a Changelog sections: Added/Changed/Deprecated/Removed/Fixed/Security; human-readable, referencing the work item; breaking changes explicitly called out) — or the explicit note `none — no user-visible change`;
- the regenerated/updated **API contract** (`openapi.yaml` or equivalent) when the API surface changed;
- updated **diagrams** when the structure they depict changed;
- the **ADR** (or a link to it) when the change implements a decision worth recording.

## Author self-review checklist

Complete before the PR is ready (include it, checked, in the PR):

```markdown
### Author self-review
- [ ] I read the diff end-to-end after my last commit
- [ ] All public interfaces/methods/classes added or changed carry doc comments
      (purpose, parameters, returns, domain constraints)
- [ ] Every non-obvious business rule has a comment explaining the why
- [ ] All TODOs include author, date, ticket, and description
- [ ] Documentation under /docs updated in this PR (or "none — no observable behavior change")
- [ ] CHANGELOG entry added under [Unreleased] (or "none — no user-visible change")
- [ ] No secret, credential, or PII committed
- [ ] CI is fully green on the latest commit
```

- A PR with red or skipped required checks is never ready — "flaky test" is a reason to fix the test, not to merge.
- During review, respond to every comment (address or explain the decline); `blocking:` comments must be resolved before merge; push review fixes as new commits, not force-pushed amendments.

## Completion criteria

- Branch name carries the work-item ID and correct prefix; PR targets `develop` (or the deviation is flagged).
- PR title and commits are Conventional Commits with the work-item ID.
- All five description sections are present and substantive.
- Docs, CHANGELOG `[Unreleased]`, contract, diagrams, and ADR ship in this same PR wherever applicable.
- The self-review checklist is present and every line is genuinely satisfied.

## Pivot.Framework repository specifics

The framework repository deviates from the service branch model in ways this skill must respect (verify before acting — they may change):

- The default and protected branch is **`master`**; there is no `develop` branch yet. Branch from and target `master`, and flag the missing GitFlow model in the PR (per the rule above) rather than creating `develop` unilaterally.
- **Releases are tags, not release branches:** pushing `vX.Y.Z` runs `.github/workflows/publish.yml`, which rewrites `<Version>` in *every* `.csproj`, packs and pushes all `Pivot.Framework.*` packages to GitHub Packages with one shared version. Never hand-edit `<Version>`; never tag without a matching `CHANGELOG.md` section.
- **SemVer is per framework, not per package:** a breaking change in any package (public signature, DI behaviour, persisted schema such as outbox/event-history columns, wire format of RabbitMQ messages) is a MAJOR bump for all of them, with a migration note under `### Breaking changes`.
- CI (`test.yml`, `sonarqube.yml`) runs on PRs to `master`/`main`/`develop`; both must be green.
- Work-item IDs: use the tracker key of the work item (e.g. `feature/PIVOT-42-preserve-event-ids`).
- Same-PR artifacts additionally include the affected `pivot-*` skill in both `.agents/skills/` and `.claude/skills/` when a change alters behaviour or API described there, and the README drift table in `pivot-framework` when README is corrected.

## Preserve pre-existing work

Before branching or committing, inspect staged, unstaged and untracked changes. Moving the user's work onto a
task branch does not authorize committing unrelated files. Preserve their staged state as well as their content.
When unrelated staged files exist, use explicit paths and `git commit --only -- <task paths>` or equivalent
verified isolation; `git add <task paths>` followed by plain `git commit` still includes previously staged files.
Inspect the resulting commit and remaining index. A duplicate YAML file is not automatically task-owned:
compare it with the referenced entrypoint, explain its purpose, and leave deletion/unstaging outside scope unless authorized.
