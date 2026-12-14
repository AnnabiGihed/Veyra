# ADR-0003: Use Android MAUI Hybrid and Radzen

- Status: Proposed
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

The plan requires Android at launch, Radzen in the mobile and admin
experiences, and native alarm behavior.

## Decision

We use .NET MAUI Blazor Hybrid with Radzen for mobile and a Blazor Web App
with Radzen for the admin back office. Put Android alarms, notifications,
permissions, credential access, secure storage, and Health Connect behind
platform boundaries. Share UI only where both hosts have the same behavior
and trust level. The signed-out preview is a clearly marked, offline
fictional dataset.

## Consequences

### Positive

The stack matches the approved UI choices and exposes native capabilities.

### Negative

The WebView and native boundaries need device tests in addition to browser
tests.

## Alternatives considered

A mobile browser app reduces host tooling but would require re-evaluating the
alarm and platform integration goals. Fully native screens reduce WebView
concerns but give up the selected Radzen mobile UI.
