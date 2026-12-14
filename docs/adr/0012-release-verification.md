# ADR-0012: Verify contracts, devices and recovery before release

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

A web smoke test cannot establish wake-up reliability, sync correctness, or
operational recovery.

## Decision

We propose repository CI for the generated API contract, SDK and package
compatibility, unit and PostgreSQL integration tests, and admin browser
checks. Run signed Android checks and real-device alarm verification on five
devices from different manufacturers. Make release evidence include
accessibility, privacy, safety review, approved source coverage and a
recovery drill.

## Consequences

### Positive

The release checks measure the system properties users rely on.

### Negative

Real-device verification and data and health reviews take time and may delay
a release when a gate fails.

## Alternatives considered

Emulator-only runs are repeatable but do not cover manufacturer alarm
behavior. Manual verification alone cannot reliably catch retry, contract or
data regressions.
