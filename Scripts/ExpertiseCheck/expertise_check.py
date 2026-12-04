#!/usr/bin/env python3
"""根目錄執行：python3 Scripts/ExpertiseCheck/expertise_check.py --help。"""
import argparse
from concurrent.futures import ThreadPoolExecutor, wait, FIRST_COMPLETED
from datetime import datetime, timezone
import json
import os
from pathlib import Path
import sys
from threading import Lock
import time

from expertise.database import extract, extract_operation, extract_batches
from expertise.dataset import attach_labels, digest, prepare
from expertise.decision import DecisionError, FatalAPIError, MODEL, require_key
from expertise.methods import METHODS, get_method, run_configuration
from expertise.length_check import check_length, merge_length_result
from expertise.report import export, export_production
from expertise.corpus import analyze, example, render, summary_text, training_rows
from expertise.classification import RULES, render_context, render_guidance, without_length_rule
from expertise.remark_methods import REMARK_METHODS, get_remark_method

SCRIPT_DIR = Path(__file__).resolve().parent
ROOT = SCRIPT_DIR.parents[1]
BASELINE_OUTPUT = SCRIPT_DIR / "expertise-output/backtest-114-113"
DEFAULT_OUTPUT = SCRIPT_DIR / "expertise-output/backtest-114-113-v4"
PRODUCTION_OUTPUT = SCRIPT_DIR / "expertise-output/production"


def write_json(path, value):
    temp = path.with_suffix(path.suffix + ".tmp")
    temp.write_text(json.dumps(value, ensure_ascii=False, indent=2), encoding="utf-8")
    temp.replace(path)


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def prepare_command(args):
    directory = args.output.resolve()
    if (directory / "prepared.json").exists():
        raise ValueError("prepared.json已存在。沿用run即可；重新抽樣請選新的 --output 目錄。")
    directory.mkdir(parents=True, exist_ok=True, mode=0o700)
    if args.snapshot:
        source = read_json(args.snapshot)
    else:
        source = extract(args.config, args.year, args.baseline)
        write_json(directory / "source.json", source)
    prepared = prepare(source, args.year, args.baseline, args.count, args.seed)
    write_json(directory / "prepared.json", prepared)
    (directory / "context.md").write_text(prepared["context"], encoding="utf-8")
    write_json(directory / "options.json", prepared["options"])
    write_json(directory / "samples.json", prepared["samples"])
    write_json(directory / "analysis.json", {k: v for k, v in prepared.items() if k not in ("context", "samples")})
    # 保留所有年度的問題案例；包含未能進入 context 的列，供人工追查排除原因。
    historical_errors = [r for r in attach_labels(source) if any(c != "A" for c in r["codes"])]
    write_json(directory / "historical_errors.json", historical_errors)
    print(json.dumps(dict(output=str(directory), samples=len(prepared["samples"]),
                          sample_counts=prepared["sample_counts"],
                          context_history_count=prepared["context_history_count"]), ensure_ascii=False))
    return 0


def prepare_production_command(args):
    directory = args.output.resolve()
    if directory.exists() and any(directory.iterdir()):
        raise ValueError("正式處理輸出目錄非空；請為此 commit 指定新的 --output。")
    directory.mkdir(parents=True, exist_ok=True, mode=0o700)
    os.chmod(directory, 0o700)
    if args.batches:
        source = extract_batches(args.config, args.batches, args.year)
        if args.expected_count is not None and len(source["rows"]) != args.expected_count:
            raise ValueError(f"待檢核筆數為 {len(source['rows'])}，與預期 {args.expected_count} 不符。")
    else:
        source = extract_operation(args.config, args.operation)
    options = {x["code"]: x["name"] for x in source["options"]
               if x["kind"] == "SKILL_ERROR_CODE" and x["active"] == "Y"}
    if options.get("A") != "填報資料無誤":
        raise ValueError("資料庫有效選項缺少預期的 A：填報資料無誤。")
    options.setdefault("K", "超過35個字")  # K由Python字數檢核加入，不送交Decisions。
    unknown = set(options) - set(RULES)
    if unknown:
        raise ValueError("正式選項缺少分類準則：" + ", ".join(sorted(unknown)))
    categories = [dict(code=code, name=name) for code, name in sorted(options.items())]
    context = render_context(dict(categories=categories))
    samples = []
    seen = set()
    for row in source["rows"]:
        # API案例識別採本地流水號，避免傳出可回連資料庫的QC key或來源識別碼。
        case_id = f"case_{len(samples) + 1:05d}"
        if case_id in seen:
            raise ValueError("批次包含重複差異識別碼，停止避免結果覆寫。")
        seen.add(case_id)
        samples.append(dict(row, case_id=case_id))
    prepared = dict(profile="production", operation_id=args.operation,
                    batch_ids=source.get("batch_ids"),
                    year=source["target_year"], baseline=None, options=options,
                    samples=samples, context=context, context_version=1,
                    standards=RULES, source_hash=digest(dict(operation_id=args.operation,
                                                             rows=source["rows"])),
                    pending_count=len(samples), source=("ULIST_IMPORT_ROW_MAP/QC_TEACHER_EXPERTISE" if args.batches else "ULIST_EXPERTISE_ROW_MAP/QC_TEACHER_EXPERTISE"))
    write_json(directory / "prepared.json", prepared)
    (directory / "context.md").write_text(context, encoding="utf-8")
    write_json(directory / "options.json", options)
    write_json(directory / "samples.json", samples)
    if source.get("operation"):
        write_json(directory / "operation.json", source["operation"])
    print(json.dumps(dict(profile="production", operation_id=args.operation,
                          batch_ids=source.get("batch_ids"),
                          year=source["target_year"], pending=len(samples), output=str(directory)),
                     ensure_ascii=False))
    return 0


