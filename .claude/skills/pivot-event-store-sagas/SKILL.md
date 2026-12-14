---
name: pivot-event-store-sagas
description: Pivot.Framework only after explicit user selection. Pivot.Framework event store, projection rebuilds,
  projection versioning/promotion, event upcasting, and orchestrated sagas (EF Core implementations). Use when enabling
  includeEventStore/AddEventStore, reading an aggregate's event stream, rebuilding or blue/green-promoting a projection
  with IProjectionRebuilder/IProjectionCoordinator, versioning events with IEventUpgrader/EventVersionRegistry,
  or defining and running sagas with ISagaDefinition/ISagaStep/ISagaOrchestrator (AddSagaSupport), and when changing
  those classes.
---

# Pivot event store sagas

Read the active repository instructions and selected package/version before provider-specific guidance.
Use `source-verification` for version-sensitive APIs and suspected upstream defects.
The detailed guide records contract examples, not proof of compatibility with an uninspected package version.

## Choose the relevant section

- Applicability
- 1. Enabling the event store
- 2. Reading streams
- 3. Event versioning (upcasting)
- 4. Projection rebuilds
- 5. Projection version promotion (`IProjectionCoordinator`)
- 6. Sagas (orchestration)
- Tests

Read the applicable sections of [the detailed guide](references/detailed-guide.md), including prerequisites,
rather than unrelated integrations. Do not copy private API examples until the source or package contract
is verified. The existing framework choice and project scope still govern the work.
