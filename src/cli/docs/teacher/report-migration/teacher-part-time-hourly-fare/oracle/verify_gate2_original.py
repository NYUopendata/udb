"""Independent original-to-normalized cell check for the two approved 教13 sources."""

from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path

from openpyxl import load_workbook


SOURCES = {
    "tvedb": ("技職司/教13.技專私立學校兼任教師鐘點費.xlsx", "工作表2", 114,
              "d68c66ebd03d0de27dba562e218dec8abed46f553a8becdd869e8501c3928764"),
    "hedb": ("高教司/教13.高教-私立學校兼任教師鐘點費.xlsx", "工作表1", 84,
             "3e9e96a139740d2f269191326cbbf15b687b5c53f34894e6f0aad1c206fe215f"),
}


def digest(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def cells(path: Path, sheet: str | None) -> list[tuple]:
    workbook = load_workbook(path, read_only=True, data_only=True)
    rows = list((workbook[sheet] if sheet else workbook.active).iter_rows(values_only=True))
    workbook.close()
    return rows


def check(base: Path, output: Path, unit: str) -> dict:
    relative, sheet, expected_count, source_sha = SOURCES[unit]
    source = base / relative
    manifests = list(output.glob("*.manifest.json"))
    normalized = list(output.glob("*.normalized.xlsx"))
    reports = list(output.glob("*.validation-report.json"))
    assert len(manifests) == len(normalized) == len(reports) == 1
    manifest_path, flat_path, report_path = manifests[0], normalized[0], reports[0]
    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    report = json.loads(report_path.read_text(encoding="utf-8"))
    assert digest(source) == source_sha == manifest["sourceSha256"]
    assert digest(flat_path) == manifest["outputSha256"]
    assert digest(report_path) == manifest["validationReportSha256"]
    assert report["success"] and all(item["passed"] for item in report["checks"])
    assert manifest["sourceSheet"] == sheet and manifest["dataRowCount"] == expected_count
    assert manifest["sourceRowMapping"] == {"kind": "contiguous", "outputStartRow": 2,
                                            "sourceStartRow": 2, "count": expected_count}
    original_rows = cells(source, sheet)
    flat_rows = cells(flat_path, None)
    assert len(original_rows) == len(flat_rows) == expected_count + 1
    assert original_rows[0][:11] == flat_rows[0][:11]
    compared = 0
    for index in range(1, expected_count + 1):
        for column in range(11):
            original = original_rows[index][column]
            actual = flat_rows[index][column]
            assert str(original) == str(actual), (unit, index + 1, column + 1, original, actual)
            compared += 1
    return {"unit": unit, "sourceRows": expected_count, "comparedCells": compared,
            "sourceSha256": source_sha, "outputSha256": digest(flat_path),
            "manifestSha256": digest(manifest_path), "validationReportSha256": digest(report_path),
            "mismatches": 0}


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--source-root", type=Path, required=True)
    parser.add_argument("--output-root", type=Path, required=True)
    args = parser.parse_args()
    results = [check(args.source_root, args.output_root / unit, unit) for unit in SOURCES]
    print(json.dumps({"schema": "teacher13.gate2.original-parity.v1", "results": results,
                      "sourceRows": sum(x["sourceRows"] for x in results),
                      "comparedCells": sum(x["comparedCells"] for x in results),
                      "mismatches": 0}, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