def run_command(args):
    run_started = time.monotonic()
    prepared = read_json(args.output / "prepared.json")
    method = get_method(args.method, args.predicate_threshold)
    length_checks = {row["case_id"]: check_length(row) for row in prepared["samples"]}
    if any(c["exceeded"] for c in length_checks.values()) and "K" not in prepared["options"]:
        raise ValueError("存在超過35字的專長，但選項缺少K；請補齊分類選項。")
    # 超長時choice也可能合併成兩個選項，備註逐項處理。
    if any(c["exceeded"] for c in length_checks.values()):
        if args.remark_method == "single" and not args.decisions_only:
            raise ValueError("字數K需與模型結果合併，備註請使用auto或per-option。")
        if args.remark_method == "auto": args.remark_method = "per-option"
    remark_method = get_remark_method(args.remark_method, args.method)
    model_context = without_length_rule(prepared["context"])
    model_options = {c: v for c, v in prepared["options"].items() if c != "K"}
    model_standards = {c: v for c, v in prepared.get("standards", {}).items() if c != "K"}
    key = require_key() if args.mode == "openai" else None
    directory = args.output / args.mode
    if method.name != "choice":
        directory = directory / method.name
    directory.mkdir(parents=True, exist_ok=True, mode=0o700)
    # request與人工答案分開存放；相同資料與設定才允許續跑。
    signature = digest(run_configuration(prepared, args.mode, method))
    manifest = directory / "run.json"
    if manifest.exists():
        if read_json(manifest)["signature"] != signature:
            raise ValueError("資料、context或判定規則已變更，禁止混用舊結果；請建立新的輸出目錄。")
    else:
        write_json(manifest, dict(signature=signature, mode=args.mode, model=method.model,
                                 method=method.name, method_version=method.version, settings=getattr(method, "settings", {}),
                                 started_at=datetime.now(timezone.utc).isoformat()))
    result_path = directory / "results.json"
    results = read_json(result_path) if result_path.exists() else []
    by_id = {r["case_id"]: r for r in results}
    api_fail = False
    fatal = False
    decisions_started = time.monotonic()
    timing = dict(decisions_processed=0, decisions_reused=0, responses_processed=0, responses_reused=0)
    for row in prepared["samples"]:
        case_id = row["case_id"]
        existing = by_id.get(case_id)
        if existing and not (args.retry_errors and existing["status"] == "error"):
            timing["decisions_reused"] += 1
            continue
        timing["decisions_processed"] += 1
        started = time.monotonic()
        fatal = False
        check = length_checks[case_id]
        write_json(directory / f"{case_id}.length-check.json", check)
        payload = method.make_request(row, model_context, model_options, standards=model_standards)
        write_json(directory / f"{case_id}.request.json", payload)
        try:
            raw = method.mock_response(payload, row) if args.mode == "mock" else method.post_request(payload, key)
            write_json(directory / f"{case_id}.response.json", raw)
            result = method.parse_response(raw, payload, standards=model_standards)
            result.update(response_id=raw.get("id", ""), usage=raw.get("usage", {}))
        except DecisionError as exc:
            result = dict(status="error", code="", probability=None, confidence=None, note=str(exc))
            api_fail = True
            fatal = isinstance(exc, FatalAPIError)
        result = merge_length_result(result, check)
        result["executor"] = method.mock_executor if args.mode == "mock" else "OpenAI/" + method.model
        result.update(case_id=case_id, mode=args.mode,
                      method=method.name, method_version=method.version,
                      elapsed_seconds=round(time.monotonic() - started, 3),
                      timestamp=datetime.now(timezone.utc).isoformat())
        by_id[case_id] = result
        results = list(by_id.values())
        write_json(result_path, results)
        # 每筆落盤；若程式被中斷，下次run讀取完成結果繼續。
        print(f"{case_id}: {result['status']} ({len(results)}/{len(prepared['samples'])}) "
              f"耗時 {result['elapsed_seconds']:.3f} 秒", flush=True)
        if fatal: break
    timing["decisions_seconds"] = round(time.monotonic() - decisions_started, 3)
    remark_results = None
    responses_started = time.monotonic()
    if not args.decisions_only:
        remark_results = run_remarks(args, prepared, results, directory, key, stop=fatal, timing=timing)
    timing["responses_seconds"] = round(time.monotonic() - responses_started, 3) if not args.decisions_only else 0
    timing["processing_seconds"] = round(time.monotonic() - run_started, 3)
    export_started = time.monotonic()
    report_directory = directory if remark_method.name == "single" else directory / "reports" / remark_method.name
    report_directory.mkdir(parents=True, exist_ok=True, mode=0o700)
    exporter = export_production if prepared.get("profile") == "production" else export
    summary = exporter(prepared, results, args.mode, report_directory / "results.xlsx", remark_results, timing=timing)
    timing["export_seconds"] = round(time.monotonic() - export_started, 3)
    timing["total_seconds"] = round(time.monotonic() - run_started, 3)
    summary["timing"] = timing
    summary.update(decision_method=method.name, remark_method=remark_method.name,
                   local_length_classified=sum(r.get("length_check", {}).get("exceeded", False) for r in results))
    write_json(report_directory / "summary.json", summary)
    print(f"本次總耗時 {timing['total_seconds']:.3f} 秒｜"
          f"Decisions {timing['decisions_seconds']:.3f} 秒（處理 {timing['decisions_processed']}、沿用 {timing['decisions_reused']}）｜"
          f"Responses {timing['responses_seconds']:.3f} 秒（處理 {timing['responses_processed']}、沿用 {timing['responses_reused']}）｜"
          f"Excel輸出 {timing['export_seconds']:.3f} 秒", flush=True)
    print(json.dumps(dict(excel=str(report_directory / "results.xlsx"), summary=summary), ensure_ascii=False))
    return 2 if (api_fail or summary["pending"] or summary["errors"] or
                 summary.get("remarks_pending") or summary.get("remarks_errors")) else 0


