"""歷史標籤、固定抽樣及可稽核的判例文本。"""
from collections import Counter, defaultdict
import hashlib
import json
import random
import re
import unicodedata

from .classification import RULES, render_context
from .length_check import reporting_length




def dumps(value):
    return json.dumps(value, ensure_ascii=False, sort_keys=True, separators=(",", ":"))


def digest(value):
    return hashlib.sha256(dumps(value).encode()).hexdigest()


def norm(text):
    return unicodedata.normalize("NFKC", text or "").strip()


def features(previous, current):
    previous, current = previous or "", current or ""
    tokens = [x.strip() for x in re.split(r"[、,，;；\n]+", current) if x.strip()]
    result = []
    if not current.strip(): result.append("空白")
    if "?" in current or "�" in current: result.append("問號或替代字元")
    if re.search(r"[、,，;；]\s*$", current): result.append("末尾分隔符號")
    if len(tokens) != len(set(tokens)): result.append("完整項目重複")
    if reporting_length(current) > 35:
        result.append("超過35中文字當量")
    if any(x in current for x in ("課程", "實習", "講師", "助理教授")):
        result.append("課程實習職稱用語")
    if re.sub(r"[\s、,，;；]+", "", norm(previous)).casefold() == re.sub(r"[\s、,，;；]+", "", norm(current)).casefold():
        result.append("僅格式差異")
    if previous and len(current) < len(previous): result.append("內容較短")
    return result or ["一般內容變更"]


def attach_labels(source):
    by_key = defaultdict(list)
    for label in source["labels"]:
        by_key[label["link_key"]].append(label)
    rows = []
    for raw in source["rows"]:
        row = dict(raw)
        # 快捷正確使用 QC key；人工編輯使用教師 key。不能僅採其中一種。
        labels = {e["seq"]: e for key in {row["qc_key"], row["teacher_key"]}
                  for e in by_key.get(key, [])}
        row["labels"] = list(labels.values())
        row["codes"] = sorted({e["code"] for e in labels.values()})
        row["features"] = features(row["previous"], row["current_text"])
        rows.append(row)
    return rows


def identity(row):
    return (row["university_id"], row.get("teacher_source_id") or row["teacher_name"])


def redact(text, row):
    text = text or ""
    for key in ("teacher_name", "teacher_source_id", "university"):
        value = row.get(key)
        if value: text = text.replace(value, "[已隱去]")
    return text


def eligible(row, options):
    if row["checked"] != "Y": return "未完成人工檢核"
    if row["current_text"] is None: return "SYS_B_TEACHER無對應資料"
    if len(row["codes"]) != 1: return "無標籤或多重標籤"
    if row["codes"][0] not in options: return "非現行錯誤選項"
    if row["codes"][0] == "G" or any(e["column_code"] not in ("EXPERTISE", "CORRECT") for e in row["labels"]):
        return "非純專長檢核"
    dates = [e["date"] for e in row["labels"] if e["date"]]
    if dates and row["teacher_date"] and row["teacher_date"] > min(dates):
        return "教師資料於人工判定後異動"
    return None


