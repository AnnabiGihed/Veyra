---
name: blazor-components
description: Build, fix or review Blazor components, render modes, lifecycle, forms, validation, navigation restoration,
  cancellation, disposal and bUnit tests. Ask the framework choice when required and use the project-approved component
  library.
---

# Blazor components

Apply `framework-selection` before framework-dependent integration. Inspect the actual host and target
framework. Do not impose Radzen, DIFA, Keycloak, STS or a new hosting model on every Blazor project.

- Keep markup in `.razor` and C# in the matching `.razor.cs` partial class. Apply `csharp-regions`
  and `csharp-xml-documentation`. Keep loading/filtering logic testable in services or view models.
- Confirm the actual render mode end to end; service registrations alone do not enable interactivity.
  Classic Blazor Server and .NET unified interactive modes have different setup contracts.
- Use parameter lifecycle methods for route/query changes. Use `OnAfterRenderAsync` for DOM/JS
  dependencies, not prerender. Avoid double fetches and repeated URL-driven restoration.
- Use `EventCallback`, stable `@key` when identity matters, and UI-lifetime cancellation tokens.
  Dispose subscriptions, timers, owned cancellation sources, JS modules and .NET JS references.
- A cascading value from a statically rendered root does not reach an interactive component; pass a parameter to an
  interactive wrapper that cascades it.
- Keep parameters as inputs. Do not inject a long-lived DbContext into a circuit; use short-lived
  contexts/factories or a service boundary. Do not rely on HttpContext after a circuit is established.
- Forms must synchronize initial model values and input state, propagate field changes, validate on
  blur where required, and distinguish empty optional dates from real bounds. Test untouched defaults.
- Native date input display follows browser/system culture. Do not promise a fixed visible format
  from a server culture or `lang` alone; a custom picker needs an explicit product decision.
- Expected errors get actionable feedback; unexpected page failures need the host's error boundary.
  Prevent stale requests from overwriting newer results or resetting the newer request's loading flag.
- A view-model action that reads or writes local storage catches the store's documented failures (a refused write,
  saved data that cannot be read) and shows a message, with a test for each; otherwise the exception escapes the
  event handler and ends on the error screen.
- In bUnit, awaiting a click whose handler awaits a dialog (`DialogService`) deadlocks: start the click, close the
  dialog, then await the click task.
- When a component library's dropdown filters with `StartsWith` by default, labels with an indent or prefix need a
  `Contains` filter.
- In a WebView host (Blazor Hybrid, an installed web app), text of buttons, tabs, chips and rows that act as buttons
  must not be selectable: one global rule sets `user-select: none`, `-webkit-user-select: none` and
  `-webkit-touch-callout: none` on them, and sets inputs, text areas and `[contenteditable]` back to selectable.
- Suggestions while typing: start from a minimum length, wait for a pause (a `TimeProvider` timer of about 300 ms) and
  cancel the previous timer and request. A generation counter drops a late answer; check it and deliver the answer
  under the same lock that cancelling takes, so a pick or close on the UI thread cannot slip in between. After
  disposal, arm no timer. Catch only around the request, never around the UI callback, so a UI bug is not swallowed.
  Before the first type-ahead call to a public service, read its usage policy (`source-verification`).
- Data migrated from an older app may hold markup (an `outerHTML` saved as an address). Razor encodes it, so the user
  sees the tags. Turn it into plain text where the legacy value is read (strip tags, decode entities), also for data
  already migrated, and test it with the real legacy value.
- Test meaningful UI behavior with the existing bUnit stack; verify navigation/history in a browser
  when unit tests cannot prove it. State what was actually verified.

## MAUI Blazor Hybrid hosts

- Inside a namespace that has a sibling `*.Application` namespace, qualify MAUI's base class in full
  (`Microsoft.Maui.Controls.Application`).
- `NETSDK1147 ... workloads must be installed: wasm-tools` on an Android build usually means the Mono build packs for
  the selected workload manifests are missing: run `dotnet workload install wasm-tools` from an administrator
  terminal (Visual Studio-installed workloads are MSI-based).
- Keep Debug-only cleartext in a separate partial registration so Release references no network security config.
- A solution build or verify script may skip the Android head; build it on its own
  (`dotnet build <App>.csproj -f net10.0-android`) after every change that reaches the host.
- A launcher activity with `LaunchMode.SingleTask` that reads an intent extra (a notification action): read it in
  `OnCreate` only when `savedInstanceState` is null, remove the extra once served, and in `OnNewIntent` set
  `Intent = intent`, so that a restore after process death does not replay it.
- The fused location provider reports short availability gaps while location stays granted. After a first fix, a gap
  keeps the current answer; only a watchdog that sees no fix for a while may say the signal is lost. Before the first
  fix, say that the app is waiting for one.

## Selected integrations

- Bricks + DIFA: read `difa-component-library` and the actual library source. Fa components have
  their own binding and validation contracts; do not substitute Radzen signatures.
- Pivot.Framework: use the applicable `pivot-*` integration skills. Radzen.Blazor is the approved component
  library (`dotnet-solution-scaffolding`, Pivot reference) unless an ADR of the project names another one; build
  screens from its components instead of hand-written markup, also in a MAUI Blazor Hybrid host, and ask before
  deviating. Pivot authentication specifics apply only if that authentication is part of the request.
- Follow `project-conventions` for the active UI library, theme, component layout, and view-model/testing rules.
- For reporting screens, use `message-reporting` to define applied filters, navigation restoration,
  fresh retrieval, and export behavior from the actual application contract.
