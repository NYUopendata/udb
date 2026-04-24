#!/usr/bin/env python3
"""Verify ACCOUNTING_FINANCIAL_SITUATION MSSQL persistence against normalized XLSX."""

from __future__ import annotations

import argparse
import json
import os
import subprocess
import sys
import zipfile
from dataclasses import dataclass
from decimal import Decimal, InvalidOperation
from pathlib import Path
from typing import Iterable
from xml.etree import ElementTree as ET

import verify_cash_flows_mssql_acceptance as base


NUMERIC_COLUMNS = [
    "RPT_SEQ",
    "YEAR",
    "COUNT",
]

MAIN_OUTPUT_COLUMNS = [
    "RPT_SEQ",
    "FINANCIAL_SITUATION_KEY",
    "FINANCIAL_SITUATION_SERIAL_KEY",
    "YEAR",
    "DATA_SOURCE",
    "UNIVERSITY_KEY",
    "AUDIT_RANGE",
    "SITUATION",
    "FACTOR",
    "COUNT",
    "RESULT",
    "COMMENT",
    "HAVE_DATA",
    "ACTIVE",
    "TRX_USER_KEY",
    "TRX_USER_SERIAL_KEY",
]

UPDATE_COMPARE_COLUMNS = [
    "RPT_SEQ",
    "YEAR",
    "DATA_SOURCE",
    "UNIVERSITY_KEY",
    "AUDIT_RANGE",
    "SITUATION",
    "FACTOR",
    "COUNT",
    "RESULT",
    "COMMENT",
    "HAVE_DATA",
    "ACTIVE",
    "TRX_USER_KEY",
    "TRX_USER_SERIAL_KEY",
]

LOG_OUTPUT_COLUMNS = [
    *MAIN_OUTPUT_COLUMNS,
    "LOG_DATE",
]

EXPANSION_SPECS = [
    ("NoneCount", "NONE", False),
    ("ImproveCount", "IMPROVE", False),
    ("ReviseCount", "REVISE", False),
    ("RecoverCount", "RECOVER", False),
    ("InquiryCount", "INQUIRY", False),
    ("OtherCount", "OTHER", False),
    ("TraceFactor", "TRACE", True),
]


class VerificationError(ValueError):
    pass


@dataclass(frozen=True)
class SourceRow:
    source_row_number: int
    university_id: str
    values: dict[str, str | Decimal]


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Verify ACCOUNTING_FINANCIAL_SITUATION against normalized XLSX.")
    parser.add_argument("--xlsx", required=True, help="Normalized workbook path.")
    parser.add_argument("--sheet", default="財1-6-113年度查核(已更新至115年3月)", help="Worksheet name.")
    parser.add_argument("--container", default="accounting-import-mssql", help="Docker MSSQL container name.")
    parser.add_argument("--database", default="IPWEB_ACCOUNTING_IT", help="MSSQL database name.")
    parser.add_argument("--user", default="sa", help="MSSQL user.")
    parser.add_argument(
        "--password",
        default=os.environ.get("MSSQL_SA_PASSWORD"),
        help="MSSQL credential value.",
    )
    parser.add_argument("--expected-start-now-value", default="0", help="Expected SYS_SEQ.NOW_VALUE before import.")
    parser.add_argument("--mode", choices=["insert", "update"], default="insert", help="Expected persistence mode.")
    parser.add_argument("--expected-updated-serial-key", type=int, default=2, help="Expected main-table serial key in update mode.")
    parser.add_argument("--expected-log-serial-key", type=int, default=1, help="Expected LOG-table serial key in update mode.")
    parser.add_argument("--expected-log-row-count", type=int, default=None, help="Expected LOG row count. Defaults to expanded row count in update mode and 0 in insert mode.")
    args = parser.parse_args(argv)

    try:
        source = Path(args.xlsx).expanduser().resolve()
        if not args.password:
            raise VerificationError("MSSQL credential value requires --password or MSSQL_SA_PASSWORD.")
        expected_start = int(args.expected_start_now_value)
        expected_rows, source_row_count = read_expected_rows(source, args.sheet, expected_start, args.mode, args.expected_updated_serial_key)
        main_rows = read_main_database_rows(args)
        log_rows = read_log_database_rows(args)
        university_map = base.read_university_map(args)
        seq_value = base.read_sequence_value(args)
        result = compare(
            expected_rows=expected_rows,
            source_row_count=source_row_count,
            main_rows=main_rows,
            log_rows=log_rows,
            university_map=university_map,
            expected_start=expected_start,
            seq_value=seq_value,
            mode=args.mode,
            expected_updated_serial_key=args.expected_updated_serial_key,
            expected_log_serial_key=args.expected_log_serial_key,
            expected_log_row_count=args.expected_log_row_count,
        )
    except (VerificationError, ValueError, zipfile.BadZipFile, ET.ParseError, subprocess.CalledProcessError) as exc:
        message = str(exc)
        if isinstance(exc, subprocess.CalledProcessError):
            message = (exc.stderr or exc.stdout or str(exc)).strip()
        result = {
            "schema": "ipweb.accounting.financial-situation.mssql-acceptance.v2",
            "success": False,
            "sourceRowCount": 0,
            "databaseRowCount": 0,
            "expandedRowCount": 0,
            "logRowCount": 0,
            "numericSums": {},
            "mismatches": [
                {
                    "scope": "verifier",
                    "message": message,
                }
            ],
        }

    print(json.dumps(result, ensure_ascii=False, indent=2, sort_keys=True))
    return 0 if result["success"] else 2


