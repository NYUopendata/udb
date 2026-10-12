"""Independent original XLSX oracle and allowlisted local SQL acceptance replay."""

import hashlib
import json
import os
import re
import subprocess
import sys
from pathlib import Path

import pymssql
from openpyxl import load_workbook

from bootstrap_gate4 import ALLOWED, ROOT, TABLE, isolated


DOC = ROOT / "src/cli/docs/teacher/report-migration/teacher-part-time-hourly-fare"
EVIDENCE = DOC / "evidence"
LOCAL = Path("/tmp/udb-teacher13-gate4")
SOURCES = (("tvedb", "技職司/教13.技專私立學校兼任教師鐘點費.xlsx", "工作表2", 114),
           ("hedb", "高教司/教13.高教-私立學校兼任教師鐘點費.xlsx", "工作表1", 84))
SOURCE_ROOT = Path("/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部")
RANKS = ("Prof.", "A.P.", "Asst.Prof.", "lecturer")
KEY = ("PeriodKey", "DataSource", "UniversityKey", "Timings", "Rank")
COMPARE = (*KEY, "SameAsPublicUniversity", "Date", "Salary")


def digest(value):
    return hashlib.sha256(json.dumps(value, ensure_ascii=False, sort_keys=True,
                          default=str, separators=(",", ":")).encode()).hexdigest()


def connect(database):
    assert database in ALLOWED
    return isolated(database)


def scan(database):
    conn = connect(database)
    q = conn.cursor(as_dict=True)
    q.execute(f"SELECT * FROM dbo.[{TABLE}]")
    rows = q.fetchall()
    q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    sequence = q.fetchone()["NOW_VALUE"]
    conn.close()
    return {"database": database, "count": len(rows), "digestSha256": digest(rows),
            "activeY": sum(x["ACTIVE"] == "Y" for x in rows),
            "activeN": sum(x["ACTIVE"] == "N" for x in rows),
            "uniqueNaturalKeys": len({tuple(x[k] for k in KEY) for x in rows}),
            "sequenceNowValue": sequence, "formalWrites": 0}, rows


def school_keys(database):
    conn = connect(database)
    q = conn.cursor(as_dict=True)
    q.execute("""SELECT UNIVERSITY_ID,UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY
               WHERE ACTIVE='Y' AND (IS_OLD IS NULL OR IS_OLD<>'Y')""")
    rows = q.fetchall()
    conn.close()
    result = {}
    for item in rows:
        key = str(item["UNIVERSITY_ID"])[-4:]
        result.setdefault(key, set()).add(item["UNIVERSITY_KEY"])
    return {k: next(iter(v)) for k, v in result.items() if len(v) == 1}


def oracle(database):
    schools = school_keys(database)
    expected = []
    origins = []
    for unit, relative, sheet, count in SOURCES:
        path = SOURCE_ROOT / relative
        wb = load_workbook(path, read_only=True, data_only=True)
        rows = list(wb[sheet].iter_rows(min_row=1, max_row=count + 1, max_col=11, values_only=True))
        wb.close()
        assert len(rows) == count + 1 and tuple(rows[0]) == tuple(
            ["學年度", "學期", "學校代碼", "學校名稱", "授課時間", "是否與公立大專校院一致",
             "現行支給數額規定開始適用之日期", "教授", "副教授", "助理教授", "講師"])
        for number, cells in enumerate(rows[1:], 2):
            c = [str(v) if v is not None else "" for v in cells]
            assert c[0] == "114" and c[1] == "上" and c[2] in schools
            origins.append((unit, number, c))
            raw_date = c[6].split("(", 1)[0]
            match = re.fullmatch(r"(\d{4})[-/](\d{1,2})[-/](\d{1,2})", raw_date)
            assert match
            date = f"{int(match[1]) - 1911}/{match[2]}/{match[3]}"
            timings = {"日間": "Day", "夜間": "Night"}[c[4]]
            same = {"-": "-", "是": "Y", "否": "N"}[c[5]]
            for rank, salary in zip(RANKS, c[7:]):
                expected.append({"PeriodKey": "00002090C5F2",
                                 "DataSource": "TVEDB" if unit == "tvedb" else "HEDB",
                                 "UniversityId": c[2], "UniversityKey": schools[c[2]],
                                 "Timings": timings, "SameAsPublicUniversity": same,
                                 "Date": date, "Rank": rank, "Salary": int(salary),
                                 "HaveData": "Y", "Active": "N", "SerialKey": 1})
    assert len(origins) == 198 and len(expected) == 792
    assert len({tuple(x[k] for k in KEY) for x in expected}) == 792
    return origins, expected


