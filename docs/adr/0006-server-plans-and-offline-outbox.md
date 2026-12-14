# ADR-0006: Keep plans server-owned with a bounded offline outbox

- Status: Proposed
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

Users need usable alarms and routine actions without signal. The API owns
plan calculations and durable health data. The mobile app cannot use a local
database.

## Decision

We store canonical data on the server. We keep rebuildable client read and
alarm snapshots and a separate, encrypted opt-in action file. Allow water and
food additions and routine and shopping check-offs to queue. Use stable
operation IDs, account binding, state revisions, explicit retry states, and a
200-action, seven-day submission limit. Require a live API call for planning,
alarm changes, account changes, and supplement or medication edits.

## Consequences

### Positive

Offline actions remain available within clear, testable boundaries.

### Negative

Unsent actions can expire and must be surfaced. Replaced plan or list targets
may require user resolution.

## Alternatives considered

Online-only actions simplify correctness but remove key use in stores and
travel. A replicated device database offers richer offline operation but
violates the approved storage rule.
