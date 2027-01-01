# ADR-0017: Save operation receipts with their effects

- Status: Proposed
- Date: 2026-12-29
- Deciders: @AnnabiGihed

## Context

Phones replay water, food, routine and shopping actions. The
[data model](../reference/data-model.md) requires the change and its
acknowledgement in one transaction. The Pivot idempotent command behavior
records its inbox row after the handler commits, has no account in its key and
supports only commands without a result value.

## Decision

We store an operation receipt in the same save as the change.

- The receipt is unique per account and operation ID. It also stores the
  command kind and a fingerprint of the request.
- The same ID with another kind or fingerprint is a conflict.
- The same ID with the same request returns the stored result identifier.
- The API refuses an action that the phone recorded more than seven days ago.
  Receipts stay for 30 days, longer than any valid replay.
- A receipt holds no health values. Account deletion removes the receipts.

We use one database context for all modules. Only the unit of work commits,
with one exception: consuming a sign-in challenge is a single statement that
stays consumed when the sign-in is refused.

## Consequences

### Positive

A crash cannot apply an action twice or acknowledge an action that was lost.

### Negative

Each offline command carries extra receipt code. The seven-day check relies on
the time that the phone reports.

## Alternatives considered

- **Pivot idempotent commands.** Rejected for the reasons in the context.
- **One database context per module.** Rejected. A change, its receipt and
  its outbox message could no longer share one save.
