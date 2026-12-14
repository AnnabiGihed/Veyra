# pivot-persistence-sqlite (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.Persistence.Sqlite (3.x) — EF Core SQLite provider for the Pivot write side. Use when registering a PivotDbContextBase context on an embedded or on-device SQLite file (AddSqliteContext), mapping the framework tables to SQLite (ApplySqliteConfigurations), choosing EnsureCreated or migrations for a local database, handling SQLite's single-writer and concurrency limits, or changing Src/Infrastructure/Pivot.Framework.Infrastructure.Persistence.Sqlite.


## Registration
- `AppDbContext : PivotDbContextBase` (or any `DbContext, IPersistenceContext`); scoped registration.
- Register your own `ICurrentUserProvider` and the usual unit-of-work dependencies.
- Use an absolute, writable, application-owned path (on mobile, the app data folder).


## Schema lifecycle
- `Database.EnsureCreatedAsync()` for disposable databases and tests only.
- For data that must survive upgrades, keep SQLite migrations in the application and apply them with
- Importing data from an older store (JSON, preferences) is an application task: make it idempotent and record that it

## Limits
- One writer at a time: keep transactions short and set a connection timeout.
- No schemas, sequences or database-generated concurrency tokens: use application-managed version values.
- Outbox leases use the shared conditional update; there is no SQLite advisory lock.
- Windows relational tests do not prove Android, trimming or AOT behaviour; test on the device build.


Full skill with explanations and examples: `pivot-persistence-sqlite/SKILL.md` in the installed skill folder.
