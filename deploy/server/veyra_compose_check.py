"""Refuse a Compose file that would give a Veyra deployment more than it needs on the shared server.

veyra-deploy-root runs this check on every release before starting it (ADR-0019). The Compose file comes from the
repository inside the migrator image, so anyone who can merge to main writes it, and root runs it. The check is an
allow-list: only the keys and values Veyra uses pass; anything else is refused. Each service has its own list of
networks, network aliases and volumes and its own memory limit, so the web host can never reach the database, only the
worker has a route out, no service takes a neighbour's name on the shared network and none takes more memory than now.

Usage (the input always comes on standard input; the script opens no file):
  python3 veyra_compose_check.py --raw < compose.yaml   before rendering: refuse keys that make Compose read other
                                                        files (include, extends, env_file, configs, build)
  docker compose ... config --format json --no-env-resolution | python3 veyra_compose_check.py
                                                        after rendering: the allow-list
Exit code 0 = accepted; 1 = refused, one line per finding on standard error; 2 = unreadable input.
Side effects: none; the script only reads standard input.

provision.sh installs this file to /usr/local/sbin; a deployment never replaces it.
"""

from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import PurePosixPath
from typing import Any

PROJECT_NAME = "veyra"
# The registry token and the backup keys also live under secrets/, so only these two folders may be mounted.
SECRET_ROOTS = ("/opt/apps/veyra/secrets/postgres/", "/opt/apps/veyra/secrets/app/")
# Per service, the networks it may join and the DNS aliases it may take on each.
SERVICE_NETWORKS: dict[str, dict[str, set[str]]] = {
    "postgres": {"data": {"veyra-db"}},
    "migrator": {"data": set()},
    "veyra-api": {"web": {"veyra-api"}, "app": {"veyra-api-app"}, "data": set()},
    "veyra-jobs": {"data": set(), "egress": set()},
    "veyra-web": {"web": {"veyra-web"}, "app": set()},
}
# The upper bound of each service's memory, in MiB: the server is shared (ADR-0019).
MEMORY_LIMITS_MIB = {"postgres": 256, "migrator": 128, "veyra-api": 256, "veyra-jobs": 256, "veyra-web": 160}
SERVICE_VOLUMES = {"postgres": {"pgdata"}, "veyra-web": {"web-keys"}}
EXTERNAL_NETWORKS = {"web": "web", "egress": "veyra-egress"}
INTERNAL_NETWORKS = {"app", "data"}
ALLOWED_TOP_KEYS = {"name", "services", "secrets", "volumes", "networks"}
ALLOWED_SERVICE_KEYS = {
    "cap_drop", "command", "depends_on", "entrypoint", "environment", "healthcheck", "image", "logging", "mem_limit",
    "networks", "profiles", "read_only", "restart", "secrets", "security_opt", "stop_grace_period", "tmpfs", "user",
    "volumes",
}
REQUIRED_SECURITY_OPTIONS = ["no-new-privileges:true"]
ALLOWED_LOGGING_OPTIONS = {"max-size", "max-file"}
MAX_STOP_GRACE_SECONDS = 60
RAW_FORBIDDEN_KEYS = ("include", "extends", "env_file", "configs", "build")
RAW_KEY_PATTERN = re.compile(r"^\s*-?\s*[\"']?(" + "|".join(RAW_FORBIDDEN_KEYS) + r")[\"']?\s*:", re.MULTILINE)
DIGEST_PATTERN = re.compile(r"@sha256:[0-9a-f]{64}$")
DURATION_PATTERN = re.compile(r"(?:(\d+)m)?(?:(\d+)s)?")


def raw_findings(text: str) -> list[str]:
    """Return the forbidden keys found in the unrendered file, which Compose would resolve by reading other files."""
    return [f"key '{match.group(1)}' is not allowed" for match in RAW_KEY_PATTERN.finditer(text)]


def is_root_user(user: object) -> bool:
    """Tell whether a Compose `user` value is missing or names root."""
    name = str(user or "").split(":")[0].strip()
    return name in ("", "root", "0")