def read_expected_rows(
    path: Path,
    sheet_name: str,
    expected_start: int,
    mode: str,
    expected_updated_serial_key: int,
) -> tuple[list[SourceRow], int]:
    if not path.exists():
        raise VerificationError(f"normalized workbook not found: {path}")

    sheets = base.read_workbook(path)
    selected_sheet = sheets.get(sheet_name)
    if selected_sheet is None:
        selected_sheet = next((sheet for name, sheet in sheets.items() if name.strip() == sheet_name.strip()), None)
    if selected_sheet is None:
        raise VerificationError(f"worksheet not found: {sheet_name}")

    matrix = base.read_sheet_matrix(path, selected_sheet)
    header_index = find_header_index(matrix)
    headers = base.trim_empty_tail(matrix[header_index])
    header_map = build_header_map(headers)
    data_source = base.infer_data_source(path.name)
    rows: list[SourceRow] = []
    source_row_count = 0

    for row_index in range(header_index + 1, len(matrix)):
        row = base.pad_row(matrix[row_index], len(headers))
        if base.is_blank(row) or base.is_metadata_row(row):
            break

        source_row_count += 1
        source_row_number = row_index + 1
        university_id = base.normalize_university_id(get_required(row, header_map, "UniversityId"), source_row_number)
        year = str(base.parse_year(get_required(row, header_map, "Year"), source_row_number))
        audit_range = get_required(row, header_map, "AuditRange")
        result = get_optional(row, header_map, "Result")
        comment = get_optional(row, header_map, "Comment")

        for field_name, situation, is_trace in EXPANSION_SPECS:
            raw_value = get_optional(row, header_map, field_name)
            if not raw_value:
                continue

            serial_key = "1" if mode == "insert" else str(expected_updated_serial_key)
            financial_situation_key = f"{expected_start + len(rows) + 1:012X}" if mode == "insert" else ""
            values: dict[str, str | Decimal] = {
                "RPT_SEQ": Decimal(len(rows)),
                "FINANCIAL_SITUATION_KEY": financial_situation_key,
                "FINANCIAL_SITUATION_SERIAL_KEY": serial_key,
                "YEAR": Decimal(year),
                "DATA_SOURCE": data_source,
                "UNIVERSITY_KEY": "",
                "AUDIT_RANGE": audit_range,
                "SITUATION": situation,
                "FACTOR": raw_value if is_trace else "",
                "COUNT": Decimal("0") if is_trace else Decimal(parse_count(raw_value, source_row_number, field_name)),
                "RESULT": result,
                "COMMENT": comment,
                "HAVE_DATA": "Y",
                "ACTIVE": "T",
                "TRX_USER_KEY": "Robot",
                "TRX_USER_SERIAL_KEY": "1",
            }
            rows.append(SourceRow(source_row_number, university_id, values))

    if not rows:
        raise VerificationError("no expanded source rows found")

    return rows, source_row_count


