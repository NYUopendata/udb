#!/usr/bin/env python3
"""Normalize accounting source Excel sheets into acceptance workbooks.

The tool is intentionally read-only for the source workbook. It reads a JSON
mapping of source file name patterns, sheet names, and flattened headers. Each
matching sheet produces one normalized single-sheet workbook or one classified
failure item.
"""

from __future__ import annotations

import argparse
import datetime as dt

# Python 3.10 compatibility: dt.UTC was added in 3.11
if not hasattr(dt, "UTC"):
    dt.UTC = dt.timezone.utc  # type: ignore[attr-defined]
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
    config_id: str
    headers: list[str]
    data_rows: list[list[str]]
    source_header_rows: list[int]
    source_data_start_row: int
    source_data_end_row: int


@dataclass(frozen=True)
class NormalizationRule:
    id: str
    file_name_pattern: str
    sheet_name: str
    source_headers: list[list[str]]
    headers: list[str]
    stop_before: list[str]
    year_type: str = "N/A"
    data_source: str = "N/A"
    year: int | None = None


class NormalizationError(ValueError):
    def __init__(self, code: str, message: str):
        super().__init__(message)
        self.code = code
        self.message = message


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Normalize accounting Excel sheets from JSON header mappings.")
    parser.add_argument("--source", required=True, help="Source .xlsx path.")
    parser.add_argument("--config", required=True, help="Header mapping JSON path.")
    parser.add_argument("--out", required=True, help="External artifact output directory.")
    args = parser.parse_args(argv)

    source = Path(args.source).expanduser().resolve()
    config_path = Path(args.config).expanduser().resolve()
    out_dir = Path(args.out).expanduser().resolve()
    if not source.exists():
        print(f"source file not found: {source}", file=sys.stderr)
        return 2
    if not config_path.exists():
        print(f"config file not found: {config_path}", file=sys.stderr)
        return 2

    out_dir.mkdir(parents=True, exist_ok=True)
    source_hash_before = sha256_file(source)
    try:
        sheets = read_workbook(source)
        config = load_config(config_path)
    except (KeyError, ValueError, zipfile.BadZipFile, ET.ParseError) as exc:
        print(f"normalization failed: {exc}", file=sys.stderr)
        return 2

    matching_rules = find_matching_rules(config, source.name)
    if not matching_rules:
        batch = create_batch_result(
            source,
            source_hash_before,
            [],
            [
                failure_item(
                    config_id=None,
                    sheet_name=None,
                    code="NoMatchingConfig",
                    message=f"No config mapping matched source file '{source.name}'.",
                )
            ],
        )
        print(json.dumps(batch, ensure_ascii=False))
        return 2

    succeeded: list[dict] = []
    failed: list[dict] = []
    for rule in matching_rules:
        if rule.sheet_name not in sheets:
            failed.append(failure_item(rule.id, rule.sheet_name, "SheetNotFound", f"Sheet '{rule.sheet_name}' was not found."))
            continue

        try:
            matrix = read_sheet_matrix(source, sheets[rule.sheet_name])
            normalized = normalize_with_rule(matrix, rule)
            succeeded.append(write_normalized_artifacts(source, out_dir, rule, normalized, source_hash_before))
        except NormalizationError as exc:
            failed.append(failure_item(rule.id, rule.sheet_name, exc.code, exc.message))
        except (KeyError, ValueError, zipfile.BadZipFile, ET.ParseError) as exc:
            failed.append(failure_item(rule.id, rule.sheet_name, "NormalizationFailed", str(exc)))

    batch = create_batch_result(source, sha256_file(source), succeeded, failed)
    print(json.dumps(batch, ensure_ascii=False))
    if failed:
        return 3
    return 0


