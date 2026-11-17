"""SELECT-only metadata and aggregate capture for the named Verification sources.

No arbitrary SQL/connection-string CLI and no row-level personal-data export.
Raw module/default definitions stay in a private local capture; Git output uses hashes.
"""
import argparse
from contextlib import closing
from datetime import datetime, timezone
import hashlib
import importlib.util
import json
import os
from pathlib import Path
import re
import subprocess
import uuid
import xml.etree.ElementTree as ET

import pymssql

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
BASE = HERE.parent
MANIFEST = BASE / "local-db/schema-manifest.json"
SERVER = "140.125.243.100"
DATABASE = "IP_114_PRODUCTION"


def source_connection(source):
    if source == "local-reference":
        spec = importlib.util.spec_from_file_location("sandbox", BASE / "local-db/manage.py")
        sandbox = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(sandbox)
        return sandbox.connect(sandbox.REFERENCE)
    entry = next(e for e in ET.parse(ROOT / "slnOpenInfo/Web.config").getroot().find("connectionStrings").findall("add") if e.get("name") == "IP_Conn")
    fields = {}
    for part in entry.get("connectionString").split(";"):
        if "=" in part:
            key, value = part.split("=", 1)
            fields[key.strip().lower()] = value.strip()
    if fields.get("data source", fields.get("server")) != SERVER or fields.get("initial catalog", fields.get("database")) != DATABASE:
        raise RuntimeError("Repository connection target changed; review before querying")
    return pymssql.connect(server=SERVER, database=DATABASE,
                           user=fields.get("user id", fields.get("uid")),
                           password=fields.get("password", fields.get("pwd")),
                           login_timeout=5, timeout=30, charset="UTF-8", autocommit=True)


class Reader:
    def __init__(self, connection):
        self.connection = connection
        self.audit = []

    def select(self, label, sql, parameters=()):
        tokens = re.sub(r"N?'(?:''|[^'])*'", "''", sql, flags=re.I)
        forbidden = r"\b(?:INTO|INSERT|UPDATE|DELETE|MERGE|EXEC(?:UTE)?|CREATE|ALTER|DROP|TRUNCATE|GRANT|REVOKE|DENY|OPENROWSET|OPENQUERY|OPENDATASOURCE)\b"
        if not sql.lstrip().upper().startswith("SELECT ") or ";" in sql or re.search(forbidden, tokens, re.I):
            raise RuntimeError("Only the built-in single SELECT statements are supported")
        entry = {"label": label, "statement_sha256": hashlib.sha256(sql.encode()).hexdigest(),
                 "verb": "SELECT", "status": "NOT_RUN"}
        self.audit.append(entry)
        try:
            cursor = self.connection.cursor(as_dict=True)
            cursor.execute(sql, tuple(parameters))
            rows = cursor.fetchall()
            entry.update(status="PASS", row_count=len(rows))
            return {"status": "PASS", "rows": rows}
        except pymssql.Error as error:
            entry.update(status="QUERY_FAILED", error_type=type(error).__name__, error_code=error.args[0] if error.args else None)
            return {k: v for k, v in entry.items() if k != "statement_sha256"}


