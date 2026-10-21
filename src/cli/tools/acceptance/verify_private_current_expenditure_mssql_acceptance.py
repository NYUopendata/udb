#!/usr/bin/env python3
"""Verify ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE MSSQL persistence against normalized XLSX."""

from __future__ import annotations

from oracles.identity import add_identity_arguments, project_identity, validate_identity

import argparse
import json
import os
import subprocess
import sys
import zipfile
from dataclasses import dataclass
from decimal import Decimal, InvalidOperation, ROUND_HALF_EVEN
from pathlib import Path
from xml.etree import ElementTree as ET

import verify_cash_flows_mssql_acceptance as base


NUMERIC_COLUMNS = [
    "RPT_SEQ",
    "NT",
    "EXPENDITURE_PERCENT",
]

OUTPUT_COLUMNS = [
    "RPT_SEQ",
    "CURRENT_EXPENDITURE_KEY",
    "CURRENT_EXPENDITURE_SERIAL_KEY",
    "YEAR",
    "YEAR_TYPE",
    "DATA_SOURCE",
    "UNIVERSITY_KEY",
    "CURRENT_EXPENDITURE_TYPE",
    "NT",
    "EXPENDITURE_PERCENT",
    "HAVE_DATA",
    "ACTIVE",
    "TRX_USER_KEY",
    "TRX_USER_SERIAL_KEY",
]

EXPANSION_SPECS = [
    ("PersonnelAmount", "PersonnelPercent", "PERSONNEL"),
    ("AgencyAmount", "AgencyPercent", "AGENCY"),
    ("DepreciationAmount", "DepreciationPercent", "DEPRECIATION"),
    ("ScholarshipAmount", "ScholarshipPercent", "SCHOLARSHIP"),
    ("SubsidizeAmount", "SubsidizePercent", "SUBSIDIZE"),
    ("MaintenanceAmount", "MaintenancePercent", "MAINTENANCE"),
    ("InterestExpenseAmount", "InterestExpensePercent", "INTEREST_EXPENSE"),
    ("InvestmentLossAmount", "InvestmentLossPercent", "INVESTMENT_LOSS"),
    ("OtherAmount", "OtherPercent", "OTHER"),
    ("TotalAmount", "TotalPercent", "TOTAL"),
]


class VerificationError(ValueError):
    pass


@dataclass(frozen=True)
class SourceRow:
    source_row_number: int
    university_id: str
    values: dict[str, str | Decimal]


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Verify ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE against normalized XLSX.")
    parser.add_argument("--xlsx", required=True, help="Normalized workbook path.")
    parser.add_argument("--sheet", default="財2-7", help="Worksheet name.")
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
        expected_rows, source_row_count = read_expected_rows(source, args.sheet, expected_start,
            expected_first_rpt_seq=args.expected_first_rpt_seq,
            expected_rpt_seq_increment=args.expected_rpt_seq_increment)
        database_rows = read_database_rows(args)
        university_map = base.read_university_map(args)
        seq_value = base.read_sequence_value(args)
        result = compare(expected_rows, source_row_count, database_rows, university_map, expected_start, seq_value)
    except (VerificationError, ValueError, zipfile.BadZipFile, ET.ParseError, subprocess.CalledProcessError) as exc:
        message = str(exc)
        if isinstance(exc, subprocess.CalledProcessError):
            message = (exc.stderr or exc.stdout or str(exc)).strip()
        result = {
            "schema": "ipweb.accounting.private-current-expenditure.mssql-acceptance.v1",
            "success": False,
            "sourceRowCount": 0,
            "databaseRowCount": 0,
            "expandedRowCount": 0,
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
                       expected_rpt_seq_increment: int | None = None) -> tuple[list[SourceRow], int]:
    if not path.exists():
        raise VerificationError(f"normalized workbook not found: {path}")

    sheets = base.read_workbook(path)
    if sheet_name not in sheets:
        raise VerificationError(f"worksheet not found: {sheet_name}")

    matrix = base.read_sheet_matrix(path, sheets[sheet_name])
    header_index = find_header_index(matrix)
    headers = base.trim_empty_tail(matrix[header_index])
    header_map = build_header_map(headers)
    data_source = base.infer_data_source(path.name)
    year_type = base.infer_year_type(path.name)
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

        for amount_field, percent_field, expenditure_type in EXPANSION_SPECS:
            values: dict[str, str | Decimal] = {
                "RPT_SEQ": Decimal(len(rows)),
                "CURRENT_EXPENDITURE_KEY": f"{expected_start + len(rows) + 1:012X}",
                "CURRENT_EXPENDITURE_SERIAL_KEY": "1",
                "YEAR": year,
                "YEAR_TYPE": year_type,
                "DATA_SOURCE": data_source,
                "UNIVERSITY_KEY": "",
                "CURRENT_EXPENDITURE_TYPE": expenditure_type,
                "NT": base.parse_amount(get_required(row, header_map, amount_field), source_row_number, amount_field),
                "EXPENDITURE_PERCENT": parse_percent(get_required(row, header_map, percent_field), source_row_number, percent_field),
                "HAVE_DATA": "Y",
                "ACTIVE": "N",
                "TRX_USER_KEY": "Robot",
                "TRX_USER_SERIAL_KEY": "1",
            }
            rows.append(SourceRow(source_row_number, university_id, values))

    if not rows:
        raise VerificationError("no expanded source rows found")

    rows = project_identity(rows, expected_first_rpt_seq, expected_rpt_seq_increment)
    return rows, source_row_count


