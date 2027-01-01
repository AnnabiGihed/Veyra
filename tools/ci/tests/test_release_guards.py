"""Tests of the APK guards with fake Android tools and a fake GitHub CLI.

Covers version-guard.sh, certificate-guard.sh and collect-apk.sh: a wrong APK must stop the release.

Run: python -m unittest discover -s tools/ci/tests -v
Needs bash (the CI runner has it; on Windows, Git Bash).
"""

from __future__ import annotations

import json
import os
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

from bash_locator import find_bash

SCRIPTS = Path(__file__).resolve().parents[1]
BASH = find_bash()

FAKE_GH = """#!/usr/bin/env bash
if [[ "$2" == "list" ]]; then
  echo "$*" > "$FAKE_DIR/list-call"
  # The query is the last argument; the real gh runs it over the releases.
  if [[ -f "$FAKE_DIR/releases.json" ]]; then jq -r "${@: -1}" "$FAKE_DIR/releases.json"; else cat "$FAKE_DIR/tag"; fi
  exit 0
fi
while [[ "$#" -gt 0 ]]; do
  if [[ "$1" == "--dir" ]]; then echo released > "$2/Veyra.apk"; fi
  shift
done
"""
FAKE_AAPT2 = """#!/usr/bin/env bash
echo "package: name='com.annabigihed.veyra' versionCode='$(cat "$FAKE_DIR/code")' versionName='1.0'"
"""
# The fake signer reads the APK's own text, so that the released and the new APK can carry different certificates.
FAKE_APKSIGNER = """#!/usr/bin/env bash
apk="${@: -1}"
[[ -f "$FAKE_DIR/unsigned" ]] && { echo "DOES NOT VERIFY"; exit 1; }
echo "Signer #1 certificate SHA-256 digest: $(cat "$FAKE_DIR/certificate-$(cat "$apk")")"
"""


