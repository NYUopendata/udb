#!/usr/bin/env python3
"""Render the business inventory with live migration states and guarded CLI facts."""

import argparse
from collections import Counter
import csv
import hashlib
import json
import os
from pathlib import Path
import re

import yaml
from openpyxl import Workbook, load_workbook
from openpyxl.styles import Font, PatternFill


ROOT = Path(__file__).resolve().parents[3]
DOCS = ROOT / "src/cli/docs/report-migration"
EVIDENCE = DOCS / "evidence"
STUDENT = "src/cli/docs/student/report-migration/student-migration-checklist.md"
SCHOOL = "src/cli/docs/school/report-migration/school-migration-checklist.md"
ACCOUNTING = "src/cli/docs/shared-workbook-normalization/migration-checklist.yaml"


def load_json(name):
    return json.loads((EVIDENCE / name).read_text(encoding="utf-8"))


def parse_contracts(contracts):
    """Refresh syntax evidence only; retain all reviewed technical mappings."""
    errors, hashes = [], {}
    for contract in contracts:
        path = contract["file"]
        error = ""
        try:
            content = (ROOT / path).read_bytes()
            hashes[path] = hashlib.sha256(content).hexdigest()
            yaml.safe_load(content.decode("utf-8-sig"))
        except yaml.YAMLError as exc:
            mark = getattr(exc, "problem_mark", None)
            location = f"line {mark.line + 1}: " if mark is not None else ""
            error = f"{type(exc).__name__}: {location}{getattr(exc, 'problem', None) or str(exc)}"
        except (OSError, UnicodeError) as exc:
            error = f"{type(exc).__name__}: {exc}"
        contract["yaml_parse_error"] = error
        if error:
            errors.append(dict(file=path, error=error))
    return errors, hashes


def parsing_limit(errors):
    return (f"契約語法讀取失敗 {len(errors)} 份；語法讀取成功不代表技術索引已更新，"
            "技術索引仍須通過原擷取指紋檢查。")


def refresh_contract_parsing(output_dir=None):
    """Update parsing projections without authorizing a new technical snapshot."""
    output = Path(output_dir) if output_dir is not None else DOCS / "output"
    contracts = load_json("cli-contract-map.json")
    errors, hashes = parse_contracts(contracts)
    updates = {EVIDENCE / "cli-contract-map.json": contracts,
               EVIDENCE / "contract-parse-sha256.json": hashes}
    for path, field, value in (
        (EVIDENCE / "analysis-facts.json", "yaml_errors", errors),
        (output / "render-facts.json", "contract_parse_issues", [e["file"] for e in errors]),
    ):
        if path.exists():
            facts = json.loads(path.read_text(encoding="utf-8"))
            facts[field] = value
            updates[path] = facts

    workbook_path = output / "report-migration-matrix.xlsx"
    workbook = load_workbook(workbook_path) if workbook_path.exists() else None
    if workbook is not None:
        by_id = {c["id"]: c["yaml_parse_error"] for c in contracts}
        if "CLI反查業務" in workbook:
            for row in workbook["CLI反查業務"].iter_rows(min_row=2):
                if row[0].value in by_id:
                    row[10].value = by_id[row[0].value] or None
                    row[10].data_type = "s"
        if "限制" in workbook:
            for row in workbook["限制"].iter_rows(min_row=2):
                if row[0].value == "契約讀取":
                    row[1].value = parsing_limit(errors)

    for path, value in updates.items():
        path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    if workbook is not None:
        workbook.save(workbook_path)
        workbook.close()
    return dict(contract_count=len(contracts), contract_parse_issues=errors)


def ref_key(ref):
    return (ref["file"], ref.get("item_key"), ref.get("source"), ref.get("sheet"))


