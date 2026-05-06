#!/usr/bin/env python3
from __future__ import annotations

import argparse
import re
from pathlib import Path


BASE_TABLES = [
    "SSYS_COMBOBOX_LIST",
    "SYS_B_UNIVERSITY",
]

VIEW_PROJECTION_TABLE = "OPENDATA_B_SBRD_UNIVERSITY_MTL"


class SchemaRenderError(ValueError):
    pass


def extract_create_table(erd_tables_dir: Path, table_name: str) -> str:
    path = erd_tables_dir / f"{table_name}.md"
    if not path.exists():
        raise SchemaRenderError(f"ERD table document not found: {path}")

    text = path.read_text(encoding="utf-8")
    match = re.search(r"```sql\s*(CREATE TABLE\s+\[dbo\]\.\[[^\]]+\]\s*\(.*?\);\s*)```", text, re.S | re.I)
    if match is None:
        raise SchemaRenderError(f"CREATE TABLE block not found in {path}")

    sql = match.group(1).replace("\r\n", "\n").strip()
    expected = f"CREATE TABLE [dbo].[{table_name}]"
    if not sql.upper().startswith(expected.upper()):
        raise SchemaRenderError(f"CREATE TABLE block in {path} does not target {table_name}")
    return sql


def extract_view_projection_columns(erd_views_dir: Path, view_name: str) -> list[tuple[str, str]]:
    path = erd_views_dir / f"{view_name}.md"
    if not path.exists():
        raise SchemaRenderError(f"ERD view document not found: {path}")

    text = path.read_text(encoding="utf-8")
    match = re.search(r"erDiagram\s+.*?\{\s*(.*?)\s*\}", text, re.S)
    if match is None:
        raise SchemaRenderError(f"View schema block not found in {path}")

    columns: list[tuple[str, str]] = []
    for raw_line in match.group(1).splitlines():
        parts = raw_line.strip().split()
        if len(parts) < 2:
            continue
        sql_type = map_mermaid_type(parts[0], path)
        columns.append((parts[1], sql_type))

    if not columns:
        raise SchemaRenderError(f"No columns found in view schema block: {path}")
    return columns


def map_mermaid_type(raw_type: str, path: Path) -> str:
    varchar_match = re.fullmatch(r"(n?varchar)_(\d+)", raw_type, re.I)
    if varchar_match:
        family = varchar_match.group(1).upper()
        length = varchar_match.group(2)
        return f"{family}({length})"

    if raw_type.lower() == "int":
        return "INT"

    raise SchemaRenderError(f"Unsupported mermaid column type {raw_type!r} in {path}")


def render_drop(table_name: str) -> str:
    return (
        f"IF OBJECT_ID(N'dbo.{table_name}', N'U') IS NOT NULL\n"
        "BEGIN\n"
        f"    DROP TABLE [dbo].[{table_name}];\n"
        "END;\n"
        "GO\n"
    )


def render_view_projection_table(erd_views_dir: Path) -> str:
    columns = extract_view_projection_columns(erd_views_dir, VIEW_PROJECTION_TABLE)
    lines = [
        f"CREATE TABLE [dbo].[{VIEW_PROJECTION_TABLE}] (",
        *[
            f"    [{column_name}] {sql_type} NOT NULL{',' if index < len(columns) - 1 else ''}"
            for index, (column_name, sql_type) in enumerate(columns)
        ],
        ");",
    ]
    return "\n".join(lines)


def render_schema(erd_tables_dir: Path, erd_views_dir: Path) -> str:
    creates = {table: extract_create_table(erd_tables_dir, table) for table in BASE_TABLES}
    view_projection = render_view_projection_table(erd_views_dir)

    parts: list[str] = [
        "USE [$(DB_NAME)];",
        "GO",
        "",
        "SET NOCOUNT ON;",
        "GO",
        "",
        "-- Generated from Docs/ERD/HEIP_114_PRODUCTION.",
        "-- Base table DDL is copied from tables/*.md CREATE TABLE blocks.",
        "-- OPENDATA_B_SBRD_UNIVERSITY_MTL is a HEIP view; this container uses a table projection derived from the view schema for local lookup seeding.",
        "",
    ]

    for table in [VIEW_PROJECTION_TABLE, *reversed(BASE_TABLES)]:
        parts.append(render_drop(table).rstrip())
        parts.append("")

    for table in BASE_TABLES:
        parts.append(creates[table])
        parts.append("GO")
        parts.append("")

    parts.append(view_projection)
    parts.append("GO")
    parts.append("")
    return "\n".join(parts)


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Render queryservice MSSQL schema from ERD CREATE TABLE/view schema blocks.")
    parser.add_argument("--erd-tables-dir", required=True, type=Path)
    parser.add_argument("--erd-views-dir", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args(argv)

    sql = render_schema(args.erd_tables_dir, args.erd_views_dir)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(sql, encoding="utf-8")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
