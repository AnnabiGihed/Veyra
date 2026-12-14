# dotnet-e2e-tests (digest)

Framework-aware guidance for writing integration or end-to-end tests against real dependencies. Use for this work after asking whether Bricks or Pivot.Framework should be used; never combine them.

- Bricks: [Bricks guidance](references/bricks.md), with `bricks-overview` or the actual legacy-generation skill.
- Pivot.Framework: [Pivot.Framework guidance](references/pivot-framework.md), with `pivot-framework`.
- Read the device log before blaming the app.
- A test that asks a live public service reports "could not verify" apart from a wrong answer, and retries a timeout
- Uninstall the app before installing a test build: an install over older data skips first-run flows and keeps old
- `adb exec-out screencap` through a Windows shell can return a corrupt or blank image.
- A test hook that changes the session or configuration may not re-render the screen at once: poll for the expected

Full skill with explanations and examples: `dotnet-e2e-tests/SKILL.md` in the installed skill folder.
