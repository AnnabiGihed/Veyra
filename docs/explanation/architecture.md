# Veyra technical architecture

## Scope and inputs

The [approved product scope](../reference/release-scope.md) reflects the
owner's December 14, 2026 development plan. It supplies the business flows,
functional scope and source of truth for release. This design assumes a
small first deployment and a single operator footprint. If measured load,
release ownership or recovery objectives exceed that footprint, revisit the
deployment and dispatch ADRs. Runtime packages and infrastructure are
unverified until their respective implementation checks pass.

## Quality attributes

- Preserve per-account isolation and versioned, explainable plans.
- Keep alarm execution offline for the confirmed 14-day window and make
  native registration and fallback visible. Run release tests on five
  devices from different manufacturers.
- Bound offline writes at 200 actions and seven days. Preserve replay
  correctness across client, worker and server failures.
- Use auditable source observations and explicit freshness for shopping.
- Treat health records and logs that could reveal health behavior as
  sensitive. Confirm retention and release requirements before publishing.
- Capture actual latency, expected concurrent clients and import sizes in
  the load test. Proposed recovery targets are a 24-hour recovery point and
  an eight-hour recovery time, subject to owner approval and a measured drill.

## Architecture decisions

The design uses a state-stored, feature-first modular monolith with Pivot
command and query contracts. This keeps transaction and deployment overhead low
for the first rollout. Separate services improve isolated scaling at the cost of
distributed transactions. Full event sourcing increases replay and privacy
lifecycle complexity. Use versioned plans and purpose-specific audit data.

PostgreSQL relational projections simplify consistency, backups and Today
queries compared with adding a separate document store. A durable PostgreSQL
scheduler and transactional work intent survive restart without the operator
cost of a separate broker. Use a single active worker initially, with observable
lag and bounded retries. Review the [ADR index](../adr/README.md) for the
options, consequences and remaining verification for each decision.

## Component and deployment model

- Android MAUI Hybrid and Radzen provide the personal experience. Native
  adapters own permissions, alarm execution, secure storage, credentials
  and Health Connect. The demo reads bundled fictional content.
- The Radzen admin web host maintains curated reference data and job status.
  It uses server-enforced operator authorization. Its public deletion page
  has a separate route and policy.
- The ASP.NET Core API presents versioned HTTP contracts, coordinates feature
  use cases and builds screen-ready read models. Feature modules have their
  own domain and application boundaries.
- One scheduled worker performs durable imports and processes pending work.
  PostgreSQL stores authoritative state and transactional work metadata.
- Deploy to an EU OVH VPS. Publish the proxy, keep internal host and storage
  boundaries private, and dump the database on the server. Encrypted copies
  off the VPS are optional
  ([ADR-0021](../adr/0021-release-publicly-without-off-server-backups.md)).

See the [container diagram](../diagrams/container.mmd) and the
[operations guide](../how-to/deploy-and-recover.md).

## Data and integration design

Accounts owns identity, consent, device sessions, feature preferences,
export and erasure. Profile and Health own versioned targets and safety.
Sleep owns confirmations and routine state. Reminders owns issued schedule
versions. Food Catalog and Meals own recipes and meal planning. Nutrition,
Hydration and Activity own independent logs. Retail Catalog and Pricing own
store mappings and observations. Pantry and Shopping own user stock, lists
and trips. Today composes query projections.

Keep each mutation with its owning module and coordinate through narrow
application contracts. Use Pivot transaction ownership. When one user
operation must publish follow-up work, save canonical state and its work
intent atomically. Use a scoped replay receipt where an offline request
requires stronger guarantees than the selected Pivot inbox provides.
See the [data model](../reference/data-model.md) and
[API design](../reference/api-design.md).

External dependencies include Google identity, Firebase Cloud Messaging
(FCM), Health Connect, price sources and a weather provider. Send an opaque
sync hint via FCM. Pull confirmed state from the API and reconcile
monotonically. Source-provider outages must lead to explicit partial or
stale data and observable job status. Do not copy integration-event mappings
onto an in-process-only publisher that cannot handle them.

## Cross-cutting concerns

Use Google authentication and independently enforced account and staff
authorization. Protect secrets and backups, keep health data out of
diagnostics and observe import, sync and alarm-registration transitions.
Validate data with the owning server rules on every mutation. Format and
translate user-visible content in English, French and Dutch. Local times
and UTC instants are both part of plan correctness.

Unit tests exercise planners and boundary rules. PostgreSQL integration tests
exercise authorization, migrations, deduplication and recovery paths. Browser
tests cover admin interactions and access denial. Device tests exercise
permissions, native alarms, caches and offline synchronization.

## Infrastructure footprint and platform dependencies

Confirm OVH region and size, DNS and TLS, optional off-VPS backups, Google
Android and web clients and signed app identities, FCM, and Android signing.
Prove Health Connect and Radzen Hybrid compatibility, exact alarm behavior,
and package licensing and restore before adoption. Verify the approved feed
rights and weather data permissions. A separate cache, broker, event store
and saga orchestration are postponed until measured need or a new boundary
justifies their operational cost.

## Decision index

The [ADR index](../adr/README.md) records topology, data storage, mobile
hosting, identity, HTTP contracts, offline sync, alarms, pricing, health
controls, deployment, background work and release verification.
