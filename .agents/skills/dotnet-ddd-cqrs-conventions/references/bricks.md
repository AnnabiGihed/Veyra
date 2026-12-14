# dotnet-ddd-cqrs-conventions: bricks guidance

Applies only after the user selects bricks. Project-specific examples remain project-specific. This file does not select identity, UI, broker or deployment services for other projects.

Use this skill to add or restructure a feature so it follows this codebase's domain-driven design, CQRS, and event-sourcing conventions — the layering, base types, naming, and command→handler→event→projection flow used everywhere else. For idiomatic C#/.NET choices (async, DI, HTTP, config) use `dotnet-best-practices`; for auditing existing code use `dotnet-code-review`. This skill is about *modeling discipline and wiring*, not language idioms.

## Rules

- Match the existing project structure and base types exactly. Before scaffolding, locate a comparable existing aggregate/command/handler and mirror its layout, naming, and namespaces. Never invent a new structure when one already exists.
- If the house convention for something isn't visible in the code provided, ask or state the assumption — do not guess at framework base classes or pipeline wiring.
- Enforce the write/read split: commands mutate and return nothing meaningful (void or an id); queries never mutate and never touch the write model. Never let a handler do both.
- All invariants live inside the aggregate. No public setters on aggregate state; state changes only through behavior methods that validate first. A command handler must not mutate aggregate internals directly.
- Domain events are past-tense facts (`PaymentRegistered`, not `RegisterPayment`), immutable, and carry the minimum data a consumer needs. Distinguish domain events (in-process, within the bounded context) from integration events (cross-context / cross-system).
- For event-sourced aggregates: state is derived only by applying events; an `Apply`/`When` method per event type, no side effects in apply. Rehydration replays events in order. Never mutate state outside an applied event.
- One repository per aggregate root, never per entity. Child entities are loaded and saved through their root. The interface lives in Domain; the implementation lives in Persistence.
- **Persistence is SQL Server via Entity Framework Core** unless the work item explicitly says otherwise. In-memory database providers (EF InMemory, SQLite-in-memory as a stand-in) are forbidden in application code and configuration; unit tests isolate through mocked repositories, and integration tests run against real SQL Server (e.g., in a container). The repository **interface** is declared in the Domain layer's feature folder; the **implementation** lives in the Persistence layer.
- Keep read-model projections separate from the write model, denormalized for their query, and treat them as eventually consistent. A projection is rebuildable from the event stream.
- Validate input at the command boundary (shape, required fields); enforce business rules as domain invariants inside the aggregate. Don't duplicate domain rules in the handler.
- Every new command, event, and projection ships with its handler/consumer wired into DI and the pipeline in the same place as existing ones — no orphaned types.

## Feature-folder layout in every layer (mandatory)

Every layer is organized as vertical feature slices under a `Features/` root — never by technical type across features. The same feature name appears in every layer, plus a `Shared/` feature for cross-feature building blocks:

```text
{Solution}.Domain/Features/<Feature>/
├── Aggregates/            ← aggregate roots, entities
├── ValueObjects/
├── Events/                ← domain events
└── Repositories/          ← repository INTERFACES (declared here, in the domain)

{Solution}.Application/Features/<Feature>/
├── Commands/<UseCaseName>/
│   ├── <UseCaseName>Command.cs
│   ├── <UseCaseName>CommandHandler.cs
│   ├── <UseCaseName>CommandValidator.cs
│   └── <UseCaseName>Response.cs
└── Queries/<UseCaseName>/
    ├── <UseCaseName>Query.cs
    ├── <UseCaseName>QueryHandler.cs
    └── <UseCaseName>Response.cs

{Solution}.Persistence.EntityFrameworkCore/Features/<Feature>/
├── Repositories/          ← repository IMPLEMENTATIONS
└── Configurations/        ← EF Core entity type configurations

{Solution}.IntegrationEvents/Features/<Feature>/     ← integration event contracts
{Solution}.Infrastructure/Features/<Feature>/        ← feature-specific infrastructure, when any
```

- One folder per use case, holding its command/query, handler, validator, and response together — four small co-located files, not four parallel type-folders.
- **Repository interfaces are declared in the Domain layer** (`Features/<Feature>/Repositories/`); **implementations live in the Persistence layer**. Application and Domain never reference an implementation.
- Test projects mirror the same feature folders (`Features/<Feature>/Aggregates/` etc. — see `dotnet-unit-tests`).

## Persistence default (mandatory)

