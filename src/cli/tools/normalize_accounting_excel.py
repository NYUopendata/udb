#!/usr/bin/env python3
"""CLI wrapper for accounting Excel normalization.

The package public surface is `accounting_normalization.main`. Implementation
details stay in internal `_*.py` modules under `accounting_normalization`.
"""

from __future__ import annotations

import sys

from accounting_normalization import main


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
