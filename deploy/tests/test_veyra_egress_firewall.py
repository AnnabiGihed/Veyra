"""Tests of deploy/server/veyra-egress-firewall with stand-ins for iptables, ip6tables, iptables-restore and docker.

The stand-ins keep the chains in a JSON file. The other firewall of the server is modelled by its contract: its jump
must be the first rule of each of the three chains, once.

Run: python -m unittest discover -s deploy/tests -v
Needs bash (the CI runner has it; on Windows, Git Bash).
"""

from __future__ import annotations

import json
import os
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).resolve().parents[1] / "server" / "veyra-egress-firewall"
NEIGHBOUR_JUMPS = {
    "iptables filter DOCKER-USER": "-i pt-egress -j PT-EGRESS",
    "iptables raw PREROUTING": "-i pt-egress -j PT-EGRESS-LOCAL",
    "ip6tables raw PREROUTING": "-i pt-egress -j DROP",
}
OWN_JUMPS = {
    "iptables filter DOCKER-USER": "-i veyra-egress -j VEYRA-EGRESS",
    "iptables raw PREROUTING": "-i veyra-egress -j VEYRA-EGRESS-LOCAL",
    "ip6tables raw PREROUTING": "-i veyra-egress -j DROP",
}
FAKE = r'''
import json, os, sys
state_path = os.environ["FAKE_STATE"]
with open(state_path) as handle:
    state = json.load(handle)
program, args = sys.argv[1], sys.argv[2:]

def save():
    with open(state_path, "w") as handle:
        json.dump(state, handle)

def out(lines):
    sys.stdout.buffer.write("".join(line + "\n" for line in lines).encode())

if program == "docker":
    state["docker"].append(" ".join(args))
    save()
    if args[:2] == ["network", "inspect"]:
        out(["container-of-the-worker" if ".Containers" in " ".join(args) else "172.30.0.0/16"])
    elif args[:2] == ["network", "ls"]:
        out(["abc"])
    sys.exit(0)
if program == "iptables-restore":
    if os.environ.get("FAKE_RESTORE_FAILS"):
        sys.exit(1)
    table = None
    for line in sys.stdin.read().splitlines():
        words = line.split()
        if line.startswith("*"):
            table = line[1:]
        elif line.startswith(":"):
            state["chains"][f"iptables {table} {words[0][1:]}"] = []
        elif line.startswith("-A "):
            state["chains"][f"iptables {table} {words[1]}"].append(" ".join(words[2:]))
    save()
    sys.exit(0)

args = [a for a in args if a != "-w"]
table = args[args.index("-t") + 1]
del args[args.index("-t"):args.index("-t") + 2]
action, chain, rest = args[0], args[1], args[2:]
key = f"{program} {table} {chain}"
if key not in state["chains"]:
    sys.exit(1)
rules = state["chains"][key]
if action == "-S":
    head = f"-P {chain} ACCEPT" if chain in ("PREROUTING", "FORWARD") else f"-N {chain}"
    out([head] + [f"-A {chain} {rule}" for rule in rules])
elif action == "-I":
    rules.insert(int(rest[0]) - 1, " ".join(rest[1:]))
elif action == "-D":
    if len(rest) == 1:
        del rules[int(rest[0]) - 1]
    elif " ".join(rest) in rules:
        rules.remove(" ".join(rest))
    else:
        sys.exit(1)
elif action == "-F":
    rules.clear()
elif action == "-X":
    del state["chains"][key]
save()
'''


def find_bash() -> str:
    """Finds a bash that understands the paths of the script; on Windows the one of Git, not the WSL launcher."""
    if os.name == "nt":
        root = Path(os.environ.get("ProgramFiles", "")) / "Git" / "bin" / "bash.exe"
        if root.is_file():
            return str(root)
    return shutil.which("bash") or "bash"


