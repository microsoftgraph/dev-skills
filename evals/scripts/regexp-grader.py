#!/usr/bin/env python3
"""Return true if one or more regexes match content across files from a glob.

Usage:
    python evals/scripts/regexp-grader.py "**/kiota-lock.json" \
            "https://aka\\.ms/graph/v1\\.0/openapi\\.yaml" "/users"

Exit codes:
    0: All regexes were found in at least one matched file
    1: One or more regexes were not found in any matched file
  2: Invalid usage or regex
"""

from __future__ import annotations

import argparse
import glob
import os
import re
import sys
from pathlib import Path


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description=(
            "Return true if all provided regular expressions match the content of "
            "at least one file resolved by a glob pattern."
        )
    )
    parser.add_argument("file_glob", help="Glob pattern for files to inspect")
    parser.add_argument(
        "regexes",
        nargs="+",
        help="One or more regular expressions to search in file contents",
    )
    parser.add_argument(
        "--root",
        default=os.environ.get("WAZA_WORKSPACE_DIR", "."),
        help=(
            "Root directory used to resolve file_glob "
            "(default: WAZA_WORKSPACE_DIR when set, otherwise current directory)"
        ),
    )
    parser.add_argument(
        "--ignore-case",
        action="store_true",
        help="Use case-insensitive regex matching",
    )
    return parser.parse_args()


def main() -> int:
    args = parse_args()

    root = Path(args.root).resolve()
    pattern = str(root / args.file_glob)

    flags = re.IGNORECASE if args.ignore_case else 0
    compiled_regexes: list[tuple[str, re.Pattern[str]]] = []
    for regex in args.regexes:
        try:
            compiled_regexes.append((regex, re.compile(regex, flags)))
        except re.error as ex:
            print(f"error: invalid regex '{regex}': {ex}", file=sys.stderr)
            return 2

    matches = glob.glob(pattern, recursive=True)
    files = [Path(p) for p in matches if Path(p).is_file()]

    found = {regex: False for regex, _ in compiled_regexes}

    for file_path in files:
        try:
            content = file_path.read_text(encoding="utf-8", errors="replace")
        except OSError as ex:
            print(f"warning: could not read {file_path}: {ex}", file=sys.stderr)
            continue

        for regex, compiled in compiled_regexes:
            if not found[regex] and compiled.search(content):
                found[regex] = True

        if all(found.values()):
            found_list = [regex for regex, is_found in found.items() if is_found]
            print(f"found regexes: {found_list}", file=sys.stderr)
            print("true")
            return 0

    found_list = [regex for regex, is_found in found.items() if is_found]
    missing = [regex for regex, is_found in found.items() if not is_found]
    if found_list:
        print(f"found regexes: {found_list}", file=sys.stderr)
    if missing:
        print(f"missing regexes: {missing}", file=sys.stderr)
    print("false")
    return 1


if __name__ == "__main__":
    raise SystemExit(main())