def compare(
    *,
    expected_rows: list[SourceRow],
    source_row_count: int,
    main_rows: list[dict[str, str]],
    log_rows: list[dict[str, str]],
    university_map: dict[str, str],
    expected_start: int,
    seq_value: int,
    mode: str,
    expected_updated_serial_key: int,
    expected_log_serial_key: int,
    expected_log_row_count: int | None,
) -> dict:
    mismatches: list[dict] = []
    expected_main_row_count = len(expected_rows)
    if len(main_rows) != expected_main_row_count:
        mismatches.append(
            {
                "scope": "row_count",
                "table": "main",
                "expected": expected_main_row_count,
                "actual": len(main_rows),
            }
        )

    for index, expected_row in enumerate(expected_rows):
        expected_row.values["UNIVERSITY_KEY"] = university_map.get(expected_row.university_id, "")
        if index >= len(main_rows):
            continue

        actual = main_rows[index]
        if mode == "insert":
            compare_row(
                mismatches=mismatches,
                index=index,
                source_row_number=expected_row.source_row_number,
                expected_values=expected_row.values,
                actual_values=actual,
                columns=MAIN_OUTPUT_COLUMNS,
            )
            continue

        compare_row(
            mismatches=mismatches,
            index=index,
            source_row_number=expected_row.source_row_number,
            expected_values=expected_row.values,
            actual_values=actual,
            columns=UPDATE_COMPARE_COLUMNS,
        )
        if not actual.get("FINANCIAL_SITUATION_KEY"):
            mismatches.append(
                {
                    "scope": "cell",
                    "rowIndex": index,
                    "sourceRowNumber": expected_row.source_row_number,
                    "column": "FINANCIAL_SITUATION_KEY",
                    "expected": "non-empty",
                    "actual": actual.get("FINANCIAL_SITUATION_KEY", ""),
                }
            )
        actual_serial = base.parse_database_decimal(actual.get("FINANCIAL_SITUATION_SERIAL_KEY", ""), "FINANCIAL_SITUATION_SERIAL_KEY", index + 1)
        if actual_serial != Decimal(expected_updated_serial_key):
            mismatches.append(
                base.cell_mismatch(
                    index,
                    expected_row.source_row_number,
                    "FINANCIAL_SITUATION_SERIAL_KEY",
                    str(expected_updated_serial_key),
                    base.format_decimal(actual_serial),
                )
            )

    expected_log_count = 0 if mode == "insert" else expected_log_row_count if expected_log_row_count is not None else len(expected_rows)
    if len(log_rows) != expected_log_count:
        mismatches.append(
            {
                "scope": "row_count",
                "table": "log",
                "expected": expected_log_count,
                "actual": len(log_rows),
            }
        )

    if mode == "update":
        for index, expected_row in enumerate(expected_rows):
            if index >= len(log_rows):
                continue

            log_row = log_rows[index]
            compare_row(
                mismatches=mismatches,
                index=index,
                source_row_number=expected_row.source_row_number,
                expected_values=expected_row.values,
                actual_values=log_row,
                columns=UPDATE_COMPARE_COLUMNS,
                scope="log_cell",
            )
            actual_log_serial = base.parse_database_decimal(log_row.get("FINANCIAL_SITUATION_SERIAL_KEY", ""), "FINANCIAL_SITUATION_SERIAL_KEY", index + 1)
            if actual_log_serial != Decimal(expected_log_serial_key):
                mismatches.append(
                    {
                        "scope": "log_cell",
                        "rowIndex": index,
                        "sourceRowNumber": expected_row.source_row_number,
                        "column": "FINANCIAL_SITUATION_SERIAL_KEY",
                        "expected": str(expected_log_serial_key),
                        "actual": base.format_decimal(actual_log_serial),
                    }
                )
            if not log_row.get("FINANCIAL_SITUATION_KEY"):
                mismatches.append(
                    {
                        "scope": "log_cell",
                        "rowIndex": index,
                        "sourceRowNumber": expected_row.source_row_number,
                        "column": "FINANCIAL_SITUATION_KEY",
                        "expected": "non-empty",
                        "actual": log_row.get("FINANCIAL_SITUATION_KEY", ""),
                    }
                )
            if not log_row.get("LOG_DATE"):
                mismatches.append(
                    {
                        "scope": "log_cell",
                        "rowIndex": index,
                        "sourceRowNumber": expected_row.source_row_number,
                        "column": "LOG_DATE",
                        "expected": "non-empty",
                        "actual": log_row.get("LOG_DATE", ""),
                    }
                )

    expected_seq_value = expected_start + expected_main_row_count if mode == "insert" else expected_start
    if seq_value != expected_seq_value:
        mismatches.append(
            {
                "scope": "sys_sequence",
                "column": "NOW_VALUE",
                "expected": expected_seq_value,
                "actual": seq_value,
            }
        )

    numeric_sums: dict[str, dict[str, str | bool]] = {}
    for column in NUMERIC_COLUMNS:
        source_sum = sum((row.values[column] for row in expected_rows), Decimal("0"))
        database_sum = sum((base.parse_database_decimal(row.get(column, ""), column, index + 1) for index, row in enumerate(main_rows)), Decimal("0"))
        numeric_sums[column] = {
            "source": base.format_decimal(source_sum),
            "database": base.format_decimal(database_sum),
            "matched": source_sum == database_sum,
        }
        if source_sum != database_sum:
            mismatches.append(
                {
                    "scope": "numeric_sum",
                    "column": column,
                    "expected": base.format_decimal(source_sum),
                    "actual": base.format_decimal(database_sum),
                }
            )

    return {
        "schema": "ipweb.accounting.financial-situation.mssql-acceptance.v2",
        "success": not mismatches,
        "mode": mode,
        "sourceRowCount": source_row_count,
        "databaseRowCount": len(main_rows),
        "expandedRowCount": len(expected_rows),
        "logRowCount": len(log_rows),
        "expectedStartNowValue": expected_start,
        "actualSeqRptNowValue": seq_value,
        "numericSums": numeric_sums,
        "mismatches": mismatches,
    }


