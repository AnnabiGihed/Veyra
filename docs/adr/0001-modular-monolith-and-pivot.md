# ADR-0001: Use a Pivot modular monolith

- Status: Proposed
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

The first release combines scheduling, nutrition, shopping and tracking. A
small deployment must preserve transaction boundaries without requiring
separate services for each feature.

## Decision

We use ASP.NET Core on .NET 11 with Pivot.Framework. We propose a modular
monolith with feature-owned domain and application modules, inward
dependencies, and Pivot command and query contracts. Stored aggregate state
is authoritative. Read projections can serve Today and lists, with async
delivery where a boundary requires it.

## Consequences

### Positive

Feature ownership and transactional writes stay explicit inside one service.

### Negative

The API is a shared deployment and teams must guard module dependencies in
code.

## Alternatives considered

A service per feature provides independent deployments, at the cost of
distributed transactions and on-call overhead. Full event sourcing enables
replay but adds migration and event-governance costs for sensitive data. Use
audit records and versioned plans for the first release.
