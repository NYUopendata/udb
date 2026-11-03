#!/usr/bin/env python3
"""Mutate a copied 教19 flat workbook and forge matching artifact metadata.

Run from the udb-teacher worktree with the Gate 2 artifacts directory as argv[1].
The approved source files are never edited; the CLI uses a nonconnecting placeholder.
"""
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile

from openpyxl import load_workbook


ROOT = Path(__file__).resolve().parents[7]
DOC = Path(__file__).resolve().parents[1]


def digest(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def flat_checksum(sheet):
    rows = [[str(value) if value is not None else "" for value in row]
            for row in list(sheet.values)[1:]]
    return hashlib.sha256(json.dumps(rows, ensure_ascii=False,
                                     separators=(",", ":")).encode()).hexdigest()


def replay(artifacts, source, destination):
    source_dir = artifacts / source
    original_flat, = source_dir.glob("*.normalized.xlsx")
    original_manifest, = source_dir.glob("*.manifest.json")
    original_report, = source_dir.glob("*.validation-report.json")
    flat = destination / f"tampered-{source}.normalized.xlsx"
    manifest = destination / f"tampered-{source}.manifest.json"
    report = destination / f"tampered-{source}.validation-report.json"

    workbook = load_workbook(original_flat)
    sheet = workbook.active
    column = 7 if source == "tvedb" else 5
    old = str(sheet.cell(2, column).value)
    sheet.cell(2, column).value = str(float(old) + 0.5)
    workbook.save(flat)
    forged = flat_checksum(sheet)

    report_data = json.loads(original_report.read_text())
    report_data["manifestPath"] = str(manifest)
    report.write_text(json.dumps(report_data, ensure_ascii=False, indent=2) + "\n")
    manifest_data = json.loads(original_manifest.read_text())
    manifest_data["outputPath"] = str(flat)
    manifest_data["outputSha256"] = digest(flat)
    manifest_data["validationReportSha256"] = digest(report)
    for name in ("sourceDataChecksum", "dataChecksum", "expectedDataChecksum"):
        manifest_data[name] = forged
    manifest.write_text(json.dumps(manifest_data, ensure_ascii=False, indent=2) + "\n")

    env = os.environ.copy()
    env["IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING"] = (
        "Server=localhost;Database=unused;Trusted_Connection=True;TrustServerCertificate=True")
    command = ["dotnet", "run", "--no-build", "--project",
               "src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj",
               "--", "teacher-basic-teach-hours", "import", "--file", str(flat),
               "--manifest", str(manifest), "--config",
               str(DOC / f"normalization-{source}.json"), "--target", "json",
               "--error-output", str(destination / f"{source}-issues.csv")]
    result = subprocess.run(command, cwd=ROOT, env=env, capture_output=True, text=True)
    response = json.loads(result.stdout)
    return {"source": source, "changedCell": {"row": 2, "column": column,
        "before": old, "after": str(sheet.cell(2, column).value)},
        "forgedDataChecksum": forged, "flatSha256": digest(flat),
        "manifestSha256": digest(manifest), "reportSha256": digest(report),
        "exit": result.returncode, "code": response.get("code"),
        "message": response.get("message"),
        "passed": result.returncode == 2 and "checksum" in response.get("message", "")}


def main():
    artifacts = Path(sys.argv[1]).resolve()
    with tempfile.TemporaryDirectory(prefix="teacher19-integrity-") as temporary:
        output = [replay(artifacts, source, Path(temporary)) for source in ("tvedb", "moe")]
    print(json.dumps({"checks": output, "success": all(x["passed"] for x in output)},
                     ensure_ascii=False, indent=2))
    return 0 if all(x["passed"] for x in output) else 1


if __name__ == "__main__":
    raise SystemExit(main())
