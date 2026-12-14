# Pivot application unit and component tests

Use after explicit Pivot selection. This reference covers consuming applications.
Use `pivot-testing` for the Pivot.Framework repository itself; keep the two repositories' test stacks separate.
Preserve an existing consumer's working stack. In a new governed FAVV consumer, use the approved
Reqnroll/xUnit, Shouldly, and Moq conventions unless the repository records another approved choice.

## Behavior and technical tests

Use `gherkin-scenarios` for domain behavior in business language.
Use ordinary xUnit tests for technical mappings, serialization, configuration, routing, and DI.
Keep unit tests free of database/network I/O and mock only owned boundaries.
Integration tests use `dotnet-e2e-tests` with the actual provider and migrations.

- Aggregate factories/behaviors: assert success/failure, relevant state transitions, typed id, and raised event payload.
- Audit: do not assert persisted audit values on an unsaved aggregate unless that factory explicitly initializes them.
- Handlers: verify the returned result and effects at owned boundaries, including failed unit-of-work outcomes.
- Results: verify the error code and `ResultExceptionType` when they determine boundary behavior.
- Event serialization: round-trip with actual production settings and preserve event id/time and compatibility.
- Projections: verify repeatable replay and suppression of external effects.
- Idempotency: repeated requests/messages produce one effect, including failure and retry cases.

## Determinism and isolation

Inject `TimeProvider` and generators where appropriate. A fake clock and all test doubles use the same clock.
Advancing time does not finish asynchronous continuations; await an observable operation or completion signal.
Do not compensate for real-clock domain checks with dates that become stale.
Use fresh scenario data and avoid shared mutable state. Async bindings return `Task` and await work.

## Components and test organization

Match the source feature layout and repository naming.
Use the installed bUnit API and register only services and interop needed by the component.
Assert visible output and interaction, including loading, empty/error states, cancellation, and disposal.
Content rendered through a section/outlet may live outside the page's root markup.
Use `avalonia-tests` only for an Avalonia application.

Treat generated `.feature.cs` files according to the repository's tracking policy; never edit them manually.
Do not restore another contributor's generated changes without checking ownership.
Apply `csharp-regions` and `csharp-xml-documentation` where the repository adopts those styles.

## Examples and evidence

The files in `examples/` are substitution templates, not a standalone compiling application.
Replace project/type placeholders and verify actual Pivot signatures against the selected version.
Do not report these templates as tested until built in the consumer with its domain fixtures.
Record unsupported assumptions through `source-verification` before adding a new private API claim.
