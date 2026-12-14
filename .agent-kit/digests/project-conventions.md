# project-conventions (digest)

Resolve repository conventions and applicable policies before implementation, reviews, releases, or workflow changes. Use when beginning work in an unfamiliar repository or reconciling conflicting guidance.


## Discover the applicable contract
- Treat the current user's scope and choices as authoritative.
- Apply organization standards only to repositories governed by that organization.
- Preserve the existing runtime, test stack, UI library, identity provider, and deployment platform unless change is requested.
- Apply `framework-selection` before application-framework-dependent work; never combine Bricks and Pivot.
- Record an unresolved conflict with its source and practical effect.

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


Full skill with explanations and examples: `project-conventions/SKILL.md` in the installed skill folder.
