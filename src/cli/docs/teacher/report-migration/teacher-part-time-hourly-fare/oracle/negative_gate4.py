"""Synthetic normalized-input negatives through the public CLI JSON boundary."""

import hashlib
import json
from pathlib import Path

from openpyxl import load_workbook

from replay_gate4 import EVIDENCE, LOCAL, cli, scan


DATABASE = "IPWEB_TEACHER13_MAIN_20261012"


def mutated_source(case, mutation):
    command = json.loads((EVIDENCE / "gate3-preview.command.json").read_text())
    original_file = Path(command[command.index("--tvedb-file") + 1])
    original_manifest = Path(command[command.index("--tvedb-manifest") + 1])
    original_report = Path(str(original_manifest).replace(".manifest.json", ".validation-report.json"))
    target_dir = LOCAL / case
    target_dir.mkdir(parents=True, exist_ok=True)
    flat = target_dir / f"{case}.normalized.xlsx"
    manifest_path = target_dir / f"{case}.manifest.json"
    report_path = target_dir / f"{case}.validation-report.json"
    workbook = load_workbook(original_file)
    sheet = workbook["工作表2"]
    mutation(sheet)
    workbook.save(flat)
    workbook.close()
    manifest = json.loads(original_manifest.read_text())
    manifest["outputPath"] = str(flat)
    manifest["outputSha256"] = hashlib.sha256(flat.read_bytes()).hexdigest()
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2))
    report_path.write_bytes(original_report.read_bytes())
    return {"--tvedb-file": flat, "--tvedb-manifest": manifest_path}, {
        "normalizedSha256": manifest["outputSha256"],
        "manifestSha256": hashlib.sha256(manifest_path.read_bytes()).hexdigest(),
        "reportSha256": hashlib.sha256(report_path.read_bytes()).hexdigest()}


def duplicate(sheet):
    for column in range(1, 12):
        sheet.cell(3, column).value = sheet.cell(2, column).value


def blank_salary(sheet):
    sheet.cell(19, 8).value = None


def noninteger_salary(sheet):
    sheet.cell(20, 9).value = "invalid-salary"


def main():
    before, _ = scan(DATABASE)
    cases = []
    for label, mutation, expected in (
        ("source-duplicate", duplicate, "來源業務鍵重複"),
        ("salary-blank", blank_salary, "薪額須為整數"),
        ("salary-noninteger", noninteger_salary, "薪額須為整數"),
    ):
        override, hashes = mutated_source(label, mutation)
        run = cli(DATABASE, label, "json", override)
        assert run["exit"] == 2 and run["errorCode"] == "TeacherPartTimeHourlyFareValidationFailed"
        assert expected in run["parsed"]["message"]
        assert run["issues"] > 0
        after, _ = scan(DATABASE)
        assert before == after
        cases.append({"case": label, "artifactHashes": hashes, "exit": run["exit"],
                      "errorCode": run["errorCode"], "message": run["parsed"]["message"],
                      "issues": run["issues"], "stdoutSha256": run["stdoutSha256"],
                      "before": before, "after": after})
    print(json.dumps({"schema": "teacher13.gate4.negative.v1", "cases": cases,
                      "formalWrites": 0, "result": "PASS"}, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
