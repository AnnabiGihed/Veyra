# work-task-execution-and-completion (digest)

Track task execution, blockers, verification, completion, cancellation, and reopening. Use when starting, pausing, handing over, closing, or reopening a work item.

- Start with a verifiable contract and authorized scope; record the actual start and current focus.
- Record a blocker with evidence, owner, and an observable unblock condition.
- Enter review when the deliverable is awaiting review; do not represent pending checks as passed.
- Complete only after the original criteria and required verification are evidenced.
- Cancel with a reason and parent-scope effect, using the tracker's cancellation semantics.
- Reopen when original acceptance fails; remove completion claims and record the remaining verification.
- Validate each parent against its own criteria; child closure alone does not prove parent completion.

Full skill with explanations and examples: `work-task-execution-and-completion/SKILL.md` in the installed skill folder.