def logging_findings(name: str, logging: object) -> list[str]:
    """Return the reasons a logging setting is refused: only the size-limited local json-file driver passes."""
    if logging is None:
        return [f"{name}: logging must be set, so that the log cannot fill the shared disk"]
    if not isinstance(logging, dict) or set(logging) - {"driver", "options"} or logging.get("driver") != "json-file":
        return [f"{name}: logging must use the json-file driver and nothing else"]
    options = logging.get("options") or {}
    if set(options) != ALLOWED_LOGGING_OPTIONS:
        return [f"{name}: logging options must be exactly {sorted(ALLOWED_LOGGING_OPTIONS)}"]
    return []


def grace_findings(name: str, grace: object) -> list[str]:
    """Return the reasons a stop grace period is refused: a long one would hold up every deployment."""
    if grace is None:
        return []
    match = DURATION_PATTERN.fullmatch(str(grace))
    if match and any(match.groups()):
        if int(match.group(1) or 0) * 60 + int(match.group(2) or 0) <= MAX_STOP_GRACE_SECONDS:
            return []
    return [f"{name}: stop_grace_period must be at most {MAX_STOP_GRACE_SECONDS}s ({grace})"]


def memory_findings(name: str, limit: object) -> list[str]:
    """Return the reasons a memory limit is refused: missing, or above the bound of the service."""
    bound = MEMORY_LIMITS_MIB[name] * 1024 * 1024
    if re.fullmatch(r"\d+", str(limit), re.ASCII) and 0 < int(str(limit)) <= bound:
        return []
    return [f"{name}: mem_limit must be set and at most {MEMORY_LIMITS_MIB[name]}m ({limit})"]


def network_use_findings(name: str, networks: object) -> list[str]:
    """Return the reasons the networks of a service are refused: another network, alias or network setting."""
    if not isinstance(networks, dict) or not networks:
        return [f"{name}: networks must be named, or Compose joins a default network with a route out"]
    findings: list[str] = []
    for network, settings in sorted(networks.items()):
        if network not in SERVICE_NETWORKS[name]:
            findings.append(f"{name}: network '{network}' is not one this service may join")
            continue
        settings = settings or {}
        allowed = SERVICE_NETWORKS[name][network]
        if set(settings) - {"aliases"} or set(settings.get("aliases") or []) - allowed:
            findings.append(f"{name}: on '{network}' only the aliases {sorted(allowed)} are allowed ({settings})")
    return findings


def service_findings(name: str, service: dict[str, Any]) -> list[str]:
    """Return the reasons one service is refused; an empty list accepts it."""
    if name not in SERVICE_NETWORKS:
        return [f"{name}: not a service of this project"]
    findings = [f"{name}: key '{key}' is not allowed" for key in sorted(set(service) - ALLOWED_SERVICE_KEYS)]
    if is_root_user(service.get("user")):
        findings.append(f"{name}: `user` must name a non-root user")
    if not DIGEST_PATTERN.search(str(service.get("image", ""))):
        findings.append(f"{name}: the image must be pinned by digest")
    if service.get("read_only") is not True:
        findings.append(f"{name}: read_only must be true")
    if [str(cap).upper() for cap in service.get("cap_drop") or []] != ["ALL"]:
        findings.append(f"{name}: cap_drop must be exactly [ALL]")
    options = [str(option).replace("=", ":") for option in service.get("security_opt") or []]
    if options != REQUIRED_SECURITY_OPTIONS:
        findings.append(f"{name}: security_opt must be exactly {REQUIRED_SECURITY_OPTIONS}")
    findings.extend(memory_findings(name, service.get("mem_limit")))
    findings.extend(logging_findings(name, service.get("logging")))
    findings.extend(grace_findings(name, service.get("stop_grace_period")))
    findings.extend(network_use_findings(name, service.get("networks")))
    for volume in service.get("volumes") or []:
        if volume.get("type") != "volume" or volume.get("source") not in SERVICE_VOLUMES.get(name, set()):
            findings.append(f"{name}: the volume {volume.get('source')} is not one this service may mount")
    return findings