def capture(connection, source):
    manifest = json.loads(MANIFEST.read_text())
    names = sorted(set(manifest["tables"]) | set(manifest["views"]))
    if any(not re.fullmatch(r"[A-Z][A-Z0-9_]+", name) for name in names):
        raise RuntimeError("Invalid object identifier in manifest")
    reader = Reader(connection)
    identity = reader.select("identity", "SELECT DB_NAME() AS database_name, CONVERT(nvarchar(128),SERVERPROPERTY('ProductVersion')) AS product_version, HAS_PERMS_BY_NAME(DB_NAME(),'DATABASE','VIEW DEFINITION') AS can_view_definition")
    expected_db = DATABASE if source == "legacy" else "VerificationLegacyReference"
    if identity["status"] != "PASS" or identity["rows"][0]["database_name"] != expected_db:
        raise RuntimeError("Connected database identity could not be verified")
    objects = {}
    for name in names:
        qualified = "dbo." + name
        facts = {
            "object": reader.select(name + "/object", "SELECT o.object_id,o.name,o.type,o.type_desc,o.create_date,o.modify_date FROM sys.objects o WHERE o.object_id=OBJECT_ID(%s)", (qualified,)),
            "columns": reader.select(name + "/columns", "SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.is_computed,c.collation_name,d.definition AS default_definition,cc.definition AS computed_definition,ic.seed_value,ic.increment_value FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id LEFT JOIN sys.default_constraints d ON d.object_id=c.default_object_id LEFT JOIN sys.computed_columns cc ON cc.object_id=c.object_id AND cc.column_id=c.column_id LEFT JOIN sys.identity_columns ic ON ic.object_id=c.object_id AND ic.column_id=c.column_id WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id", (qualified,)),
            "indexes": reader.select(name + "/indexes", "SELECT i.index_id,i.name,i.type_desc,i.is_unique,i.is_primary_key,i.is_unique_constraint,i.is_disabled,i.has_filter,i.filter_definition FROM sys.indexes i WHERE i.object_id=OBJECT_ID(%s) AND i.index_id>0 ORDER BY i.index_id", (qualified,)),
            "index_columns": reader.select(name + "/index_columns", "SELECT k.index_id,c.name,k.key_ordinal,k.index_column_id,k.is_descending_key,k.is_included_column FROM sys.index_columns k JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id WHERE k.object_id=OBJECT_ID(%s) ORDER BY k.index_id,k.index_column_id", (qualified,)),
            "foreign_keys": reader.select(name + "/foreign_keys", "SELECT f.name,f.is_disabled,f.is_not_trusted,f.delete_referential_action_desc,f.update_referential_action_desc,pc.name AS parent_column,OBJECT_SCHEMA_NAME(f.referenced_object_id) AS referenced_schema,OBJECT_NAME(f.referenced_object_id) AS referenced_table,rc.name AS referenced_column,k.constraint_column_id FROM sys.foreign_keys f JOIN sys.foreign_key_columns k ON k.constraint_object_id=f.object_id JOIN sys.columns pc ON pc.object_id=k.parent_object_id AND pc.column_id=k.parent_column_id JOIN sys.columns rc ON rc.object_id=k.referenced_object_id AND rc.column_id=k.referenced_column_id WHERE f.parent_object_id=OBJECT_ID(%s) ORDER BY f.name,k.constraint_column_id", (qualified,)),
            "checks": reader.select(name + "/checks", "SELECT name,definition,is_disabled,is_not_trusted FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(%s) ORDER BY name", (qualified,)),
            "triggers": reader.select(name + "/triggers", "SELECT t.name,t.is_disabled,t.is_instead_of_trigger,m.definition FROM sys.triggers t LEFT JOIN sys.sql_modules m ON m.object_id=t.object_id WHERE t.parent_id=OBJECT_ID(%s) ORDER BY t.name", (qualified,)),
            "module": reader.select(name + "/module", "SELECT m.definition,m.is_schema_bound,m.uses_ansi_nulls,m.uses_quoted_identifier FROM sys.sql_modules m WHERE m.object_id=OBJECT_ID(%s)", (qualified,)),
            "dependencies": reader.select(name + "/dependencies", "SELECT OBJECT_SCHEMA_NAME(d.referencing_id) AS referencing_schema,OBJECT_NAME(d.referencing_id) AS referencing_object,o.type_desc AS referencing_type,d.referenced_server_name,d.referenced_database_name,d.referenced_schema_name,d.referenced_entity_name,d.is_ambiguous FROM sys.sql_expression_dependencies d JOIN sys.objects o ON o.object_id=d.referencing_id WHERE d.referencing_id=OBJECT_ID(%s) OR d.referenced_id=OBJECT_ID(%s) OR d.referenced_entity_name=%s", (qualified, qualified, name)),
            "row_count_estimate": reader.select(name + "/row_count_estimate", "SELECT SUM(p.rows) AS estimated_rows FROM sys.partitions p WHERE p.object_id=OBJECT_ID(%s) AND p.index_id IN(0,1)", (qualified,)),
        }
        objects[name] = facts
    profiles = {}
    business_keys = {
        "QA_OPENDATA_STAT_AUDIT_FORM": ["PERIOD_KEY", "SECTION", "FORM_KEY"],
        "QA_OPENDATA_STAT_AUDIT_RESULT": ["QA_OPENDATA_STAT_KEY", "UNIVERSITY_KEY"],
        "QA_OPENDATA_STAT_AUDIT_SIGNATURE": ["PERIOD_KEY", "SECTION", "UNIVERSITY_KEY"],
        "QA_OPENDATA_STAT_AUDIT_NOTIFY": ["PERIOD_KEY", "SECTION", "UNIVERSTIY_KEY", "ITEM_TYPE"],
    }
    for table, keys in business_keys.items():
        group = ",".join("[" + key + "]" for key in keys)
        profiles[table + "/active_key_duplicates"] = reader.select(table + "/active_key_duplicates", f"SELECT COUNT_BIG(*) AS duplicate_groups,COALESCE(SUM(n-1),0) AS excess_rows FROM (SELECT COUNT_BIG(*) AS n FROM dbo.[{table}] WHERE ACTIVE='Y' GROUP BY {group} HAVING COUNT_BIG(*)>1) d")
        projections = ["COUNT_BIG(*) AS total_rows", "SUM(CASE WHEN ACTIVE='Y' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS active_rows"]
        for key in keys:
            projections.extend([f"SUM(CASE WHEN [{key}] IS NULL THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS [{key}_nulls]", f"MAX(DATALENGTH([{key}])) AS [{key}_max_bytes]"])
        profiles[table + "/counts_and_keys"] = reader.select(table + "/counts_and_keys", "SELECT " + ",".join(projections) + f" FROM dbo.[{table}]")
    aggregate_queries = {
        "active_results_missing_form": "SELECT COUNT_BIG(*) AS row_count FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r WHERE r.ACTIVE='Y' AND NOT EXISTS(SELECT 1 FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f WHERE f.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY)",
        "active_results_missing_school": "SELECT COUNT_BIG(*) AS row_count FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r WHERE r.ACTIVE='Y' AND NOT EXISTS(SELECT 1 FROM dbo.SBRD_UNIVERSITY_MTL u WHERE u.UNIVERSITY_KEY=r.UNIVERSITY_KEY)",
        "active_signature_missing_period": "SELECT COUNT_BIG(*) AS row_count FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s WHERE s.ACTIVE='Y' AND NOT EXISTS(SELECT 1 FROM dbo.SYS_B_PERIOD p WHERE p.PERIOD_KEY=s.PERIOD_KEY)",
        "active_signature_claiming_file_without_metadata": "SELECT COUNT_BIG(*) AS row_count FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s WHERE s.ACTIVE='Y' AND s.HAVE_FILE='Y' AND NOT EXISTS(SELECT 1 FROM dbo.SYS_B_FILE f WHERE f.DATA_KEY=s.AUDIT_SIGNATURE_KEY)",
        "active_results_form_key_exceeds_model_form_width": "SELECT COUNT_BIG(*) AS row_count FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT WHERE ACTIVE='Y' AND DATALENGTH(QA_OPENDATA_STAT_KEY)>24",
        "period_distribution": "SELECT YEAR,SEMESTER,COUNT_BIG(*) AS row_count FROM dbo.SYS_B_PERIOD GROUP BY YEAR,SEMESTER ORDER BY YEAR,SEMESTER",
        "form_stage_counts": "SELECT SUM(CASE WHEN SECTION='First' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS first_rows,SUM(CASE WHEN SECTION='Second' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS second_rows,SUM(CASE WHEN SECTION IS NULL OR SECTION NOT IN('First','Second') THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS other_rows FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE ACTIVE='Y'",
        "progress_view_negative_remaining": "SELECT COUNT_BIG(*) AS total_view_rows,SUM(CASE WHEN UNDONE_COUNT<0 THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS negative_remaining_rows FROM dbo.QA_OPENDATA_STAT_FORM_CURRENT_STATUS",
    }
    for label, sql in aggregate_queries.items():
        profiles[label] = reader.select(label, sql)
    values = ",".join("(%s)" for _ in names)
    jobs = reader.select("job_step_literal_references", "SELECT DISTINCT j.name AS job_name,s.step_id,s.subsystem,v.object_name,CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),s.command)),2) AS command_sha256 FROM msdb.dbo.sysjobs j JOIN msdb.dbo.sysjobsteps s ON s.job_id=j.job_id CROSS JOIN (VALUES " + values + ") v(object_name) WHERE CHARINDEX(v.object_name,UPPER(s.command))>0", names)
    mismatches = []
    for table, expected in manifest["tables"].items():
        facts = objects[table]
        if facts["object"]["status"] != "PASS" or not facts["object"].get("rows"):
            mismatches.append({"object": table, "difference": "OBJECT_MISSING_OR_NOT_VISIBLE"})
            continue
        if facts["columns"]["status"] != "PASS":
            mismatches.append({"object": table, "difference": "COLUMN_QUERY_FAILED"})
            continue
        actual = {c["name"]: c for c in facts["columns"]["rows"]}
        expected_names = {c["Name"] for c in expected["columns"]}
        for name in sorted(set(actual) - expected_names):
            mismatches.append({"object": table, "column": name, "difference": "ADDITIONAL_COLUMN"})
        for col in expected["columns"]:
            name = col["Name"]
            row = actual.get(name)
            if row is None:
                mismatches.append({"object": table, "column": name, "difference": "MISSING_COLUMN"})
                continue
            length = int(col["MaxLength"]) * (2 if col["Type"] == "nvarchar" else 1) if "MaxLength" in col else {"int": 4, "bigint": 8}[col["Type"]]
            for field, wanted in {"type_name": col["Type"], "max_length": length, "is_nullable": col.get("Nullable") != "false", "is_identity": col.get("StoreGeneratedPattern") == "Identity"}.items():
                if row[field] != wanted:
                    mismatches.append({"object": table, "column": name, "difference": field, "model": wanted, "actual": row[field]})
        if facts["indexes"]["status"] == facts["index_columns"]["status"] == "PASS":
            pk_ids = {i["index_id"] for i in facts["indexes"]["rows"] if i["is_primary_key"]}
            key = [c["name"] for c in sorted(facts["index_columns"]["rows"], key=lambda c:c["key_ordinal"]) if c["index_id"] in pk_ids and c["key_ordinal"]>0]
            if key != expected["pk_in_ssdl"]:
                mismatches.append({"object": table, "difference": "PRIMARY_KEY", "model": expected["pk_in_ssdl"], "actual": key})
    failures = [q for q in reader.audit if q["status"] != "PASS"]
    return {"schema_version": "verification.read-only-capture.v1", "captured_at": datetime.now(timezone.utc).isoformat(),
            "source_kind": "LIVE_READ_ONLY" if source == "legacy" else "LOCAL_MODEL_ONLY",
            "source_revision": subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip(),
            "source_configuration": "slnOpenInfo/Web.config:IP_Conn" if source == "legacy" else "local-db/manage.py",
            "model_manifest_sha256": hashlib.sha256(MANIFEST.read_bytes()).hexdigest(),
            "status": "CAPTURED_WITH_QUERY_GAPS" if failures else "CAPTURED",
            "identity": identity, "objects": objects, "profiles": profiles, "job_steps": jobs,
            "model_comparison_scope": ["Table column presence/type/length/nullability/identity", "Table primary key columns/order"],
            "model_comparison_excludes": ["Additional unique indexes and constraints", "Defaults/computed expressions/collation", "View definition semantics", "Data correctness"],
            "model_comparison": mismatches, "query_audit": reader.audit, "query_failures": failures,
            "writes_executed": 0, "personal_rows_exported": 0,
            "limitations": ["Separate SELECT statements, not a transactionally consistent full snapshot.",
                            "Catalog dependencies and literal job references do not prove all dynamic/external writers.",
                            "Row-count estimates are metadata only; explicit profiles are exact at query time.",
                            "Active deployment ownership and independent review remain unverified.",
                            "No production write test, actual file existence check or API acceptance performed."]}


