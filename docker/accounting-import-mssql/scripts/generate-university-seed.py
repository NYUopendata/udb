#!/usr/bin/env python3
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path


TOOLS_DIR = Path(__file__).resolve().parents[3] / "src" / "cli" / "tools" / "acceptance"
sys.path.insert(0, str(TOOLS_DIR))

from acceptance_db.university_seed import write_seed_outputs  # noqa: E402


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--source-dir", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--report", required=True)
    args = parser.parse_args()

    source_dir = Path(args.source_dir).expanduser().resolve()
    output_path = Path(args.output)
    report_path = Path(args.report)

    report = write_seed_outputs(source_dir, output_path, report_path)
    print(
        json.dumps(
            {
                "schema": "ipweb.accounting.test-db.seed-generation-result.v1",
                "output": str(output_path),
                "report": str(report_path),
                "selected_row_count": report["selected_row_count"],
                "conflict_count": report["conflict_count"],
            },
            ensure_ascii=False,
        )
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())
