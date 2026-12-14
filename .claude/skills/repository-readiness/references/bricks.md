# repository-readiness: bricks guidance

Applies only after the user selects bricks. Project-specific examples remain project-specific. This file does not select identity, UI, broker or deployment services for other projects.

Run this check **first, before planning or editing anything**. Its job is to prevent the agent from doing half a task on a misconfigured repository and shipping a broken or fallback result. The principle: **fail fast with an actionable fix, never degrade silently.**

## The readiness gate

1. **Detect** which preconditions below are satisfied, using the checks given.
2. **Classify** each unmet precondition as *agent-fixable* or *human-only*.
3. **Decide relevance to this task** — does the current work item actually depend on it? (A Markdown-only task does not need NuGet restore.)
4. **Act:**
   - Every unmet precondition the **current task depends on** and that is **human-only** → **do not attempt the parts that will fail.** Deliver only what is safe and independent, make the readiness report the headline of the PR, and emit the exact setup user story (below). Never produce a fallback, a substitute, or a vendored workaround to get around a missing precondition.
   - Unmet, task-relevant, but **agent-fixable** → fix it in this PR (create the file, follow the relevant skill), and note it.
   - Unmet but **not relevant** to this task → note under Risks and continue.
5. **If the repository is ready** for what the task needs → do the task normally; a one-line "readiness: OK" note in the PR is enough.

If a `readiness: strict` marker is set in `.github/copilot-instructions.md`, treat **any** unmet precondition as blocking regardless of task relevance: stop, report, and emit the story instead of doing the task.

## Precondition catalog

For each: how to detect it, who can fix it, and what it gates.

| Precondition | Detect | Fixer | Gates |
| --- | --- | --- | --- |
| **Skills kit installed** | `.github/skills/` exists with `SKILL.md` files | Human (sync) | Convention fidelity on everything |
| **Repository instructions** | `.github/copilot-instructions.md` exists | Human (sync) or agent | House rules |
| **Build props** | `Directory.Build.props` + `Directory.Packages.props` at root | Agent | Any .NET build (TFM, CPM, analyzers) |
| **NuGet config** | `nuget.config` declares `nuget.favv-afsca.ghe.com` with `%PACKAGES_READ_*%` credentials — **and does not point at `pkgs.dev.azure.com` or `nuget.pkg.github.com`** | Agent | Bricks restore |
| **Package read access** | the `PACKAGES_READ_TOKEN` org Agents secret exists | Human | Restore — `401`/`404` if missing |
| **Registry allowlisted** | `nuget.favv-afsca.ghe.com` on the Copilot agent firewall allowlist | Human | Restore — DNS failure if missing |
| **Bricks source access (MCP)** | `COPILOT_MCP_GITHUB_PERSONAL_ACCESS_TOKEN` Agents secret; agent can read `bricks.*` | Human | Reading Bricks source for signatures |
| **STS / LocalSts** | `Bricks.Identity.LocalSts` referenced and orchestrated in the AppHost | Agent (add the project reference) | Authentication work only |

The agent **cannot** detect package access or MCP access directly (they are settings, not files) — infer them from behaviour: a `401` from the registry ⇒ the credential is missing; a `NU1101 no packages exist` with credentials present ⇒ the wrong registry host (must be `nuget.favv-afsca.ghe.com`, not `nuget.pkg.github.com`); a DNS/timeout ⇒ that host is not allowlisted; a 404 reading `bricks.*` source ⇒ the MCP token. When unable to verify, list them as "unverified prerequisites" in the story rather than asserting they are wrong.

## What the agent fixes itself vs. escalates

- **Self-repair in the PR** (then note it): `Directory.Build.props`/`Directory.Packages.props`, `nuget.config`, `.gitignore` entries, a minimal `.github/copilot-instructions.md` if wholly absent. Follow `dotnet-solution-scaffolding`, `bricks-environment-bootstrap`, and the project-files instructions.
- **Human-only — emit a story, do not attempt to work around**: granting the repository read access to the `FASFC.Bricks.*` packages (Manage Actions access), the `COPILOT_MCP_GITHUB_PERSONAL_ACCESS_TOKEN` secret and its org approval, and running/merging the sync (`--include-agent-env`).


## The setup user story the agent must emit

When a human-only precondition blocks the task, the readiness report ends with a ready-to-paste user story, in the analyst voice used across the estate, listing only the items actually missing. Template:

```markdown
## USER STORY — Make <repo> ready for the Copilot agent

**Expected outcome**
The repository is configured so the Copilot coding agent can build, restore, and run tasks that depend on the FASFC Bricks libraries and (where relevant) authentication, without falling back or failing.

**Why**
Work item <ID> could not be completed: <one line naming the blocked precondition(s)>. The agent delivered <what it did / nothing> and stopped rather than shipping a workaround.

**Setup checklist** (each item is done by a human with the stated rights)
- [ ] Have an authorized administrator configure the approved package-read credential and user identity with
  least-privilege repository/package access and SSO authorization where required. Do not create or widen an
  organization-wide secret as an incidental setup fix. Investigate package/version, registry, credential identity,
  and grants when a lookup returns 404; that response alone proves neither absence nor lack of permission.
- [ ] Add the Agents secret `COPILOT_MCP_GITHUB_PERSONAL_ACCESS_TOKEN` (fine-grained PAT, **Contents: Read** on bricks.cleanarchitecture, bricks.identity, bricks.persistence).
- [ ] Sync the asset kit into this repo: `./scripts/sync-copilot-assets.sh <org>/<repo> --include-agent-env --include-repo-instructions`, and **merge the PR to the default branch**.
- [ ] Confirm `nuget.config` is on the default branch.
- [ ] (Auth work only) Confirm the solution references `Bricks.Identity.LocalSts` and the AppHost orchestrates it.

**Acceptance criteria**
- A Copilot task that references a `FASFC.Bricks.*` package restores from GitHub Packages and builds green, with no fallback and no vendored packages.
- The agent session log's setup-steps "Report what is cached" shows the `FASFC.Bricks.*` packages in the NuGet cache.
- (If auth is in scope) LocalSts is orchestrated by the AppHost and the STS wiring uses Bricks.Identity.

**Out of scope**
- Any application feature — this story only makes the repository buildable by the agent.
```

Include only the checklist lines that correspond to the preconditions actually missing. Reference the how-tos (`docs/how-to/enable-bricks-access-for-copilot.md`, `give-agent-access-to-bricks-repos.md`, `onboard-a-repository.md`) so the human has the detailed steps.

## Completion criteria

- Readiness was checked before any planning or edits.
- Each unmet precondition was classified (agent-fixable vs human-only) and judged against what the task needs.
- Agent-fixable, task-relevant gaps were repaired in the PR; human-only blockers stopped the dependent work rather than triggering a fallback.
- When blocked, the PR headline is the readiness report and it ends with the tailored, paste-ready setup user story listing only the missing items.
- A ready repository gets a one-line "readiness: OK" and normal delivery.
