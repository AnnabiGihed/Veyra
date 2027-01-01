"""Tests of tools/ci/backend-deploy-gate.sh with a fake GitHub CLI: the gate passes only after a successful deploy job.

Run: python -m unittest discover -s tools/ci/tests -v
Needs bash (the CI runner has it; on Windows, Git Bash).
"""

from __future__ import annotations

import os
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

from bash_locator import find_bash

SCRIPT = Path(__file__).resolve().parents[1] / "backend-deploy-gate.sh"

# The fake gh answers from files: one line per call of "api .../runs?" (the last line repeats), the deploy conclusion for
# "api .../jobs" and the tags for "release list".
FAKE_GH = """#!/usr/bin/env bash
if [[ "$1" == "release" ]]; then cat "$FAKE_DIR/tags"; exit 0; fi
left="$(cat "$FAKE_DIR/failures" 2>/dev/null || echo 0)"
if [[ "$left" -gt 0 ]]; then echo $((left - 1)) > "$FAKE_DIR/failures"; exit 1; fi
if [[ "$2" == *"/jobs"* ]]; then
  if [[ "$*" == *"Public release checks"* ]]; then cat "$FAKE_DIR/public"; else cat "$FAKE_DIR/job"; fi
  exit 0
fi
n="$(cat "$FAKE_DIR/calls" 2>/dev/null || echo 0)"
total="$(wc -l < "$FAKE_DIR/runs")"
n=$((n + 1)); echo "$n" > "$FAKE_DIR/calls"
[[ "$n" -gt "$total" ]] && n="$total"
[[ "$total" -eq 0 ]] && exit 0
sed -n "${n}p" "$FAKE_DIR/runs"
"""


BASH = find_bash()


class BackendDeployGateTests(unittest.TestCase):
    """Runs the script against a fake gh and checks the exit code and the message."""

    def setUp(self) -> None:
        """Gives each test an empty folder that holds the fake gh and its answers."""
        self.dir = Path(tempfile.mkdtemp())
        self.addCleanup(shutil.rmtree, self.dir, True)
        gh = self.dir / "gh"
        gh.write_bytes(FAKE_GH.encode().replace(b"\r\n", b"\n"))
        gh.chmod(0o755)

    def run_gate(
        self, runs: list[str], job: str = "success", tags: str = "v1.0.5\n", failures: int = 0,
        channel: str = "", public: str = "none",
    ) -> subprocess.CompletedProcess[str]:
        """Runs the gate with the given sequence of run lines, deploy conclusion and existing release tags."""
        (self.dir / "runs").write_text("".join(f"{line}\n" for line in runs), newline="\n")
        (self.dir / "job").write_text(f"{job}\n", newline="\n")
        (self.dir / "public").write_text(f"{public}\n", newline="\n")
        (self.dir / "tags").write_text(tags, newline="\n")
        (self.dir / "failures").write_text(f"{failures}\n", newline="\n")
        env = dict(
            os.environ,
            PATH=f"{self.dir.as_posix()}{os.pathsep}{os.environ['PATH']}",
            FAKE_DIR=self.dir.as_posix(),
            GH_TOKEN="x",
            GH_REPO="owner/repo",
            COMMIT="abc123",
            RUN_NUMBER="10",
            GRACE_SECONDS="2",
            BUDGET_SECONDS="3",
            POLL_SECONDS="0",
            RETRY_SECONDS="0",
            RELEASE_CHANNEL=channel,
        )
        return subprocess.run([BASH, SCRIPT.as_posix()], capture_output=True, text=True, check=False, env=env)

    def test_passes_after_a_successful_deploy(self) -> None:
        """A finished run whose deploy succeeded lets the release through."""
        result = self.run_gate(["7 completed success"])
        self.assertEqual(result.returncode, 0, result.stderr)

    def test_waits_for_a_run_that_is_still_going(self) -> None:
        """A queued or running deploy is waited for."""
        result = self.run_gate(["7 queued -", "7 in_progress -", "7 completed success"])
        self.assertEqual(result.returncode, 0, result.stderr)

    def test_waits_through_the_grace_period_for_a_late_run(self) -> None:
        """A run that appears late is still found."""
        result = self.run_gate(["", "7 completed success"])
        self.assertEqual(result.returncode, 0, result.stderr)

    def test_fails_when_no_run_ever_appears(self) -> None:
        """No backend run means that the server was not deployed."""
        result = self.run_gate([])
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("No backend.yml push run", result.stderr)

    def test_fails_on_timeout_while_the_run_is_in_progress(self) -> None:
        """A run that never ends stops the release."""
        result = self.run_gate(["7 in_progress -"])
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("did not finish", result.stderr)

    def test_fails_when_the_deploy_is_skipped(self) -> None:
        """A skipped deploy fails and says how to retry."""
        result = self.run_gate(["7 completed success"], job="skipped")
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("re-run the backend deploy job", result.stderr)

    def test_fails_when_the_deploy_failed_or_was_cancelled(self) -> None:
        """A failed or missing deploy job fails the gate."""
        for conclusion in ("failure", "none"):
            with self.subTest(conclusion=conclusion):
                result = self.run_gate(["7 completed failure"], job=conclusion)
                self.assertNotEqual(result.returncode, 0)

    def test_retries_a_failed_api_call(self) -> None:
        """Two failed calls in a row do not end the wait."""
        result = self.run_gate(["7 completed success"], failures=2)
        self.assertEqual(result.returncode, 0, result.stderr)

    def test_fails_when_the_api_keeps_failing(self) -> None:
        """Three failed calls end the wait with an error."""
        result = self.run_gate(["7 completed success"], failures=3)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("after 3 attempts", result.stderr)

    def test_a_cancelled_deploy_says_a_newer_push_replaced_it(self) -> None:
        """A cancelled deploy points to the newer commit."""
        result = self.run_gate(["7 completed cancelled"], job="cancelled")
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("newer push", result.stderr)

    def test_compares_tag_numbers_in_base_ten(self) -> None:
        """A tag number with a leading zero is not read as octal."""
        result = self.run_gate(["7 completed success"], tags="v1.0.08\n")
        self.assertEqual(result.returncode, 0, result.stderr)

    def test_the_public_channel_needs_the_public_release_checks(self) -> None:
        """A public release needs both jobs; the private test channel needs only the deploy."""
        for channel, public, passes in (("public", "success", True), ("public", "skipped", False),
                                        ("public", "failure", False), ("preview", "none", True), ("private-test", "none", True)):
            with self.subTest(channel=channel, public=public):
                (self.dir / "calls").unlink(missing_ok=True)
                result = self.run_gate(["7 completed success"], channel=channel, public=public)
                self.assertEqual(result.returncode == 0, passes, result.stderr)

    def test_refuses_when_a_newer_release_exists(self) -> None:
        """An older run never replaces a newer release."""
        result = self.run_gate(["7 completed success"], tags="v1.0.11\nv1.0.5\n")
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("v1.0.11", result.stderr)


if __name__ == "__main__":
    unittest.main()