def run_remarks(args, prepared, decisions, directory, key, stop=False, timing=None):
    method = get_remark_method(args.remark_method, args.method)
    directory = directory / "remarks"
    if method.name != "single": directory = directory / method.name
    directory.mkdir(parents=True, exist_ok=True, mode=0o700)
    path = directory / "results.json"
    by_id = {r.get("job_id", r["case_id"]): r for r in read_json(path)} if path.exists() else {}
    journal = directory / "results.jsonl"
    if journal.exists():
        for line in journal.read_text(encoding="utf-8").splitlines():
            try:
                record = json.loads(line)
            except json.JSONDecodeError:
                continue
            by_id[record.get("job_id", record["case_id"])] = record
    decisions = {r["case_id"]: r for r in decisions}
    current, case_jobs = [], {}
    for row in prepared["samples"]:
        result = decisions.get(row["case_id"], {})
        if result.get("status") != "ok": continue
        jobs = method.jobs(row, result, without_length_rule(prepared["context"]), prepared["options"],
                           model=args.remark_model, standards=prepared.get("standards"))
        case_jobs[row["case_id"]] = jobs
        for job in jobs:
            payload = job["payload"]
            # single v1沿用舊payload雜湊，其他策略將版本納入識別。
            signature = digest(payload if (method.name, method.version) == ("single", 1) else
                               dict(payload=payload, method=method.name, version=method.version))
            existing = by_id.get(job["job_id"])
            if existing and existing.get("request_signature") != signature:
                raise ValueError("備註輸入或設定已變更，禁止混用舊結果；請使用新的輸出目錄。")
            current.append((row, job, signature, existing))
    pending = []
    for row, job, signature, existing in current:
        if existing and not (args.retry_errors and existing["status"] == "error"):
            if timing is not None: timing["responses_reused"] += 1
            continue
        if stop: continue
        pending.append((row, job, signature))

    journal_lock = Lock()

    def process_one(item):
        row, job, signature = item
        case_id, job_id, payload = row["case_id"], job["job_id"], job["payload"]
        write_json(directory / f"{job_id}.request.json", payload)
        started = time.monotonic()
        fatal = False
        try:
            raw = method.mock_response(payload, row) if args.mode == "mock" else method.post_request(payload, key)
            write_json(directory / f"{job_id}.response.json", raw)
            result = method.parse_response(raw, payload)
            result.update(response_id=raw.get("id", ""), usage=raw.get("usage", {}))
        except DecisionError as exc:
            result = dict(status="error", note=str(exc), category_supported=None, needs_review=True, evidence=[])
            fatal = isinstance(exc, FatalAPIError)
        result.update(case_id=case_id, job_id=job_id, code=job["code"],
                      method=method.name, method_version=method.version,
                      request_signature=signature, mode=args.mode,
                      executor=method.mock_executor if args.mode == "mock" else "OpenAI/Responses/" + args.remark_model,
                      elapsed_seconds=round(time.monotonic() - started, 3),
                      timestamp=datetime.now(timezone.utc).isoformat())
        with journal_lock:
            with journal.open("a", encoding="utf-8") as stream:
                stream.write(json.dumps(result, ensure_ascii=False) + "\n")
                stream.flush()
        return job_id, result, fatal

    with ThreadPoolExecutor(max_workers=args.responses_workers) as executor:
        remaining = iter(pending)
        futures = set()
        def submit_next():
            item = next(remaining, None)
            if item is None: return
            futures.add(executor.submit(process_one, item))
            if timing is not None: timing["responses_processed"] += 1
        for _ in range(args.responses_workers): submit_next()
        while futures:
            done, futures = wait(futures, return_when=FIRST_COMPLETED)
            for future in done:
                job_id, result, fatal = future.result()
                by_id[job_id] = result
                stop = stop or fatal
                print(f"{job_id}: remarks {result['status']} 耗時 {result['elapsed_seconds']:.3f} 秒", flush=True)
            if not stop:
                for _ in done: submit_next()

    write_json(path, [by_id[key] for key in sorted(by_id)])
    return [aggregate for case_id, jobs in case_jobs.items()
            if (aggregate := method.aggregate(case_id, jobs, by_id)) is not None]


