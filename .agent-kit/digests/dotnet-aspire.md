# dotnet-aspire (digest)

Build and maintain .NET Aspire application hosts, service defaults, resource wiring, parameters and secrets, deployment publishing, and Aspire-based integration tests. Use when changing an AppHost or ServiceDefaults project, adding a resource (database, cache, container, project), wiring references and startup order, or writing tests with DistributedApplicationTestingBuilder.


## AppHost
- The AppHost describes resources and their relations only; it holds no business logic and no secrets.
- Add resources with the typed integrations (`AddSqlServer`, `AddPostgres`, `AddRedis`, `AddProject<T>`,
- Express startup order with `WaitFor` (or `WaitForCompletion` for one-shot jobs such as migrations); a reference
- Use `AddParameter` (secret parameters for credentials) for values that differ per environment; never write
- Keep developer conveniences explicit: `WithDataVolume` for data that should survive restarts,
- Keep the AppHost's `launchSettings.json` profiles and dashboard settings working; a broken profile blocks every
- A persistent container with a data volume keeps the credentials it was created with.
- Run maintenance commands (migrations, seeding) as extra resources of the service project:
- When an external party relies on a fixed address (an OAuth redirect URI, a loopback-only access rule), give that
- Check the environment Aspire injects into each project in the dashboard.

## Service defaults
- Every service calls the shared `AddServiceDefaults()` (OpenTelemetry, health checks, service discovery,
- A retrying resilience handler replays requests.
- Health endpoints stay restricted to Development or protected networks unless the deployment requires otherwise.
- Configuration and secret sources (for example a Key Vault secret manager with a naming convention) live in service

## Deployment
- Aspire's publishers (Docker Compose, Azure Container Apps, Kubernetes) and the project's own infrastructure as
- Generated deployment artifacts are build output unless the project commits them; regenerate rather than hand-edit.

## Testing
- Use `Aspire.Hosting.Testing` (`DistributedApplicationTestingBuilder.CreateAsync<Projects.AppHost>()`) for tests
- Give each test run unique resource names or volumes so runs do not share state; prefer the test builder's
- Keep fast unit and integration tests independent of Aspire; Aspire tests need Docker and are slower, so tag or
- Test AppHost wiring itself where it carries rules (references, waits, parameters, publish output), not only the

## Review checklist
- No secrets, credentials or environment-specific values in the AppHost.
- Every dependency is referenced and, where readiness matters, waited for.
- Persistent volumes keep a stable password parameter; one-shot commands take no launch profile.
- No retry handler on clients that send non-idempotent requests.
- Services use the shared defaults and expose default endpoints consistently.
- The deployment path matches the project's adopted one.
- Aspire tests are isolated and disposed, and separated from fast tests.

Full skill with explanations and examples: `dotnet-aspire/SKILL.md` in the installed skill folder.
