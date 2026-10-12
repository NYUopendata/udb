"""教14 independent original-to-preview-to-allowlisted-local-SQL replay."""

import hashlib
import json
import os
import re
import subprocess
from pathlib import Path

from openpyxl import load_workbook

from bootstrap_gate4 import ALLOWED, ROOT, SOURCE, TABLE, isolated


DOC = ROOT / "src/cli/docs/teacher/report-migration/teacher-working-after-retirement"
LOCAL = Path("/tmp/udb-teacher14-gate4")
POSITIONS = (("regular", 6), ("vocational", 7), ("research", 8))
KEY = ("serial_number", "year", "data_source", "university_key", "position")
DB = {name: f"IPWEB_TEACHER14_{name}_20261012" for name in
      ("MAIN", "YBOOT", "PARTIAL", "DIFF", "FAULT")}


def digest(value):
    return hashlib.sha256(json.dumps(value, ensure_ascii=False, sort_keys=True,
        default=str, separators=(",", ":")).encode()).hexdigest()


def scan(database):
    assert database in ALLOWED
    connection = isolated(database)
    q = connection.cursor(as_dict=True)
    q.execute(f"SELECT * FROM dbo.[{TABLE}] ORDER BY rpt_seq")
    rows = q.fetchall()
    q.execute("SELECT last_value FROM sys.identity_columns WHERE object_id=OBJECT_ID(%s)",
              (f"dbo.{TABLE}",))
    raw_identity = q.fetchone()["last_value"]
    identity = (int.from_bytes(raw_identity, "little", signed=True)
                if isinstance(raw_identity, bytes) else raw_identity)
    connection.close()
    return {"database": database, "count": len(rows), "rowsSha256": digest(rows),
            "identityLastValue": identity,
            "activeY": sum(row["active"] == "Y" for row in rows),
            "activeN": sum(row["active"] == "N" for row in rows),
            "distinctBusinessKeys": len({tuple(row[k] for k in KEY) for row in rows}),
            "formalWrites": 0}, rows


def schools(database):
    connection = isolated(database)
    q = connection.cursor(as_dict=True)
    q.execute("SELECT UNIVERSITY_ID, UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY "
              "WHERE ACTIVE='Y' AND (IS_OLD IS NULL OR IS_OLD<>'Y')")
    rows = q.fetchall()
    connection.close()
    result = {row["UNIVERSITY_ID"]: row["UNIVERSITY_KEY"] for row in rows}
    assert len(result) == len(rows) == 100
    return result


def oracle(database):
    refs = schools(database)
    sheet = load_workbook(SOURCE, read_only=True, data_only=True)["工作表1"]
    originals = []
    expected = []
    for number, row in enumerate(sheet.iter_rows(min_row=2, max_row=101, max_col=9,
                                                 values_only=True), 2):
        cells = ["" if v is None else str(v) for v in row]
        assert len(cells) == 9 and cells[0] == "114" and cells[3] in refs
        numbers = [int(x) for x in cells[5:9]]
        assert all(x >= 0 for x in numbers) and numbers[0] == sum(numbers[1:])
        originals.append((number, cells))
        for position, index in POSITIONS:
            expected.append({"SerialNumber": 1, "Year": 114, "DataSource": "MOE",
                             "UniversityId": cells[3], "UniversityKey": refs[cells[3]],
                             "Position": position, "Count": int(cells[index]), "Active": "N"})
    assert len(originals) == 100 and len(expected) == 300
    assert sum(x["Count"] for x in expected) == 504
    return originals, expected


