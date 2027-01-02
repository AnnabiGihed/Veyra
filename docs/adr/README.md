# Architecture decision records

These records capture the technical decisions for the first release. A record
with the status Proposed still needs the owner's approval. Use the records with
the [approved release scope](../reference/release-scope.md).
The implementation checks in the design documentation still apply.

| ADR | Decision | Status |
| --- | --- | --- |
| [0001][adr-0001] | Use a Pivot modular monolith | Accepted |
| [0002][adr-0002] | Use PostgreSQL and relational read models | Accepted |
| [0003][adr-0003] | Use Android MAUI Hybrid and Radzen | Accepted |
| [0004][adr-0004] | Use Google-only sign-in and scoped sessions | Accepted |
| [0005][adr-0005] | Use versioned HTTP and build-generated OpenAPI | Accepted |
| [0006][adr-0006] | Keep plans server-owned with a bounded offline outbox | Accepted |
| [0007][adr-0007] | Execute versioned wake schedules on Android | Accepted |
| [0008][adr-0008] | Use provenance-based Belgian price observations | Accepted |
| [0009][adr-0009] | Keep health guidance consented and reviewed | Accepted |
| [0010][adr-0010] | Deploy to an EU OVH VPS with tested recovery | Accepted |
| [0011][adr-0011] | Use durable jobs and push sync hints | Accepted |
| [0012][adr-0012] | Verify contracts, devices and recovery before release | Accepted |
| [0013][adr-0013] | Expose a development API reference | Proposed |
| [0014][adr-0014] | Preserve Pivot region spacing in host bootstraps | Accepted |
| [0015][adr-0015] | Extend the region spacing waiver to all C# source | Accepted |
| [0016][adr-0016] | Bind API sessions to devices and rotate refresh tokens | Proposed |
| [0017][adr-0017] | Save operation receipts with their effects | Proposed |
| [0018][adr-0018] | Resolve clock changes for wake times | Proposed |
| [0019][adr-0019] | Publish on the shared server through GitHub Actions | Proposed |
| [0020][adr-0020] | Delete accounts from the web with a single-purpose Google check | Proposed |
| [0021][adr-0021] | Release publicly without off-server backups | Proposed |
| [0022][adr-0022] | Release labelled health estimates and open data | Accepted |
| [0023][adr-0023] | Ship Belgian shops from OpenStreetMap | Accepted |
| [0024][adr-0024] | Keep workouts and nights on the phone until they end | Proposed |
| [0025][adr-0025] | Release general exercise guides with open drawings | Accepted |

[adr-0001]: 0001-modular-monolith-and-pivot.md
[adr-0002]: 0002-postgresql-and-relational-read-models.md
[adr-0003]: 0003-android-hybrid-and-radzen.md
[adr-0004]: 0004-google-only-identity.md
[adr-0005]: 0005-versioned-http-and-openapi.md
[adr-0006]: 0006-server-plans-and-offline-outbox.md
[adr-0007]: 0007-android-alarm-schedule.md
[adr-0008]: 0008-price-ingestion-and-freshness.md
[adr-0009]: 0009-health-guidance-and-feature-controls.md
[adr-0010]: 0010-ovh-vps-and-recovery.md
[adr-0011]: 0011-durable-background-work-and-push.md
[adr-0012]: 0012-release-verification.md
[adr-0013]: 0013-expose-a-development-api-reference.md
[adr-0014]: 0014-preserve-pivot-region-spacing.md
[adr-0015]: 0015-extend-the-region-spacing-waiver.md
[adr-0016]: 0016-bind-api-sessions-to-devices.md
[adr-0017]: 0017-save-operation-receipts-with-effects.md
[adr-0018]: 0018-resolve-clock-changes-for-wake-times.md
[adr-0019]: 0019-publish-on-the-shared-server-through-github-actions.md
[adr-0020]: 0020-delete-accounts-from-the-web.md
[adr-0021]: 0021-release-publicly-without-off-server-backups.md
[adr-0022]: 0022-release-health-estimates-and-open-data.md
[adr-0023]: 0023-ship-belgian-shops-from-openstreetmap.md
[adr-0024]: 0024-keep-workouts-and-nights-on-the-phone-until-they-end.md
[adr-0025]: 0025-release-general-exercise-guides-with-open-drawings.md
