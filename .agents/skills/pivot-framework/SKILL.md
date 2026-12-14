---
name: pivot-framework
description: Pivot.Framework only after explicit user selection. Entry point and map of Pivot.Framework (the .NET
  Clean Architecture NuGet package family; 3.x targets .NET 11, 2.2.0 is the last .NET 10 release). Use first whenever
  a task touches this repository or a service built
  on Pivot.Framework packages — to find which package owns a concept, the dependency graph between packages, repo-wide
  coding conventions, build/test/publish commands, the end-to-end recipe for wiring a new service, and the list
  of places where README.md is out of date with the source. Routes to the per-package pivot-* skills.
---

# Pivot framework

Read the active repository instructions and selected package/version before provider-specific guidance.
Use `source-verification` for version-sensitive APIs and suspected upstream defects.
The detailed guide records contract examples, not proof of compatibility with an uninspected package version.

## Choose the relevant section

- Applicability
- Package map → skill to load
- Dependency graph (project references)
- Repo-wide coding conventions (follow them for every change)
- Build, test, publish
- Recipe: wiring a new write-side service (HTTP)
- Known README drift (verified against source)
- Known defects worth knowing (verified)
- House engineering standards (merged skills, aligned with Pivot.Framework)

Read the applicable sections of [the detailed guide](references/detailed-guide.md), including prerequisites,
rather than unrelated integrations. In a project prepared by the collection's setup, the per-package `pivot-*` skills
are installed for the Pivot packages the project references; when the task adds a package whose skill is missing, say
so and re-run the setup after adding the package reference (or add its group with `--with`, for example
`--with pivot-auth`) before relying on the package's API. Do not copy private API examples until the source or package contract
is verified. The existing framework choice and project scope still govern the work.
