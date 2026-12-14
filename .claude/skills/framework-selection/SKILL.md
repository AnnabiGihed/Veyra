---
name: framework-selection
description: Ask the user to choose Bricks or Pivot.Framework before framework-dependent code generation or technical
  decisions. Enforce one family only and prevent cross-framework dependencies, types, authentication, UI or DI.
---

# Framework selection

## Framework selection — applies before implementation

Before generating code or making a decision that depends on the application framework, ask:
**“Which framework should I use for this work: Bricks or Pivot.Framework?”**
An explicit answer already given for this work remains valid; do not ask again. Repository packages,
old ADRs, examples and defaults reveal compatibility constraints, but do not substitute for the user's choice.
Continue independent inspection or framework-neutral work while awaiting the answer.

Use **one family only: Bricks OR Pivot.Framework, never both**. This includes transitive dependencies,
domain types, Result/Error, CQRS, persistence, outbox, DI, hosting, authentication and UI packages.
Do not import a helper or adapter from the other family. Neutral .NET/third-party dependencies are allowed.
If the selected family conflicts with the existing application, explain the conflict and ask whether to keep
the current family or undertake an explicitly scoped migration; do not start a partial migration.
Pure documentation inventory, Git operations, C++ work and framework-neutral fixes do not require this question.
Documents may compare both families; generated application code must use only the selected family.

- **Bricks selected:** read `bricks-overview` (modern FASFC.Bricks) or `bricks-persistence-overview`
  (legacy Bricks.Persistence), according to the actual project, plus the relevant `bricks-*` skills.
  STS/`Bricks.Identity`, DIFA/Bricks components and Bricks.Orleans are Bricks-family integrations.
  Verify the generation and APIs; these are not interchangeable with each other or with Pivot.
- **Pivot.Framework selected:** read `pivot-framework` and the relevant `pivot-*` skills.
  Use Pivot's own domain, CQRS, persistence, Result, DI, hosting and authentication contracts.
  Its Keycloak integrations do not authorize adding Bricks STS or DIFA packages.
- Common style, documentation and testing principles apply to both. Concrete types and examples in a
  provider-specific reference apply **only** to that provider. Verify APIs in source/packages before use.
- Reusable conventions are project-neutral. Apply a consuming project's specific rules only within that project.
  FAVV infrastructure rules apply to FAVV deployments; they do not impose Azure, STS or Azure Pipelines
  on personal projects. Follow the user's task and project constraints without silently selecting a framework.

## Capability map

| Concern | Bricks | Pivot.Framework |
|---|---|---|
| Domain and results | FASFC.Bricks.Domain; legacy Bricks.Domain differs | Pivot.Framework.Domain and its Result/Error |
| Application CQRS | FASFC.Bricks.ApplicationCore; legacy Bricks.Persistence differs | Pivot.Framework.Application |
| Persistence / outbox | FASFC.Bricks EF Core or actual legacy implementation | Pivot EF Core plus Infrastructure.Abstraction / Messaging |
| API / DI | Bricks Tools.Api / Tools.DependencyInjection | Pivot Containers.API / Tools.DependencyInjection |
| Identity | Bricks.Identity STS skills, when required | Pivot authentication family, when required |
| UI | DIFA / Bricks components, when chosen | Project-approved neutral UI (e.g. Radzen); no DIFA dependency |
| Event sourcing | Actual Bricks generation, including project-specific Orleans | Pivot event store / sagas |

This is a routing map, not an API specification. Inspect actual source, project references and package
versions before implementation. Do not assume modern and legacy Bricks share signatures.
Record the explicit selection in the work item's design notes or task context; a repository profile is
compatibility evidence, not standing authorization to choose for a future framework-dependent request.
