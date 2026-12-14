---
name: message-reporting
description: Design and maintain failed-message reports, recipient history, filters, pagination, exports, and navigation restoration. Use for message consultation and reporting workflows, excluding delivery orchestration.
---

# Message reporting

## Establish the reporting contract

Read the active application's report requirements, data model, identity rules, and permission boundaries.
Distinguish read-only consultation from resend or delivery actions; adding a report does not authorize either.
Do not assume a fixed date range, application filter, status set, or recipient normalization rule.

Specify which fields are editable filters, which filters are applied, and whether a first visit auto-loads.
Define date inclusivity and timezone conversion, optional end dates, paging, sorting, and maximum result sizes.
Keep recipient identifiers as strings where leading zeros matter and normalize only documented separators.

## Query and navigation behavior

Authorize queries and exports at the server boundary.
Use parameterized queries and cancellation. Enforce limits in the query layer, not merely in the UI.
Preserve the last applied filters and sort separately from unapplied form edits.
Decide whether browser Back and in-app Back restore cached rows or fetch current results; implement both consistently.
Validate local return URLs to prevent open redirects.
Use stable ordering and an explicit snapshot policy where data can change during pagination or export.

## Exports

Define the exported columns, scope, ordering, encoding, locale, and treatment of pagination.
Export applied query state instead of accidental unsaved edits.
Apply the same authorization and data minimization as the report.
Mitigate spreadsheet formula injection for untrusted cell text and retain identifier formatting.
Use streaming or bounded batches for large results and propagate cancellation.

## Fixtures and verification

Keep synthetic fixtures restricted to approved development/test environments.
Choose deterministic dates and identities; do not depend on fixtures remaining inside a sliding date window.
Verify empty results, boundaries, status filters, pagination, recipient normalization, authorization,
navigation restoration, and export consistency.
For UI implementation, use `blazor-components` or the active UI stack; use `difa-component-library`
only after Bricks and that component library are explicitly selected.
