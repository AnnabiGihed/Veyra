"""Tests of tools/ci/published-images.sh with a fake Docker CLI.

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

SCRIPT = Path(__file__).resolve().parents[1] / "published-images.sh"
BASH = find_bash()
TAG = "sha-0123456789ab"

# Answers like `docker buildx imagetools inspect <reference>`: ANSWER is used for the image named in ODD, every other
# image is published.
FAKE_DOCKER = """#!/usr/bin/env bash
reference="${@: -1}"
if [[ $reference == */veyra-"$ODD":* ]]; then
  printf '%s\\n' "${ANSWER//REFERENCE/$reference}" >&2
  exit 1
fi
echo "Name: $reference"
"""


class PublishedImagesTests(unittest.TestCase):
    """Only "not found" or a refused read lets an image be pushed."""

    def setUp(self) -> None:
        """Builds the fake docker."""
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        path = self.folder / "docker"
        path.write_text(FAKE_DOCKER, encoding="utf-8", newline="\n")
        path.chmod(0o755)

    def run_script(self, *arguments: str, odd: str = "none", answer: str = "") -> subprocess.CompletedProcess[str]:
        """Runs the script with the fake docker first on the path."""
        environment = dict(os.environ, FAKE_DIR=self.folder.as_posix(), ODD=odd, ANSWER=answer)
        command = 'PATH="$(cd "$FAKE_DIR" && pwd):$PATH" exec bash "$@"'
        return subprocess.run([BASH, "-c", command, "bash", SCRIPT.as_posix(), *arguments],
                              capture_output=True, text=True, check=False, env=environment)

    def test_reports_each_image_on_its_own(self) -> None:
        """A half-published release pushes only the missing image."""
        result = self.run_script("ghcr.io/owner", TAG, odd="jobs", answer="ERROR: REFERENCE: not found")
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertEqual(result.stdout.split(), ["api=true", "jobs=false", "web=true", "migrator=true"])

    def test_a_refused_read_counts_as_not_published_and_says_so(self) -> None:
        """GHCR may refuse to read a package that does not exist; a really broken access fails the push that follows."""
        url = "https://ghcr.io/v2/owner/veyra-web/manifests/x"
        for answer in (f"ERROR: unexpected status from HEAD request to {url}: 403 Forbidden\ndenied: x",
                       f"ERROR: failed to authorize: failed to fetch oauth token: unexpected status from GET request to "
                       f"{url}: 401 Unauthorized"):
            with self.subTest(answer):
                result = self.run_script("ghcr.io/owner", TAG, odd="web", answer=answer)
                self.assertEqual(result.returncode, 0, result.stderr)
                self.assertIn("web=false", result.stdout.split())
                self.assertIn("::notice::", result.stderr)
                self.assertNotIn("::notice::", result.stdout)

    def test_any_other_failure_fails(self) -> None:
        """A registry that cannot answer must not lead to a push over a released tag."""
        for answer in ("ERROR: unexpected status from HEAD request to https://ghcr.io/v2/x: 500 Internal Server Error",
                       "ERROR: dial tcp: host not found", "ERROR: REFERENCE: denied",
                       "ERROR: unexpected status from HEAD request to https://ghcr.io/v2/x: 429 Too Many Requests",
                       "docker: 'buildx' is not a docker command."):
            with self.subTest(answer):
                result = self.run_script("ghcr.io/owner", TAG, odd="web", answer=answer)
                self.assertEqual(result.returncode, 1)
                self.assertNotIn("web=", result.stdout)

    def test_wrong_usage_exits_2(self) -> None:
        """Both the registry and a release tag are needed."""
        for arguments in ((), ("ghcr.io/owner",), ("ghcr.io/owner", "latest")):
            with self.subTest(arguments):
                self.assertEqual(self.run_script(*arguments).returncode, 2)


if __name__ == "__main__":
    unittest.main()