def compare_row(
    *,
    mismatches: list[dict],
    index: int,
    source_row_number: int,
    expected_values: dict[str, str | Decimal],
    actual_values: dict[str, str],
    columns: list[str],
    scope: str = "cell",
) -> None:
    for column in columns:
        expected_value = expected_values[column]
        actual_value = actual_values.get(column, "")
        if column in NUMERIC_COLUMNS:
            expected_decimal = expected_value if isinstance(expected_value, Decimal) else Decimal(str(expected_value))
            actual_decimal = base.parse_database_decimal(actual_value, column, index + 1)
            if expected_decimal != actual_decimal:
                mismatches.append(
                    {
                        "scope": scope,
                        "rowIndex": index,
                        "sourceRowNumber": source_row_number,
                        "column": column,
                        "expected": base.format_decimal(expected_decimal),
                        "actual": base.format_decimal(actual_decimal),
                    }
                )
        else:
            if str(expected_value) != actual_value:
                mismatches.append(
                    {
                        "scope": scope,
                        "rowIndex": index,
                        "sourceRowNumber": source_row_number,
                        "column": column,
                        "expected": str(expected_value),
                        "actual": actual_value,
                    }
                )


def read_main_database_rows(args: argparse.Namespace) -> list[dict[str, str]]:
    query = """
SET NOCOUNT ON;
SELECT
  CAST(RPT_SEQ AS varchar(20)),
  FINANCIAL_SITUATION_KEY,
  CAST(FINANCIAL_SITUATION_SERIAL_KEY AS varchar(20)),
  CAST([YEAR] AS varchar(20)),
  DATA_SOURCE,
  UNIVERSITY_KEY,
  ISNULL(AUDIT_RANGE, ''),
  SITUATION,
  ISNULL(FACTOR, ''),
  CAST([COUNT] AS varchar(20)),
  ISNULL([RESULT], ''),
  ISNULL([COMMENT], ''),
  HAVE_DATA,
  ACTIVE,
  TRX_USER_KEY,
  CAST(TRX_USER_SERIAL_KEY AS varchar(20))
FROM dbo.ACCOUNTING_FINANCIAL_SITUATION
ORDER BY FINANCIAL_SITUATION_KEY, FINANCIAL_SITUATION_SERIAL_KEY;
""".strip()
    return read_rows(args, query, MAIN_OUTPUT_COLUMNS)


