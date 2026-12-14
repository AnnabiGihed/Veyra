# github-actions-workflows (digest)

Write, harden and review GitHub Actions workflows and composite actions - triggers, least-privilege permissions, pinned actions, secrets and OIDC, runners, concurrency, caching, artifacts, required checks and fork safety. Use when creating or changing files in .github/workflows or .github/actions, or when a check must block a pull request.


## Structure
- One workflow per purpose (checks, release, deployment, documentation), named for what it protects.
- Trigger narrowly: `pull_request` and `push` on the branches that matter, `paths` filters where they are safe, and
- Give every job `timeout-minutes` and a `concurrency` group for workflows where a newer run supersedes an older one

## Permissions and secrets
- Declare `permissions:` at workflow level, as narrow as possible (`{}` or `contents: read`), and widen per job only
- Prefer OIDC federation to cloud providers over long-lived secrets.
- `pull_request_target` and `workflow_run` run with write tokens: never check out and execute pull request code in
- Treat event text (titles, branch names, commit messages) as untrusted: pass it through `env:` and quote it; never

## Actions and supply chain
- Pin third-party actions to a full commit SHA, with the version in a comment (`uses: owner/action@<sha> # v1.2.3`).
- Pin tool versions (`setup-dotnet` from `global.json`, Python version, Node version) so local and CI behaviour match.
- Self-hosted runners must not run untrusted code from forks; label them precisely and keep them out of public

## Reliability
- Fail the job when a check finds problems: no `continue-on-error`, `|| true` or ignored exit codes on a gate.
- Retry a gate only for a proven environmental cause: match the log line that proves it (an emulator system restart,
- Cache dependency downloads keyed on lock files; never cache build output that hides a broken clean build.
- Upload test results, coverage and logs as artifacts (`if: always()`), with a retention that suits their use.
- Keep scripts longer than a few lines in versioned files (see `automation-scripts`) instead of inline YAML.

## Deployment jobs
- A job that deploys through a remote helper reads the helper's exit codes, not just success or failure.
- A publish job never moves a released tag: check each image's tag in the registry (`docker buildx imagetools
- An environment whose deployment branch policy is "protected branches" deploys only from a branch that is actually
- Registry clean-up counts package versions, not releases: an image pushed with SBOM and provenance is about three
- Before the first merge that deploys, check that the environment's secrets and variables exist; a job that starts

## Required checks
- A check that protects a branch must be marked required in branch protection or a ruleset; the workflow alone does
- Record which checks are required and why in the repository documentation (`docs-quality-gates`).

## Review checklist
- Least-privilege permissions, timeouts and concurrency are present.
- Third-party actions are SHA-pinned; tool versions are pinned.
- No secret or write token reaches fork code; event text is never interpolated into scripts.
- Gates fail on findings, and required checks run on every guarded pull request.

Full skill with explanations and examples: `github-actions-workflows/SKILL.md` in the installed skill folder.
