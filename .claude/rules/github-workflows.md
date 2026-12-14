---
paths:
  - "**/.github/workflows/*.yml"
  - "**/.github/workflows/*.yaml"
  - "**/.github/actions/**/action.yml"
  - "**/.github/actions/**/action.yaml"
---

# GitHub Actions workflows

Read `github-actions-workflows` before changing a workflow or composite action.

- Declare least-privilege `permissions:` at workflow level and widen per job only where needed.
- Pin third-party actions to a full commit SHA with the version in a comment; pin tool versions.
- Give every job `timeout-minutes`; use `concurrency` to cancel superseded check runs, never deployments.
- Never run fork code with secrets or write tokens, and never interpolate `${{ github.event.* }}` text into `run:`
  scripts; pass it through `env:`.
- Gates fail on findings: no `continue-on-error` or ignored exit codes. Required checks run on every pull request
  they guard.
