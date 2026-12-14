# architecture-proposal: bricks guidance

Applies only after the user selects bricks. Project-specific examples remain project-specific. This file does not select identity, UI, broker or deployment services for other projects.

An architecture proposal answers one question — **what is the technical design** — on top of analysis someone else has already produced.

## Who owns what at FAVV (respect this boundary)

The **functional analyst** owns, and delivers to you as input:

- the business analysis and the **domain model**,
- the **primary business flows**,
- the **behaviours to specify** (the BDD scenarios / acceptance criteria),
- the **user stories and their delivery sequence**.

**Do not produce these.** Consuming, restating or re-deriving them duplicates the analyst's work and produces a document the organization did not ask for. If the analysis is missing or ambiguous, say what you need and from whom — do not fill the gap by inventing a domain model.

What **you** own is the technical design: architecture decisions and their trade-offs, the component and deployment model, data and integration design, cross-cutting concerns, the infrastructure footprint, platform dependencies, and the ADRs recording all of it.

Where the domain model matters to a technical decision (aggregate boundaries driving transactional scope, for example), **reference the analyst's model** and explain the technical consequence — do not restate it as your own section. Use this skill with `docs-adr` (decision records), `docs-diagrams-as-code` (diagram syntax), and `docs-as-code` (where documents live).

## Document structure (mandatory sections, in this order)

1. **Scope and inputs** — the business capability being served, and an explicit reference to the functional analysis it is based on (document, work item, author, version). List the assumptions you had to make because the analysis was silent, and what changes if each turns out wrong. **Do not restate the domain model, the business flows, the BDD scenarios or the story backlog** — cite them.
2. **Quality attributes** — the technical requirements the design must meet: volume, latency, availability, RTO/RPO, data classification and sensitivity, auditability, regulatory and retention constraints. These are the criteria every decision is argued against, so state them as numbers wherever the analysis gives numbers.
3. **Architecture decisions** — each significant decision as options → trade-offs → recommendation → consequences (positive **and** the negative ones accepted). This section opens with the **architecture pattern choice** (Event Sourcing+CQRS / Outbox CQRS / CRUD — see `favv-technology-standards`), since everything else follows from it.
4. **Component and deployment model** — the containers that actually get deployed, the Azure services from the catalogue, and how they are wired. See the deployment-model rules below.
5. **Data and integration design** — persistence choices, ownership, the domain-type catalog (below), external systems, contracts, failure modes.
6. **Cross-cutting concerns** — identity and authorization, observability, resilience, configuration and secrets, and the test strategy at the level of *what is verified where* (the scenarios themselves come from the analyst).
7. **Infrastructure footprint and platform dependencies** — modules, files, pipelines, and the CCoE requests the design implies, with lead times.
8. **Decision index** — the ADRs produced, with one-line rationales.

## Rules that make a proposal usable

- **Argue every decision — this is the core of the proposal, not a formality.** For each significant decision, the document AND its ADR must contain all of: the **options considered** (at least two real alternatives, named); for each option the **pros and cons**; the **decision**; **why the chosen option beats each rejected one specifically** (not just why the winner is good — why the losers lose); and the **negative consequences** you accept by choosing it. A decision that lists only the winner, or gives the winner's upsides with no comparison, is incomplete and must be sent back. Use this shape for every decision:

  > **Decision:** <what we adopt>
  > **Options considered:** A <name>, B <name>, C <name>
  > **Trade-offs:** A — pros / cons; B — pros / cons; C — pros / cons
  > **Why A over B and C:** <the specific reason each rejected option was worse for THIS system — cost, complexity, fit to the domain, team skills, the quality attributes from section 1>
  > **Consequences:** positive … ; **negative (accepted):** …

  "Follows the house standard" is **not** a justification on its own — the mandatory frame (Clean Architecture, Bricks, SQL Server, STS) is a given, not a decision. Justify only the decisions that were genuinely yours to make, and justify them by comparison.