def publicize(value):
    if isinstance(value, dict):
        result = {}
        for key, item in value.items():
            if key.endswith("definition") and isinstance(item, str):
                result[key] = {"sha256": hashlib.sha256(item.encode()).hexdigest(), "characters": len(item), "text_in_private_capture_only": True}
            else:
                result[key] = publicize(item)
        return result
    if isinstance(value, list):
        return [publicize(v) for v in value]
    return value


def capture_state_profiles(connection, source):
    """Only counts of fixed, known labels; unknown source values are never exported."""
    reader = Reader(connection)
    identity = reader.select("identity", "SELECT DB_NAME() AS database_name")
    expected = DATABASE if source == "legacy" else "VerificationLegacyReference"
    if identity["status"] != "PASS" or identity["rows"][0]["database_name"] != expected:
        raise RuntimeError("Connected database identity could not be verified")
    scopes = {
        "QA_OPENDATA_STAT_AUDIT_FORM": {"CHECK_STATUS": ["Processing", "Finished", "Y"], "SECTION": ["First", "Second"]},
        "QA_OPENDATA_STAT_AUDIT_RESULT": {"ERROR_ID": ["已檢核"]},
        "QA_OPENDATA_STAT_AUDIT_SIGNATURE": {"SECTION": ["First", "Second"], "HAVE_FILE": ["Y", "N"], "ENTITY_STATUS": ["Processing"]},
        "QA_OPENDATA_STAT_AUDIT_NOTIFY": {"ITEM_TYPE": ["OpenDataAudit"]},
    }
    profiles = {}
    for table, fields in scopes.items():
        for column, known in {"ACTIVE": ["Y", "N"], **fields}.items():
            # Labels are fixed constants, not source values; comparisons use parameters.
            cases = "CASE " + " ".join(f"WHEN [{column}]=%s THEN N'{label}'" for label in known)
            cases += f" WHEN [{column}] IS NULL THEN N'NULL' ELSE N'OTHER' END"
            sql = f"SELECT bucket,COUNT_BIG(*) AS row_count FROM (SELECT {cases} AS bucket FROM dbo.[{table}]) p GROUP BY bucket ORDER BY bucket"
            label = table + "/" + column
            profiles[label] = reader.select(label, sql, known)
    failures = [q for q in reader.audit if q["status"] != "PASS"]
    return {"schema_version": "verification.state-profile.v1", "captured_at": datetime.now(timezone.utc).isoformat(),
            "source_kind": "LIVE_READ_ONLY" if source == "legacy" else "LOCAL_MODEL_ONLY",
            "source_revision": subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip(),
            "source_configuration": "slnOpenInfo/Web.config:IP_Conn" if source == "legacy" else "local-db/manage.py",
            "status": "CAPTURED_WITH_QUERY_GAPS" if failures else "CAPTURED", "identity": identity,
            "profiles": profiles, "query_audit": reader.audit, "query_failures": failures,
            "writes_executed": 0, "personal_rows_exported": 0,
            "limitations": ["All historical rows, not a selected current period; each field is a separate SELECT.",
                            "Comparisons use source collation; known labels are fixed, not raw stored spelling.",
                            "OTHER combines all unlisted values without disclosing them or declaring them invalid.",
                            "Observed legacy labels are not approved new domain states."]}


