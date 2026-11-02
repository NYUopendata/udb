"""Generic physical-cell unpivot, independent of school report identities."""
import json
from pathlib import Path
import subprocess
import sys
import zipfile
from xml.etree import ElementTree as ET
import pytest
EXCEL = Path(__file__).resolve().parents[2] / "tools/excel"
sys.path.insert(0, str(EXCEL))
from workbook_normalization._openxml import write_workbook, read_workbook, read_sheet_matrix
NS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
HEADERS = ["source-row", "year", "owner", "source-heading", "value"]

def fixture(tmp_path, mutation=None):
    source, config = tmp_path / "source.xlsx", tmp_path / "mapping.json"
    raw_headers = ["year", "owner", "unused", "Alpha", "Beta"]
    write_workbook(source, {"Data": [raw_headers, ["114", "0001", "retained", "12", ""], ["114", "0002", "zero", "", ""]]})
    with zipfile.ZipFile(source) as z: parts = {n: z.read(n) for n in z.namelist()}
    root = ET.fromstring(parts["xl/worksheets/sheet1.xml"])
    rows = root.findall(".//{" + NS + "}row")
    rows[1].remove(next(c for c in rows[1] if c.get("r") == "E2"))
    for cell in list(rows[2]):
        if cell.get("r") in ("D3", "E3"): rows[2].remove(cell)
    if mutation == "tail-break":
        raw_headers.extend(["unused-f", "unused-g", "tail", "Gamma"])
        for index, text in enumerate(raw_headers[5:], 6):
            cell = ET.SubElement(rows[0], "{" + NS + "}c", {"r": chr(64 + index) + "1", "t": "inlineStr"})
            ET.SubElement(ET.SubElement(cell, "{" + NS + "}is"), "{" + NS + "}t").text = text
        ET.SubElement(rows[1], "{" + NS + "}c", {"r": "H2"})
        cell = ET.SubElement(rows[1], "{" + NS + "}c", {"r": "I2", "t": "inlineStr"})
        ET.SubElement(ET.SubElement(cell, "{" + NS + "}is"), "{" + NS + "}t").text = "must-not-emit"
    if mutation == "explicit-blank":
        ET.SubElement(rows[1], "{" + NS + "}c", {"r": "E2"})
    if mutation in ("format3", "fraction", "unreviewed-format", "formula"):
        cell = next(c for c in rows[1] if c.get("r") == "D2")
        cell.clear(); cell.set("r", "D2")
        ET.SubElement(cell, "{" + NS + "}v").text = "1234.5" if mutation == "fraction" else "1234"
        if mutation == "formula": ET.SubElement(cell, "{" + NS + "}f").text = "1234"
        else:
            cell.set("s", "1")
            fmt = "9" if mutation == "unreviewed-format" else "3"
            parts["xl/styles.xml"] = ('<styleSheet xmlns="' + NS + '"><cellXfs count="2"><xf numFmtId="0"/><xf numFmtId="' + fmt + '"/></cellXfs></styleSheet>').encode()
    parts["xl/worksheets/sheet1.xml"] = ET.tostring(root)
    with zipfile.ZipFile(source, "w") as z:
        for n, content in parts.items(): z.writestr(n, content)
    mapping = {"id": "generic-present-cells", "fileNamePattern": "source", "sheetName": "Data", "sourceHeaders": [raw_headers], "headers": HEADERS, "stopBefore": [], "unpivot": {"idColumns": [1, 2], "valueColumns": [4, 5], "formulaPolicy": "reject", "mergedPolicy": "reject", "blankTailPolicy": "stop-when-blank-column-index-exceeds-physical-cell-count", "numericFormats": {"0": "invariant-general", "3": "integer-grouped", "49": "text"}}}
    if mutation == "tail-break": mapping["unpivot"]["valueColumns"].append(9)
    config.write_text(json.dumps({"schema": "ipweb.school.normalization-config.v1", "mappings": [mapping]}))
    process = subprocess.run([sys.executable, str(EXCEL / "normalize_excel.py"), "--source", str(source), "--config", str(config), "--out", str(tmp_path / "out")], capture_output=True, text=True)
    return process, json.loads(process.stdout)

def artifacts(process, batch):
    assert process.returncode == 0, process.stdout + process.stderr
    result = batch["succeeded"][0]
    manifest = json.loads(Path(result["manifestPath"]).read_text())
    output = Path(result["outputPath"])
    with zipfile.ZipFile(output) as archive:
        sheet = ET.fromstring(archive.read("xl/worksheets/sheet1.xml"))
        assert all(len(row) == len(HEADERS) for row in sheet.findall(".//{" + NS + "}row"))
    rows = read_sheet_matrix(output, read_workbook(output)["Data"])
    return manifest, [row + [""] * (len(HEADERS) - len(row)) for row in rows]

def test_absent_cell_is_not_filled_and_raw_header_is_preserved(tmp_path):
    manifest, rows = artifacts(*fixture(tmp_path))
    assert rows == [HEADERS, ["2", "114", "0001", "Alpha", "12"]]

def test_explicit_blank_cell_emits_empty_value(tmp_path):
    manifest, rows = artifacts(*fixture(tmp_path, "explicit-blank"))
    assert rows == [HEADERS, ["2", "114", "0001", "Alpha", "12"], ["2", "114", "0001", "Beta", ""]]

def test_zero_output_original_row_and_unused_cells_are_accounted(tmp_path):
    manifest, rows = artifacts(*fixture(tmp_path))
    assert manifest.get("sourceRowCount") == 2
    ledger = manifest.get("sourceRowLedger", [])
    assert [row["sourceRow"] for row in ledger] == [2, 3]
    assert ledger[1]["outputs"] == []
    assert ledger[1]["idValues"] == ["114", "0002"]
    assert any(cell["coordinate"] == "C3" and cell["value"] == "zero" for cell in ledger[1]["sourceCells"])

def test_format3_integer_display_is_materialized_by_python(tmp_path):
    _, rows = artifacts(*fixture(tmp_path, "format3"))
    assert rows == [HEADERS, ["2", "114", "0001", "Alpha", "1,234"]]

@pytest.mark.parametrize("mutation, code", [("formula", "UnpivotFormulaNotAllowed"), ("fraction", "UnpivotUnsupportedNumericFormat"), ("unreviewed-format", "UnpivotUnsupportedNumericFormat")])
def test_unreviewed_cell_format_is_rejected(tmp_path, mutation, code):
    process, batch = fixture(tmp_path, mutation)
    assert process.returncode == 3
    assert batch["failed"][0]["code"] == code


def test_declared_physical_blank_tail_break_is_reported(tmp_path):
    manifest, rows = artifacts(*fixture(tmp_path, "tail-break"))
    assert rows == [HEADERS, ["2", "114", "0001", "Alpha", "12"]]
    ignored = manifest["sourceRowLedger"][0]["omittedCells"]
    assert any(cell["coordinate"] == "I2" and cell["reason"] == "after-physical-blank-tail-break" for cell in ignored)


def test_unpivot_manifest_has_valid_shared_schema(tmp_path):
    from jsonschema import Draft202012Validator
    manifest, rows = artifacts(*fixture(tmp_path))
    assert manifest.get("normalizationMode") == "unpivot"
    schema = json.loads((EXCEL.parents[1] / "docs/contracts/schemas/school-normalized-sheet-manifest.schema.json").read_text())
    assert [e.message for e in Draft202012Validator(schema).iter_errors(manifest)] == []