def boards():
    rows = []
    for path in (STUDENT, SCHOOL):
        for number, line in enumerate((ROOT / path).read_text(encoding="utf-8").splitlines(), 1):
            if not line.startswith("| `"):
                continue
            parts = line.split("|")
            status_cell = parts[4] if path == SCHOOL else parts[-2]
            states = re.findall(r"`([A-Z][A-Z_]+)`", status_cell.split(";", 1)[0])
            if not any(s.startswith("CLI_") for s in states):
                continue
            label = re.search(r"`([^`]+)`", parts[1])[1]
            rows.append(dict(ref=dict(file=path, item_key=label), label=label,
                             states=states, line=number, evidence=line))
    data = yaml.safe_load((ROOT / ACCOUNTING).read_text(encoding="utf-8"))
    for row in data["sheets"]:
        rows.append(dict(ref=dict(file=ACCOUNTING, source=row["source"], sheet=row["sheet"]),
                         label=row["source"] + ":" + row["sheet"], states=row["status"],
                         line=None, evidence=json.dumps(row, ensure_ascii=False)))
    if len({ref_key(r["ref"]) for r in rows}) != len(rows):
        raise ValueError("Duplicate migration work item keys")
    return rows


def check(registry, profiles, contracts, board_rows):
    for path, expected in load_json("technical-input-sha256.json").items():
        actual = hashlib.sha256((ROOT / path).read_bytes()).hexdigest()
        if actual != expected:
            raise ValueError(f"Technical extraction is stale: {path}; refresh the reviewed extraction first")
    report_ids = {r["id"] for r in registry["reports"]}
    profile_ids = {p["id"] for p in profiles["profiles"]}
    contract_ids = {c["id"] for c in contracts}
    board_keys = {ref_key(r["ref"]) for r in board_rows}
    for values, key in ((registry["reports"], "id"), (registry["bindings"], "id"),
                        (profiles["profiles"], "id"), (contracts, "id")):
        if len({v[key] for v in values}) != len(values):
            raise ValueError("Duplicate registry or extraction IDs")
    for p in profiles["profiles"]:
        if p["report_id"] not in report_ids:
            raise ValueError(f"Unknown report in profile {p['id']}")
    for b in registry["bindings"]:
        if b["report_id"] not in report_ids or b["source_profile_id"] not in profile_ids:
            raise ValueError(f"Unresolved business binding {b['id']}")
        if set(b["contract_candidate_ids"]) - contract_ids:
            raise ValueError(f"Unknown contract in binding {b['id']}")
    for record in [*registry["bindings"], *contracts]:
        for ref in record["migration_refs"]:
            if ref_key(ref) not in board_keys:
                raise ValueError(f"Unresolved migration reference: {ref}")
    for c in contracts:
        for path in [c["file"], c["command_file"], c["importer_file"], *c["components"]]:
            if not (ROOT / path).is_file():
                raise ValueError(f"Missing implementation file: {path}")
    for line in (EVIDENCE / "observed-sources.jsonl").read_text(encoding="utf-8").splitlines():
        source = json.loads(line)
        if set(source["source_profile_ids"]) - profile_ids:
            raise ValueError(f"Unknown profile in source observation: {source['relative_path']}")
        if Path(source["relative_path"]).is_absolute() or ".." in Path(source["relative_path"]).parts:
            raise ValueError("Source observation must use a safe relative path")


def state_text(refs, board_index):
    return "；".join(sorted({s for ref in refs for s in board_index[ref_key(ref)]["states"]}))


def ref_text(ref):
    return ref["file"] + "#" + (ref.get("item_key") or ref["source"] + ":" + ref["sheet"])


