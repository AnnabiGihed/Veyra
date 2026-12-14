---
paths:
  - "**/*.feature"
---

# Gherkin feature file conventions

Read `gherkin-scenarios` and preserve the project's language, tags, layout, and binding conventions.
Describe one business behavior per scenario with explicit setup, action, and observable outcome.
Use outlines or tables when they clarify variations. Require numeric titles or work-item tags only when the project does.
Do not invent tracker identifiers.

Assert the actual framework lifecycle: audit may appear at persistence rather than creation.
Cover success, rejection, and boundaries. Never hand-edit generated `.feature.cs` files.
Run discovery and affected scenarios; report pending steps as failures.
