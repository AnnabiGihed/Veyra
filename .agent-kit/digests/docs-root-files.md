# docs-root-files (digest)

FAVV-AFSCA rules and templates for repository root files README.md, CHANGELOG.md, CONTRIBUTING.md, CODE_OF_CONDUCT.md, LICENSE and optional SECURITY.md, SUPPORT.md, MAINTAINERS.md. Use when creating a repository, writing or reviewing any of these files, adding a changelog entry, or preparing a release.



## 1. README.md
- 🔴 **R1.** `README.md` exists at the repository root.
- 🔴 **R2.** Within the first screen it answers, in this order:
  1. **What** the project is, in one sentence.
  2. **Status**: exactly one of `Production`, `Beta`, `Experimental`, `Deprecated`.
  3. **Who** owns it: team name and contact channel.
  4. **How to run it locally**: copy-pasteable commands.
  5. **Where the full documentation is**: a link.
- 🟡 **R3.** Build, coverage and version badges when available.
- 🟡 **R4.** At most ~150 lines.
- 🔴 **R5.** "See the wiki" MUST NOT be the only pointer to documentation.
- 🟡 **R6.** Links to `CONTRIBUTING.md`, `CHANGELOG.md`, the published docs site, the issue tracker and the deployment pipeline.
- 🟢 **R7.** A "Screenshots" or "Demo" section for user-facing products.
- Tooling deviations from shared configs are listed under `## Tooling deviations` (`Documentation Standards / R22`).


## 2. CHANGELOG.md
- 🔴 **R8.** Required for every repository producing a released artifact (library, service, CLI, container image).
- 🔴 **R9.** [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format with sections `Added`, `Changed`, `Deprecated`, `Removed`, `Fixed`, `Security`.
- 🔴 **R10.** [Semantic Versioning 2.0.0](https://semver.org/): `MAJOR.MINOR.PATCH`.
- 🔴 **R11.** Each release has its own heading with an ISO 8601 date: `## [2.4.0] - 2025-11-14`.
- 🔴 **R12.** Breaking changes go under `### Breaking changes` and force a MAJOR bump.
- 🟡 **R13.** Written for humans.
- 🟡 **R14.** Each entry references its PR or issue number: ``.
- 🟡 **R15.** Keep an `## [Unreleased]` section at the top.

### Adding an entry
1. Add it under `## [Unreleased]`, never under an already released version.
2. Pick the section by the effect on the consumer:
| Effect | Section |
| --- | --- |
| New capability | `### Added` |
| Existing behavior changes compatibly | `### Changed` |
| Still works, scheduled for removal | `### Deprecated` |
| Capability removed | `### Removed` (also `### Breaking changes`) |
| Bug fix | `### Fixed` |
| Vulnerability or dependency CVE fix | `### Security` |
| Consumer must change their code or config | `### Breaking changes`, with a migration link |
3. Write one sentence in the past or present tense describing the effect for the consumer, name the endpoint, type or setting in backticks, and end with the reference: `- \`POST /payments\` now requires the \`Idempotency-K…
4. Do not create empty sections.



## 3. CONTRIBUTING.md
- 🔴 **R16.** Required in every repository accepting external or cross-team contributions.
- 🔴 **R17.** Documents all of:
  - branching strategy;
  - commit message convention (Conventional Commits by default);
  - PR process: required reviewers, required checks, merge strategy;
  - local development setup: prerequisites, build, test;
  - how to report a security vulnerability, or a link to `SECURITY.md`.
- 🟡 **R18.** Links to `CODE_OF_CONDUCT.md`.
- 🟡 **R19.** Describes the release process at a high level.


## 4. CODE_OF_CONDUCT.md
- 🟡 **R20.** Present in every repository open to contribution.
- 🟡 **R21.** Names a real, monitored contact channel for violations.

## 5. LICENSE
- 🔴 **R22.** Present in every repository, including internal ones.
- 🔴 **R23.** Contains the canonical license text itself, never only a link or a paraphrase.

## 6. Optional companion files
- 🟢 **R24.** `SECURITY.md`: vulnerability disclosure policy.
- 🟢 **R25.** `SUPPORT.md`: where to get help (not the issue tracker).
- 🟢 **R26.** `AUTHORS.md` or `MAINTAINERS.md`: finer-grained ownership.
- 🟡 **R27.** `THIRD-PARTY-NOTICES.md` when the product redistributes or serves third-party data or code under a

## 7. Review checklist
- [ ] README answers what, status, owner, run locally and docs link on the first screen, and is under ~150 lines.
- [ ] No "see the wiki" as the only documentation pointer.
- [ ] CHANGELOG follows Keep a Changelog, semver, ISO dates, human-written entries with PR numbers, `[Unreleased]` on top.
- [ ] Breaking changes are listed and the version is a MAJOR bump.
- [ ] CONTRIBUTING covers branching, commits, PR process, local setup and security reporting.
- [ ] LICENSE contains actual text.

## 8. Pivot.Framework repository specifics
- **LICENSE:** the framework is licensed **AGPL-3.0-only** (`PackageLicenseExpression` in `Directory.Build.props`, full text in `LICENSE`).
- **README:** must state the package list, the GitHub Packages feed (`https://nuget.pkg.github.com/AnnabiGihed/index.json`) and the publishing flow (tag `vX.Y.Z` → `publish.yml`).
- **CHANGELOG:** one changelog for all packages (they share one version); entries name the package in backticks (`Pivot.Framework.Containers.API`: …).
- The repository currently has no `CHANGELOG.md` or `CONTRIBUTING.md` — create them before the next tagged release (R8, R16).

Full skill with explanations and examples: `docs-root-files/SKILL.md` in the installed skill folder.
