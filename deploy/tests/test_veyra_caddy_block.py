"""Tests of deploy/server/veyra_caddy_block.py and of the routes the shared Caddy gets.

Run: python -m unittest discover -s deploy/tests -v
The Docker test starts a caddy:2 container and runs only with VEYRA_CADDY_DOCKER=1.
"""

from __future__ import annotations

import http.client
import os
import shutil
import subprocess
import sys
import tempfile
import time
import unittest
from pathlib import Path

DEPLOY_DIR = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(DEPLOY_DIR / "server"))

import veyra_caddy_block  # noqa: E402  (imported after the path is set)

BEGIN = "# BEGIN Veyra (ADR-0019)"
END = "# END Veyra (ADR-0019)"
CADDY_IMAGE = "caddy@sha256:4851e54a46b206517c574821bb5cc67f170d2156041e9fbc4c9193b45e84a75b"
CONTAINER = "veyra-ci-caddy"
API_PORT, ADMIN_PORT, APEX_PORT = 18081, 18082, 18083


def block() -> str:
    """Return the committed block."""
    return veyra_caddy_block.BLOCK_FILE.read_text(encoding="utf-8")


def pages() -> dict[str, str]:
    """Return the committed pages."""
    return {name: path.read_text(encoding="utf-8") for name, path in veyra_caddy_block.PAGE_FILES.items()}


class RenderBlockTests(unittest.TestCase):
    """The substitution that provision.sh runs."""

    def test_the_key_and_the_pages_replace_their_placeholders(self) -> None:
        rendered = veyra_caddy_block.render_block(block(), pages(), "secret-key")
        self.assertEqual(rendered.count("header_up X-Veyra-Proxy-Key secret-key"), 2)
        self.assertNotIn("_PLACEHOLDER", rendered)
        self.assertIn("<title>Veyra: privacy notice</title>", rendered)
        self.assertTrue(rendered.startswith(BEGIN) and rendered.rstrip().endswith(END))

    def test_a_key_with_syntax_characters_is_refused(self) -> None:
        template, served_pages = block(), pages()
        for key in ("", "a b", "a}b", "a\nb"):
            with self.subTest(key=key), self.assertRaises(veyra_caddy_block.BlockError):
                veyra_caddy_block.render_block(template, served_pages, key)

    def test_an_unfit_page_is_refused(self) -> None:
        for page in ("<p>VEYRA_PAGE_END</p>", "<p>a\\b</p>", "VEYRA_PROXY_KEY_PLACEHOLDER"):
            with self.subTest(page=page), self.assertRaises(veyra_caddy_block.BlockError):
                veyra_caddy_block.escape_page(page)

    def test_braces_are_escaped(self) -> None:
        self.assertEqual(veyra_caddy_block.escape_page("a {b} c\n"), "a \\{b\\} c")

    def test_the_merge_keeps_every_byte_of_the_neighbours(self) -> None:
        before = "# BEGIN Parking Tracker\nother {\n}\n# END Parking Tracker\n\n"
        after = "\n\nlast {\n}\n"
        merged = veyra_caddy_block.merge_block(before + f"{BEGIN}\nold\n{END}\n" + after, f"{BEGIN}\nnew\n{END}\n", BEGIN, END)
        self.assertEqual(merged, before + f"{BEGIN}\nnew\n{END}\n" + after)
        appended = veyra_caddy_block.merge_block("other {\n}\n", f"{BEGIN}\nnew\n{END}\n", BEGIN, END)
        self.assertEqual(appended, f"other {{\n}}\n\n{BEGIN}\nnew\n{END}\n")

    def test_damaged_markers_are_refused(self) -> None:
        for current in (f"{BEGIN}\n", f"{END}\n", f"{END}\n{BEGIN}\n", f"{BEGIN}\n{END}\n{BEGIN}\n{END}\n"):
            with self.subTest(current=current), self.assertRaises(veyra_caddy_block.BlockError):
                veyra_caddy_block.merge_block(current, "new\n", BEGIN, END)

    def test_the_script_fails_without_the_key(self) -> None:
        environment = {key: value for key, value in os.environ.items() if key != "VEYRA_PROXY_KEY"}
        result = subprocess.run(
            [sys.executable, str(DEPLOY_DIR / "server" / "veyra_caddy_block.py"), BEGIN, END],
            input=b"", capture_output=True, check=False, env=environment)
        self.assertEqual(result.returncode, 1)
        self.assertEqual(result.stdout, b"")


