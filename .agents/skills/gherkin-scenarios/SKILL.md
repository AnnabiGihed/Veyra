---
name: gherkin-scenarios
description: Write and review Gherkin scenarios and Reqnroll bindings for agreed business behavior. Use for feature files, Given/When/Then bindings, and behavior-test reviews; preserve the project's language and test stack.
---

# Gherkin scenarios and bindings

## Establish the convention

Read the project's test policy, existing features, and selected framework lifecycle.
Use Gherkin for business behavior where the project chooses it; technical mappings and DI usually belong in ordinary tests.
Preserve the project's language, tags, indentation, and naming. Do not invent a work-item id or demand a tracker.
Project-specific numeric limits are not language requirements.

## Scenarios

- Describe one observable behavior with Given/When/Then and domain vocabulary.
- Use a valid shared Background when useful; keep the state that makes a scenario meaningful explicit.
- Use Rules to group related business rules where useful.
- Give scenarios descriptive titles; require ordinal numbers only if the project does.
- Use Scenario Outlines for behavior with varied inputs and tables for coherent sets of attributes.
- Cover meaningful success, rejection, and boundaries without mirroring every implementation branch.
- Assert audit only when the selected framework's lifecycle has actually stamped it.
- Assert stable error codes/categories and exact message text only when that text is an agreed contract.

## Bindings

Search existing bindings before adding new ones.
Prefer unambiguous Cucumber expressions such as `{int}` and `{string}`, with invariant parsing for dates and decimals.
Do not assume a built-in `{bool}` parameter or use parentheses as regex alternation in a Cucumber expression.
Preserve valid regex bindings in legacy scenarios; anchor new regexes and justify their need.
Keep Given responsible for arrangement, When for the action, and Then for assertions.
Use scenario-local state; avoid ambiguous duplicate bindings. Share common bindings without copying them.
Await asynchronous calls in `Task` methods instead of blocking or using `async void`.
Use the repository's assertion/mocking stack and actual selected-family APIs.

## Files and verification

Names follow the active project layout. Generated `.feature.cs` files are build artifacts: never edit them manually
and follow repository tracking policy.
Apply `csharp-regions` and `csharp-xml-documentation` where adopted.
Run discovery/build and affected scenarios; an unbound/pending step is not a pass.
Templates require substitution and project compilation before being called runnable.
