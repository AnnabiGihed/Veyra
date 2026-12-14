---
name: pivot-domain
description: Pivot.Framework only after explicit user selection. Pivot.Framework.Domain — DDD building blocks. Use
  when writing or changing entities, aggregate roots, strongly-typed IDs, AuditInfo/soft delete, domain events,
  integration events, the framework Result/Result(T)/Error/ValidationResult types, DomainError/BaseDomainErrors,
  domain exceptions and DomainExceptionScope, IAsyncCommandRepository/IUnitOfWork contracts, or saga state enums
  — either in a consuming service's domain layer or inside Src/Core/Pivot.Framework.Domain itself.
---

# Pivot domain

Read the active repository instructions and selected package/version before provider-specific guidance.
Use `source-verification` for version-sensitive APIs and suspected upstream defects.
The detailed guide records contract examples, not proof of compatibility with an uninspected package version.

## Choose the relevant section

- Applicability
- 1. Entity hierarchy
- 2. Strongly-typed IDs
- 3. Aggregate example (idiomatic)
- 4. Domain events and integration events
- 5. Result, Error, ValidationResult (`Pivot.Framework.Domain.Shared`)
- 6. DomainError and BaseDomainErrors
- 7. Domain exceptions (`Pivot.Framework.Domain.Exceptions`)
- 8. Repository / UoW contracts
- 9. Sagas enums
- Changing this package

Read the applicable sections of [the detailed guide](references/detailed-guide.md), including prerequisites,
rather than unrelated integrations. Do not copy private API examples until the source or package contract
is verified. The existing framework choice and project scope still govern the work.