def cell(value):
    return str(value or "").replace("|", "\\|").replace("\n", " ")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--unit", help="交付分類，例如第二階段、技專校庫")
    parser.add_argument("--year", choices=["112", "113", "114"], help="有觀測紀錄的交付年度，包含X標記")
    parser.add_argument("--command", help="CLI command名稱或完整command的片段")
    parser.add_argument("--output-dir", type=Path, help="指定輸出目錄；篩選查詢必須指定")
    parser.add_argument("--check", action="store_true", help="只檢查參照、漂移及結構，不寫入")
    parser.add_argument("--refresh-contract-parsing", action="store_true",
                        help="只更新契約語法讀取狀態，不更新技術擷取指紋")
    args = parser.parse_args()
    if args.refresh_contract_parsing:
        if any((args.check, args.unit, args.year, args.command)):
            parser.error("語法狀態更新不能與 --check 或篩選查詢合併")
        print(json.dumps(refresh_contract_parsing(args.output_dir), ensure_ascii=False, indent=2))
        return
    if any((args.unit, args.year, args.command)) and not args.output_dir and not args.check:
        parser.error("篩選查詢須指定 --output-dir，避免覆蓋完整交付看板")
    registry = yaml.safe_load((DOCS / "report-registry.yaml").read_text(encoding="utf-8"))
    profiles = yaml.safe_load((DOCS / "source-profiles.yaml").read_text(encoding="utf-8"))
    contracts = load_json("cli-contract-map.json")
    board_rows = boards()
    check(registry, profiles, contracts, board_rows)
    parse_errors, _ = parse_contracts(contracts)
    board_index = {ref_key(r["ref"]): r for r in board_rows}
    reports = {r["id"]: r for r in registry["reports"]}
    profile_index = {p["id"]: p for p in profiles["profiles"]}
    contract_index = {c["id"]: c for c in contracts}
    headers = ["單位", "報表類別", "表冊名稱", "112年度", "113年度", "114年度", "對應狀態",
               "既有migration狀態", "此來源版本驗收", "CLI command", "Command程式", "Importer程式",
               "契約ID", "Migration參照", "來源profile", "對應類型", "說明"]
    rows = []
    for binding in registry["bindings"]:
        p = profile_index[binding["source_profile_id"]]
        r = reports[binding["report_id"]]
        cs = [contract_index[c] for c in binding["contract_candidate_ids"]]
        commands = "；".join(dict.fromkeys(c["command"] for c in cs))
        if args.unit and args.unit != p["delivery_group"]:
            continue
        if args.year and p["delivery_years"][args.year] in ("", "無", "未見檔案"):
            continue
        if args.command and args.command not in commands:
            continue
        rows.append([p["delivery_group"], r["category"], r["title_zh"],
                     *[p["delivery_years"][y] for y in ("112", "113", "114")], binding["mapping_state"],
                     state_text(binding["migration_refs"], board_index) or "尚未盤入migration",
                     "待來源版本及格式核對", commands, "；".join(c["command_file"] for c in cs),
                     "；".join(c["importer_file"] for c in cs), "；".join(c["id"] for c in cs),
                     "；".join(ref_text(ref) for ref in binding["migration_refs"]), p["id"],
                     binding["relation"], binding["note"]])
    stats = dict(business_rows=len(rows), provisional_reports=len(reports),
                 contracts=len(contracts), commands=len({c["command"] for c in contracts}),
                 migration_work_items=len(board_rows), mapping_states=dict(Counter(r[6] for r in rows)),
                 pending_work_items=sum("CLI_PENDING" in b["states"] for b in board_rows),
                 contract_parse_issues=[c["file"] for c in contracts if c["yaml_parse_error"]])
    if args.check:
        print(json.dumps(stats, ensure_ascii=False, indent=2))
        return
    output = args.output_dir or DOCS / "output"
    output.mkdir(parents=True, exist_ok=True)
    workbook = Workbook()
    workbook.remove(workbook.active)

    def sheet(name, titles, values):
        ws = workbook.create_sheet(name)
        ws.append(titles)
        for row in values:
            ws.append(row)
        ws.freeze_panes = "A2"
        ws.auto_filter.ref = ws.dimensions
        for c in ws[1]:
            c.font = Font(bold=True, color="FFFFFF")
            c.fill = PatternFill("solid", fgColor="214E75")
        for col in ws.columns:
            ws.column_dimensions[col[0].column_letter].width = 34
            for c in col[1:]:
                if isinstance(c.value, str):
                    c.data_type = "s"

    sheet("單位表冊到CLI", headers, rows)
    sheet("CLI反查業務", ["契約ID", "CLI command", "業務公開編號", "對應單位表冊", "Command程式", "Importer程式",
                          "其他組件", "Normalization", "Target tables", "既有狀態", "讀取限制"],
          [[c["id"], c["command"], "；".join(c["business_codes"]),
            "；".join(r[0] + "／" + r[2] for r in rows if c["id"] in r[12].split("；")),
            c["command_file"], c["importer_file"], "；".join(c["components"]),
            "；".join(c["normalization_ids"]), "；".join(c["target_tables"]),
            state_text(c["migration_refs"], board_index), c["yaml_parse_error"]] for c in contracts])
    sheet("全部migration工作項目", ["項目", "權威文件", "狀態", "原始驗收與來源說明"],
          [[b["label"], ref_text(b["ref"]), "；".join(b["states"]), b["evidence"]] for b in board_rows])
    sheet("115會計來源補充", ["代號", "Root alias", "相對路徑", "工作表", "SHA256", "本次回放"],
          [[s["alias"], s["root_alias"], s["relative_path"], "；".join(s["worksheets"]),
            s["sha256"], "未重新執行"] for s in load_json("115-accounting-sources.json")])
    sheet("來源工作表證據", ["單位", "類別", "名稱", "交付年度", "Root alias", "相對路徑", "原始sheet",
                          "隱藏", "用途", "原始標記", "Profile", "版本SHA256"],
          [[s["unit"], s["category"], s["report_name"], s["delivery_year"], s["root_alias"],
            s["relative_path"], s["sheet_literal"], s["hidden"], s["kind"], s["original_flags"],
            "；".join(s["source_profile_ids"]), s["sha256"]]
           for s in (json.loads(line) for line in (EVIDENCE / "observed-sources.jsonl").read_text(encoding="utf-8").splitlines())])
    sheet("限制", ["項目", "說明"], [
        ["業務關係", "261組盤點對照為candidate，126個名稱身分為provisional，尚未逐筆審定"],
        ["Migration狀態", "從原看板即時讀取，適用於原slice；不代表此單位與年度來源完成"],
        ["來源版本", "112至114未補算所有檔案SHA256，未重跑匯入與驗收；data_period保留未知"],
        ["契約讀取", parsing_limit(parse_errors)],
        ["115及衍生表", "完整原工作項目另表保留，含沒有112至114來源的derived、support及DOMAIN_DECISION"],
        ["資料用途", "交付區只包含工作表與來源中繼資料，不包含Excel資料列內容"]])
    workbook.save(output / "report-migration-matrix.xlsx")
    with (output / "report-migration-matrix.csv").open("w", encoding="utf-8-sig", newline="") as file:
        writer = csv.writer(file)
        writer.writerow(headers)
        writer.writerows(rows)
    (output / "render-facts.json").write_text(json.dumps(stats, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    target = DOCS / "report-migration-checklist.md" if not args.output_dir else output / "report-migration-checklist.md"
    excel_link = os.path.relpath(output / "report-migration-matrix.xlsx", target.parent)
    index_link = os.path.relpath(DOCS / "README.md", target.parent)
    md = ["# 業務表冊與 migration 統一看板", "", "此檔由 `src/cli/tools/render_report_migration.py` 產生。業務關係為candidate；既有狀態從原看板讀取，此來源版本仍待核對。", "",
          f"本檢視包含 {len(rows)} 組單位表冊；完整索引有 {len(contracts)} 份契約、{stats['commands']} 個command、{len(board_rows)} 個原工作項目。", "",
          f"[Excel完整對照]({excel_link}) · [整合入口]({index_link})", "",
          "| 單位 | 報表類別 | 表冊名稱 | 歷年來源112／113／114 | 對應狀態 | 既有migration狀態 | CLI command |", "| --- | --- | --- | --- | --- | --- | --- |"]
    for r in rows:
        md.append("| " + " | ".join(cell(v) for v in [*r[:3], "／".join(r[3:6]), r[6], r[7], r[9]]) + " |")
    md.extend(["", "## 原看板未完成項目", "", "| 項目 | 狀態 | 權威來源 |", "| --- | --- | --- |"])
    for b in board_rows:
        if "CLI_PENDING" in b["states"]:
            md.append("| " + " | ".join(cell(v) for v in [b["label"], "；".join(b["states"]), ref_text(b["ref"])]) + " |")
    target.write_text("\n".join(md) + "\n", encoding="utf-8")
    print(json.dumps(stats, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
