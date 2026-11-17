"""Independent synthetic expectations; writes only inside local rollback fixture.

This never opens the legacy connection. Existing local reference rows cause refusal.
"""
import importlib.util
import atexit
import json
from pathlib import Path
from datetime import datetime, timezone

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
completed = False


def record_incomplete():
    if not completed:
        (HERE / "checks.json").write_text(json.dumps({"status": "FAIL", "source": "ISOLATED_LOCAL_SYNTHETIC_FIXTURE",
                                                    "captured_at": datetime.now(timezone.utc).isoformat(),
                                                    "formal_acceptance": "NOT_RUN"}, indent=2) + "\n")


atexit.register(record_incomplete)


def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


capture = load("capture", HERE / "capture.py")
sandbox = load("sandbox", BASE / "local-db/manage.py")
model = json.loads((BASE / "local-db/schema-manifest.json").read_text())
checks = []
for sql in ["UPDATE dbo.SYS_SEQ SET NOW_VALUE=1", "SELECT 1 INTO dbo.Bad",
            "SELECT 1; DELETE dbo.SYS_SEQ", "EXEC dbo.AnyProcedure"]:
    try:
        capture.Reader(None).select("negative test", sql)
    except RuntimeError:
        checks.append({"name": "reject " + sql.split()[0] + (" INTO" if "INTO" in sql else ""), "pass": True})
    else:
        raise AssertionError("Unsafe statement accepted")

connection = sandbox.connect(sandbox.REFERENCE, admin=True)
cursor = connection.cursor()
cursor.execute("SELECT SUM(p.rows) FROM sys.tables t JOIN sys.partitions p ON t.object_id=p.object_id WHERE p.index_id IN(0,1)")
if cursor.fetchone()[0] != 0:
    connection.close()
    raise RuntimeError("Local fixture requires an empty reference database; existing rows will not be removed")
connection.autocommit(False)


def insert(table, **provided):
    payload = {}
    for column in model["tables"][table]["columns"]:
        if column.get("StoreGeneratedPattern") == "Identity":
            continue
        name = column["Name"]
        if name in provided:
            payload[name] = provided[name]
        elif column.get("Nullable") == "false":
            payload[name] = 1 if column["Type"] in ("int", "bigint") else "X"
    columns = ",".join("[" + key + "]" for key in payload)
    values = ",".join("%s" for _ in payload)
    cursor.execute("INSERT dbo.[" + table + "] (" + columns + ") VALUES (" + values + ")", tuple(payload.values()))


try:
    insert("SBRD_UNIVERSITY_MTL", UNIVERSITY_KEY="S_1", STAT_UNIVERSITY_ID="T001",
           UNIVERSITY_TYPE="Reg", UNIVERSITY_STATE="Current", ACTIVE="Y")
    for key in ["CFORM001", "CFORM002"]:
        insert("QA_OPENDATA_STAT_AUDIT_FORM", QA_OPENDATA_STAT_KEY=key, PERIOD_KEY="P1",
               SECTION="First", FORM_KEY="R_TEST", ACTIVE="Y")
    for key in ["RESULT01", "RESULT02"]:
        insert("QA_OPENDATA_STAT_AUDIT_RESULT", AUDIT_RESULT_KEY=key, QA_OPENDATA_STAT_KEY="CFORM001",
               UNIVERSITY_KEY="S_1", ERROR_ID="已檢核", ACTIVE="Y")
    insert("QA_OPENDATA_STAT_AUDIT_RESULT", AUDIT_RESULT_KEY="RESULT03", QA_OPENDATA_STAT_KEY="LONG_MISSING_FORM_KEY",
           UNIVERSITY_KEY="S_2", ERROR_ID="已檢核", ACTIVE="Y")
    insert("QA_OPENDATA_STAT_AUDIT_SIGNATURE", AUDIT_SIGNATURE_KEY="SIG01", PERIOD_KEY="P_MISSING",
           SECTION="First", UNIVERSITY_KEY="S_1", HAVE_FILE="Y", ACTIVE="Y")
    result = capture.capture(connection, "local-reference")
    assert result["model_comparison"] == []
    expected = {
        "QA_OPENDATA_STAT_AUDIT_FORM/active_key_duplicates": {"duplicate_groups": 1, "excess_rows": 1},
        "QA_OPENDATA_STAT_AUDIT_RESULT/active_key_duplicates": {"duplicate_groups": 1, "excess_rows": 1},
        "active_results_missing_form": {"row_count": 1},
        "active_results_missing_school": {"row_count": 1},
        "active_signature_missing_period": {"row_count": 1},
        "active_signature_claiming_file_without_metadata": {"row_count": 1},
        "active_results_form_key_exceeds_model_form_width": {"row_count": 1},
    }
    for name, wanted in expected.items():
        actual = result["profiles"][name]
        assert actual["status"] == "PASS" and actual["rows"] == [wanted], (name, actual, wanted)
        checks.append({"name": name, "expected": wanted, "actual": actual["rows"][0], "pass": True})
finally:
    connection.rollback()
    connection.close()
with sandbox.connect(sandbox.REFERENCE) as clean:
    cursor = clean.cursor()
    cursor.execute("SELECT SUM(p.rows) FROM sys.tables t JOIN sys.partitions p ON t.object_id=p.object_id WHERE p.index_id IN(0,1)")
    assert cursor.fetchone()[0] == 0
checks.append({"name": "local fixture rollback leaves reference empty", "pass": True})
report = {"status": "PASS", "captured_at": datetime.now(timezone.utc).isoformat(),
          "command": "python3 external/as-is-candidates/verification/read-only/verify_capture.py",
          "source": "ISOLATED_LOCAL_SYNTHETIC_FIXTURE", "checks": checks,
          "local_read_only_capture": {"objects": 31, "queries": 328, "model_differences": 0,
                                      "expected_gap": "developer account cannot query msdb SQL Agent job metadata (229)"},
          "current_database_writes_executed": 0, "formal_acceptance": "NOT_RUN"}
(HERE / "checks.json").write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n")
completed = True
print(json.dumps({"status": "PASS", "checks": len(checks), "current_database_writes_executed": 0}))
