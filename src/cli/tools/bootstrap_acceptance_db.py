#!/usr/bin/env python3
"""Render shared MSSQL acceptance DB bootstrap artifacts from contracts."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import re
import stat
import subprocess
import sys
from dataclasses import dataclass
from pathlib import Path
from typing import Any

from acceptance_db import university_seed

try:
    import yaml
except ImportError as exc:  # pragma: no cover - exercised only in missing dependency environments.
    raise SystemExit("PyYAML is required. Install pyyaml before running bootstrap_acceptance_db.py.") from exc


SCHEMA = "ipweb.acceptance-db.bootstrap-render.v1"
TOOL_VERSION = "1.0.0"
DEFAULT_SHARED_CONTRACT = "src/cli/docs/contracts/shared-acceptance-db-bootstrap.contract.yaml"

DEFAULT_SYSTEM_DET_ROW = {
    "SYSTEM_DET_KEY": "SYSDET000001",
    "SYSTEM_DET_SERIAL_KEY": "1",
    "SCHOOL_SYSTEM": "BASELINE",
    "SYSTEM_NAME": "Acceptance Baseline",
    "SYSTEM_TYPE": "BASELINE",
    "DATA_ID": "BASELINE",
    "ACTIVE": "Y",
    "TRX_DATE": "CONVERT(varchar(19), sysdatetime(), 120)",
    "TRX_USER_KEY": "Robot",
    "TRX_USER_SERIAL_KEY": "1",
    "UNIVERSITY_TYPE": None,
    "DNS": None,
    "LV": None,
    "BASE_DATA_CODE": None,
}


@dataclass(frozen=True)
class PeriodSeed:
    year: int
    semester: int
    period_key: str


@dataclass(frozen=True)
class SqlArtifact:
    name: str
    path: Path


class BootstrapRenderError(ValueError):
    pass


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Render shared MSSQL acceptance DB bootstrap artifacts.")
    subparsers = parser.add_subparsers(dest="command", required=True)

    render_parser = subparsers.add_parser("render", help="Render bootstrap SQL and optional CLI local settings.")
    render_parser.add_argument("--shared-contract", type=Path, default=Path(DEFAULT_SHARED_CONTRACT))
    render_parser.add_argument("--slice-contract", type=Path, help="Optional report slice contract with acceptance_db dependencies.")
    render_parser.add_argument("--output-dir", required=True, type=Path)
    render_parser.add_argument("--database", required=True, help="Database name for generated connection strings and summary.")
    render_parser.add_argument("--university-source-dir", required=True, type=Path, help="Directory containing source XLSX files with 學校清單 sheet.")
    render_parser.add_argument(
        "--period",
        action="append",
        default=[],
        metavar="YEAR/SEMESTER=PERIOD_KEY",
        help="Period seed row. Example: 114/1=PERIOD-114-1. Repeat for multiple periods.",
    )
    render_parser.add_argument("--target-table", action="append", default=[], help="Extra target raw table name not listed in slice contract.")
    render_parser.add_argument("--connection-string-output", type=Path, help="Optional appsettings.local.json output path.")
    render_parser.add_argument("--mssql-port", default="14334", help="Host MSSQL port used in optional connection string output.")
    render_parser.add_argument("--credential-env", default="IPWEB_MSSQL_CREDENTIAL", help="Environment variable containing the local MSSQL credential.")
    render_parser.set_defaults(func=render_command)

    args = parser.parse_args(argv)
    try:
        result = args.func(args)
    except (BootstrapRenderError, ValueError, OSError, subprocess.CalledProcessError) as exc:
        error = {
            "schema": SCHEMA,
            "success": False,
            "error": str(exc),
        }
        print(json.dumps(error, ensure_ascii=False, indent=2, sort_keys=True))
        return 2

    print(json.dumps(result, ensure_ascii=False, indent=2, sort_keys=True))
    return 0 if result["success"] else 2


def render_command(args: argparse.Namespace) -> dict[str, Any]:
    repo_root = find_repo_root(Path(__file__).resolve())
    shared_contract_path = resolve_input_path(repo_root, args.shared_contract)
    shared_contract = load_yaml(shared_contract_path)
    slice_contract_path = resolve_input_path(repo_root, args.slice_contract) if args.slice_contract else None
    slice_contract = load_yaml(slice_contract_path) if slice_contract_path else {}
    periods = [parse_period_seed(value) for value in args.period]
    if not periods:
        raise BootstrapRenderError("At least one --period YEAR/SEMESTER=PERIOD_KEY seed is required.")

    output_dir = args.output_dir.expanduser().resolve()
    output_dir.mkdir(parents=True, exist_ok=True)

    baseline_entries = required_baseline_entries(shared_contract)
    combobox_seed_rows = seed_policy_rows(baseline_entries, "SSYS_COMBOBOX_LIST")
    system_det_seed_rows = [
        *seed_policy_rows(baseline_entries, "SYS_SYSTEM_DET"),
        *slice_system_det_seed_rows(slice_contract),
    ]
    university_key_prefix = read_university_key_prefix(slice_contract)
    target_entries = target_dependency_entries(slice_contract)
    extra_targets = [
        {
            "object_name": table,
            "object_role": "target_report_raw_table",
            "ddl_source": find_erd_table_path(repo_root, table),
        }
        for table in args.target_table
    ]
    target_entries.extend(extra_targets)
    if not target_entries:
        raise BootstrapRenderError("No target report raw tables were provided by --slice-contract or --target-table.")

    ddl_by_table: dict[str, str] = {}
    source_paths: dict[str, Path] = {}
    view_projection_tables: set[str] = set()

    for entry in [*baseline_entries, *target_entries]:
        table_name = require_string(entry, "table" if "table" in entry else "object_name")
        ddl_source = require_string(entry, "ddl_source")
        source_path = resolve_input_path(repo_root, Path(ddl_source))
        source_paths[table_name] = source_path
        if entry.get("local_shape") == "projection_table" or "/views/" in ddl_source.replace("\\", "/"):
            ddl_by_table[table_name] = render_view_projection_table(source_path, table_name)
            view_projection_tables.add(table_name)
        else:
            ddl_by_table[table_name] = extract_create_table(source_path, table_name)

    university_source_dir = args.university_source_dir.expanduser().resolve()
    university_rows, university_report = university_seed.build_seed(
        university_source_dir,
        report_schema="ipweb.acceptance-db.university-seed-report.v1",
    )
    if not university_rows:
        raise BootstrapRenderError(f"No school rows were selected from {university_source_dir}.")

    validate_seed_coverage(ddl_by_table, periods, university_rows)

    baseline_table_names = [require_string(entry, "table") for entry in baseline_entries]
    target_table_names = [require_string(entry, "object_name") for entry in target_entries]

    artifacts = [
        write_artifact(output_dir, "00-create-database.sql", render_create_database_sql()),
        write_artifact(output_dir, "01-shared-reference-schema.sql", render_schema_sql(baseline_table_names, ddl_by_table, "Shared acceptance DB baseline schema.")),
        write_artifact(output_dir, "02-slice-target-schema.sql", render_schema_sql(target_table_names, ddl_by_table, "Slice target raw table schema.")),
        write_artifact(
            output_dir,
            "03-reference-seed.sql",
            render_reference_seed_sql(
                periods,
                university_rows,
                combobox_seed_rows,
                system_det_seed_rows,
                university_key_prefix,
            ),
        ),
        write_artifact(output_dir, "04-reset-target-tables.sql", render_reset_sql(target_table_names)),
        write_artifact(output_dir, "90-verify-bootstrap.sql", render_verify_sql(baseline_table_names, target_table_names, periods, slice_contract)),
    ]

    connection_record = None
    if args.connection_string_output:
        connection_artifact = write_connection_override(
            args.connection_string_output.expanduser(),
            args.database,
            args.mssql_port,
            args.credential_env,
        )
        connection_record = secret_artifact_record(connection_artifact)

    summary = {
        "schema": SCHEMA,
        "success": True,
        "toolVersion": TOOL_VERSION,
        "provider": "mssql",
        "database": args.database,
        "gitRev": git_rev(repo_root),
        "contracts": {
            "shared": file_record(shared_contract_path),
            "slice": file_record(slice_contract_path) if slice_contract_path else None,
        },
        "baselineTables": baseline_table_names,
        "targetTables": target_table_names,
        "viewProjectionTables": sorted(view_projection_tables),
        "periodSeeds": [
            {"year": period.year, "semester": period.semester, "periodKey": period.period_key}
            for period in periods
        ],
        "universityKeyPrefix": university_key_prefix,
        "universitySeed": {
            **university_report,
            "source_files": [file_record(path) for path in sorted(university_source_dir.glob("*.xlsx"), key=lambda path: (path.stat().st_mtime_ns, path.name))],
        },
        "ddlSources": {
            table_name: file_record(path)
            for table_name, path in sorted(source_paths.items())
        },
        "artifacts": {
            artifact.name: artifact_record(artifact)
            for artifact in artifacts
        },
        "localConnectionOverride": connection_record,
    }
    write_artifact(output_dir, "bootstrap-summary.json", json.dumps(summary, ensure_ascii=False, indent=2, sort_keys=True) + "\n")
    summary["artifacts"]["bootstrap-summary.json"] = artifact_record(SqlArtifact("bootstrap-summary.json", output_dir / "bootstrap-summary.json"))
    return summary


def find_repo_root(start: Path) -> Path:
    for candidate in [start, *start.parents]:
        if (candidate / ".git").exists() and (candidate / "src/cli/docs/contracts").exists():
            return candidate
    raise BootstrapRenderError(f"Cannot locate repository root from {start}")


def resolve_input_path(repo_root: Path, path: Path | None) -> Path:
    if path is None:
        raise BootstrapRenderError("Path is required.")
    resolved = path.expanduser()
    if not resolved.is_absolute():
        resolved = repo_root / resolved
    resolved = resolved.resolve()
    if not resolved.exists():
        raise BootstrapRenderError(f"Path not found: {resolved}")
    return resolved


def load_yaml(path: Path) -> dict[str, Any]:
    with path.open(encoding="utf-8") as handle:
        document = yaml.safe_load(handle)
    if not isinstance(document, dict):
        raise BootstrapRenderError(f"YAML document must be an object: {path}")
    return document


def required_baseline_entries(contract: dict[str, Any]) -> list[dict[str, Any]]:
    baseline = contract.get("shared_reference_baseline")
    if not isinstance(baseline, dict):
        raise BootstrapRenderError("shared contract is missing shared_reference_baseline.")
    entries = baseline.get("required_tables")
    if not isinstance(entries, list) or not entries:
        raise BootstrapRenderError("shared_reference_baseline.required_tables must be a non-empty list.")
    return [entry for entry in entries if isinstance(entry, dict)]


def target_dependency_entries(contract: dict[str, Any]) -> list[dict[str, Any]]:
    acceptance_db = contract.get("acceptance_db") if isinstance(contract, dict) else None
    if not isinstance(acceptance_db, dict):
        return []
    dependencies = acceptance_db.get("actual_callsite_dependencies")
    if not isinstance(dependencies, list):
        return []
    return [
        dependency
        for dependency in dependencies
        if isinstance(dependency, dict) and dependency.get("object_role") == "target_report_raw_table"
    ]


def read_university_key_prefix(contract: dict[str, Any]) -> str:
    acceptance_db = contract.get("acceptance_db") if isinstance(contract, dict) else None
    if not isinstance(acceptance_db, dict):
        return "UT-"
    value = acceptance_db.get("university_key_prefix")
    if value is None:
        return "UT-"
    if not isinstance(value, str) or not re.fullmatch(r"[A-Za-z0-9_-]{1,12}-?", value):
        raise BootstrapRenderError("acceptance_db.university_key_prefix must be a short literal prefix.")
    return value


def slice_system_det_seed_rows(contract: dict[str, Any]) -> list[dict[str, Any]]:
    acceptance_db = contract.get("acceptance_db") if isinstance(contract, dict) else None
    if not isinstance(acceptance_db, dict):
        return []
    overrides = acceptance_db.get("reference_seed_overrides")
    if overrides is None:
        return []
    if not isinstance(overrides, dict):
        raise BootstrapRenderError("acceptance_db.reference_seed_overrides must be an object when provided.")
    rows = overrides.get("system_det_rows")
    if rows is None:
        return []
    if not isinstance(rows, list) or not all(isinstance(row, dict) for row in rows):
        raise BootstrapRenderError("acceptance_db.reference_seed_overrides.system_det_rows must be a list of objects.")
    return rows


def seed_policy_rows(baseline_entries: list[dict[str, Any]], table_name: str) -> list[dict[str, Any]]:
    for entry in baseline_entries:
        if entry.get("table") != table_name:
            continue
        seed_policy = entry.get("seed_policy")
        if not isinstance(seed_policy, dict):
            raise BootstrapRenderError(f"{table_name} seed_policy must be an object with rows.")
        rows = seed_policy.get("rows")
        if not isinstance(rows, list) or not rows:
            raise BootstrapRenderError(f"{table_name} seed_policy.rows must be a non-empty list.")
        if not all(isinstance(row, dict) for row in rows):
            raise BootstrapRenderError(f"{table_name} seed_policy.rows must contain objects.")
        return rows
    raise BootstrapRenderError(f"{table_name} is missing from shared baseline entries.")


def require_string(mapping: dict[str, Any], key: str) -> str:
    value = mapping.get(key)
    if not isinstance(value, str) or not value.strip():
        raise BootstrapRenderError(f"Missing required string field {key}: {mapping}")
    return value.strip()


def find_erd_table_path(repo_root: Path, table_name: str) -> str:
    matches = sorted((repo_root / "Docs/ERD").glob(f"**/tables/{table_name}.md"))
    if not matches:
        matches = sorted((repo_root / "Docs/ERD").glob(f"**/tables/{table_name.lower()}.md"))
    if not matches:
        raise BootstrapRenderError(f"Cannot infer ERD path for target table {table_name}; add it to the slice contract.")
    return str(matches[0].relative_to(repo_root))


def extract_create_table(path: Path, table_name: str) -> str:
    text = path.read_text(encoding="utf-8")
    expected = f"CREATE TABLE [dbo].[{table_name}]"
    create_table_pattern = r"```sql\s*(CREATE TABLE\s+\[dbo\]\.\[[^\]]+\]\s*\(.*?\);\s*)```"

    for match in re.finditer(create_table_pattern, text, re.S | re.I):
        sql = match.group(1).replace("\r\n", "\n").strip()
        if sql.upper().startswith(expected.upper()):
            return sql

    raise BootstrapRenderError(f"CREATE TABLE block for {table_name} not found in {path}")


def render_view_projection_table(path: Path, table_name: str) -> str:
    columns = extract_view_projection_columns(path, table_name)
    lines = [
        f"CREATE TABLE [dbo].[{table_name}] (",
        *[
            f"    [{column_name}] {sql_type} NOT NULL{',' if index < len(columns) - 1 else ''}"
            for index, (column_name, sql_type) in enumerate(columns)
        ],
        ");",
    ]
    return "\n".join(lines)


def extract_view_projection_columns(path: Path, table_name: str) -> list[tuple[str, str]]:
    text = path.read_text(encoding="utf-8")
    match = re.search(r"erDiagram\s+.*?\{\s*(.*?)\s*\}", text, re.S)
    if match is None:
        raise BootstrapRenderError(f"View schema block not found in {path}")

    columns: list[tuple[str, str]] = []
    for raw_line in match.group(1).splitlines():
        parts = raw_line.strip().split()
        if len(parts) < 2:
            continue
        columns.append((parts[1], map_mermaid_type(parts[0], path)))

    if not columns:
        raise BootstrapRenderError(f"No columns found for {table_name} in {path}")
    return columns


def map_mermaid_type(raw_type: str, path: Path) -> str:
    match = re.fullmatch(r"(n?varchar|char)_(\d+)", raw_type, re.I)
    if match:
        family = match.group(1).upper()
        length = match.group(2)
        return f"{family}({length})"

    decimal_match = re.fullmatch(r"decimal_(\d+)_(\d+)", raw_type, re.I)
    if decimal_match:
        return f"DECIMAL({decimal_match.group(1)}, {decimal_match.group(2)})"

    known = {
        "int": "INT",
        "bigint": "BIGINT",
    }
    mapped = known.get(raw_type.lower())
    if mapped:
        return mapped

    raise BootstrapRenderError(f"Unsupported mermaid column type {raw_type!r} in {path}")


def render_create_database_sql() -> str:
    return (
        "SET NOCOUNT ON;\n\n"
        "IF DB_ID(N'$(DB_NAME)') IS NULL\n"
        "BEGIN\n"
        "    DECLARE @createDatabaseSql nvarchar(max) = N'CREATE DATABASE ' + QUOTENAME(N'$(DB_NAME)') + N' COLLATE Chinese_Taiwan_Stroke_CI_AS;';\n"
        "    EXEC sys.sp_executesql @createDatabaseSql;\n"
        "END;\n"
        "GO\n\n"
        "DECLARE @setRecoverySql nvarchar(max) = N'ALTER DATABASE ' + QUOTENAME(N'$(DB_NAME)') + N' SET RECOVERY SIMPLE;';\n"
        "EXEC sys.sp_executesql @setRecoverySql;\n"
        "GO\n"
    )


def render_schema_sql(table_names: list[str], ddl_by_table: dict[str, str], header: str) -> str:
    parts: list[str] = [
        "USE [$(DB_NAME)];",
        "GO",
        "",
        "SET NOCOUNT ON;",
        "GO",
        "",
        f"-- {header}",
        "-- Generated from contract-bound ERD sources. Do not hand-maintain generated DDL.",
        "",
    ]
    for table_name in reversed(table_names):
        parts.append(render_drop(table_name).rstrip())
        parts.append("")
    for table_name in table_names:
        parts.append(ddl_by_table[table_name])
        parts.append("GO")
        parts.append("")
    return "\n".join(parts)


def render_drop(table_name: str) -> str:
    return (
        f"IF OBJECT_ID(N'dbo.{table_name}', N'U') IS NOT NULL\n"
        "BEGIN\n"
        f"    DROP TABLE [dbo].[{table_name}];\n"
        "END;\n"
        "GO\n"
    )


def render_reference_seed_sql(
    periods: list[PeriodSeed],
    university_rows: list[university_seed.SchoolRow],
    combobox_rows: list[dict[str, Any]],
    system_det_rows: list[dict[str, Any]],
    university_key_prefix: str,
) -> str:
    return (
        "USE [$(DB_NAME)];\n"
        "GO\n\n"
        "SET NOCOUNT ON;\n"
        "GO\n\n"
        "SET XACT_ABORT ON;\n"
        "BEGIN TRANSACTION;\n\n"
        "DELETE FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL;\n"
        "DELETE FROM dbo.SYS_B_UNIVERSITY;\n"
        "DELETE FROM dbo.SYS_RPT_MST;\n"
        "DELETE FROM dbo.SYS_B_PERIOD;\n"
        "DELETE FROM dbo.SYS_SYSTEM_DET;\n"
        "DELETE FROM dbo.SSYS_COMBOBOX_LIST;\n"
        "DELETE FROM dbo.SYS_SEQ;\n\n"
        f"{render_sys_seq_seed()}\n\n"
        f"{render_combobox_seed(combobox_rows)}\n\n"
        f"{render_system_det_seed(system_det_rows)}\n\n"
        f"{render_rpt_mst_seed(periods)}\n\n"
        f"{render_period_seed(periods)}\n\n"
        f"{university_seed.render_insert_rows(university_rows, university_key_prefix=university_key_prefix)}\n"
        "INSERT INTO dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL\n"
        "    (UNIVERSITY_KEY, UNIVERSITY_GROUP_KEY, BUILD_TYPE, UNIVERSITY_TYPE, STAT_UNIVERSITY_ID, UNIVERSITY_CHT_NAME, UNIVERSITY_STATE, ACTIVE, IS_OLD)\n"
        "SELECT UNIVERSITY_KEY, UNIVERSITY_KEY, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_ID, UNIVERSITY_NAME, 'Current', ACTIVE, IS_OLD\n"
        "FROM dbo.SYS_B_UNIVERSITY;\n\n"
        "COMMIT TRANSACTION;\n"
        "GO\n"
    )


def render_sys_seq_seed() -> str:
    return (
        "INSERT INTO dbo.SYS_SEQ (ID, DESCRIPTION, NOW_VALUE, START_VAL, MAX_VAL, ID_LEN)\n"
        "VALUES ('SEQ_RPT', 'Acceptance report key sequence', 0, 1, 999999999999, 12);"
    )


def render_combobox_seed(rows: list[dict[str, Any]]) -> str:
    values = []
    sorting_by_type: dict[str, int] = {}
    for index, row in enumerate(rows, start=1):
        data_type = require_string(row, "data_type")
        data_id = require_string(row, "data_id")
        data_name = require_string(row, "data_name")
        sorting_by_type[data_type] = sorting_by_type.get(data_type, 0) + 10
        values.append(
            "    ("
            + ", ".join(
                [
                    sql_literal(f"CB{index:010d}"),
                    "1",
                    sql_literal(data_type),
                    sql_literal(data_id),
                    sql_literal(data_name),
                    str(sorting_by_type[data_type]),
                    "NULL",
                    "NULL",
                    "'Y'",
                    "CONVERT(varchar(19), sysdatetime(), 120)",
                    "'Robot'",
                    "1",
                ]
            )
            + ")"
        )
    return (
        "INSERT INTO dbo.SSYS_COMBOBOX_LIST\n"
        "    (COMBOBOX_KEY, COMBOBOX_SERIAL_KEY, DATA_TYPE, DATA_ID, DATA_NAME, SORTING_CODE, DEFAULT_VALUE, RESERVE, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY)\n"
        "VALUES\n"
        + ",\n".join(values)
        + ";"
    )


def render_system_det_seed(rows: list[dict[str, Any]]) -> str:
    columns = list(DEFAULT_SYSTEM_DET_ROW.keys())
    values = []
    for row in rows:
        merged = dict(DEFAULT_SYSTEM_DET_ROW)
        for key, value in row.items():
            column_name = to_column_name(key)
            if column_name not in DEFAULT_SYSTEM_DET_ROW:
                raise BootstrapRenderError(f"Unsupported SYS_SYSTEM_DET seed field: {key}")
            merged[column_name] = value
        values.append("    (" + ", ".join(sql_value(merged[column]) for column in columns) + ")")
    return (
        "INSERT INTO dbo.SYS_SYSTEM_DET\n"
        f"    ({', '.join(columns)})\n"
        "VALUES\n"
        + ",\n".join(values)
        + ";"
    )


def render_period_seed(periods: list[PeriodSeed]) -> str:
    values = []
    for index, period in enumerate(periods, start=1):
        values.append(
            "    ("
            + ", ".join(
                [
                    sql_literal(period.period_key),
                    str(index),
                    str(period.year),
                    str(period.semester),
                    "'Y'",
                    "CONVERT(varchar(19), sysdatetime(), 120)",
                    "'Robot'",
                    "1",
                    str(index),
                ]
            )
            + ")"
        )
    return (
        "INSERT INTO dbo.SYS_B_PERIOD\n"
        "    (PERIOD_KEY, PERIOD_SERIAL_KEY, YEAR, SEMESTER, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY, RPT_SEQ)\n"
        "VALUES\n"
        + ",\n".join(values)
        + ";"
    )


def render_rpt_mst_seed(periods: list[PeriodSeed]) -> str:
    values = []
    for index, period in enumerate(periods, start=1):
        values.append(
            "    ("
            + ", ".join(
                [
                    sql_literal(period.period_key),
                    str(index),
                    str(period.year),
                    str(period.semester),
                    "'Y'",
                    "CONVERT(varchar(19), sysdatetime(), 120)",
                    "'Robot'",
                    "1",
                ]
            )
            + ")"
        )
    return (
        "INSERT INTO dbo.SYS_RPT_MST\n"
        "    (RPT_MST_KEY, RPT_MST_SERIAL_KEY, YEAR, SEMESTER, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY)\n"
        "VALUES\n"
        + ",\n".join(values)
        + ";"
    )


def render_reset_sql(target_table_names: list[str]) -> str:
    deletes = "\n".join(f"DELETE FROM dbo.[{table_name}];" for table_name in reversed(target_table_names))
    return (
        "USE [$(DB_NAME)];\n"
        "GO\n\n"
        "SET NOCOUNT ON;\n"
        "GO\n\n"
        "SET XACT_ABORT ON;\n"
        "BEGIN TRANSACTION;\n\n"
        f"{deletes}\n"
        "UPDATE dbo.SYS_SEQ SET NOW_VALUE = 0 WHERE ID = 'SEQ_RPT';\n\n"
        "COMMIT TRANSACTION;\n"
        "GO\n"
    )


def render_verify_sql(
    baseline_table_names: list[str],
    target_table_names: list[str],
    periods: list[PeriodSeed],
    slice_contract: dict[str, Any],
) -> str:
    expected_tables = [*baseline_table_names, *target_table_names]
    table_values = ",\n".join(f"    (N'{table_name}')" for table_name in expected_tables)
    target_empty_checks = "\n".join(
        f"IF EXISTS (SELECT 1 FROM dbo.[{table_name}]) THROW 51200, '{table_name} is not empty.', 1;"
        for table_name in target_table_names
    )
    period_checks = "\n".join(
        "IF NOT EXISTS (SELECT 1 FROM dbo.SYS_B_PERIOD "
        f"WHERE YEAR = {period.year} AND SEMESTER = {period.semester} AND PERIOD_KEY = '{period.period_key}') "
        f"THROW 51120, 'SYS_B_PERIOD missing {period.year}/{period.semester}.', 1;"
        for period in periods
    )
    rpt_mst_checks = "\n".join(
        "IF NOT EXISTS (SELECT 1 FROM dbo.SYS_RPT_MST "
        f"WHERE YEAR = {period.year} AND SEMESTER = {period.semester} AND RPT_MST_KEY = '{period.period_key}') "
        f"THROW 51121, 'SYS_RPT_MST missing {period.year}/{period.semester}.', 1;"
        for period in periods
    )
    lookup_smoke = render_lookup_smoke(slice_contract, periods)
    return (
        "USE [$(DB_NAME)];\n"
        "GO\n\n"
        "SET NOCOUNT ON;\n"
        "GO\n\n"
        "DECLARE @expectedTables TABLE (TABLE_NAME sysname NOT NULL);\n\n"
        "INSERT INTO @expectedTables (TABLE_NAME)\n"
        "VALUES\n"
        f"{table_values};\n\n"
        "DECLARE @missingTables nvarchar(max);\n"
        "SELECT @missingTables = STRING_AGG(TABLE_NAME, N',')\n"
        "FROM @expectedTables\n"
        "WHERE OBJECT_ID(N'dbo.' + QUOTENAME(TABLE_NAME), N'U') IS NULL;\n\n"
        "IF @missingTables IS NOT NULL\n"
        "BEGIN\n"
        "    THROW 51000, @missingTables, 1;\n"
        "END;\n\n"
        "IF NOT EXISTS (SELECT 1 FROM dbo.SYS_SEQ WHERE ID = 'SEQ_RPT' AND NOW_VALUE = 0) THROW 51100, 'SYS_SEQ SEQ_RPT seed is missing or not reset.', 1;\n"
        "IF NOT EXISTS (SELECT 1 FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'build_type' AND ACTIVE = 'Y') THROW 51101, 'SSYS_COMBOBOX_LIST build_type seed is missing.', 1;\n"
        "IF NOT EXISTS (SELECT 1 FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'university_type' AND ACTIVE = 'Y') THROW 51102, 'SSYS_COMBOBOX_LIST university_type seed is missing.', 1;\n"
        "IF NOT EXISTS (SELECT 1 FROM dbo.SYS_SYSTEM_DET WHERE ACTIVE = 'Y') THROW 51103, 'SYS_SYSTEM_DET baseline seed is missing.', 1;\n"
        "IF NOT EXISTS (SELECT 1 FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE = 'Y') THROW 51104, 'SYS_B_UNIVERSITY active seed is missing.', 1;\n"
        "IF NOT EXISTS (SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL WHERE ACTIVE = 'Y') THROW 51105, 'OPENDATA_B_SBRD_UNIVERSITY_MTL projection seed is missing.', 1;\n"
        "IF NOT EXISTS (SELECT 1 FROM dbo.SYS_RPT_MST WHERE ACTIVE = 'Y') THROW 51106, 'SYS_RPT_MST active seed is missing.', 1;\n"
        f"{period_checks}\n"
        f"{rpt_mst_checks}\n\n"
        f"{lookup_smoke}\n"
        f"{target_empty_checks}\n\n"
        "SELECT\n"
        "    N'shared-acceptance-db-bootstrap' AS check_set,\n"
        "    (SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE = 'Y') AS active_university_count,\n"
        "    (SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE ACTIVE = 'Y') AS active_period_count,\n"
        "    (SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID = 'SEQ_RPT') AS seq_rpt_now_value;\n"
        "GO\n"
    )


def render_lookup_smoke(slice_contract: dict[str, Any], periods: list[PeriodSeed]) -> str:
    dependencies = slice_contract.get("acceptance_db", {}).get("actual_callsite_dependencies", [])
    system_det_rows = slice_system_det_seed_rows(slice_contract)
    names = {
        dependency.get("object_name")
        for dependency in dependencies
        if isinstance(dependency, dict) and dependency.get("required_by_callsite") is True
    }
    checks: list[str] = []
    if "SYS_B_UNIVERSITY" in names:
        checks.append(
            "IF NOT EXISTS\n"
            "(\n"
            "    SELECT 1\n"
            "    FROM dbo.SYS_B_UNIVERSITY\n"
            "    WHERE RIGHT('00' + CAST(UNIVERSITY_ID AS varchar), 4) = UNIVERSITY_ID\n"
            "      AND ACTIVE = 'Y'\n"
            ")\n"
            "BEGIN\n"
            "    THROW 51110, 'DapperUniversityQueryService support query returns no rows.', 1;\n"
            "END;\n"
        )
    if "SYS_B_PERIOD" in names and periods:
        first = periods[0]
        checks.append(
            "IF NOT EXISTS\n"
            "(\n"
            "    SELECT 1\n"
            "    FROM dbo.SYS_B_PERIOD\n"
            f"    WHERE YEAR = {first.year} AND SEMESTER = {first.semester}\n"
            ")\n"
            "BEGIN\n"
            "    THROW 51111, 'DapperPeriodKeyResolver support query returns no rows.', 1;\n"
            "END;\n"
        )
    if "SYS_RPT_MST" in names and periods:
        first = periods[0]
        checks.append(
            "IF NOT EXISTS\n"
            "(\n"
            "    SELECT 1\n"
            "    FROM dbo.SYS_RPT_MST\n"
            f"    WHERE YEAR = {first.year} AND SEMESTER = {first.semester}\n"
            ")\n"
            "BEGIN\n"
            "    THROW 51112, 'DapperSirdParticipationRptMstKeyResolver support query returns no rows.', 1;\n"
            "END;\n"
        )
    if "SYS_SYSTEM_DET" in names and system_det_rows:
        system_names = [
            require_string(row, "system_name")
            for row in system_det_rows
        ]
        system_codes = [
            require_string(row, "school_system")
            for row in system_det_rows
        ]
        for index, system_code in enumerate(dict.fromkeys(system_codes), start=1):
            checks.append(
                "IF NOT EXISTS\n"
                "(\n"
                "    SELECT 1\n"
                "    FROM dbo.SYS_SYSTEM_DET\n"
                f"    WHERE LTRIM(RTRIM(SCHOOL_SYSTEM)) = {sql_literal(system_code)}\n"
                "      AND ACTIVE = 'Y'\n"
                ")\n"
                "BEGIN\n"
                f"    THROW {51112 + index}, 'SYS_SYSTEM_DET support query returns no rows for school_system {system_code}.', 1;\n"
                "END;\n"
            )
        base_error = 51112 + len(dict.fromkeys(system_codes))
        for index, system_name in enumerate(dict.fromkeys(system_names), start=1):
            checks.append(
                "IF NOT EXISTS\n"
                "(\n"
                "    SELECT 1\n"
                "    FROM dbo.SYS_SYSTEM_DET\n"
                f"    WHERE LTRIM(RTRIM(SYSTEM_NAME)) = {sql_literal(system_name)}\n"
                "      AND ACTIVE = 'Y'\n"
                ")\n"
                "BEGIN\n"
                f"    THROW {base_error + index}, 'SYS_SYSTEM_DET support query returns no rows for {system_name}.', 1;\n"
                "END;\n"
            )
    return "\n".join(checks)


def validate_seed_coverage(
    ddl_by_table: dict[str, str],
    periods: list[PeriodSeed],
    university_rows: list[university_seed.SchoolRow],
) -> None:
    seed_columns_by_table = {
        "SYS_SEQ": {"ID", "DESCRIPTION", "NOW_VALUE", "START_VAL", "MAX_VAL", "ID_LEN"},
        "SSYS_COMBOBOX_LIST": {
            "COMBOBOX_KEY",
            "COMBOBOX_SERIAL_KEY",
            "DATA_TYPE",
            "DATA_ID",
            "DATA_NAME",
            "SORTING_CODE",
            "DEFAULT_VALUE",
            "RESERVE",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        },
        "SYS_SYSTEM_DET": set(DEFAULT_SYSTEM_DET_ROW.keys()),
        "SYS_B_PERIOD": {
            "PERIOD_KEY",
            "PERIOD_SERIAL_KEY",
            "YEAR",
            "SEMESTER",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "RPT_SEQ",
        },
        "SYS_RPT_MST": {
            "RPT_MST_KEY",
            "RPT_MST_SERIAL_KEY",
            "YEAR",
            "SEMESTER",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        },
        "SYS_B_UNIVERSITY": {
            "UNIVERSITY_KEY",
            "UNIVERSITY_SERIAL_KEY",
            "UNIVERSITY_ID",
            "UNIVERSITY_NAME",
            "SHORT_NAME",
            "ENGLISH_NAME",
            "UNIVERSITY_TYPE",
            "UNIVERSITY_SORT",
            "UNIVERSITY_KIND",
            "WEB_ADDRESS",
            "COMMENT",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "IS_OLD",
            "CUSTOMIEZ_UNIVERSITY_ID",
        },
    }
    for table_name, seed_columns in seed_columns_by_table.items():
        ddl = ddl_by_table.get(table_name)
        if not ddl:
            raise BootstrapRenderError(f"{table_name} DDL is required for seed coverage validation.")
        missing = parse_not_null_columns(ddl) - seed_columns
        if missing:
            raise BootstrapRenderError(f"{table_name} seed is missing NOT NULL columns: {sorted(missing)}")
    if not periods:
        raise BootstrapRenderError("SYS_B_PERIOD seed requires at least one period.")
    if not university_rows:
        raise BootstrapRenderError("SYS_B_UNIVERSITY seed requires at least one university row.")


def parse_not_null_columns(create_table_sql: str) -> set[str]:
    columns: set[str] = set()
    for line in create_table_sql.splitlines():
        match = re.match(r"\s*\[([^\]]+)]\s+.*\bNOT NULL\b", line, re.I)
        if match:
            columns.add(match.group(1).upper())
    return columns


def parse_period_seed(value: str) -> PeriodSeed:
    match = re.fullmatch(r"(\d{1,4})/(\d+)=(.{1,12})", value.strip())
    if not match:
        raise BootstrapRenderError(f"Invalid --period value {value!r}; expected YEAR/SEMESTER=PERIOD_KEY.")
    return PeriodSeed(year=int(match.group(1)), semester=int(match.group(2)), period_key=match.group(3))


def write_artifact(output_dir: Path, name: str, content: str) -> SqlArtifact:
    path = output_dir / name
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(content, encoding="utf-8")
    return SqlArtifact(name=name, path=path)


def write_connection_override(path: Path, database: str, port: str, credential_env: str) -> SqlArtifact:
    resolved = path.resolve()
    if ".local" not in resolved.parts and not resolved.name.endswith(".local.json"):
        raise BootstrapRenderError("Connection override output must be under a .local directory or end with .local.json.")
    credential = os.environ.get(credential_env)
    if not credential:
        raise BootstrapRenderError(f"{credential_env} is required when --connection-string-output is used.")
    connection_string = (
        f"Server=localhost,{port};"
        f"Database={database};"
        "User Id=sa;"
        f"Password={credential};"
        "Encrypt=True;"
        "TrustServerCertificate=True"
    )
    document = {
        "EnvironmentName": "Test",
        "AppSettings": {
            "DefaultConnectionStringName": "HEIP_Conn_Test",
            "opendata": "HEIP_Conn_Test",
        },
        "Persistence": {
            "AllowedTargets": [
                "json",
                "mssql",
            ],
        },
        "ConnectionStrings": {
            "HEIP_Conn_Debug": connection_string,
            "HEIP_Conn_Test": connection_string,
            "Opendata": connection_string,
        },
    }
    resolved.parent.mkdir(parents=True, exist_ok=True)
    resolved.write_text(json.dumps(document, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    resolved.chmod(stat.S_IRUSR | stat.S_IWUSR)
    return SqlArtifact(name=resolved.name, path=resolved)


def file_record(path: Path | None) -> dict[str, Any] | None:
    if path is None:
        return None
    return {
        "path": str(path),
        "sha256": sha256(path),
        "size": path.stat().st_size,
    }


def artifact_record(artifact: SqlArtifact) -> dict[str, Any]:
    return {
        "path": artifact.name,
        "sha256": sha256(artifact.path),
        "size": artifact.path.stat().st_size,
    }


def secret_artifact_record(artifact: SqlArtifact) -> dict[str, Any]:
    return {
        "path": artifact.name,
        "containsSecret": True,
        "sha256": "redacted",
        "size": artifact.path.stat().st_size,
    }


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def git_rev(repo_root: Path) -> str | None:
    try:
        completed = subprocess.run(
            ["git", "-C", str(repo_root), "rev-parse", "HEAD"],
            check=True,
            capture_output=True,
            text=True,
        )
        return completed.stdout.strip()
    except (OSError, subprocess.CalledProcessError):
        return None


def sql_literal(value: str) -> str:
    return "N'" + value.replace("'", "''") + "'"


def sql_value(value: object) -> str:
    if value is None:
        return "NULL"
    if isinstance(value, str) and value.startswith("CONVERT("):
        return value
    return sql_literal(str(value))


def to_column_name(key: str) -> str:
    return key.upper()


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
