# ADR-0013: Expose a development API reference

- Status: Proposed
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

ADR-0005 calls for API metadata to be generated from the application. An
interactive reference helps developers find routes and try approved requests
from local orchestration. The first scaffold has no feature endpoints or
authentication configuration.

## Decision

We use ASP.NET Core OpenAPI as the single document generator and Scalar as
the interactive reference. The API maps the OpenAPI document in each
environment. Scalar is available at `/scalar` in Development and linked
from the local Aspire dashboard. The document gains contract metadata and
security schemes as the implemented endpoints require them. The generated
contract is committed when feature endpoints exist as specified in
[ADR-0005](0005-versioned-http-and-openapi.md). During the empty scaffold,
the document is generated at runtime. Enable and verify build-time
generation with the first feature endpoint, when the contract is committed.

## Consequences

### Positive

The local reference uses the same endpoint metadata as the exported contract.

### Negative

The viewer adds a development-facing dependency. Verify its exposure rules
alongside the OpenAPI endpoint when changing host or security configuration.

## Alternatives considered

Swagger UI would also provide interactive documentation. Scalar consumes the
ASP.NET Core OpenAPI output directly and matches the scaffold's standard
development reference. A raw document alone lacks a browsable local workflow.
