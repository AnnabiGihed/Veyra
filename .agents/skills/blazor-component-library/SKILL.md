---
name: blazor-component-library
description: Build and maintain a reusable Blazor component library (Razor class library) - public component API, parameters and events, CSS isolation and SCSS, JavaScript interop modules, static web assets, documentation stories, bUnit tests, accessibility, and NuGet packaging and versioning. Use when creating or changing components inside a library consumed by other applications, not when consuming one.
---

# Blazor component library

## Applicability

This skill is for library authors. Applications that consume a library follow `blazor-components` and, for the DIFA
library, `difa-component-library`. A library's public surface is a contract with every consumer: changes follow
semantic versioning, and breaking changes need a major version and migration notes.

## Component API

- Parameters are the public API: give them clear names, XML documentation, sensible defaults and validation; mark
  required ones `[EditorRequired]`. Never mutate a parameter from inside the component; use internal state or a
  two-way binding pair (`Value` plus `ValueChanged`, and `ValueExpression` for form validation).
- Raise `EventCallback`/`EventCallback<T>` for interactions; accept `ChildContent`/`RenderFragment<T>` for templating
  and `AdditionalAttributes` with `CaptureUnmatchedValues` to pass attributes through to the root element.
- Keep components render-mode agnostic: no assumption of interactivity, prerendering-safe code (no JS calls before
  `OnAfterRenderAsync(firstRender)`), and no direct `HttpContext` use.
- Support localisation through resources and accessibility by default: semantic elements, labels, ARIA attributes,
  keyboard operation and visible focus.

## Styling

- Prefer CSS isolation (`Component.razor.css` or compiled SCSS per component) so library styles cannot leak into the
  application; expose deliberate theming points as CSS custom properties.
- Compile SCSS as part of the build (for example a Sass compiler package or a pinned toolchain) so the packaged CSS
  always matches the sources; never commit hand-edited compiled CSS next to its SCSS source.
- Reference library assets with the `_content/<PackageId>/` path; keep asset names stable across versions.

## JavaScript interop

- Ship JavaScript as ES modules next to the component (`Component.razor.js`) and load them lazily with
  `IJSRuntime.InvokeAsync<IJSObjectReference>("import", "./_content/<PackageId>/...")`; avoid global scripts that every
  consumer must add to its host page.
- Dispose module references and `DotNetObjectReference`s in `DisposeAsync`; catch `JSDisconnectedException` during
  disposal for interactive server circuits.
- Keep interop calls coarse-grained and serialisable; do not call JS in a render loop.

## Documentation and demos

- Every public component has a living example: a story (for example BlazingStory `.stories.razor`) or a demo page that
  shows its states, parameters and events. Update the story in the same change as the component.
- Keep the library's README and changelog current: installation, required host setup (styles, scripts, services),
  and per-version changes (`docs-root-files`).

## Tests

- Test components with bUnit (`dotnet-unit-tests`): render with parameters, interact through markup, assert on
  markup and raised callbacks, and mock JS interop explicitly (`JSInterop.SetupModule`) rather than running loose.
- Cover keyboard interaction and validation states; a visual regression or browser test (`dotnet-browser-tests`)
  belongs to the demo or story host, not to bUnit.

## Packaging and versioning

- Pack only the library project (`IsPackable` true there, false for demos, docs and tests); set `PackageId`,
  description, repository URL, license and `GenerateDocumentationFile` so consumers get IntelliSense.
- Target the oldest framework your consumers need; multi-target when consumers span versions.
- Version with semantic versioning from one place (`VersionPrefix` in the project or build props). Record every
  release in the changelog; mark obsolete APIs with `[Obsolete]` for at least one minor version before removing them.
- Verify a package before publishing: install it in a sample application and check styles, scripts and components
  load from `_content/`.

## Review checklist

- Public parameters documented, validated and not mutated internally.
- Styles isolated, assets referenced through `_content/`, SCSS compiled by the build.
- JS loaded as disposed modules; prerendering safe.
- Story or demo, bUnit tests and changelog updated with the component.
- Version change matches the API change.