Persistence is **SQL Server via Entity Framework Core**, implemented in `{Solution}.Persistence.EntityFrameworkCore` (DbContext, entity configurations, migrations, repository implementations). **The EF Core in-memory database provider is forbidden** — in application code and in tests alike. Unit tests isolate through mocked repository interfaces; integration and E2E tests run against real SQL Server in containers (see `dotnet-e2e-tests`). Use another store only when the work item or the repository explicitly says so.

## Mediator dispatch is mandatory

Every use case enters the application through the mediator pattern. This is a hard rule, not a per-project preference:

- **Every command and every query is a mediator request through the Bricks abstractions**: commands implement `ICommand`/`ICommand<TResponse>`, queries implement `IQuery<TResponse>`, handlers implement `ICommandHandler<,>`/`IQueryHandler<,>` (from `FASFC.Bricks.ApplicationCore` — they wrap MediatR's `IRequest<Result<…>>`). Never implement raw `IRequest`/`IRequestHandler` where the Bricks interfaces exist — see `bricks-application-cqrs`.
- **Callers only send.** API endpoints, controllers, background jobs, and UI view models inject the mediator's sender (`ISender`) and dispatch requests. They NEVER instantiate or invoke handlers directly, never call repositories, and never touch domain logic. An endpoint that news up a handler or calls an aggregate is a defect.
- **Cross-cutting concerns are pipeline behaviors**, registered once around the mediator pipeline: validation, logging, and the transaction boundary live in behaviors — never repeated inside handlers (this is also where the single transaction-boundary owner lives).
- **Domain event dispatch after persistence** goes through the mediator's notification mechanism (`INotification` + notification handlers) or the house equivalent — one mechanism, consistently.
- **Which mediator:** MediatR through the Bricks.CleanArchitecture abstractions (`FASFC.Bricks.ApplicationCore`) — this is now definitive, not a per-repo choice. The `ValidationPipelineBehavior` from Bricks is the validation behavior; don't write another.
- **Layer purity still applies:** the mediator lives in Application and outward. The Domain project never references it.
- The mediator and all behaviors are registered once in the composition root (assembly scanning from the Application assembly), in the same place as existing registrations.

## Feature-first folder layout is mandatory

Every layer is organized by feature, not by technical type. The top-level folder inside each project is `Features/`, with one folder per business feature and `Features/Shared/` for genuinely cross-feature pieces. Never create flat `Commands/`, `Handlers/`, `Entities/`, or `Dtos/` folders at project root.

```text
{Solution}.Domain/
└── Features/
    ├── <FeatureName>/
    │   ├── Aggregates/                    ← aggregate roots, entities, value objects
    │   ├── Events/                        ← domain events of this feature
    │   └── Repositories/                  ← repository INTERFACES (declared here, in Domain)
    └── Shared/

{Solution}.Application/
└── Features/
    ├── <FeatureName>/
    │   ├── Commands/
    │   │   └── <UseCaseName>/             ← one folder per use case
    │   │       ├── <UseCaseName>Command.cs
    │   │       ├── <UseCaseName>CommandHandler.cs
    │   │       ├── <UseCaseName>CommandValidator.cs
    │   │       └── <UseCaseName>Response.cs
    │   └── Queries/
    │       └── <QueryName>/               ← same pattern: Query, QueryHandler, QueryValidator, Response
    └── Shared/

{Solution}.Persistence.EntityFrameworkCore/
└── Features/
    ├── <FeatureName>/
    │   ├── Configurations/                ← EF entity type configurations
    │   └── Repositories/                  ← repository IMPLEMENTATIONS
    └── Shared/
```

- One use case = one folder holding its Command/Query, Handler, Validator, and Response types — nothing else. A new use case never adds files to an existing use-case folder.
- Test projects mirror the same `Features/<FeatureName>/...` tree (see `dotnet-unit-tests`).
- **Repository placement is fixed:** the interface is declared in the Domain layer inside the owning feature's `Repositories/` folder; the implementation lives in the Persistence project under the same feature. Application and containers depend on the Domain interface only — never on a Persistence type.

## Project conventions

When project-specific DDD/CQRS conventions are known, they should be applied exactly. If they are not visible in the provided code, this skill falls back to the generic defaults below and clearly states any assumptions.

- Solution layout / project per layer (Domain/Application/Infrastructure/Api, etc.).
- Base types for aggregates, commands, queries, handlers, domain events, and repositories.
- Mediator implementation in place (MediatR by default, or the in-house dispatcher) and its base request/handler types; pipeline behaviors for validation/logging/transactions.
- Event store and persistence model (event-sourced versus state-stored aggregates; tables/streams; append/read semantics).
- Naming conventions for commands/handlers/events/projections, folder-per-feature versus layer-per-type, namespace rules.
- Read-side model conventions, projection update style, and rebuildability.
- Reference feature to mirror when scaffolding a new flow.

## Generic defaults (used until conventions above are filled)

- **Aggregate** — root enforces invariants; private setters; factory or constructor for creation; behavior methods that validate then raise an event. Child entities have no independent lifecycle.
- **Value object** — immutable, equality by value (record or `IEquatable`), self-validating in its constructor. Prefer over primitives for domain concepts (money, dates-with-meaning, identifiers).
- **Command** — imperative name (`RegisterPayment`), a Bricks `ICommand`/`ICommand<TResponse>`, carries only what's needed to perform the action, no domain logic.
- **Command handler** — one per command, implementing `ICommandHandler<TCommand, TResponse>`: load aggregate via repository → call a single behavior method → persist → publish events. No business rules in the handler; invoked only by the mediator, never called directly.
- **Query / query handler** — read-only, returns a DTO/read model, bypasses the domain model, may hit a projection or a tuned read query directly.
- **Domain event** — past tense, immutable; raised by the aggregate, dispatched after persistence.
- **Integration event** — published outward when another context/system must react; versioned; never leaks internal domain types.
- **Projection / read model** — one per query need, denormalized, updated by handling domain events, rebuildable from the stream.
- **Domain types, not primitives.** Aggregates, entities and value objects expose strongly typed ids, enums and value objects — never bare `Guid`/`string`/`int` for something that carries a rule (see `bricks-domain-modeling`). Primitives are allowed at the **edges**: request/response DTOs and query results may use primitives for wire friendliness, and the mapping to domain types happens in the handler or a factory, where invalid input becomes a `Result` failure.
- **Repository** — per aggregate root; interface declared in Domain (`Features/<Feature>/Repositories/`), implementation in the Persistence project; exposes get-by-id and save; no query-side leakage.

## Event-sourcing, messaging & transaction discipline

These apply whenever the project uses events, an outbox, or message transport — regardless of whether the conventions above are filled in.

- **Layer purity.** Business rules live in the domain layer. Never leak a web framework, ORM, or mediator/dispatcher dependency into the domain — those belong in application/infrastructure.
- **Strongly-typed identifiers.** Give each aggregate a strongly-typed id; never use a raw primitive (`Guid`/`int`/`string`) as an aggregate identifier, and never reuse one aggregate's id type for another.
- **Validation at the boundary.** Pair every command/query that has input rules with a validator, enforced by a single validation pipeline behavior — not validation scattered through handlers.
- **Idempotent commands & inbox.** If a command or message can be delivered or retried more than once, make the consumer idempotent via an idempotency key and dedup/inbox support. At-least-once delivery means "process exactly once" is your job, not the broker's.
- **One transaction-boundary owner.** A single component owns begin/commit/rollback — typically the request or pipeline middleware — not the unit of work and not each handler. The unit of work saves within the ambient transaction; it does not own it. Don't let two layers each open a transaction.
- **Pipeline/middleware ordering is load-bearing.** Wire components in their intended order and preserve documented behavior (for example, a flow where validation-failure responses must still commit already-applied side effects). Don't "simplify" an order you don't fully understand — confirm why it's that way first.
- **Outbox for reliable publishing.** Persist domain/integration events in the same transaction as the state change (outbox) so they can't be lost or double-sent. Choose **exactly one** drain/dispatch mode and never register two.
- **One strategy per cross-cutting concern.** Pick a single transport, drain, or dispatch strategy per service path. Mixing modes is a bug unless hybrid behavior was explicitly requested.
- **Replay-safe projections.** Projection rebuild/replay must be idempotent and must emit **no** external side effects. Suppress side effects when running inside a replay scope; a rebuild reads the stream and rewrites read models, nothing more.
- **Event versioning.** When event schemas evolve and historical replay matters, version the event and provide an explicit upgrader chain. Preserve full event metadata (id, type, version, correlation/causation, timestamps) — never reduce stored events to payload + type.
- **Single entry point.** Configure a subsystem (auth, transport, scheduling) through its intended public registration entry point. Don't reach into internal registrations or assume an undocumented convenience helper exists (see the framework rules in the always-on instructions).

## Workflow

1. **Locate the pattern to mirror.** Find the closest existing feature and read how its aggregate, commands, handlers, events, and projections are laid out and wired. This is the template — match it.

2. **Model the change in the domain first.** Identify the aggregate that owns the invariant. Decide whether this is new behavior on an existing aggregate or a new aggregate. Name the resulting domain event(s).

3. **Define the write path.** Command → handler → aggregate behavior → event(s) → persistence. Confirm the command carries only what it needs and the handler stays thin.

4. **Define the read path.** Determine which projection(s) must update on the new event(s), or whether a new read model is needed. Keep it separate from the write model.

5. **Wire it.** Register the handler, event consumer, and any projection updater in DI / the pipeline exactly where existing ones live. Verify nothing is orphaned.

6. **Note tests.** Point to where the aggregate-behavior tests and handler tests belong (defer authoring to the test skill if present).

## Output format

1. **Plan** — 2–4 sentences: the aggregate touched, new behavior, event(s) raised, projection(s) affected, and the existing feature being mirrored.
2. **Files** — grouped by layer, each as a path + role + minimal code. Match the located convention's namespaces and base types.
3. **Wiring** — the exact DI/pipeline registrations to add, and where.
4. **Read-side impact** — which projections update on which events, or the new read model.
5. **Open questions / assumptions** — anything inferred because a convention wasn't visible.
6. **Next steps** — including where tests go.

## Example (generic defaults)

> **Plan:** Add `RegisterPayment` behavior to the `Dossier` aggregate; raises `PaymentRegistered`; the dossier-payment projection updates its denormalized payment list. Mirroring the existing AB-dossier flow.
> ```csharp
> // Domain — Dossier.cs (behavior, not a setter)
> public void RegisterPayment(Payment payment)
> {
>     if (Status == DossierStatus.Closed)
>         throw new DomainException("Cannot register a payment on a closed dossier.");
>     Apply(new PaymentRegistered(Id, payment.Id, payment.Amount, payment.RegisteredAtUtc));
> }
>
> // Domain — event (past tense, immutable)
> public sealed record PaymentRegistered(DossierId DossierId, PaymentId PaymentId, Money Amount, DateTimeOffset RegisteredAtUtc) : IDomainEvent;
>
> // Application — command as mediator request
> public sealed record RegisterPaymentCommand(DossierId DossierId, /* ... */) : ICommand<PaymentId>;
>
> // Application — handler (thin: load → behave → save), invoked only via the mediator
> public sealed class RegisterPaymentHandler : ICommandHandler<RegisterPaymentCommand, PaymentId>
> {
>     public async Task<Result<PaymentId>> Handle(RegisterPaymentCommand cmd, CancellationToken ct)
>     {
>         var dossier = await _dossiers.GetByIdAsync(cmd.DossierId, ct);
>         dossier.RegisterPayment(cmd.ToPayment());
>         await _dossiers.SaveAsync(dossier, ct);
>         return Result.Success(dossier.LastPaymentId);
>     }
> }
>
> // Container — endpoint only sends
> app.MapPost("/dossiers/{id}/payments", (DossierId id, RegisterPaymentRequest body, ISender sender, CancellationToken ct)
>     => sender.Send(body.ToCommand(id), ct));
> ```
> **Read-side impact:** the projection handling `PaymentRegistered` appends to the denormalized payment list — rebuild the full list from the event stream rather than patching a partial one (the failure mode behind out-of-sync linked-payment data).

## Completion criteria

- The output mirrors an existing feature's layout, base types, and namespaces, inside the mandatory `Features/<FeatureName>/...` tree in every layer (one folder per use case: Command/Query + Handler + Validator + Response).
- Repository interfaces sit in Domain, implementations in Persistence; persistence is SQL Server + EF Core with no in-memory provider anywhere.
- Write and read paths are separated; the handler is thin; invariants live in the aggregate.
- Events are past-tense, immutable, and correctly classified (domain vs integration).
- Every new type is wired into DI/the pipeline; nothing is orphaned.
- Every command/query is a mediator request with one handler; callers dispatch through `ISender` only — no direct handler invocation, no repository or domain access from endpoints/jobs/UI; cross-cutting concerns sit in pipeline behaviors.
- Projections are identified and treated as rebuildable / eventually consistent.
- If events/outbox/transport are involved: projections are replay-safe (idempotent, no side effects), one drain/transport strategy is chosen, the transaction boundary has a single owner, and no assumed framework API is called without verifying it exists.
- Assumptions are stated wherever a convention wasn't visible in the code.

## Example prompts

- "Scaffold a new AMS penalty dossier feature following our CQRS conventions."
- "Add a RegisterPayment command end to end — command, handler, event, projection — in our style."
- "Wire a new domain event and its projection for dossier status changes, matching the existing flow."
