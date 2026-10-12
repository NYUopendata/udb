"""Independent 教14 114 original-to-normalized parity check.

This oracle reads the approved workbook directly and does not import the
normalizer or its JSON mapping.
"""

import hashlib
import json
from pathlib import Path

from openpyxl import load_workbook


HERE = Path(__file__).resolve().parent.parent
SOURCE = Path(
    "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/"
    "教14.公立學校、政府機關(構)退休再任私立學校人數.xlsx"
)
OUT = Path("/tmp/udb-teacher14-gate2/moe")
EXPECTED_HEADERS = (
    "學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "小計",
    "再任專任教師人數", "再任專任職技人員人數", "再任專任研究人員人數",
)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    normalized = next(OUT.glob("*.normalized.xlsx"))
    manifest = json.loads((HERE / "evidence/normalization-moe.manifest.json").read_text())
    report_path = HERE / "evidence/normalization-moe.validation-report.json"
    report = json.loads(report_path.read_text())
    original_sheet = load_workbook(SOURCE, read_only=True, data_only=True)["工作表1"]
    normalized_sheet = load_workbook(normalized, read_only=True, data_only=True).active
    original = [tuple(row[:9]) for row in original_sheet.iter_rows(values_only=True)]
    flat = [tuple(row[:9]) for row in normalized_sheet.iter_rows(values_only=True)]
    assert original[0] == EXPECTED_HEADERS
    assert flat[0] == EXPECTED_HEADERS
    assert len(original) == len(flat) == 101
    # The shared flat workbook stores numeric Excel cells as decimal text.
    # Preserve the original lexical value for text cells; only render ints.
    def comparable(value):
        return str(value) if isinstance(value, int) and not isinstance(value, bool) else value

    mismatches = [
        (row_no, col_no, a, b)
        for row_no, (source_row, flat_row) in enumerate(zip(original, flat), 1)
        for col_no, (a, b) in enumerate(zip(source_row, flat_row), 1)
        if comparable(a) != b
    ]
    assert not mismatches, mismatches[:5]
    assert manifest["sourceSha256"] == digest(SOURCE)
    assert manifest["configSha256"] == digest(HERE / "normalization-moe.json")
    assert manifest["outputSha256"] == digest(normalized)
    assert manifest["validationReportSha256"] == digest(report_path)
    assert manifest["sourceSheet"] == "工作表1"
    assert manifest["sourceDataStartRow"] == 2
    assert manifest["sourceDataEndRow"] == 101
    assert manifest["dataRowCount"] == 100
    assert manifest["sourceRowMapping"] == {
        "kind": "contiguous", "outputStartRow": 2, "sourceStartRow": 2, "count": 100
    }
    assert manifest["allowedDataRowTransforms"] == []
    assert manifest["appliedDataRowTransforms"] == []
    assert report["success"] is True
    assert all(check["passed"] for check in report["checks"])
    assert report["isolatedRows"] == []
    result = {
        "sourceSha256": digest(SOURCE),
        "configSha256": digest(HERE / "normalization-moe.json"),
        "outputSha256": digest(normalized),
        "validationReportSha256": digest(report_path),
        "sourceRows": 100,
        "normalizedRows": 100,
        "comparedCellsIncludingHeader": 101 * 9,
        "comparedDataCells": 100 * 9,
        "mismatches": len(mismatches),
        "representation": "original integer cells compared as base-10 text; source text compared exactly",
        "sourceRowMapping": manifest["sourceRowMapping"],
        "reportSuccess": report["success"],
        "reportChecksPassed": len(report["checks"]),
        "isolatedRows": len(report["isolatedRows"]),
    }
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
