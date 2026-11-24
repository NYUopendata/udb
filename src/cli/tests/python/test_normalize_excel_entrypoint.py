"""Single CLI selects contracts from config, never from filenames or flags."""
import json
from pathlib import Path
import subprocess
import sys

import pytest
from jsonschema import Draft202012Validator

EXCEL = Path(__file__).resolve().parents[2] / "tools/excel"
sys.path.insert(0, str(EXCEL))
from workbook_normalization._openxml import write_single_sheet_xlsx, read_sheet_matrix, read_workbook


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


@pytest.mark.parametrize("domain,version", [("accounting", "v2"), ("student", "v1"), ("teacher", "v1"), ("school", "v1"), ("research", "v1")])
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


@pytest.mark.parametrize("artifact", ["config", "batch", "manifest", "validation"])
def test_teacher_real_products_validate_against_formal_schemas(tmp_path, artifact):
    payload = {
        "schema": "ipweb.teacher.normalization-config.v1",
        "mappings": [{"id": "example", "fileNamePattern": "input.xlsx$",
                      "sheetName": "Data", "sourceHeaders": [["A"]], "headers": ["A"]}]}
    result, _ = invoke(tmp_path, payload)
    assert result.returncode == 0, result.stderr
    batch = json.loads(result.stdout)
    item = batch["succeeded"][0]
    products = {
        "config": (payload, "teacher-normalization-config.schema.json"),
        "batch": (batch, "teacher-normalization-batch-result.schema.json"),
        "manifest": (json.loads(Path(item["manifestPath"]).read_text()), "teacher-normalized-sheet-manifest.schema.json"),
        "validation": (json.loads(Path(item["validationReportPath"]).read_text()), "teacher-normalization-validation-report.schema.json"),
    }
    document, schema_name = products[artifact]
    schemas = Path(__file__).resolve().parents[2] / "docs/contracts/schemas"
    schema = json.loads((schemas / schema_name).read_text())
    Draft202012Validator.check_schema(schema)
    Draft202012Validator(schema).validate(document)


def test_teacher_column_mapping_and_source_row_trace_are_emitted(tmp_path):
    source = tmp_path / "input.xlsx"
    config = tmp_path / "teacher.json"
    output = tmp_path / "output"
    write_single_sheet_xlsx(source, "Data", [["B", "A"], ["b1", "a1"], ["b2", "a2"]])
    config.write_text(json.dumps({
        "schema": "ipweb.teacher.normalization-config.v1",
        "mappings": [{"id": "teacher-flat", "fileNamePattern": "input.xlsx$",
                      "sheetName": "Data", "sourceHeaders": [["B", "A"]],
                      "headers": ["A", "B"], "columnMapping": [2, 1],
                      "dataRowPolicy": {"allowedTransforms": []}}]}))

    result = subprocess.run([sys.executable, str(EXCEL / "normalize_excel.py"),
        "--source", str(source), "--config", str(config), "--out", str(output)],
        cwd=tmp_path, capture_output=True, text=True, timeout=30)

    assert result.returncode == 0, result.stderr
    item = json.loads(result.stdout)["succeeded"][0]
    manifest = json.loads(Path(item["manifestPath"]).read_text())
    report = json.loads(Path(item["validationReportPath"]).read_text())
    matrix = read_sheet_matrix(Path(item["outputPath"]), read_workbook(Path(item["outputPath"]))["Data"])
    assert matrix == [["A", "B"], ["a1", "b1"], ["a2", "b2"]]
    assert manifest["columnMapping"] == [2, 1]
    assert report["sourceRowMapping"] == {"kind": "contiguous", "outputStartRow": 2, "sourceStartRow": 2, "count": 2}
    assert report["columnMappings"][0] == {"outputColumn": 1, "outputHeader": "A", "sourceColumn": 2, "sourceHeader": "A"}
    assert report["success"]


@pytest.mark.parametrize("domain,data_source,tag", [("school", "HEDB", "高教-"), ("research", "TVEDB", "技專-"), ("teacher", "HEDB", "高教-")])
def test_declared_data_source_tags_file_name_and_manifest(tmp_path, domain, data_source, tag):
    """契約 shared.data_source_resolution：target.dataSource 使檔名以來源標記開頭並記入 manifest（schema 驗證通過）。"""
    result, output = invoke(tmp_path, {
        "schema": f"ipweb.{domain}.normalization-config.v1",
        "mappings": [{"id": "example", "fileNamePattern": "input.xlsx$", "sheetName": "Data",
                      "sourceHeaders": [["A"]], "headers": ["A"], "target": {"dataSource": data_source}}]})
    assert result.returncode == 0, result.stderr
    item = json.loads(result.stdout)["succeeded"][0]
    assert Path(item["outputPath"]).name.startswith(tag)
    manifest = json.loads(Path(item["manifestPath"]).read_text())
    assert manifest["dataSource"] == data_source
    schema = json.loads((Path(__file__).resolve().parents[2] / f"docs/contracts/schemas/{domain}-normalized-sheet-manifest.schema.json").read_text())
    Draft202012Validator(schema).validate(manifest)


def test_prefix_already_tagged_is_not_duplicated(tmp_path):
    result, output = invoke(tmp_path, {
        "schema": "ipweb.student.normalization-config.v1",
        "mappings": [{"id": "example", "fileNamePattern": "input.xlsx$", "sheetName": "Data", "sourceHeaders": [["A"]], "headers": ["A"],
                      "target": {"dataSource": "HEDB"}, "output": {"fileNamePrefix": "高教學生類"}}]})
    assert result.returncode == 0, result.stderr
    name = Path(json.loads(result.stdout)["succeeded"][0]["outputPath"]).name
    assert name.startswith("高教學生類-") and not name.startswith("高教-高教")


def test_no_data_source_keeps_file_name_and_manifest_unchanged(tmp_path):
    result, output = invoke(tmp_path, {
        "schema": "ipweb.school.normalization-config.v1",
        "mappings": [{"id": "example", "fileNamePattern": "input.xlsx$", "sheetName": "Data", "sourceHeaders": [["A"]], "headers": ["A"]}]})
    item = json.loads(result.stdout)["succeeded"][0]
    assert not Path(item["outputPath"]).name.startswith(("高教-", "技專-"))
    assert "dataSource" not in json.loads(Path(item["manifestPath"]).read_text())
