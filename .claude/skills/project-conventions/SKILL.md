---
name: project-conventions
description: Resolve repository conventions and applicable policies before implementation, reviews, releases, or workflow changes. Use when beginning work in an unfamiliar repository or reconciling conflicting guidance.
---

# Project conventions

## Discover the applicable contract

Read the repository's agent instructions, contributor guide, relevant decisions, build configuration,
and task acceptance criteria. Inspect the active branch and local changes before editing.
Use this skill to reconcile guidance, not to impose a particular project's infrastructure or workflow.

- Treat the current user's scope and choices as authoritative. A historical decision does not authorize a new action.
- Apply organization standards only to repositories governed by that organization.
- Preserve the existing runtime, test stack, UI library, identity provider, and deployment platform unless change is requested.
- Apply `framework-selection` before application-framework-dependent work; never combine Bricks and Pivot.
- Record an unresolved conflict with its source and practical effect. Ask only when a real decision is needed.

## Route by task

| Concern | Guidance |
| --- | --- |
| Branches, pull requests, local changes | `github-project-workflow`, or the repository's host-specific process |
| Board fields and mutations | `github-board-operations` when using GitHub Projects |
| Work classification and evidence | Relevant `work-*` skill when a work-management process applies |
| C# package and publish metadata | `dotnet-project-packaging` |
| Desktop UI and tests | `avalonia-desktop` and `avalonia-tests` when using Avalonia |
| UI designs | `penpot-mockups` when Penpot is the chosen design tool |
| Learning state and research | `ai-durable-state-safety` and `ai-evaluation-integrity` when applicable |

Read only relevant skills and references. Do not require a board, sprint, ADR, mockup, or deployment for work
whose repository and task do not require one. Derive repository names, paths, thresholds, runner labels,
timezones, and identity values from the active project; never copy them from another repository.

## Verification and handover

Run checks that establish the requested outcome and applicable repository gates.
Distinguish checks run locally, CI checks, and owner checks. Do not claim one proves the others.
Leave unrelated work intact and report what remains unverified.
Keep reusable guidance in this collection; keep project decisions, environment snapshots, and task evidence
in the consuming repository or work item. Do not maintain identical rule trees by hand.
