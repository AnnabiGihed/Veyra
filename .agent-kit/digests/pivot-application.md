# pivot-application (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Application — CQRS application layer on MediatR. Use when writing commands, queries, handlers, FluentValidation validators, the ValidationPipelineBehavior, domain/integration event handlers, projection handlers, read models and ReadModelSpecification, idempotent commands, saga definitions/steps, correlation/causation/replay context, or application exceptions (NotFound/BadRequest/Validation) — in a consuming service or inside Src/Core/Pivot.Framework.Application.


## 1. Commands and queries (`Abstractions/Messaging`)
- Always propagate `ResultExceptionType` when converting failures — it drives the HTTP/gRPC status.
- Return `Result.Failure(..., ResultExceptionType.NotFound)` for missing aggregates rather than throwing.
- Query handlers read from `IReadModelRepository<,>` (or a read `DbContext`), never from command repositories.

## 2. Validation pipeline (`Behaviors/ValidationPipelineBehavior<TRequest,TResponse>`)
- Constraint: `TResponse : Result`.
- Registration:
- Because failures are *returned*, controllers must go through `ApiController.HandleResult/HandleFailure` (→ 400 with `validationErrors`), not rely on exception middleware.


## 4. Event handlers (`Abstractions/Messaging/Events`)
- MediatR notifications wrap events: `DomainEventNotification<TDomainEvent>` and `IntegrationEventNotification<TIntegrationEvent>` (null-checked `DomainEvent`/`IntegrationEvent` property).
- Handler contracts use a default interface method to adapt MediatR:
- Implement via the abstract bases `DomainEventHandlerBase<TEvent>` (`Pivot.Framework.Application.DomainEventHandler`) and `IntegrationEventHandlerBase<TEvent>` (`Pivot.Framework.Application.IntegrationEventHandler`):
- Dispatchers: `IDomainEventDispatcher.DispatchAsync(IDomainEvent)` and `IIntegrationEventDispatcher.DispatchAsync(IIntegrationEvent)`; MediatR implementations are registered with `AddDomainEventDispatcher()` / `AddIntegr…
- **When do domain-event handlers run?** Not inside `SaveChangesAsync`.

## 5. Read models (`Abstractions/ReadModels`)
- `IReadModel<TId> { TId Id { get; } }` (TId unconstrained) and the convenience base `ReadModel<TId>` (protected setter, null-checked ctor, parameterless ctor for ORMs).
- `IReadModelRepository<TReadModel, in TId>`: `GetByIdAsync`, `GetAllAsync(predicate?)`, `ExistsAsync(predicate)`, `CountAsync(predicate?)`, `ListAsync(ReadModelSpecification<TReadModel>)`.
- `IReadModelStore<TReadModel, in TId>`: `UpsertAsync(model)`, `DeleteAsync(id)` — used by projections.
- Implementations: EF Core (`AddEfCoreReadModelStore<TContext>()`, `pivot-persistence-efcore`) or MongoDB (`AddMongoReadModelStore(...)`, `pivot-readstore-mongodb`).
- `ReadModelSpecification<TReadModel>`:

### Projections
- `IProjectionHandler<in TEvent> { Task ProjectAsync(TEvent e, CancellationToken ct); }`.
- `ProjectionHandler<TEvent>` is also a `DomainEventHandlerBase<TEvent>`: its sealed `HandleWithResultAsync` calls `ProjectAsync`, so a projection runs **both** via MediatR domain-event dispatch **and** via `IProjectionDi…
- Projections must be idempotent (upsert, not insert) — redelivery happens.
- Check `ReplayContext.IsReplaying` to skip side effects (emails, external calls) during rebuilds.

## 6. Ambient context (AsyncLocal statics)
| Type | Members | Set by |
|---|---|---|
| `CorrelationContext` | `CorrelationId`, `EnsureCorrelationId()` | `RabbitMQReceiver` (from `CorrelationId` header), `InProcessMessagePublisher`; read by outbox publishers and `RabbitMQPublisher` |
| `CausationContext` | `CausationId` | `RabbitMQReceiver` (incoming EventId); read into `EventEnvelope.CausationId` |
| `ReplayContext` | `IsReplaying`, `BeginReplayScope()` (restores previous value on dispose) | `ProjectionRebuilder`; stamped into `EventHistoryEntry.ReplayFlag` |


## 8. Application exceptions (`Exceptions`)
| Exception | Ctor | HTTP (middleware) | gRPC |
|---|---|---|---|
| `NotFoundException` | `(string name, object key)`; `NotFoundException.ToError(name, key)` → `Error("Error.NotFound", …)` | 404 | NotFound |
| `BadRequestException` | `(Error)` or `(Error, IValidationResult)`; `PrimaryError`, `ValidationErrors` | 400 | InvalidArgument (+ trailers) |
| `ValidationException` | same shape as BadRequest | 400 | InvalidArgument (+ trailers) |

## Changing this package
- Keep it free of EF Core/ASP.NET dependencies.
- Tests: `Tests/Pivot.Framework.Application.Tests` (`Behaviors`, `Correlation`, `DomainEventHandler`, `Exceptions`, `Messaging`, `ReadModels`, `Responses`).

Full skill with explanations and examples: `pivot-application/SKILL.md` in the installed skill folder.