def sample_rows(candidates, count, seed):
    # 刻意增加錯誤案例覆蓋；不是母體盛行率抽樣。
    rng = random.Random(seed)
    good = sorted((r for r in candidates if r["codes"] == ["A"]), key=lambda r: r["seq"])
    bad = defaultdict(list)
    for row in sorted(candidates, key=lambda r: r["seq"]):
        if row["codes"] != ["A"]: bad[row["codes"][0]].append(row)
    rng.shuffle(good)
    for values in bad.values(): rng.shuffle(values)
    error_order = []
    while any(bad.values()):
        for code in sorted(bad):
            if bad[code]: error_order.append(bad[code].pop())
    selected = good[:count // 2] + error_order[:count - min(len(good), count // 2)]
    ids = {r["seq"] for r in selected}
    selected += [r for r in good + error_order if r["seq"] not in ids][:count-len(selected)]
    if len(selected) != count:
        raise ValueError(f"符合回測條件僅 {len(candidates)} 筆，無法抽取 {count} 筆。")
    rng.shuffle(selected)
    return selected


def prepare(source, year=114, baseline=113, count=100, seed=114113):
    if year != baseline + 1: raise ValueError("回測必須使用相鄰年度。")
    if source.get("target_year") != year or source.get("baseline_year") != baseline:
        raise ValueError("來源快照的目標/基準年度與本次參數不同，請重新擷取。")
    options = {x["code"]: x["name"] for x in source["options"]
               if x["kind"] == "SKILL_ERROR_CODE" and x["active"] == "Y"}
    if options.get("A") != "填報資料無誤": raise ValueError("正確選項與既有契約不符。")
    rows = attach_labels(source)
    prior = defaultdict(list)
    for row in source["prior"]:
        prior[(row["university_id"], row["teacher_name"])].append(row)
    exclusions = Counter()
    candidates = []
    seen = set()
    for row in rows:
        if row["year"] != year: continue
        why = eligible(row, options)
        if not why and (row["import_type"] or "").upper() != "FIRST": why = "非本年FIRST資料"
        if not why and not (row["previous"] or "").strip(): why = "無去年專長"
        if not why and row["previous"] == row["current_text"]: why = "專長未變更"
        matches = prior.get((row["university_id"], row["teacher_name"]), [])
        # 與 legacy 同校同姓名配對，優先以穩定來源教師編號縮小同名集合。
        if row.get("teacher_source_id"):
            stable = [x for x in matches if x["teacher_source_id"] == row["teacher_source_id"]]
            if stable: matches = stable
        unique = {x["teacher_key"]: x for x in matches}
        if not why and len(unique) != 1: why = "去年教師配對缺漏或不唯一"
        if not why and next(iter(unique.values()))["expertise"] != row["previous"]:
            why = "檢核歷史專長與去年SECOND不符"
        if not why and row["teacher_key"] in seen: why = "同一教師重複檢核列"
        if why:
            exclusions[why] += 1
            continue
        seen.add(row["teacher_key"])
        row["baseline_teacher_key"] = next(iter(unique))
        candidates.append(row)
    selected = sample_rows(candidates, count, seed)
    identities = {identity(x) for x in selected}
    texts = {norm(x["current_text"]) for x in selected}
    train = [r for r in rows if r["year"] < year and not eligible(r, options)
             and identity(r) not in identities and norm(r["current_text"]) not in texts]
    for index, row in enumerate(selected, 1): row["case_id"] = f"case_{index:03}"
    context, analysis = build_context(train, options)
    return dict(year=year, baseline=baseline, seed=seed, options=options, samples=selected,
                context=context, context_version=4, standards=RULES, analysis=analysis, exclusions=dict(exclusions),
                candidate_counts=dict(Counter(r["codes"][0] for r in candidates)),
                sample_counts=dict(Counter(r["codes"][0] for r in selected)),
                source_counts=source["source_counts"], source_hash=digest(source),
                history_counts=dict(Counter(str(r["year"]) for r in rows)),
                historical_error_counts=dict(Counter(code for r in rows if r["year"] < year
                                                     for code in r["codes"] if code != "A")),
                context_history_count=len(train))


def build_context(train, options):
    # 分析留在本地；模型只讀已整理的語意準則。
    stats = defaultdict(Counter)
    groups = defaultdict(list)
    for row in train:
        code = row["codes"][0]
        for feature in row["features"]: stats[code][feature] += 1
        groups[code].append(row)
    analysis = []
    for code, name in sorted(options.items()):
        group = groups[code]
        used, examples = set(), []
        for row in sorted(group, key=lambda x: (not any(e["comment"] for e in x["labels"]), x["seq"])):
            signature = tuple(row["features"])
            if signature in used: continue
            used.add(signature)
            comment = "；".join(dict.fromkeys(e["comment"] for e in row["labels"] if e["comment"]))
            examples.append(dict(reference=f"history_{row['seq']}", year=row["year"],
                previous=redact(row["previous"], row), current=redact(row["current_text"], row),
                human_comment=redact(comment,row), features=row["features"]))
            if len(examples) >= 4: break
        analysis.append(dict(code=code, name=name, count=len(group), features=dict(stats[code]), examples=examples))
    return render_context({"categories":analysis}), analysis
