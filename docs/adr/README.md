# Architecture decision records

These records are proposed for technical review. They distinguish product
constraints approved on December 14, 2026 from the technical recommendations
that implement them. Approve an ADR through the repository review workflow
before treating its proposed choices as final.

| ADR | Decision | Status |
| --- | --- | --- |
| [0001][adr-0001] | Use a Pivot modular monolith | Proposed |
| [0002][adr-0002] | Use PostgreSQL and relational read models | Proposed |
| [0003][adr-0003] | Use Android MAUI Hybrid and Radzen | Proposed |
| [0004][adr-0004] | Use Google-only sign-in and scoped sessions | Proposed |
| [0005][adr-0005] | Use versioned HTTP and build-generated OpenAPI | Proposed |
| [0006][adr-0006] | Keep plans server-owned with a bounded offline outbox | Proposed |
| [0007][adr-0007] | Execute versioned wake schedules on Android | Proposed |
| [0008][adr-0008] | Use provenance-based Belgian price observations | Proposed |
| [0009][adr-0009] | Keep health guidance consented and reviewed | Proposed |
| [0010][adr-0010] | Deploy to an EU OVH VPS with tested recovery | Proposed |
| [0011][adr-0011] | Use durable jobs and push sync hints | Proposed |
| [0012][adr-0012] | Verify contracts, devices and recovery before release | Proposed |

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
