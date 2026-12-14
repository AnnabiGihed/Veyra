---
paths:
  - "**/*.md"
---

# Documentation conventions

## Scope and precedence

Follow `framework-selection.instructions.md` before framework-dependent work. This file cannot choose Bricks or Pivot.Framework. Concrete provider guidance applies only to the explicitly selected family. Project/user constraints govern infrastructure and workflow; FAVV-only platform conventions do not apply to unrelated personal projects.

Always-on conventions for Markdown and documentation in this repository. These apply to every doc edit, not only when a documentation skill is invoked.

## Source & structure

- Documentation source is plain text in the repository, alongside the code it describes. Binary formats (`.docx`, `.pptx`, `.pdf`) are not valid documentation source — they may only be produced as build outputs.
- Extended documentation lives in a top-level `/docs` directory. Don't create `/doc`, `/documentation`, or `/wiki` source folders.
- Use `docs-as-code` for new documentation layout (Diataxis). Preserve and link existing established pages; do not create duplicate howto/how-to or references/reference trees, or migrate unrelated documentation incidentally.
- Keep each page single-purpose and don't mix purposes on one page: an architecture overview is not a how-to; a story is not a reference page.
- Keep editable diagram sources with the documentation using the existing diagram directory and format; do not impose a new `Architecture/diagrams/` tree.
- Behavior-modifying changes ship their docs update and a CHANGELOG entry under `[Unreleased]` (Keep a Changelog sections, human-readable, real work-item reference when available) in the same PR — never in a follow-up.
- Markdown must be lint-clean: ATX headings, one top-level heading per file, language-tagged fenced code blocks, `-` unordered / `1.` ordered lists.
- "See the wiki" is not an acceptable substitute for in-repo documentation.

## Content quality

- Code snippets must be runnable as written given the page's stated prerequisites; mark anything that isn't as pseudo-code. Tag every fenced code block with its language.
- Don't duplicate a machine-readable source of truth (API contract, schema, ADR) in prose — link to it. Duplication drifts.
- Write in active voice and second person. Keep sentences and paragraphs short. Define acronyms at first use. Avoid "simply"/"just"/"obviously" and non-inclusive terms.

## Freshness

- Keep paths, commands, file names, and table/queue names current. Remove stale references when the structure changes.
- A diagram or reference that no longer matches the code is worse than none — update it in the same change as the structure it describes.
