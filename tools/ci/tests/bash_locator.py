"""Finds the bash that runs the scripts under test."""

from __future__ import annotations

import os
import shutil
from pathlib import Path


def find_bash() -> str:
    """Finds a bash that understands the paths of the script; on Windows the one of Git, not the WSL launcher on the path."""
    if os.name == "nt":
        for root in (os.environ.get("ProgramFiles"), os.environ.get("ProgramFiles(x86)")):
            candidate = Path(root or "") / "Git" / "bin" / "bash.exe"
            if root and candidate.is_file():
                return str(candidate)
    return shutil.which("bash") or "bash"
