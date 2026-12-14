# pivot-persistence-postgresql (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.Persistence.PostgreSQL — Npgsql support for the EF Core write side. Use when registering a PivotDbContextBase context on PostgreSQL (AddPostgreSqlContext), applying jsonb/timestamptz overrides for outbox and event history (ApplyPostgreSqlConfigurations), splitting read/write PostgreSQL contexts, taking a pg advisory lock for single-instance work, or modifying Src/Infrastructure/Pivot.Framework.Infrastructure.Persistence.PostgreSQL.


## Registration
- **Npgsql plugins** (NetTopologySuite for PostGIS): the callback runs after `UseNpgsql(cs)`, so call it again with the
- **PostGIS is not a trusted extension**: `CREATE EXTENSION postgis` needs a superuser.
- **EF Core patch versions**: the package brings EF Core 10.0.13.

## Model configuration
- `PostgreSqlOutboxMessageConfiguration` — `Payload` → `jsonb`; `CreatedAtUtc`, `ProcessedAtUtc`, `FailedAtUtc` → `timestamptz`. (Only column types; table name/key still yours to set.)
- `PostgreSqlEventHistoryEntryConfiguration` — runs the base `EventHistoryEntryConfiguration` (table `EventHistory`, indexes) then `Payload` → `jsonb`, `OccurredOnUtc`/`CreatedAtUtc` → `timestamptz`. **This registers the…



## Advisory locks (`Locking/PostgreSqlAdvisoryLock`)
- Session-level `pg_try_advisory_lock` on the context's connection (opened if needed); non-blocking.
- `DisposeAsync` calls `pg_advisory_unlock` best-effort; the lock also dies with the session.
- The built-in `OutboxPublisherService` does **not** take this lock: with several replicas in `BackgroundPolling` mode they can publish the same message concurrently.


Full skill with explanations and examples: `pivot-persistence-postgresql/SKILL.md` in the installed skill folder.
