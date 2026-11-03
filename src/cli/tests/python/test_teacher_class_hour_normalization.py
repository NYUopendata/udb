"""Teacher 4-1 XLS structural conversion and source-row provenance regression."""

import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import sys

import pytest


EXCEL = Path(__file__).resolve().parents[2] / "tools/excel"
CONFIG = Path(__file__).resolve().parents[2] / "docs/teacher/report-migration/teacher-class-hour/normalization.json"
sys.path.insert(0, str(EXCEL))
from workbook_normalization._openxml import write_single_sheet_xlsx


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


@pytest.mark.skipif(shutil.which("libreoffice") is None, reason="LibreOffice is needed to make a small XLS fixture")
def test_hedb_xls_uses_third_row_header_and_records_conversion(tmp_path):
    mapping = json.loads(CONFIG.read_text())["mappings"][1]
    source_xlsx = tmp_path / "114【校庫】教職類.xlsx"
    xls_dir = tmp_path / "xls"
    xls_dir.mkdir()
    rows = [
        ["校庫"],
        ["教4-1.教師每週授課時數(10月)"],
        mapping["sourceHeaders"][0],
        ["114", "1", "0001", "學校", "某師", "F", "TW", "臺灣", "編制內", "Full",
         "011", "某系", "", "", "一般教師", "", "教授", "0.50", "001", "新聘", "學術單位"],
    ]
    write_single_sheet_xlsx(source_xlsx, "教1", rows)
    converted = subprocess.run(
        ["libreoffice", f"-env:UserInstallation={(tmp_path / 'lo-fixture').as_uri()}",
         "--headless", "--convert-to", "xls", "--outdir", str(xls_dir), str(source_xlsx)],
        capture_output=True, text=True, timeout=60,
    )
    assert converted.returncode == 0, converted.stderr
    original = xls_dir / "114【校庫】教職類.xls"
    assert original.is_file()
    original_sha = sha(original)

    result = subprocess.run(
        [sys.executable, str(EXCEL / "normalize_excel.py"),
         "--source", str(original), "--config", str(CONFIG), "--out", str(tmp_path / "out")],
        capture_output=True, text=True, timeout=60,
    )
    assert result.returncode == 0, result.stderr
    item = json.loads(result.stdout)["succeeded"][0]
    manifest = json.loads(Path(item["manifestPath"]).read_text())
    report = json.loads(Path(item["validationReportPath"]).read_text())
    assert sha(original) == original_sha == manifest["sourceSha256"]
    assert manifest["sourceHeaderRows"] == [3]
    assert manifest["sourceRowMapping"] == {
        "kind": "contiguous", "outputStartRow": 2, "sourceStartRow": 4, "count": 1
    }
    assert manifest["dataRowCount"] == 1
    assert manifest["headers"] == mapping["headers"]
    assert manifest["columnMapping"] == list(range(1, 22))
    assert report["success"] is True
    assert report["sourceConversion"] == manifest["sourceConversion"]
    conversion = manifest["sourceConversion"]
    assert conversion["kind"] == "libreoffice_xls_to_xlsx"
    assert conversion["toolVersion"].startswith("LibreOffice ")
    assert sha(conversion["convertedPath"]) == conversion["convertedSha256"]
    assert sha(item["outputPath"]) == manifest["outputSha256"]
