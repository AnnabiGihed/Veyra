---
name: dotnet-aspire
description: Build and maintain .NET Aspire application hosts, service defaults, resource wiring, parameters and secrets, deployment publishing, and Aspire-based integration tests. Use when changing an AppHost or ServiceDefaults project, adding a resource (database, cache, container, project), wiring references and startup order, or writing tests with DistributedApplicationTestingBuilder.
---

# .NET Aspire

## Applicability

Aspire is framework-neutral orchestration; apply `framework-selection` only to application code it hosts. Read the
Aspire version from the AppHost `Sdk="Aspire.AppHost.Sdk/<version>"` attribute and the `Aspire.*` package versions,
keep them aligned, and verify APIs for that version (`source-verification`); hosting APIs change between releases.

## AppHost

- The AppHost describes resources and their relations only; it holds no business logic and no secrets.
- Add resources with the typed integrations (`AddSqlServer`, `AddPostgres`, `AddRedis`, `AddProject<T>`,
  `AddContainer`) and connect them with `WithReference`, so connection strings and service discovery are injected
  instead of hard-coded.
- Express startup order with `WaitFor` (or `WaitForCompletion` for one-shot jobs such as migrations); a reference
  alone does not wait for readiness.
- Use `AddParameter` (secret parameters for credentials) for values that differ per environment; never write
  credentials or fixed host ports into the AppHost. Pin a host port only when an external tool needs it, and say why.
- Keep developer conveniences explicit: `WithDataVolume` for data that should survive restarts,
  `WithLifetime(ContainerLifetime.Persistent)` for slow containers, `WithExplicitStart` for optional tools.
- Keep the AppHost's `launchSettings.json` profiles and dashboard settings working; a broken profile blocks every
  developer.
- A persistent container with a data volume keeps the credentials it was created with. Keep its password parameter
  stable (a generated parameter is stored in the AppHost's user secrets); clearing those secrets or switching to a new
  parameter locks the service out of its existing volume.
- Run maintenance commands (migrations, seeding) as extra resources of the service project:
  `AddProject<T>(name, launchProfileName: null).WithArgs(...)`, chained with `WaitForCompletion`. Without a launch
  profile the one-shot run takes no endpoints, so it does not compete with the service for its ports.
- When an external party relies on a fixed address (an OAuth redirect URI, a loopback-only access rule), give that
  endpoint a fixed port and `IsProxied = false`, and say why. Pass loopback addresses as `127.0.0.1`, not
  `localhost`: on Windows a client tries `::1` first and can wait about two seconds per new connection.
- Check the environment Aspire injects into each project in the dashboard. A service that decides access by the
  peer address must not honour forwarded headers it does not expect; set `ASPNETCORE_FORWARDEDHEADERS_ENABLED`
  explicitly for it.

## Service defaults

- Every service calls the shared `AddServiceDefaults()` (OpenTelemetry, health checks, service discovery,
  `AddStandardResilienceHandler` for HTTP clients) and `MapDefaultEndpoints()`. Do not duplicate that setup per
  service.
- A retrying resilience handler replays requests. Do not put it on clients that send non-idempotent calls, such as
  exchanging a one-time authorization code or starting a payment; drop it from the defaults, or scope it to the
  clients that are safe to retry, and record why.
- Health endpoints stay restricted to Development or protected networks unless the deployment requires otherwise.
- Configuration and secret sources (for example a Key Vault secret manager with a naming convention) live in service
  defaults and are documented once; services read settings through options, not through raw environment variables.

## Deployment

- Aspire's publishers (Docker Compose, Azure Container Apps, Kubernetes) and the project's own infrastructure as
  code are alternatives: follow the one the project adopted, and do not add a second deployment path incidentally.
- Generated deployment artifacts are build output unless the project commits them; regenerate rather than hand-edit.

## Testing

- Use `Aspire.Hosting.Testing` (`DistributedApplicationTestingBuilder.CreateAsync<Projects.AppHost>()`) for tests
  that need the real resource graph: start the app, wait for resources to become healthy, call services through the
  created HTTP clients, and dispose the application.
- Give each test run unique resource names or volumes so runs do not share state; prefer the test builder's
  overrides over editing the AppHost for tests.
- Keep fast unit and integration tests independent of Aspire; Aspire tests need Docker and are slower, so tag or
  separate them the way the project's CI expects.
- Test AppHost wiring itself where it carries rules (references, waits, parameters, publish output), not only the
  services.

## Review checklist

- No secrets, credentials or environment-specific values in the AppHost.
- Every dependency is referenced and, where readiness matters, waited for.
- Persistent volumes keep a stable password parameter; one-shot commands take no launch profile.
- No retry handler on clients that send non-idempotent requests.
- Services use the shared defaults and expose default endpoints consistently.
- The deployment path matches the project's adopted one.
- Aspire tests are isolated and disposed, and separated from fast tests.
