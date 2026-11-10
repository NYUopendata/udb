"""Excel 可檢視輸出與回測指標；模擬不呈現為模型準確率。"""
from collections import Counter
import json
from .remark_methods import selected_codes
from openpyxl import Workbook
from openpyxl.styles import Alignment, Font, PatternFill
from openpyxl.utils import get_column_letter
from openpyxl.cell.cell import ILLEGAL_CHARACTERS_RE


def metrics(prepared, results, mode):
    by_id = {r["case_id"]: r for r in results}
    classified = []
    confusion = Counter()
    for row in prepared["samples"]:
        result = by_id.get(row["case_id"], {})
        prediction = "、".join(sorted(selected_codes(result))) or "PENDING"
        if result.get("status") == "error": prediction = "API_ERROR"
        confusion[("、".join(sorted(row["codes"])), prediction)] += 1
        if result.get("status") == "ok" and "REVIEW" not in selected_codes(result):
            classified.append(("、".join(sorted(row["codes"])), prediction))
    total = len(prepared["samples"])
    return dict(mode=mode, total=total, completed=len(results), classified=len(classified),
                local_length_classified=sum(r.get("length_check", {}).get("exceeded", False) for r in results),
                coverage=len(classified)/total, pending=total-len(results),
                errors=sum(r["status"] == "error" for r in results),
                accuracy_among_classified=(sum(a == b for a, b in classified)/len(classified)
                                           if classified and mode == "openai" else None),
                correct_over_all=(sum(a == b for a, b in classified)/total if mode == "openai" else None),
                confusion=[dict(actual=a, predicted=b, count=n) for (a,b),n in sorted(confusion.items())],
                note="模擬僅驗證流程，機率為固定假值，不代表模型品質。" if mode == "mock" else
                     "分層樣本的完整類別集合一致率；非母體正確率。含REVIEW、拒答及失敗列另計，不視為正確。")


def sheet(wb, name, headers, rows):
    ws = wb.create_sheet(name)
    for row in [headers, *rows]:
        ws.append([ILLEGAL_CHARACTERS_RE.sub("", x)[:32767] if isinstance(x, str) else x for x in row])
        for cell in ws[ws.max_row]:
            if isinstance(cell.value, str): cell.data_type = "s"  # 外部文字絕不視為 Excel 公式
            cell.alignment = Alignment(vertical="top", wrap_text=True)
    for cell in ws[1]:
        cell.font = Font(bold=True, color="FFFFFF")
        cell.fill = PatternFill("solid", fgColor="24476A")
    ws.freeze_panes = "A2"
    ws.auto_filter.ref = ws.dimensions
    for index, header in enumerate(headers, 1):
        ws.column_dimensions[get_column_letter(index)].width = 45 if any(x in header for x in ("專長", "備註", "說明")) else 20
    return ws


