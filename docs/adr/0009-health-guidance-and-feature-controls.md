# ADR-0009: Keep health guidance consented and reviewed

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

Users can choose individual features. Recommendations touch health
information and must stay within the approved wellness scope.

## Decision

We require feature opt-in and purpose-specific consent where applicable. Keep
clinical interpretation with healthcare professionals. Capture user-confirmed
dietitian guidance, preview impact, enforce server safety limits and request
approval before changing nutrition targets. Keep supplement and medication
tracking informational. Turning a feature off stops its reminders and work;
independent data controls handle retention or deletion.

## Consequences

### Positive

Users control participation, and unapproved advice cannot be applied
automatically.

### Negative

Consent and feature dependencies add explicit states and test cases. Health
content must receive specialist review.

## Alternatives considered

Mandatory onboarding would increase collection and conflict with feature
choice. Automatic target changes remove an agreed user confirmation step.
