"""Independent synthetic expectations; writes only inside local rollback fixture.

This never opens the legacy connection. Existing local reference rows cause refusal.
"""
import importlib.util
import atexit
import json
import re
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


class ScopedConnection:
    """Fail before execution if capture attempts an out-of-scope job query."""
    def cursor(self, **kwargs):
        underlying = connection.cursor(**kwargs)

        class ScopedCursor:
            def execute(self, sql, parameters):
                assert not re.search(r"\b(?:msdb|sysjobs|sysjobsteps)\b", sql, re.I), "Out-of-scope job query"
                return underlying.execute(sql, parameters)

            def fetchall(self):
                return underlying.fetchall()

        return ScopedCursor()


try:
    insert("SBRD_UNIVERSITY_MTL", UNIVERSITY_KEY="S_1", STAT_UNIVERSITY_ID="T001",
           UNIVERSITY_TYPE="Reg", UNIVERSITY_STATE="Current", ACTIVE="Y")
    for key in ["CFORM001", "CFORM002"]:
        insert("QA_OPENDATA_STAT_AUDIT_FORM", QA_OPENDATA_STAT_KEY=key, PERIOD_KEY="P1",
               SECTION="First", FORM_KEY="R_TEST", ACTIVE="Y",
               CHECK_STATUS="Processing" if key == "CFORM001" else None)
    insert("QA_OPENDATA_STAT_AUDIT_FORM", QA_OPENDATA_STAT_KEY="CFORM003", PERIOD_KEY="P1",
           SECTION="First", FORM_KEY="R_OTHER", ACTIVE="Y", CHECK_STATUS="PRIVATE_VALUE")
    for key in ["RESULT01", "RESULT02"]:
        insert("QA_OPENDATA_STAT_AUDIT_RESULT", AUDIT_RESULT_KEY=key, QA_OPENDATA_STAT_KEY="CFORM001",
               UNIVERSITY_KEY="S_1", ERROR_ID="已檢核", ACTIVE="Y")
    insert("QA_OPENDATA_STAT_AUDIT_RESULT", AUDIT_RESULT_KEY="RESULT03", QA_OPENDATA_STAT_KEY="LONG_MISSING_FORM_KEY",
           UNIVERSITY_KEY="S_2", ERROR_ID="PRIVATE_VAL", ACTIVE="Y")
    insert("QA_OPENDATA_STAT_AUDIT_SIGNATURE", AUDIT_SIGNATURE_KEY="SIG01", PERIOD_KEY="P_MISSING",
           SECTION="First", UNIVERSITY_KEY="S_1", HAVE_FILE="Y", ACTIVE="Y", ENTITY_STATUS="Processing")
    result = capture.capture(ScopedConnection(), "local-reference")
    assert result["model_comparison"] == []
    assert result["status"] == "CAPTURED" and result["query_failures"] == []
    assert len(result["query_audit"]) == 327
    assert result["job_steps"]["status"] == "NOT_APPLICABLE_USER_CONFIRMED"
    checks.append({"name": "capture stays within declared scope without SQL Agent query", "pass": True})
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
    state_profiles = capture.capture_state_profiles(connection, "local-reference")
    assert state_profiles["status"] == "CAPTURED" and len(state_profiles["query_audit"]) == 12
    expected_states = {
        "QA_OPENDATA_STAT_AUDIT_FORM/CHECK_STATUS": {"Processing": 1, "NULL": 1, "OTHER": 1},
        "QA_OPENDATA_STAT_AUDIT_RESULT/ERROR_ID": {"已檢核": 2, "OTHER": 1},
        "QA_OPENDATA_STAT_AUDIT_SIGNATURE/ENTITY_STATUS": {"Processing": 1},
        "QA_OPENDATA_STAT_AUDIT_NOTIFY/ITEM_TYPE": {},
    }
    for name, wanted in expected_states.items():
        actual = {r["bucket"]: r["row_count"] for r in state_profiles["profiles"][name]["rows"]}
        assert actual == wanted, name
        checks.append({"name": name + " fixed state buckets", "expected": wanted, "actual": actual, "pass": True})
    assert "PRIVATE_VAL" not in json.dumps(state_profiles, ensure_ascii=False)
    checks.append({"name": "unlisted state values are never exported", "pass": True})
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
          "local_read_only_capture": {"objects": len(result["objects"]), "queries": len(result["query_audit"]), "model_differences": len(result["model_comparison"]),
                                      "job_metadata_status": result["job_steps"]["status"]},
          "state_profile_capture": {"queries": 12, "raw_unknown_values_exported": False},
          "current_database_writes_executed": 0, "formal_acceptance": "NOT_RUN"}
(HERE / "checks.json").write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n")
completed = True
print(json.dumps({"status": "PASS", "checks": len(checks), "current_database_writes_executed": 0}))
