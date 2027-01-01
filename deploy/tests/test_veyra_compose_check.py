"""Tests of deploy/server/veyra_compose_check.py (run: python -m unittest discover -s deploy/tests).

The test that renders deploy/compose.yaml with Docker Compose runs only with VEYRA_COMPOSE_DOCKER=1.
"""

from __future__ import annotations

import copy
import io
import json
import os
import subprocess
import sys
import unittest
from contextlib import redirect_stderr
from pathlib import Path

DEPLOY_DIR = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(DEPLOY_DIR / "server"))

import veyra_compose_check  # noqa: E402  (imported after the path is set)

SECRETS = "/opt/apps/veyra/secrets"
DIGEST = "@sha256:" + "0" * 64
SERVICE = {
    "image": "ghcr.io/annabigihed/veyra-api" + DIGEST,
    "user": "1654:1654",
    "read_only": True,
    "cap_drop": ["ALL"],
    "security_opt": ["no-new-privileges:true"],
    "logging": {"driver": "json-file", "options": {"max-size": "10m", "max-file": "3"}},
    "mem_limit": "268435456",
    "networks": {"data": None, "app": {"aliases": ["veyra-api-app"]}, "web": {"aliases": ["veyra-api"]}},
}
CONFIG = {
    "name": "veyra",
    "services": {
        "veyra-api": SERVICE,
        "veyra-jobs": {**SERVICE, "networks": {"data": None, "egress": None}, "stop_grace_period": "40s"},
        "veyra-web": {**SERVICE, "networks": {"app": None, "web": {"aliases": ["veyra-web"]}},
                "mem_limit": "167772160",
                "volumes": [{"type": "volume", "source": "web-keys", "target": "/keys"}]},
    },
    "volumes": {"pgdata": {"name": "veyra-pgdata"}, "web-keys": {"name": "veyra-web-keys"}},
    "networks": {
        "data": {"name": "veyra_data", "internal": True, "ipam": {}},
        "app": {"name": "veyra_app", "internal": True, "ipam": {}},
        "web": {"name": "web", "external": True, "ipam": {}},
        "egress": {"name": "veyra-egress", "external": True, "ipam": {}},
    },
    "secrets": {"api_connection": {"name": "veyra_api_connection", "file": f"{SECRETS}/app/api_connection"}},
}


def changed(service: str, **changes: object) -> dict:
    """Return the accepted configuration with keys of one service changed; None removes a key."""
    config = copy.deepcopy(CONFIG)
    for key, value in changes.items():
        if value is None:
            config["services"][service].pop(key, None)
        else:
            config["services"][service][key] = value
    return config


def refused(config: dict) -> bool:
    """Tell whether the check refuses a configuration."""
    return bool(veyra_compose_check.config_findings(config))


