---
name: radzen-blazor
description: Build and verify Radzen Blazor screens, forms, data grids, dialogs and shared components. Use when integrating Radzen.Blazor in a Blazor Web App or an existing MAUI Blazor Hybrid host.
---

# Radzen Blazor

- Read `blazor-components` for lifecycle and state handling. Match the installed Radzen package version and the
  host's interactivity model. Verify `AddRadzenComponents`, the theme and script assets, and the interactive
  `RadzenComponents` outlet for dialogs and notifications. In Hybrid, check service registration and asset
  loading in the MAUI WebView host independently of the browser host.
- Use the existing theme and Radzen components for page controls. Keep field labels, keyboard behavior and
  validation connected to the form model. Verify focus restoration after closing dialogs and preservation of
  user-entered values after a failed submit.
- For server-driven grids, define stable paging and sorting, pass the filtered total separately from the page,
  and guard against stale data replacing a newer result. Map allowed UI columns and operators to the API's
  request contract. Verify filter and sort changes with multiple pages and an empty result.
- Cover state and interaction with component tests where useful. Use a browser to verify assets, interactivity,
  focus, keyboard navigation and overlays. Verify the same behavior in the WebView when sharing the screen there.

- [Radzen setup and interactive render modes](https://blazor.radzen.com/get-started/toc)
- [Radzen component demos](https://blazor.radzen.com/)
