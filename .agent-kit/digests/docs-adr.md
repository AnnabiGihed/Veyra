# docs-adr (digest)

FAVV-AFSCA Architecture Decision Record rules. Use when a change involves a significant technical decision (database, broker, framework, protocol, architectural pattern, deployment target, auth scheme, API versioning, team-wide tooling), when asked to write, review, supersede or deprecate an ADR, when an exception or waiver to a Mandatory standard is needed, or when maintaining the ADR index. Covers when an ADR is required, numbering, the template, status lifecycle and immutability.



## 1. When an ADR is required
- 🔴 **R1.** Write an ADR for any of:
  - database, message broker, cache or other core infrastructure;
  - framework, language or major third-party library;
  - protocol (REST vs gRPC, sync vs async);
  - significant architectural pattern (event sourcing, CQRS, saga orchestration, hexagonal architecture);
  - deployment target (Kubernetes vs managed PaaS, single- vs multi-region);
  - authentication and authorization scheme;
  - API versioning strategy;
  - build, test and release tooling that affects the whole team;
  - an exception or waiver to a Mandatory documentation rule (`Documentation Standards / R4, R23`).
- 🟡 **R2.** Also write one whenever a future maintainer is likely to ask "why not X instead?".
- 🟢 **R3.** Not for version bumps, cosmetic refactors or local style preferences.

## 2. Location, numbering and names
- 🔴 **R4.** ADRs live in `docs/adr/`.
- 🔴 **R5.** File name: `NNNN-kebab-case-title.md`, four-digit sequential number: `0007-use-azure-service-bus-for-outbox.md`.
- 🔴 **R6.** Numbers are never reused.
- 🟡 **R7.** Maintain `docs/adr/README.md` as an index and update it in the same PR as every new ADR or status change:

## 3. Template
- 🔴 **R8.** Mandatory header and sections. 🟡 **R9.** Recommended additional sections: *Alternatives considered* and, when replacing an ADR, the *Supersedes* line.
- Title: present tense, states the decision, not the question: "Use client-supplied idempotency keys for POST /payments", not "Idempotency strategy".
- 🟡 **R10.** *Context* describes the forces, not the solution.
- 🟡 **R11.** *Decision* uses active voice and imperative commitment: "We adopt X", "We use Y".
- 🟡 **R12.** *Consequences* lists **both** positive and negative outcomes.
- **Deciders** and **Date**: use the names the user gives and today's date.

## 4. Status lifecycle
- 🔴 **R13.** Valid statuses, exactly as written: `Proposed`, `Accepted`, `Deprecated`, `Superseded by ADR-NNNN`.
- 🔴 **R14.** An `Accepted` ADR is immutable.
- 🔴 **R15.** Superseding links both ways.
  1. New ADR: add `- Supersedes: ADR-NNNN` to its header and explain in *Context* what changed since the old decision.
  2. Old ADR: change only its `Status:` line to `Superseded by ADR-MMMM`.
  3. Update the index.
- 🟡 **R16.** Never delete Deprecated or Superseded ADRs.

## 5. Authoring process
- 🟡 **R17.** Write the ADR before implementing.
- 🟡 **R18.** Open the ADR in a PR with status `Proposed`.
- 🟡 **R19.** Accepted ADRs are announced in the team channel.
- 🟢 **R20.** `adr-tools`, `log4brains` or `adr-manager` may be used to scaffold and render.

## 6. Review and scope
- 🔴 **R21.** ADRs go through PR review like code, with at least one technical approver.
- 🟡 **R22.** ADRs affecting more than one team are also reviewed by the architecture guild.
- 🟡 **R23.** Project decisions live in the project repository; organization-wide decisions ("We standardize on .NET 8") live in the central architecture repository.
- 🟡 **R24.** A project ADR may override an organization-wide ADR only when its *Context* justifies it and links to the organization ADR.

## 7. Review checklist
- [ ] File in `docs/adr/`, correctly numbered, kebab-case, number never used before.
- [ ] Header has Status, Date (ISO), Deciders; `Supersedes` when applicable.
- [ ] Context, Decision and Consequences present; Decision is a firm "We ..." statement.
- [ ] Consequences contain at least one real negative.
- [ ] Alternatives considered, with rejection reasons.
- [ ] No Accepted ADR has had its content changed; supersession links both ways.
- [ ] Index updated.

## 8. Anti-patterns to reject
- "We will use MongoDB." with no context, alternatives or consequences.
- Consequences that read like marketing: "Fast.
- Editing an Accepted ADR to change the decision.
- Retroactive ADRs written long after the fact; acceptable as a last resort, but say so in *Context* and treat it as a signal that decisions are not being recorded up front.

## 9. Pivot.Framework decisions that require an ADR (R1 applied)
- Persistence provider: SQL Server (default) vs PostgreSQL (`Pivot.Framework.Infrastructure.Persistence.PostgreSQL`); read/write context split.
- Read store: EF Core read models vs MongoDB (`Pivot.Framework.Infrastructure.ReadStore.MongoDB`).
- Transport: RabbitMQ vs in-process publisher; exchange/routing-key design and topology (quorum queues, DLQ).
- Outbox drain mode: `BackgroundPolling` vs `ImmediateAfterRequest`, polling interval, retry/dead-letter policy.
- Enabling the event store (`includeEventStore: true`), projection rebuild/versioning strategy, event upcasting.
- Using sagas (`ISagaOrchestrator`) vs choreography through integration events.
- Authentication topology: Keycloak realm/client layout, audience, Redis token caching and revocation, Blazor Server vs BFF, Hangfire dashboard access.
- API style and versioning: REST (`Containers.API`, `AddPivotApiVersioning` readers) vs gRPC (`Containers.Grpc`).
- Any deviation from the framework (bypassing `UnitOfWork`, custom exception mapping, a second transaction owner) — recorded as a waiver/deviation ADR.


Full skill with explanations and examples: `docs-adr/SKILL.md` in the installed skill folder.