def save(result, output):
    folder = Path.home() / ".local/state/udb/verification-migration/read-only"
    folder.mkdir(parents=True, exist_ok=True, mode=0o700)
    os.chmod(folder, 0o700)
    raw = json.dumps(result, ensure_ascii=False, indent=2, default=str) + "\n"
    private = folder / (uuid.uuid4().hex + ".json")
    fd = os.open(private, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o600)
    with os.fdopen(fd, "w") as stream:
        stream.write(raw)
    safe = publicize(result)
    safe["private_metadata_capture"] = {"path": str(private), "sha256": hashlib.sha256(raw.encode()).hexdigest(), "contains_personal_rows": False}
    output.write_text(json.dumps(safe, ensure_ascii=False, indent=2, default=str) + "\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", choices=["legacy", "local-reference"], required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--profile-states", action="store_true", help="Only aggregate fixed state buckets; no raw values")
    args = parser.parse_args()
    try:
        with closing(source_connection(args.source)) as connection:
            result = capture_state_profiles(connection, args.source) if args.profile_states else capture(connection, args.source)
        save(result, args.output)
        print(json.dumps({"status": result["status"], "source_kind": result["source_kind"], "objects": len(result["objects"]) if "objects" in result else None,
                          "queries": len(result["query_audit"]), "query_failures": len(result["query_failures"]),
                          "model_differences": len(result["model_comparison"]) if "model_comparison" in result else None, "writes_executed": 0}))
    except Exception as error:
        failure = {"status": "FAIL", "error_type": type(error).__name__, "writes_executed": 0,
                   "captured_at": datetime.now(timezone.utc).isoformat(), "source_kind": args.source}
        try:
            args.output.write_text(json.dumps(failure, ensure_ascii=False, indent=2) + "\n")
        except OSError:
            pass
        print(json.dumps(failure))
        raise SystemExit(1)
