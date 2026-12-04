"""全量歷史證據分析；規則、例外及異判分開，不把人工多數決當真值。"""
from collections import Counter, defaultdict
import re
import unicodedata

from .dataset import attach_labels, digest, dumps, eligible, identity, norm, redact
from .classification import RULES, render_context

# 每筆備註均檢查；可以命中多個主題。未命中保留，不假稱已完成語意分類。
NOTE_THEMES = {
    "缺字截斷": r"缺[漏少]?字|缺漏|斷字|字不見|少[一個個]?字|字.*不完整",
    "字數限制": r"35|字數|字元[數上限]|超過",
    "英文空格": r"英文.*空格|單字.*空格|字間.*空格|無空格",
    "分隔缺漏": r"分隔|缺少.*頓號|少[一個]*頓號|缺少.*標點",
    "符號統一": r"[改換]為頓號|改成頓號|改為斜號",
    "多餘符號": r"多餘.*符號|符號多餘|不需句號|標號.*省略",
    "重複內容": r"重[複覆]|複製[兩二2]次",
    "泛稱不明確": r"[較]?明確|本科系|商科學術專長分類",
    "課程實習": r"課程|實習|講座",
    "職業職稱經歷": r"職業|職稱|經歷|秘書|教授|講師|教練|證照",
    "非專長": r"非.*專長|請填寫學術專長|不是.*專長",
    "跨領域或外部查證": r"相差大|差異大|與科系不符|內容應該要相反|官網|網[址頁站]|錯誤的學術專長",
    "括號": r"括[弧號]",
    "亂碼": r"亂碼|UTF.?8|編碼",
    "空白字元": r"多餘空[白格]|有空格",
    "修正提示": r"→|->|應為|是否為|改成|改為",
    "待確認語氣": r"請確認|確認是否|是否|請問|煩請|需再確認",
}
THEME_REGEX = {name: re.compile(pattern, re.I) for name, pattern in NOTE_THEMES.items()}


def observations(previous, current):
    old, new = norm(previous), norm(current)
    result = []
    if not old: result.append("缺少歷史專長")
    if not new: result.append("今年空白")
    if new in {"無", "未提供", "無資料", "未填寫", "無專長", "不詳", "N/A"}: result.append("無或未提供占位文字")
    if "本科系" in new or "教學、研究、服務" in new: result.append("本科系教研服務泛稱")
    if re.search(r"[?？�]", current or ""): result.append("問號或替代字元")
    if any(unicodedata.category(c) == "Co" for c in new): result.append("Unicode私用字")
    if re.search(r"[、,，;；。.!?？]\s*$", new): result.append("末尾標點")
    if re.search(r"[、,，;；]{2,}", new): result.append("連續分隔符號")
    if any(new.count(a) != new.count(b) for a,b in [("(",")"),("[","]"),("「","」"),("『","』")]):
        result.append("括號數量不平衡")
    items = [x.strip() for x in re.split(r"[、,，;；\n]+", new) if x.strip()]
    if len(items) != len(set(items)): result.append("完整項目重複")
    if len(current or "") == 35: result.append("現存字元數恰好35")
    weighted = sum(0.5 if c.isascii() and c.isalpha() else 1 for c in current or "")
    if weighted > 35: result.append("現存加權字數超過35")
    if re.search(r"實習|課程|講座|\([一二三四五六IVⅠⅡ1-6]+\)", new): result.append("課程實習序號用語")
    if re.search(r"教授|講師|秘書|主任|教練|證照", new): result.append("職稱職業證照用語")
    if 0 < len(new) <= 2: result.append("一至二字短詞")
    if re.search(r"[A-Za-z]{3,}", new): result.append("含英文詞")
    if old and new:
        if len(new) < len(old): result.append("今年較短")
        if old.startswith(new) and old != new: result.append("今年是去年文本的較短前綴")
        if re.sub(r"\s+", "", old) == re.sub(r"\s+", "", new) and old != new:
            result.append("僅空白變動")
        if re.search(r"[A-Za-z]\s+[A-Za-z]", old) and re.sub(r"\s+", "", old) == re.sub(r"\s+", "", new) and len(new)<len(old):
            result.append("英文原空格減少")
        compact = lambda x: re.sub(r"[\s、,，;；]+", "", x).casefold()
        if compact(old) == compact(new) and old != new:
            result.append("移除空白分隔及大小寫後相同")
    return result or ["其餘文本變動"]


def themes(row):
    comments = "；".join(e["comment"].strip() for e in row["labels"] if (e["comment"] or "").strip())
    found = [name for name, rx in THEME_REGEX.items() if rx.search(comments)]
    return found or (["其他備註_未自動歸類"] if comments.strip() else ["無備註"])


