#!/usr/bin/env python3
"""Prepare the governed 1150626 TVEDB cycle-2 changed-key import workbook."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import re
import tempfile
from collections import Counter
from datetime import datetime
from pathlib import Path
from zipfile import ZIP_DEFLATED, ZipFile, ZipInfo

from openpyxl import Workbook, load_workbook
from openpyxl.styles import Font, PatternFill


PROFILE = "tvedb-cycle2-1150626"
SOURCE_SHA256 = "16edcf1b48afad0066c2a78738fb14d89bce0603e560d6bd3bfd1b3e85ab4fc1"
BASELINE_SHA256 = "1b1a2418cc77ee0fe534371669a48b21d34eee19301836c5631707fc871b6220"
SHEET_NAME = "第二週期校務評鑑-公開"
OUTPUT_SHEET_NAME = "校務評鑑"
EXPECTED_CHANGED_CODES = (
    "0022", "0033", "0053", "0221", "0222", "1025", "1030", "1031", "1032", "1036",
    "1037", "1038", "1055", "1060", "1072", "1075", "1282", "1283", "1284", "1285",
)
CATEGORIES = (
    "校務治理與發展策略",
    "教師教學品質之確保與支援",
    "學生學習品質之確保與成效提升",
    "自我改善與精進",
    "備註",
)
REQUIRED_HEADERS = (
    "序號",
    "學校代碼",
    "受評時之校名",
    *CATEGORIES[:-1],
)


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def normalized_text(value: object | None) -> str:
    return re.sub(r"\s+", "", "" if value is None else str(value)).strip()


def normalized_value(value: object | None) -> str:
    text = "" if value is None else str(value).strip()
    return text or "-"


def normalized_code(value: object | None) -> str:
    text = "" if value is None else str(value).strip()
    if text.endswith(".0") and text[:-2].isdigit():
        text = text[:-2]
    if not text.isdigit() or len(text) > 4:
        raise ValueError(f"Invalid university id: {value!r}")
    return text.zfill(4)


def locate_header(worksheet) -> tuple[int, dict[str, int]]:
    for row_number, row in enumerate(worksheet.iter_rows(values_only=True), start=1):
        normalized = [normalized_text(value) for value in row]
        if "序號" not in normalized or "學校代碼" not in normalized:
            continue
        mapping: dict[str, int] = {}
        for header in REQUIRED_HEADERS:
            try:
                mapping[header] = normalized.index(header)
            except ValueError as exc:
                raise ValueError(f"Missing required source header: {header}") from exc
        note_matches = [index for index, value in enumerate(normalized) if value.startswith("備註")]
        if len(note_matches) != 1:
            raise ValueError(f"Expected one note column, got {len(note_matches)}")
        mapping["備註"] = note_matches[0]
        return row_number, mapping
    raise ValueError("Could not locate the governed source header row")


def read_school_rows(path: Path) -> list[dict[str, object]]:
    workbook = load_workbook(path, read_only=True, data_only=True)
    if SHEET_NAME not in workbook.sheetnames:
        raise ValueError(f"Missing worksheet: {SHEET_NAME}")
    worksheet = workbook[SHEET_NAME]
    header_row, mapping = locate_header(worksheet)
    rows: list[dict[str, object]] = []
    seen: set[str] = set()
    for values in worksheet.iter_rows(min_row=header_row + 1, values_only=True):
        raw_code = values[mapping["學校代碼"]] if mapping["學校代碼"] < len(values) else None
        if raw_code is None or not str(raw_code).strip():
            continue
        code = normalized_code(raw_code)
        if code in seen:
            raise ValueError(f"Duplicate university id in source: {code}")
        seen.add(code)
        name = str(values[mapping["受評時之校名"]] or "").strip()
        if not name:
            raise ValueError(f"Missing university name for {code}")
        category_values = tuple(normalized_value(values[mapping[category]]) for category in CATEGORIES)
        rows.append({"code": code, "name": name, "values": category_values})
    if len(rows) != 73:
        raise ValueError(f"Expected 73 universities, got {len(rows)}")
    return rows


def build_changed_rows(source_rows: list[dict[str, object]], baseline_rows: list[dict[str, object]]) -> list[tuple[str, ...]]:
    source_by_code = {str(row["code"]): row for row in source_rows}
    baseline_by_code = {str(row["code"]): row for row in baseline_rows}
    if tuple(source_by_code) != tuple(baseline_by_code):
        raise ValueError("Source and baseline university rosters or order differ")
    changed_codes = tuple(
        code for code in source_by_code
        if source_by_code[code]["values"] != baseline_by_code[code]["values"]
    )
    if changed_codes != EXPECTED_CHANGED_CODES:
        raise ValueError(f"Changed university ids do not match the governed profile: {changed_codes}")

    output_rows: list[tuple[str, ...]] = []
    for code in changed_codes:
        source = source_by_code[code]
        values = source["values"]
        if not isinstance(values, tuple):
            raise TypeError(f"Unexpected values representation for {code}")
        for category, value in zip(CATEGORIES, values, strict=True):
            output_rows.append(("2", "113", "117", code, str(source["name"]), category, str(value)))

    counts = Counter(row[6] for row in output_rows if row[5] != "備註")
    note_count = sum(1 for row in output_rows if row[5] == "備註" and row[6] == "-")
    if len(output_rows) != 100 or counts != Counter({"通過": 69, "有條件通過": 11}) or note_count != 20:
        raise ValueError(f"Unexpected governed output distribution: rows={len(output_rows)}, values={dict(counts)}, notes={note_count}")
    return output_rows


def deterministic_zip(source_path: Path, output_path: Path) -> None:
    with ZipFile(source_path, "r") as source_zip:
        entries = []
        for name in sorted(source_zip.namelist()):
            content = source_zip.read(name)
            if name == "docProps/core.xml":
                content = re.sub(
                    rb"(<dcterms:modified[^>]*>)[^<]*(</dcterms:modified>)",
                    lambda match: match.group(1) + b"2026-08-31T00:00:00Z" + match.group(2),
                    content,
                )
            entries.append((name, content, source_zip.getinfo(name)))
    with ZipFile(output_path, "w", compression=ZIP_DEFLATED, compresslevel=9) as output_zip:
        for name, content, original in entries:
            info = ZipInfo(name, date_time=(2026, 8, 31, 0, 0, 0))
            info.compress_type = ZIP_DEFLATED
            info.external_attr = original.external_attr
            info.create_system = original.create_system
            output_zip.writestr(info, content, compress_type=ZIP_DEFLATED, compresslevel=9)


def write_workbook(output_path: Path, rows: list[tuple[str, ...]], source_path: Path, baseline_path: Path) -> None:
    workbook = Workbook()
    worksheet = workbook.active
    worksheet.title = OUTPUT_SHEET_NAME
    worksheet.append(("週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值"))
    for row in rows:
        worksheet.append(row)
    worksheet.freeze_panes = "A2"
    worksheet.auto_filter.ref = f"A1:G{worksheet.max_row}"
    worksheet.column_dimensions["A"].width = 8
    worksheet.column_dimensions["B"].width = 8
    worksheet.column_dimensions["C"].width = 8
    worksheet.column_dimensions["D"].width = 12
    worksheet.column_dimensions["E"].width = 34
    worksheet.column_dimensions["F"].width = 36
    worksheet.column_dimensions["G"].width = 18
    header_fill = PatternFill("solid", fgColor="D9EAF7")
    for cell in worksheet[1]:
        cell.font = Font(bold=True)
        cell.fill = header_fill
    for cell in worksheet["D"]:
        cell.number_format = "@"

    metadata = workbook.create_sheet("轉換資訊")
    metadata.append(("欄位", "值"))
    metadata_rows = (
        ("profile", PROFILE),
        ("source_path", source_path.as_posix()),
        ("source_sha256", SOURCE_SHA256),
        ("baseline_path", baseline_path.as_posix()),
        ("baseline_sha256", BASELINE_SHA256),
        ("changed_school_count", "20"),
        ("output_row_count", "100"),
        ("changed_codes", ",".join(EXPECTED_CHANGED_CODES)),
    )
    for row in metadata_rows:
        metadata.append(row)
    metadata.sheet_state = "hidden"

    workbook.properties.creator = "udb institutional-evaluation governed transformation"
    workbook.properties.created = datetime(2026, 8, 31, 0, 0, 0)
    workbook.properties.modified = datetime(2026, 8, 31, 0, 0, 0)
    output_path.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(suffix=".xlsx", dir=output_path.parent, delete=False) as stream:
        temporary_openpyxl = Path(stream.name)
    with tempfile.NamedTemporaryFile(suffix=".xlsx", dir=output_path.parent, delete=False) as stream:
        temporary_deterministic = Path(stream.name)
    try:
        workbook.save(temporary_openpyxl)
        deterministic_zip(temporary_openpyxl, temporary_deterministic)
        os.replace(temporary_deterministic, output_path)
    finally:
        temporary_openpyxl.unlink(missing_ok=True)
        temporary_deterministic.unlink(missing_ok=True)


def write_receipt(receipt_path: Path, source_path: Path, baseline_path: Path, output_path: Path) -> None:
    receipt = {
        "schema_version": "udb.institutional-evaluation.transformation-receipt.v1",
        "evidence_id": "IE-20260831-1150626-TVEDB-CYCLE2-01",
        "profile": PROFILE,
        "source": {"path": source_path.as_posix(), "sha256": SOURCE_SHA256, "school_count": 73},
        "baseline": {"path": baseline_path.as_posix(), "sha256": BASELINE_SHA256, "school_count": 73},
        "transformation": {
            "strategy": "replace-only-changed-business-keys",
            "changed_school_count": 20,
            "changed_codes": list(EXPECTED_CHANGED_CODES),
            "category_count_per_school": 5,
            "output_row_count": 100,
            "blank_note_normalization": "-",
            "value_counts": {"通過": 69, "有條件通過": 11, "備註:-": 20},
        },
        "output": {
            "path": output_path.as_posix(),
            "sheet": OUTPUT_SHEET_NAME,
            "size_bytes": output_path.stat().st_size,
            "sha256": sha256(output_path),
        },
    }
    receipt_path.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(mode="w", encoding="utf-8", dir=receipt_path.parent, delete=False) as stream:
        json.dump(receipt, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
        temporary_receipt = Path(stream.name)
    os.replace(temporary_receipt, receipt_path)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", required=True, type=Path)
    parser.add_argument("--baseline", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--receipt", required=True, type=Path)
    parser.add_argument("--force", action="store_true")
    args = parser.parse_args()

    for label, path, expected_hash in (
        ("source", args.source, SOURCE_SHA256),
        ("baseline", args.baseline, BASELINE_SHA256),
    ):
        if not path.is_file():
            parser.error(f"{label} file does not exist: {path}")
        actual_hash = sha256(path)
        if actual_hash != expected_hash:
            parser.error(f"{label} sha256 mismatch: expected {expected_hash}, got {actual_hash}")
    for path in (args.output, args.receipt):
        if path.exists() and not args.force:
            parser.error(f"refusing to overwrite existing artifact without --force: {path}")

    source_rows = read_school_rows(args.source)
    baseline_rows = read_school_rows(args.baseline)
    output_rows = build_changed_rows(source_rows, baseline_rows)
    write_workbook(args.output, output_rows, args.source, args.baseline)
    write_receipt(args.receipt, args.source, args.baseline, args.output)
    print(json.dumps({
        "status": "success",
        "profile": PROFILE,
        "output": args.output.as_posix(),
        "output_sha256": sha256(args.output),
        "rows": len(output_rows),
        "receipt": args.receipt.as_posix(),
    }, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
