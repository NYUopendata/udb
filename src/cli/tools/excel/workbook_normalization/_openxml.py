from __future__ import annotations

import posixpath
import re
import zipfile
from pathlib import Path
from xml.etree import ElementTree as ET

from ._models import MergedCellRange, NormalizationError, SheetInfo
from ._text import ensure_columns, trim_empty_tail, trim_empty_tail_rows


MAIN_NS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
REL_NS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
PKG_REL_NS = "http://schemas.openxmlformats.org/package/2006/relationships"
CONTENT_NS = "http://schemas.openxmlformats.org/package/2006/content-types"

ET.register_namespace("", MAIN_NS)
ET.register_namespace("r", REL_NS)


def read_workbook(path: Path) -> dict[str, SheetInfo]:
    with zipfile.ZipFile(path) as archive:
        workbook = ET.fromstring(archive.read("xl/workbook.xml"))
        relationships = ET.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
        rels = {
            rel.attrib["Id"]: rel.attrib["Target"]
            for rel in relationships
            if rel.attrib.get("Type", "").endswith("/worksheet")
        }

        sheets: dict[str, SheetInfo] = {}
        for sheet in workbook.findall(f".//{{{MAIN_NS}}}sheet"):
            name = sheet.attrib["name"]
            rid = sheet.attrib[f"{{{REL_NS}}}id"]
            target = rels[rid]
            sheet_path = "xl/" + target if not target.startswith("/") else target.lstrip("/")
            sheet_path = posixpath.normpath(sheet_path)
            sheets[name] = SheetInfo(name, rid, sheet_path)
        return sheets


def read_sheet_matrix(path: Path, sheet: SheetInfo, *, materialize_merged: bool = True) -> list[list[str]]:
    with zipfile.ZipFile(path) as archive:
        shared_strings = read_shared_strings(archive)
        root = ET.fromstring(archive.read(sheet.path))
        rows: dict[int, dict[int, str]] = {}
        max_col = 0

        for row in root.findall(f".//{{{MAIN_NS}}}row"):
            row_number = int(row.attrib.get("r", "0"))
            cells: dict[int, str] = {}
            for cell in row.findall(f"{{{MAIN_NS}}}c"):
                reference = cell.attrib.get("r", "A1")
                col = column_index(reference)
                max_col = max(max_col, col)
                cells[col] = read_cell_text(cell, shared_strings)
            rows[row_number] = cells

        matrix = []
        for row_number in range(1, max(rows.keys(), default=0) + 1):
            cells = rows.get(row_number, {})
            matrix.append([cells.get(col, "") for col in range(max_col + 1)])

        if materialize_merged:
            fill_merged_cells(root, matrix)
        return trim_empty_tail_rows([trim_empty_tail(row) for row in matrix])


def read_merged_cell_ranges(path: Path, sheet: SheetInfo) -> list[MergedCellRange]:
    with zipfile.ZipFile(path) as archive:
        root = ET.fromstring(archive.read(sheet.path))
        return merged_cell_ranges(root)


def read_shared_strings(archive: zipfile.ZipFile) -> list[str]:
    try:
        root = ET.fromstring(archive.read("xl/sharedStrings.xml"))
    except KeyError:
        return []

    return ["".join(item.itertext()) for item in root.findall(f"{{{MAIN_NS}}}si")]


def read_cell_text(cell: ET.Element, shared_strings: list[str]) -> str:
    cell_type = cell.attrib.get("t")
    if cell_type == "s":
        value = cell.findtext(f"{{{MAIN_NS}}}v", default="")
        return shared_strings[int(value)] if value else ""
    if cell_type == "inlineStr":
        inline = cell.find(f"{{{MAIN_NS}}}is")
        return "".join(inline.itertext()) if inline is not None else ""
    return cell.findtext(f"{{{MAIN_NS}}}v", default="")


def fill_merged_cells(root: ET.Element, matrix: list[list[str]]) -> None:
    for cell_range in merged_cell_ranges(root):
        start_row = cell_range.start_row
        start_col = cell_range.start_col
        end_row = cell_range.end_row
        end_col = cell_range.end_col
        if start_row >= len(matrix) or start_col >= len(matrix[start_row]):
            continue
        value = matrix[start_row][start_col]
        for row_index in range(start_row, min(end_row + 1, len(matrix))):
            ensure_columns(matrix[row_index], end_col + 1)
            for col_index in range(start_col, end_col + 1):
                if not matrix[row_index][col_index]:
                    matrix[row_index][col_index] = value