def review_sheet(wb, records):
    headers = ["案例", "學校", "單位", "教師姓名", "去年學術專長", "今年學術專長",
               "AI分類", "選項機率", "AI備註", "引用原文", "備註支持分類", "AI需人工確認", "AI處理狀態",
               "人工分類", "人工備註", "AI與人工比對", "需複核", "複核原因"]
    status_names = {"ok": "完成", "error": "失敗", "refusal": "拒答", "pending": "未完成",
                    "skipped": "未執行", "disabled": "未啟用"}
    yes_no = {True: "是", False: "否", None: "未判定"}
    rows, review_flags = [], []
    for record in records:
        reasons = []
        if record["模式"] == "mock": reasons.append("模擬結果待確認")
        if record["處理狀態"] != "ok": reasons.append("AI分類" + status_names[record["處理狀態"]])
        if "REVIEW" in record["錯誤原因代碼"].split("、"): reasons.append("AI分類待人工確認")
        if record["與人工一致"] is False: reasons.append("AI與人工分類不一致")
        if record["備註處理狀態"] not in ("ok", "disabled", "skipped"):
            reasons.append("AI備註" + status_names[record["備註處理狀態"]])
        if record["備註支持原分類"] is False: reasons.append("AI備註不支持原分類")
        if record["需人工確認"] is True: reasons.append("AI備註要求人工確認")
        review_flags.append(bool(reasons))
        comparison = "一致" if record["與人工一致"] is True else "不一致" if record["與人工一致"] is False else "未比較"
        category = "｜".join(filter(None, [record["錯誤原因代碼"], record["錯誤原因類別"]])) or "未取得分類"
        if record.get("分類來源") in ("local_length_check", "decisions+local_length_check"):
            category += f"（K由Python字數檢核：{record['今年專長中文字當量']:g}字）"
        rows.append([record[h] for h in headers[:6]] + [
            category, record["機率"], record["備註"],
            record["備註引用原文"].replace("previous_expertise", "去年專長").replace("current_expertise", "今年專長"),
            yes_no[record["備註支持原分類"]], yes_no[record["需人工確認"]],
            "分類：" + status_names[record["處理狀態"]] + "；備註：" + status_names[record["備註處理狀態"]],
            record["人工分類"], record["人工備註"], comparison, "是" if reasons else "否", "；".join(reasons)])
    ws = sheet(wb, "回測結果", headers, rows)
    ws.insert_rows(1)
    for title, start, end, color in [("中立資料", 1, 6, "475569"), ("AI處理", 7, 13, "1D4ED8"),
                                     ("人工處理", 14, 18, "047857")]:
        ws.merge_cells(start_row=1, start_column=start, end_row=1, end_column=end)
        ws.cell(1, start, title)
        for cells in ws.iter_rows(min_row=1, max_row=2, min_col=start, max_col=end):
            for cell in cells:
                cell.fill = PatternFill("solid", fgColor=color)
                cell.font = Font(bold=True, color="FFFFFF", size=12)
                cell.alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)
    for row_number, needs_review in enumerate(review_flags, 3):
        ws.cell(row_number, 8).number_format = "0.00%"
        ws.row_dimensions[row_number].height = 90
        if needs_review:
            for cell in ws[row_number]:
                cell.fill = PatternFill("solid", fgColor="FFF2CC")
    for index, width in enumerate([14, 24, 24, 14, 42, 42, 29, 13, 60, 48, 16, 16, 25, 29, 50, 16, 12, 48], 1):
        ws.column_dimensions[get_column_letter(index)].width = width
    ws.row_dimensions[1].height = 28
    ws.row_dimensions[2].height = 32
    ws.freeze_panes = "E3"
    ws.auto_filter.ref = f"A2:R{ws.max_row}"
    ws.sheet_view.showGridLines = False
    ws.sheet_view.zoomScale = 85
    wb.move_sheet(ws, offset=-wb.index(ws))
    sheet(wb, "閱讀說明", ["項目", "說明"], [
        ["中立資料", "案例、學校、單位、教師與兩年原始專長；年度見處理明細。"],
        ["Python字數檢核", "Python判定超過35中文字當量時加入K；Decisions繼續檢查其他類別，合併後逐選項生成備註。ASCII英文字母每字0.5，其餘每字1。分類來源與實際字數見處理明細。"],
        ["AI處理", "Decisions分類及選項機率，Responses備註、引用及人工確認標記。"],
        ["人工處理", "既有歷史人工分類與備註，以及本次AI比對結果；並非本次新增的人工複核結論。"],
        ["黃色整列", "需複核：AI要求確認、分類或備註未完成／失敗／拒答、備註不支持分類、AI與人工不一致，或模擬結果。原因見末欄。"],
        ["一致與不一致", "比較完整類別集合是否相同；多標籤須全部一致。人工歷史答案也可能有誤。"],
        ["需複核與AI需人工確認", "需複核綜合處理狀態與人工比對；AI需人工確認保留Responses的原始標記。"],
        ["選項機率", "choice為選中類別機率；predicate列出各類別獨立條件機率，不加總為1。均非已驗證正確率。"],
        ["處理明細", "保留資料庫key、API識別碼、原始狀態、耗時及完整追蹤欄位。"],
    ])