def cli(database, label, target="mssql", overrides=None):
    assert database in ALLOWED
    LOCAL.mkdir(parents=True, exist_ok=True)
    command = json.loads((DOC / "evidence/gate3-preview.command.json").read_text())
    command[-1] = target
    for flag, path in (overrides or {}).items():
        command[command.index(flag) + 1] = str(path)
    item = json.loads(subprocess.check_output(
        ["docker", "inspect", "udb-acceptance-teacher12-20261012"]))[0]
    password = next(x.split("=", 1)[1] for x in item["Config"]["Env"]
                    if x.startswith("MSSQL_SA_PASSWORD="))
    env = os.environ.copy()
    env["IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING"] = (
        f"Server=127.0.0.1,14352;Database={database};User Id=sa;Password={password};"
        "Encrypt=False;TrustServerCertificate=True")
    run = subprocess.run(command, cwd=ROOT, env=env, capture_output=True, text=True,
                         timeout=180)
    stdout = LOCAL / f"{label}.stdout.json"
    stdout.write_text(run.stdout)
    (LOCAL / f"{label}.stderr.txt").write_text(run.stderr)
    parsed = json.loads(run.stdout) if run.stdout.strip() else None
    return {"label": label, "database": database, "exit": run.returncode,
            "stdoutSha256": hashlib.sha256(stdout.read_bytes()).hexdigest(),
            "stderrSha256": hashlib.sha256(run.stderr.encode()).hexdigest(),
            "localStdout": str(stdout), "transactionStatus":
            parsed.get("transactionStatus") if parsed else None,
            "totals": parsed.get("totals") if parsed else None,
            "errorCode": parsed.get("code") if parsed else None,
            "parsed": parsed}


def public_run(run):
    return {key: value for key, value in run.items() if key != "parsed"}


