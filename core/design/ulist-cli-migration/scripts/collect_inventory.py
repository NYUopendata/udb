"""Read-only planning inventory; writes metadata, never source data rows or SQL execution."""
import argparse
import hashlib
import json
import re
import xml.etree.ElementTree as ET
from pathlib import Path


def fingerprint(path):
    return {"path": str(path), "bytes": path.stat().st_size,
            "sha256": hashlib.sha256(path.read_bytes()).hexdigest()}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--repo", type=Path, required=True)
    parser.add_argument("--source-root", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)

    def save(name, data):
        (args.output / name).write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n")

    # This collector deliberately captures only headers, dimensions and file hashes.
    import openpyxl
    import xlrd
    base = args.source_root / "匯入資料/11410/一覽表"
    selected = sorted((base / "高教/第一次").glob("2025*.xls"))
    selected += sorted((base / "技專/第一次").glob("114.11.04 表*.xlsx"))
    selected += [base / "高教/第一次/114年第一次高教.xlsx",
                 base / "技專/第一次/114第一次技專.xlsx"]
    workbooks = []
    for path in selected:
        item = fingerprint(path)
        item["role"] = "legacy_prepared_reference" if path.name.startswith(("114年", "114第一次")) else "raw_candidate"
        item["sheets"] = []
        if path.suffix == ".xls":
            book = xlrd.open_workbook(str(path), on_demand=True)
            sheets = [(s.name, s.nrows, s.ncols,
                       [s.row_values(i) for i in range(min(8, s.nrows))]) for s in book.sheets()]
        else:
            book = openpyxl.load_workbook(path, read_only=True, data_only=False)
            sheets = [(s.title, s.max_row, s.max_column,
                       list(s.iter_rows(min_row=1, max_row=min(8, s.max_row or 8), values_only=True))) for s in book]
        for title, rows, cols, first in sheets:
            candidates = []
            for row_number, row in enumerate(first, 1):
                cells = [str(v).strip() if v is not None else "" for v in row]
                score = sum(any(word in v for word in ("代碼", "識別碼", "學年度", "學校名稱", "姓名", "學校中文名稱")) for v in cells)
                if score >= 2:
                    candidates.append((score, row_number, cells))
            best = max(candidates, key=lambda x: (x[0], -x[1])) if candidates else None
            item["sheets"].append({"sheet": title, "dimension_rows": rows, "dimension_columns": cols,
                                   "header_row_candidate": best[1] if best else None,
                                   "headers": best[2] if best else [],
                                   "counts_are": "worksheet_dimensions_not_accepted_record_counts"})
        if path.suffix == ".xls":
            book.release_resources()
        else:
            book.close()
        workbooks.append(item)
    save("source-workbooks.json", {"scope": "11410 first-batch raw candidates and legacy prepared references; not an approved batch", "files": workbooks})

    dt_files = ["ImportExcel/Ulist/UlistDataTable.cs", "ImportExcel/Ulist/FrmRptUlistTeacherExpertiseDifferent.cs", "ImportExcel/Ulist/FrmTeacherQuery.cs"]
    tables = []
    for name in dt_files:
        content = (args.repo / name).read_text(encoding="utf-8-sig")
        for match in re.finditer(r"public (?:static )?DataTable (\w+)\(\)\s*\{(.*?)return obj;", content, re.S):
            body = match[2]
            table = re.search(r'obj.TableName = "([^"]+)"', body)
            columns = []
            for col in re.finditer(r'obj.Columns.Add\("([^"]+)"(?:,\s*typeof\((\w+)\))?\)(?:\.MaxLength\s*=\s*(\d+))?', body):
                columns.append({"name": col[1], "clr_type": col[2] or "string", "max_length": int(col[3]) if col[3] else None})
            tables.append({"factory": match[1], "source": name, "line": content[:match.start()].count("\n") + 1,
                           "table": table[1] if table else "SYS_RPT_TEACHER_QUERY", "columns": columns})
    ssdl_ns = "{http://schemas.microsoft.com/ado/2009/11/edm/ssdl}"
    edmx_path = args.repo / "IP_Web.DataAccess.IP/IP.edmx"
    edmx = ET.parse(edmx_path)
    entities = {e.attrib["Name"]: e for e in edmx.iter(ssdl_ns + "EntityType")}
    for table in tables:
        entity = entities.get(table["table"])
        table["edmx_present"] = entity is not None
        table["edmx_columns"] = [p.attrib for p in entity.findall(ssdl_ns + "Property")] if entity is not None else []
        table["edmx_key"] = [p.attrib["Name"] for p in entity.findall(ssdl_ns + "Key/" + ssdl_ns + "PropertyRef")] if entity is not None else []
        dt_names = {c["name"].lower() for c in table["columns"]}
        store_names = {c["Name"].lower() for c in table["edmx_columns"]}
        table["datatable_only_columns"] = sorted(dt_names - store_names)
        table["edmx_only_columns"] = sorted(store_names - dt_names)
    references = {}
    for name in ["SYS_B_PERIOD", "SYS_RPT_MST", "SSYS_COMBOBOX_LIST", "SYS_SYSTEM_DET", "ORAGAN_RELATION", "ULISTBOOK_UNIVERSITY_LIST", "SYS_QUERY_EDU_SYSTEM"]:
        entity = entities.get(name)
        references[name] = {"present": entity is not None, "columns": [p.attrib for p in entity.findall(ssdl_ns + "Property")] if entity is not None else []}
    save("datatable-schema.json", {"scope": "static C# DataTable and EDMX SSDL; not live database schema", "edmx": fingerprint(edmx_path), "tables": tables, "references": references})

    frm = (args.repo / "ImportExcel/Ulist/FrmRptQueryImport.cs").read_text(encoding="utf-8-sig")
    methods = list(re.finditer(r'(?:private|public) (?:void|Add\w+Command) (\w+)\(IRow datarow, IRow headerRow\)', frm))
    mappings = []
    for index, match in enumerate(methods):
        end = methods[index + 1].start() if index + 1 < len(methods) else frm.find("private string GetCellValue", match.end())
        body = frm[match.end():end]
        mappings.append({"method": match[1], "line": frm[:match.start()].count("\n")+1,
                         "headers": list(dict.fromkeys(re.findall(r'GetCellValue\(datarow, headerRow, "([^"]+)"\)', body)))})
    save("legacy-header-map.json", {"scope": "literal headers in FrmRptQueryImport; transformations require source review", "methods": mappings})
    sql_files = []
    for path in sorted((args.source_root / "語法/一覽表").rglob("*.sql")):
        content = path.read_text(encoding="utf-8-sig", errors="replace")
        sql_files.append({**fingerprint(path), "contains_mutation_keyword_including_comments": bool(re.search(r"\b(DELETE|UPDATE|INSERT|TRUNCATE|DROP|ALTER|CREATE)\b", content, re.I)),
                          "tables_referenced": sorted(set(re.findall(r"\b(?:FROM|JOIN)\s+([A-Z][A-Z_0-9]+)\b", content, re.I)))})
    save("sql-reference-inventory.json", {"execution": "none; text inventory only; comments can match mutation detector", "files": sql_files})
    print(json.dumps({"workbooks": len(workbooks), "datatable_factories": len(tables), "sql_files": len(sql_files)}))


if __name__ == "__main__":
    main()
