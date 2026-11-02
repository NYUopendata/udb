"""Validate planning artifacts only; does not attest that the proposed CLI works."""
import argparse
import hashlib
import json
import re
from pathlib import Path


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--repo", type=Path, required=True)
    parser.add_argument("--verify-input-hashes", action="store_true")
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    root = args.repo / "core/design/ulist-cli-migration"
    checks = []
    errors = []
    for path in root.rglob("*.json"):
        json.loads(path.read_text())
    checks.append("JSON parsing")
    for path in root.rglob("*.md"):
        for target in re.findall(r"\]\(([^)]+)\)", path.read_text()):
            if "://" in target or target.startswith("#"):
                continue
            target = target.split("#")[0]
            if not (path.parent / target).exists():
                errors.append(f"missing link: {path.relative_to(root)} -> {target}")
    checks.append("local Markdown link destinations")
    contract = json.loads((root / "contracts/standard-workbook.v1.json").read_text())
    if contract["header_row"] != 1 or contract["first_data_row"] != 2:
        errors.append("standard workbook must have one header row")
    if len(contract["sheets"]) != 12 or len({s["name"] for s in contract["sheets"]}) != 12:
        errors.append("standard workbook must have 12 unique sheet names")
    columns_doc = (root / "standard-columns.md").read_text()
    section = contract["section"]
    if section["allowed_values"] != ["first", "second", "third"] or section["legacy_import_type"] != {
        "first": "FIRST", "second": "SECOND", "third": "THIRD"
    }:
        errors.append("section versions or legacy mapping drift")
    if section["column"] not in contract["common_headers"] or section["distinct_from"] == section["column"]:
        errors.append("section must be a common column distinct from batch")
    for sheet in contract["sheets"]:
        headers = sheet["headers"]
        if len(headers) != len(set(headers)) or any(h != h.strip() or "\n" in h for h in headers):
            errors.append("duplicate or unnormalized header: " + sheet["name"])
        if headers[:len(contract["common_headers"])] != contract["common_headers"] or set(headers) != set(sheet["cell_types"]):
            errors.append("header metadata/type mismatch: " + sheet["name"])
        if " → ".join(headers) not in columns_doc:
            errors.append("column documentation drift: " + sheet["name"])
    checks.append("single-row standard workbook design and column projection")
    checks.append("explicit first/second/third section and legacy mapping")
    format_cells = json.loads((root / "evidence/format-cells.json").read_text())
    format_map = json.loads((root / "evidence/format-header-map.json").read_text())
    source_sheets = {s["name"]: s for s in format_cells["sheets"] if s["name"].startswith("表")}
    standard_sheets = {s["name"]: s for s in contract["sheets"]}
    if len(format_map["sheets"]) != 12 or {s["source_sheet"] for s in format_map["sheets"]} != set(source_sheets):
        errors.append("format sheet coverage incomplete")
    mapped_columns = 0
    for sheet in format_map["sheets"]:
        source = source_sheets[sheet["source_sheet"]]
        header = next(row for row in source["rows"] if row["row"] == 2)
        expected = {(2, cell["column"], cell["value"]) for cell in header["cells"]}
        actual = {(col["source_row"], col["source_column"], col["source_header"]) for col in sheet["columns"]}
        targets = [col["standard_header"] for col in sheet["columns"]]
        if actual != expected or len(actual) != len(sheet["columns"]) or len(set(targets)) != len(targets):
            errors.append("format header mapping incomplete or ambiguous: " + sheet["source_sheet"])
        if not set(targets) <= set(standard_sheets[sheet["standard_sheet"]]["headers"]):
            errors.append("format mapping targets missing: " + sheet["standard_sheet"])
        mapped_columns += len(actual)
    if format_map["source_sha256"] != format_cells["sha256"]:
        errors.append("format extraction source mismatch")
    checks.append("OpenInfo format header coverage against canonical workbook")
    schema = json.loads((root / "evidence/datatable-schema.json").read_text())
    if len(schema["tables"]) != 19 or any(not t["edmx_present"] for t in schema["tables"]):
        errors.append("DataTable inventory incomplete")
    checks.append("19 DataTable factories have EDMX counterparts (not live schema validation)")
    case_ids = re.findall(r"^\| ([NRDXMB]\d+) \|", (root / "acceptance-plan.md").read_text(), re.M)
    if len(case_ids) != len(set(case_ids)):
        errors.append("duplicate acceptance case ID")
    commands = (root / "commands.md").read_text()
    for command in ["import", "expertise-diff", "create-material-view", "creat-book"]:
        if f"## {command}\n" not in commands:
            errors.append("missing command contract: " + command)
    checks.append("four command contracts and unique acceptance case IDs")
    verified = 0
    if args.verify_input_hashes:
        edmx = schema["edmx"]
        edmx_path = Path(edmx["path"])
        if not edmx_path.is_absolute():
            edmx_path = args.repo / edmx_path
        if hashlib.sha256(edmx_path.read_bytes()).hexdigest() != edmx["sha256"]:
            errors.append("EDMX source hash drift")
        else:
            verified += 1
        for filename in ["source-workbooks.json", "reference-artifacts.json", "sql-reference-inventory.json", "analysis-inputs.json", "format-definition.json"]:
            inventory = json.loads((root / "evidence" / filename).read_text())
            for item in inventory["files"]:
                path = Path(item["path"])
                if not path.is_absolute():
                    path = args.repo / path
                if not path.exists() or hashlib.sha256(path.read_bytes()).hexdigest() != item["sha256"]:
                    errors.append("source hash drift: " + item["path"])
                else:
                    verified += 1
        checks.append("source, SQL, legacy, knowledge and downloaded OpenInfo input hashes")
    result = {"scope": "planning_documents_only", "status": "pass" if not errors else "fail",
              "checks": checks, "acceptance_cases_planned": len(case_ids),
              "input_hashes_verified": verified, "errors": errors,
              "format_columns_mapped": mapped_columns,
              "product_implementation_tested": False, "docker_acceptance_executed": False}
    if args.output:
        args.output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(result, ensure_ascii=False))
    raise SystemExit(bool(errors))


if __name__ == "__main__":
    main()