def args(target):
    cmd = json.loads((EVIDENCE / "gate3-preview.command.json").read_text())
    cmd[-1] = target
    return cmd


def cli(database, label, target="mssql", tvedb_override=None):
    assert database in ALLOWED
    LOCAL.mkdir(parents=True, exist_ok=True)
    cmd = args(target)
    if tvedb_override:
        for flag, path in tvedb_override.items():
            cmd[cmd.index(flag) + 1] = str(path)
    item = json.loads(subprocess.check_output(
        ["docker", "inspect", "udb-acceptance-teacher12-20261012"]))[0]
    password = next(x.split("=", 1)[1] for x in item["Config"]["Env"]
                    if x.startswith("MSSQL_SA_PASSWORD="))
    env = os.environ.copy()
    env["IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING"] = (
        f"Server=127.0.0.1,14352;Database={database};User Id=sa;Password={password};"
        "Encrypt=False;TrustServerCertificate=True")
    run = subprocess.run(cmd, cwd=ROOT, env=env, capture_output=True, text=True, timeout=120)
    out = LOCAL / f"{label}.stdout.json"
    out.write_text(run.stdout)
    (LOCAL / f"{label}.stderr.txt").write_text(run.stderr)
    parsed = json.loads(run.stdout) if run.stdout.strip() else None
    return {"label": label, "database": database, "exit": run.returncode,
            "stdoutSha256": hashlib.sha256(out.read_bytes()).hexdigest(),
            "stderrSha256": hashlib.sha256(run.stderr.encode()).hexdigest(),
            "transactionStatus": parsed.get("transactionStatus") if parsed else None,
            "totals": parsed.get("totals") if parsed else None,
            "errorCode": parsed.get("code") if parsed else None,
            "issues": len(parsed.get("issues", [])) if parsed else None,
            "localStdout": str(out), "parsed": parsed}


