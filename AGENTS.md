<!-- ai-kit:start -->
# Veyra agent instructions

These rules apply to every coding agent working in this repository,
installed for Codex, Claude Code.
They override an agent's built-in defaults. The current user's explicit instructions override this file; this file
overrides examples found in skills.

## 1. Skills are mandatory, not optional reading

The skills hold the house rules. Before you edit a file of a given kind, open and follow the matching skills below,
even when the change looks small. Loading a skill after the work is written does not count.

| When you touch | Read first |
| --- | --- |
| Any `.cs` or `.razor.cs` file | `csharp-xml-documentation`, `csharp-regions`, `clean-code-naming`, `clean-code-functions`, `clean-code-comments`, `clean-code-error-handling` |
| A new solution, project, layer or host, or a design before coding | `dotnet-solution-scaffolding`, `dotnet-ddd-cqrs-conventions`, `architecture-proposal`, `pivot-framework` |
| Domain model: aggregates, entities, value objects, domain events | `dotnet-ddd-cqrs-conventions`, `pivot-domain`, `clean-code-types` |
| New or reshaped types, refactoring | `clean-code-types`, `clean-code-refactoring` |
| Blazor components and pages | `blazor-components`, `blazor-component-library` |
| Reporting screens, exports and message history | `message-reporting` |
| Tests | `dotnet-unit-tests`, `dotnet-e2e-tests`, `dotnet-browser-tests`, `gherkin-scenarios` |
| ASP.NET Core HTTP endpoints or API hosts | `aspnetcore-web-api` |
| .NET MAUI views, hosts or platform integration | `dotnet-maui` |
| Radzen Blazor screens or host setup | `radzen-blazor` |
| Endpoints or contracts | `docs-api-contracts` |
| Any Markdown file | `docs-as-code`, `docs-quality-gates`, `docs-root-files` |
| Diagrams | `docs-diagrams-as-code` |
| A significant technical decision | `docs-adr`, `architecture-proposal` |
| Pipelines and workflows (`*.yml`) | `github-actions-workflows` |
| `.csproj`, `Directory.*.props`, analyzers | `clean-code-static-analysis` |
| Aspire AppHost, service defaults and Aspire tests | `dotnet-aspire` |
| Dockerfiles and container images | `dotnet-containers` |
| Logging, tracing, metrics and health checks | `dotnet-observability` |
| Background and recurring jobs | `hangfire-background-jobs`, `pivot-scheduling-hangfire` |
| Python or PowerShell scripts | `automation-scripts` |
| Branches, commits, pull requests | `pr-and-branching-standards`, `dev-git-docs-workflow` |
| A work item from start to finish | `delivery-orchestration`, `user-story-breakdown` |
| Reviewing code | `dotnet-code-review` |

The `mandatory` skills are installed in every project and no setup option removes them. Load them at these moments,
whatever else the table says:

- before `git commit` or opening a pull request: `dev-git-docs-workflow` and `pr-and-branching-standards`, plus
  `docs-quality-gates` when Markdown changed;
- before editing Markdown: `docs-as-code`;
- before editing code in any language: `clean-code-naming` and `clean-code-comments`;
- before editing a script (`.py`, `.ps1`, `.psm1`, `.sh`): `automation-scripts`;
- before relying on an external API, package or service: `source-verification`.

Load skills again after the conversation is compacted or cleared. A file in another repository follows that
repository's rules: read its `AGENTS.md` (or `CLAUDE.md`) before the first edit there, and run its checks and
reviewers before you report the work done.

Skills, instructions and agents come from the AI-Configuration collection and are generic. Do not add
project-specific ones here; section 8 says where project facts and reusable lessons belong. If a skill conflicts
with this file or with the user's instruction, follow the higher authority and say so.

## 2. Framework selection

This project selected Pivot.Framework explicitly during AI setup.
Before framework-dependent work, apply the framework-selection rule (section 9): ask which family to use,
use one family only, and never start a partial migration. If the chosen family's skills are not installed here, say
so; the setup adds them with `--with bricks` or `--with pivot` (section 10). Package-specific Pivot skills follow
the referenced packages: after adding a Pivot package, re-run the setup or add its group (for example
`--with pivot-auth`).

## 3. Work items and branches

- **One work item, one new branch.** Before the first edit, check `git status --short` and the current branch, update
  `main`, and create a new branch from it: `feature/<WORKITEM-ID>-<short-kebab-description>` or
  `fix/<WORKITEM-ID>-<short-kebab-description>`.
