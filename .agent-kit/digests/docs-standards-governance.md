# docs-standards-governance (digest)

FAVV-AFSCA Documentation Standards governance. Covers scope, the 🔴/🟡/🟢 compliance model, how to cite rules in reviews, exceptions and waiver ADRs, the new-repository compliance checklist, migrating existing projects, shared tool configurations, and how to amend the standards. Use when reviewing a pull request for documentation compliance, bootstrapping a repository, handling an exception to a documentation rule, or proposing a change to the standards wiki.



## 1. Scope
- 🔴 **R1.** The standards apply to every software project maintained by FAVV-AFSCA engineering, whatever the language, stack or deployment target.
- 🔴 **R2.** "Software project" covers application services, libraries, shared packages, infrastructure-as-code repositories and internal tooling.
- 🟡 **R3.** Proof-of-concept and throwaway spikes are exempt from Mandatory rules only when **all** of these hold: expected lifetime under 30 days, not deployed, not shared with other teams.

## 2. Compliance model
| Marker | Keyword | Meaning | What you do |
| --- | --- | --- | --- |
| 🔴 Mandatory | MUST / MUST NOT / FORBIDDEN | PRs that violate it are rejected in review or blocked in CI (**R5**) | Always apply. Never propose a violating change. |
| 🟡 Recommended | SHOULD | Deviation allowed when justified in a PR description, team decision or ADR (**R6**) | Apply by default. Deviate only when the user asks, and write the justification into the PR description. |
| 🟢 Optional | MAY | Endorsed good practice, context-dependent (**R7**) | Apply only when the user asks or the task clearly calls for it. |

## 3. Citing rules
- 🔴 **R8.** Every rule is identified by page name and rule number.
| Page name to use in citations | Skill |
| --- | --- |
| `Documentation Standards` | `docs-standards-governance` |
| `Documentation as Code` | `docs-as-code` |
| `README, CHANGELOG, CONTRIBUTING` | `docs-root-files` |
| `Diagrams as Code` | `docs-diagrams-as-code` |
| `API Documentation & OpenAPI` | `docs-api-contracts` |
| `Architecture Decision Records` | `docs-adr` |
| `Documentation Review, Linting, and Publishing` | `docs-quality-gates` |

## 4. Exceptions and waivers
- 🔴 **R4.** Any exception to a Mandatory rule MUST be documented in a project ADR.
- 🔴 **R23.** A Mandatory rule MAY be waived temporarily only via an ADR with status `Accepted` and an explicit `Waiver-expires` date.
- 🔴 **R24.** An expired waiver that has not been renewed by a new ADR MUST block the next release of the project.


## 5. New repositories
- 🔴 **R15.** New repositories MUST comply with every Mandatory rule from day one.
- 🟡 **R16.** Bootstrap from the organizational template `favv-afsca/template-<stack>`, which already contains conforming root files, the `/docs` skeleton, markdownlint and Vale configuration, and the CI pipeline.
- 🟡 **R17.** Create `docs/adr/0001-<title>.md` at initialization, at minimum recording the choice of stack.

### Compliance checklist
A new repository should pass every item before its first production release. Add this checklist to the bootstrap PR description:

## 6. Existing projects
- 🟡 **R18.** Projects in active development should reach full Mandatory compliance within **six months** of a rule being published or amended.
- 🟡 **R19.** Projects in maintenance mode (security patches only) are grandfathered against new Mandatory rules, but MUST still comply with the Mandatory rules in force when they were last actively developed.
- 🟡 **R20.** Track migration as a checklist issue in the project tracker.

## 7. Shared tool configurations
- 🟡 **R21.** Extend the shared configurations in `favv-afsca/engineering-configs` instead of writing new ones: markdownlint-cli2 config, Vale style and terminology packs, Spectral OpenAPI ruleset, lychee config, and the A…
- 🟡 **R22.** Keep deviations minimal and document each one in the project `README.md` under a `## Tooling deviations` heading, stating the setting changed and why.

## 8. Amending the standards
- 🔴 **R9.** The standards are Docs-as-Code: the wiki source is in Git, and every change goes through a pull request against `favv-afsca/dev-standards-wiki`.
- 🔴 **R10.** An amendment to a Mandatory rule needs approval from at least one architecture guild member **and** one representative of an affected product team.
- 🟡 **R11.** Amendments to Recommended or Optional rules need at least one architecture guild approval.
- 🟡 **R12.** Breaking changes (rule removal, new Mandatory rule, upgrade 🟡→🔴) are announced in the engineering-wide channel before merge, with a comment window of at least five working days.
- 🟡 **R13.** Every amendment gets a CHANGELOG entry in Keep a Changelog format, citing the rule ID and the PR number.
- 🟢 **R14.** The standards are reviewed quarterly or semi-annually for drift and accumulating exceptions.

### Procedure when asked to change a standard
1. Edit the page in the wiki repository following the `docs-standards-wiki-page` skill.
2. Add a CHANGELOG entry under `[Unreleased]`:
3. Write the rationale in the PR description.
4. List the required reviewers (R10/R11) and, for breaking changes, the announcement and five-day window (R12) as unchecked items in the PR description.


Full skill with explanations and examples: `docs-standards-governance/SKILL.md` in the installed skill folder.
