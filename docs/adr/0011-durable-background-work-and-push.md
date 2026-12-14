# ADR-0011: Use durable jobs and push sync hints

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

Price imports and schedule-related delivery can retry or outlive the API
request. External delivery can succeed while the caller times out.

## Decision

We propose one Pivot-compatible durable scheduler backed by PostgreSQL,
initially one active worker. Persist user state and integration intent
atomically where required. Poll pending work, retry transient failures with
bounded backoff, and expose terminal failures for review. Job effects are
idempotent and mutually exclusive per logical partition. Use Firebase Cloud
Messaging for an opaque sync hint; clients pull the actual state.

## Consequences

### Positive

Jobs survive restarts and clients recover from duplicated or missing hints.

### Negative

The scheduler and backlog need monitoring. Provider job and distributed-lock
semantics require a compatibility spike.

## Alternatives considered

In-process timers are easy to start but lose scheduling state at restart. A
separate broker can isolate workloads but adds topology and operations that
the initial volume has not justified.