def summarize_command(args):
    directory = args.output.resolve()
    if directory.exists(): raise ValueError("新版目錄已存在；請使用新的 --output，避免覆寫證據。")
    source, prepared = read_json(args.snapshot), read_json(args.prepared)
    rows, exclusions = training_rows(source, prepared)
    facts = analyze(rows, prepared["options"], exclusions)
    context = render(facts)
    directory.mkdir(parents=True, mode=0o700)
    write_json(directory / "corpus-analysis.json", facts)
    (directory / "summary.txt").write_text(summary_text(facts), encoding="utf-8")
    (directory / "context.md").write_text(context, encoding="utf-8")
    (directory / "classification-guide.md").write_text(render_guidance(facts), encoding="utf-8")
    # 全量錯誤案例庫保留本地；API使用摘要與涵蓋不同面向的代表例，不把17萬筆逐次送出。
    with (directory / "error-casebook.jsonl").open("w", encoding="utf-8") as f:
        for row in rows:
            if row["codes"] != ["A"]: f.write(json.dumps(example(row), ensure_ascii=False)+"\n")
    write_json(directory / "conflicts.json", facts["conflicts"])
    prepared.update(context=context, context_version=4, standards=facts["standards"],
                    analysis=facts["categories"], context_history_count=len(rows),
                    context_analysis_hash=digest(facts))
    write_json(directory / "prepared.json", prepared)
    write_json(directory / "samples.json", prepared["samples"])
    write_json(directory / "options.json", prepared["options"])
    print(json.dumps(dict(output=str(directory), total=facts["total"], correct=facts["correct"],
        errors=facts["errors"], representatives=facts["representative_count"],
        conflicts=facts["conflicting_pairs"], context_characters=len(context)), ensure_ascii=False))
    return 0


def add_run_arguments(run):
    run.add_argument("--output", type=Path, default=DEFAULT_OUTPUT)
    run.add_argument("--method", choices=sorted(METHODS), default="choice", help="判定方法；預設單選分類")
    run.add_argument("--predicate-threshold", type=float, help="predicate命中門檻（預設0.8），不確定區間轉人工複核")
    run.add_argument("--remark-method", choices=["auto", *sorted(REMARK_METHODS)], default="auto",
                     help="auto：單選用single，多標籤用per-option")
    run.add_argument("--mode", choices=["mock", "openai"], default="openai",
                     help="預設 openai：使用 OPENAI_API_KEY；mock：離線流程模擬")
    run.add_argument("--retry-errors", action="store_true", help="重新呼叫先前失敗列；已完成列不重送")
    run.add_argument("--decisions-only", action="store_true", help="僅分類，不生成個案備註")
    run.add_argument("--remark-model", default=MODEL, help="Responses備註模型；預設gpt-6-luna")
    run.add_argument("--responses-workers", type=int, default=8,
                     help="Responses備註並行數；預設8，可設1至32")