def merged_cell_ranges(root: ET.Element) -> list[MergedCellRange]:
    ranges: list[MergedCellRange] = []
    for merge in root.findall(f".//{{{MAIN_NS}}}mergeCell"):
        ref = merge.attrib.get("ref", "")
        if ":" not in ref:
            continue
        start_ref, end_ref = ref.split(":", 1)
        start_row, start_col = cell_position(start_ref)
        end_row, end_col = cell_position(end_ref)
        ranges.append(MergedCellRange(start_row, start_col, end_row, end_col))
    return ranges


def write_single_sheet_xlsx(path: Path, sheet_name: str, rows: list[list[str]]) -> None:
    write_workbook(path, {sheet_name: rows})


def write_workbook(path: Path, sheets: dict[str, list[list[str]]]) -> None:
    if not sheets:
        raise ValueError("workbook requires at least one sheet")

    with zipfile.ZipFile(path, "w", compression=zipfile.ZIP_DEFLATED) as archive:
        archive.writestr("[Content_Types].xml", content_types_xml(len(sheets)))
        archive.writestr("_rels/.rels", package_rels_xml())
        archive.writestr("xl/workbook.xml", workbook_xml(list(sheets)))
        archive.writestr("xl/_rels/workbook.xml.rels", workbook_rels_xml(len(sheets)))
        for index, rows in enumerate(sheets.values(), start=1):
            archive.writestr(f"xl/worksheets/sheet{index}.xml", build_sheet_xml(rows))


def build_sheet_xml(rows: list[list[str]]) -> bytes:
    worksheet = ET.Element(f"{{{MAIN_NS}}}worksheet")
    sheet_data = ET.SubElement(worksheet, f"{{{MAIN_NS}}}sheetData")
    for row_index, row_values in enumerate(rows, start=1):
        row = ET.SubElement(sheet_data, f"{{{MAIN_NS}}}row", {"r": str(row_index)})
        for col_index, value in enumerate(row_values, start=1):
            cell = ET.SubElement(row, f"{{{MAIN_NS}}}c", {"r": f"{column_name(col_index)}{row_index}", "t": "inlineStr"})
            inline = ET.SubElement(cell, f"{{{MAIN_NS}}}is")
            text = ET.SubElement(inline, f"{{{MAIN_NS}}}t")
            text.text = value
    return ET.tostring(worksheet, encoding="utf-8", xml_declaration=True)