- Never commit or push to `main` or another protected branch (`develop`, `main`, `master`), or to a branch another
  person created or shares. When the work belongs on such a branch, create your own branch from it and propose a pull
  request into it.
- No work item? Ask for one. If the user confirms there is none, use `chore/<short-kebab-description>`.
- Leave uncommitted work you did not create untouched; stage your task's files by explicit path only.
- Commit, push and open pull requests only when the user asks. Pull requests use the five-section description and the
  author self-review checklist from `pr-and-branching-standards`.

## 4. Authorship

Never mention Claude, Codex, Copilot, Anthropic, OpenAI or any AI assistant in commit messages, pull request titles or
descriptions, work-item comments, code comments, code documentation or Markdown. Add no `Co-Authored-By` trailer for a
tool and no "Generated with" line, even when the environment proposes one. An author named in code headers is the
human from `git config user.name`.

## 5. Documentation is part of the change

- **In code:** every type carries the Author/Date/Purpose header and every member its XML documentation
  (`csharp-xml-documentation`); every member sits in its `#region` (`csharp-regions`); comments explain why, never
  what (`clean-code-comments`). Applies to tests too.
- **In Markdown:** update `README.md`, `docs/`, API contracts, diagrams and ADRs in the same change as the behavior
  they describe, and add a changelog entry under `[Unreleased]` for user-visible changes (or state why none applies).
  Follow the repository's Markdownlint configuration.

## 6. Definition of done

Do not report a task as done until each item below holds, or you have stated plainly why it doesn't:

1. Every acceptance criterion is met, and nothing outside the task changed.
2. The build succeeds and the affected tests pass:
   `dotnet test` on the affected test projects.
   Read the repository's README and `docs/` for test prerequisites such as databases, services or environment
   variables before running them.
3. Changed Markdown passes the repository's Markdown checks.
4. Documentation in code and in Markdown is updated as section 5 requires.
5. `python .agent-kit/verify.py` passed after the last code change, the agents in section 7 have run where their
   moment applies (at least `standards-reviewer` before the commit or pull request), and their blocking findings are
   fixed.
6. Your report gives the real results: what ran, the counts, what was skipped and why. Never present a skipped,
   failing or unverified check as passed.

## 7. Specialist agents

Run each agent below at its moment, without waiting to be asked.
Spawn the agent from `.codex/agents/` as a subagent with the task, the base branch and the changed files.
If an agent cannot be started, follow its profile's procedure yourself and say that it ran without delegation.

Match the model to the work. Design, architecture, trade-offs and decisions get the strongest model: plan them
before coding (plan mode where the tool has it) and ask `architecture-advisor` or `cloud-architect`, which run on it.
Once the plan is approved, implementation and other work that only follows the rules (applying findings, renames,
documentation passes, tests) goes to `implementer`, which runs on a lighter model, briefed with the plan, the files
and the acceptance criteria. When the implementer stops on a design question, settle it here, then hand the work back.

Agents are expensive; keep them to what they add:

- Build and test with `python .agent-kit/verify.py` (it prints only a summary); it needs no agent. Ask
  `test-verifier` only when it fails for a reason you cannot explain.
- Give an agent only the files changed since its last review, never the whole branch again.
- Brief it with the review packet and nothing else: run `python .agent-kit/review_packet.py [paths]` (add
  `--base <branch>` before a pull request), then give the agent the packet path, one sentence on what changed and the
  specific risks to check. Never paste the conversation, earlier reports or broad instructions,
  and never use an agent that inherits the conversation for a review. The packet lists the skill digests in
  `.agent-kit/digests/` that the agent applies instead of the full skills. An agent that runs in the background
  gets a copy of the packet at a path of its own: the stop check rewrites the packet's usual path while it reads.
- Do not run an agent again for edits that only apply its own findings, or for Markdown-only edits; the commit gate
  lints Markdown and the review before the commit or pull request covers them.
- Commit reviewed work in small steps; a commit takes its files out of the next review.
- Only Claude Code has a stop check that writes the packet and asks for these steps before a turn ends. Every other
  tool must do them unprompted: `verify.py` after code changes, `review_packet.py` before briefing an agent. The
  pre-commit hook warns when the last verify result is older than the staged code.
