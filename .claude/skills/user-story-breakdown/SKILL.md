---
name: user-story-breakdown
description: Break a story into independently verifiable delivery tasks with owners, dependencies, and acceptance evidence. Use when planning implementation work before execution; do not create tracker items unless authorized.
---

# User story breakdown

Read the story and relevant parent criteria. Identify missing behavior or scope before creating dependent tasks.
Plan around verifiable outcomes rather than creating a task for every tool or arbitrary code layer.

Each task specifies title, purpose, scope in/out, acceptance criteria, verification, owner, and dependencies.
An owner may be a person or an available agent role; do not invent runnable agents that are not installed.
Planning parallel tracks does not authorize spawning agents or writing to another chat.

## Keep delivery coherent

Include implementation, meaningful tests, documentation, contracts, and applicable checks in each delivered change.
Separate investigation or review tasks when they have a real independently verifiable outcome.
Do not merge untested code or defer required documentation merely because tests/docs have their own planning rows.
If separate tasks share one delivery, record their common pull request and completion gate.
Prefer end-to-end feature slices over separate unverified Domain/Application/Persistence deliveries.

Order decisions and prerequisites before dependent implementation; run independent checks in parallel where useful.
Add scaffolding, an architecture decision, or infrastructure only when the story actually needs it.
Use the active project's hierarchy, readiness, and estimate conventions rather than imposing a board model.
Apply `framework-selection` only when the plan requires a framework-dependent decision.

Return the scoped tasks, dependency order, verification, and unresolved decisions.
Use `work-classification-and-hierarchy` when the project calls for tracker-ready contracts.
