# ADR-0019: Publish on the shared server through GitHub Actions

- Status: Proposed
- Date: 2026-12-29
- Deciders: @AnnabiGihed
- Supersedes: ADR-0010 (in part: its own reverse proxy and server)

## Context

ADR-0010 places Veyra on an OVH virtual private server (VPS) in the EU with
its own reverse proxy. The owner already runs such a server for other
applications and asked to publish the API and the Android package (APK) the
way the Parking Tracker project does.

These forces shape the decision:

- The server has 4 GB of memory. The other applications already plan to use
  about all of it.
- Veyra stores health data. A neighbour on the same server must not reach it.
- ADR-0010 requires encrypted backups outside the server. Parking Tracker
  keeps its backups with the same provider only.
- The repository is public, so a published GitHub release is public too.
  ADR-0012 requires device, health, privacy and recovery evidence first.

## Decision

We publish from GitHub Actions to the shared OVH server.

- **Images.** We build the API, jobs, web and migrator images and test them
  together. We then build them again from the same commit and build cache, and
  push them to private packages in GitHub Container Registry.
  A pushed tag never changes. The server runs images by digest.
- **Deployment.** We deploy over SSH to a forced command that accepts only
  `deploy`, `rollback` and `status`. It dumps the database, migrates once as
  the owner role, starts the release, and checks the API, the admin site and
  the worker heartbeat. It restores the previous release when a check fails.
- **Isolation.** The shared Caddy proxy is the only public entry. The database
  sits on an internal network. The web host has no database access. The worker
  reaches the internet through its own filtered bridge. Each host has its own
  database role, and the worker cannot read health data.
- **Recovery.** The server dumps the database twice a day. When off-server
  storage is set up, we encrypt the dumps with `age` and copy them there. We
  then also copy the record of deletions, withdrawals and opt-outs every five
  minutes.
- **APK.** We sign the APK with a key that belongs to Veyra only. We release
  it only after the server runs the same commit, with a higher version and an
  unchanged certificate.
- **Release channel.** The variable `VEYRA_RELEASE_CHANNEL` starts as
  `private-test`, which creates a draft release that only maintainers see.
  With `preview`, every release is a visible pre-release that anyone can
  download, so the owner can install it on a phone without a GitHub sign-in.
  It deviates from ADR-0012, because the release evidence of that decision is
  not complete yet. The owner chooses this channel, and GitHub labels the
  release as a pre-release.
  With `public`, releases are published as the latest one. ADR-0021 explains
  why this needs no off-server copy.
- **Memory.** We refuse a first deployment when the server has less than
  1,200 MB of memory available.

ADR-0021 makes the off-server backup and restore drill of ADR-0010 optional.
The worker creates its own Hangfire tables, in a schema that it owns.

## Consequences

### Positive

- The owner operates one known deployment model for both applications.
- A failed release returns to the previous one without a person.
- With off-server storage, recovery does not depend on the server or its
  provider.

### Negative

- The applications share one server, one proxy and one failure domain.
- The server probably needs an upgrade to 8 GB before the first deployment.
- Outbound traffic of the API crosses the shared proxy network unfiltered.
- Losing the server loses all data, unless off-server storage is set up. It
  can then still lose up to five minutes of deletion records.
- Migrations must keep the previous release working, so some changes take two
  releases.
- A second storage provider and its keys need care.
- With `preview` or `public`, anyone can install the app before the device
  checks and the privacy review are done.
- The pushed images are not the exact files that were tested. When the build
  cache is gone, they are rebuilt from the same pinned inputs.

## Alternatives considered

- **A dedicated server.** Rejected for now. It isolates health data better but
  adds a second server to run. It stays the way out if sharing fails.
- **Backups with the server provider only.** Rejected, because it protects
  against fewer failures than a copy with another provider.
- **Published releases from the first merge.** Rejected. Anyone could install
  an app that has not passed its health and privacy checks. The `preview`
  channel accepts that risk only after the owner chooses it.