def export(prepared, results, mode, output, remarks=None, timing=None):
    summary = metrics(prepared, results, mode)
    wb = Workbook()
    wb.remove(wb.active)
    by_id = {r["case_id"]: r for r in results}
    remark_by_id = {r["case_id"]: r for r in (remarks or [])}
    if remarks is not None:
        eligible = {r["case_id"] for r in results if r["status"] == "ok"}
        active = [r for r in remarks if r["case_id"] in eligible]
        option_items = [i for r in active for i in r.get('items', [r])]
        summary.update(remark_options_expected=sum(len(selected_codes(r)) for r in results if r['status'] == 'ok'),
                       remark_options_completed=sum(i['status'] != 'pending' for i in option_items),
                       remark_options_errors=sum(i['status'] == 'error' for i in option_items))
        summary.update(remarks_expected=len(eligible), remarks_completed=sum(r["status"] != "pending" for r in active),
                       remarks_pending=len(eligible)-sum(r["status"] != "pending" for r in active),
                       remarks_errors=sum(r["status"] == "error" for r in active),
                       remarks_refusals=sum(r["status"] == "refusal" for r in active),
                       remarks_need_review=sum(r.get("needs_review", True) for r in active))
    rows = []
    for row in prepared["samples"]:
        r = by_id.get(row["case_id"], {})
        codes = selected_codes(r)
        code = "、".join(codes)
        status = r.get("status", "pending")
        judgement = "待人工確認" if "REVIEW" in codes else "正確無誤" if code == "A" else "有誤" if status == "ok" else "未取得判定"
        note = r.get("note", "尚未處理")
        remark = remark_by_id.get(row["case_id"], {})
        remark_status = remark.get("status", "pending" if status == "ok" else "skipped") if remarks is not None else "disabled"
        if remarks is not None:
            note = remark.get("note", "尚未生成備註" if status == "ok" else "未取得有效分類，未生成備註。")
        elif status == "ok":
            note = "[類別判準，非個案備註] " + note
        if mode == "mock": note = "[模擬結果，非正式判定] " + note
        rows.append([row["case_id"], row["university"], row["unit"], row["teacher_name"],
                     row["teacher_key"], row["qc_key"], prepared["year"], prepared["baseline"],
                     row["previous"], row["current_text"], judgement, code,
                     "、".join(prepared["options"].get(c, "待人工確認" if c == "REVIEW" else "") for c in codes), note,
                     ("；".join(f"{c}：{p:.2%}" for c,p in r["probabilities"].items())
                      if "probabilities" in r else r.get("probability")), r.get("confidence"), r.get("executor", ""), mode, status,
                     "、".join(sorted(row["codes"])), "；".join(e["comment"] or "" for e in row["labels"]),
                     "；".join(sorted({e["reviewer"] for e in row["labels"]})),
                     set(codes) == set(row["codes"]) if status == "ok" and mode == "openai" else None,
                     "、".join(row["features"]), r.get("response_id", ""), r.get("elapsed_seconds"),
                     r.get("timestamp", ""), row["baseline_teacher_key"],
                     remark_status, remark.get("executor", ""), remark.get("category_supported"),
                     remark.get("needs_review", True) if remarks is not None else None,
                     "；".join((e.get("code", "") + " " if e.get("code") else "") + e["field"] + "：「" + e["quote"] + "」" for e in remark.get("evidence", [])),
                     remark.get("response_id", ""), remark.get("elapsed_seconds"),
                     remark.get("timestamp", ""), r.get("note", ""),
                     r.get("classification_source", ""), r.get("length_check", {}).get("reporting_length")])
    ws = sheet(wb, "處理明細", ["案例", "學校", "單位", "教師姓名", "教師key", "檢核key", "今年度", "去年年度",
        "去年學術專長", "今年學術專長", "判定結果", "錯誤原因代碼", "錯誤原因類別", "備註",
        "機率", "API confidence", "執行者", "模式", "處理狀態", "人工原因代碼", "人工備註", "原人工執行者key",
        "與人工一致", "差異特徵", "API response id", "Decisions耗時（秒）", "執行時間UTC", "去年教師key",
        "備註處理狀態", "備註執行者", "備註支持原分類", "需人工確認", "備註引用原文", "Responses id",
        "Responses耗時（秒）", "備註執行時間UTC", "原分類判準或處理訊息", "分類來源", "今年專長中文字當量"], rows)
    for row in ws.iter_rows(min_row=2):
        row[14].number_format = "0.00%"
        row[15].number_format = "0.00%"
        row[25].number_format = "0.000"
        row[34].number_format = "0.000"
    detail_headers = [cell.value for cell in ws[1]]
    records = [dict(zip(detail_headers, row)) for row in rows]
    for record in records:
        code = record["人工原因代碼"]
        record["人工分類"] = "；".join(c + "｜" + prepared["options"].get(c, "") for c in code.split("、"))
    review_sheet(wb, records)
    option_rows = []
    for row in prepared['samples']:
        result = by_id.get(row['case_id'], {})
        remark = remark_by_id.get(row['case_id'], {})
        items = {i['code']: i for i in remark.get('items', [])}
        codes = selected_codes(result)
        option_codes = list(dict.fromkeys([*result.get('probabilities', {}), *result.get('refused_codes', []), *codes]))
        for code in option_codes:
            item = items.get(code, remark if len(codes) == 1 and code in codes else {})
            if code in result.get('refused_codes', []):
                item = dict(item, note='此類別分類拒答；'+item.get('note', '需人工確認'), needs_review=True, status='refusal')
            option_rows.append([row['case_id'], code, prepared['options'].get(code, '待人工確認'),
                code in codes, result.get('probabilities', {}).get(code, result.get('probability')),
                item.get('note', '未命中，不生成備註' if code not in codes else '尚未生成備註'),
                item.get('category_supported'), item.get('needs_review'), item.get('status', 'pending' if code in codes else 'skipped'),
                '；'.join(e['field']+'：「'+e['quote']+'」' for e in item.get('evidence', [])),
                '；'.join(result.get('review_reasons', []))])
    if any('codes' in r for r in results) or any('items' in r for r in (remarks or [])):
        option_sheet = sheet(wb, '逐選項備註', ['案例', '選項', '類別', '命中', '選項機率', '備註',
            '支持分類', '需人工確認', '狀態', '引用原文', '分類複核原因'], option_rows)
        for cells in option_sheet.iter_rows(min_row=2):
            cells[4].number_format = '0.00%'
            if cells[8].value == 'refusal' or (cells[3].value and (cells[7].value is not False or cells[8].value != 'ok' or cells[1].value == 'REVIEW')):
                for cell in cells: cell.fill = PatternFill('solid', fgColor='FFF2CC')
    sheet(wb, "錯誤原因選項", ["代碼", "類別"], list(sorted(prepared["options"].items())) + [["REVIEW", "實驗保留值：待人工確認（非資料庫選項）"]])
    sheet(wb, "執行摘要", ["項目", "值"], [[k,v] for k,v in summary.items() if k != "confusion"] +
          [["選項機率說明", "choice為所選類別機率；predicate為各類別獨立條件機率，不加總為1；皆非校準後正確率。"],
           ["備註來源", ("模擬個案備註；尚未進行模型語意判斷。" if mode == "mock" else
                         "Responses依個案生成，失敗或拒答另標記；不改寫Decisions分類及機率。") if remarks is not None else
                        "停用備註生成；僅顯示類別判準。"],
           ["抽樣", "目標50筆無誤、50筆有誤；錯誤按類別輪流抽取。不足時從其餘合格樣本補足。"],
           ["source SHA256", prepared["source_hash"]]])
    sheet(wb, "混淆矩陣", ["人工類別", "模型類別（mock為模擬）", "筆數"],
          [[r["actual"], r["predicted"], r["count"]] for r in summary["confusion"]])
    sheet(wb, "抽樣排除", ["原因", "筆數"], list(prepared["exclusions"].items()))
    if timing is not None:
        sheet(wb, "執行耗時", ["項目", "值"], [
            ["本次處理耗時（秒，不含Excel輸出）", timing["processing_seconds"]],
            ["本次Decisions階段耗時（秒）", timing["decisions_seconds"]],
            ["本次Responses階段耗時（秒）", timing["responses_seconds"]],
            ["本次Decisions處理筆數", timing["decisions_processed"]],
            ["本次Decisions沿用筆數", timing["decisions_reused"]],
            ["本次Responses處理筆數", timing["responses_processed"]],
            ["本次Responses沿用筆數", timing["responses_reused"]],
            ["計時說明", "本次計時包含階段內讀寫、檢查及重試等待；沿用結果不重算原呼叫耗時。每筆耗時保留其原處理記錄。"],
            ["完整耗時", "含Excel寫入的總耗時與Excel輸出耗時見終端及summary.json的timing。"]])
    wb.save(output)
    return summary


