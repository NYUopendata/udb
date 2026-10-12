#!/usr/bin/env python3
"""Verify cash-flow MSSQL persistence against the source XLSX workbook."""

from __future__ import annotations

from oracles.identity import add_identity_arguments, project_identity, validate_identity

import argparse
import json
import os
import posixpath
import re
import subprocess
import sys
import zipfile
from dataclasses import dataclass
from decimal import Decimal, InvalidOperation
from pathlib import Path
from typing import Iterable
from xml.etree import ElementTree as ET


MAIN_NS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
REL_NS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"

NUMERIC_COLUMNS = [
    "RPT_SEQ",
    "AVAILABLE_FUNDS",
    "BUSINESS",
    "INVESTMENT",
    "FINANCING",
    "REMITTANCE_SPREAD",
    "TOTAL",
]

OUTPUT_COLUMNS = [
    "RPT_SEQ",
    "CASH_FLOWS_KEY",
    "CASH_FLOWS_SERIAL_KEY",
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
class SheetInfo:
    name: str
    relationship_id: str
    path: str


@dataclass(frozen=True)
class SourceRow:
    source_row_number: int
    university_id: str
    values: dict[str, str | Decimal]


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Verify ACCOUNTING_CASH_FLOWS_STATEMENT against source XLSX.")
    parser.add_argument("--xlsx", required=True, help="Source workbook path.")
    parser.add_argument("--sheet", default="財2-1", help="Worksheet name.")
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
        university_map = read_university_map(args)
        seq_value = read_sequence_value(args)
        result = compare(expected_rows, database_rows, university_map, expected_start, seq_value)
    except (VerificationError, ValueError, zipfile.BadZipFile, ET.ParseError, subprocess.CalledProcessError) as exc:
        message = str(exc)
        if isinstance(exc, subprocess.CalledProcessError):
            message = (exc.stderr or exc.stdout or str(exc)).strip()
        result = {
            "schema": "ipweb.accounting.cash-flows.mssql-acceptance.v1",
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

    sheets = read_workbook(path)
    if sheet_name not in sheets:
        raise VerificationError(f"worksheet not found: {sheet_name}")

    matrix = read_sheet_matrix(path, sheets[sheet_name])
    header_index = find_header_index(matrix)
    headers = trim_empty_tail(matrix[header_index])
    header_map = build_header_map(headers)
    data_source = infer_data_source(path.name)
    year_type = infer_year_type(path.name)
    rows: list[SourceRow] = []

    for row_index in range(header_index + 1, len(matrix)):
        row = pad_row(matrix[row_index], len(headers))
        if is_blank(row) or is_metadata_row(row):
            break

        source_row_number = row_index + 1
        university_id = normalize_university_id(get_required(row, header_map, "UniversityId"), source_row_number)
        values: dict[str, str | Decimal] = {
            "RPT_SEQ": str(len(rows)),
            "CASH_FLOWS_KEY": f"{expected_start + len(rows) + 1:012X}",
            "CASH_FLOWS_SERIAL_KEY": "1",
            "YEAR": str(parse_year(get_required(row, header_map, "Year"), source_row_number)),
            "YEAR_TYPE": year_type,
            "DATA_SOURCE": data_source,
            "UNIVERSITY_KEY": "",
            "AVAILABLE_FUNDS": parse_amount(get_required(row, header_map, "AvailableFunds"), source_row_number, "AvailableFunds"),
            "BUSINESS": parse_amount(get_required(row, header_map, "Business"), source_row_number, "Business"),
            "INVESTMENT": parse_amount(get_required(row, header_map, "Investment"), source_row_number, "Investment"),
            "FINANCING": parse_amount(get_required(row, header_map, "Financing"), source_row_number, "Financing"),
            "REMITTANCE_SPREAD": parse_amount(get_required(row, header_map, "RemittanceSpread"), source_row_number, "RemittanceSpread"),
            "TOTAL": parse_amount(get_required(row, header_map, "Total"), source_row_number, "Total"),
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
                actual_decimal = parse_database_decimal(actual_value, column, index + 1)
                if expected_decimal != actual_decimal:
                    mismatches.append(cell_mismatch(index, expected_row.source_row_number, column, format_decimal(expected_decimal), format_decimal(actual_decimal)))
            else:
                if str(expected_value) != actual_value:
                    mismatches.append(cell_mismatch(index, expected_row.source_row_number, column, str(expected_value), actual_value))

    if seq_value != expected_start + expected_database_count:
        mismatches.append(
            {
                "scope": "sys_sequence",
                "column": "NOW_VALUE",
                "expected": expected_start + expected_database_count,
                "actual": seq_value,
            }
        )

    numeric_sums: dict[str, dict[str, str]] = {}
    for column in NUMERIC_COLUMNS:
        source_sum = sum((Decimal(str(row.values[column])) for row in expected_rows), Decimal("0"))
        database_sum = sum((parse_database_decimal(row.get(column, ""), column, index + 1) for index, row in enumerate(database_rows)), Decimal("0"))
        numeric_sums[column] = {
            "source": format_decimal(source_sum),
            "database": format_decimal(database_sum),
            "matched": source_sum == database_sum,
        }
        if source_sum != database_sum:
            mismatches.append(
                {
                    "scope": "numeric_sum",
                    "column": column,
                    "expected": format_decimal(source_sum),
                    "actual": format_decimal(database_sum),
                }
            )

    return {
        "schema": "ipweb.accounting.cash-flows.mssql-acceptance.v1",
        "success": not mismatches,
        "sourceRowCount": len(expected_rows),
        "databaseRowCount": len(database_rows),
        "expectedStartNowValue": expected_start,
        "actualSeqRptNowValue": seq_value,
        "numericSums": numeric_sums,
        "mismatches": mismatches,
    }


def cell_mismatch(index: int, source_row_number: int, column: str, expected: str, actual: str) -> dict:
    return {
        "scope": "cell",
        "rowIndex": index,
        "sourceRowNumber": source_row_number,
        "column": column,
        "expected": expected,
        "actual": actual,
    }


def read_database_rows(args: argparse.Namespace) -> list[dict[str, str]]:
    query = """
SET NOCOUNT ON;
SELECT
  CAST(RPT_SEQ AS varchar(20)),
  CASH_FLOWS_KEY,
  CAST(CASH_FLOWS_SERIAL_KEY AS varchar(20)),
  CAST([YEAR] AS varchar(20)),
  YEAR_TYPE,
  DATA_SOURCE,
  UNIVERSITY_KEY,
  CONVERT(varchar(80), CAST(AVAILABLE_FUNDS AS decimal(38,5))),
  CONVERT(varchar(80), CAST(BUSINESS AS decimal(38,5))),
  CONVERT(varchar(80), CAST(INVESTMENT AS decimal(38,5))),
  CONVERT(varchar(80), CAST(FINANCING AS decimal(38,5))),
  CONVERT(varchar(80), CAST(REMITTANCE_SPREAD AS decimal(38,5))),
  CONVERT(varchar(80), CAST(TOTAL AS decimal(38,5))),
  HAVE_DATA,
  ACTIVE,
  TRX_USER_KEY,
  CAST(TRX_USER_SERIAL_KEY AS varchar(20))
FROM dbo.ACCOUNTING_CASH_FLOWS_STATEMENT
ORDER BY RPT_SEQ,CASH_FLOWS_KEY,CASH_FLOWS_SERIAL_KEY;
""".strip()
    lines = run_sqlcmd(args, query)
    rows: list[dict[str, str]] = []
    for line in lines:
        values = line.split("\t")
        if len(values) != len(OUTPUT_COLUMNS):
            raise VerificationError(f"unexpected cash-flow query column count: {len(values)} in {line!r}")
        rows.append(dict(zip(OUTPUT_COLUMNS, values, strict=True)))
    return rows


def read_university_map(args: argparse.Namespace) -> dict[str, str]:
    query = """
SET NOCOUNT ON;
SELECT DISTINCT
  RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4),
  u.UNIVERSITY_KEY,
  u.UNIVERSITY_NAME
FROM dbo.SYS_B_UNIVERSITY u
WHERE u.ACTIVE='Y' AND ISNULL(u.IS_OLD,'N') <> 'Y';
""".strip()
    result: dict[str, str] = {}
    candidates: dict[str, tuple[str, str]] = {}
    for line in run_sqlcmd(args, query):
        values = line.split("\t")
        if len(values) != 3:
            raise VerificationError(f"unexpected university query column count: {len(values)} in {line!r}")
        candidate = (values[1].strip(), values[2].strip())
        if values[0] in candidates and candidates[values[0]] != candidate:
            raise VerificationError(f"ambiguous source university reference: {values[0]}")
        candidates[values[0]] = candidate
        result[values[0]] = candidate[0]
    return result


def read_sequence_value(args: argparse.Namespace) -> int:
    query = "SET NOCOUNT ON; SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT';"
    lines = run_sqlcmd(args, query)
    if len(lines) != 1:
        raise VerificationError(f"expected one SYS_SEQ row, actual {len(lines)}")
    return int(lines[0])


def run_sqlcmd(args: argparse.Namespace, query: str) -> list[str]:
    command = [
        "docker",
        "exec",
        "-e",
        "SQLCMDPASSWORD",
        args.container,
        "/opt/mssql-tools18/bin/sqlcmd",
        "-S",
        "localhost",
        "-U",
        args.user,
        "-b",
        "-C",
        "-d",
        args.database,
        "-h",
        "-1",
        "-W",
        "-s",
        "\t",
        "-Q",
        query,
    ]
    completed = subprocess.run(command, check=True, capture_output=True, text=True,
                               env=dict(os.environ, SQLCMDPASSWORD=args.password))
    return [
        line.strip()
        for line in completed.stdout.splitlines()
        if line.strip() and not line.strip().startswith("(")
    ]


ALIASES: dict[str, list[str]] = {
    "Year": ["年度", "學年度"],
    "EstablishmentType": ["設立別"],
    "SchoolCategory": ["學校類別"],
    "UniversityId": ["學校代碼", "學校統計處代碼"],
    "UniversityName": ["學校名稱"],
    "AvailableFunds": ["學校可用資金", "私立學校可用資金", "私立學校可用資金(單位:千元)"],
    "Business": ["業務活動之淨現金流入(出)", "業務活動淨現金流入(出)", "營運活動淨現金流入(出)"],
    "Investment": ["投資活動之淨現金流入(出)", "投資活動淨現金流入(出)"],
    "Financing": ["融資活動之淨現金流入(出)", "融資活動淨現金流入(出)", "籌資活動淨現金流入(出)"],
    "RemittanceSpread": ["匯率變動影響數"],
    "Total": ["合計", "小計"],
}

REQUIRED_FIELDS = [
    "Year",
    "UniversityId",
    "AvailableFunds",
    "Business",
    "Investment",
    "Financing",
    "RemittanceSpread",
    "Total",
]


def build_header_map(headers: list[str]) -> dict[str, int]:
    normalized_headers = [normalize_header(header) for header in headers]
    result: dict[str, int] = {}
    for field, aliases in ALIASES.items():
        normalized_aliases = {normalize_header(alias) for alias in aliases}
        for index, header in enumerate(normalized_headers):
            if header in normalized_aliases:
                result[field] = index
                break

    missing = [field for field in REQUIRED_FIELDS if field not in result]
    if missing:
        raise VerificationError(f"missing required headers: {','.join(missing)}")
    return result


def count_known_headers(headers: Iterable[str]) -> int:
    known = {normalize_header(alias) for aliases in ALIASES.values() for alias in aliases}
    normalized_headers = {normalize_header(header) for header in headers}
    return sum(1 for header in known if header in normalized_headers)


def find_header_index(matrix: list[list[str]]) -> int:
    for index, row in enumerate(matrix):
        if count_known_headers(row) >= 3:
            return index
    for index, row in enumerate(matrix):
        if not is_blank(row):
            return index
    return 0


def get_required(row: list[str], header_map: dict[str, int], field: str) -> str:
    index = header_map[field]
    value = row[index].strip() if index < len(row) else ""
    if not value:
        raise VerificationError(f"missing source value for {field}")
    return value


def parse_year(value: str, source_row_number: int) -> int:
    normalized = value.replace("學年度", "").strip()
    try:
        return int(normalized)
    except ValueError as exc:
        raise VerificationError(f"invalid year at source row {source_row_number}: {value!r}") from exc


def parse_amount(value: str, source_row_number: int, field: str) -> Decimal:
    normalized = (
        value.strip()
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
        amount = Decimal(normalized)
    except InvalidOperation as exc:
        raise VerificationError(f"invalid amount at source row {source_row_number} field {field}: {value!r}") from exc
    return -amount if negative else amount


def parse_database_decimal(value: str, column: str, row_number: int) -> Decimal:
    try:
        return Decimal(value)
    except InvalidOperation as exc:
        raise VerificationError(f"invalid database decimal row {row_number} column {column}: {value!r}") from exc


def normalize_university_id(value: str, source_row_number: int) -> str:
    normalized = value.strip()
    if not normalized:
        raise VerificationError(f"missing university id at source row {source_row_number}")
    return normalized.zfill(4) if normalized.isdigit() else normalized


def infer_year_type(file_name: str) -> str:
    if re.search("私.*校", file_name):
        return "SY"
    if re.search("公.*校", file_name):
        return "FY"
    return "N/A"


def infer_data_source(file_name: str) -> str:
    if re.search("教.*育.*部", file_name):
        return "MOE"
    if re.search("高.*教", file_name):
        return "HEDB"
    if re.search("技.*專", file_name):
        return "TVEDB"
    if re.search("統.*計.*處", file_name):
        return "STAT"
    if re.search("會.*計.*處", file_name):
        return "ACCOUNTING"
    return "N/A"


def format_decimal(value: Decimal) -> str:
    if value == value.to_integral():
        return str(value.quantize(Decimal("1")))
    return format(value.normalize(), "f")


def read_workbook(path: Path) -> dict[str, SheetInfo]:
    with zipfile.ZipFile(path) as archive:
        workbook = ET.fromstring(archive.read("xl/workbook.xml"))
        relationships = ET.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
        rels = {
            rel.attrib["Id"]: rel.attrib["Target"]
            for rel in relationships
            if rel.attrib.get("Type", "").endswith("/worksheet")
        }

        sheets: dict[str, SheetInfo] = {}
        for sheet in workbook.findall(f".//{{{MAIN_NS}}}sheet"):
            name = sheet.attrib["name"]
            rid = sheet.attrib[f"{{{REL_NS}}}id"]
            target = rels[rid]
            sheet_path = "xl/" + target if not target.startswith("/") else target.lstrip("/")
            sheet_path = posixpath.normpath(sheet_path)
            sheets[name] = SheetInfo(name, rid, sheet_path)
        return sheets


def read_sheet_matrix(path: Path, sheet: SheetInfo) -> list[list[str]]:
    with zipfile.ZipFile(path) as archive:
        shared_strings = read_shared_strings(archive)
        root = ET.fromstring(archive.read(sheet.path))
        rows: dict[int, dict[int, str]] = {}
        max_col = 0

        for row in root.findall(f".//{{{MAIN_NS}}}row"):
            row_number = int(row.attrib.get("r", "0"))
            cells: dict[int, str] = {}
            for cell in row.findall(f"{{{MAIN_NS}}}c"):
                reference = cell.attrib.get("r", "A1")
                col = column_index(reference)
                max_col = max(max_col, col)
                cells[col] = read_cell_text(cell, shared_strings)
            rows[row_number] = cells

        matrix = []
        for row_number in range(1, max(rows.keys(), default=0) + 1):
            cells = rows.get(row_number, {})
            matrix.append([cells.get(col, "") for col in range(max_col + 1)])

        fill_merged_cells(root, matrix)
        return trim_empty_tail_rows([trim_empty_tail(row) for row in matrix])


def read_shared_strings(archive: zipfile.ZipFile) -> list[str]:
    try:
        root = ET.fromstring(archive.read("xl/sharedStrings.xml"))
    except KeyError:
        return []
    return ["".join(item.itertext()) for item in root.findall(f"{{{MAIN_NS}}}si")]


def read_cell_text(cell: ET.Element, shared_strings: list[str]) -> str:
    cell_type = cell.attrib.get("t")
    if cell_type == "s":
        value = cell.findtext(f"{{{MAIN_NS}}}v", default="")
        return shared_strings[int(value)] if value else ""
    if cell_type == "inlineStr":
        inline = cell.find(f"{{{MAIN_NS}}}is")
        return "".join(inline.itertext()) if inline is not None else ""
    return cell.findtext(f"{{{MAIN_NS}}}v", default="")


def fill_merged_cells(root: ET.Element, matrix: list[list[str]]) -> None:
    for merge in root.findall(f".//{{{MAIN_NS}}}mergeCell"):
        ref = merge.attrib.get("ref", "")
        if ":" not in ref:
            continue
        start_ref, end_ref = ref.split(":", 1)
        start_row, start_col = cell_position(start_ref)
        end_row, end_col = cell_position(end_ref)
        if start_row >= len(matrix) or start_col >= len(matrix[start_row]):
            continue
        value = matrix[start_row][start_col]
        for row_index in range(start_row, min(end_row + 1, len(matrix))):
            ensure_columns(matrix[row_index], end_col + 1)
            for col_index in range(start_col, end_col + 1):
                if not matrix[row_index][col_index]:
                    matrix[row_index][col_index] = value


def cell_position(reference: str) -> tuple[int, int]:
    match = re.match(r"([A-Z]+)(\d+)", reference)
    if not match:
        return 0, 0
    return int(match.group(2)) - 1, column_index(reference)


def column_index(reference: str) -> int:
    letters = re.match(r"([A-Z]+)", reference.upper())
    if not letters:
        return 0
    index = 0
    for char in letters.group(1):
        index = index * 26 + ord(char) - ord("A") + 1
    return index - 1


def pad_row(row: list[str], count: int) -> list[str]:
    return [row[index] if index < len(row) else "" for index in range(count)]


def ensure_columns(row: list[str], count: int) -> None:
    row.extend([""] * max(count - len(row), 0))


def trim_empty_tail(row: list[str]) -> list[str]:
    trimmed = list(row)
    while trimmed and not trimmed[-1]:
        trimmed.pop()
    return trimmed


def trim_empty_tail_rows(rows: list[list[str]]) -> list[list[str]]:
    trimmed = list(rows)
    while trimmed and is_blank(trimmed[-1]):
        trimmed.pop()
    return trimmed


def is_blank(row: Iterable[str]) -> bool:
    return all(not value.strip() for value in row)


def is_metadata_row(row: Iterable[str]) -> bool:
    first = next((value.strip() for value in row if value.strip()), "")
    return first.startswith(("統計說明", "備註", "資料來源"))


def normalize_header(value: str) -> str:
    return re.sub(r"\s+", "", value.strip().replace("（", "(").replace("）", ")").replace("：", ":").replace(" ", "").replace("\u3000", ""))


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
