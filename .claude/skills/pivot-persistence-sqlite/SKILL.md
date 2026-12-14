---
name: pivot-persistence-sqlite
description: Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.Persistence.Sqlite
  (3.x) — EF Core SQLite provider for the Pivot write side. Use when registering a PivotDbContextBase context on an
  embedded or on-device SQLite file (AddSqliteContext), mapping the framework tables to SQLite
  (ApplySqliteConfigurations), choosing EnsureCreated or migrations for a local database, handling SQLite's
  single-writer and concurrency limits, or changing
  Src/Infrastructure/Pivot.Framework.Infrastructure.Persistence.Sqlite.
---

# Pivot.Framework.Infrastructure.Persistence.Sqlite

## Applicability

Apply `framework-selection` before framework-dependent work. A concrete Pivot or Bricks API below is conditional on that
family being selected; it is never permission to import the other family.

**Pivot.Framework only**, after explicit selection. Never pair this with Bricks APIs or packages.

Available from Pivot.Framework 3.x (`net11.0`). Location:
`Src/Infrastructure/Pivot.Framework.Infrastructure.Persistence.Sqlite`.
References Persistence.EntityFrameworkCore + `Microsoft.EntityFrameworkCore.Sqlite`. The unit of work, repositories,
specifications and transaction manager come from `pivot-persistence-efcore`.

## Registration

```csharp
using Pivot.Framework.Infrastructure.Persistence.Sqlite.Extensions;

services.AddSqliteContext<AppDbContext>(
	$"Data Source={databasePath};Foreign Keys=True",
	options => options.EnableSensitiveDataLogging(isDevelopment));   // optional; runs after UseSqlite
```

- `AppDbContext : PivotDbContextBase` (or any `DbContext, IPersistenceContext`); scoped registration.
- Register your own `ICurrentUserProvider` and the usual unit-of-work dependencies. The package adds no middleware,
  jobs, authentication or messaging transport.
- Use an absolute, writable, application-owned path (on mobile, the app data folder). A relative path resolves against
  the process working directory; an in-memory database lives only while its connection stays open.

## Model

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
	base.OnModelCreating(modelBuilder);
	modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
	modelBuilder.ApplySqliteConfigurations();   // framework audit/outbox/inbox/event/saga/projection maps as SQLite TEXT
}
```

Call `ApplySqliteConfigurations` only when the context needs the framework tables. It keeps UTC kinds on framework
timestamps and never converts consumer decimals to `double`; your own property types and precision stay yours.

## Schema lifecycle

- `Database.EnsureCreatedAsync()` for disposable databases and tests only.
- For data that must survive upgrades, keep SQLite migrations in the application and apply them with
  `Database.MigrateAsync()`. Never mix `EnsureCreated` and migrations on one database.
- Importing data from an older store (JSON, preferences) is an application task: make it idempotent and record that it
  ran.

## Limits

- One writer at a time: keep transactions short and set a connection timeout.
- No schemas, sequences or database-generated concurrency tokens: use application-managed version values.
- Outbox leases use the shared conditional update; there is no SQLite advisory lock. Do not use the SQL Server
  read/write registration helpers with a SQLite context.
- Windows relational tests do not prove Android, trimming or AOT behaviour; test on the device build.

## Changing this package

`Tests/Pivot.Framework.Infrastructure.Persistence.Sqlite.Tests` runs against real SQLite and also covers the shared EF
Core repositories, specifications, event publishing, replay and audit queries. Its migration is a test fixture, not a
schema for consumers. See the framework's ADR-0001 for the package boundary.
