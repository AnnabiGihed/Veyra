"""Tests of tools/ci/server-command.sh and public-ready.sh with a fake ssh.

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

SCRIPTS = Path(__file__).resolve().parents[1]
BASH = find_bash()

# Records its arguments, prints the prepared answer and exits with the prepared code.
FAKE_SSH = """#!/usr/bin/env bash
printf '%s\\n' "$*" >"$FAKE_DIR/arguments"
cat "$FAKE_DIR/answer"
exit "$(cat "$FAKE_DIR/code")"
"""


class ServerCommandTests(unittest.TestCase):
    """What reaches the server and what the callers make of its answer."""

    def setUp(self) -> None:
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        ssh = self.folder / "ssh"
        ssh.write_text(FAKE_SSH, encoding="utf-8", newline="\n")
        ssh.chmod(0o755)

    def run_script(self, name: str, *arguments: str, answer: str = "", code: int = 0,
                   key: str = "private-key-text") -> subprocess.CompletedProcess[str]:
        (self.folder / "answer").write_text(answer, encoding="utf-8", newline="\n")
        (self.folder / "code").write_text(str(code), encoding="utf-8")
        environment = dict(
            os.environ, FAKE_DIR=self.folder.as_posix(), DEPLOY_HOST="server.invalid", DEPLOY_KNOWN_HOSTS="server.invalid ssh-ed25519 AAAA",
            DEPLOY_SSH_KEY=key)
        # PATH is set inside bash: Git for Windows puts its own folders, with a real ssh, ahead of an inherited one.
        command = 'PATH="$(cd "$FAKE_DIR" && pwd):$PATH" exec bash "$@"'
        return subprocess.run([BASH, "-c", command, "bash", (SCRIPTS / name).as_posix(), *arguments],
                              capture_output=True, text=True, check=False, env=environment)

    def test_passes_the_command_and_the_exit_code_through(self) -> None:
        for code in (0, 2, 3):
            with self.subTest(code=code):
                result = self.run_script("server-command.sh", "deploy", "sha-0123456789ab", "drill", code=code)
                self.assertEqual(result.returncode, code, result.stderr)
        arguments = (self.folder / "arguments").read_text(encoding="utf-8")
        self.assertIn("veyra-deploy@server.invalid deploy sha-0123456789ab drill", arguments)
        self.assertNotIn("private-key-text", arguments)

    def test_refuses_another_command_or_a_missing_key_without_connecting(self) -> None:
        for arguments, key in ((("rollback",), "k"), (("status; id",), "k"), (("deploy", "main"), "k"), (("status",), "")):
            with self.subTest(arguments=arguments):
                result = self.run_script("server-command.sh", *arguments, key=key)
                self.assertEqual(result.returncode, 64)
                self.assertFalse((self.folder / "arguments").exists())

    def test_public_ready_is_decided_by_the_exit_code_not_by_text(self) -> None:
        for answer, code, expected in (("public-ready: yes\n", 0, 0), ("public-ready: no\n", 5, 1),
                                       ("jobs: x\npublic-ready: yes\n", 5, 1), ("public-ready: yes\n", 2, 1),
                                       ("public-ready: yes\n", 1, 1)):
            with self.subTest(answer=answer, code=code):
                result = self.run_script("public-ready.sh", answer=answer, code=code)
                self.assertEqual(result.returncode, expected, result.stdout + result.stderr)
        self.assertIn("veyra-deploy@server.invalid public-ready", (self.folder / "arguments").read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
