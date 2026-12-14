---
name: work-board-configuration-and-validation
description: Configure and validate work-tracker schemas and automation without losing workflow evidence. Use when changing fields, states, issue forms, hierarchy rules, views, or board checks.
---

# Board configuration and validation

Inspect the existing tracker schema, automations, item contracts, and project policy before changing them.
Use `github-board-operations` for GitHub Projects; use the active provider's supported API for other trackers.
Do not assume GitHub and Azure Boards have identical state, type, or hierarchy semantics.

Record the requested schema change and its effect on existing items, forms, queries, reports, and automations.
Prepare a migration or compatibility plan where fields or values are removed or renamed.
Verify the intended automation with representative valid and invalid items and check idempotent retries.

Automation may synchronize recorded facts; it must not invent approvals, mark failed acceptance complete,
silently reschedule work, or treat a missing field as a successful gate.
Run the project's available report before and after mutation and verify existing data remains accessible.
Report unreadable fields and permissions explicitly instead of substituting a clean local report.