def volume_findings(volumes: dict[str, Any]) -> list[str]:
    """Return the reasons a top-level volume is refused: anything but a plain named volume of this project."""
    findings: list[str] = []
    for key, volume in volumes.items():
        volume = volume or {}
        if set(volume) - {"name"}:
            findings.append(f"volume {key}: only `name` is allowed ({sorted(set(volume) - {'name'})})")
        if not str(volume.get("name", "")).startswith(PROJECT_NAME + "-"):
            findings.append(f"volume {key}: the name must start with {PROJECT_NAME}-")
    return findings


def network_finding(key: str, network: dict[str, Any]) -> str | None:
    """Return why one top-level network is refused, or None when it is accepted."""
    plain = not set(network) - {"name", "external", "internal", "ipam"} and network.get("ipam") in (None, {})
    if key in EXTERNAL_NETWORKS:
        # provision.sh creates veyra-egress on the filtered bridge; a release may only use it.
        expected = EXTERNAL_NETWORKS[key]
        accepted = plain and network.get("external") is True and network.get("name") == expected
        return None if accepted else f"must be the external network `{expected}`"
    if key in INTERNAL_NETWORKS:
        accepted = plain and network.get("internal") is True and not network.get("external")
        accepted = accepted and network.get("name") in (None, f"{PROJECT_NAME}_{key}")
        return None if accepted else "must be a plain internal network of the project"
    return "is not a network of this project"


def secret_findings(secrets: dict[str, Any]) -> list[str]:
    """Return the reasons a top-level secret is refused: a file outside the two mountable secret folders."""
    findings: list[str] = []
    for key, secret in secrets.items():
        secret = secret or {}
        source = str(secret.get("file", ""))
        if (set(secret) - {"name", "file"} or not source.startswith(SECRET_ROOTS)
                or ".." in PurePosixPath(source).parts):
            findings.append(f"secret {key}: only a file under {' or '.join(SECRET_ROOTS)} is allowed ({source})")
    return findings


def config_findings(config: dict[str, Any]) -> list[str]:
    """Return every finding of a rendered Compose configuration."""
    findings = [f"top-level key '{key}' is not allowed"
                for key in sorted(set(config) - ALLOWED_TOP_KEYS) if not key.startswith("x-")]
    if config.get("name") != PROJECT_NAME:
        findings.append(f"the project name must be {PROJECT_NAME}")
    for name, service in (config.get("services") or {}).items():
        findings.extend(service_findings(name, service or {}))
    findings.extend(volume_findings(config.get("volumes") or {}))
    for key, network in (config.get("networks") or {}).items():
        finding = network_finding(key, network or {})
        if finding:
            findings.append(f"network {key}: {finding}")
    findings.extend(secret_findings(config.get("secrets") or {}))
    return findings


def report(findings: list[str]) -> int:
    """Print the findings to standard error and return the exit code."""
    for finding in findings:
        print(f"veyra-compose-check: refused: {finding}", file=sys.stderr)
    return 1 if findings else 0


def main(argv: list[str] | None = None) -> int:
    """Run the raw check or the rendered check on standard input, as the arguments ask."""
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--raw", action="store_true",
                        help="standard input is the unrendered compose.yaml; check it for forbidden keys")
    args = parser.parse_args(argv)
    try:
        text = sys.stdin.read()
        if args.raw:
            return report(raw_findings(text))
        config = json.loads(text)
    except (OSError, UnicodeDecodeError, json.JSONDecodeError) as error:
        print(f"veyra-compose-check: cannot read the configuration: {error}", file=sys.stderr)
        return 2
    if not isinstance(config, dict):
        print("veyra-compose-check: the configuration is not an object", file=sys.stderr)
        return 2
    return report(config_findings(config))


if __name__ == "__main__":
    sys.exit(main())
