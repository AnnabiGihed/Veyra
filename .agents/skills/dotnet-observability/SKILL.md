---
name: dotnet-observability
description: Add and review logging, tracing, metrics and health checks in .NET services with Microsoft.Extensions.Logging, OpenTelemetry, Serilog and Azure Monitor - structured and source-generated logging, activity sources, meters, exporters, sampling, sensitive data and health endpoints. Use when adding logs, traces or metrics, configuring exporters, diagnosing missing telemetry, or reviewing what a service records.
---

# .NET observability

## Applicability

Use the logging and telemetry stack the project already uses: OpenTelemetry through shared service defaults
(`dotnet-aspire`), Serilog, or both. Apply `framework-selection` where a framework family supplies its own logging
or telemetry extensions.

## Logging

- Log through `ILogger<T>` with message templates and named placeholders, never string interpolation, so values stay
  structured: `logger.LogInformation("Sent {MessageId} to {Channel}", id, channel)`.
- On hot paths use source-generated `[LoggerMessage]` methods (analyzer CA1848) with stable event ids.
- Choose levels by audience: `Error` for failures needing action, `Warning` for degraded behaviour, `Information` for
  business milestones, `Debug`/`Trace` for diagnostics. Do not log and rethrow the same exception at every layer.
- Never log secrets, tokens, passwords, full personal data or whole payloads; log identifiers instead.
- Configure levels per category in configuration, not in code.

## Tracing and metrics

- Create one `ActivitySource` and one `Meter` per component with a stable name, and register those names with
  OpenTelemetry (`AddSource`, `AddMeter`); unregistered sources export nothing.
- Start activities around meaningful operations (`using var activity = source.StartActivity("...")`), add a few
  low-cardinality tags, and record exceptions and error status on failure.
- Instrument inbound and outbound calls with the standard instrumentation (ASP.NET Core, HttpClient, runtime, database
  clients) rather than manual spans.
- Metric tag values must be low-cardinality; never use user ids or free text as tags.

## Exporters and environments

- Configure exporters once, in shared service defaults: OTLP when an endpoint is configured, the Azure Monitor
  exporter when its connection string is set; nothing exported is better than a misconfigured exporter that fails
  requests.
- Keep connection strings and endpoints in configuration or secrets; set sampling deliberately in high-volume
  environments.

## Health checks

- Expose liveness (process alive) and readiness (dependencies reachable) separately, with timeouts on dependency
  checks, and restrict detailed health output to protected endpoints.

## Verification

- Run the service locally with a dashboard or console exporter and confirm the new logs, spans and metrics appear
  with the expected names and tags.
- Test log-sensitive behaviour (for example that a secret is never logged) with a fake logger, and health checks
  through the test host.

## Review checklist

- Structured logging with appropriate levels; no secrets or personal data.
- Activity sources and meters registered; tags low-cardinality.
- Exporters configured once from configuration; health endpoints protected.
