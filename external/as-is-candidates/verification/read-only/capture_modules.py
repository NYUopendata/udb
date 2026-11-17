"""Capture definitions of the eight additional catalog consumers using SELECT only.

This does not execute views/procedures or recursively expand the migration scope.
Definitions remain in the private capture; the versioned artifact contains hashes.
"""
from contextlib import closing
from datetime import datetime, timezone
import json
import subprocess

from capture import DATABASE, HERE, ROOT, Reader, save, source_connection

MODULES = (
    "QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT",
    "QA_OPENDATA_STAT_FORM_AUDIT_ERROR_RESULT_REPORT",
    "QA_OPENDATA_STAT_FORM_AUDIT_RESULT",
    "SYS_B_NOTICE_READ",
    "ULISTBOOK_UNIVERSITY_LIST",
    "ULIST_COMPLEX_QUERY_FOR_UNIVERSITY_REPORT_VIEW",
    "ULIST_COMPLEX_QUERY_REPORT_VIEW",
    "ULIST_UNIVERSITY",
)
OUTPUT = HERE / "modules.json"


def capture_modules(connection):
    reader = Reader(connection)
    identity = reader.select("identity", "SELECT DB_NAME() AS database_name, HAS_PERMS_BY_NAME(DB_NAME(),'DATABASE','VIEW DEFINITION') AS can_view_definition")
    if identity["status"] != "PASS" or identity["rows"][0]["database_name"] != DATABASE:
        raise RuntimeError("Connected database identity could not be verified")
    modules = {}
    for name in MODULES:
        qualified = "dbo." + name
        modules[name] = {
            "module": reader.select(name + "/module", "SELECT o.type_desc,o.modify_date,m.definition,m.is_schema_bound,m.uses_ansi_nulls,m.uses_quoted_identifier FROM sys.objects o LEFT JOIN sys.sql_modules m ON m.object_id=o.object_id WHERE o.object_id=OBJECT_ID(%s)", (qualified,)),
            "columns": reader.select(name + "/columns", "SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.is_nullable FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id", (qualified,)),
            "dependencies": reader.select(name + "/dependencies", "SELECT OBJECT_SCHEMA_NAME(d.referencing_id) AS referencing_schema,OBJECT_NAME(d.referencing_id) AS referencing_object,o.type_desc AS referencing_type,d.referenced_server_name,d.referenced_database_name,d.referenced_schema_name,d.referenced_entity_name,d.is_ambiguous FROM sys.sql_expression_dependencies d JOIN sys.objects o ON o.object_id=d.referencing_id WHERE d.referencing_id=OBJECT_ID(%s) OR d.referenced_id=OBJECT_ID(%s) OR d.referenced_entity_name=%s", (qualified, qualified, name)),
        }
    failures = [q for q in reader.audit if q["status"] != "PASS"]
    unavailable = [name for name, facts in modules.items()
                   if facts["module"]["status"] != "PASS"
                   or not facts["module"].get("rows")
                   or facts["module"]["rows"][0]["definition"] is None]
    return {"schema_version": "verification.module-capture.v1",
            "captured_at": datetime.now(timezone.utc).isoformat(),
            "source_kind": "LIVE_READ_ONLY", "source_configuration": "slnOpenInfo/Web.config:IP_Conn",
            "source_revision": subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip(),
            "status": "CAPTURED_WITH_QUERY_GAPS" if failures or unavailable else "CAPTURED",
            "identity": identity, "modules": modules, "unavailable_definitions": unavailable,
            "query_audit": reader.audit, "query_failures": failures,
            "writes_executed": 0, "procedures_executed": 0, "personal_rows_exported": 0,
            "limitations": ["Catalog references do not prove external callers, dynamic SQL or scheduled execution.",
                            "Module semantics require source review; capture does not classify business ownership.",
                            "No procedure/view execution, deployment or independent acceptance performed."]}


if __name__ == "__main__":
    try:
        with closing(source_connection("legacy")) as connection:
            result = capture_modules(connection)
        save(result, OUTPUT)
        print(json.dumps({"status": result["status"], "modules": len(result["modules"]),
                          "queries": len(result["query_audit"]), "query_failures": len(result["query_failures"]),
                          "unavailable_definitions": result["unavailable_definitions"], "writes_executed": 0}))
        raise SystemExit(0 if result["status"] == "CAPTURED" else 1)
    except Exception as error:
        failure = {"status": "FAIL", "error_type": type(error).__name__,
                   "captured_at": datetime.now(timezone.utc).isoformat(), "writes_executed": 0}
        OUTPUT.write_text(json.dumps(failure, ensure_ascii=False, indent=2) + "\n")
        print(json.dumps(failure))
        raise SystemExit(1)
