# pivot-scheduling-hangfire (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.Scheduling — Hangfire integration (SQL Server or, from 3.x, PostgreSQL storage, startup recurring-job registration, server, dashboard with JWT-based authorization filter) and the IRecurringJobService(TIdentifier,TParams,TValue)/RecurrenceConfig abstraction. Use when adding background or recurring jobs, exposing the Hangfire dashboard, converting recurrence settings to cron, or changing Src/Infrastructure/Pivot.Framework.Infrastructure.Scheduling. For Keycloak browser login on the dashboard use pivot-auth-hangfire.


## Registration (3.x)
- Call `AddPivotHangfire` once per host; every host that shares the queues uses the same database, schema and serializer
- `AddPivotRecurringJobs` runs at host startup, each callback in its own scope; a failure fails startup.
- A dashboard-only host omits `AddHangfireServer` and `AddPivotRecurringJobs`; give it a read-only dashboard
- Switching the provider points at a different store: queued jobs, schedules and history stay in the old database.
- The job class's full type name is stored with every queued and recurring job: do not move or rename job classes (or

## Registration (2.x, still available)
- Despite its name `AddHangfireWithDashboard` does not map the dashboard; `UseHangfireDashboardWithOptions` does.
- On 2.x storage is hard-wired to SQL Server (3.x: use `AddPivotHangfire`).
- A missing connection string yields `null` → Hangfire throws at startup; validate config.
- `AddRecurringJobManager<TIdentifier>`'s type parameter is unused (it registers the open generic).


## IRecurringJobService<TIdentifier, TParams, TValue>
- Job id = `identifier.ToString()`.
- `RecurrenceConfig { Type = Hourly|Daily|Weekly|Monthly|Yearly, Interval }` → cron via `ToCronExpression()` (Hourly `0 */N * * *`, Daily `0 0 */N * *` — midnight UTC, Weekly Sunday 00:00 only with N=1, Monthly `0 0 1 */N…
- ⚠ The implementation passes captured delegates (`() => jobFunction()`) to `RecurringJob.AddOrUpdate`.
- Error codes returned by the service are human sentences (`"Failed to create job."`) rather than dotted codes — normalise if you touch it.


## Changing this package
- `AssemblyReference.cs` here wrongly uses namespace `Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore` — fix to `Pivot.Framework.Infrastructure.Scheduling` (breaking only for code that referenced it through…
- `Pivot.Framework.Authentication.Hangfire` depends on this package; keep `DashboardOptions`-based extension shapes compatible.
- 3.x has `Tests/Pivot.Framework.Infrastructure.Scheduling.Tests`; its database-backed tests run when

Full skill with explanations and examples: `pivot-scheduling-hangfire/SKILL.md` in the installed skill folder.
