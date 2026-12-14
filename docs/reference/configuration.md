# Configuration inventory

This inventory describes owners and configuration categories before the
applications exist. Add exact option names, validated defaults and local
startup configuration when each host is implemented.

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
