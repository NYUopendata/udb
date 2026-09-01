#!/usr/bin/env python3
from __future__ import annotations

import argparse
import re
from pathlib import Path


MAIN_TABLE = "SIRD_INSTITUTIONAL_EVALUATION"
MAIN_DOCUMENT = "sird_institutional_evaluation.md"
LOG_TABLE = "sird_institutional_evaluation_log"


class SchemaRenderError(ValueError):
    pass


def extract_main_create_table(erd_tables_dir: Path) -> str:
    path = erd_tables_dir / MAIN_DOCUMENT
    if not path.exists():
        raise SchemaRenderError(f"ERD table document not found: {path}")

    text = path.read_text(encoding="utf-8")
    pattern = r"```sql\s*(CREATE TABLE\s+\[dbo\]\.\[SIRD_INSTITUTIONAL_EVALUATION\]\s*\(.*?\);\s*)```"
    match = re.search(pattern, text, re.S | re.I)
    if match is None:
        raise SchemaRenderError(f"CREATE TABLE block for {MAIN_TABLE} not found in {path}")
    return match.group(1).replace("\r\n", "\n").strip()


def extract_log_create_table(log_authority_path: Path) -> str:
    if not log_authority_path.exists():
        raise SchemaRenderError(f"log authority document not found: {log_authority_path}")

    text = log_authority_path.read_text(encoding="utf-8")
    pattern = (
        r"CREATE TABLE\s+(?:\[?dbo\]?\.)?\[?sird_institutional_evaluation_log\]?\s*"
        r"\(.*?\)\s*;"
    )
    match = re.search(pattern, text, re.S | re.I)
    if match is None:
        raise SchemaRenderError(f"CREATE TABLE block for {LOG_TABLE} not found in {log_authority_path}")
    return match.group(0).replace("\r\n", "\n").strip()


def render_drop(table_name: str) -> str:
    return (
        f"IF OBJECT_ID(N'dbo.{table_name}', N'U') IS NOT NULL\n"
        "BEGIN\n"
        f"    DROP TABLE [dbo].[{table_name}];\n"
        "END;\n"
        "GO"
    )


def render_schema(erd_tables_dir: Path, log_authority_path: Path) -> str:
    main_create = extract_main_create_table(erd_tables_dir)
    log_create = extract_log_create_table(log_authority_path)
    return "\n".join(
        [
            "USE [$(DB_NAME)];",
            "GO",
            "",
            "SET NOCOUNT ON;",
            "GO",
            "",
            "-- SIRD_INSTITUTIONAL_EVALUATION is generated from the HEIP ERD CREATE TABLE block.",
            "-- sird_institutional_evaluation_log is generated from the governed 20260113 database patch.",
            "-- Do not hand-maintain either table shape in the Docker bootstrap.",
            "",
            render_drop(LOG_TABLE),
            "",
            render_drop(MAIN_TABLE),
            "",
            main_create,
            "GO",
            "",
            log_create,
            "GO",
            "",
        ]
    )


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(
        description="Render institutional-evaluation MSSQL schema from governed repository authorities."
    )
    parser.add_argument("--erd-tables-dir", required=True, type=Path)
    parser.add_argument("--log-authority", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args(argv)

    sql = render_schema(args.erd_tables_dir, args.log_authority)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(sql, encoding="utf-8")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
