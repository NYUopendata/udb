"""Syntax evidence refresh must not authorize stale technical extraction."""
import importlib.util
import json
from pathlib import Path

import pytest
from openpyxl import Workbook, load_workbook

TOOL = Path(__file__).resolve().parents[2] / "tools/render_report_migration.py"
spec = importlib.util.spec_from_file_location("report_renderer", TOOL)
renderer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(renderer)


def test_parse_refresh_clears_old_error_and_keeps_mapping(tmp_path, monkeypatch):
    monkeypatch.setattr(renderer, "ROOT", tmp_path)
    (tmp_path / "valid.yaml").write_text("id: student\n", encoding="utf-8")
    (tmp_path / "invalid.yaml").write_text("id: `broken\n", encoding="utf-8")
    contracts = [dict(file="valid.yaml", yaml_parse_error="old error", command="historical"),
                 dict(file="invalid.yaml", yaml_parse_error="")]
    errors, hashes = renderer.parse_contracts(contracts)
    assert contracts[0]["yaml_parse_error"] == ""
    assert contracts[0]["command"] == "historical"
    assert [e["file"] for e in errors] == ["invalid.yaml"]
    assert all(len(value) == 64 for value in hashes.values())


def test_technical_drift_guard_is_not_bypassed(tmp_path, monkeypatch):
    monkeypatch.setattr(renderer, "ROOT", tmp_path)
    (tmp_path / "input.yaml").write_text("id: current\n", encoding="utf-8")
    monkeypatch.setattr(renderer, "load_json", lambda _: {"input.yaml": "old fingerprint"})
    with pytest.raises(ValueError, match="Technical extraction is stale"):
        renderer.check({}, {}, [], [])


def test_refresh_updates_all_parse_views_without_changing_snapshot(tmp_path, monkeypatch):
    evidence = tmp_path / "evidence"
    output = tmp_path / "output"
    evidence.mkdir()
    output.mkdir()
    monkeypatch.setattr(renderer, "ROOT", tmp_path)
    monkeypatch.setattr(renderer, "DOCS", tmp_path)
    monkeypatch.setattr(renderer, "EVIDENCE", evidence)
    (tmp_path / "valid.yaml").write_text("id: student\n", encoding="utf-8")
    original_hashes = '{"valid.yaml": "historical fingerprint"}\n'
    (evidence / "technical-input-sha256.json").write_text(original_hashes, encoding="utf-8")
    fixtures = {
        evidence / "cli-contract-map.json": [dict(id="student", file="valid.yaml", yaml_parse_error="stale")],
        evidence / "analysis-facts.json": dict(commands=32, yaml_errors=["stale"]),
        output / "render-facts.json": dict(commands=32, contract_parse_issues=["stale"]),
    }
    for path, value in fixtures.items():
        path.write_text(json.dumps(value), encoding="utf-8")
    book = Workbook()
    sheet = book.active
    sheet.title = "CLI反查業務"
    sheet.append(["id"] + ["column"] * 10)
    sheet.append(["student"] + ["historical"] * 9 + ["stale"])
    limits = book.create_sheet("限制")
    limits.append(["項目", "說明"])
    limits.append(["契約讀取", "stale"])
    book.save(output / "report-migration-matrix.xlsx")
    renderer.refresh_contract_parsing()
    analysis = json.loads((evidence / "analysis-facts.json").read_text())
    rendered = json.loads((output / "render-facts.json").read_text())
    assert analysis["yaml_errors"] == rendered["contract_parse_issues"] == []
    assert analysis["commands"] == rendered["commands"] == 32
    assert (evidence / "technical-input-sha256.json").read_text() == original_hashes
    updated = load_workbook(output / "report-migration-matrix.xlsx")
    assert updated["CLI反查業務"]["K2"].value is None
    assert updated["CLI反查業務"]["B2"].value == "historical"
    assert "失敗 0 份" in updated["限制"]["B2"].value
    # A successful syntax refresh must not bless changed technical input.
    with pytest.raises(ValueError, match="Technical extraction is stale"):
        renderer.check({}, {}, [], [])


def test_missing_contract_is_reported_without_inventing_hash(tmp_path, monkeypatch):
    monkeypatch.setattr(renderer, "ROOT", tmp_path)
    contracts = [dict(file="missing.yaml", yaml_parse_error="", command="retained")]
    errors, hashes = renderer.parse_contracts(contracts)
    assert len(errors) == 1
    assert errors[0]["file"] == "missing.yaml"
    assert "FileNotFoundError" in contracts[0]["yaml_parse_error"]
    assert hashes == {}
    assert contracts[0]["command"] == "retained"


def test_parse_refresh_cannot_be_combined_with_read_only_check(monkeypatch):
    monkeypatch.setattr("sys.argv", [str(TOOL), "--refresh-contract-parsing", "--check"])
    with pytest.raises(SystemExit) as exc:
        renderer.main()
    assert exc.value.code == 2
