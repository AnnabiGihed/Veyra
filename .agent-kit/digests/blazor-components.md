# blazor-components (digest)

Build, fix or review Blazor components, render modes, lifecycle, forms, validation, navigation restoration, cancellation, disposal and bUnit tests. Ask the framework choice when required and use the project-approved component library.

- Keep markup in `.razor` and C# in the matching `.razor.cs` partial class.
- Confirm the actual render mode end to end; service registrations alone do not enable interactivity.
- Use parameter lifecycle methods for route/query changes.
- Use `EventCallback`, stable `@key` when identity matters, and UI-lifetime cancellation tokens.
- A cascading value from a statically rendered root does not reach an interactive component; pass a parameter to an
- Keep parameters as inputs.
- Forms must synchronize initial model values and input state, propagate field changes, validate on
- Native date input display follows browser/system culture.
- Expected errors get actionable feedback; unexpected page failures need the host's error boundary.
- A view-model action that reads or writes local storage catches the store's documented failures (a refused write,
- In bUnit, awaiting a click whose handler awaits a dialog (`DialogService`) deadlocks: start the click, close the
- When a component library's dropdown filters with `StartsWith` by default, labels with an indent or prefix need a
- In a WebView host (Blazor Hybrid, an installed web app), text of buttons, tabs, chips and rows that act as buttons
- Suggestions while typing: start from a minimum length, wait for a pause (a `TimeProvider` timer of about 300 ms) and
- Data migrated from an older app may hold markup (an `outerHTML` saved as an address).
- Test meaningful UI behavior with the existing bUnit stack; verify navigation/history in a browser

## MAUI Blazor Hybrid hosts
- Inside a namespace that has a sibling `*.Application` namespace, qualify MAUI's base class in full
- `NETSDK1147 ... workloads must be installed: wasm-tools` on an Android build usually means the Mono build packs for
- Keep Debug-only cleartext in a separate partial registration so Release references no network security config.
- A solution build or verify script may skip the Android head; build it on its own
- A launcher activity with `LaunchMode.SingleTask` that reads an intent extra (a notification action): read it in
- The fused location provider reports short availability gaps while location stays granted.

## Selected integrations
- Bricks + DIFA: read `difa-component-library` and the actual library source.
- Pivot.Framework: use the applicable `pivot-*` integration skills.
- Follow `project-conventions` for the active UI library, theme, component layout, and view-model/testing rules.
- For reporting screens, use `message-reporting` to define applied filters, navigation restoration,

Full skill with explanations and examples: `blazor-components/SKILL.md` in the installed skill folder.