class ConfigurationTests(unittest.TestCase):
    """What the check accepts and refuses."""

    def test_the_repository_shape_is_accepted(self) -> None:
        self.assertEqual(veyra_compose_check.config_findings(CONFIG), [])

    def test_hardening_cannot_be_removed(self) -> None:
        cases = {
            "root": {"user": "0:0"}, "no user": {"user": None}, "writable": {"read_only": False},
            "capabilities": {"cap_drop": []}, "privileges": {"security_opt": None},
            "no memory limit": {"mem_limit": None}, "image tag": {"image": "veyra-api:latest"},
            "privileged": {"privileged": True}, "ports": {"ports": ["80:80"]}, "host pid": {"pid": "host"},
            "no logging": {"logging": None},
            "remote logging": {"logging": {"driver": "syslog", "options": {}}},
            "unlimited log": {"logging": {"driver": "json-file", "options": {"max-size": "10m"}}},
            "long stop": {"stop_grace_period": "1h"}, "no networks": {"networks": None},
        }
        for name, changes in cases.items():
            with self.subTest(name):
                self.assertTrue(refused(changed("veyra-api", **changes)))

    def test_each_service_keeps_its_own_networks(self) -> None:
        self.assertTrue(refused(changed("veyra-web", networks={"app": None, "data": None})))
        self.assertTrue(refused(changed("veyra-api", networks={"data": None, "egress": None})))
        self.assertTrue(refused(changed("veyra-jobs", networks={"data": None, "web": None})))

    def test_only_the_aliases_used_today_pass(self) -> None:
        for service, networks in (
            ("veyra-api", {"web": {"aliases": ["api"]}}),
            ("veyra-api", {"web": {"aliases": ["veyra-api", "parking-tracker-api"]}}),
            ("veyra-api", {"data": {"aliases": ["veyra-db"]}}),
            ("veyra-web", {"web": {"aliases": ["veyra-api"]}}),
            ("veyra-web", {"app": {"aliases": ["veyra-api-app"]}}),
            ("veyra-jobs", {"egress": {"aliases": ["jobs"]}}),
            ("veyra-api", {"web": {"ipv4_address": "10.0.0.2"}}),
        ):
            with self.subTest(service=service, networks=networks):
                self.assertTrue(refused(changed(service, networks=networks)))

    def test_memory_cannot_exceed_todays_limit(self) -> None:
        for service, bytes_today in (("veyra-api", 256), ("veyra-jobs", 256), ("veyra-web", 160)):
            limit = bytes_today * 1024 * 1024
            with self.subTest(service):
                self.assertFalse(refused(changed(service, mem_limit=str(limit))))
                self.assertFalse(refused(changed(service, mem_limit=str(limit // 2))))
                for value in (str(limit + 1), "0", "-1", "1g"):
                    self.assertTrue(refused(changed(service, mem_limit=value)), value)

    def test_a_service_of_another_name_is_refused(self) -> None:
        config = copy.deepcopy(CONFIG)
        for name in ("shell", "api", "web"):
            config = copy.deepcopy(CONFIG)
            config["services"][name] = SERVICE
            with self.subTest(name):
                self.assertTrue(refused(config))

    def test_only_the_own_volume_can_be_mounted(self) -> None:
        for volume in ({"type": "bind", "source": "/etc"}, {"type": "volume", "source": "pgdata"}):
            with self.subTest(volume=volume):
                self.assertTrue(refused(changed("veyra-web", volumes=[{**volume, "target": "/keys"}])))

    def test_secrets_stay_in_the_two_mountable_folders(self) -> None:
        for source in ("/etc/shadow", f"{SECRETS}/ghcr_token", f"{SECRETS}/backup/s3_secret_access_key",
                       f"{SECRETS}/app/../ghcr_token", "/opt/apps/parking-tracker/secrets/app/proxy_key"):
            config = copy.deepcopy(CONFIG)
            config["secrets"]["api_connection"]["file"] = source
            with self.subTest(source):
                self.assertTrue(refused(config))

    def test_networks_keep_their_shape(self) -> None:
        for key, network in (("data", {"internal": False}), ("app", {"internal": True, "driver": "host"}),
                             ("egress", {"name": "parking-tracker-egress", "external": True}),
                             ("other", {"internal": True})):
            config = copy.deepcopy(CONFIG)
            config["networks"][key] = network
            with self.subTest(key):
                self.assertTrue(refused(config))

    def test_keys_that_read_other_files_are_refused_before_rendering(self) -> None:
        for text in ("include:\n  - x.yaml\n", "services:\n  api:\n    env_file: /etc/passwd\n",
                     '    "extends":\n', "    build: .\n"):
            with self.subTest(text):
                self.assertTrue(veyra_compose_check.raw_findings(text))
        compose = (DEPLOY_DIR / "compose.yaml").read_text(encoding="utf-8")
        self.assertEqual(veyra_compose_check.raw_findings(compose), [])

    def test_unreadable_input_exits_2_and_a_refusal_exits_1(self) -> None:
        refusal = json.dumps(changed("veyra-api", privileged=True))
        for text, status in (("not json", 2), ("[]", 2), (json.dumps(CONFIG), 0), (refusal, 1)):
            with self.subTest(status=status):
                stdin, sys.stdin = sys.stdin, io.StringIO(text)
                try:
                    with redirect_stderr(io.StringIO()):
                        self.assertEqual(veyra_compose_check.main([]), status)
                finally:
                    sys.stdin = stdin


@unittest.skipUnless(os.environ.get("VEYRA_COMPOSE_DOCKER") == "1", "set VEYRA_COMPOSE_DOCKER=1 to render with Docker")
class RenderedComposeTests(unittest.TestCase):
    """deploy/compose.yaml, rendered as veyra-deploy-root renders it, with example values."""

    def test_the_committed_file_passes(self) -> None:
        environment = dict(os.environ, VEYRA_SECRETS=SECRETS, RELEASE="sha-0123456789ab",
                           **{f"{name}_IMAGE": f"ghcr.io/annabigihed/veyra-{name.lower()}{DIGEST}"
                              for name in ("API", "JOBS", "WEB", "MIGRATOR")})
        result = subprocess.run(
            ["docker", "compose", "-f", str(DEPLOY_DIR / "compose.yaml"), "--profile", "migrate", "config",
             "--format", "json", "--no-env-resolution"],
            capture_output=True, text=True, check=True, env=environment)
        config = json.loads(result.stdout)
        if os.name == "nt":
            # Compose on Windows turns a server path into a drive path; the server renders it unchanged.
            for secret in config["secrets"].values():
                secret["file"] = secret["file"].split(":", 1)[-1].replace("\\", "/")
        self.assertEqual(veyra_compose_check.config_findings(config), [])
        self.assertEqual(sorted(config["services"]), ["migrator", "postgres", "veyra-api", "veyra-jobs", "veyra-web"])


if __name__ == "__main__":
    unittest.main()
