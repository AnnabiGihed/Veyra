# pivot-containers-api (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Containers.API — ASP.NET Core hosting helpers. Use when writing controllers on ApiController (HandleResult/HandleFailure → ProblemDetails), wiring the middleware pipeline (ExceptionHandlerMiddleware, TransactionMiddleware(TContext), UseImmediateOutboxDraining), ApiResponse(T), BFF degraded responses and caching, health checks (SQL Server/PostgreSQL/RabbitMQ/HTTP), OpenTelemetry (AddPivotObservability), SignalR push (AddPivotSignalR/EventPushService), API versioning (AddPivotApiVersioning), resilient typed HTTP clients (AddServiceClient), the one-call AddKeycloakAuthentication(config, swaggerTitle), and the 3.x opt-in helpers (liveness/readiness probes, partitioned rate limiting, ETag preconditions, OpenAPI conventions and browser security headers); and when changing Src/Containers/Pivot.Framework.Containers.API.


## 1. Controllers — `Abstractions/ApiController`
- `[ApiController]` is on the base; `Sender` is `protected readonly ISender`.
- `HandleResult<T>(Result<T>)` → `200 OK` with `result.Value` (unwrapped), or `HandleFailure`.
- `HandleFailure(Result)` maps `ResultExceptionType` → `NotFound 404`, `Conflict 409`, `AuthenticationRequired 401`, `AccessDenied 403`, everything else (incl. `ValidationError`) → `400` (title "Validation Error" if the r…
- `HandleGlobalFailure(Result)` *throws* app exceptions (`NotFoundException`, `BadRequestException`) for use with the middleware instead — rarely needed.
- For 201 Created, write `CreatedAtAction(...)` yourself on success.

## 2. Middleware pipeline
| Exception | Status | `type` |
|---|---|---|
| `Application.Exceptions.ValidationException` | 400 | `ValidationException` (+ `validationErrors`) |
| `BadRequestException` | 400 | `BadRequestException` (+ `validationErrors`) |
| `NotFoundException` | 404 | `NotFoundException` |
| anything else (incl. `DomainException`, FluentValidation's `ValidationException`) | 500 | `InternalServerError`, title "An unexpected error occurred." |


## 4. BFF helpers (`BFF/*`)
- `IBffCacheService → InMemoryBffCacheService` (singleton, per-process `ConcurrentDictionary`): only keys declared cacheable are stored/returned; exact-key TTL lookup (declare each concrete key, or wrap the service); `Inv…
- Return `BffResponse<T>.Ok(data)`, `.Degraded(partialData, new DegradedComponent { ServiceName = "billing", AffectedSection = "invoices", Reason = "timeout" })` or `.Unavailable(retryAfterSeconds: 30, …)`.
- `BffResponseFilter` turns `Unavailable` into **503** + `Retry-After` header; `Degraded` stays 200 with `degradedComponents` in the body.


## 5a. Rate limiting, conditional requests, OpenAPI, security headers (3.x, all opt-in)
- **Rate limiting** (`Pivot.Framework.Containers.API.RateLimiting`): `services.AddPivotRateLimiting(o =>
- **Conditional requests** (`...ConditionalRequests`): after auth and the endpoint's own checks,
- **OpenAPI** (`...OpenApi`, Swashbuckle): `options.AddPivotOpenApiAuthentication(schemeName)` adds the security
- **Browser security headers** (`...Middleware`): `app.UsePivotBrowserSecurityHeaders(permissionsPolicy: null)` early in

## 6. Observability, SignalR, versioning, service clients
- `services.AddPivotObservability("orders-service", otlpEndpoint: "http://otel-collector:4317")` — tracing (AspNetCore, HttpClient, `AddSource(serviceName)`) + metrics (AspNetCore, HttpClient, Runtime); OTLP exporter only…
- `services.AddPivotSignalR()` → `AddSignalR()` + singleton `EventPushService` (`NotifyAllAsync`, `NotifyGroupAsync`, `NotifyUserAsync`).
- `services.AddPivotApiVersioning(1, 0)` — default v1.0, assume default when unspecified, report versions, readers: URL segment, header `X-Api-Version`, query `api-version`; API explorer group format `'v'VVV` with URL sub…
- `services.AddServiceClient<IBillingClient, BillingClient>(o => { o.BaseUrl = "http://billing"; o.RetryCount = 3; })` — typed `HttpClient` with timeout, transient-error retry (delay = `RetryBaseDelaySeconds ^ attempt` —…

## Changing this package
- It's the composition layer: keep domain logic out; new helpers should be opt-in extension methods (`AddPivotXxx`/`UseXxx`) with `TryAdd*`.
- `InternalsVisibleTo("Pivot.Framework.Containers.API.Tests")`.
- If you change status-code mapping, keep HTTP (`ApiController`, `ExceptionHandlerMiddleware`) and gRPC (`pivot-containers-grpc`) mappings consistent and update README.

Full skill with explanations and examples: `pivot-containers-api/SKILL.md` in the installed skill folder.
