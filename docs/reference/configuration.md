# Configuration inventory

This page lists the settings that the hosts read today, followed by the
categories to add with later feature work.

## Local and build settings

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

## Secret files

The API, the admin web and the worker read each file in `/run/secrets` as one
setting. The file name is the setting name with `__` in place of `:`, for
example `ConnectionStrings__Veyra`. A file overrides every other source. The
folder is optional. The hosts drop line endings at the end of a file. They
refuse any other control character, except in a file that holds a key in PEM.

## API settings

The API validates these settings at startup and does not start when one is
missing or unusable. In an environment variable, replace `:` with `__`.

- `ConnectionStrings:Veyra` is the PostgreSQL connection. It has no default
  and is a secret.
- `Tokens:Issuer` is the issuer of the access tokens. The default is
  `https://localhost:17112`.
- `Tokens:SigningKeyPem` is a P-256 private key in PEM and a secret. It is
  required outside Development. In Development, the API makes a temporary
  key at each start when none is set.
- `Tokens:PreviousSigningKeyPem` is the private key that was replaced last,
  also a secret. Set it during a rotation so that its tokens stay valid.
- `Google:MetadataAddress` is the source of Google's signing keys. The
  default is Google's discovery document.
- `Google:ClientIds` lists the client IDs for personal sign-in, and
  `Google:StaffClientIds` those for staff sign-in. Both are empty by default.
- `Google:StaffSubjects` lists the Google subject IDs of staff and is empty by
  default. Removing an ID ends that person's staff access.
- `RateLimits:SignInPermits` limits sign-in calls per minute for each client
  address. The default is `30`. Account deletions from the web use the same
  number and are counted apart. The admin web has its own fixed limit of 10
  sign-ins and 10 deletion starts per minute for each client address.
- `RateLimits:AccountActionPermits` limits export and deletion calls per hour
  for each account. The default is `10`.
- `RateLimits:GeneralPermits` limits all calls per minute for each account,
  or for each client address when signed out. The default is `300`.

In Production the API also refuses a localhost `Tokens:Issuer` and an empty
entry in a Google client list.

### Reverse proxy

The API and the admin web trust the forwarded client address, scheme and host
only on a request that carries the proxy key. Other requests keep the address
of their sender.

- `ReverseProxy:Key` is the key, and a secret. Production requires it. Give the
  API and the admin web the same key, because the admin web uses it to pass on
  the browser address when staff sign in. The API then limits sign-in calls for
  each person instead of for the whole site.
- `ReverseProxy:KeyHeaderName` is the header that carries it. The default is
  `X-Veyra-Proxy-Key`.
- `ASPNETCORE_FORWARDEDHEADERS_ENABLED` must stay unset. The hosts refuse to
  start with it, because it would trust every sender.

### Health policy approval

The API calculates targets only when these settings name the policy that is
built in. A changed number changes the hash and ends the approval.

- `HealthPolicy:ApprovedVersion` is the version that was reviewed.
- `HealthPolicy:ApprovedContentHash` is the SHA-256 hash of that version.
- `HealthPolicy:Reviewer` names the professional who approved it.
- `HealthPolicy:ReviewedOn` is the date of the approval.
- `HealthPolicy:AcceptedUnreviewedVersion` and
  `HealthPolicy:AcceptedUnreviewedHash` name the version and hash that the
  owner accepts without a review. Results stay labelled as unreviewed. Both are
  empty by default and set in `deploy/compose.yaml`
  ([ADR-0022](../adr/0022-release-health-estimates-and-open-data.md)).
- `HealthPolicy:AllowUnreviewed` permits the draft policy and labels its
  results as unreviewed. The API does not start with it outside Development.
  The default is `false`, and the Development settings turn it on.

### Starter content

- `Catalog:SeedsStarterContent` lets the API add the foods, recipes, products,
  shops and source permissions that ship with it. It runs after each start, adds
  only what is missing and never changes an existing record. The default is
  `false`. The Development settings and `deploy/compose.yaml` turn it on.

### External data sources

Both sources are off by default, and `deploy/compose.yaml` turns them on. Turn
on another source only after its rights are approved. No request contains
account data. See the [third-party notices](../../THIRD-PARTY-NOTICES.md).

- `PriceSources:OpenPrices:IsEnabled` turns the Open Prices import on. The
  import also needs an approved source permission in the back office.
- `FoodLookup:OpenFoodFacts:IsEnabled` turns the barcode lookup on.
- `BaseAddress` in each section is the address of the source.
- `UserAgent` in each section names the client. The default is `Veyra/1.0`.

The Open Prices import stops and records a failed run beyond these limits:

- `PriceSources:OpenPrices:MaximumCompressedBytes`: 200 MiB.
- `PriceSources:OpenPrices:MaximumDecompressedBytes`: 2 GiB.
- `PriceSources:OpenPrices:MaximumLineBytes`: 64 KiB.
- `PriceSources:OpenPrices:TimeLimit`: 30 minutes for one import.

### Push hints

- `Push:Enabled` turns the sending of push hints on in the `Veyra.Jobs`
  worker. The default is `false`. Keep it off, because no push provider is
  connected: every attempt would be recorded as failed.

## Admin web settings

- `Api:BaseAddress` is the address of the API that the admin web calls. It has
  no default. The admin web calls it directly and ignores a configured proxy.
- `Authentication:Google:ClientId` is the Google web client for staff sign-in.
  Add the same ID to `Google:StaffClientIds` of the API.
- `Authentication:Google:ClientSecret` is the secret of that client.
- `DataProtection:KeysPath` is the folder for the keys that protect the session
  cookie. Production requires it. The keys are not encrypted in the folder, so
  limit access to it.

Without the two Google settings, every back-office page stays closed and leads
to a page that names the missing settings.

## Android build properties

Pass these to `dotnet publish` with `-p:`. The build writes them into the app.

- `GoogleWebClientId` is the Google web client for personal sign-in. Without
  it, the app shows that sign-in is not configured.
- `ApiBaseUrl` is the address of the API. The default is
  `https://api.veyra.pivotsoftwares.com/`.
- `ApplicationVersion` is the version number for Android. It must rise with
  each release.
- `ApplicationDisplayVersion` is the version that users see.

## Health probes

The API and the admin web answer two probes in every environment:

- `/health/live` shows that the process answers.
- `/health/ready` shows that the host can serve requests. Its number of calls
  is limited.

`/health` runs every check and exists only in Development.

## Jobs settings

The `Veyra.Jobs` worker reads `ConnectionStrings:Veyra` and the
`PriceSources:OpenPrices` section. It runs its schedules in Brussels time and
keeps its queue in the `hangfire` schema of the same database.

- `Jobs:ServerName` names the worker in that schema, so that a deployment can
  recognize its own worker. The default is the machine name.

## Development database

`Database:MigrateOnStart` lets the API create and update the tables when it
starts. It works only in Development. Apply migrations as a separate step in
every other environment.

The migration tools read the connection string from the file that
`VEYRA_CONNECTION_FILE` names, or else from `ConnectionStrings__Veyra`.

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