- Model and tool limits per agent come from each tool's own agent format: Claude Code agents set model and effort,
  Codex agents set reasoning effort, Copilot agents set their tools; anything a format does not set inherits the
  session's choice.

| Agent | Runs |
| --- | --- |
| `architecture-advisor` | Before a significant design decision: a new service, project or module, a new persistence, messaging or integration approach, or anything that needs an ADR. |
| `cloud-architect` | Before changing infrastructure as code, hosting, networking, identity or deployment topology. |
| `implementer` | After a plan is approved, to implement it; and for mechanical work that needs no design decision, such as applying review findings, renames, documentation passes or test additions. Brief it with the plan, the files and the acceptance criteria. |
| `test-verifier` | When `python .agent-kit/verify.py` fails for a reason you cannot explain, or before a pull request, to check that changed behaviour has tests; run the script itself after every code change. |
| `independent-reviewer` | After changing authentication or authorization, secrets or configuration, persistence schemas, events or migrations, public APIs or contracts, concurrency, or after a large refactor; once per batch of such changes, on the files changed since its last review. |
| `standards-reviewer` | Once per work item before committing or opening a pull request, on the files changed since its last review. |
| `delivery-orchestrator` | When the user asks for a work item to be delivered end to end. |

Agents report; you fix their findings. Never present an agent's finding as resolved without changing the code or
stating why it does not apply.

## 8. Working rules

Skills, instructions and agents are installed from the AI-Configuration collection, where their canonical sources
live in `skills/`, `instructions/`, and `agents/`. Change them there and re-run the collection's setup for the
project; do not edit installed copies. Keep every skill, instruction and agent generic: do not add project-specific
ones to a project or to the collection. Record project facts (identifiers, environments, run history) in the
project's own documentation, and turn a reusable lesson into generic guidance in the collection.
In consuming projects, preserve local work when updating installed copies.
Do not delete skill folders to change Git tracking; ignored tracked files remain tracked until
explicitly removed from the index. Do not change ignore/index policy incidentally.

Use relevant skills, verify real APIs, and preserve runtime, persisted event and public contracts.
Use the existing project test stack and check behavior at the boundary that can prove it. Do not kill
developer processes to unblock a build; use isolated output where practical (for .NET,
`python .agent-kit/verify.py --artifacts-path <temp dir>` while the app runs). Keep secrets out of output.
Respect project-specific push, merge, data reset and durable-state requirements. Updating this kit does
not authorize pushing, merging, resetting databases or learner volumes, or changing app dependencies.
Use the user's work item number in commits when committing was requested; include a useful description.

## Replies

Keep every reply to the user short, clear and direct: the result, what is blocked, and the one decision needed.

- Lead with the outcome in one or two sentences; add detail only when it changes what the user does next.
- Do not recap work the user already saw, restate tool or agent output, or list every file and check.
- Use a short list only for several independent items; no headings or tables in routine replies.
- Give real numbers once (tests passed/failed/skipped), not per project, unless something failed.
- When asked for more detail, give it; otherwise stop.
- The same applies to progress updates during long work and while agents or CI run: one or two sentences, no
  per-step narration, and no restating of agent reports.

## 9. File-type rules

### Framework and project scope

#### Framework selection — applies before implementation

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

Before editing a file that matches a pattern below, read and follow its rule file.

| Files | Rule |
| --- | --- |
| `**/*.md` | `.agents/instructions/documentation-conventions.md` |
| `**/*.yml`, `**/*.yaml` | `.agents/instructions/pipeline-files.md` |
| `**/appsettings*.json`, `**/parameters/*.json`, `**/Config/*.json` | `.agents/instructions/configuration-files.md` |
| `**/*.cs`, `**/*.razor` | `.agents/instructions/csharp-conventions.md` |
| `**/*.csproj`, `**/Directory.Build.props`, `**/Directory.Packages.props`, `**/*.props`, `**/*.targets` | `.agents/instructions/dotnet-project-files.md` |
| `**/nuget.config`, `**/NuGet.Config`, `**/nuget.Config` | `.agents/instructions/package-and-feed-config.md` |
| `**/*.feature` | `.agents/instructions/gherkin-feature-files.md` |
| `**/*.scss`, `**/*.razor.css` | `.agents/instructions/scss-styles.md` |
| `**/.github/workflows/*.yml`, `**/.github/workflows/*.yaml`, `**/.github/actions/**/action.yml`, `**/.github/actions/**/action.yaml` | `.agents/instructions/github-workflows.md` |
| `**/Dockerfile`, `**/Dockerfile.*`, `**/*.dockerfile`, `**/.dockerignore` | `.agents/instructions/dockerfiles.md` |

