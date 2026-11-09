import contextlib
import io
import json
import sys
from pathlib import Path

import pytest
from jsonschema import Draft202012Validator


EXCEL = Path(__file__).resolve().parents[2] / "tools" / "excel"
sys.path.insert(0, str(EXCEL))

from workbook_normalization import main
from workbook_normalization._models import NormalizationRule, NormalizedSheet
from workbook_normalization._openxml import write_single_sheet_xlsx
from workbook_normalization._readiness import evaluate_input_contract
from workbook_normalization._artifacts import row_mapping


def run_normalizer(tmp_path, rows, mapping, *flags):
    source = tmp_path / "input.xlsx"
    config = tmp_path / "normalization.json"
    output = tmp_path / "artifacts"
    write_single_sheet_xlsx(source, "Data", rows)
    config.write_text(json.dumps({
        "schema": "ipweb.student.normalization-config.v1",
        "mappings": [mapping],
    }, ensure_ascii=False), encoding="utf-8")
    stdout, stderr = io.StringIO(), io.StringIO()
    with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
        code = main(["--source", str(source), "--config", str(config), "--out", str(output), *flags])
    batch = json.loads(stdout.getvalue()) if stdout.getvalue().strip() else {}
    return code, batch, stderr.getvalue()


def mapping(headers, required=None):
    result = {
        "id": "readiness",
        "fileNamePattern": "input\\.xlsx$",
        "sheetName": "Data",
        "sourceHeaders": [headers],
        "headers": headers,
    }
    if required is not None:
        result["targetRequirements"] = {"requiredNonEmptyFields": required}
    return result


def test_structural_success_is_separate_from_blocked_input_contract_and_zero_is_nonempty(tmp_path):
    code, batch, _ = run_normalizer(
        tmp_path,
        [["School", "Count"], ["0001", "0"], ["0002", "   "]],
        mapping(["School", "Count"], ["School", "Count"]),
    )

    assert code == 0
    assert batch["success"] is True
    item = batch["succeeded"][0]
    assert item["normalizationSuccess"] is True
    assert item["inputContractStatus"] == "blocked"
    assert item["importReadiness"] == "blocked"
    manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
    report = json.loads(Path(item["validationReportPath"]).read_text(encoding="utf-8"))
    schema_dir = Path(__file__).resolve().parents[2] / "docs" / "contracts" / "schemas"
    for document, schema_name in [
        (manifest, "student-normalized-sheet-manifest.schema.json"),
        (report, "student-normalization-validation-report.schema.json"),
        (batch, "student-normalization-batch-result.schema.json"),
    ]:
        schema = json.loads((schema_dir / schema_name).read_text(encoding="utf-8"))
        Draft202012Validator.check_schema(schema)
        Draft202012Validator(schema).validate(document)
    assert manifest["normalizationSuccess"] is True
    assert manifest["inputContractStatus"] == report["inputContractStatus"] == "blocked"
    assert report["success"] is True
    count_check = next(check for check in report["inputContract"]["fieldChecks"] if check["field"] == "Count")
    assert count_check["literalZeroOutputRows"] == [2]
    assert count_check["literalZeroSourceRowNumbers"] == [2]
    assert count_check["blankOutputRows"] == [3]
    assert count_check["blankSourceRowNumbers"] == [3]
    issue = next(issue for issue in report["inputContract"]["issues"] if issue["field"] == "Count")
    assert issue["code"] == "RequiredValueBlank"
    assert issue["outputRows"] == [3]
    assert issue["sourceRowNumbers"] == [3]
    assert issue["sourceRowTrace"] == "complete"


def test_absent_normalized_header_blocks_with_source_row_provenance(tmp_path):
    code, batch, _ = run_normalizer(
        tmp_path,
        [["School"], ["0001"]],
        mapping(["School"], ["RequiredColumn"]),
    )

    assert code == 0
    item = batch["succeeded"][0]
    report = json.loads(Path(item["validationReportPath"]).read_text(encoding="utf-8"))
    assert item["inputContractStatus"] == "blocked"
    issue = report["inputContract"]["issues"][0]
    assert issue["code"] == "RequiredFieldAbsent"
    assert issue["field"] == "RequiredColumn"
    assert issue["sourceRowNumbers"] == [2]


def test_undeclared_target_contract_is_unchecked_and_keeps_cli_validation_required(tmp_path):
    code, batch, _ = run_normalizer(
        tmp_path,
        [["School"], ["0001"]],
        mapping(["School"]),
    )

    assert code == 0
    item = batch["succeeded"][0]
    assert item["inputContractStatus"] == "unchecked"
    assert item["importReadiness"] == "requires_cli_validation"
    report = json.loads(Path(item["validationReportPath"]).read_text(encoding="utf-8"))
    assert report["inputContract"]["reason"] == "Mapping does not declare targetRequirements."
    assert report["success"] is True