def load_config(path: Path) -> list[NormalizationRule]:
    payload = json.loads(path.read_text(encoding="utf-8"))
    if payload.get("schema") != "ipweb.accounting.normalization-config.v1":
        raise ValueError("unsupported normalization config schema")

    mappings = payload.get("mappings")
    if not isinstance(mappings, list) or not mappings:
        raise ValueError("normalization config requires non-empty mappings")

    rules: list[NormalizationRule] = []
    for index, mapping in enumerate(mappings):
        config_id = str(mapping.get("id") or "").strip()
        file_name_pattern = str(mapping.get("fileNamePattern") or "").strip()
        sheet_name = str(mapping.get("sheetName") or "")
        source_headers = mapping.get("sourceHeaders")
        headers = mapping.get("headers")
        stop_before = mapping.get("stopBefore", ["統計說明", "備註", "資料來源"])

        if not config_id:
            raise ValueError(f"mapping[{index}] requires id")
        if not file_name_pattern:
            raise ValueError(f"mapping[{index}] requires fileNamePattern")
        if not sheet_name.strip():
            raise ValueError(f"mapping[{index}] requires sheetName")
        if not isinstance(source_headers, list) or not source_headers:
            raise ValueError(f"mapping[{index}] requires non-empty sourceHeaders")
        if not all(isinstance(row, list) and row and all(isinstance(header, str) and header.strip() for header in row) for row in source_headers):
            raise ValueError(f"mapping[{index}] sourceHeaders must be non-empty string arrays")
        if not isinstance(headers, list) or not headers or not all(isinstance(header, str) and header.strip() for header in headers):
            raise ValueError(f"mapping[{index}] requires non-empty string headers")
        if not isinstance(stop_before, list) or not all(isinstance(value, str) and value.strip() for value in stop_before):
            raise ValueError(f"mapping[{index}] stopBefore must be string array")

        target = mapping.get("target") or {}
        year_type = str(target.get("yearType") or "N/A").strip()
        data_source = str(target.get("dataSource") or "N/A").strip()
        raw_year = target.get("year")
        year = int(raw_year) if raw_year is not None else None

        re.compile(file_name_pattern)
        rules.append(
            NormalizationRule(
                config_id,
                file_name_pattern,
                sheet_name,
                [[normalize_header(header) for header in row] for row in source_headers],
                [normalize_header(header) for header in headers],
                [value.strip() for value in stop_before],
                year_type,
                data_source,
                year,
            )
        )

    return rules


def find_matching_rules(config: list[NormalizationRule], source_file_name: str) -> list[NormalizationRule]:
    return [rule for rule in config if re.search(rule.file_name_pattern, source_file_name)]


def normalize_with_rule(matrix: list[list[str]], rule: NormalizationRule) -> NormalizedSheet:
    header_index = find_header_block(matrix, rule.source_headers)
    header_row_count = len(rule.source_headers)
    data_start_index = header_index + header_row_count
    data_rows: list[list[str]] = []
    source_start = data_start_index + 1
    source_end = source_start - 1

    for row_index in range(data_start_index, len(matrix)):
        row = trim_empty_tail(list(matrix[row_index]))
        if is_blank(row) or is_metadata_row(row, rule.stop_before):
            break
        if len(row) > len(rule.headers):
            raise NormalizationError(
                "ColumnCountMismatch",
                f"Sheet '{rule.sheet_name}' row {row_index + 1} column count mismatch: expected {len(rule.headers)}, actual {len(row)}.",
            )
        data_rows.append(pad_row(row, len(rule.headers)))
        source_end = row_index + 1

    if not data_rows:
        raise NormalizationError("NoDataRows", f"Sheet '{rule.sheet_name}' has no data rows after the mapped header.")

    source_header_rows = list(range(header_index + 1, header_index + header_row_count + 1))
    headers = list(rule.headers)
    rows = data_rows
    if rule.year is not None and "年度" not in headers:
        headers = ["年度"] + headers
        rows = [[str(rule.year)] + row for row in rows]
    return NormalizedSheet(rule.id, headers, rows, source_header_rows, source_start, source_end)


def find_header_block(matrix: list[list[str]], source_headers: list[list[str]]) -> int:
    for start_index in range(0, len(matrix) - len(source_headers) + 1):
        matched = True
        for offset, expected in enumerate(source_headers):
            row = normalize_header_row(matrix[start_index + offset])
            if row != expected:
                matched = False
                break
        if matched:
            return start_index
    raise NormalizationError("HeaderRowNotFound", "No row block matched the configured sourceHeaders array.")


def normalize_header_row(row: list[str]) -> list[str]:
    return [normalize_header(value) for value in trim_empty_tail(list(row))]