def content_types_xml(sheet_count: int) -> bytes:
    sheet_overrides = "\n".join(
        f'  <Override PartName="/xl/worksheets/sheet{index}.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>'
        for index in range(1, sheet_count + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="{CONTENT_NS}">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
{sheet_overrides}
</Types>
""".encode("utf-8")


def package_rels_xml() -> bytes:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{PKG_REL_NS}">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
</Relationships>
""".encode("utf-8")


def workbook_xml(sheet_names: list[str]) -> bytes:
    workbook = ET.Element(f"{{{MAIN_NS}}}workbook")
    sheets = ET.SubElement(workbook, f"{{{MAIN_NS}}}sheets")
    for index, sheet_name in enumerate(sheet_names, start=1):
        ET.SubElement(sheets, f"{{{MAIN_NS}}}sheet", {"name": sheet_name, "sheetId": str(index), f"{{{REL_NS}}}id": f"rId{index}"})
    return ET.tostring(workbook, encoding="utf-8", xml_declaration=True)


def workbook_rels_xml(sheet_count: int) -> bytes:
    relationships = "\n".join(
        f'  <Relationship Id="rId{index}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet{index}.xml"/>'
        for index in range(1, sheet_count + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{PKG_REL_NS}">
{relationships}
</Relationships>
""".encode("utf-8")


def cell_position(reference: str) -> tuple[int, int]:
    match = re.match(r"([A-Z]+)(\d+)", reference)
    if not match:
        return 0, 0
    return int(match.group(2)) - 1, column_index(reference)


def column_index(reference: str) -> int:
    letters = re.match(r"([A-Z]+)", reference.upper())
    if not letters:
        return 0
    index = 0
    for char in letters.group(1):
        index = index * 26 + ord(char) - ord("A") + 1
    return index - 1


def column_name(index: int) -> str:
    result = ""
    while index:
        index, remainder = divmod(index - 1, 26)
        result = chr(ord("A") + remainder) + result
    return result


def read_cell_facts(path: Path, sheet: SheetInfo) -> dict:
    """Resolve shared formula references while preserving stored cache lexemes."""
    with zipfile.ZipFile(path) as archive:
        root = ET.fromstring(archive.read(sheet.path))
        formats = [0]
        format_codes = {0: "General", 3: "#,##0", 9: "0%", 10: "0.00%", 49: "@"}
        shared_values = read_shared_strings(archive)
        if 'xl/styles.xml' in archive.namelist():
            styles = ET.fromstring(archive.read('xl/styles.xml'))
            format_codes.update({int(x.get('numFmtId')): x.get('formatCode') for x in styles.findall(f'{{{MAIN_NS}}}numFmts/{{{MAIN_NS}}}numFmt')})
            formats = [int(x.get('numFmtId', '0')) for x in styles.findall(f'{{{MAIN_NS}}}cellXfs/{{{MAIN_NS}}}xf')] or [0]
    cells = root.findall(f".//{{{MAIN_NS}}}c")
    anchors = {}
    for cell in cells:
        formula = cell.find(f"{{{MAIN_NS}}}f")
        if formula is not None and formula.get("t") == "shared" and formula.text:
            si = formula.get("si")
            if si is None or si in anchors or not formula.get("ref"):
                raise NormalizationError("SharedFormulaInvalid", "Invalid shared formula anchor.")
            anchors[si] = (cell.attrib["r"], formula.text, formula.attrib["ref"])
    result = {}
    for cell in cells:
        if "r" not in cell.attrib:
            continue
        coordinate = cell.attrib["r"]
        if coordinate in result:
            raise NormalizationError("DuplicateCellReference", "Duplicate physical cell coordinate.")
        node = cell.find(f"{{{MAIN_NS}}}f")
        fact = dict(formula=node.text if node is not None else None,
                    cachedValue=cell.findtext(f"{{{MAIN_NS}}}v"), type=cell.attrib.get("t"),
                    physicalBlank=cell.find(f"{{{MAIN_NS}}}v") is None and cell.find(f"{{{MAIN_NS}}}is") is None and cell.attrib.get("t") is None and node is None,
                    numberFormatId=formats[int(cell.get('s', '0'))] if int(cell.get('s', '0')) < len(formats) else None)
        fact['numberFormatCode'] = format_codes.get(fact['numberFormatId'])
        fact['decodedRawValue'] = read_cell_text(cell, shared_values)
        fact['rawFormula'] = node.text or '' if node is not None else ''
        fact['formulaPresent'] = node is not None
        fact['formulaAttributes'] = dict(node.attrib) if node is not None else {}
        fact['styleIndex'] = int(cell.get('s', '0'))
        if node is not None and node.get("t") == "shared":
            if node.get("si") not in anchors:
                raise NormalizationError("SharedFormulaInvalid", "Missing same-sheet shared formula anchor.")
            anchor, formula, extent = anchors[node.get("si")]
            endpoints = extent.split(":")
            if len(endpoints) == 1:
                endpoints *= 2
            if len(endpoints) != 2 or any(not re.fullmatch(r"[A-Z]+[1-9][0-9]*", ref) for ref in endpoints):
                raise NormalizationError("SharedFormulaInvalid", "Invalid shared formula range.")
            first, last = [cell_position(ref) for ref in endpoints]
            row, col = cell_position(coordinate)
            if not first[0] <= row <= last[0] or not first[1] <= col <= last[1]:
                raise NormalizationError("SharedFormulaInvalid", "Cell outside shared formula range.")
            origin_row, origin_col = cell_position(anchor)
            def translate(match):
                fixed_col, letters, fixed_row, digits = match.groups()
                target_col = column_index(letters) + (0 if fixed_col else col - origin_col)
                target_row = int(digits) + (0 if fixed_row else row - origin_row)
                if target_col < 0 or target_row < 1:
                    raise NormalizationError("SharedFormulaInvalid", "Invalid relative shared formula reference.")
                return fixed_col + column_name(target_col + 1) + fixed_row + str(target_row)
            fact["formula"] = re.sub(r"(\$?)([A-Z]+)(\$?)([1-9][0-9]*)", translate, formula)
            fact["sharedFormulaAnchor"] = anchor
        elif node is not None and fact["formula"] is None:
            fact["formula"] = ""
        result[coordinate] = fact
    return result


def read_physical_row_numbers(path: Path, sheet: SheetInfo) -> list[int]:
    """Actual row elements, including empty rows; never worksheet dimension or padded matrix."""
    with zipfile.ZipFile(path) as archive:
        root = ET.fromstring(archive.read(sheet.path))
    numbers = [int(row.get('r', '0')) for row in root.findall(f'.//{{{MAIN_NS}}}row')]
    if not numbers or numbers[0] != 1 or any(n <= 0 for n in numbers) or numbers != sorted(set(numbers)):
        raise NormalizationError('InvalidPhysicalRowInventory', 'Physical rows must be unique, ordered and start with header row one.')
    return numbers
