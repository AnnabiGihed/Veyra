# ADR-0004: Use Google-only sign-in and scoped sessions

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

The demo must work without an account. Personal actions, health data and
administration require a verified principal.

## Decision

We use Google as the sole sign-in provider. We propose Android Credential
Manager and standard Google OpenID Connect for web. Validate provider tokens
on the server and key the Veyra account by verified provider subject. Use
app-specific revocable sessions for API access. Keep admin credentials and
roles separate from regular account access and authorize administration on
the server. Select and verify a compatible Pivot integration before release.

## Consequences

### Positive

The app has no password storage or password reset surface.

### Negative

Google availability and configuration become dependencies for new sign-ins
and reauthentication.

## Alternatives considered

A local password store adds recovery and credential operations outside scope.
A broker centralizes identity, with another service and lifecycle to operate.
Revisit a broker if the direct Google and Pivot flows cannot meet the
verified requirements.
