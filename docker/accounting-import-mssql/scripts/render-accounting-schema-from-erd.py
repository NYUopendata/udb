#!/usr/bin/env python3
from __future__ import annotations

import argparse
import re
from pathlib import Path


ACCOUNTING_TABLES = [
    "SYS_SEQ",
    "ACCOUNTING_CASH_FLOWS_STATEMENT",
    "ACCOUNTING_TUITIONS_FEES_INCOME",
    "ACCOUNTING_BALANCE_SHEET",
    "ACCOUNTING_WEB_ADDRESS",
    "ACCOUNTING_RELATED_RATIO",
    "ACCOUNTING_FINANCIAL_SITUATION",
    "ACCOUNTING_PRIVATE_ALL_INCOMES",
    "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE",
    "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE",
    "ACCOUNTING_BALANCE_OF_PAYMENTS",
    "ACCOUNTING_FINANCIAL_RATIO",
    "ACCOUNTING_FINANCIAL_MONITORING_INDICATOR",
]

LOG_TABLE = "ACCOUNTING_FINANCIAL_SITUATION_LOG"
LOG_SOURCE_DOCUMENT = "ACCOUNTING_FINANCIAL_SITUATION"


class SchemaRenderError(ValueError):
    pass


def extract_create_table(erd_tables_dir: Path, table_name: str) -> str:
    path = erd_tables_dir / f"{table_name}.md"
    if not path.exists():
        raise SchemaRenderError(f"ERD table document not found: {path}")

    return extract_create_table_from_path(path, table_name)


def extract_create_table_from_document(erd_tables_dir: Path, document_name: str, table_name: str) -> str:
    path = erd_tables_dir / f"{document_name}.md"
    if not path.exists():
        raise SchemaRenderError(f"ERD table document not found: {path}")

    return extract_create_table_from_path(path, table_name)


def extract_create_table_from_path(path: Path, table_name: str) -> str:
    text = path.read_text(encoding="utf-8")
    expected = f"CREATE TABLE [dbo].[{table_name}]"
    create_table_pattern = r"```sql\s*(CREATE TABLE\s+\[dbo\]\.\[[^\]]+\]\s*\(.*?\);\s*)```"

    for match in re.finditer(create_table_pattern, text, re.S | re.I):
        sql = match.group(1).replace("\r\n", "\n").strip()
        if sql.upper().startswith(expected.upper()):
            return sql

    raise SchemaRenderError(f"CREATE TABLE block for {table_name} not found in {path}")


def render_drop(table_name: str) -> str:
    return (
        f"IF OBJECT_ID(N'dbo.{table_name}', N'U') IS NOT NULL\n"
        "BEGIN\n"
        f"    DROP TABLE [dbo].[{table_name}];\n"
        "END;\n"
        "GO\n"
    )


def render_schema(erd_tables_dir: Path) -> str:
    creates = {table: extract_create_table(erd_tables_dir, table) for table in ACCOUNTING_TABLES}
    log_create = extract_create_table_from_document(erd_tables_dir, LOG_SOURCE_DOCUMENT, LOG_TABLE)

    parts: list[str] = [
        "USE [$(DB_NAME)];",
        "GO",
        "",
        "SET NOCOUNT ON;",
        "GO",
        "",
        "-- Generated from Docs/ERD/HEIP_114_PRODUCTION/tables.",
        "-- Do not hand-maintain accounting table DDL in this container.",
        "",
    ]

    for table in [LOG_TABLE, *reversed(ACCOUNTING_TABLES)]:
        parts.append(render_drop(table).rstrip())
        parts.append("")

    for table in ACCOUNTING_TABLES:
        parts.append(creates[table])
        parts.append("GO")
        parts.append("")

    parts.append("-- ACCOUNTING_FINANCIAL_SITUATION_LOG is sourced from ACCOUNTING_FINANCIAL_SITUATION.md.")
    parts.append(log_create)
    parts.append("GO")
    parts.append("")
    return "\n".join(parts)


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Render accounting MSSQL schema from ERD CREATE TABLE blocks.")
    parser.add_argument("--erd-tables-dir", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args(argv)

    sql = render_schema(args.erd_tables_dir)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(sql, encoding="utf-8")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
