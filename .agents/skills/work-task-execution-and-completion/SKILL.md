---
name: work-task-execution-and-completion
description: Track task execution, blockers, verification, completion, cancellation, and reopening. Use when starting, pausing, handing over, closing, or reopening a work item.
---

# Task execution and completion

Read the task's agreed criteria and project workflow. Apply `work-sprint-planning-and-eligibility`
only if sprint eligibility is required. Use real tracker states, owners, dates, and timezone.

- Start with a verifiable contract and authorized scope; record the actual start and current focus.
- Record a blocker with evidence, owner, and an observable unblock condition.
- Enter review when the deliverable is awaiting review; do not represent pending checks as passed.
- Complete only after the original criteria and required verification are evidenced.
- Cancel with a reason and parent-scope effect, using the tracker's cancellation semantics.
- Reopen when original acceptance fails; remove completion claims and record the remaining verification.
- Validate each parent against its own criteria; child closure alone does not prove parent completion.

A merged pull request does not prove acceptance. If a tracker automatically closes a task before an outstanding
original criterion passes, reopen it and record the failure or pending verification.
When a user asks for genuinely new behavior, record a scope decision and create follow-up work when authorized;
do not relabel an unmet original criterion as new scope to make completion look successful.

Keep planned and actual dates distinguishable when the tracker supports separate fields.
Use `github-project-workflow` for GitHub delivery and `github-board-operations` for authorized mutations.
