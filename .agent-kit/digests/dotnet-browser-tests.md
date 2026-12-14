# dotnet-browser-tests (digest)

Write and stabilise browser end-to-end tests for .NET web and Blazor applications with Playwright or Selenium - selectors, waiting, test data, authentication, environments, parallelism, screenshots and traces, and CI execution. Use when adding or fixing UI tests that drive a real browser, or when such tests are flaky.


## Selectors
- Select by role, label or a dedicated test attribute (`data-testid`), which survive layout changes.
- Avoid absolute XPath and positional or styling selectors (`//div[3]/span`, generated class names).
- Keep selectors in page objects or component helpers so a markup change is fixed in one place.

## Waiting
- Never use fixed sleeps.
- Blazor renders asynchronously: wait for the element state that proves the render finished (text, enabled state, a

## Test data and isolation
- Each test creates the data it needs through the API or a seeding helper, with unique identifiers, and does not
- Authenticate once and reuse the stored session (Playwright storage state, or a test identity provider); never type
- Run against a known environment: a local host started by the test fixture, a dedicated test environment, or a

## Diagnostics and CI
- Capture screenshots, traces or videos on failure and publish them as CI artifacts.
- Run browsers headless in CI, with the browser binaries installed in a pinned version by the pipeline.
- Tag browser tests so pipelines can run them separately from fast tests, and fail the pipeline when they fail.
- A flaky test is a defect: find the race (missing wait, shared data, animation) instead of adding retries; quarantine

## Review checklist
- Stable selectors through page objects; no fixed sleeps.
- Self-contained data and reusable authentication; no secrets in tests.
- Failure artifacts are captured and published; the suite is tagged and gating in CI.

Full skill with explanations and examples: `dotnet-browser-tests/SKILL.md` in the installed skill folder.
