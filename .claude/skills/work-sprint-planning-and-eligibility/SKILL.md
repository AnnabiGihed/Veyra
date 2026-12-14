---
name: work-sprint-planning-and-eligibility
description: Plan iterations and check execution eligibility where a project uses sprints. Use before starting or resuming governed sprint work, or when assigning scope and capacity to an iteration.
---

# Sprint planning and eligibility

Apply an active-sprint gate only when the project's process requires it.
If it uses continuous flow, follow its work-in-progress and readiness rules instead.
Read actual tracker iterations and the project timezone; never infer current eligibility from an old handover.

Before governed execution, verify the work-item contract, assignment, readiness, dependencies, release alignment,
and active iteration using `start <= now < end`. Report unknown fields as unknown.
Do not change dates, invent an iteration, or move work merely to make a gate pass.

For planning, define the iteration goal, boundaries, available capacity, selected scope, dependencies, and owner decisions.
Use the project's iteration length and estimate scale. Record any scope change explicitly.
At an iteration boundary, leave a safe checkpoint and follow `work-sprint-review-and-carryover`.
Committing or pushing a checkpoint still follows the current task authorization and repository policy.
