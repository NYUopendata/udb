#!/usr/bin/env python3
"""CLI wrapper for student Excel normalization."""

from __future__ import annotations

import sys

from student_normalization import main


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
