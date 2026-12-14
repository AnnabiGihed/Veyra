---
name: dotnet-browser-tests
description: Write and stabilise browser end-to-end tests for .NET web and Blazor applications with Playwright or Selenium - selectors, waiting, test data, authentication, environments, parallelism, screenshots and traces, and CI execution. Use when adding or fixing UI tests that drive a real browser, or when such tests are flaky.
---

# Browser end-to-end tests

## Applicability

Browser tests verify user journeys across the running system; business rules and component behaviour belong in
faster unit, bUnit or integration tests (`dotnet-unit-tests`, `dotnet-e2e-tests`). Keep the project's existing
browser tool and test framework; for a new suite prefer Playwright for .NET, whose auto-waiting removes most timing
code.

## Selectors

- Select by role, label or a dedicated test attribute (`data-testid`), which survive layout changes. Add the
  attribute to the component when no accessible name identifies the element.
- Avoid absolute XPath and positional or styling selectors (`//div[3]/span`, generated class names). When an
  existing suite relies on them, replace the selectors you touch with stable ones.
- Keep selectors in page objects or component helpers so a markup change is fixed in one place.

## Waiting

- Never use fixed sleeps. Wait for an observable condition: Playwright locators and `Expect` assertions wait
  automatically; with Selenium use `WebDriverWait` with an explicit condition.
- Blazor renders asynchronously: wait for the element state that proves the render finished (text, enabled state, a
  loading indicator disappearing), not for the page load event.

## Test data and isolation

- Each test creates the data it needs through the API or a seeding helper, with unique identifiers, and does not
  depend on another test's leftovers or on execution order.
- Authenticate once and reuse the stored session (Playwright storage state, or a test identity provider); never type
  real credentials into tests or store them in the repository.
- Run against a known environment: a local host started by the test fixture, a dedicated test environment, or a
  container; read its URL from configuration.

## Diagnostics and CI

- Capture screenshots, traces or videos on failure and publish them as CI artifacts.
- Run browsers headless in CI, with the browser binaries installed in a pinned version by the pipeline.
- Tag browser tests so pipelines can run them separately from fast tests, and fail the pipeline when they fail.
- A flaky test is a defect: find the race (missing wait, shared data, animation) instead of adding retries; quarantine
  only with an issue reference and an owner.

## Review checklist

- Stable selectors through page objects; no fixed sleeps.
- Self-contained data and reusable authentication; no secrets in tests.
- Failure artifacts are captured and published; the suite is tagged and gating in CI.