def training_rows(source, prepared):
    if digest(source) != prepared["source_hash"]:
        raise ValueError("快照與凍結回測的來源雜湊不符。")
    ids = {identity(r) for r in prepared["samples"]}
    texts = {norm(r["current_text"]) for r in prepared["samples"]}
    result, exclusions = [], Counter()
    for row in attach_labels(source):
        if row["year"] >= prepared["year"]: continue
        why = eligible(row, prepared["options"])
        if not why and identity(row) in ids: why = "測試教師隔離"
        if not why and norm(row["current_text"]) in texts: why = "測試今年專長文本隔離"
        if why: exclusions[why] += 1
        else: result.append(row)
    return result, dict(exclusions)


def example(row):
    # 無誤的少量備註多為作業修正註記，不能當成無誤的理由，不送進context。
    comment = "；".join(dict.fromkeys(e["comment"] or "" for e in row["labels"])) if row["codes"] != ["A"] else ""
    return dict(reference=f"history_{row['seq']}", year=row["year"], code=row["codes"][0],
                previous=redact(row["previous"],row), current=redact(row["current_text"],row),
                human_comment=redact(comment,row), observations=row["observations"], note_themes=row["note_themes"])


def representatives(rows, limit=32):
    """以年度/可見模式/備註主題覆蓋選例；回報未覆蓋面向，絕不聲稱語意全覆蓋。"""
    remaining = sorted(rows, key=lambda r: (not bool(r["previous"]), -r["year"], r["seq"]))
    facets = lambda r: {"年度:"+str(r["year"])} | {"文本:"+s for s in r["observations"]} | {"備註:"+s for s in r["note_themes"]}
    all_facets = set().union(*(facets(r) for r in remaining)) if remaining else set()
    uncovered = set(all_facets)
    chosen = []
    seen = set()
    while remaining and uncovered and len(chosen) < limit:
        best = max(remaining, key=lambda r: len(facets(r) & uncovered))
        if not facets(best) & uncovered: break
        chosen.append(best)
        uncovered -= facets(best)
        seen.add((best["previous"],best["current_text"]))
        remaining = [r for r in remaining if (r["previous"],r["current_text"]) not in seen]
    return chosen, dict(total=len(all_facets), covered=len(all_facets)-len(uncovered), uncovered=sorted(uncovered))


def analyze(rows, options, exclusions):
    groups, pairs = defaultdict(list), defaultdict(list)
    for row in rows:
        row["observations"] = observations(row["previous"],row["current_text"])
        row["note_themes"] = themes(row)
        groups[row["codes"][0]].append(row)
        pairs[(row["previous"] or "",row["current_text"] or "")].append(row)
    conflicts = [rr for rr in pairs.values() if len({r["codes"][0] for r in rr}) > 1]
    conflict_ids = {r["seq"] for rr in conflicts for r in rr}
    observable_stats, theme_stats = defaultdict(Counter), defaultdict(Counter)
    category = []
    for code,name in sorted(options.items()):
        rr=groups[code]
        notes=Counter()
        for row in rr:
            for observation in row["observations"]: observable_stats[observation][code]+=1
            for theme in row["note_themes"]: theme_stats[theme][code]+=1
            notes.update({redact((e["comment"] or "").strip(),row) for e in row["labels"] if (e["comment"] or "").strip()})
        consistent = [r for r in rr if r["seq"] not in conflict_ids]
        chosen,coverage=representatives(consistent)
        category.append(dict(code=code,name=name,count=len(rr),
            years=dict(Counter(str(r["year"]) for r in rr)), with_previous=sum(bool(r["previous"]) for r in rr),
            nonempty_note_rows=sum(r["note_themes"] != ["無備註"] for r in rr),
            note_themes=dict(Counter(t for r in rr for t in r["note_themes"])),
            all_note_frequencies=notes.most_common(),
            raw_lengths=Counter(len(r["current_text"] or "") for r in rr).most_common(),
            conflict_rows=sum(r["seq"] in conflict_ids for r in rr),
            examples=[example(r) for r in chosen],coverage=coverage))
    conflict_data=[]
    for rr in sorted(conflicts,key=lambda rr:(-len(rr),rr[0]["seq"])):
        per_code=defaultdict(list)
        for r in rr: per_code[r["codes"][0]].append(r)
        conflict_data.append(dict(previous=redact(rr[0]["previous"],rr[0]),current=redact(rr[0]["current_text"],rr[0]),
            counts=dict(Counter(r["codes"][0] for r in rr)),
            years={code:dict(Counter(str(r["year"]) for r in group)) for code,group in per_code.items()},
            examples=[example(max(group,key=lambda r:(r["year"],r["seq"]))) for group in per_code.values()]))
    return dict(total=len(rows), correct=len(groups["A"]), errors=len(rows)-len(groups["A"]),
        years=dict(Counter(str(r["year"]) for r in rows)), with_previous=sum(bool(r["previous"]) for r in rows),
        unique_visible_pairs=len(pairs), exclusions=exclusions, categories=category,
        observations={k:dict(v) for k,v in observable_stats.items()}, note_themes={k:dict(v) for k,v in theme_stats.items()},
        conflicting_pairs=len(conflicts), conflicting_rows=len(conflict_ids), conflicts=conflict_data,
        representative_count=sum(len(c["examples"]) for c in category), standards=RULES)


