---
name: github-project-workflow
description: Deliver changes through GitHub branches and pull requests with evidence and independent review. Use when preparing, updating, handing over, or completing a GitHub pull request.
---

# GitHub project workflow

Read `project-conventions` and the active repository's contributor guide before choosing branches or checks.
Discover the repository owner, default branch, protection rules, issue linkage, and required statuses.
Use `pr-and-branching-standards` only where its organizational policy applies.

## Prepare and deliver

1. Inspect local changes; preserve files owned by other work. Identify the authorized task and acceptance criteria.
2. Use the required work-item and sprint gates only when the repository uses them.
3. Create or reuse the correct branch from the verified base. Do not invent a ticket or branch policy.
4. Implement the outcome with its tests, documentation, contracts, and changelog in the same reviewable change.
5. Review the final diff, run applicable checks, and stage the intended files.
6. Create or update a draft pull request when authorized; link the actual work item and map criteria to evidence.
7. Check CI on the current head commit. A previous green run does not validate a newer commit.
8. Hand over with results, remaining checks, risks, and any necessary owner verification.

Use structured body arguments or a body file for multiline pull-request text.
Do not interpolate untrusted titles or descriptions into shell commands.

## Review and completion

Human reviews must express work those humans actually performed. Do not draft fabricated attestations,
approve on another person's behalf, or use two generated comments as evidence of independent review.
Respect the repository's ready-for-review and merge permissions.

If an owner check fails an original acceptance criterion, keep or reopen the task with the failure recorded.
If the owner requests behavior outside the agreed criteria, record a scope decision and create follow-up work
when authorized. Do not close failed acceptance merely because a pull request merged.
Close parent items only against their own evidence. Confirm merge state before reporting a merge.
Remove branches only when authorized and verified obsolete.
