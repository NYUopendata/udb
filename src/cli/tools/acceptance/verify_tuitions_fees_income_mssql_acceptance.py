#!/usr/bin/env python3
"""Verify ACCOUNTING_TUITIONS_FEES_INCOME MSSQL persistence against source XLSX."""

from __future__ import annotations

from oracles.identity import add_identity_arguments, project_identity, validate_identity

import argparse
import json
import os
import re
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
    "TUITION_INCOME",
    "TOTAL_INCOME",
    "INCOME_PERCENT",
]

OUTPUT_COLUMNS = [
    "RPT_SEQ",
    "INCOME_KEY",
    "INCOME_SERIAL_KEY",
    "YEAR",
    "YEAR_TYPE",
    "DATA_SOURCE",
    "UNIVERSITY_KEY",
    *(column for column in NUMERIC_COLUMNS if column != "RPT_SEQ"),
    "HAVE_DATA",
    "ACTIVE",
    "TRX_USER_KEY",
    "TRX_USER_SERIAL_KEY",
]


class VerificationError(ValueError):
    pass


@dataclass(frozen=True)
class SourceRow:
    source_row_number: int
    university_id: str
    values: dict[str, str | Decimal]


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Verify ACCOUNTING_TUITIONS_FEES_INCOME against source XLSX.")
    parser.add_argument("--xlsx", required=True, help="Source workbook path.")
    parser.add_argument("--sheet", default="財2-2", help="Worksheet name.")
    parser.add_argument("--container", default="accounting-import-mssql", help="Docker MSSQL container name.")
    parser.add_argument("--database", default="IPWEB_ACCOUNTING_IT", help="MSSQL database name.")
    parser.add_argument("--user", default="sa", help="MSSQL user.")
    parser.add_argument(
        "--password",
        default=os.environ.get("MSSQL_SA_PASSWORD"),
        help="MSSQL credential value.",
    )
    parser.add_argument("--expected-start-now-value", default="0", help="Expected SYS_SEQ.NOW_VALUE before import.")
    add_identity_arguments(parser)
    args = parser.parse_args(argv)

    try:
        validate_identity(args.expected_first_rpt_seq, args.expected_rpt_seq_increment)
        source = Path(args.xlsx).expanduser().resolve()
        if not args.password:
            raise VerificationError("MSSQL credential value requires --password or MSSQL_SA_PASSWORD.")
        expected_start = int(args.expected_start_now_value)
        expected_rows = read_expected_rows(source, args.sheet, expected_start,
            expected_first_rpt_seq=args.expected_first_rpt_seq,
            expected_rpt_seq_increment=args.expected_rpt_seq_increment)
        database_rows = read_database_rows(args)
        university_map = base.read_university_map(args)
        seq_value = base.read_sequence_value(args)
        result = compare(expected_rows, database_rows, university_map, expected_start, seq_value)
    except (VerificationError, ValueError, zipfile.BadZipFile, ET.ParseError, subprocess.CalledProcessError) as exc:
        message = str(exc)
        if isinstance(exc, subprocess.CalledProcessError):
            message = (exc.stderr or exc.stdout or str(exc)).strip()
        result = {
            "schema": "ipweb.accounting.tuitions-fees-income.mssql-acceptance.v1",
            "success": False,
            "sourceRowCount": 0,
            "databaseRowCount": 0,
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


def read_expected_rows(path: Path, sheet_name: str, expected_start: int, *,
                       expected_first_rpt_seq: int | None = None,
                       expected_rpt_seq_increment: int | None = None) -> list[SourceRow]:
    if not path.exists():
        raise VerificationError(f"source workbook not found: {path}")

    sheets = base.read_workbook(path)
    if sheet_name not in sheets:
        raise VerificationError(f"worksheet not found: {sheet_name}")

    matrix = base.read_sheet_matrix(path, sheets[sheet_name])
    header_index = find_header_index(matrix)
    headers = base.trim_empty_tail(matrix[header_index])
    header_map = build_header_map(headers)
    percent_multiply_by100 = should_multiply_percent_by100(headers, header_map)
    data_source = base.infer_data_source(path.name)
    year_type = base.infer_year_type(path.name)
    rows: list[SourceRow] = []

    for row_index in range(header_index + 1, len(matrix)):
        row = base.pad_row(matrix[row_index], len(headers))
        if base.is_blank(row) or base.is_metadata_row(row):
            break

        source_row_number = row_index + 1
        university_id = base.normalize_university_id(get_required(row, header_map, "UniversityId"), source_row_number)
        values: dict[str, str | Decimal] = {
            "RPT_SEQ": str(len(rows)),
            "INCOME_KEY": f"{expected_start + len(rows) + 1:012X}",
            "INCOME_SERIAL_KEY": "1",
            "YEAR": str(base.parse_year(get_required(row, header_map, "Year"), source_row_number)),
            "YEAR_TYPE": year_type,
            "DATA_SOURCE": data_source,
            "UNIVERSITY_KEY": "",
            "TUITION_INCOME": base.parse_amount(get_required(row, header_map, "TuitionIncome"), source_row_number, "TuitionIncome"),
            "TOTAL_INCOME": base.parse_amount(get_required(row, header_map, "TotalIncome"), source_row_number, "TotalIncome"),
            "INCOME_PERCENT": parse_percent(get_required(row, header_map, "IncomePercent"), percent_multiply_by100, source_row_number),
            "HAVE_DATA": "Y",
            "ACTIVE": "N",
            "TRX_USER_KEY": "Robot",
            "TRX_USER_SERIAL_KEY": "1",
        }
        rows.append(SourceRow(source_row_number, university_id, values))

    if not rows:
        raise VerificationError("no source data rows found")

    rows = project_identity(rows, expected_first_rpt_seq, expected_rpt_seq_increment)
    return rows


def compare(
    expected_rows: list[SourceRow],
    database_rows: list[dict[str, str]],
    university_map: dict[str, str],
    expected_start: int,
    seq_value: int,
) -> dict:
    mismatches: list[dict] = []
    expected_database_count = len(expected_rows)
    if len(database_rows) != expected_database_count:
        mismatches.append(
            {
                "scope": "row_count",
                "expected": expected_database_count,
                "actual": len(database_rows),
            }
        )

    for index, expected_row in enumerate(expected_rows):
        expected_row.values["UNIVERSITY_KEY"] = university_map.get(expected_row.university_id, "")
        if index >= len(database_rows):
            continue

        actual = database_rows[index]
        for column in OUTPUT_COLUMNS:
            expected_value = expected_row.values[column]
            actual_value = actual.get(column, "")
            if column in NUMERIC_COLUMNS:
                expected_decimal = expected_value if isinstance(expected_value, Decimal) else Decimal(str(expected_value))
                actual_decimal = base.parse_database_decimal(actual_value, column, index + 1)
                if expected_decimal != actual_decimal:
                    mismatches.append(base.cell_mismatch(index, expected_row.source_row_number, column, base.format_decimal(expected_decimal), base.format_decimal(actual_decimal)))
            else:
                if str(expected_value) != actual_value:
                    mismatches.append(base.cell_mismatch(index, expected_row.source_row_number, column, str(expected_value), actual_value))

    if seq_value != expected_start + expected_database_count:
        mismatches.append(
            {
                "scope": "sys_sequence",
                "column": "NOW_VALUE",
                "expected": expected_start + expected_database_count,
                "actual": seq_value,
            }
        )

    numeric_sums: dict[str, dict[str, str | bool]] = {}
    for column in NUMERIC_COLUMNS:
        source_sum = sum((Decimal(str(row.values[column])) for row in expected_rows), Decimal("0"))
        database_sum = sum((base.parse_database_decimal(row.get(column, ""), column, index + 1) for index, row in enumerate(database_rows)), Decimal("0"))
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
        "schema": "ipweb.accounting.tuitions-fees-income.mssql-acceptance.v1",
        "success": not mismatches,
        "sourceRowCount": len(expected_rows),
        "databaseRowCount": len(database_rows),
        "expectedStartNowValue": expected_start,
        "actualSeqRptNowValue": seq_value,
        "numericSums": numeric_sums,
        "mismatches": mismatches,
    }


