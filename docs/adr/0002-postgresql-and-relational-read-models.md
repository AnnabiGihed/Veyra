# ADR-0002: Use PostgreSQL and relational read models

- Status: Proposed
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

Plans, account data and command deduplication need transactional persistence.
Store discovery may require distance queries. The release plan selects
PostgreSQL with EF Core and identifies PostGIS.

## Decision

We use PostgreSQL and the Pivot-compatible EF Core provider with reviewed
migrations. We propose relational read models and query projections in the
same database. Enable PostGIS when the store-distance slice proves its need.
Keep user ownership on every private record and enforce it on reads and
writes.

## Consequences

### Positive

A shared database supports transactional updates and straightforward backup
and recovery.

### Negative

Read workloads share database capacity with writes. Indexes, query budgets
and migrations need verification.

## Alternatives considered

SQL Server also supports relational transactions but changes provider and
operations. A separate document read store gives scaling independence at the
cost of projection lag, consistency checks and another backup path.
