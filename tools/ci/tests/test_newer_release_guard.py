"""Tests of tools/ci/newer-release-guard.sh with a fake ssh and a fake GitHub CLI.

Run: python -m unittest discover -s tools/ci/tests -v
Needs bash (the CI runner has it; on Windows, Git Bash).
"""

from __future__ import annotations

import os
import subprocess
import tempfile
import unittest
from pathlib import Path

from bash_locator import find_bash

SCRIPT = Path(__file__).resolve().parents[1] / "newer-release-guard.sh"
BASH = find_bash()
COMMIT = "1" * 40
CURRENT = "sha-0123456789ab"

# Records its arguments, prints the prepared answer and exits with the prepared code.
FAKE = """#!/usr/bin/env bash
printf '%s\\n' "$*" >"$FAKE_DIR/{name}-arguments"
cat "$FAKE_DIR/{name}-answer"
exit "$(cat "$FAKE_DIR/{name}-code")"
"""


class NewerReleaseGuardTests(unittest.TestCase):
    """A deployment never moves the server back to an older commit by itself."""

    def setUp(self) -> None:
        """Builds the fake ssh and gh."""
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        for name in ("ssh", "gh"):
            path = self.folder / name
            path.write_text(FAKE.replace("{name}", name), encoding="utf-8", newline="\n")
            path.chmod(0o755)

    def run_guard(self, *arguments: str, current: str = CURRENT, compare: str = "ahead", ssh_code: int = 0,
                  gh_code: int = 0) -> subprocess.CompletedProcess[str]:
        """Runs the guard against a server that reports `current` and an API that answers `compare`."""
        answers = {"ssh-answer": f"current:  {current}\nprevious: none\n" if current else "", "ssh-code": str(ssh_code),
                   "gh-answer": f"{compare}\n", "gh-code": str(gh_code)}
        for name, content in answers.items():
            (self.folder / name).write_text(content, encoding="utf-8", newline="\n")
        environment = dict(
            os.environ, FAKE_DIR=self.folder.as_posix(), DEPLOY_HOST="server.invalid",
            DEPLOY_KNOWN_HOSTS="server.invalid ssh-ed25519 AAAA", DEPLOY_SSH_KEY="k", GH_TOKEN="x", GH_REPO="owner/repo")
        # PATH is set inside bash: Git for Windows puts its own folders, with a real ssh, ahead of an inherited one.
        command = 'PATH="$(cd "$FAKE_DIR" && pwd):$PATH" exec bash "$@"'
        return subprocess.run([BASH, "-c", command, "bash", SCRIPT.as_posix(), *(arguments or (COMMIT,))],
                              capture_output=True, text=True, check=False, env=environment)

    def test_passes_a_newer_or_the_same_commit(self) -> None:
        """The compare asks what the commit is, seen from the release that runs."""
        for compare in ("ahead", "identical"):
            with self.subTest(compare):
                result = self.run_guard(compare=compare)
                self.assertEqual(result.returncode, 0, result.stderr)
        arguments = (self.folder / "gh-arguments").read_text(encoding="utf-8")
        self.assertIn(f"repos/owner/repo/compare/0123456789ab...{COMMIT}", arguments)

    def test_refuses_an_older_or_diverged_commit(self) -> None:
        """Rolling back stays a deliberate act on the server."""
        for compare in ("behind", "diverged"):
            with self.subTest(compare):
                result = self.run_guard(compare=compare)
                self.assertEqual(result.returncode, 1)
                self.assertIn("veyra-deploy-root rollback", result.stderr)

    def test_the_first_deployment_passes_without_a_comparison(self) -> None:
        """Nothing runs yet."""
        result = self.run_guard(current="none", gh_code=1)
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertFalse((self.folder / "gh-arguments").exists())

    def test_fails_when_the_status_or_the_comparison_cannot_be_read(self) -> None:
        """Unknown is never treated as newer."""
        for name, options in (("ssh fails", {"ssh_code": 1}), ("no current line", {"current": ""}),
                              ("odd release", {"current": "sha-xyz"}), ("api fails", {"gh_code": 1}),
                              ("odd answer", {"compare": "null"})):
            with self.subTest(name):
                self.assertEqual(self.run_guard(**options).returncode, 1)

    def test_a_drill_is_compared_too(self) -> None:
        """A drill deploys through the same job, so it may not install an older release either."""
        for compare, expected in (("behind", 1), ("diverged", 1), ("identical", 0), ("ahead", 0)):
            with self.subTest(compare):
                self.assertEqual(self.run_guard(COMMIT, compare=compare).returncode, expected)
        self.assertEqual(self.run_guard(COMMIT, "drill").returncode, 2)

    def test_wrong_usage_exits_2(self) -> None:
        """A missing commit or another word is a wrong call."""
        for arguments in (("main",), (COMMIT, "force")):
            with self.subTest(arguments):
                self.assertEqual(self.run_guard(*arguments).returncode, 2)


if __name__ == "__main__":
    unittest.main()