class EgressFirewallTests(unittest.TestCase):
    """The jumps, the check and the fail-closed behaviour."""

    def setUp(self) -> None:
        """Builds the stand-ins and a server with Docker's chains and nothing else."""
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        (self.folder / "fake.py").write_text(FAKE, encoding="utf-8")
        for name in ("iptables", "ip6tables", "iptables-restore", "docker"):
            shim = self.folder / name
            shim.write_text(f'#!/usr/bin/env bash\nexec "$FAKE_PYTHON" "$FAKE_DIR/fake.py" {name} "$@"\n', newline="\n")
            shim.chmod(0o755)
        (self.folder / "if_inet6").touch()
        script = SCRIPT.read_text(encoding="utf-8").replace(
            "readonly INET6_FILE=/proc/net/if_inet6", f"readonly INET6_FILE={(self.folder / 'if_inet6').as_posix()}")
        (self.folder / "firewall").write_text(script, encoding="utf-8", newline="\n")
        self.state = self.folder / "state.json"
        self.write({
            "iptables filter FORWARD": ["-j DOCKER-USER", "-j ufw-before-forward"],
            "iptables filter DOCKER-USER": ["-j RETURN"],
            "iptables raw PREROUTING": ["-d 172.18.0.2/32 ! -i br-abc -j DROP"],
            "ip6tables raw PREROUTING": [],
        })

    def write(self, chains: dict[str, list[str]]) -> None:
        self.state.write_text(json.dumps({"chains": chains, "docker": []}), encoding="utf-8")

    def read(self) -> dict:
        return json.loads(self.state.read_text(encoding="utf-8"))

    def run_function(self, function: str, **extra: str) -> subprocess.CompletedProcess[str]:
        """Sources the script, which needs no root then, and calls one of its functions."""
        environment = dict(
            os.environ, PATH=f"{self.folder.as_posix()}{os.pathsep}{os.environ['PATH']}",
            FAKE_DIR=self.folder.as_posix(), FAKE_STATE=self.state.as_posix(),
            FAKE_PYTHON=Path(sys.executable).as_posix(), **extra)
        command = f'source "{(self.folder / "firewall").as_posix()}"; {function}'
        return subprocess.run([find_bash(), "-c", command], capture_output=True, text=True, check=False, env=environment)

    def succeed(self, function: str) -> None:
        result = self.run_function(function)
        self.assertEqual(result.returncode, 0, result.stderr)

    def neighbour_apply(self) -> None:
        """Puts the other firewall's jumps first, once, as it does at every run."""
        state = self.read()
        for chain, jump in NEIGHBOUR_JUMPS.items():
            rules = [rule for rule in state["chains"][chain] if rule != jump]
            state["chains"][chain] = [jump, *rules]
        self.state.write_text(json.dumps(state), encoding="utf-8")

    def assert_neighbour_passes(self) -> None:
        for chain, jump in NEIGHBOUR_JUMPS.items():
            rules = self.read()["chains"][chain]
            self.assertEqual((rules[0], rules.count(jump)), (jump, 1), chain)

    def assert_both_in_place(self) -> None:
        self.assert_neighbour_passes()
        self.succeed("check")
        for chain, jump in OWN_JUMPS.items():
            self.assertEqual(self.read()["chains"][chain].count(jump), 1, chain)

    def test_alone_the_jumps_go_to_the_top_and_other_rules_stay(self) -> None:
        self.succeed("apply")
        self.succeed("check")
        chains = self.read()["chains"]
        self.assertEqual(chains["iptables filter DOCKER-USER"], [OWN_JUMPS["iptables filter DOCKER-USER"], "-j RETURN"])
        self.assertEqual(chains["iptables raw PREROUTING"][1], "-d 172.18.0.2/32 ! -i br-abc -j DROP")

    def test_the_neighbour_first_then_veyra_then_both_again(self) -> None:
        self.neighbour_apply()
        self.succeed("apply")
        self.assert_both_in_place()
        for _ in range(2):
            self.neighbour_apply()
            self.succeed("apply")
            self.assert_both_in_place()

    def test_veyra_first_then_the_neighbour_then_both_again(self) -> None:
        self.succeed("apply")
        self.neighbour_apply()
        self.assert_both_in_place()
        self.succeed("apply")
        self.neighbour_apply()
        self.assert_both_in_place()

    def test_check_fails_when_the_jump_is_missing_doubled_or_behind_another_rule(self) -> None:
        jump = OWN_JUMPS["iptables filter DOCKER-USER"]
        for name, rules in (("missing", []), ("doubled", [jump, jump]), ("behind", ["-j ACCEPT", jump]),
                            ("behind a negated rule", ["! -i eth0 -j ACCEPT", jump]),
                            ("behind a wildcard", ["-i veyra+ -j ACCEPT", jump])):
            with self.subTest(name):
                self.succeed("apply")
                state = self.read()
                state["chains"]["iptables filter DOCKER-USER"] = [*rules, "-j RETURN"]
                self.state.write_text(json.dumps(state), encoding="utf-8")
                self.assertEqual(self.run_function("check").returncode, 1)
                self.succeed("apply")
                self.succeed("check")

    def test_apply_repairs_without_moving_other_rules(self) -> None:
        jump = OWN_JUMPS["iptables filter DOCKER-USER"]
        state = self.read()
        state["chains"]["iptables filter DOCKER-USER"] = ["-i pt-egress -j PT-EGRESS", "-j ACCEPT", jump, "-j RETURN"]
        self.state.write_text(json.dumps(state), encoding="utf-8")
        self.succeed("apply")
        self.assertEqual(self.read()["chains"]["iptables filter DOCKER-USER"],
                         ["-i pt-egress -j PT-EGRESS", jump, "-j ACCEPT", "-j RETURN"])

    def test_remove_takes_only_its_own_rules_away(self) -> None:
        self.neighbour_apply()
        self.succeed("apply")
        self.succeed("remove")
        self.assert_neighbour_passes()
        self.assertFalse([rule for rules in self.read()["chains"].values() for rule in rules if "veyra" in rule.lower()])

    def test_a_failed_apply_disconnects_the_containers_of_its_own_network_only(self) -> None:
        result = self.run_function("apply_or_isolate", FAKE_RESTORE_FAILS="1")
        self.assertNotEqual(result.returncode, 0)
        calls = self.read()["docker"]
        self.assertIn("network disconnect -f veyra-egress container-of-the-worker", calls)
        self.assertFalse([call for call in calls if "pt-egress" in call or "parking" in call])

    def test_a_wrong_command_exits_2(self) -> None:
        for command in ("main", "main flush"):
            with self.subTest(command=command):
                self.assertEqual(self.run_function(command).returncode, 2)


if __name__ == "__main__":
    unittest.main()
