#!/usr/bin/env python3
from __future__ import annotations

import argparse
import json
import re
import sys
from dataclasses import dataclass
from pathlib import Path
from typing import Iterable
from zipfile import ZipFile
import xml.etree.ElementTree as ET


NS = {
    "main": "http://schemas.openxmlformats.org/spreadsheetml/2006/main",
    "rel": "http://schemas.openxmlformats.org/officeDocument/2006/relationships",
    "pkgrel": "http://schemas.openxmlformats.org/package/2006/relationships",
}


@dataclass(frozen=True)
class SchoolRow:
    source_file: str
    source_mtime_ns: int
    row_number: int
    build_type: str
    university_type: str
    university_id: str
    university_name: str

    @property
    def university_key(self) -> str:
        return f"UT-{self.university_id}"


def col_number(cell_ref: str) -> int:
    letters = "".join(ch for ch in cell_ref if ch.isalpha())
    number = 0
    for ch in letters:
        number = number * 26 + (ord(ch.upper()) - ord("A") + 1)
    return number


def read_shared_strings(archive: ZipFile) -> list[str]:
    try:
        raw = archive.read("xl/sharedStrings.xml")
    except KeyError:
        return []

    root = ET.fromstring(raw)
    values: list[str] = []
    for item in root.findall("main:si", NS):
        values.append("".join(text.text or "" for text in item.findall(".//main:t", NS)))
    return values


def read_workbook_sheets(archive: ZipFile) -> list[tuple[str, str]]:
    workbook = ET.fromstring(archive.read("xl/workbook.xml"))
    rels = ET.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
    rel_map = {
        rel.attrib["Id"]: rel.attrib["Target"]
        for rel in rels.findall("pkgrel:Relationship", NS)
    }

    sheets: list[tuple[str, str]] = []
    for sheet in workbook.findall("main:sheets/main:sheet", NS):
        rel_id = sheet.attrib.get(f"{{{NS['rel']}}}id")
        target = rel_map.get(rel_id or "", "")
        if not target.startswith("xl/"):
            target = "xl/" + target.lstrip("/")
        sheets.append((sheet.attrib["name"], target))
    return sheets


def cell_text(cell: ET.Element, shared_strings: list[str]) -> str:
    cell_type = cell.attrib.get("t")
    value = cell.find("main:v", NS)

    if cell_type == "s" and value is not None:
        return shared_strings[int(value.text or "0")]

    if cell_type == "inlineStr":
        return "".join(text.text or "" for text in cell.findall(".//main:t", NS))

    return value.text if value is not None else ""


def read_sheet_rows(archive: ZipFile, sheet_path: str, shared_strings: list[str]) -> Iterable[tuple[int, dict[int, str]]]:
    root = ET.fromstring(archive.read(sheet_path))
    for row in root.findall("main:sheetData/main:row", NS):
        row_number = int(row.attrib.get("r", "0") or "0")
        values: dict[int, str] = {}
        for cell in row.findall("main:c", NS):
            ref = cell.attrib.get("r", "A1")
            text = cell_text(cell, shared_strings).strip()
            if text:
                values[col_number(ref)] = text
        yield row_number, values


def normalize_university_id(raw: str) -> str:
    value = raw.strip()
    if re.fullmatch(r"\d+(?:\.0+)?", value):
        value = str(int(float(value)))
    return value.zfill(4) if value.isdigit() else value


def parse_school_list(path: Path) -> list[SchoolRow]:
    mtime_ns = path.stat().st_mtime_ns
    rows: list[SchoolRow] = []
    with ZipFile(path) as archive:
        shared_strings = read_shared_strings(archive)
        sheet_path = None
        for name, target in read_workbook_sheets(archive):
            if name == "學校清單":
                sheet_path = target
                break
        if sheet_path is None:
            return rows

        header_seen = False
        for row_number, values in read_sheet_rows(archive, sheet_path, shared_strings):
            if values.get(1) == "序號" and values.get(4) == "學校代碼":
                header_seen = True
                continue

            if not header_seen:
                continue

            raw_id = values.get(4, "").strip()
            university_name = values.get(5, "").strip()
            if not raw_id or not university_name:
                continue

            rows.append(
                SchoolRow(
                    source_file=path.name,
                    source_mtime_ns=mtime_ns,
                    row_number=row_number,
                    build_type=values.get(2, "").strip(),
                    university_type=values.get(3, "").strip(),
                    university_id=normalize_university_id(raw_id),
                    university_name=university_name,
                )
            )
    return rows


def sql_literal(value: str) -> str:
    return "N'" + value.replace("'", "''") + "'"


