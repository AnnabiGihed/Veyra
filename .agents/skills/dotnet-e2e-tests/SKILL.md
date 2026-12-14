---
name: dotnet-e2e-tests
description: Framework-aware guidance for writing integration or end-to-end tests against real dependencies. Use
  for this work after asking whether Bricks or Pivot.Framework should be used; never combine them.
---

# Dotnet E2E Tests

Use when writing integration or end-to-end tests against real dependencies. First apply `framework-selection` and project instructions.

After explicit selection, load **only** the matching reference:

- Bricks: [Bricks guidance](references/bricks.md), with `bricks-overview` or the actual legacy-generation skill.
- Pivot.Framework: [Pivot.Framework guidance](references/pivot-framework.md), with `pivot-framework`.

Common requirements: use actual package APIs, keep dependencies inward, respect the existing runtime and
test stack, preserve persisted contracts, document observable changes, and run meaningful checks.
An existing solution is not a request to scaffold, upgrade or replace its architecture.
Historic mandatory defaults in the chosen reference apply within that project's approved context;
they never select the framework, identity provider, UI library or deployment platform for the user.
Framework-repository tests (`pivot-testing`) and consumer application tests have different conventions;
do not replace a working test stack as an incidental change.

Device and live-source tests:

- Read the device log before blaming the app. On a freshly booted CI Android emulator, Google Play services updates
  itself a few minutes in; an update while the app is in the background can deadlock the system location service, and
  the watchdog restarts the whole framework (`WATCHDOG KILLING SYSTEM PROCESS` in logcat). Retry once on that line
  only, after `sys.boot_completed` is `1` and `pm path android` answers, with the app installed afresh.
- A test that asks a live public service reports "could not verify" apart from a wrong answer, and retries a timeout
  once before failing; a wrong answer never retries.
- Uninstall the app before installing a test build: an install over older data skips first-run flows and keeps old
  settings. A test build signed with another key cannot replace a release install at all.
- `adb exec-out screencap` through a Windows shell can return a corrupt or blank image. For a WebView app, forward the
  WebView's DevTools socket with `adb forward` and use the Chrome DevTools Protocol (`Page.captureScreenshot`,
  `Runtime.evaluate` with `awaitPromise`) to capture the screen and read the DOM.
- A test hook that changes the session or configuration may not re-render the screen at once: poll for the expected
  element instead of a fixed delay, and keep the hook call and the check in one evaluation.

For reporting workflows, also read `message-reporting` and derive fixture isolation and navigation contracts from the active application.

For slow SQL-backed integration suites or coverage startup, read
[database-coverage-performance.md](references/database-coverage-performance.md). The diagnostic approach is
framework-independent; preserve the chosen framework and existing test runner.

For Orleans persistence tests that deactivate and replay grains, read
[orleans-persistence-verification.md](references/orleans-persistence-verification.md).
Diagnosing an existing test does not require selecting or changing its application framework.