def read_database_rows(args: argparse.Namespace) -> list[dict[str, str]]:
    query = """
SET NOCOUNT ON;
SELECT
  CAST(RPT_SEQ AS varchar(20)),
  INCOME_KEY,
  CAST(INCOME_SERIAL_KEY AS varchar(20)),
  CAST([YEAR] AS varchar(20)),
  YEAR_TYPE,
  DATA_SOURCE,
  UNIVERSITY_KEY,
  CONVERT(varchar(80), CAST(TUITION_INCOME AS decimal(38,5))),
  CONVERT(varchar(80), CAST(TOTAL_INCOME AS decimal(38,5))),
  CONVERT(varchar(80), CAST(INCOME_PERCENT AS decimal(38,5))),
  HAVE_DATA,
  ACTIVE,
  TRX_USER_KEY,
  CAST(TRX_USER_SERIAL_KEY AS varchar(20))
FROM dbo.ACCOUNTING_TUITIONS_FEES_INCOME
ORDER BY RPT_SEQ,INCOME_KEY,INCOME_SERIAL_KEY;
""".strip()
    lines = base.run_sqlcmd(args, query)
    rows: list[dict[str, str]] = []
    for line in lines:
        values = line.split("\t")
        if len(values) != len(OUTPUT_COLUMNS):
            raise VerificationError(f"unexpected tuition-fees-income query column count: {len(values)} in {line!r}")
        rows.append(dict(zip(OUTPUT_COLUMNS, values, strict=True)))
    return rows


ALIASES: dict[str, list[str]] = {
    "Year": ["年度", "學年度"],
    "EstablishmentType": ["設立別"],
    "SchoolCategory": ["學校類別"],
    "UniversityId": ["學校代碼", "學校統計處代碼"],
    "UniversityName": ["學校名稱"],
    "TuitionIncome": ["學雜費收入", "學雜費收入(單位:千元)"],
    "TotalIncome": ["總收入", "業務總收入(總收入)", "業務總收入(總收入)(單位:千元)"],
    "IncomePercent": ["學雜費收入占總收入比率", "學雜費收入占總收入比率%", "學雜費收入占總收入之比率(%)"],
}

REQUIRED_FIELDS = [
    "Year",
    "UniversityId",
    "TuitionIncome",
    "TotalIncome",
    "IncomePercent",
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
        if count_known_headers(row) >= 3:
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


def should_multiply_percent_by100(headers: list[str], header_map: dict[str, int]) -> bool:
    header = headers[header_map["IncomePercent"]]
    return base.normalize_header(header) == base.normalize_header("學雜費收入占總收入比率")


def parse_percent(value: str, multiply_by100: bool, source_row_number: int) -> Decimal:
    normalized = (
        value.strip()
        .replace("％", "%")
        .replace("%", "")
        .replace(" ", "")
        .replace("\u3000", "")
    )
    try:
        percent = Decimal(normalized)
    except InvalidOperation as exc:
        raise VerificationError(f"invalid percent at source row {source_row_number}: {value!r}") from exc
    return (percent * Decimal("100") if multiply_by100 else percent).quantize(Decimal("0.01"))


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
