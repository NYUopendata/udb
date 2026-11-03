"""Read the 教18 original workbook independently of normalization mapping/code."""
import hashlib
import json
import sys
from pathlib import Path

from openpyxl import load_workbook


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def canonical(value):
    return "" if value is None else str(value)


def main():
    source, flat, manifest, report = map(Path, sys.argv[1:5])
    original_rows = list(load_workbook(source, read_only=True, data_only=True)["工作表1"].values)
    normalized_rows = list(load_workbook(flat, read_only=True, data_only=True).active.values)
    assert len(original_rows) == len(normalized_rows) == 101
    assert all(len(row) >= 10 for row in original_rows + normalized_rows)
    differences = [(i + 1, j + 1) for i in range(101) for j in range(10)
                   if canonical(original_rows[i][j]) != canonical(normalized_rows[i][j])]
    assert not differences, differences[:10]
    metadata = json.loads(manifest.read_text())
    validation = json.loads(report.read_text())
    assert metadata["sourceSha256"] == sha(source)
    assert metadata["outputSha256"] == sha(flat)
    assert metadata["validationReportSha256"] == sha(report)
    assert metadata["dataRowCount"] == 100
    assert metadata["sourceRowMapping"] == {
        "kind": "contiguous", "sourceStartRow": 2, "outputStartRow": 2, "count": 100
    }
    assert validation["success"] and not validation["isolatedRows"]
    assert all(check["passed"] for check in validation["checks"])
    print(json.dumps({"originalRows": 100, "headerCellsCompared": 10,
                      "dataCellsCompared": 1000, "differences": 0,
                      "sourceSha256": sha(source), "flatSha256": sha(flat),
                      "manifestSha256": sha(manifest), "reportSha256": sha(report),
                      "checksPassed": len(validation["checks"])}, ensure_ascii=False))


if __name__ == "__main__":
    main()
