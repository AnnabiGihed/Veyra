# docs-quality-gates (digest)

FAVV-AFSCA documentation review, linting and publishing rules. Use when reviewing a pull request that touches documentation, when creating or editing a documentation CI/CD pipeline (Azure Pipelines or GitHub Actions), markdownlint, Vale, lychee or Spectral configuration, when setting up preview deployments, or when publishing a documentation site with MkDocs Material and mike.



## 1. Review
- 🔴 **R1.** Documentation changes get PR review like code, with at least one approval.
- 🟡 **R2.** PRs introducing a new public feature also need a documentation reviewer (technical writer, team lead or designated doc owner).
- 🟡 **R3.** When reviewing documentation, check each item and report failures with a rule citation:
  - [ ] Technically accurate against the code in the same PR.
  - [ ] No "TODO" or "TBD".
  - [ ] No jargon that is not defined in the glossary or at first use.
  - [ ] Terminology consistent with the rest of the repository.
  - [ ] At least one example for every non-trivial concept.
  - [ ] No broken links.
- 🟡 **R4.** A separate, faster `docs-only` pipeline may run when only `*.md` or `docs/**` change.

## 2. Markdown linting
- 🔴 **R5.** Every Markdown file passes `markdownlint-cli2` with the shared organizational configuration.
- 🔴 **R6.** It runs in CI and fails the build.
- 🟡 **R7.** The configuration enforces ATX headings, a single top-level heading, fenced code blocks with language, `-` and `1.` list markers, headings no deeper than `####`, and 120-character lines (or semantic line break…
- 🟢 **R8.** A rule may be disabled for one file with an inline directive, always preceded by a comment explaining why:

## 3. Prose linting
- 🟡 **R9.** Prose is linted with Vale using the organizational styles.
- 🟡 **R10.** The styles enforce organizational terminology ("API key", "GitHub", "OpenAPI", "REST API"), discourage "simply", "just", "obviously", require inclusive language, and warn on passive voice in guides and tutori…
- 🟢 **R11.** The configuration may extend the Microsoft or Google Vale styles.
- 🔴 **R11a.** Vale errors fail the pull request; annotations alone are not a gate. `vale-action` reports through
- 🔴 **R11b.** Vocabulary entries (`.vale/styles/config/vocabularies/<Name>/accept.txt`) are case-sensitive regular

## 4. Link checking
- 🔴 **R12.** Internal links are checked on every PR with `lychee` (or `markdown-link-check`); a broken internal link fails the build.
- 🟢 **R13.** External links are checked on a schedule (daily or weekly), never per PR.
- 🟡 **R14.** The scheduled check opens an issue listing broken links.

## 5. Required files and contracts
- 🔴 **R15.** CI fails if `README.md`, `CHANGELOG.md` or `LICENSE` is missing from the root.
- 🔴 **R16.** CI validates `openapi.yaml` / `openapi.json` when present (`redocly lint` or `swagger-cli validate`).
- 🟡 **R17.** CI checks `CONTRIBUTING.md` exists when the repository accepts outside contributions.

## 6. Snippet validation
- 🟡 **R18.** Snippets are validated in CI by compile-checking extracted snippets, by doctests, or by extracting them from tested files at build time.
- 🔴 **R19.** A snippet copied by hand into documentation consumed by external users and left to drift is FORBIDDEN.

## 7. Preview deployments
- 🟡 **R20.** Every PR publishes a rendered preview.
- 🟡 **R21.** The preview URL is posted as a PR comment automatically.
- 🟢 **R22.** Previews may be torn down 24 hours after the PR closes.

## 8. Publication
- 🔴 **R23.** Docs are published automatically on every merge to the default branch.
- 🔴 **R23a.** When the repository host has a wiki (GitHub Wiki, Azure DevOps project wiki), it is a **generated mirror of `/docs`**, published by the same pipeline on every merge.
  - `/docs` stays the only source.
  - Every generated page states that it is generated and links to the source file to edit.
  - Links between documents are rewritten to wiki pages, links outside `/docs` to the repository, and referenced images are copied.
  - The wiki's navigation (GitHub `_Sidebar.md`, Azure DevOps `.order`) is generated from the site navigation, which lists every document.
  - Every PR builds the wiki in the docs check and fails on a broken link, two documents with the same page name, or a document missing from the navigation.
  - Publication uses the pipeline's built-in credential (`GITHUB_TOKEN` with `contents: write`, or the Azure DevOps build service), never a personal token, and skips the push when nothing changed.
  - An enabled wiki that stays empty is a defect: publish into it, or disable it.
- 🔴 **R24.** The pipeline is defined in the repository: `.azuredevops/pipelines/docs.yml` for Azure DevOps, `.github/workflows/docs.yml` for GitHub.
- 🟡 **R25.** Preview, staging and production use the same pipeline definition.
- 🟡 **R26.** Published docs are versioned with a version switcher; with MkDocs use `mike`.
- 🟡 **R27.** Docs are served from a stable organizational URL (`https://docs.<org domain>/<project>/`), never a personal or temporary domain.
- 🟡 **R28.** Non-trivial docs use a static site generator.
- 🟡 **R29.** The site has search.
- 🟢 **R30.** Basic traffic analytics (Application Insights, Plausible, GoatCounter).
- 🟢 **R31.** A "Was this page helpful?" widget whose negative votes feed an issue queue.




## 10. Anti-patterns to reject
- "Ask Alice to run `./deploy-docs.sh`" or any manual publication step.
- A PR changing `docs/**` where CI runs only code tests.
- Documentation hosted on a personal subdomain.
- A lint or check step that reports problems without failing: reviewdog or SARIF annotations with
- A hand-written or hand-edited wiki page, a wiki that differs from `/docs`, or an enabled wiki left empty (R23a).


Full skill with explanations and examples: `docs-quality-gates/SKILL.md` in the installed skill folder.
