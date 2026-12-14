---
name: architecture-proposal
description: Framework-aware guidance for designing a technical architecture proposal from business analysis. Use
  for this work after asking whether Bricks or Pivot.Framework should be used; never combine them.
---

# Architecture Proposal

Use when designing a technical architecture proposal from business analysis. First apply `framework-selection` and project instructions.

After explicit selection, load **only** the matching reference:

- Bricks: [Bricks guidance](references/bricks.md), with `bricks-overview` or the actual legacy-generation skill.
- Pivot.Framework: [Pivot.Framework guidance](references/pivot-framework.md), with `pivot-framework`.

Common requirements: use actual package APIs, keep dependencies inward, respect the existing runtime and
test stack, preserve persisted contracts, document observable changes, and run meaningful checks.
An existing solution is not a request to scaffold, upgrade or replace its architecture.
Historic mandatory defaults in the chosen reference apply within that project's approved context;
they never select the framework, identity provider, UI library or deployment platform for the user.
Framework-repository tests (`pivot-testing`) and consumer application tests have different conventions;
do not replace a working test stack as an incidental change.
