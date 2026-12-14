# framework-selection (digest)

Ask the user to choose Bricks or Pivot.Framework before framework-dependent code generation or technical decisions. Enforce one family only and prevent cross-framework dependencies, types, authentication, UI or DI.


## Framework selection — applies before implementation
- **Bricks selected:** read `bricks-overview` (modern FASFC.Bricks) or `bricks-persistence-overview`
- **Pivot.Framework selected:** read `pivot-framework` and the relevant `pivot-*` skills.
- Common style, documentation and testing principles apply to both.
- Reusable conventions are project-neutral.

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

Full skill with explanations and examples: `framework-selection/SKILL.md` in the installed skill folder.
