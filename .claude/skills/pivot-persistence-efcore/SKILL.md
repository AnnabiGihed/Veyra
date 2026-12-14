---
name: pivot-persistence-efcore
description: Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore
  — EF Core write side. Use when creating a service DbContext on PivotDbContextBase, configuring the framework tables
  (outbox, inbox, event history, sagas, projections, audit log), writing a UnitOfWork(TContext) subclass or aggregate
  repositories on BaseAsyncCommandRepository, using EntitySpecification, TransactionManager, EF read-model repositories/stores,
  the audit log service, read/write SQL Server contexts, current-user audit stamping, or when modifying Src/Infrastructure/Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.
---

# Pivot persistence efcore

Read the active repository instructions and selected package/version before provider-specific guidance.
Use `source-verification` for version-sensitive APIs and suspected upstream defects.
The detailed guide records contract examples, not proof of compatibility with an uninspected package version.

## Choose the relevant section

- Applicability
- 1. DbContext
- 2. Unit of work
- 3. Aggregate repositories
- 4. Specifications (write-side queries)
- 5. Transactions
- 6. Read models on EF Core
- 7. Other components
- Changing this package

Read the applicable sections of [the detailed guide](references/detailed-guide.md), including prerequisites,
rather than unrelated integrations. Do not copy private API examples until the source or package contract
is verified. The existing framework choice and project scope still govern the work.