def write_normalized_artifacts(
    source: Path,
    out_dir: Path,
    rule: NormalizationRule,
    normalized: NormalizedSheet,
    source_hash_before: str,
) -> dict:
    data_checksum = checksum_rows(normalized.data_rows)

    year_type_prefix = {"SY": "私立學校", "FY": "公立學校"}.get(rule.year_type, "")
    data_source_prefix = {"ACCOUNTING": "會計處"}.get(rule.data_source, "")
    prefix = safe_name("-".join(p for p in [year_type_prefix, data_source_prefix] if p))
    raw_base = f"{source.stem}-{rule.sheet_name}-{rule.id}-{data_checksum[:12]}"
    base_name = f"{prefix}-{safe_name(raw_base)}" if prefix else safe_name(raw_base)
    output_xlsx = out_dir / f"{base_name}.normalized.xlsx"
    manifest_path = out_dir / f"{base_name}.manifest.json"
    report_path = out_dir / f"{base_name}.validation-report.json"

    write_single_sheet_xlsx(output_xlsx, rule.sheet_name, [normalized.headers, *normalized.data_rows])
    output_rows = read_sheet_matrix(output_xlsx, read_workbook(output_xlsx)[rule.sheet_name])
    output_data_rows = [pad_row(trim_empty_tail(row), len(normalized.headers)) for row in output_rows[1 : 1 + len(normalized.data_rows)]]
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
        "schema": "ipweb.accounting.normalized-sheet.v2",
        "configId": normalized.config_id,
        "generatedUtc": dt.datetime.now(dt.UTC).isoformat(),
        "sourcePath": str(source),
        "sourceSha256": source_hash_after,
        "sourceSheet": rule.sheet_name,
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

    if not success:
        raise NormalizationError("ValidationFailed", f"Validation checks failed for sheet '{rule.sheet_name}'.")

    return {
        "id": rule.id,
        "sheetName": rule.sheet_name,
        "outputPath": str(output_xlsx),
        "manifestPath": str(manifest_path),
        "validationReportPath": str(report_path),
        "dataRowCount": len(normalized.data_rows),
        "dataChecksum": data_checksum,
    }


def create_batch_result(source: Path, source_sha256: str, succeeded: list[dict], failed: list[dict]) -> dict:
    return {
        "schema": "ipweb.accounting.normalization-batch-result.v1",
        "success": bool(succeeded) and not failed,
        "sourcePath": str(source),
        "sourceSha256": source_sha256,
        "succeeded": succeeded,
        "failed": failed,
    }


def failure_item(config_id: str | None, sheet_name: str | None, code: str, message: str) -> dict:
    return {
        "id": config_id,
        "sheetName": sheet_name,
        "code": code,
        "message": message,
    }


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


def normalize_header(value: str) -> str:
    return re.sub(r"\s+", "", value.strip().replace("（", "(").replace("）", ")").replace("：", ":"))


def write_single_sheet_xlsx(path: Path, sheet_name: str, rows: list[list[str]]) -> None:
    write_workbook(path, {sheet_name: rows})


def write_workbook(path: Path, sheets: dict[str, list[list[str]]]) -> None:
    if not sheets:
        raise ValueError("workbook requires at least one sheet")

    with zipfile.ZipFile(path, "w", compression=zipfile.ZIP_DEFLATED) as archive:
        archive.writestr("[Content_Types].xml", content_types_xml(len(sheets)))
        archive.writestr("_rels/.rels", package_rels_xml())
        archive.writestr("xl/workbook.xml", workbook_xml(list(sheets)))
        archive.writestr("xl/_rels/workbook.xml.rels", workbook_rels_xml(len(sheets)))
        for index, rows in enumerate(sheets.values(), start=1):
            archive.writestr(f"xl/worksheets/sheet{index}.xml", build_sheet_xml(rows))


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


def content_types_xml(sheet_count: int) -> bytes:
    sheet_overrides = "\n".join(
        f'  <Override PartName="/xl/worksheets/sheet{index}.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>'
        for index in range(1, sheet_count + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="{CONTENT_NS}">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
{sheet_overrides}
</Types>
""".encode("utf-8")


def package_rels_xml() -> bytes:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{PKG_REL_NS}">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
</Relationships>
""".encode("utf-8")


def workbook_xml(sheet_names: list[str]) -> bytes:
    workbook = ET.Element(f"{{{MAIN_NS}}}workbook")
    sheets = ET.SubElement(workbook, f"{{{MAIN_NS}}}sheets")
    for index, sheet_name in enumerate(sheet_names, start=1):
        ET.SubElement(sheets, f"{{{MAIN_NS}}}sheet", {"name": sheet_name, "sheetId": str(index), f"{{{REL_NS}}}id": f"rId{index}"})
    return ET.tostring(workbook, encoding="utf-8", xml_declaration=True)


def workbook_rels_xml(sheet_count: int) -> bytes:
    relationships = "\n".join(
        f'  <Relationship Id="rId{index}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet{index}.xml"/>'
        for index in range(1, sheet_count + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{PKG_REL_NS}">
{relationships}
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


def is_metadata_row(row: Iterable[str], stop_before: Iterable[str] | None = None) -> bool:
    stop_markers = tuple(stop_before or ("統計說明", "備註", "資料來源"))
    first = next((value.strip() for value in row if value.strip()), "")
    return first.startswith(stop_markers)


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