def render_insert_rows(rows: list[SchoolRow], chunk_size: int = 500) -> str:
    chunks: list[str] = []
    for start in range(0, len(rows), chunk_size):
        chunk = rows[start : start + chunk_size]
        values = []
        for row in chunk:
            values.append(
                "    ("
                + ", ".join(
                    [
                        sql_literal(row.university_key),
                        "1",
                        sql_literal(row.university_id),
                        sql_literal(row.university_name),
                        "NULL",
                        "NULL",
                        sql_literal(row.university_type),
                        "NULL",
                        sql_literal(row.build_type),
                        "NULL",
                        "NULL",
                        "'Y'",
                        "CONVERT(varchar(19), sysdatetime(), 120)",
                        "'Robot'",
                        "1",
                        "'N'",
                        "NULL",
                    ]
                )
                + ")"
            )
        chunks.append(
            "INSERT INTO dbo.SYS_B_UNIVERSITY\n"
            "    (UNIVERSITY_KEY, UNIVERSITY_SERIAL_KEY, UNIVERSITY_ID, UNIVERSITY_NAME, SHORT_NAME, ENGLISH_NAME, UNIVERSITY_TYPE, UNIVERSITY_SORT, UNIVERSITY_KIND, WEB_ADDRESS, COMMENT, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY, IS_OLD, CUSTOMIEZ_UNIVERSITY_ID)\n"
            "VALUES\n"
            + ",\n".join(values)
            + ";\n"
        )
    return "\n".join(chunks)


def build_seed(source_dir: Path) -> tuple[list[SchoolRow], dict[str, object]]:
    paths = sorted(
        source_dir.glob("*.xlsx"),
        key=lambda path: (path.stat().st_mtime_ns, path.name),
    )
    if not paths:
        raise SystemExit(f"No .xlsx files found under {source_dir}")

    selected: dict[str, SchoolRow] = {}
    conflicts: list[dict[str, object]] = []
    scanned_files: list[dict[str, object]] = []

    for path in paths:
        rows = parse_school_list(path)
        scanned_files.append(
            {
                "file": path.name,
                "mtime_ns": path.stat().st_mtime_ns,
                "school_rows": len(rows),
            }
        )
        for row in rows:
            previous = selected.get(row.university_id)
            if previous and (
                previous.university_name != row.university_name
                or previous.build_type != row.build_type
                or previous.university_type != row.university_type
            ):
                conflicts.append(
                    {
                        "university_id": row.university_id,
                        "replaced": {
                            "source_file": previous.source_file,
                            "row_number": previous.row_number,
                            "build_type": previous.build_type,
                            "university_type": previous.university_type,
                            "university_name": previous.university_name,
                        },
                        "selected": {
                            "source_file": row.source_file,
                            "row_number": row.row_number,
                            "build_type": row.build_type,
                            "university_type": row.university_type,
                            "university_name": row.university_name,
                        },
                    }
                )
            selected[row.university_id] = row

    rows = sorted(selected.values(), key=lambda row: row.university_id)
    report = {
        "schema": "ipweb.accounting.test-db.university-seed-report.v1",
        "source_dir": str(source_dir),
        "source_order": "mtime_ns_asc_name_asc",
        "conflict_policy": "latest_overwrite",
        "scanned_files": scanned_files,
        "selected_row_count": len(rows),
        "conflict_count": len(conflicts),
        "conflicts": conflicts,
    }
    return rows, report


def render_sql(rows: list[SchoolRow]) -> str:
    if not rows:
        raise SystemExit("No school rows were selected from source workbooks")

    return (
        "USE [$(DB_NAME)];\n"
        "GO\n\n"
        "SET NOCOUNT ON;\n"
        "GO\n\n"
        "SET XACT_ABORT ON;\n"
        "BEGIN TRANSACTION;\n\n"
        "DELETE FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL;\n"
        "DELETE FROM dbo.SYS_B_UNIVERSITY;\n\n"
        f"{render_insert_rows(rows)}\n"
        "INSERT INTO dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL\n"
        "    (UNIVERSITY_KEY, UNIVERSITY_GROUP_KEY, BUILD_TYPE, UNIVERSITY_TYPE, STAT_UNIVERSITY_ID, UNIVERSITY_CHT_NAME, UNIVERSITY_STATE, ACTIVE, IS_OLD)\n"
        "SELECT UNIVERSITY_KEY, UNIVERSITY_KEY, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_ID, UNIVERSITY_NAME, 'Current', ACTIVE, IS_OLD\n"
        "FROM dbo.SYS_B_UNIVERSITY;\n\n"
        "COMMIT TRANSACTION;\n"
        "GO\n"
    )


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--source-dir", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--report", required=True)
    args = parser.parse_args()

    source_dir = Path(args.source_dir).expanduser().resolve()
    output_path = Path(args.output)
    report_path = Path(args.report)

    rows, report = build_seed(source_dir)
    output_path.parent.mkdir(parents=True, exist_ok=True)
    report_path.parent.mkdir(parents=True, exist_ok=True)

    output_path.write_text(render_sql(rows), encoding="utf-8")
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    print(
        json.dumps(
            {
                "schema": "ipweb.accounting.test-db.seed-generation-result.v1",
                "output": str(output_path),
                "report": str(report_path),
                "selected_row_count": report["selected_row_count"],
                "conflict_count": report["conflict_count"],
            },
            ensure_ascii=False,
        )
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())