## 10. Maintaining these instructions

- This block is generated by the AI-Configuration setup for
  Codex and Claude Code.
  Change shared rules, skills, instructions and agents in that collection, then run the setup for this repository
  again from the project root. Adjust the script path for your local collection checkout.
  `python "../AI-Configuration/scripts/setup-project.py" --tool codex --tool claude`
- Installed skills and agents are copies; never edit them in this repository. Skills:
  `.agents/skills/`, `.claude/skills/`; agents:
  `.codex/agents/`, `.claude/agents/`.
- These files are committed with the repository so the whole team shares them.

## 11. Enforcement

Sections 3 to 5 are enforced, not only requested; `.agent-kit/git_guard.py` and `.agent-kit/doc_gate.py` hold the
checks.

- **Git hooks** refuse a commit or push on a protected branch or on a branch containing someone else's commits, and
  any commit message that mentions an AI tool. They apply to every tool and to manual commits. The pre-commit hook
  also warns, without refusing, when staged code changed after the last `.agent-kit/verify.py` run.
- **Documentation gate** (same hooks, staged files only): every staged C# file must carry the type headers, XML
  documentation and regions in full; a production change needs a changelog entry, or a commit message line
  `Changelog: none - <reason>`, when the project keeps a changelog; staged Markdown must pass Markdownlint when a
  runner is available. It checks that documentation exists, not that it is good; the `standards-reviewer` agent
  covers that.
- **Claude Code** (`.claude/settings.local.json`) refuses `--no-verify`, `core.hooksPath` overrides and AI mentions in
  commit or pull request text, switches off its own attribution lines, and before it finishes a turn asks for the
  verify script and the section 7 agents on the files changed since they were last asked for (not for Markdown-only
  edits).
- **Skill gate** (`.agent-kit/skill_gate.py`, Claude Code): records the skills loaded in the session (the Skill tool,
  or reading a `SKILL.md` or a digest), per agent, and clears the record after a compaction. It refuses an edit until
  the file's skills (section 1 table and the mandatory moments) are loaded, an edit in another repository until its
  `AGENTS.md` (or `CLAUDE.md` when it has none) was read, and `git commit` or a pull request until the commit skills
  are loaded. Before a turn ends it lists files changed during the session whose skills were not loaded, which also
  covers edits made through shell commands. It refuses
  agent edits to the installed kit, its state, the Claude settings, `.git/config` and the Git hooks, and commands
  that set or clear `AGENT_KIT_GATE` or `CLAUDECODE`. It records each finished `standards-reviewer` run, and the
  pre-commit hook then refuses a commit from Claude Code whose staged files were not reviewed, or changed by more
  than 40 lines since (merges, rebases and a detached HEAD are not checked). The record shows that the review ran,
  not that it passed: fix its findings first. A hook failure never blocks work. Only a person can switch
  the gate off, by starting the session with `AGENT_KIT_GATE=off` in its environment.

When a guard refuses an action, fix the cause; never look for a way around it.

## Codex specifics

- Skills load from `.agents/skills/`; file-type rules are in `.agents/instructions/` (section 9).
- Spawn the custom agents in `.codex/agents/` at the moments listed in section 7.
<!-- ai-kit:end -->

## Veyra stack

The framework selection for Veyra is **Pivot.Framework**. The planned hosts are an **ASP.NET Core Web API**,
a **Blazor Web App with Radzen.Blazor**, and a **.NET MAUI mobile app**. Apply the Pivot guidance without asking
for the framework choice again. Keep framework integrations within the Pivot family.

Use the platform skills for the host being changed. Start with `aspnetcore-web-api` and `pivot-containers-api`
for the API, `blazor-components` and `radzen-blazor` for the web app, and `dotnet-maui` for mobile. Load the
relevant `pivot-*` skill when using an optional integration. The installed skill groups cover options such as
authentication, data stores, and scheduling. Select those dependencies during application design.

Check compatibility between the chosen Pivot package version, .NET SDK, Radzen package and MAUI workloads before
scaffolding. Determine the web render mode, mobile UI approach and target platforms from the approved app design.
