# clean-code-types (digest)

Clean Code rules for designing C# types, aligned with Pivot.Framework's building blocks (entity/aggregate hierarchy, StronglyTypedGuidId, ValueObject(T), Result factories, domain exceptions). Use whenever you create, split, refactor or review a class, record, struct, entity, value object, DTO or service, or add constructor dependencies. Covers single responsibility, sealed by default, strongly typed identifiers and value objects, immutability, encapsulated collections and entity state, Law of Demeter, feature envy, narrow dependencies, TimeProvider, constructor injection and testability.



## 1. Cohesion and size
- 🔴 **R1.** One reason to change: state the responsibility in one sentence without "and"/"or" — that sentence is the `Purpose` of the type header.
- 🔴 **R2.** `Manager`, `Helper`, `Utils`, `Processor` or a vague `Service` is a smell: name the specific responsibility. (Pivot's `OutboxProcessor` is acceptable: "processor" is the pattern's name.) *Review.*
- 🟡 **R3.** Member count and coupling bounded. *Analyzer:* S1448, S1200.
- 🟡 **R4.** Fields used by only some methods hide a second class. *Review.*
- 🟡 **R5.** Types are `sealed` unless designed for inheritance with documented extension points.
- 🟢 **R6.** Prefer composition; never share an abstract base between unrelated types for code reuse. *Review.*

## 2. Primitive obsession and value objects
- 🔴 **R7.** Domain identifiers are never raw `int`/`Guid`/`string` inside the domain: one id type per aggregate —
- 🔴 **R8.** Values with invariants (money, registry numbers, date ranges, email, percentages) are value objects that validate on creation.
- 🟡 **R9.** `readonly record struct` for small value objects, `sealed record` or `ValueObject<T>` for larger ones. *Review.*
- 🟡 **R10.** When creation can fail for business reasons, expose `static Result<T> Create(...)` (user input — returns `BaseDomainErrors`/typed `Error`s) and keep the constructor private; add a throwing overload only for t…
- 🟡 **R11.** Closed sets are enums or type hierarchies, never magic strings. *Review.*
- 🟡 **R11a.** An enum that is persisted or synchronised between app versions only ever gains values, appended,

## 3. Immutability
- 🔴 **R12.** No public fields. *Analyzer:* S1104, CA1051.
- 🔴 **R13.** No mutable `public static` state. *Analyzer:* S2223, S2386, CA2211.
- 🔴 **R14.** Value objects and domain/integration events are immutable (`DomainEvent`/`IntegrationEvent` are records). *Review.*
- 🟡 **R15.** DTOs, commands, queries and options are `record`s with `init`; mutability opt-in with a reason. (Read models may use public setters — they are persistence documents rebuilt by projections.) *Review.*
- 🟡 **R16.** Entities expose `{ get; private set; }` and change state only through named domain methods; aggregates return `Result` from behaviours and call `RaiseDomainEvent(...)`.

## 4. Encapsulation
- 🔴 **R17.** Entity-owned collections: `IReadOnlyCollection<T>` over a private backing field with named mutation methods (as `GetDomainEvents()` over `_domainEvents`). *Analyzer:* CA1002, MA0016.
- 🔴 **R18.** Never expose an internal mutable object (backing list, `DbContext`, dictionary). *Review.*
- 🟡 **R19.** A constructor leaves the object valid; no `Initialize()` second phase.
- 🟡 **R20.** Constructors only assign and validate. *Review.*

## 5. Coupling
- 🔴 **R21.** Law of Demeter: at most one hop into other objects. *Review.*
- 🔴 **R22.** Feature envy: move behaviour to the data; avoid anemic entities with fat handlers. *Review.*
- 🟡 **R23.** Depend on the narrowest abstraction: `IAsyncCommandRepository`-derived per-aggregate interfaces, `IReadModelRepository<T,TId>`, `IOptions<T>`, `IUnitOfWork<TContext>` — never `IServiceProvider`, a whole `ICon…
- 🟡 **R24.** No static infrastructure access in business code: `DateTime.Now/UtcNow`, `Guid.NewGuid()`, `Random`, `Environment.*`, `File.*`, `HttpContext`.

## 6. Testability
- 🔴 **R25.** Every dependency arrives through the constructor (primary constructors are fine).
- 🔴 **R26.** A type with business rules can be constructed in a unit test without a database, HTTP client, broker or configuration file. *Review.*
- 🟡 **R27.** Time as `TimeProvider` (tests: `FakeTimeProvider`), never a custom `IClock`. *Review.*
- 🟡 **R28.** A handful of constructor dependencies at most. *Analyzer:* S107.

## 7. Checklist
- [ ] Each type's responsibility fits in one sentence (its Purpose); no vague Manager/Helper names.
- [ ] Your types sealed; inheritance only from Pivot's designed bases.
- [ ] Identifiers are `StronglyTypedGuidId` records; invariant-bearing values are value objects with `Result<T> Create`.
- [ ] No public fields or mutable statics; DTOs/commands immutable; entities change only via behaviours returning `Result`.
- [ ] Collections exposed read-only; no chains beyond one hop.
- [ ] Dependencies via constructor, narrow and few; time via `TimeProvider`; unit-testable without infrastructure.

Full skill with explanations and examples: `clean-code-types/SKILL.md` in the installed skill folder.
