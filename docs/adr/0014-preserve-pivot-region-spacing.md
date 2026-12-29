# ADR-0014: Preserve Pivot region spacing in host bootstraps

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed
- Waiver-expires: 2027-03-14

## Context

The C# regions skill prohibits a blank line directly after `#region`.
StyleCop SA1514 requires that line before the documented first member in
the initial host bootstraps. The build reproduces this conflict with the
centrally pinned analyzer set.

## Decision

We temporarily waive SA1514 only in the scaffold's C# entry points and
shared server defaults, as scoped in the root EditorConfig. Retain the Pivot
region layout and all other documentation and analysis checks.

## Remediation plan

By March 14, 2027, review the shared C# layout and supported StyleCop
settings. Adopt a compatible combination, remove the exception, and
rebuild with SA1514 enabled. If the conflict persists, require a new
approved waiver before the next release.

## Consequences

### Positive

The host bootstraps follow the approved region layout and can build.

### Negative

The affected bootstrap files lose SA1514 checks temporarily. All other
C# files retain the normal analyzer configuration.
