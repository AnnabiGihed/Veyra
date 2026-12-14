# dotnet-e2e-tests: bricks guidance

Applies only after the user selects bricks. Project-specific examples remain project-specific. This file does not select identity, UI, broker or deployment services for other projects.

Use this skill for tests that exercise a service against real dependencies — database, message broker, identity provider — verifying observable end-to-end behavior. For isolated, fast tests of a single unit, use `dotnet-unit-tests`. The defining trait here is real infrastructure and real outcomes, not mocks.


## Tooling (FAVV standard)

**Selenium** is the organization's tool for automated end-to-end UI tests (`favv-technology-standards`) — use it for browser-driven journeys, and not for technical layers, which belong in xUnit tests. API-level integration tests use xUnit against a real SQL Server (in a container); in-memory database providers are forbidden.

## Rules

- **Prefer C# E2E tests over shell-based automation** for long-term verification. Shell scripts drift, resist review, and aren't held to code standards; a C# test suite is maintained like the product.
- **Fixtures and support code are production code.** They follow the same standards as the app: named constants for repeated values, XML summaries, structured organization, no large unstructured helper blobs. A fixture is not a dumping ground.
- **Split responsibilities across dedicated support classes**, one concern each — environment discovery, container/infrastructure orchestration, identity-provider bootstrap, database assertions, message-broker assertions, process execution. Don't fuse them into one god-fixture.
- **Use real dependencies via containers** (Testcontainers) rather than mocking the boundary you're trying to verify. The whole point of an E2E test is that the database, broker, and auth actually work — a mocked dependency tests nothing real.
- **Separate tests by feature/use-case area**, not one monolithic scenario. Each area is independently runnable and readable.
- **Assert observable outcomes** — HTTP status and body, persisted database state, messages actually published to the broker — never internal application state.
- Tests own their lifecycle: spin up and **tear down** infrastructure deterministically (`IAsyncLifetime`), and isolate test data so runs don't contaminate each other.
- Distinguish levels and pick the lightest that proves the behavior: in-process integration (a host factory wiring the real app over a containerized DB) for most service behavior; full out-of-process E2E (containers + real network) when the deployment topology itself is under test.

## Stack

xUnit with `IAsyncLifetime` fixtures; Testcontainers for real database / broker / identity-provider instances; an in-process host factory for API integration tests where full container networking isn't needed; one assertion library matching the repo. Confirm existing choices before adding dependencies.

## Support-class responsibilities

Keep each of these in its own class with a single responsibility:

- **Environment discovery** — locate config, ports, connection strings for the spun-up infrastructure.
- **Infrastructure orchestration** — start/stop the containers (database, broker, identity provider) and wait for readiness.
- **Identity bootstrap** — provision realms/clients/users and mint tokens for authenticated calls.
- **Database assertions** — query the real database to assert persisted state.
- **Broker assertions** — assert a message landed on the expected queue/topic with the expected payload.
- **Process execution** — run the service or a CLI as a process when out-of-process E2E is required.

## What to verify end to end

- A request produces the right HTTP response **and** the right persisted state **and** the right published message — the full effect, not just the response.
- **Idempotency** holds across the wire: replaying a request with the same key yields a single effect and the cached/conflict response, asserted against real persistence.
- **Outbox/delivery** works: a state change results in the integration event actually reaching the broker (assert on the broker, not on an in-memory double).
- **Auth** is enforced: protected endpoints reject missing/invalid tokens and accept valid ones minted by the bootstrap.

## Workflow

1. **Pick the level** — in-process integration vs full out-of-process E2E — and the feature area under test (its own file).
2. **Stand up real dependencies** via the orchestration support class; wait for readiness.
3. **Bootstrap state** — auth tokens, seed data — through the dedicated support classes.
4. **Exercise the flow** through the real entry point (HTTP).
5. **Assert the full outcome** — response + database + broker — via the assertion support classes.
6. **Tear down** deterministically. **Deliver** per the output format.

## Output format

1. **Level & area** — in-process or full E2E, and the feature under test.
2. **Fixture/support** — the `IAsyncLifetime` fixture and which support classes it composes (each named, single-responsibility).
3. **Tests** — the scenarios, asserting full observable outcomes.
4. **Notes** — what real infrastructure runs, and teardown/isolation approach.

## Example

> **Level & area:** in-process integration over a containerized database; payment registration.
> ```csharp
> public sealed class PaymentApiTests : IClassFixture<ServiceFixture>
> {
>     private readonly ServiceFixture _fx;
>     public PaymentApiTests(ServiceFixture fx) => _fx = fx;
>
>     [Fact]
>     public async Task RegisterPayment_persists_and_publishes()
>     {
>         var token = await _fx.Identity.GetTokenAsync("clerk");
>         var resp = await _fx.Client.PostAsJsonAsync("/payments",
>             new { dossierId = KnownDossier, amount = 100 }, token);
>
>         resp.StatusCode.Should().Be(HttpStatusCode.Created);
>         (await _fx.Db.PaymentExistsAsync(KnownDossier, 100)).Should().BeTrue();
>         (await _fx.Broker.ReceivedAsync("payments.registered")).Should().BeTrue();
>     }
> }
> ```
> **Notes:** the database and broker run in containers via the fixture; `Identity`, `Db`, and `Broker` are separate single-responsibility support classes; the test asserts response + persistence + published message — the full effect. Containers are disposed in the fixture's `DisposeAsync`.

## Completion criteria

- Verification is C#, not shell-based.
- Real dependencies run in containers; the boundary under test is not mocked away.
- Support code is split by responsibility and held to production code quality.
- Tests are separated by feature area and assert full observable outcomes (response + state + messages).
- Infrastructure is torn down deterministically and test data is isolated.
- Idempotency, delivery, and auth enforcement are verified end to end where relevant.

## Example prompts

- "Write an integration test that registers a payment and asserts it persisted and published an event."
- "Set up a Testcontainers fixture with the database, broker, and identity provider as separate support classes."
- "Replace this shell-based E2E script with a structured C# test suite."
