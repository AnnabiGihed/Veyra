# hangfire-background-jobs (digest)

Add, schedule and review Hangfire background, delayed and recurring jobs in .NET applications - job design and idempotency, storage and server setup, retries and concurrency, recurring job registration, dashboard security, and tests. Use when code enqueues or schedules jobs or configures Hangfire outside Pivot.Framework (Pivot projects use pivot-scheduling-hangfire).


## Job design
- A job is a public method on a service resolved from dependency injection; enqueue it through `IBackgroundJobClient`
- Arguments are serialised into storage: pass identifiers and small values, never entities, `DbContext`, streams or
- Jobs run at least once: make them idempotent (check state before acting, use idempotency keys for external calls).
- Accept a `CancellationToken` (Hangfire supplies the shutdown token) and honour it in long loops.

## Retries and concurrency
- Configure retries deliberately with `[AutomaticRetry(Attempts = n, OnAttemptsExceeded = ...)]`; do not retry
- Prevent overlapping runs of jobs that must not run concurrently with `[DisableConcurrentExecution(timeout)]`, and

## Recurring jobs
- Register recurring jobs at startup with stable ids (`AddOrUpdate("<stable-id>", ...)`), so redeployments update
- Express schedules with `Cron.*` helpers or validated cron expressions, and state the time zone explicitly.

## Setup and operations
- Use durable storage matching the application's database (for example SQL Server storage) with a dedicated schema;
- Run the server in the processes meant to execute jobs, with queues and worker counts chosen for the workload.
- Protect the dashboard with an authorisation filter that requires an operator role, and never expose it anonymously
- Log job start, outcome and duration with the job id (`dotnet-observability`).

## Tests
- Unit-test the job method directly with fakes.
- Cover registration of recurring jobs (ids and schedules) and the dashboard authorisation filter.

## Review checklist
- Jobs are DI services, enqueued through interfaces, with small stable arguments.
- Jobs are idempotent and cancellable; retries and concurrency are explicit.
- Recurring jobs have stable ids and explicit time zones.
- Durable storage and a protected dashboard.

Full skill with explanations and examples: `hangfire-background-jobs/SKILL.md` in the installed skill folder.
