"""Single CLI selects contracts from config, never from filenames or flags."""
import json
from pathlib import Path
import subprocess
import sys

import pytest

EXCEL = Path(__file__).resolve().parents[2] / "tools/excel"
sys.path.insert(0, str(EXCEL))
from workbook_normalization._openxml import write_single_sheet_xlsx


def invoke(tmp_path, payload):
    source = tmp_path / "input.xlsx"
    config = tmp_path / "neutral.json"
    output = tmp_path / "output"
    write_single_sheet_xlsx(source, "Data", [["A"], ["0001"]])
    config.write_text(json.dumps(payload))
    result = subprocess.run([sys.executable, str(EXCEL / "normalize_excel.py"),
        "--source", str(source), "--config", str(config), "--out", str(output)],
        cwd=tmp_path, capture_output=True, text=True, timeout=30)
    return result, output


@pytest.mark.parametrize("domain,version", [("accounting", "v2"), ("student", "v1"), ("school", "v1"), ("research", "v1")])
def test_selects_profile_and_preserves_artifact_contracts(tmp_path, domain, version):
    result, output = invoke(tmp_path, {
        "schema": f"ipweb.{domain}.normalization-config.v1",
        "mappings": [{"id": "example", "fileNamePattern": "input.xlsx$",
                      "sheetName": "Data", "sourceHeaders": [["A"]], "headers": ["A"]}]})
    assert result.returncode == 0, result.stderr
    batch = json.loads(result.stdout)
    assert batch["schema"] == f"ipweb.{domain}.normalization-batch-result.v1"
    item = batch["succeeded"][0]
    manifest = json.loads(Path(item["manifestPath"]).read_text())
    report = json.loads(Path(item["validationReportPath"]).read_text())
    assert manifest["schema"] == f"ipweb.{domain}.normalized-sheet.{version}"
    assert report["schema"] == f"ipweb.{domain}.normalization-validation.v1"


@pytest.mark.parametrize("payload", [
    {}, {"schema": "unknown"}, {"schema": None}, {"schema": []},
    {"schema": "ipweb.student.normalization-config.v99"}, [],
])
def test_invalid_schema_fails_without_artifacts(tmp_path, payload):
    result, output = invoke(tmp_path, payload)
    assert result.returncode == 2
    assert "unsupported normalization config schema" in result.stderr
    assert "Traceback" not in result.stderr
    assert not output.exists()
