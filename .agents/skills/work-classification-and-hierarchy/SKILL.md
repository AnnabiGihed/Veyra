---
name: work-classification-and-hierarchy
description: Classify and link work items using a project's actual hierarchy and completion contracts. Use when creating, reclassifying, parenting, or splitting issues, tasks, bugs, or research work.
---

# Work classification and hierarchy

Read the project's work-management policy and tracker schema. Discover supported types and relationships.
Do not impose a fixed epic/feature/story/task hierarchy on a project that uses a different model.

1. Classify by intent: user outcome, defect against an agreed expectation, improvement, investigation, or implementation task.
2. Define scope, acceptance criteria, verification, owner, and relevant dependencies.
3. Link the required parent using the tracker's native relationship where supported; avoid duplicate or cyclic links.
4. Split work only at independently verifiable boundaries, keeping tests and docs with the implementation delivery.
5. Set initial fields from actual project options and read back the item after mutation.

Ask when the intended behavior or parent requires an owner decision. Do not invent issue types, board IDs,
or an assignee. A bug requires an agreed expectation; new behavior is a scope decision.
Use `github-board-operations` for authorized GitHub mutations and `work-backlog-refinement` for readiness.
