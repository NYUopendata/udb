"""Independent 教4-1 raw workbook oracle; never imports normalization code or mapping."""
from __future__ import annotations

import argparse
from collections import Counter
from decimal import Decimal
from hashlib import sha256
import json
from pathlib import Path

import openpyxl
import xlrd


HEAD = (
    "學年度", "學期", "學校代碼(統計處)", "學校名稱", "姓名", "性別",
    "國籍/地區代碼", "國籍/地區", "編制內/編制外", "專兼任",
    "主聘單位代碼(統計處)", "主聘單位", "合聘單位代碼(統計處)",
    "合聘單位", "教師分類", "借調", "聘書職級", "每周授課時數",
    "任職狀態", "資料庫教師識別碼",
)
HEDB_HEAD = HEAD[:8] + ("編制內/外",) + HEAD[9:19] + ("教師聘任情形", "主聘單位類別")
SOURCES = {
    "tvedb": {"sha": "c5d49c4dc9ffeba7b7b81780bff2454b4f3635338ef532433a20480697300b53", "sheet": "教4-1", "header": HEAD, "first": 2, "count": 30429},
    "hedb": {"sha": "2e29dc732ae903d5cce1d2cca4d2a803c6a71a95ba6ddc607734e31ed9453dad", "sheet": "教1", "header": HEDB_HEAD, "first": 4, "count": 51253},
}


def cell(value: object) -> str:
    if value is None:
        return ""
    if isinstance(value, str):
        return value
    raise AssertionError(f"Unexpected non-string raw cell {type(value).__name__}: {value!r}")


def raw_rows(kind: str, path: Path):
    if kind == "tvedb":
        book = openpyxl.load_workbook(path, read_only=True, data_only=True)
        sheet = book[SOURCES[kind]["sheet"]]
        for row in sheet.iter_rows(min_row=1, values_only=True):
            yield tuple(cell(v) for v in row[:20])
    else:
        book = xlrd.open_workbook(path, on_demand=True)
        sheet = book.sheet_by_name(SOURCES[kind]["sheet"])
        for index in range(sheet.nrows):
            yield tuple(cell(sheet.cell_value(index, col)) for col in range(21))


def digest_row(hasher, original_row: int, values: tuple[str, ...]):
    hasher.update(json.dumps([original_row, *values], ensure_ascii=False, separators=(",", ":")).encode())
    hasher.update(b"\n")


def verify(kind: str, source: Path, flat: Path, manifest_path: Path) -> dict:
    spec = SOURCES[kind]
    source_sha = sha256(source.read_bytes()).hexdigest()
    assert source_sha == spec["sha"]
    manifest = json.loads(manifest_path.read_text())
    assert manifest["sourceSha256"] == source_sha
    assert manifest["sourceSheet"] == spec["sheet"]
    assert manifest["sourceHeaderRows"] == [spec["first"] - 1]
    assert manifest["sourceDataStartRow"] == spec["first"]
    assert manifest["sourceDataEndRow"] == spec["first"] + spec["count"] - 1
    assert manifest["dataRowCount"] == spec["count"]
    assert manifest["outputSha256"] == sha256(flat.read_bytes()).hexdigest()
    assert manifest["sourceRowMapping"] == {"kind": "contiguous", "outputStartRow": 2, "sourceStartRow": spec["first"], "count": spec["count"]}
    conversion = None
    if kind == "hedb":
        conversion = manifest["sourceConversion"]
        assert conversion["kind"] == "libreoffice_xls_to_xlsx"
        assert conversion["toolVersion"]
        assert sha256(Path(conversion["convertedPath"]).read_bytes()).hexdigest() == conversion["convertedSha256"]
    normalized = openpyxl.load_workbook(flat, read_only=True, data_only=True).active.iter_rows(values_only=True)
    original = raw_rows(kind, source)
    for _ in range(spec["first"] - 2):
        next(original)
    raw_header = next(original)
    flat_header = tuple(cell(v) for v in next(normalized))
    assert raw_header == spec["header"] == flat_header
    raw_digest, flat_digest = sha256(), sha256()
    count = zero_count = 0
    hours = Decimal(0)
    value_counts = Counter()
    mismatches = []
    from itertools import zip_longest
    for raw, out in zip_longest(original, normalized):
        count += 1
        if raw is None or out is None:
            mismatches.append({"sourceRow": spec["first"] + count - 1, "reason": "row count"})
            continue
        out = tuple(cell(v) for v in out)
        original_row = spec["first"] + count - 1
        digest_row(raw_digest, original_row, raw)
        digest_row(flat_digest, original_row, out)
        for col, (a, b) in enumerate(zip_longest(raw, out), 1):
            if a != b and len(mismatches) < 20:
                mismatches.append({"sourceRow": original_row, "column": col, "raw": a, "flat": b})
        value_counts[raw] += 1
        value = Decimal(raw[17])
        hours += value
        zero_count += value == 0
    assert count == spec["count"]
    assert not mismatches, mismatches
    assert raw_digest.hexdigest() == flat_digest.hexdigest()
    duplicates = sum(c - 1 for c in value_counts.values() if c > 1)
    return {"sourceKind": kind, "sourceSha256": source_sha, "flatSha256": manifest["outputSha256"],
            "manifestSha256": sha256(manifest_path.read_bytes()).hexdigest(), "originalFirstRow": spec["first"],
            "originalLastRow": spec["first"] + count - 1, "columns": len(spec["header"]), "rows": count,
            "comparedCells": count * len(spec["header"]), "mismatchCount": 0,
            "rawRowDigest": raw_digest.hexdigest(), "flatRowDigest": flat_digest.hexdigest(),
            "classHourSum": str(hours), "zeroHourRows": zero_count, "duplicateValueRows": duplicates,
            "conversionSha256": conversion["convertedSha256"] if conversion else None,
            "parser": "openpyxl 3.1.5 direct XLSX" if kind == "tvedb" else f"xlrd {xlrd.__version__} direct BIFF XLS"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("kind", choices=SOURCES)
    parser.add_argument("source", type=Path)
    parser.add_argument("flat", type=Path)
    parser.add_argument("manifest", type=Path)
    args = parser.parse_args()
    print(json.dumps(verify(args.kind, args.source, args.flat, args.manifest), ensure_ascii=False, indent=2))
