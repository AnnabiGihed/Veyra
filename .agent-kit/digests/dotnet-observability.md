# dotnet-observability (digest)

Add and review logging, tracing, metrics and health checks in .NET services with Microsoft.Extensions.Logging, OpenTelemetry, Serilog and Azure Monitor - structured and source-generated logging, activity sources, meters, exporters, sampling, sensitive data and health endpoints. Use when adding logs, traces or metrics, configuring exporters, diagnosing missing telemetry, or reviewing what a service records.


## Logging
- Log through `ILogger<T>` with message templates and named placeholders, never string interpolation, so values stay
- On hot paths use source-generated `[LoggerMessage]` methods (analyzer CA1848) with stable event ids.
- Choose levels by audience: `Error` for failures needing action, `Warning` for degraded behaviour, `Information` for
- Never log secrets, tokens, passwords, full personal data or whole payloads; log identifiers instead.
- Configure levels per category in configuration, not in code.

## Tracing and metrics
- Create one `ActivitySource` and one `Meter` per component with a stable name, and register those names with
- Start activities around meaningful operations (`using var activity = source.StartActivity("...")`), add a few
- Instrument inbound and outbound calls with the standard instrumentation (ASP.NET Core, HttpClient, runtime, database
- Metric tag values must be low-cardinality; never use user ids or free text as tags.

## Exporters and environments
- Configure exporters once, in shared service defaults: OTLP when an endpoint is configured, the Azure Monitor
- Keep connection strings and endpoints in configuration or secrets; set sampling deliberately in high-volume

## Health checks
- Expose liveness (process alive) and readiness (dependencies reachable) separately, with timeouts on dependency

## Verification
- Run the service locally with a dashboard or console exporter and confirm the new logs, spans and metrics appear
- Test log-sensitive behaviour (for example that a secret is never logged) with a fake logger, and health checks

## Review checklist
- Structured logging with appropriate levels; no secrets or personal data.
- Activity sources and meters registered; tags low-cardinality.
- Exporters configured once from configuration; health endpoints protected.

Full skill with explanations and examples: `dotnet-observability/SKILL.md` in the installed skill folder.
