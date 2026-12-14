# pivot-testing (digest)

Pivot.Framework only after explicit user selection. Testing conventions for Pivot.Framework — xUnit 2 + FluentAssertions 8 + NSubstitute 5 + coverlet, EF Core InMemory test contexts, middleware/interceptor/DI-registration test patterns, naming and file layout, coverage settings. Use when adding or fixing tests in Tests/*, creating a new test project for a package that has none, or writing regression tests for framework bug fixes. Consuming services use dotnet-unit-tests instead.


## Test projects
| Project | Covers | Extra packages |
|---|---|---|
| `Tests/Pivot.Framework.Domain.Tests` | Domain (Primitives, Shared, Errors, Exceptions, IntegrationEvents, Sagas; doubles in `TestDoubles/` e.g. `TestAggregateRoot`, `TestId`, `TestDomainEvent`) | none (no NSubstitute)
| `Tests/Pivot.Framework.Application.Tests` | Behaviors, Correlation, DomainEventHandler, Exceptions, Messaging, ReadModels, Responses | NSubstitute |
| `Tests/Pivot.Framework.Infrastructure.Abstraction.Tests` | options/models/defaults of every contract | none |
| `Tests/Pivot.Framework.Containers.API.Tests` | Containers.API **and** Messaging/Persistence EF behaviour (Outbox, Inbox, Sagas, Extensions) | NSubstitute, EF InMemory, AspNetCore.Http, SignalR |
| `Tests/Pivot.Framework.Containers.Grpc.Tests` | Extensions, Interceptors, StatusMapping (`TestDoubles/TestServerCallContext`, `TestHostEnvironment`, `TestDbContext`, `TestValidationResult`) | NSubstitute, EF InMemory |
| `Tests/Pivot.Framework.Authentication.Tests` | Auth core services (`TestDoubles/StubHttpMessageHandler`), Storage, Extensions, API endpoints, Testing helpers | NSubstitute |

## Conventions (match existing files)
- Folder/namespace mirrors the source area: `Tests/Pivot.Framework.Containers.API.Tests/Middleware/TransactionMiddlewareTests.cs` → `namespace Pivot.Framework.Containers.API.Tests.Middleware;`.
- One test class per unit, `public class XxxTests`, header doc comment (`Author`, `Date`, `Purpose`) like production code; tabs.
- `#region` groups: `Fields`, `Constructors`, `Test Infrastructure`, then by behaviour (`Happy Path Tests`, `Bypass Tests`, `Commit Tests`, …).
- Method names: `Method_Scenario_ShouldExpectation` (`ProcessOutboxMessagesAsync_NoMessages_ShouldReturnSuccess`, `POST_With2xxStatus_ShouldCommit`), each with a `/// <summary>` line.
- Arrange/act/assert separated by blank lines; FluentAssertions (`result.IsSuccess.Should().BeTrue()`, `act.Should().ThrowAsync<InvalidOperationException>()`); NSubstitute `Received()/DidNotReceive()`, `Arg.Any<Cancellati…
- `[Theory]` + `[InlineData]` for status-code/enum matrices.




Full skill with explanations and examples: `pivot-testing/SKILL.md` in the installed skill folder.
