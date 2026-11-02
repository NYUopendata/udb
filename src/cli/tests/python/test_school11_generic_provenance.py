"""Generic mapping provenance required even without a projection."""
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import pytest
EXCEL = Path(__file__).resolve().parents[2] / "tools/excel"
sys.path.insert(0, str(EXCEL))
from workbook_normalization._openxml import write_workbook

@pytest.mark.parametrize("field", ["configPath", "configSha256", "configMapping", "outputSheet", "schema-validation"])
def test_generic_mapping_has_verified_provenance(tmp_path, field):
    source = tmp_path / "input.xlsx"
    config = tmp_path / "mapping.json"
    headers = ["年度", "代碼", "數值"]
    write_workbook(source, {"資料": [headers, ["114", "1195", "0 - 27740"]]})
    mapping = {"id": "generic-flat", "fileNamePattern": "input", "sheetName": "資料", "sourceHeaders": [headers], "headers": headers, "stopBefore": []}
    config.write_text(json.dumps({"schema": "ipweb.school.normalization-config.v1", "mappings": [mapping]}))
    process = subprocess.run([sys.executable, str(EXCEL / "normalize_excel.py"), "--source", str(source), "--config", str(config), "--out", str(tmp_path / "out")], text=True, capture_output=True)
    assert process.returncode == 0, process.stdout + process.stderr
    batch = json.loads(process.stdout)
    manifest = json.loads(Path(batch["succeeded"][0]["manifestPath"]).read_text())
    expected = {"configPath": str(config), "configSha256": hashlib.sha256(config.read_bytes()).hexdigest(), "configMapping": mapping, "outputSheet": "資料"}
    if field == "schema-validation":
        from jsonschema import Draft202012Validator
        schema = json.loads((EXCEL.parents[1] / "docs/contracts/schemas/school-normalized-sheet-manifest.schema.json").read_text())
        assert [error.message for error in Draft202012Validator(schema).iter_errors(manifest)] == []
    else:
        assert manifest.get(field) == expected[field]
