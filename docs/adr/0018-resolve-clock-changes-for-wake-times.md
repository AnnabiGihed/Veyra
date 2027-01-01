# ADR-0018: Resolve clock changes for wake times

- Status: Proposed
- Date: 2026-12-29
- Deciders: @AnnabiGihed

## Context

A local time can be missing in spring and can occur twice in autumn. The
[planning rules](../reference/planning-policies.md) ask for a visible rule
before fixtures are locked. .NET throws for a missing local time and picks the
later instant for a repeated one.

## Decision

We convert plan times to instants on the server.

- A missing time becomes the first valid instant after the gap.
- A repeated time becomes the earlier of the two instants.
- We compute sleep, morning tasks and buffers between instants, never between
  clock times. A morning that contains the change keeps its full length.
- An affected alarm carries a clock-change warning. The user confirms the plan
  with that warning visible.

This rule is provisional until the decider accepts it. One question stays
open: which alarm rings when a clock change enters the 14-day window and the
user has not confirmed the warning. Until then the API flags the alarm and
keeps the resolved instant.

## Consequences

### Positive

Neither case wakes the user later than the plan intended, and sleep duration
stays correct on both dates.

### Negative

In autumn the alarm can ring one clock hour earlier than some users expect.

## Alternatives considered

- **Shift a missing time by the gap.** Rejected. It wakes the user later.
- **Use the .NET default.** Rejected. It fails in spring and picks the later
  instant in autumn.
