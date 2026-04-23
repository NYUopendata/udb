#!/usr/bin/env python3
"""Normalize accounting source Excel sheets into single-sheet acceptance workbooks.

The tool is intentionally read-only for the source workbook. It extracts one
source sheet, flattens the 財2-1 header into a single header row, removes
definition/source-note sections, and writes a deterministic workbook plus
manifest and validation report to an external artifact directory.
"""

from __future__ import annotations

import argparse
import datetime as dt
import hashlib
import json
import posixpath
import re
import sys
import zipfile
from dataclasses import dataclass
from pathlib import Path
from typing import Iterable
from xml.etree import ElementTree as ET


MAIN_NS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
REL_NS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
PKG_REL_NS = "http://schemas.openxmlformats.org/package/2006/relationships"
CONTENT_NS = "http://schemas.openxmlformats.org/package/2006/content-types"

ET.register_namespace("", MAIN_NS)
ET.register_namespace("r", REL_NS)


@dataclass(frozen=True)
class SheetInfo:
    name: str
    relationship_id: str
    path: str


@dataclass(frozen=True)
class NormalizedSheet:
    headers: list[str]
    data_rows: list[list[str]]
    source_header_rows: list[int]
    source_data_start_row: int
    source_data_end_row: int


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Normalize accounting 財2-1 Excel sheet.")
    parser.add_argument("--source", required=True, help="Source .xlsx path.")
    parser.add_argument("--sheet", default="財2-1", help="Source sheet name.")
    parser.add_argument("--out", required=True, help="External artifact output directory.")
    args = parser.parse_args(argv)

    source = Path(args.source).expanduser().resolve()
    out_dir = Path(args.out).expanduser().resolve()
    if not source.exists():
        print(f"source file not found: {source}", file=sys.stderr)
        return 2

    out_dir.mkdir(parents=True, exist_ok=True)
    source_hash_before = sha256_file(source)
    try:
        sheets = read_workbook(source)
    except (KeyError, ValueError, zipfile.BadZipFile, ET.ParseError) as exc:
        print(f"normalization failed: {exc}", file=sys.stderr)
        return 2

    if args.sheet not in sheets:
        print(f"sheet not found: {args.sheet}", file=sys.stderr)
        return 2

    try:
        matrix = read_sheet_matrix(source, sheets[args.sheet])
        normalized = normalize_financial_2_1(matrix)
    except (KeyError, ValueError, zipfile.BadZipFile, ET.ParseError) as exc:
        print(f"normalization failed: {exc}", file=sys.stderr)
        return 2
    data_checksum = checksum_rows(normalized.data_rows)

    base_name = safe_name(f"{source.stem}-{args.sheet}-{data_checksum[:12]}")
    output_xlsx = out_dir / f"{base_name}.normalized.xlsx"
    manifest_path = out_dir / f"{base_name}.manifest.json"
    report_path = out_dir / f"{base_name}.validation-report.json"

    write_single_sheet_xlsx(output_xlsx, args.sheet, [normalized.headers, *normalized.data_rows])
    output_rows = read_sheet_matrix(output_xlsx, read_workbook(output_xlsx)[args.sheet])
    output_data_rows = output_rows[1 : 1 + len(normalized.data_rows)]
    output_data_checksum = checksum_rows(output_data_rows)
    source_hash_after = sha256_file(source)
    output_hash = sha256_file(output_xlsx)

    checks = [
        {
            "name": "source_file_unchanged",
            "passed": source_hash_before == source_hash_after,
            "expected": source_hash_before,
            "actual": source_hash_after,
        },
        {
            "name": "data_row_count_preserved",
            "passed": len(normalized.data_rows) == len(output_data_rows),
            "expected": len(normalized.data_rows),
            "actual": len(output_data_rows),
        },
        {
            "name": "data_cell_checksum_preserved",
            "passed": data_checksum == output_data_checksum,
            "expected": data_checksum,
            "actual": output_data_checksum,
        },
        {
            "name": "single_header_row",
            "passed": len(output_rows) == len(normalized.data_rows) + 1,
            "expected": len(normalized.data_rows) + 1,
            "actual": len(output_rows),
        },
        {
            "name": "definition_sections_removed",
            "passed": not any(is_metadata_row(row) for row in output_rows),
            "expected": False,
            "actual": any(is_metadata_row(row) for row in output_rows),
        },
    ]
    success = all(check["passed"] for check in checks)

    manifest = {
        "schema": "ipweb.accounting.normalized-sheet.v1",
        "generatedUtc": dt.datetime.now(dt.UTC).isoformat(),
        "sourcePath": str(source),
        "sourceSha256": source_hash_after,
        "sourceSheet": args.sheet,
        "sourceHeaderRows": normalized.source_header_rows,
        "sourceDataStartRow": normalized.source_data_start_row,
        "sourceDataEndRow": normalized.source_data_end_row,
        "outputPath": str(output_xlsx),
        "outputSha256": output_hash,
        "headers": normalized.headers,
        "dataRowCount": len(normalized.data_rows),
        "dataChecksum": data_checksum,
    }

    report = {
        "schema": "ipweb.accounting.normalization-validation.v1",
        "success": success,
        "checks": checks,
        "manifestPath": str(manifest_path),
    }

    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")

    print(json.dumps({"success": success, "manifest": str(manifest_path), "report": str(report_path)}, ensure_ascii=False))
    return 0 if success else 3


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


