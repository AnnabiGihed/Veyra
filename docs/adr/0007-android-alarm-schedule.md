# ADR-0007: Execute versioned wake schedules on Android

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

A wake alarm must work without a network connection. Permissions, reboots,
time changes and device behavior can change delivery.

## Decision

We publish a rolling 14-day approved schedule and let the Android app
register it locally. Use stable alarm IDs, version-aware reconciliation, an
observable registration result, a test alarm, and a clearly labeled
standard-notification fallback. Treat push as a sync hint. Confirm changes to
alarm time before applying them. Verify exact alarm and full-screen policies
at release.

## Consequences

### Positive

Local registration keeps the wake alarm independent of timely push.

### Negative

Android permissions and device behavior limit the assurances the app can
give. Test real devices and expose degraded states.

## Alternatives considered

Push-per-alarm is simple but depends on connectivity and timely delivery. A
client-owned schedule would split planner logic and undermine confirmation.
