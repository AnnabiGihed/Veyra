# Bricks unit and component tests

Use after explicit Bricks selection. Preserve the existing test runner, assertion library, mocks, and layout.
For a new governed FAVV service, use the approved Reqnroll/xUnit business-testing stack.
Read `gherkin-scenarios` for shared scenario conventions; do not copy a Pivot example's types into Bricks.

## Test the selected generation

Verify whether the application uses modern FASFC.Bricks or legacy Bricks.Persistence before writing fixtures.
Inspect the package version and actual domain, Result, repository, and unit-of-work APIs.
Factory, audit, event, and error-message contracts differ; never infer them from the other family.

- Domain behavior: construct valid prerequisites through real factories; assert the outcome and relevant state/events.
- Audit values: assert only after the lifecycle operation that actually stamps audit in this generation.
- Expected failures: assert stable error codes and failure category; assert exact messages when they are contractual.
- Handlers: fake owned repositories/units of work and verify their observable result and committed effect.
- Technical tests: mappings, serialization, DI, middleware, and adapters use ordinary unit/integration tests.
- Components: render with the installed bUnit version, exercise user-visible output, and stub external services.

Keep unit tests free of real I/O. Verify relational behavior and migrations using `dotnet-e2e-tests`.
Control time, randomness, cancellation, and asynchronous completion deterministically.
Do not introduce a second mocking/assertion stack or reformat unrelated legacy test classes.

## Scenario and binding layout

Use descriptive scenario titles, shared valid setup when useful, and explicit failure cases.
Use maintained Cucumber expressions or a justified existing binding convention; do not introduce catch-all regexes.
Keep Given/When/Then responsibilities separate, await asynchronous operations, and isolate scenario state.
Apply `csharp-regions` only where the repository adopts that layout, and follow `csharp-xml-documentation`
where its documentation style applies.

The bundled ProductCreation C# examples use Pivot types and are not Bricks implementations.
A runnable Bricks example must be compiled against the selected package generation before being called verified.
