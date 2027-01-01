# ADR-0021: Release publicly without off-server backups

- Status: Proposed
- Date: 2027-01-01
- Deciders: @AnnabiGihed
- Supersedes: ADR-0010 (in part: backups outside the server and a restore
  drill before public release), ADR-0012 (in part: the recovery drill as
  release evidence)

## Context

ADR-0010 and ADR-0012 require encrypted backups outside the server and a
restore drill before a public release. The release workflow enforced this. It
published nothing on the `public` channel until the server reported recent
copies.

The owner decided not to set up storage with a second provider, and wants the
first version published as a full release. The requirement would block that
release for good.

Two other conditions of ADR-0012 are still open on this date. Most checks on
real phones are not done, and the privacy notice has no approved text.

## Decision

We publish on the `public` channel without off-server backups and without a
restore drill. The workflow requires only that the server runs the same commit
and that no newer release exists.

- The server keeps its own dumps: twice a day, and before each deployment.
- The off-server copy stays available. It starts when its settings are filled
  in, and `veyra-backup status` still reports what is missing.
- This decision does not waive the phone, privacy and health checks of
  ADR-0012. The owner publishes before they are complete and accepts that.

## Consequences

### Positive

- The first version can be published as the latest release.
- There is no second provider to pay for, secure and watch.

### Negative

- Losing the server or its disk loses every account and all its data for good.
- The dumps on the server are not encrypted with a recovery key. Only the root
  user can read them.
- A person who gains root access can remove the data and its dumps together.
- Nothing proves that a dump can be restored on another server.

## Alternatives considered

- **Keep the `preview` channel.** Rejected by the owner. It publishes the same
  app, but labels it as a pre-release.
- **Set up off-server backups first.** Rejected by the owner.
- **Report the missing copies as a warning in the workflow.** Rejected. A
  warning that is always there is soon ignored, and the server already reports
  the state.