def compare(
    expected_rows: list[SourceRow],
    source_row_count: int,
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
        "schema": "ipweb.accounting.private-current-expenditure.mssql-acceptance.v1",
        "success": not mismatches,
        "sourceRowCount": source_row_count,
        "databaseRowCount": len(database_rows),
        "expandedRowCount": len(expected_rows),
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
  CURRENT_EXPENDITURE_KEY,
  CAST(CURRENT_EXPENDITURE_SERIAL_KEY AS varchar(20)),
  CAST([YEAR] AS varchar(20)),
  YEAR_TYPE,
  DATA_SOURCE,
  UNIVERSITY_KEY,
  CURRENT_EXPENDITURE_TYPE,
  CONVERT(varchar(80), CAST(NT AS decimal(38,5))),
  CONVERT(varchar(80), CAST(EXPENDITURE_PERCENT AS decimal(38,5))),
  HAVE_DATA,
  ACTIVE,
  TRX_USER_KEY,
  CAST(TRX_USER_SERIAL_KEY AS varchar(20))
FROM dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE
ORDER BY CURRENT_EXPENDITURE_KEY,CURRENT_EXPENDITURE_SERIAL_KEY;
""".strip()
    lines = base.run_sqlcmd(args, query)
    rows: list[dict[str, str]] = []
    for line in lines:
        values = line.split("\t")
        if len(values) != len(OUTPUT_COLUMNS):
            raise VerificationError(f"unexpected private-current-expenditure query column count: {len(values)} in {line!r}")
        rows.append(dict(zip(OUTPUT_COLUMNS, values, strict=True)))

    return rows


def find_header_index(matrix: list[list[str]]) -> int:
    for index, row in enumerate(matrix):
        trimmed = [cell.strip() for cell in row if cell.strip()]
        if "學年度" in trimmed and "學校代碼" in trimmed and "合計金額" in trimmed and "合計%" in trimmed:
            return index
        if "年度" in trimmed and "學校代碼" in trimmed and "合計金額" in trimmed and "合計%" in trimmed:
            return index
    raise VerificationError("header row not found")


def build_header_map(headers: list[str]) -> dict[str, int]:
    aliases = {
        "Year": ["年度", "學年度"],
        "UniversityId": ["學校代碼", "學校統計處代碼"],
        "PersonnelAmount": ["人事費支出(含退休撫卹+超額年金)金額"],
        "PersonnelPercent": ["人事費支出(含退休撫卹+超額年金)%"],
        "AgencyAmount": ["業務費(不含折舊及攤銷)金額"],
        "AgencyPercent": ["業務費(不含折舊及攤銷)%"],
        "DepreciationAmount": ["折舊及攤銷金額"],
        "DepreciationPercent": ["折舊及攤銷%"],
        "ScholarshipAmount": ["獎學金支出金額"],
        "ScholarshipPercent": ["獎學金支出%"],
        "SubsidizeAmount": ["補助弱勢清寒學生之助學性支出金額"],
        "SubsidizePercent": ["補助弱勢清寒學生之助學性支出%"],
        "MaintenanceAmount": ["建築物及設備之維護費用金額"],
        "MaintenancePercent": ["建築物及設備之維護費用%"],
        "InterestExpenseAmount": ["利息費用金額"],
        "InterestExpensePercent": ["利息費用%"],
        "InvestmentLossAmount": ["各項投資、基金及附屬機構損失金額"],
        "InvestmentLossPercent": ["各項投資、基金及附屬機構損失%"],
        "OtherAmount": ["其他校務支出金額"],
        "OtherPercent": ["其他校務支出%"],
        "TotalAmount": ["合計金額"],
        "TotalPercent": ["合計%"],
    }

    normalized_headers = [base.normalize_header(header) for header in headers]
    mapping: dict[str, int] = {}
    for field, names in aliases.items():
        normalized_names = {base.normalize_header(name) for name in names}
        for index, header in enumerate(normalized_headers):
            if header in normalized_names:
                mapping[field] = index
                break

    missing = [field for field in aliases if field not in mapping]
    if missing:
        raise VerificationError(f"missing required headers: {', '.join(missing)}")

    return mapping


def get_required(row: list[str], header_map: dict[str, int], field: str) -> str:
    value = row[header_map[field]].strip()
    if not value:
        raise VerificationError(f"missing value at field {field}")
    return value


def parse_percent(value: str, source_row_number: int, field_name: str) -> Decimal:
    normalized = (
        value.strip()
        .replace("％", "%")
        .replace("%", "")
        .replace("，", ",")
        .replace("−", "-")
        .replace(" ", "")
        .replace("\u3000", "")
    )
    negative = normalized.startswith("(") and normalized.endswith(")")
    if negative:
        normalized = normalized[1:-1]
    normalized = normalized.replace(",", "")
    try:
        percent = Decimal(normalized)
    except InvalidOperation as exc:
        raise VerificationError(f"invalid percent at source row {source_row_number} field {field_name}: {value!r}") from exc
    if negative:
        percent = -percent
    return percent.quantize(Decimal("0.01"), rounding=ROUND_HALF_EVEN)


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