@pytest.mark.parametrize(
    "headers,required,rows,expected_code",
    [
        (["School"], None, [["School"], ["0001"]], 4),
        (["School", "Count"], ["School", "Count"], [["School", "Count"], ["0001", ""]], 4),
        (["School"], ["School"], [["School"], ["0001"]], 0),
    ],
)
def test_strict_gate_rejects_blocked_and_unchecked_contracts_but_accepts_passed(
    tmp_path, headers, required, rows, expected_code
):
    code, batch, _ = run_normalizer(
        tmp_path,
        rows,
        mapping(headers, required),
        "--require-input-contract",
    )
    assert code == expected_code
    assert batch["success"] is True
    assert batch["succeeded"][0]["inputContractStatus"] in {"blocked", "unchecked", "passed"}


def test_source_row_trace_handles_fanout_and_noncontiguous_source_rows_without_guessing():
    rule = NormalizationRule(
        "test", ".*", "Data", [["Required"]], ["Required"], [],
        required_non_empty_fields=["Required"],
    )

    fanout = NormalizedSheet(
        "test", ["Required"], [["x"], [""]], [], [], [1], 2, 2, [],
        projection_metadata={"sourceRowNumbers": [11, 11]},
    )
    fanout_result = evaluate_input_contract(fanout, rule)
    assert fanout_result["issues"][0]["sourceRowNumbers"] == [11]
    assert fanout_result["issues"][0]["sourceRowTrace"] == "complete"

    noncontiguous = NormalizedSheet(
        "test", ["Required"], [["x"], [""]], [], [], [1], 2, 9, [],
        source_row_numbers=[[2], [9]],
    )
    noncontiguous_result = evaluate_input_contract(noncontiguous, rule)
    assert noncontiguous_result["issues"][0]["sourceRowNumbers"] == [9]
    assert noncontiguous_result["issues"][0]["sourceRowTrace"] == "complete"

    unknown = NormalizedSheet("test", ["Required"], [["x"], [""]], [], [], [1], 2, 9, [])
    unknown_result = evaluate_input_contract(unknown, rule)
    assert unknown_result["issues"][0]["sourceRowNumbers"] == []
    assert unknown_result["issues"][0]["sourceRowTrace"] == "unknown"


def test_manifest_row_mapping_uses_authoritative_rows_and_marks_unknown_instead_of_guessing():
    noncontiguous = NormalizedSheet(
        "test", ["Value"], [["a"], ["b"]], [], [], [1], 2, 9, [],
        source_row_numbers=[[2], [9]],
    )
    assert row_mapping(noncontiguous) == {
        "kind": "explicit",
        "rows": [
            {"outputRow": 2, "sourceRows": [2]},
            {"outputRow": 3, "sourceRows": [9]},
        ],
    }

    missing_trace = NormalizedSheet("test", ["Value"], [["a"], ["b"]], [], [], [1], 2, 9, [])
    assert row_mapping(missing_trace) == {"kind": "unknown"}


def test_all_normalization_manifest_schemas_allow_hash_and_authoritative_row_mapping():
    schema_dir = Path(__file__).resolve().parents[2] / "docs" / "contracts" / "schemas"
    for domain in ["accounting", "student", "teacher", "school"]:
        schema = json.loads((schema_dir / f"{domain}-normalized-sheet-manifest.schema.json").read_text(encoding="utf-8"))
        Draft202012Validator.check_schema(schema)
        properties = schema["properties"]
        assert properties["configSha256"] == {"type": "string", "pattern": "^[a-f0-9]{64}$"}
        row_mapping_schema = properties["sourceRowMapping"]
        if "$ref" in row_mapping_schema:
            row_mapping_schema = schema["$defs"]["sourceRowMapping"]
        assert "unknown" in row_mapping_schema["properties"]["kind"]["enum"]


def test_existing_normalization_config_schemas_allow_optional_target_requirements():
    schema_dir = Path(__file__).resolve().parents[2] / "docs" / "contracts" / "schemas"
    for domain in ["accounting", "student", "teacher", "school"]:
        schema = json.loads((schema_dir / f"{domain}-normalization-config.schema.json").read_text(encoding="utf-8"))
        Draft202012Validator.check_schema(schema)
        Draft202012Validator(schema).validate({
            "schema": f"ipweb.{domain}.normalization-config.v1",
            "mappings": [{
                "id": "contracted",
                "fileNamePattern": ".*",
                "sheetName": "Data",
                "sourceHeaders": [["School"]],
                "headers": ["School"],
                "targetRequirements": {"requiredNonEmptyFields": ["School"]},
            }],
        })


@pytest.mark.parametrize(
    "requirements",
    [
        {"requiredNonEmptyFields": []},
        {"requiredNonEmptyFields": ["A", " A "]},
        {"requiredNonEmptyFields": ["A"], "unexpected": True},
    ],
)
def test_invalid_target_requirements_fail_config_loading(tmp_path, requirements):
    code, batch, stderr = run_normalizer(
        tmp_path,
        [["A"], ["value"]],
        {**mapping(["A"]), "targetRequirements": requirements},
    )
    assert code == 2
    assert batch == {}
    assert "targetRequirements" in stderr
