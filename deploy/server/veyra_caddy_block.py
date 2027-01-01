#!/usr/bin/env python3
"""Writes the Veyra block into the shared Caddyfile (ADR-0019); used by provision.sh and its tests.

Usage: veyra_caddy_block.py <begin marker> <end marker> < <current Caddyfile>
The current shared Caddyfile comes on standard input. The block and the pages are read from the deploy/ folder this
script sits in (veyra.Caddyfile and site/), never from a path given on the command line. The proxy key comes from the
environment (VEYRA_PROXY_KEY), never from the argument list. The result goes to standard output and nothing is written
to disk; exit code 1 with a message on standard error when something is missing or unfit.
"""

from __future__ import annotations

import argparse
import os
import re
import sys
from pathlib import Path

DEPLOY_DIR = Path(__file__).resolve().parents[1]
BLOCK_FILE = DEPLOY_DIR / "veyra.Caddyfile"
PAGE_FILES = {
    "VEYRA_PRIVACY_NOTICE_PLACEHOLDER": DEPLOY_DIR / "site" / "privacy-notice.html",
    "VEYRA_ACCOUNT_DELETION_PLACEHOLDER": DEPLOY_DIR / "site" / "account-deletion.html",
}
PROXY_KEY_PLACEHOLDER = "VEYRA_PROXY_KEY_PLACEHOLDER"
HEREDOC_MARKER = "VEYRA_PAGE_END"
KEY_PATTERN = re.compile(r"[A-Za-z0-9._~-]+")


class BlockError(Exception):
    """The block cannot be written; the message says why."""


def escape_page(page: str) -> str:
    r"""Returns the page as a Caddy `respond` heredoc body that serves the page's own bytes.

    Caddy expands {placeholders} in a response body and treats \{ and \} as literal braces, so each brace gets a
    backslash. A backslash in the page would change meaning next to a brace, so a page with one is refused.
    """
    if HEREDOC_MARKER in page:
        raise BlockError(f"a page contains the heredoc marker {HEREDOC_MARKER}")
    if PROXY_KEY_PLACEHOLDER in page:
        raise BlockError(f"a page contains {PROXY_KEY_PLACEHOLDER}")
    if "\\" in page:
        raise BlockError("a page contains a backslash, which Caddy would read as an escape")
    return page.rstrip("\n").replace("{", "\\{").replace("}", "\\}")


def render_block(block: str, pages: dict[str, str], proxy_key: str) -> str:
    """Returns the block with the proxy key and the pages in place of their placeholders."""
    if not KEY_PATTERN.fullmatch(proxy_key):
        raise BlockError("the proxy key is empty or holds characters outside A-Z a-z 0-9 . _ ~ -")
    # The key goes in first, so that text in a page can never be read as the key's placeholder.
    rendered = block.rstrip("\n").replace(PROXY_KEY_PLACEHOLDER, proxy_key) + "\n"
    for placeholder, page in pages.items():
        line = re.compile(rf"^{placeholder}$", re.MULTILINE)
        if len(line.findall(rendered)) != 1:
            raise BlockError(f"the block must hold a line with only {placeholder} exactly once")
        body = escape_page(page)
        # A function replacement keeps the page's characters literal; a string would be read for group references.
        rendered = line.sub(lambda _, text=body: text, rendered)
    return rendered


def merge_block(current: str, new_block: str, begin: str, end: str) -> str:
    """Replaces the block between the marker lines, or appends it when both markers are absent."""
    if current.count(begin) > 1 or current.count(end) > 1:
        raise BlockError("the shared Caddyfile holds a Veyra marker line more than once")
    has_begin, has_end = begin in current, end in current
    if has_begin != has_end:
        raise BlockError("the shared Caddyfile holds only one of the Veyra marker lines")
    if not has_begin:
        return current.rstrip("\n") + "\n\n" + new_block
    head, rest = current.split(begin, 1)
    if end not in rest:
        raise BlockError("the end marker line comes before the begin marker line in the shared Caddyfile")
    _, tail = rest.split(end, 1)
    # Only the newline that ends the marker line is dropped, so the neighbour's text keeps every byte.
    return head + new_block + tail.removeprefix("\n")


def main(argv: list[str]) -> int:
    """Reads the shared Caddyfile from standard input and prints it with the new block."""
    parser = argparse.ArgumentParser(description="Writes the Veyra block into the shared Caddyfile.")
    parser.add_argument("begin", help="the begin marker line")
    parser.add_argument("end", help="the end marker line")
    args = parser.parse_args(argv)
    try:
        new_block = render_block(
            BLOCK_FILE.read_text(encoding="utf-8"),
            {name: path.read_text(encoding="utf-8") for name, path in PAGE_FILES.items()},
            os.environ.get("VEYRA_PROXY_KEY", ""),
        )
        current = sys.stdin.buffer.read().decode("utf-8")
        merged = merge_block(current, new_block, args.begin, args.end)
    except (BlockError, OSError, UnicodeDecodeError) as error:
        print(f"veyra_caddy_block: {error}", file=sys.stderr)
        return 1
    # Bytes, so that the output is UTF-8 whatever the console encoding is.
    sys.stdout.buffer.write(merged.encode("utf-8"))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
