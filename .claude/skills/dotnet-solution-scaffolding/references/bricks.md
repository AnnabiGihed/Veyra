# dotnet-solution-scaffolding: bricks guidance

Applies only after the user selects bricks. Project-specific examples remain project-specific. This file does not select identity, UI, broker or deployment services for other projects.

Use this skill to scaffold a brand-new solution in the canonical structure so it matches every other service in the estate from day one. This structure is mandatory for every new solution, regardless of size — a small API gets the same layout with fewer containers, never a flat `src/{Name}.Api` layout. Once the skeleton exists, features are added through `dotnet-ddd-cqrs-conventions`, which mirrors the structure this skill creates. If a solution already exists, don't invent a parallel layout — mirror the existing one.

## Canonical structure

```text
{Solution}.sln
src/
├── Containers/
│   ├── API/
│   │   ├── {Solution}.ApiService                 ← backend API host (ASP.NET Core)
│   │   └── {Solution}.PublicApi                  ← public-facing API host, when one is required
│   ├── Aspire/
│   │   ├── Defaults/
│   │   │   └── {Solution}.ServiceDefaults        ← shared Aspire service defaults (telemetry, health, resilience)
│   │   └── Hosting/
│   │       └── {Solution}.AppHost                ← .NET Aspire orchestration host (startup project)
│   ├── Jobs/
│   │   └── {Solution}.{JobName}                  ← background / batch workers (e.g. {Solution}.Import), when needed
│   └── UI/
│       ├── Core/
│       │   ├── {Solution}.Shared                 ← UI-shared components and contracts
│       │   └── {Solution}.ViewModels             ← view models, UI state
│       └── Hosting/
│           └── {Solution}.Web                    ← Blazor host, when the solution has a UI
├── Core/
│   ├── {Solution}.Application                    ← commands, queries, handlers, DTOs, app contracts (CQRS via mediator)
│   ├── {Solution}.Domain                         ← aggregates, value objects, domain events, domain contracts
│   └── {Solution}.IntegrationEvents              ← integration event contracts shared across services
└── Infrastructure/
    ├── {Solution}.Infrastructure                 ← messaging, external clients, auth, cross-cutting infra
    └── {Solution}.Persistence.EntityFrameworkCore ← DbContext, repositories, migrations, EF configuration
test/
└── (mirrors src/ exactly: same Containers/Core/Infrastructure folders,
     one {Project}.Tests per source project, plus {Solution}.E2E.Tests)
Directory.Build.props
Directory.Packages.props
README.md  CHANGELOG.md (Keep a Changelog, with [Unreleased])  CONTRIBUTING.md  LICENSE  nuget.config
docs/  (house documentation structure — defer to docs-as-code)
```

Folder names are exact and lowercase where shown: `src/`, `test/` (singular). Group folders inside `src/` are PascalCase as shown.

## Which parts are always present

- **Always:** `src/Core` (Application, Domain, IntegrationEvents), `src/Infrastructure` (Infrastructure, Persistence.EntityFrameworkCore), `src/Containers/Aspire` (ServiceDefaults + AppHost), the mirrored `test/` tree, build props, root files, and `docs/`.
- **Per need:** `Containers/API/{Solution}.ApiService` when the solution exposes an API (the common case); `{Solution}.PublicApi` only when a separate public surface is required; `Containers/Jobs/*` when there are background workers; `Containers/UI/*` when there is a Blazor front end.
- Never collapse the tree for a "simple" service. Fewer containers, same skeleton.

## Rules

- **Dependency direction points inward only.** `Domain` depends on nothing. `Application` depends on `Domain`. `IntegrationEvents` carries contracts only and stays dependency-free. `Infrastructure` and `Persistence` depend inward (Application/Domain), never on a container. Containers compose everything and own the composition root. A Domain project referencing EF Core or a web framework is a structural error.
- **Aspire hosts the composition.** If the build environment lacks or mismatches the Aspire workload, repair the version-matched Aspire SDK/package setup — never exclude the AppHost from the solution build or drop it from the skeleton to get a green build. `{Solution}.AppHost` is the startup/orchestration project; every runnable container project references `{Solution}.ServiceDefaults` for telemetry, health checks, and resilience defaults.
- **Persistence is its own project**, separate from generic `Infrastructure`: EF Core artifacts live in `{Solution}.Persistence.EntityFrameworkCore`; broker clients, external service clients, and auth live in `{Solution}.Infrastructure`. The database is **SQL Server via Entity Framework Core** by default (wired through Aspire, with migrations); in-memory database providers are forbidden unless the work item explicitly requests otherwise. Repository interfaces are declared in Domain; their implementations in Persistence.
- **Inside every project, folders are feature-first:** `Features/<FeatureName>/...` with `Features/Shared/` for cross-feature pieces — Domain (`Aggregates/`, `Events/`, `Repositories/` interfaces), Application (`Commands/<UseCase>/` and `Queries/<UseCase>/`, one folder per use case holding Command/Query, Handler, Validator, Response), Persistence (`Configurations/`, `Repositories/` implementations). Test projects mirror the same tree. See `dotnet-ddd-cqrs-conventions` for the full layout.
- **The test tree mirrors src/ exactly** — same group folders (`Containers/`, `Core/`, `Infrastructure/`), one `{Project}.Tests` project per source project, plus a single `{Solution}.E2E.Tests`. Don't fold layers together into one test project.
- **The composition root lives in the container projects** and stays thin (host composition + extension-method calls), per the C# conventions. It registers the mediator (MediatR by default, assembly-scanned from Application) and its pipeline behaviors once; endpoints and hosts resolve `ISender` only and never reference handlers, repositories, or domain types directly.
- **The mediator pattern is mandatory** for all use-case dispatch — see `dotnet-ddd-cqrs-conventions`. The Domain project never references the mediator.
- **Framework:** `net10.0` — .NET 10 LTS is **mandatory** per the FAVV technology standards (`favv-technology-standards`); never scaffold a new solution on .NET 8 or 9 (both end support 10 Nov 2026). Set it once in `Directory.Build.props`.
- **Containerisation is mandatory:** every deployable host ships a `Dockerfile` and must run as a Docker image (Azure Container Apps / Kubernetes). Cloud-ready by default.
- **Bricks foundation:** every layer references its `FASFC.Bricks.*` package (Domain → `FASFC.Bricks.Domain`; Application → `FASFC.Bricks.ApplicationCore`; Persistence → `FASFC.Bricks.Infrastructure.Persistence.EntityFrameworkCore` + `Infrastructure.Abstraction`; API hosts → `FASFC.Bricks.Tools.Api` + `Tools.DependencyInjection`) and builds on its base types per `bricks-overview` and the per-layer Bricks skills — never scaffold hand-rolled Result/command/aggregate/repository/controller bases.
- **Package sources:** commit a credential-free `nuget.config` at the root declaring nuget.org and the enterprise GitHub Packages source `https://nuget.favv-afsca.ghe.com/favv-afsca-ghe/index.json` (the data-residency host, **not** `nuget.pkg.github.com`), with package source mapping so `FASFC.*` and `Bricks.*` resolve only from it, and `packageSourceCredentials` reading `%PACKAGES_READ_USER%`/`%PACKAGES_READ_TOKEN%` from the environment — never a committed token.

