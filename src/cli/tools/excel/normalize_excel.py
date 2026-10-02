#!/usr/bin/env python3
"""Normalize Excel using the contract selected by the JSON config schema."""

from __future__ import annotations

import sys

from workbook_normalization import main


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
