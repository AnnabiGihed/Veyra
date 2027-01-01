# ADR-0015: Extend the region spacing waiver to all C# source

- Status: Accepted
- Date: 2026-12-29
- Deciders: @AnnabiGihed
- Supersedes: ADR-0014 (in part: the list of files in scope)
- Waiver-expires: 2027-03-14

## Context

[ADR-0014](0014-preserve-pivot-region-spacing.md) waives StyleCop SA1514 for
the host bootstrap files only. The feature implementation adds C# types in
every project, and each one meets the same conflict: the C# regions rule
forbids a blank line after `#region`, and SA1514 requires it.

The mandatory `Features/Shared` folder also produces a namespace segment
that CA1716 rejects because `Shared` is a Visual Basic keyword.

## Decision

We waive SA1514 for all C# files under `src/` and `test/` until
March 14, 2027, the date ADR-0014 already sets. We exclude namespaces from
the CA1716 check and keep it for types, members and parameters. All other
documentation, naming and layout rules stay enforced.

The waiver takes effect when the decider accepts this record.

## Remediation plan

Follow the ADR-0014 plan: by March 14, 2027, adopt a StyleCop version or
setting that is compatible with the region layout, then remove both entries.

## Consequences

### Positive

New types follow one region layout, and the build stays free of warnings.

### Negative

A missing blank line before a documentation header is no longer reported.
Reviewers must notice it.

## Alternatives considered

- **List each new file.** Rejected. The list would grow with every type and
  hide the scope of the exception.
- **Add the blank line.** Rejected. It breaks the regions rule in every file.