def conflict_selection(facts):
    selected=list(facts["conflicts"][:10])
    # 除大宗 A/F3 外，也展示各類錯誤之間的界線，而非只列最高頻項。
    covered={tuple(sorted(c["counts"])) for c in selected}
    for c in facts["conflicts"]:
        signature=tuple(sorted(c["counts"]))
        if signature not in covered:
            selected.append(c);covered.add(signature)
        if len(selected)>=24: break
    return selected


def render(facts):
    return render_context(facts)


def summary_text(facts):
    lines=["全量歷史檢核摘要", "", f"分析 {facts['total']:,} 筆；無誤 {facts['correct']:,}；有誤 {facts['errors']:,}。",
        f"前後專長皆可比較 {facts['with_previous']:,} 筆；其餘無舊專長，不可用於支持年度變化規則。",
        f"完全相同可見輸入異判：{facts['conflicting_pairs']}組、{facts['conflicting_rows']}筆。",
        f"代表案例：{facts['representative_count']}筆，另附{len(conflict_selection(facts))}組異判案例。", "",
        "結論依據：全量計數、全量人工備註規則歸類與未歸類保留、跨年度/跨類別比較；不是17萬筆逐筆人工或LLM重新審核。", ""]
    categories={c['code']:c for c in facts['categories']}
    if all(c in categories for c in ('A','B','E','F1','F3','H','K','Ｉ')):
        feature=lambda name,code: facts['observations'].get(name,{}).get(code,0)
        lines.extend(["綜合判讀（觀察事實與推論分開）",
            "1. 大量無誤紀錄缺少人工理由，能當作正例分布，不能直接推導完整的『無誤規則』；更不能以無誤占比推估API正確率。",
            f"2. F3有{categories['F3']['count']}筆，其中備註涉及泛稱不明確{categories['F3']['note_themes'].get('泛稱不明確',0)}筆、職業職稱經歷{categories['F3']['note_themes'].get('職業職稱經歷',0)}筆（可重疊）。應分開處理泛稱、職務經歷、課程實習與研究領域，不宜只靠關鍵字。",
            f"3. 英文原空格減少：F1有{feature('英文原空格減少','F1')}筆，同特徵無誤有{feature('英文原空格減少','A')}筆。這提供可辨識的字界線索，但空格差異本身不足以判錯。",
            f"4. 完整專長項目重複：H有{feature('完整項目重複','H')}筆，同特徵無誤有{feature('完整項目重複','A')}筆。需把項目完全重複、部分詞彙重複及歷史異判分開。",
            f"5. K共{categories['K']['count']}筆，現存字元恰好35有{feature('現存字元數恰好35','K')}筆，現存加權字數真正超過35僅{feature('現存加權字數超過35','K')}筆。B與E也分別有{feature('現存字元數恰好35','B')}、{feature('現存字元數恰好35','E')}筆恰好35字。這是來源文本可能受長度限制的線索，未查證前不能把歷史K當成目前可見超長。",
            f"6. 多餘標點Ｉ的備註有{categories['Ｉ']['note_themes'].get('符號統一',0)}筆涉及改成頓號等格式統一，與真正多出標點應分開；需先確認現行規範。",
            f"7. {facts['conflicting_pairs']}組完全相同前後文本存在不同人工類別。可能有未提供的教師/網站情境或標註差異，目前無法區別；維持待裁決，不能自動認定少數標籤錯誤。", ""])
    for c in facts["categories"]:
        lines.append(f"{c['code']} {c['name']}：{c['count']}筆，代表例{len(c['examples'])}筆；年份{dumps(c['years'])}")
        if c['code']!='A': lines.append("常見人工理由："+dumps(c['all_note_frequencies'][:10]))
    lines.extend(["", "重要異判（必須保留，不能以多數決當標準）"])
    for c in conflict_selection(facts)[:10]:
        lines.append(dumps({k:c[k] for k in ('previous','current','counts')}))
    lines.extend(["", "可觀測模式（跨類別分布是相對應歷史筆數，不代表準確率）"])
    for feature,counts in sorted(facts['observations'].items()): lines.append(feature+"："+dumps(counts))
    return "\n".join(lines)+"\n"