def normalize_financial_2_1(matrix: list[list[str]]) -> NormalizedSheet:
    header_start = find_header_start(matrix)
    header_end = header_start
    if header_start + 1 < len(matrix) and has_detail_header(matrix[header_start + 1]):
        header_end = header_start + 1

    column_count = max(len(row) for row in matrix[header_start : header_end + 1])
    headers = flatten_headers(matrix[header_start : header_end + 1], column_count)
    data_rows: list[list[str]] = []
    source_start = header_end + 2
    source_end = source_start - 1

    for row_index in range(header_end + 1, len(matrix)):
        row = pad_row(matrix[row_index], column_count)
        if is_blank(row) or is_metadata_row(row):
            break
        data_rows.append(row)
        source_end = row_index + 1

    if not data_rows:
        raise ValueError("no data rows found after header")

    return NormalizedSheet(headers, data_rows, list(range(header_start + 1, header_end + 2)), source_start, source_end)


def find_header_start(matrix: list[list[str]]) -> int:
    for index, row in enumerate(matrix):
        normalized = [normalize_header(value) for value in row]
        if "學年度" in normalized and "學校統計處代碼" in normalized:
            return index
        if "年度" in normalized and "學校代碼" in normalized:
            return index
    raise ValueError("財2-1 header row not found")


def has_detail_header(row: list[str]) -> bool:
    details = {"營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "小計"}
    return any(normalize_header(value) in details for value in row)


def flatten_headers(header_rows: list[list[str]], column_count: int) -> list[str]:
    headers: list[str] = []
    for col in range(column_count):
        values = [normalize_header(row[col] if col < len(row) else "") for row in header_rows]
        values = [value for value in values if value]
        if not values:
            headers.append("")
            continue
        if len(values) >= 2 and values[-1] != values[0] and is_detail_header(values[-1]):
            headers.append(values[-1])
            continue
        headers.append(values[-1])
    return headers


def normalize_header(value: str) -> str:
    return re.sub(r"\s+", "", value.strip().replace("（", "(").replace("）", ")").replace("：", ":"))


def is_detail_header(value: str) -> bool:
    return value in {
        "營運活動淨現金流入(出)",
        "投資活動淨現金流入(出)",
        "籌資活動淨現金流入(出)",
        "匯率變動影響數",
        "小計",
    }


def write_single_sheet_xlsx(path: Path, sheet_name: str, rows: list[list[str]]) -> None:
    sheet_xml = build_sheet_xml(rows)
    with zipfile.ZipFile(path, "w", compression=zipfile.ZIP_DEFLATED) as archive:
        archive.writestr("[Content_Types].xml", content_types_xml())
        archive.writestr("_rels/.rels", package_rels_xml())
        archive.writestr("xl/workbook.xml", workbook_xml(sheet_name))
        archive.writestr("xl/_rels/workbook.xml.rels", workbook_rels_xml())
        archive.writestr("xl/worksheets/sheet1.xml", sheet_xml)


def build_sheet_xml(rows: list[list[str]]) -> bytes:
    worksheet = ET.Element(f"{{{MAIN_NS}}}worksheet")
    sheet_data = ET.SubElement(worksheet, f"{{{MAIN_NS}}}sheetData")
    for row_index, row_values in enumerate(rows, start=1):
        row = ET.SubElement(sheet_data, f"{{{MAIN_NS}}}row", {"r": str(row_index)})
        for col_index, value in enumerate(row_values, start=1):
            cell = ET.SubElement(row, f"{{{MAIN_NS}}}c", {"r": f"{column_name(col_index)}{row_index}", "t": "inlineStr"})
            inline = ET.SubElement(cell, f"{{{MAIN_NS}}}is")
            text = ET.SubElement(inline, f"{{{MAIN_NS}}}t")
            text.text = value
    return ET.tostring(worksheet, encoding="utf-8", xml_declaration=True)


def content_types_xml() -> bytes:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="{CONTENT_NS}">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
</Types>
""".encode("utf-8")


def package_rels_xml() -> bytes:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{PKG_REL_NS}">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
</Relationships>
""".encode("utf-8")


def workbook_xml(sheet_name: str) -> bytes:
    workbook = ET.Element(f"{{{MAIN_NS}}}workbook")
    sheets = ET.SubElement(workbook, f"{{{MAIN_NS}}}sheets")
    ET.SubElement(sheets, f"{{{MAIN_NS}}}sheet", {"name": sheet_name, "sheetId": "1", f"{{{REL_NS}}}id": "rId1"})
    return ET.tostring(workbook, encoding="utf-8", xml_declaration=True)


def workbook_rels_xml() -> bytes:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{PKG_REL_NS}">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
</Relationships>
""".encode("utf-8")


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


def column_name(index: int) -> str:
    result = ""
    while index:
        index, remainder = divmod(index - 1, 26)
        result = chr(ord("A") + remainder) + result
    return result


def pad_row(row: list[str], count: int) -> list[str]:
    return [row[index] if index < len(row) else "" for index in range(count)]


def ensure_columns(row: list[str], count: int) -> None:
    row.extend([""] * max(count - len(row), 0))


def trim_empty_tail(row: list[str]) -> list[str]:
    while row and not row[-1]:
        row.pop()
    return row


def trim_empty_tail_rows(rows: list[list[str]]) -> list[list[str]]:
    while rows and is_blank(rows[-1]):
        rows.pop()
    return rows


def is_blank(row: Iterable[str]) -> bool:
    return all(not value.strip() for value in row)


def is_metadata_row(row: Iterable[str]) -> bool:
    first = next((value.strip() for value in row if value.strip()), "")
    return first.startswith(("統計說明", "備註", "資料來源"))


def checksum_rows(rows: list[list[str]]) -> str:
    payload = json.dumps(rows, ensure_ascii=False, separators=(",", ":"))
    return hashlib.sha256(payload.encode("utf-8")).hexdigest()


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def safe_name(value: str) -> str:
    return re.sub(r"[^\w.-]+", "_", value, flags=re.UNICODE).strip("_")


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