def compare_preview(originals, expected, result):
    rows = result["parsed"]["rows"]
    assert len(rows) == len(expected)
    for index, (actual, desired) in enumerate(zip(rows, expected)):
        unit, number, cells = originals[index // 4]
        assert actual["source"] == unit and actual["sourceRowNumber"] == number
        assert actual["originalCells"] == cells, (index, "sourceCells")
        assert actual["target"] == desired, (index, "target")
    return {"originalRowsCompared": len(originals), "originalCellsCompared": len(originals) * 11,
            "targetsCompared": len(expected), "targetCellsCompared": len(expected) * len(expected[0]),
            "mismatches": 0, "expectedDigestSha256": digest(expected)}


def compare_sql(expected, actual, active_y=0):
    keyed = {tuple(row[k] for k in KEY): row for row in actual}
    assert len(keyed) == len(expected) == len(actual)
    for candidate in expected:
        row = keyed[tuple(candidate[k] for k in KEY)]
        for field in COMPARE:
            assert row[field] == candidate[field], (field, candidate)
        assert row["HAVE_DATA"] == "Y" and row["PartTimeTeacherHourlyFareSerialKey"] == 1
    assert sum(row["ACTIVE"] == "Y" for row in actual) == active_y
    return {"rowsCompared": len(expected), "businessCellsCompared": len(expected) * len(COMPARE),
            "mismatches": 0, "activeY": active_y, "activeN": len(expected) - active_y}


def seed(database, candidate, key, salary_delta=0):
    assert database in {"IPWEB_TEACHER13_PARTIAL_20261012", "IPWEB_TEACHER13_DIFF_20261012",
                        "IPWEB_TEACHER13_DUP_20261012"}
    conn = connect(database)
    q = conn.cursor()
    q.execute(f"""INSERT dbo.[{TABLE}] (
        PartTimeTeacherHourlyFareKey,PartTimeTeacherHourlyFareSerialKey,PeriodKey,DataSource,
        UniversityKey,Timings,SameAsPublicUniversity,[Date],[Rank],Salary,HAVE_DATA,
        ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
        VALUES (%s,1,%s,%s,%s,%s,%s,%s,%s,%s,'Y','Y','2026/10/12 00:00:00','Robot',1)""",
        (key, candidate["PeriodKey"], candidate["DataSource"], candidate["UniversityKey"],
         candidate["Timings"], candidate["SameAsPublicUniversity"], candidate["Date"],
         candidate["Rank"], candidate["Salary"] + salary_delta))
    conn.close()


def main():
    result = {"schema": "teacher13.gate4.replay.v1", "cases": [], "formalWrites": 0}
    main_db = "IPWEB_TEACHER13_MAIN_20261012"
    originals, expected = oracle(main_db)
    preview = cli(main_db, "preview", "json")
    assert preview["exit"] == 0 and preview["totals"]["written"] == 0
    result["previewOracle"] = compare_preview(originals, expected, preview)
    result["preview"] = {k: v for k, v in preview.items() if k != "parsed"}

    before, _ = scan(main_db)
    first = cli(main_db, "main-first")
    after, rows = scan(main_db)
    assert first["exit"] == 0 and first["totals"]["written"] == 792
    assert before["count"] == 0 and after["count"] == 792
    full = compare_sql(expected, rows)
    result["cases"].append({"case": "full", "before": before, "run": {k:v for k,v in first.items() if k!="parsed"},
                            "after": after, "oracle": full})
    repeat = cli(main_db, "main-repeat")
    repeated, rows = scan(main_db)
    assert repeat["exit"] == 0 and repeat["totals"]["ignored"] == 792
    assert repeat["totals"]["written"] == 0 and repeated == after
    result["cases"].append({"case": "repeat", "before": after,
                            "run": {k:v for k,v in repeat.items() if k!="parsed"},
                            "after": repeated, "oracle": compare_sql(expected, rows)})

    partial_db = "IPWEB_TEACHER13_PARTIAL_20261012"
    seed(partial_db, expected[0], "T13PART00001")
    seed(partial_db, expected[1], "T13PART00002")
    partial_before, _ = scan(partial_db)
    partial_run = cli(partial_db, "partial")
    partial_after, rows = scan(partial_db)
    assert partial_run["exit"] == 0 and partial_run["totals"]["ignored"] == 2
    assert partial_run["totals"]["written"] == 790 and partial_after["count"] == 792
    result["cases"].append({"case": "partial", "before": partial_before,
                            "run": {k:v for k,v in partial_run.items() if k!="parsed"},
                            "after": partial_after, "oracle": compare_sql(expected, rows, active_y=2)})

    diff_db = "IPWEB_TEACHER13_DIFF_20261012"
    seed(diff_db, expected[0], "T13DIFF00001", salary_delta=1)
    diff_before, _ = scan(diff_db)
    diff_run = cli(diff_db, "diff")
    diff_after, _ = scan(diff_db)
    assert diff_run["exit"] == 2 and diff_run["transactionStatus"] == "rejected"
    assert diff_after == diff_before and any("薪額" in x["reason"] for x in diff_run["parsed"]["rows"])
    result["cases"].append({"case": "different_existing", "before": diff_before,
                            "run": {k:v for k,v in diff_run.items() if k!="parsed"}, "after": diff_after})

    dup_db = "IPWEB_TEACHER13_DUP_20261012"
    seed(dup_db, expected[0], "T13DUPE00001")
    seed(dup_db, expected[0], "T13DUPE00002")
    dup_before, _ = scan(dup_db)
    dup_run = cli(dup_db, "duplicate-existing")
    dup_after, _ = scan(dup_db)
    assert dup_run["exit"] == 2 and dup_run["transactionStatus"] == "rejected"
    assert dup_after == dup_before
    assert any("既存業務鍵重複" in x["reason"] for x in dup_run["parsed"]["rows"])
    result["cases"].append({"case": "duplicate_existing", "before": dup_before,
                            "run": {k:v for k,v in dup_run.items() if k!="parsed"}, "after": dup_after})

    fault_db = "IPWEB_TEACHER13_FAULT_20261012"
    conn = connect(fault_db)
    conn.cursor().execute(f"ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT CK_T13_FAULT CHECK (Salary=-1)")
    conn.close()
    fault_before, _ = scan(fault_db)
    fault_run = cli(fault_db, "fault")
    fault_after, _ = scan(fault_db)
    assert fault_run["exit"] == 2 and fault_run["transactionStatus"] == "rolled_back"
    assert fault_after == fault_before
    conn = connect(fault_db)
    conn.cursor().execute(f"ALTER TABLE dbo.[{TABLE}] DROP CONSTRAINT CK_T13_FAULT")
    conn.close()
    retry = cli(fault_db, "fault-retry")
    retry_after, rows = scan(fault_db)
    assert retry["exit"] == 0 and retry["totals"]["written"] == 792
    result["cases"].append({"case": "fault_rollback_retry", "before": fault_before,
                            "fault": {k:v for k,v in fault_run.items() if k!="parsed"},
                            "afterFault": fault_after,
                            "retry": {k:v for k,v in retry.items() if k!="parsed"},
                            "afterRetry": retry_after, "oracle": compare_sql(expected, rows)})
    result["result"] = "PASS"
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
