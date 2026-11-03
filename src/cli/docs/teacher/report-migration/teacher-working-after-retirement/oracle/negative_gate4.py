"""Derived-input rejection cases against the 教14 allowlisted local SQL database."""

import hashlib
import json
import shutil
from pathlib import Path

from openpyxl import load_workbook

from replay_gate4 import DB, DOC, LOCAL, case, cli, scan


def variants():
    command = json.loads((DOC / "evidence/gate3-preview.command.json").read_text())
    source = Path(command[command.index("--file") + 1])
    manifest_source = Path(command[command.index("--manifest") + 1])
    report_source = Path(str(manifest_source).replace(".manifest.json", ".validation-report.json"))
    assert source.is_file() and manifest_source.is_file() and report_source.is_file()
    changes = {
        "duplicate_source_key": (3, 4, "duplicate"),
        "blank_count": (2, 8, None),
        "noninteger_count": (2, 7, "1.5"),
        "negative_count": (2, 9, -1),
        "overflow_count": (2, 7, "2147483648"),
        "subtotal_mismatch": (2, 6, 9),
    }
    for name, (row, column, value) in changes.items():
        directory = LOCAL / "negative" / name
        directory.mkdir(parents=True, exist_ok=True)
        workbook_path = directory / f"{name}.normalized.xlsx"
        manifest_path = directory / f"{name}.manifest.json"
        report_path = directory / f"{name}.validation-report.json"
        workbook = load_workbook(source)
        sheet = workbook["工作表1"]
        sheet.cell(row, column).value = sheet.cell(2, 4).value if value == "duplicate" else value
        workbook.save(workbook_path)
        manifest = json.loads(manifest_source.read_text())
        manifest["outputPath"] = str(workbook_path)
        manifest["outputSha256"] = hashlib.sha256(workbook_path.read_bytes()).hexdigest()
        manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n")
        shutil.copyfile(report_source, report_path)
        yield name, row, workbook_path, manifest_path


def main():
    result = {"schema": "teacher14.gate4.negative.v1", "cases": [],
              "inputClass": "derived synthetic mutations of approved normalized artifact",
              "formalWrites": 0}
    for name, row, workbook, manifest in variants():
        before, _ = scan(DB["MAIN"])
        run = cli(DB["MAIN"], f"negative-{name}", "mssql",
                  {"--file": workbook, "--manifest": manifest})
        after, _ = scan(DB["MAIN"])
        assert run["exit"] == 2 and before == after, name
        parsed = run["parsed"]
        assert parsed["code"] == "TeacherWorkingAfterRetirementValidationFailed", name
        issue_rows = [item["sourceRowNumber"] for item in parsed["issues"]]
        assert row in issue_rows, name
        expected_column = {
            "blank_count": "再任專任職技人員人數",
            "noninteger_count": "再任專任教師人數",
            "negative_count": "再任專任研究人員人數",
            "overflow_count": "再任專任教師人數",
            "subtotal_mismatch": "小計",
        }.get(name)
        if name == "duplicate_source_key":
            assert set(issue_rows) == {2, 3}
            assert "原列 2 與 3" in parsed["message"]
        else:
            assert f"原件第 {row} 列" in parsed["message"]
            assert expected_column in parsed["message"]
        case(result, name, DB["MAIN"], run, before, after,
             {"sourceRows": issue_rows, "columnName": expected_column,
              "diagnosticMatched": True, "errorCode": parsed["code"]})
    (DOC / "evidence/gate4-negative-summary.json").write_text(
        json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({"schema": result["schema"], "cases": len(result["cases"]),
                      "formalWrites": 0}))


if __name__ == "__main__":
    main()
