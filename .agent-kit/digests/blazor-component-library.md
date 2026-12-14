# blazor-component-library (digest)

Build and maintain a reusable Blazor component library (Razor class library) - public component API, parameters and events, CSS isolation and SCSS, JavaScript interop modules, static web assets, documentation stories, bUnit tests, accessibility, and NuGet packaging and versioning. Use when creating or changing components inside a library consumed by other applications, not when consuming one.


## Component API
- Parameters are the public API: give them clear names, XML documentation, sensible defaults and validation; mark
- Raise `EventCallback`/`EventCallback<T>` for interactions; accept `ChildContent`/`RenderFragment<T>` for templating
- Keep components render-mode agnostic: no assumption of interactivity, prerendering-safe code (no JS calls before
- Support localisation through resources and accessibility by default: semantic elements, labels, ARIA attributes,

## Styling
- Prefer CSS isolation (`Component.razor.css` or compiled SCSS per component) so library styles cannot leak into the
- Compile SCSS as part of the build (for example a Sass compiler package or a pinned toolchain) so the packaged CSS
- Reference library assets with the `_content/<PackageId>/` path; keep asset names stable across versions.

## JavaScript interop
- Ship JavaScript as ES modules next to the component (`Component.razor.js`) and load them lazily with
- Dispose module references and `DotNetObjectReference`s in `DisposeAsync`; catch `JSDisconnectedException` during
- Keep interop calls coarse-grained and serialisable; do not call JS in a render loop.

## Documentation and demos
- Every public component has a living example: a story (for example BlazingStory `.stories.razor`) or a demo page that
- Keep the library's README and changelog current: installation, required host setup (styles, scripts, services),

## Tests
- Test components with bUnit (`dotnet-unit-tests`): render with parameters, interact through markup, assert on
- Cover keyboard interaction and validation states; a visual regression or browser test (`dotnet-browser-tests`)

## Packaging and versioning
- Pack only the library project (`IsPackable` true there, false for demos, docs and tests); set `PackageId`,
- Target the oldest framework your consumers need; multi-target when consumers span versions.
- Version with semantic versioning from one place (`VersionPrefix` in the project or build props).
- Verify a package before publishing: install it in a sample application and check styles, scripts and components

## Review checklist
- Public parameters documented, validated and not mutated internally.
- Styles isolated, assets referenced through `_content/`, SCSS compiled by the build.
- JS loaded as disposed modules; prerendering safe.
- Story or demo, bUnit tests and changelog updated with the component.
- Version change matches the API change.

Full skill with explanations and examples: `blazor-component-library/SKILL.md` in the installed skill folder.
