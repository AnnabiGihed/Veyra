# Deploy and recover Veyra

This is a proposed operational procedure. Host and CI commands must be
added and exercised with the deployment artifacts before public release.

## Prepare the deployment

1. Select an EU OVH VPS and size it with concurrent API requests, web
   sessions, imports, and backup load. Verify CPU, memory, disk, database
   write-ahead logs and temporary backup headroom.
1. Prepare an isolated staging deployment with synthetic users and separate
   database, Google, FCM, signing, registry and backup credentials.
1. Expose only required HTTPS ingress through the reverse proxy. Restrict
   administration and SSH, enforce IPv4 and IPv6 host rules, and keep the
   database and job interfaces private. Keep the public account deletion
   request reachable without opening staff-only routes.
1. Verify that encryption covers persistent data and backups, and that
   recovery credentials and keys are available outside the VPS. Configure
   redacted application diagnostics and independent external monitoring.
1. Define the operator, support channel, maintenance window, alert response
   and restore objectives. Proposed goals are a recovery point of at most
   24 hours and a recovery time of at most eight hours.

## Release and rollback

1. Validate and scan immutable container images and the signed Android
   artifact. Deploy the tested images by digest. Record migrations,
   rollback compatibility, and the exact mobile signing identity.
1. Verify a recent encrypted backup. Quiet jobs if required and run the
   migration once through an independently scoped role. Record success.
1. Start the intended API, admin web, worker and proxy. Verify readiness,
   reverse-proxy routing, unprivileged admin denial and public deletion.
   Exercise staging sign-in, a plan and alarm sync, price-import monitoring
   and one idempotent write.
1. Roll back to the previous image if the schema remains compatible.
   Otherwise choose an approved forward correction or a coordinated restore.
   Preserve data and the deletion and consent timeline during recovery.

## Back up and restore

- Propose twice-daily encrypted PostgreSQL backups stored in a private EU
  off-VPS location with independent recovery credentials. Treat VPS
  snapshots as supplemental. Verify backup age, readability, retention
  approval and key access. [OVH VPS backup guidance][ovh-backup]
- Restore to an isolated fresh host in an approved EU location. Prove image
  and configuration recovery, restore database data, verify ownership and
  replay receipts, and reconnect provider integrations safely.
- Reconcile deletion, consent withdrawal and feature opt-out records newer
  than the backup before restarting public traffic, push delivery or jobs.
  Revoke or rotate sessions and secrets as needed for the incident.
- Validate a smoke test with synthetic accounts, check backup metrics and
  measure recovery point and elapsed recovery time. Record results. Repeat
  after material topology changes and at the agreed drill cadence.

## Operate degraded services

- Monitor external reachability, latency, HTTP errors, disk, RAM, database
  health, backup age, job backlog and import recency.
- If a price feed is delayed, preserve timestamps, use labeled fallback,
  suppress stale rankings, and surface the failed source. Re-run only the
  affected partition with idempotent import behavior.
- If push is disrupted, rely on authorized client pulls and observe the
  backlog. Android continues to execute the locally registered window.
- If eligibility, privacy or exposure is uncertain, disable the affected
  path, preserve operational evidence without health records, and route
  the incident through the approved owner and notification procedure.

[ovh-backup]: https://docs.ovhcloud.com/en/guides/bare-metal-cloud/virtual-private-servers/using-automated-backups-on-a-vps