- **Right-size.** Recommend the simplest design that satisfies the analysis and the standards, and state explicitly what you deliberately left out (event sourcing, sagas, extra contexts, caching) and under what future condition it would become justified.
- **Every business rule needs a home.** If a rule from the analysis maps to no aggregate or policy, the model is incomplete — fix it before writing the architecture section.
- **Design inside the mandatory frame** — .NET 10 LTS, Clean Architecture base, containerisation, house structure, feature-first folders, `FASFC.Bricks.*` foundations, mediator dispatch, SQL Server + EF Core Code First, ExternSTS authentication, NServiceBus for async, the Bricks packages over third-party integrations, Azure Pipelines + Terraform, SonarQube, App Insights (see `favv-technology-standards`) — and do not re-argue it. What you *do* argue: the architecture pattern choice (1/2/4), and every design decision within the frame. A genuine need to deviate is proposed explicitly as a deviation with justification, flagged as requiring human approval.
- **Separate advice from delivery.** A proposal contains documentation, diagrams, and at most illustrative snippets inside documents. No application code, no scaffold, no test projects.
- **Assumptions are first-class.** Every gap in the analysis becomes a written assumption plus a note of what changes if it turns out wrong.

## Decisions become Proposed ADRs

Each significant decision from section 3 becomes an ADR in `docs/adr/` per `docs-adr`: `NNNN-kebab-case-title.md`, never-reused numbering, status **`Proposed`** (only a human accepts), Context / Decision / Consequences plus Alternatives considered, Decision in the active voice. Typical set: stack and solution structure, persistence, eventing and outbox, authentication, API versioning, testing strategy, deployment. Index them all in `docs/architecture-decisions.md`.

Never mark an ADR `Accepted` yourself, never edit an Accepted ADR (supersede it, linking both ways), and never use an ADR to waive a mandatory organization standard.

## The deployment model — what is in it, and what is not

The component and deployment model describes **what runs in Azure in a real environment**. Two mistakes are common and both have been seen in review:

**Do not include development-time orchestration.** The Aspire **AppHost** (`{Solution}.AppHost`) orchestrates projects on a developer machine; it is **not deployed** and must not appear as a container in a C4 container or deployment diagram. The same applies to **LocalSts** and to any SQL Server, Redis or storage emulator that Aspire starts locally — the deployed equivalents are the Azure services. A diagram showing "SQL Server container" instead of **Azure SQL Database** is describing the developer's laptop, not production.

If a local-development topology is worth documenting, put it in a **separate, clearly labelled** development diagram — never mixed into the deployment view.

**Do not include shared platform components.** The **Application Gateway and WAF in the Ingress Hub are central, shared infrastructure** serving every landing zone. Show them, if at all, only as an external boundary the traffic passes through — they are **not the application's components**, they are not provisioned by the application's Terraform, and they **do not belong in the application's cost model**. The same holds for the Main Hub firewall, shared Service Bus, shared ACR, shared Redis, ACS, Postfix and Log Analytics: consumed, never owned.

**Everything the application deploys stays in Germany West Central.**

### The component set

The services an application deploys are drawn from the catalogue with shared modules behind them (`azure-shared-modules`):

`storage-account` · `key-vault` · `container-app` · `container-app-environment` · `container-app-job` · `signal-r` · `sql-database` (+ `sql-server`) · `redis-cache` · `user-assigned-identity` · `application-insights` — plus the supporting `resource-group`, `subnet`, `network-security-group`, `private-endpoint`, `role-assignment` and `diagnostic-settings`.

Proposing something outside this set is a **service-onboarding request** (`azure-platform-requests`), not a design choice you can make unilaterally — say so explicitly rather than assuming availability.

### Front-end

**Blazor Server** is the default and what this estate uses. **Blazor WebAssembly is not supported by `Bricks.Identity.Client.Oidc`**, so a WASM front-end cannot use the standard STS integration — never propose it without naming that consequence and an approved alternative. `ASP.NET MVC Core` is the choice for low-interaction flows.

## Diagrams

Minimum set, as Mermaid sources under `docs/Architecture/diagrams/` and embedded in the document:

- **Context** — the system, its users, and neighbouring systems.
- **Container** — only what is **deployed**: API hosts, jobs, UI, the Azure data services (Azure SQL Database, not a SQL container), and message paths. No Aspire AppHost, no LocalSts, no local emulators, no shared platform components as owned boxes.
- **Sequence** — the primary write path end to end (request → validation → aggregate → unit of work → outbox → handler).
- Optional: `erDiagram` for the data model, a state diagram for a lifecycle with real states.

