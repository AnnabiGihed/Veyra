---
paths:
  - "**/*.cs"
  - "**/*.razor"
---

# C# conventions

Follow `framework-selection.instructions.md` before framework-dependent work. Apply this profile
within the user's scope and the consuming project's adopted conventions.

Follow the repository's architecture, `.editorconfig`, analyzers and adopted style. Read relevant .NET
and selected-family skills when needed; this profile does not mandate one solution layout or test stack.

- Keep responsibilities focused and composition roots concerned with wiring. Verify framework APIs in
  the referenced source/package before use; do not invent convenience extensions or partial options.
- Preserve public and persisted contracts. Name meaningful repeated identifiers; use resource files for
  user-facing messages when the project localizes them. Avoid extracting every incidental literal.
- Match the adopted XML documentation and region policy. Use `csharp-xml-documentation` and
  `csharp-regions` only within that scope. Do not impose full private-member documentation, dated
  headers, or regions on an unrelated project or reformat untouched types to satisfy a preference.
- Protect endpoints according to their intended access. Use the project's explicit policies and/or a
  fallback policy; anonymous endpoints must be deliberate. Keep issuer, audience, signature and lifetime
  checks enabled where applicable. Do not replace opaque-token introspection with local JWT validation.
- Keep error responses safe for the environment. Verify provider middleware behavior; known message
  and stack leaks require a tested mitigation rather than an assumed production switch.
- Update affected tests and documentation with behavior changes. Run relevant build/analyzer/test checks.

## Razor components

Preserve the adopted render mode, component library and code-behind/MVVM conventions. Separate complex
state and business logic from markup where it aids testing; code-behind is mandatory only where the
project adopts that rule. Use `blazor-components` for lifecycle and hosting details. Do not assume a stable
request HttpContext in an interactive circuit. Cancel and dispose owned asynchronous work appropriately;
use error boundaries at useful recovery boundaries rather than wrapping every page mechanically.
