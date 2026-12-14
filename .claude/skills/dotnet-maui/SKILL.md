---
name: dotnet-maui
description: Build and verify .NET MAUI mobile apps. Use when changing XAML or Blazor Hybrid hosts, platform workloads, navigation, lifecycle, permissions, network clients or packaging.
---

# .NET MAUI

- Inspect `global.json`, the MAUI project target frameworks, workloads and platform folders. Choose platform
  builds from that evidence and report exact targets and versions. Use a Mac or supported Mac build host for iOS.
- Follow the existing XAML or Blazor Hybrid host. In XAML, use typed bindings where supported and keep lifecycle,
  navigation and UI-thread concerns at the view boundary. For Hybrid, register and test services in the MAUI host,
  verify static assets in the WebView, and read `blazor-components`. Use `radzen-blazor` when Hybrid uses Radzen.
- Keep platform permissions and callbacks in platform-specific configuration. Request permissions in context and
  handle denial or unavailable features. Cancel or detach page-owned work and subscriptions as navigation changes.
- Resolve API endpoints per environment and device. An Android emulator's loopback points to itself. Use HTTPS
  for released builds and keep any local certificate or network exceptions confined to debug configuration.
  Follow `pivot-auth-maui` when the project adopts Pivot's mobile authentication.
- Test app logic independently of the platform host where possible. Build the actual MAUI project for affected
  targets with `dotnet build <project> -f <tfm>`. Verify startup, navigation and platform-dependent flows on an
  emulator, simulator or device, and report which targets or flows still need verification.

- [MAUI supported platforms](https://learn.microsoft.com/dotnet/maui/supported-platforms)
- [Blazor Hybrid](https://learn.microsoft.com/aspnet/core/blazor/hybrid/)