class ReleaseGuardTests(unittest.TestCase):
    """The exit codes and messages of the guards."""

    def setUp(self) -> None:
        """Builds a fake Android SDK, a fake gh and a new APK."""
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        tools = self.folder / "build-tools" / "36.0.0"
        tools.mkdir(parents=True)
        for path, content in (
            (self.folder / "gh", FAKE_GH),
            (tools / "aapt2", FAKE_AAPT2),
            (tools / "apksigner", FAKE_APKSIGNER),
        ):
            path.write_text(content, encoding="utf-8", newline="\n")
            path.chmod(0o755)
        self.apk = self.folder / "New.apk"
        self.apk.write_text("new", encoding="utf-8")

    def write(self, name: str, content: str) -> None:
        """Writes one answer of the fake tools."""
        (self.folder / name).write_text(content, encoding="utf-8", newline="\n")

    def run_script(self, name: str, *arguments: str, expected: str = "ab" * 32) -> subprocess.CompletedProcess[str]:
        """Runs a guard with the fake tools first on the path."""
        environment = dict(
            os.environ,
            PATH=f"{self.folder.as_posix()}{os.pathsep}{os.environ['PATH']}",
            FAKE_DIR=self.folder.as_posix(),
            ANDROID_HOME=self.folder.as_posix(),
            GH_TOKEN="x",
            GH_REPO="owner/repo",
            ANDROID_CERT_SHA256=expected,
        )
        return subprocess.run(
            [BASH, (SCRIPTS / name).as_posix(), *arguments],
            capture_output=True,
            text=True,
            check=False,
            env=environment,
        )

    def test_version_guard_passes_without_a_release(self) -> None:
        """The first release has nothing to compare with."""
        self.write("tag", "")
        self.write("code", "1")
        result = self.run_script("version-guard.sh", self.apk.as_posix())
        self.assertEqual(result.returncode, 0, result.stderr)

    def test_version_guard_compares_with_the_highest_release(self) -> None:
        """Only a higher version code passes, because Android refuses the others."""
        self.write("tag", "v1.0.7\n")
        for code, expected in (("8", 0), ("7", 1), ("6", 1)):
            with self.subTest(code=code):
                self.write("code", code)
                result = self.run_script("version-guard.sh", self.apk.as_posix())
                self.assertEqual(result.returncode, expected, result.stderr)

    def test_version_guard_counts_pre_releases_but_no_drafts(self) -> None:
        """A phone can have a pre-release installed, so the next APK must be higher than that one too."""
        self.write("tag", "v1.0.7\n")
        self.write("code", "8")
        self.run_script("version-guard.sh", self.apk.as_posix())
        call = (self.folder / "list-call").read_text(encoding="utf-8")
        self.assertIn("--exclude-drafts", call)
        self.assertNotIn("--exclude-pre-releases", call)

    @unittest.skipUnless(shutil.which("jq"), "needs jq, which the CI runner has")
    def test_version_guard_compares_with_the_highest_version(self) -> None:
        """An old draft published later must not lower the bar, and 10 counts as higher than 9."""
        tags = ("v1.0.7", "v1.0.10", "v1.0.9")
        self.write("releases.json", json.dumps([{"tagName": tag} for tag in tags]))
        for code, expected in (("11", 0), ("10", 1), ("8", 1)):
            with self.subTest(code=code):
                self.write("code", code)
                result = self.run_script("version-guard.sh", self.apk.as_posix())
                self.assertEqual(result.returncode, expected, result.stderr)

    @unittest.skipUnless(shutil.which("jq"), "needs jq, which the CI runner has")
    def test_version_guard_passes_with_an_empty_release_list(self) -> None:
        """A repository without a published release has nothing to compare with."""
        self.write("releases.json", "[]")
        self.write("code", "1")
        result = self.run_script("version-guard.sh", self.apk.as_posix())
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertIn("No release exists yet", result.stdout)

    def test_version_guard_refuses_an_unknown_tag_form(self) -> None:
        """A tag without a readable number cannot be compared, so the guard fails."""
        self.write("tag", "latest\n")
        self.write("code", "8")
        result = self.run_script("version-guard.sh", self.apk.as_posix())
        self.assertEqual(result.returncode, 1)
        self.assertIn("v1.0.N", result.stderr)

    def test_certificate_guard_passes_the_first_release_with_the_expected_certificate(self) -> None:
        """Without an earlier release the variable alone decides; colons and letter case do not matter."""
        self.write("tag", "")
        self.write("certificate-new", "ab" * 32)
        for expected in ("ab" * 32, ":".join(["AB"] * 32)):
            with self.subTest(expected=expected):
                result = self.run_script("certificate-guard.sh", self.apk.as_posix(), expected=expected)
                self.assertEqual(result.returncode, 0, result.stderr)

    def test_certificate_guard_refuses_another_certificate_or_a_missing_variable(self) -> None:
        """A first release with the wrong key, or without the variable, fails."""
        self.write("tag", "")
        self.write("certificate-new", "ff" * 32)
        for expected in ("ab" * 32, "", "abcd"):
            with self.subTest(expected=expected):
                result = self.run_script("certificate-guard.sh", self.apk.as_posix(), expected=expected)
                self.assertEqual(result.returncode, 1)
                self.assertIn("ANDROID_CERT_SHA256", result.stderr)

    def test_certificate_guard_compares_with_the_highest_release(self) -> None:
        """An expected certificate that differs from the released one fails."""
        self.write("tag", "v1.0.7\n")
        self.write("certificate-new", "ab" * 32)
        for released, expected in (("AB" * 32, 0), ("ff" * 32, 1)):
            with self.subTest(released=released):
                self.write("certificate-released", released)
                result = self.run_script("certificate-guard.sh", self.apk.as_posix())
                self.assertEqual(result.returncode, expected, result.stderr)

    def test_certificate_guard_refuses_an_unsigned_apk(self) -> None:
        """An APK that does not verify stops the release."""
        self.write("tag", "v1.0.7\n")
        self.write("unsigned", "")
        result = self.run_script("certificate-guard.sh", self.apk.as_posix())
        self.assertEqual(result.returncode, 1)
        self.assertIn("rejected", result.stderr)

    def test_guards_report_wrong_usage(self) -> None:
        """A call without an APK exits with 2."""
        for name in ("version-guard.sh", "certificate-guard.sh", "version-code.sh", "collect-apk.sh"):
            with self.subTest(script=name):
                self.assertEqual(self.run_script(name).returncode, 2)

    def test_collect_apk_copies_only_a_signed_apk(self) -> None:
        """An unsigned build output fails; a signed one is copied."""
        output = self.folder / "publish"
        output.mkdir()
        (output / "app.apk").write_text("unsigned", encoding="utf-8")
        target = self.folder / "result" / "Veyra.apk"
        self.assertEqual(self.run_script("collect-apk.sh", output.as_posix(), target.as_posix()).returncode, 1)
        (output / "app-Signed.apk").write_text("signed", encoding="utf-8")
        self.assertEqual(self.run_script("collect-apk.sh", output.as_posix(), target.as_posix()).returncode, 0)
        self.assertEqual(target.read_text(encoding="utf-8"), "signed")


if __name__ == "__main__":
    unittest.main()