def compare_preview(originals, expected, parsed):
    rows = parsed["rows"]
    assert len(rows) == 300
    for index, (actual, candidate) in enumerate(zip(rows, expected)):
        number, cells = originals[index // 3]
        assert actual["sourceRowNumber"] == number and actual["originalCells"] == cells
        assert actual["target"] == candidate, (index, candidate)
    return {"originalRows": 100, "originalCells": 900, "targetRows": 300,
            "targetCells": 2400, "mismatches": 0, "expectedSha256": digest(expected)}


def compare_sql(expected, rows, active_y=0):
    lookup = {tuple(row[k] for k in KEY): row for row in rows}
    assert len(lookup) == len(rows) == len(expected)
    assert len({row["rpt_seq"] for row in rows}) == len(rows)
    assert all(set(row) == {"rpt_seq", "serial_number", "year", "data_source",
                            "university_key", "position", "count", "active",
                            "trx_date", "trx_user", "trx_user_serial_key"}
               for row in rows)
    for candidate in expected:
        key = (candidate["SerialNumber"], candidate["Year"], candidate["DataSource"],
               candidate["UniversityKey"], candidate["Position"])
        actual = lookup[key]
        assert actual["count"] == candidate["Count"]
        assert actual["active"] in ("Y", "N")
        assert actual["trx_user"] == "Robot" and actual["trx_user_serial_key"] == 1
        assert re.fullmatch(r"\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}", actual["trx_date"])
        assert actual["rpt_seq"] > 0
    assert sum(row["active"] == "Y" for row in rows) == active_y
    assert {row["position"] for row in rows} == {"regular", "vocational", "research"}
    totals = {position: sum(row["count"] for row in rows if row["position"] == position)
              for position, _ in POSITIONS}
    assert totals == {"regular": 427, "vocational": 76, "research": 1}
    return {"rowsCompared": 300, "businessCellsCompared": 1800,
            "schemaColumnsCompared": 11, "rptSeqUnique": True,
            "trxDateFormat": "yyyy/MM/dd HH:mm:ss", "mismatches": 0,
            "positionTotals": totals, "activeY": active_y, "activeN": 300 - active_y}


def seed(database, candidates, delta=0):
    assert database in {DB["YBOOT"], DB["PARTIAL"], DB["DIFF"]}
    connection = isolated(database)
    q = connection.cursor()
    q.executemany(f"INSERT dbo.[{TABLE}] (serial_number,[year],data_source,"
                  "university_key,position,[count],active,trx_date,trx_user,"
                  "trx_user_serial_key) VALUES (1,114,'MOE',%s,%s,%s,'Y',"
                  "'2026/10/12 00:00:00','Robot',1)",
                  [(item["UniversityKey"], item["Position"], item["Count"] + delta)
                   for item in candidates])
    connection.close()


def case(report, name, database, run, before, after, oracle_result=None):
    report["cases"].append({"case": name, "before": before, "run": public_run(run),
                            "after": after, "oracle": oracle_result})


def main():
    result = {"schema": "teacher14.gate4.replay.v1", "cases": [], "formalWrites": 0}
    originals, expected = oracle(DB["MAIN"])
    preview = cli(DB["MAIN"], "preview", "json")
    assert preview["exit"] == 0 and preview["totals"]["written"] == 0
    result["previewOracle"] = compare_preview(originals, expected, preview["parsed"])
    result["preview"] = public_run(preview)

    before, _ = scan(DB["MAIN"])
    assert before["count"] == 0
    first = cli(DB["MAIN"], "main-first")
    after, rows = scan(DB["MAIN"])
    assert first["exit"] == 0 and first["totals"]["written"] == 300
    assert after["count"] == 300
    case(result, "first_import", DB["MAIN"], first, before, after,
         compare_sql(expected, rows))
    repeated = cli(DB["MAIN"], "main-repeat")
    again, rows = scan(DB["MAIN"])
    assert repeated["exit"] == 0 and repeated["totals"]["ignored"] == 300
    assert again == after
    case(result, "same_value_repeat", DB["MAIN"], repeated, after, again,
         compare_sql(expected, rows))

    seed(DB["YBOOT"], expected)
    before, _ = scan(DB["YBOOT"])
    assert before["activeY"] == 300
    run = cli(DB["YBOOT"], "yboot-repeat")
    after, rows = scan(DB["YBOOT"])
    assert run["exit"] == 0 and run["totals"]["ignored"] == 300 and before == after
    case(result, "preserve_existing_y", DB["YBOOT"], run, before, after,
         compare_sql(expected, rows, 300))

    seed(DB["PARTIAL"], expected[:150])
    before, _ = scan(DB["PARTIAL"])
    run = cli(DB["PARTIAL"], "partial")
    after, rows = scan(DB["PARTIAL"])
    assert run["exit"] == 0 and run["totals"]["ignored"] == 150
    assert run["totals"]["written"] == 150 and after["count"] == 300
    case(result, "partial_fill", DB["PARTIAL"], run, before, after,
         compare_sql(expected, rows, 150))

    seed(DB["DIFF"], expected[:1], delta=1)
    before, _ = scan(DB["DIFF"])
    run = cli(DB["DIFF"], "existing-diff")
    after, _ = scan(DB["DIFF"])
    assert run["exit"] == 2 and run["transactionStatus"] == "rejected"
    assert before == after
    case(result, "existing_diff_rejected", DB["DIFF"], run, before, after)

    before, _ = scan(DB["FAULT"])
    connection = isolated(DB["FAULT"])
    q = connection.cursor()
    q.execute(f"ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT CK_T14_FAULT "
              "CHECK (position<>'research')")
    connection.close()
    run = cli(DB["FAULT"], "sql-fault")
    after, _ = scan(DB["FAULT"])
    assert run["exit"] == 2 and run["transactionStatus"] == "rolled_back"
    assert before["count"] == after["count"] == 0 and before["rowsSha256"] == after["rowsSha256"]
    case(result, "sql_fault_rollback", DB["FAULT"], run, before, after)
    connection = isolated(DB["FAULT"])
    connection.cursor().execute(f"ALTER TABLE dbo.[{TABLE}] DROP CONSTRAINT CK_T14_FAULT")
    connection.close()
    before, _ = scan(DB["FAULT"])
    run = cli(DB["FAULT"], "sql-retry")
    after, rows = scan(DB["FAULT"])
    assert run["exit"] == 0 and run["totals"]["written"] == 300
    case(result, "retry_after_sql_fault", DB["FAULT"], run, before, after,
         compare_sql(expected, rows))

    (DOC / "evidence/gate4-replay-summary.json").write_text(
        json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({"schema": result["schema"], "cases": len(result["cases"]),
                      "preview": result["previewOracle"], "formalWrites": 0},
                     ensure_ascii=False))


if __name__ == "__main__":
    main()