def main(argv=None):
    os.umask(0o077)
    parser = argparse.ArgumentParser(description="學術專長 AI 檢核：production依CLI commit處理；回測命令僅供實驗。")
    commands = parser.add_subparsers(dest="command", required=True)
    prep = commands.add_parser("prepare", aliases=["production-prepare"],
                               help="依指定CLI commit建立正式待檢核資料；不讀取歷史人工標籤")
    prep.add_argument("--operation", help="expertise-diff commit的64位operation ID")
    prep.add_argument("--batch", dest="batches", action="append",
                      help="來源匯入批次 ID；可重複指定，直接透過 UList row map 對應 QC 列")
    prep.add_argument("--year", type=int, help="使用 --batch 時指定 QC 年度")
    prep.add_argument("--expected-count", type=int, help="使用 --batch 時要求待檢核總筆數符合此值")
    prep.add_argument("--config", type=Path, default=ROOT / "slnOpenInfo/Web.config")
    prep.add_argument("--output", type=Path, default=PRODUCTION_OUTPUT)
    run = commands.add_parser("run", aliases=["production-run"], help="呼叫API處理正式prepared資料並輸出覆核Excel")
    add_run_arguments(run)
    run.set_defaults(output=PRODUCTION_OUTPUT)
    backtest_prep = commands.add_parser("backtest-prepare", help="建立歷史標籤抽樣，僅供回測實驗")
    backtest_prep.add_argument("--config", type=Path, default=ROOT / "slnOpenInfo/Web.config")
    backtest_prep.add_argument("--snapshot", type=Path, help="離線使用source.json，完全不連資料庫")
    backtest_prep.add_argument("--year", type=int, default=114)
    backtest_prep.add_argument("--baseline", type=int, default=113)
    backtest_prep.add_argument("--count", type=int, default=100)
    backtest_prep.add_argument("--seed", type=int, default=114113)
    backtest_prep.add_argument("--output", type=Path, default=DEFAULT_OUTPUT)
    backtest_run = commands.add_parser("backtest-run", help="執行歷史標籤比較回測實驗")
    add_run_arguments(backtest_run)
    backtest_run.set_defaults(output=DEFAULT_OUTPUT)
    summary = commands.add_parser("backtest-summarize", help="歷史人工標籤分析，僅供回測實驗")
    summary.add_argument("--snapshot", type=Path, default=SCRIPT_DIR / "expertise-output/source.json")
    summary.add_argument("--prepared", type=Path, default=BASELINE_OUTPUT / "prepared.json")
    summary.add_argument("--output", type=Path, default=DEFAULT_OUTPUT)
    args = parser.parse_args(argv)
    try:
        if args.command in ("run", "production-run", "backtest-run") and not 1 <= args.responses_workers <= 32:
            raise ValueError("--responses-workers 必須介於1至32。")
        if args.command in ("prepare", "production-prepare"):
            if bool(args.operation) == bool(args.batches):
                raise ValueError("prepare 必須且只能指定 --operation 或一個以上的 --batch。")
            if args.batches and (args.year is None or args.expected_count is None):
                raise ValueError("使用 --batch 時必須同時指定 --year 與 --expected-count。")
            if args.operation and (args.year is not None or args.expected_count is not None):
                raise ValueError("--year 與 --expected-count 僅適用於 --batch。")
            return prepare_production_command(args)
        if args.command == "backtest-prepare":
            if args.count <= 0: raise ValueError("count必須大於0。")
            return prepare_command(args)
        if args.command == "backtest-summarize": return summarize_command(args)
        return run_command(args)
    except (ValueError, FileNotFoundError) as exc:
        print(str(exc), file=sys.stderr)
        return 1
    except KeyboardInterrupt:
        print("已中斷；完成結果已逐筆保存，重跑同一命令可接續。", file=sys.stderr)
        return 130
    except Exception as exc:
        # 資料庫/HTTP函式庫的例外可能含主機與連線資訊，不直接回顯內容。
        print(f"執行失敗（{type(exc).__name__}）。請確認套件、資料庫連線及輸入檔格式。", file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