def export_production(prepared, results, mode, output, remarks=None, timing=None):
    """正式輸出：不讀取或計算歷史人工標籤、準確率及混淆矩陣。"""
    by_id = {r["case_id"]: r for r in results}
    remark_by_id = {r["case_id"]: r for r in (remarks or [])}
    wb = Workbook()
    wb.remove(wb.active)
    headers = ["案例", "年度", "學校", "學校代碼", "單位", "教師姓名", "去年學術專長", "今年學術專長",
               "AI分類", "選項機率", "AI備註", "備註引用原文", "備註支持分類", "AI需人工確認",
               "AI處理狀態", "人工分類", "人工備註", "需複核", "複核原因"]
    yes_no = {True: "是", False: "否", None: "未判定"}
    rows, flagged = [], []
    for row in prepared["samples"]:
        result = by_id.get(row["case_id"], {})
        remark = remark_by_id.get(row["case_id"], {})
        codes = selected_codes(result)
        status = result.get("status", "pending")
        remark_status = remark.get("status", "pending" if status == "ok" else "skipped") if remarks is not None else "disabled"
        reasons = []
        if status != "ok": reasons.append("AI分類" + {"error": "失敗", "refusal": "拒答", "pending": "未完成"}.get(status, status))
        if "REVIEW" in codes: reasons.append("AI分類待人工確認")
        if "K" in codes: reasons.append("Python字數檢核超過35字，請複核")
        if remarks is not None and remark_status not in ("ok",): reasons.append("AI備註" + {"error": "失敗", "refusal": "拒答", "pending": "未完成", "skipped": "未執行"}.get(remark_status, remark_status))
        if remark.get("category_supported") is False: reasons.append("AI備註不支持分類")
        if remark.get("needs_review") is True: reasons.append("AI備註要求人工確認")
        flagged.append(bool(reasons))
        category = "｜".join(filter(None, ["、".join(codes), "；".join(prepared["options"].get(c, "待人工確認") for c in codes)])) or "未取得分類"
        if result.get("length_check", {}).get("exceeded"):
            category += f"（Python字數檢核：{result['length_check']['reporting_length']:g}中文字當量，超過35字）"
        probabilities = result.get("probabilities", {})
        probability_text = "；".join(f"{code}：{value:.2%}" for code, value in probabilities.items())
        if not probability_text and result.get("probability") is not None:
            probability_text = f"{result['probability']:.2%}"
        evidence = "；".join(e.get("field", "").replace("previous_expertise", "去年專長").replace("current_expertise", "今年專長")
                              + "：「" + e.get("quote", "") + "」" for e in remark.get("evidence", []))
        rows.append([row["case_id"], row["year"], row["university"], row["university_id"], row["unit"], row["teacher_name"],
                     row["previous"] or "", row["current_text"] or "", category, probability_text,
                     remark.get("note", "尚未生成備註" if status == "ok" else "未取得有效分類。"), evidence,
                     yes_no[remark.get("category_supported")], yes_no[remark.get("needs_review")],
                     "分類：" + status + "；備註：" + remark_status,
                     "", "", "是" if reasons else "否", "；".join(reasons)])
    ws = sheet(wb, "正式檢核", headers, rows)
    ws.insert_rows(1)
    for title, start, end, color in [("中立資料", 1, 8, "475569"), ("AI處理", 9, 15, "1D4ED8"),
                                    ("人工處理", 16, 19, "047857")]:
        ws.merge_cells(start_row=1, start_column=start, end_row=1, end_column=end)
        ws.cell(1, start, title)
        for cells in ws.iter_rows(min_row=1, max_row=2, min_col=start, max_col=end):
            for cell in cells:
                cell.fill = PatternFill("solid", fgColor=color)
                cell.font = Font(bold=True, color="FFFFFF", size=12)
                cell.alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)
    for number, needs_review in enumerate(flagged, 3):
        ws.row_dimensions[number].height = 90
        if needs_review:
            for cell in ws[number]: cell.fill = PatternFill("solid", fgColor="FFF2CC")
    for index, width in enumerate([26, 10, 24, 14, 24, 14, 42, 42, 34, 28, 60, 48, 16, 16, 25, 24, 40, 12, 48], 1):
        ws.column_dimensions[get_column_letter(index)].width = width
    ws.freeze_panes = "G3"
    ws.auto_filter.ref = f"A2:S{ws.max_row}"
    ws.sheet_view.showGridLines = False
    ws.sheet_view.zoomScale = 85
    wb.move_sheet(ws, offset=-wb.index(ws))
    sheet(wb, "閱讀說明", ["項目", "說明"], [
        ["資料範圍", (f"僅處理 commit {prepared['operation_id']} 中" if prepared.get("operation_id") else
                         "僅處理指定匯入批次所對應的 QC 列") + "仍為 ACTIVE='Y' 且 CHECK_STATUS='N' 的資料。"],
        ["API輸入", "僅送去年與今年學術專長文字及固定分類準則；不送教師姓名、識別碼或人工標籤／備註。"],
        ["人工處理", "人工分類與人工備註欄留空，供本次後續覆核填寫。"],
        ["黃色整列", "AI要求人工確認、分類未完成／失敗／拒答，或備註未完成／不支持分類時標示。"],
        ["字數規則", "Python先檢查今年文字；超過35中文字當量時加入K，再送其它類別判斷。ASCII英文字母每字0.5，其餘每字1。"],
        ["機率", "顯示API回傳選項機率，非經校準的正確率。"],
    ])
    summary = dict(profile="production", operation_id=prepared["operation_id"], year=prepared["year"],
                   batch_ids=prepared.get("batch_ids"),
                   total=len(prepared["samples"]), completed=sum(r.get("status") == "ok" for r in results),
                   pending=max(0, len(prepared["samples"]) - len(results)),
                   errors=sum(r.get("status") == "error" for r in results),
                   needs_review=sum(flagged), mode=mode, timing=timing or {})
    if remarks is not None:
        eligible = {r["case_id"] for r in results if r.get("status") == "ok"}
        active = [r for r in remarks if r.get("case_id") in eligible]
        summary.update(remarks_expected=len(eligible),
                       remarks_completed=sum(r.get("status") not in ("pending", "error", "refusal") for r in active),
                       remarks_pending=sum(r.get("status") == "pending" for r in active) + len(eligible) - len(active),
                       remarks_errors=sum(r.get("status") == "error" for r in active),
                       remarks_refusals=sum(r.get("status") == "refusal" for r in active),
                       remarks_need_review=sum(r.get("needs_review", True) for r in active))
    sheet(wb, "執行摘要", ["項目", "值"], [[key, json.dumps(value, ensure_ascii=False) if isinstance(value, (dict, list)) else value]
                                             for key, value in summary.items()])
    wb.save(output)
    return summary
