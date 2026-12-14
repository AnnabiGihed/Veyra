---
paths:
  - "**/*.scss"
  - "**/*.razor.css"
---

# Stylesheets

Read `blazor-component-library` for library styles and `blazor-components` for application styles.

- Keep component styles isolated (`*.razor.css` or per-component SCSS); avoid global selectors that leak into
  consumers or other components.
- Expose theming through CSS custom properties; never hard-code colours or spacing that a theme should own.
- Edit SCSS sources only; compiled CSS is produced by the build and is never edited by hand.
- Preserve accessibility: visible focus states, sufficient contrast, and no information conveyed by colour alone.
