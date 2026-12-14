---
name: pivot-messaging-outbox
description: Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.Messaging.EntityFrameworkCore
  — transactional outbox, transports and consumer side. Use when registering AddEfCoreWritePersistence, choosing
  RabbitMQ vs in-process transport, configuring outbox drain modes (AddOutboxDraining, UseImmediateOutboxDraining,
  ConfigureOutboxRetry), RabbitMQ settings/topology/routing (AddRabbitMQPublisher, AddRabbitMQTopology, IOutboxRoutingResolver),
  consuming events with RabbitMQReceiver, the inbox and idempotent commands, domain→integration event mapping, publishing
  integration events, the projection dispatcher, or debugging why events are not delivered / are duplicated / land
  in a DLQ. Also for changes in Src/Infrastructure/Pivot.Framework.Infrastructure.Messaging.EntityFrameworkCore.
---

# Pivot messaging outbox

Read the active repository instructions and selected package/version before provider-specific guidance.
Use `source-verification` for version-sensitive APIs and suspected upstream defects.
The detailed guide records contract examples, not proof of compatibility with an uninspected package version.

## Choose the relevant section

- Applicability
- End-to-end flow
- 1. Write-side bundle
- 2. Transport — pick exactly one `IMessagePublisher`
- 3. Draining the outbox (exactly one mode)
- 4. Consumer side (RabbitMQ receiver)
- 5. Inbox and idempotent commands
- 6. Integration events
- 7. Projection dispatcher
- Other registrations in this package
- Troubleshooting checklist
- Changing this package

Read the applicable sections of [the detailed guide](references/detailed-guide.md), including prerequisites,
rather than unrelated integrations. Do not copy private API examples until the source or package contract
is verified. The existing framework choice and project scope still govern the work.
