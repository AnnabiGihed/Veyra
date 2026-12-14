---
name: github-actions-workflows
description: Write, harden and review GitHub Actions workflows and composite actions - triggers, least-privilege permissions, pinned actions, secrets and OIDC, runners, concurrency, caching, artifacts, required checks and fork safety. Use when creating or changing files in .github/workflows or .github/actions, or when a check must block a pull request.
---

# GitHub Actions workflows

## Applicability

Use this skill only for GitHub Actions; for Azure Pipelines use `azure-devops-pipelines`. Preserve the project's CI
provider, runners and approval gates. Workflow changes run with repository credentials, so treat them as
security-sensitive and get them reviewed.

## Structure

- One workflow per purpose (checks, release, deployment, documentation), named for what it protects. Keep reusable
  step sequences in a composite action under `.github/actions/<name>/action.yml` or a reusable workflow
  (`workflow_call`), not copied between workflows.
- Trigger narrowly: `pull_request` and `push` on the branches that matter, `paths` filters where they are safe, and
  `workflow_dispatch` for manual runs. A required check must run on every pull request it guards; a `paths` filter on
  a required check can leave pull requests waiting forever.
- Give every job `timeout-minutes` and a `concurrency` group for workflows where a newer run supersedes an older one
  (`cancel-in-progress: true` for checks, never for deployments).

## Permissions and secrets

- Declare `permissions:` at workflow level, as narrow as possible (`{}` or `contents: read`), and widen per job only
  where needed (`pull-requests: write` for comments, `id-token: write` for OIDC, `packages: write` for publishing).
- Prefer OIDC federation to cloud providers over long-lived secrets. Never echo secrets, never pass them to steps
  that do not need them, and never expose them to code from forks.
- `pull_request_target` and `workflow_run` run with write tokens: never check out and execute pull request code in
  them. For pull requests from forks, guard privileged steps with
  `github.event.pull_request.head.repo.full_name == github.repository`.
- Treat event text (titles, branch names, commit messages) as untrusted: pass it through `env:` and quote it; never
  interpolate `${{ github.event.* }}` directly into `run:` scripts.

## Actions and supply chain

- Pin third-party actions to a full commit SHA, with the version in a comment (`uses: owner/action@<sha> # v1.2.3`).
  First-party `actions/*` may use a major tag where the project accepts that; stay consistent within the repository.
- Pin tool versions (`setup-dotnet` from `global.json`, Python version, Node version) so local and CI behaviour match.
- Self-hosted runners must not run untrusted code from forks; label them precisely and keep them out of public
  pull request workflows.

## Reliability

- Fail the job when a check finds problems: no `continue-on-error`, `|| true` or ignored exit codes on a gate. Prove a
  new gate fails on a deliberate defect before relying on it.
- Retry a gate only for a proven environmental cause: match the log line that proves it (an emulator system restart,
  a named service timeout), retry once, keep the first run's report next to the second, and let every other failure
  fail. When a live external service timed out, rerun only the failed jobs (`gh run rerun <id> --failed`) and say so
  in the pull request; never add a blanket retry.
- Cache dependency downloads keyed on lock files; never cache build output that hides a broken clean build.
- Upload test results, coverage and logs as artifacts (`if: always()`), with a retention that suits their use.
- Keep scripts longer than a few lines in versioned files (see `automation-scripts`) instead of inline YAML.

## Deployment jobs

- A job that deploys through a remote helper reads the helper's exit codes, not just success or failure. A negative
  test (a rollback drill, a refused input) passes only on its own code; any other failure fails the job.
- A publish job never moves a released tag: check each image's tag in the registry (`docker buildx imagetools
  inspect`) and push only the missing ones, so a manual re-run of the same commit changes nothing.
- An environment whose deployment branch policy is "protected branches" deploys only from a branch that is actually
  protected; protect it first, or the deploy job is refused.
- Registry clean-up counts package versions, not releases: an image pushed with SBOM and provenance is about three
  versions (the index, the image and the attestations). Size `min-versions-to-keep` for the releases you need.
- Before the first merge that deploys, check that the environment's secrets and variables exist; a job that starts
  before they do fails, and only that job needs a re-run (`gh run rerun <id> --failed`).

## Required checks

- A check that protects a branch must be marked required in branch protection or a ruleset; the workflow alone does
  not block merging. Keep job names stable, because required checks match on name.
- Record which checks are required and why in the repository documentation (`docs-quality-gates`).

## Review checklist

- Least-privilege permissions, timeouts and concurrency are present.
- Third-party actions are SHA-pinned; tool versions are pinned.
- No secret or write token reaches fork code; event text is never interpolated into scripts.
- Gates fail on findings, and required checks run on every guarded pull request.
