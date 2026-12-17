# Configuration inventory

The scaffold provides local startup and package-restore settings. The
remaining categories describe configuration to add with feature work.

## Scaffold settings

- The API and admin hosts read their local endpoints and Development
  environment from their HTTP and HTTPS launch profiles. The Aspire AppHost
  profiles configure the dashboard, resource service and telemetry receiver.
  Use the [local launch instructions](../../README.md) for dashboard ports.
- The server hosts use `OTEL_EXPORTER_OTLP_ENDPOINT` when it is set. Its
  default is unset outside local orchestration. It is an endpoint, not
  a credential. Set any exporter credentials separately outside source
  control when an environment needs them.
- NuGet reads authenticated Pivot feed access from
  `NuGetPackageSourceCredentials_pivot`. There is no default credential.
  See the [contributor guide](../../CONTRIBUTING.md) for fresh restores.
- The Android manifest sets `android:usesCleartextTraffic` to `false`.
  Use HTTPS for mobile API connections, including local device testing.

## Planned feature settings

- **API and admin:** allowed host and origin lists, public base addresses,
  query paging, rate limits, auth audiences and admin role assignments.
- **Identity and Android:** Google Android and web client identities, allowed
  redirect origin, signing certificate fingerprints, session expiry and
  rotation settings, and permitted device capabilities. Provider secrets
  and app-signing keys are held outside source.
- **Persistence and jobs:** database connection and scoped accounts,
  migration identity, job polling and lease settings, concurrency,
  retry budgets and job alert thresholds.
- **Pricing and weather:** allowed source and region, rights status,
  source-specific refresh configuration, deadlines and credentials. Default
  price cadence and age thresholds are in the
  [price reference](shopping-and-prices.md). Apply schedule rules in
  Europe/Brussels.
- **Mobile behavior:** signed-out sample version, app API contract version,
  cache lifetimes, feature and notification settings, alarm-set strategy,
  offline bounds and sync states. See [mobile sync](mobile-and-sync.md).
- **Operations:** logging and metrics destinations, public readiness and
  health exposure, backup location, key identities, retention and alerting
  owners. Do not log health data or committed credential values.

Keep secrets scoped by environment. Supply only synthetic data and separate
credentials in development and staging. Validate mandatory settings at host
startup. Keep user-owned controls with the account rather than environment
configuration. Never turn features on solely by shipping a server setting.