@unittest.skipUnless(os.environ.get("VEYRA_CADDY_DOCKER") == "1", "set VEYRA_CADDY_DOCKER=1 to start Caddy")
class CaddyRouteTests(unittest.TestCase):
    """The rendered block in a real Caddy, with the public names replaced by local ports and a stand-in upstream."""

    folder: Path

    @classmethod
    def setUpClass(cls) -> None:
        rendered = veyra_caddy_block.render_block(block(), pages(), "secret-key")
        for name, port in (("api.", API_PORT), ("admin.", ADMIN_PORT), ("", APEX_PORT)):
            rendered = rendered.replace(f"\n{name}veyra.pivotsoftwares.com {{", f"\n:{port} {{")
        rendered = rendered.replace("veyra-api:8080", "127.0.0.1:19000").replace("veyra-web:8080", "127.0.0.1:19000")
        rendered += '\n:19000 {\n\trespond "upstream {http.request.header.X-Veyra-Proxy-Key} {path}" 200\n}\n'
        cls.folder = Path(tempfile.mkdtemp())
        (cls.folder / "Caddyfile").write_text(rendered, encoding="utf-8", newline="\n")
        cls.folder.chmod(0o755)
        subprocess.run(["docker", "rm", "-f", CONTAINER], capture_output=True, check=False)
        ports = [argument for port in (API_PORT, ADMIN_PORT, APEX_PORT) for argument in ("-p", f"127.0.0.1:{port}:{port}")]
        subprocess.run(
            ["docker", "run", "-d", "--name", CONTAINER, *ports, "-v", f"{cls.folder}:/etc/caddy:ro", CADDY_IMAGE],
            capture_output=True, check=True)
        for _ in range(30):
            try:
                cls.get(APEX_PORT, "/privacy")
                return
            except (OSError, http.client.HTTPException):
                time.sleep(1)

    @classmethod
    def tearDownClass(cls) -> None:
        subprocess.run(["docker", "rm", "-f", CONTAINER], capture_output=True, check=False)
        shutil.rmtree(cls.folder, ignore_errors=True)

    @staticmethod
    def get(port: int, path: str) -> tuple[int, str]:
        """Return the status and body of a GET that sends the path exactly as given."""
        connection = http.client.HTTPConnection("127.0.0.1", port, timeout=5)
        try:
            connection.request("GET", path)
            response = connection.getresponse()
            return response.status, response.read().decode("utf-8", "replace")
        finally:
            connection.close()

    def test_the_public_api_hides_what_is_not_for_the_internet(self) -> None:
        for path in ("/api/v1/admin/audit", "/API/V1/Admin/audit", "/api/v1.0/admin/audit", "/api/v1/admin",
                     "//api//v1//admin/audit", "/api/v1/%61dmin/audit", "/openapi/v1.json", "/OpenApi/v1.json",
                     "/scalar/v1", "/health", "/health/", "/health/live"):
            with self.subTest(path=path):
                self.assertEqual(self.get(API_PORT, path)[0], 404)

    def test_the_public_api_serves_the_rest_with_the_proxy_key(self) -> None:
        for path in ("/health/ready", "/api/v1/account", "/api/v1/administration"):
            with self.subTest(path=path):
                status, body = self.get(API_PORT, path)
                self.assertEqual(status, 200)
                self.assertIn("upstream secret-key", body)

    def test_the_back_office_gets_the_key(self) -> None:
        self.assertIn("upstream secret-key /health/ready", self.get(ADMIN_PORT, "/health/ready")[1])

    def test_the_apex_serves_the_pages_only(self) -> None:
        for path, title in (("/privacy", "privacy notice"), ("/delete-account", "account deletion")):
            status, body = self.get(APEX_PORT, path)
            self.assertEqual((status, f"<title>Veyra: {title}</title>" in body), (200, True))
        self.assertEqual(self.get(APEX_PORT, "/")[0], 302)
        self.assertEqual(self.get(APEX_PORT, "/api/v1/account")[0], 404)

    def test_the_access_log_holds_no_address_query_or_header(self) -> None:
        self.get(API_PORT, "/api/v1/foods?barcode=5400000000000")
        logs = subprocess.run(["docker", "logs", CONTAINER], capture_output=True, text=True, check=True)
        text = logs.stdout + logs.stderr
        self.assertIn("http.log.access", text)
        for leaked in ("5400000000000", "secret-key", "User-Agent", '"uri"'):
            self.assertNotIn(leaked, "\n".join(line for line in text.splitlines() if "http.log.access" in line))


if __name__ == "__main__":
    unittest.main()