def read_log_database_rows(args: argparse.Namespace) -> list[dict[str, str]]:
    query = """
SET NOCOUNT ON;
SELECT
  CAST(RPT_SEQ AS varchar(20)),
  FINANCIAL_SITUATION_KEY,
  CAST(FINANCIAL_SITUATION_SERIAL_KEY AS varchar(20)),
  CAST([YEAR] AS varchar(20)),
  DATA_SOURCE,
  UNIVERSITY_KEY,
  ISNULL(AUDIT_RANGE, ''),
  SITUATION,
  ISNULL(FACTOR, ''),
  CAST([COUNT] AS varchar(20)),
  ISNULL([RESULT], ''),
  ISNULL([COMMENT], ''),
  HAVE_DATA,
  ACTIVE,
  TRX_USER_KEY,
  CAST(TRX_USER_SERIAL_KEY AS varchar(20)),
  ISNULL(CONVERT(varchar(19), LOG_DATE, 111) + ' ' + CONVERT(varchar(8), LOG_DATE, 108), '')
FROM dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG
ORDER BY FINANCIAL_SITUATION_KEY, FINANCIAL_SITUATION_SERIAL_KEY;
""".strip()
    return read_rows(args, query, LOG_OUTPUT_COLUMNS)


def read_rows(args: argparse.Namespace, query: str, columns: list[str]) -> list[dict[str, str]]:
    lines = base.run_sqlcmd(args, query)
    rows: list[dict[str, str]] = []
    for line in lines:
        values = line.split("\t")
        if len(values) != len(columns):
            raise VerificationError(f"unexpected financial-situation query column count: {len(values)} in {line!r}")
        rows.append(dict(zip(columns, values, strict=True)))
    return rows


ALIASES: dict[str, list[str]] = {
    "Year": ["查核年度"],
    "UniversityId": ["學校代碼", "學校統計處代碼"],
    "AuditRange": ["受查範圍(年度)"],
    "NoneCount": ["未發現重大異常情形"],
    "ImproveCount": ["建議改進事項(件)"],
    "ReviseCount": ["更正事項(件)"],
    "RecoverCount": ["收回事項(件)"],
    "InquiryCount": ["查明事項(件)"],
    "OtherCount": ["其他事項(件)"],
    "TraceFactor": ["本部持續追蹤改善結果說明", "本部持續追蹤\n改善結果說明", "本部持續追蹤改善結果說明1"],
    "Result": ["結果"],
    "Comment": ["備註"],
}

REQUIRED_FIELDS = [
    "Year",
    "UniversityId",
    "AuditRange",
    "NoneCount",
    "ImproveCount",
    "ReviseCount",
    "RecoverCount",
    "InquiryCount",
    "OtherCount",
    "TraceFactor",
]


def build_header_map(headers: list[str]) -> dict[str, int]:
    normalized_headers = [base.normalize_header(header) for header in headers]
    result: dict[str, int] = {}
    for field, aliases in ALIASES.items():
        normalized_aliases = {base.normalize_header(alias) for alias in aliases}
        for index, header in enumerate(normalized_headers):
            if header in normalized_aliases:
                result[field] = index
                break

    missing = [field for field in REQUIRED_FIELDS if field not in result]
    if missing:
        raise VerificationError(f"missing required headers: {','.join(missing)}")
    return result


def count_known_headers(headers: Iterable[str]) -> int:
    known = {base.normalize_header(alias) for aliases in ALIASES.values() for alias in aliases}
    normalized_headers = {base.normalize_header(header) for header in headers}
    return sum(1 for header in known if header in normalized_headers)


def find_header_index(matrix: list[list[str]]) -> int:
    for index, row in enumerate(matrix):
        if count_known_headers(row) >= 4:
            return index
    for index, row in enumerate(matrix):
        if not base.is_blank(row):
            return index
    return 0


def get_required(row: list[str], header_map: dict[str, int], field: str) -> str:
    index = header_map[field]
    value = row[index].strip() if index < len(row) else ""
    if not value:
        raise VerificationError(f"missing source value for {field}")
    return value


def get_optional(row: list[str], header_map: dict[str, int], field: str) -> str:
    if field not in header_map:
        return ""
    index = header_map[field]
    return row[index].strip() if index < len(row) else ""


def parse_count(value: str, source_row_number: int, field: str) -> int:
    normalized = (
        value.strip()
        .replace("，", ",")
        .replace("−", "-")
        .replace(" ", "")
        .replace("\u3000", "")
        .replace(",", "")
    )
    try:
        decimal_value = Decimal(normalized)
    except InvalidOperation as exc:
        raise VerificationError(f"invalid count at source row {source_row_number} field {field}: {value!r}") from exc
    if decimal_value != decimal_value.to_integral():
        raise VerificationError(f"invalid count at source row {source_row_number} field {field}: {value!r}")
    return int(decimal_value)


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
