# ADR-0005: Use versioned HTTP and build-generated OpenAPI

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

Mobile releases and admin deployments may run different versions. Offline
writes must be safe to repeat and semantic action failures need stable codes.

## Decision

We use JSON over HTTP with a path major version, initially /api/v1. Generate
OpenAPI from endpoint metadata as part of the build, commit the generated
specification when endpoints exist, and generate the mobile client from it.
Check client compatibility and contract drift in CI. Use ETags for cacheable
reads, expected versions for state transitions, and request idempotency for
accepted offline writes. Return structured Problem Details for API errors.

## Consequences

### Positive

A versioned contract gives the mobile app independently testable
compatibility.

### Negative

Breaking changes require parallel contract support and a retirement plan.

## Alternatives considered

gRPC gives strongly typed messaging but adds a separate protocol across the
current clients. A design-first OpenAPI file would govern interfaces before
coding but diverges from the approved build-generation approach.