**An `erDiagram` is a storage view and must not silently replace the domain model.** Annotate every column with the domain type it maps to, so a reader sees the model behind the columns:

```text
COMMUNICATION {
    guid Id PK "CommunicationId"
    long RegistrationNumber "RegistrationNumber (VO)"
    string Nature "CommunicationNature (enum)"
    string Subject "TranslationSet<Translation> (XML)"
    string EnterpriseNumber "EnterpriseNumber (VO, 10 digits)"
    string Comments "free text — primitive by design"
}
```

A data diagram whose columns are undifferentiated `guid`/`string`/`int` with no domain-type annotations is incomplete, and reviewers should reject it.

Azure DevOps Wiki ships an older Mermaid: use `flowchart` with the C4 shape conventions (person `([...])`, container `[...]`, database `[(...)]`, queue `[[...]]`, boundary `subgraph`) — **never** the `C4Context`/`C4Container` dialect. Commit every diagram source; a rendered image without its source is forbidden.

## Publishing the PDF (downloadable, never committed)

The proposal is delivered both as reviewable Markdown in the repository and as a PDF the reader can download without cloning anything.

- **Committed — ONE canonical file:** `docs/Architecture/proposal/architecture-proposal.md`, the single assembled document (sections 1–6 with diagrams embedded). **Do not also create `docs/Architecture/Architecture-<Solution>.md`** — that duplicate is a defect. There is exactly one proposal document; the ADRs under `docs/adr/` are its per-decision detail, and `docs/Home.md` links to the one proposal. If an `Architecture-<Solution>.md` already exists in the repo from earlier work, fold its content into the canonical proposal and delete it rather than maintaining two.
- **Not committed:** the PDF. It is produced **automatically** by `.github/workflows/architecture-proposal-pdf.yml`, which triggers on any change to the proposal Markdown or diagrams (pull_request and push to the default branch) — no one has to run it. It renders the Markdown with pandoc (mermaid diagrams, table of contents, numbered sections) and publishes it with `actions/upload-artifact` as `architecture-proposal`, retained 30 days. Because it runs on the PR, the downloadable PDF is available on the very first push of the proposal, before merge.
- **Guards:** `.gitignore` must contain `docs/Architecture/proposal/*.pdf`; the workflow fails if a `.pdf` appears in the working tree. Never generate a PDF into the tree and commit it — the Markdown is the source of truth, the PDF is a rendering.
- **Tell the reader where it is:** the pull request states Actions → the `architecture-proposal-pdf` run for this branch → artifact `architecture-proposal`, and the retention period.

If the workflow cannot run in the current environment, commit the workflow and the Markdown anyway and record under Risks and assumptions that the PDF must be generated by running it.

## Completion criteria

- All eight sections present, in order, with no empty section, and **no section restating the functional analyst's domain model, flows, BDD scenarios or story backlog** — those are cited as inputs.
- The domain type catalog is present: strongly typed ids per aggregate, value objects with their invariants, enumerations instead of free strings, translations instead of parallel language fields — and every remaining primitive justified.
- Any `erDiagram` annotates each column with its domain type.
- Every business rule mapped to an owner; every boundary justified; **every decision states its options, the trade-offs of each, why the chosen option beats each rejected one specifically, and the negative consequences accepted** — in both the document and the ADR.
- Exactly one proposal document (`architecture-proposal.md`); no duplicate `Architecture-<Solution>.md`.
- Assumptions listed with their impact if wrong.
- The deployment model contains only deployed components: no Aspire AppHost, no LocalSts, no local emulators, Azure SQL Database rather than a SQL container, and shared platform infrastructure (App Gateway/WAF, hub firewall, shared services) shown only as external boundaries and excluded from the cost model.
- Front-end is Blazor Server unless an approved exception is documented with its STS consequence.
- ADRs written with status `Proposed` and indexed; architecture document and Mermaid sources committed; `docs/Home.md` updated.
- Proposal Markdown committed, PDF workflow present, `.gitignore` guard in place, and no `.pdf` in the commit.
- No application code, tests, or scaffold in the change.