- **Bootstrap a conforming repository**, not just the projects: `Directory.Build.props` and `Directory.Packages.props` at the solution root, created before or together with the first `.csproj` (see the project-files instructions for the required minimum content — `TargetFramework` `net10.0` by default, nullable, analyzers, doc enforcement, central package versions), the root files, the house `docs/` structure (defer to `docs-as-code`), and the first ADR recording the stack/architecture choice (defer to `docs-adr`).
- **Every project must resolve an effective target framework.** Individual `.csproj` files stay minimal (SDK attribute, references, no `Version` attributes on packages) and inherit the TFM from `Directory.Build.props`; a project that would build without an effective `TargetFramework` is a scaffolding defect — verify the effective TFM of every project before finishing.

## Workflow

1. **Determine the containers needed** — API (which hosts?), Jobs, UI. Aspire is always included.
2. **Create the src/ layers** — Core (Application, Domain, IntegrationEvents), Infrastructure (Infrastructure, Persistence.EntityFrameworkCore), Containers (Aspire + the chosen hosts).
3. **Wire references inward only** — verify no project references a layer further out than itself; wire runnable hosts to ServiceDefaults and register them in AppHost.
4. **Mirror the test/ tree** — one test project per source project in the same group folders, plus E2E.
5. **Bootstrap the repo** — build props, root files, house `docs/` structure, first ADR.
6. **Hand off** feature work to `dotnet-ddd-cqrs-conventions`, unit tests to `dotnet-unit-tests`, E2E to `dotnet-e2e-tests`.

## Output format

1. **Containers chosen** — which hosts and why (Aspire always).
2. **Project tree** — the layout with each project's role.
3. **Project references** — the inward-only reference graph, including AppHost/ServiceDefaults wiring.
4. **Bootstrap files** — build props, root files, `docs/` skeleton, first ADR.
5. **Next steps** — first feature via the CQRS skill; record the stack ADR.

## Example

> **Containers:** REST API → `src/Containers/API/{Solution}.ApiService`; no public API, jobs, or UI needed yet. Aspire included: `AppHost` + `ServiceDefaults`.
> **References (inward only):**
> - `{Solution}.Application` → `{Solution}.Domain`
> - `{Solution}.Infrastructure` → Application, Domain
> - `{Solution}.Persistence.EntityFrameworkCore` → Application, Domain
> - `{Solution}.ApiService` → Application, Infrastructure, Persistence, ServiceDefaults (composition root)
> - `{Solution}.AppHost` → orchestrates ApiService
> - each `test/**/{Project}.Tests` → its source project; `{Solution}.E2E.Tests` → the AppHost/container surface
> **Bootstrap:** `Directory.Build.props` (TFM, nullable, `GenerateDocumentationFile`, `CS1591` as error), `Directory.Packages.props`, README/CHANGELOG/CONTRIBUTING/LICENSE, house `docs/` structure with the first ADR.

## Completion criteria

- The tree matches the canonical structure exactly, including folder casing (`src/`, `test/`) and group folders.
- Aspire AppHost and ServiceDefaults exist and are wired to every runnable host.
- Core contains Application, Domain, and IntegrationEvents; Persistence is separate from Infrastructure.
- Dependency references point inward only.
- `test/` mirrors `src/` with one test project per source project, plus a dedicated E2E project.
- The repo is bootstrapped (build props, root files, house `docs/`, first ADR), not just the code projects.
- Every project resolves an effective target framework (`net10.0` unless the repository targets another version), verified — no `.csproj` without one, no package `Version` attributes in project files.
- An existing solution's layout was mirrored if one exists, rather than a new pattern introduced.
- Every project is organized `Features/<FeatureName>/...`; persistence defaults to SQL Server + EF Core with no in-memory provider; repository interfaces sit in Domain and implementations in Persistence.

## Example prompts

- "Scaffold a new solution called InventoryRegistry in our standard structure."
- "Create a new REST API solution skeleton with the Containers/Core/Infrastructure layout and mirrored tests."
- "Set up a new service with an API, an import job, and a Blazor UI, following our project structure."
