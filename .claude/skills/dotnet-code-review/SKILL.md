---
name: dotnet-code-review
description: Perform a structured .NET code review that finds architecture, correctness, security, performance,
  and testing issues, and reports them with severity, location, and concrete fixes. Use whenever reviewing a pull
  request, auditing existing C#/.NET or Blazor code, self-reviewing changes before finalizing a PR, or when asked
  to check, review, or assess code quality.
---

# Dotnet code review

Read the active repository instructions and selected package/version before provider-specific guidance.
Use `source-verification` for version-sensitive APIs and suspected upstream defects.
The detailed guide records contract examples, not proof of compatibility with an uninspected package version.

## Choose the relevant section

- Applicability
- Rules
- Severity rubric
- Review workflow
- What to look for
- Output format
- Example finding
- Completion criteria
- Example prompts
- Authentication check (Pivot.Framework / Keycloak)
- Pivot.Framework usage findings
- Blazor UI findings
- Domain modeling findings

Read the applicable sections of [the detailed guide](references/detailed-guide.md), including prerequisites,
rather than unrelated integrations. Do not copy private API examples until the source or package contract
is verified. The existing framework choice and project scope still govern the work.
