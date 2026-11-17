"""Reproduce captured unique constraints in a dedicated LOCAL catalog reference.

No live connection is imported. The original model DB and migration DB are unchanged.
"""
import argparse
from contextlib import closing
from datetime import datetime, timezone
import hashlib
import json
import re

import pymssql
import manage

HERE = manage.HERE
SNAPSHOT = manage.BASE / "read-only/snapshot.json"
SNAPSHOT_HASH = "abe7997cb5e9a3b9105fea15d2d1a0842da92cbc81ac9d29f76f78c5f2603da0"
CHECKS = HERE / "catalog-checks.json"


def quoted(name):
    if not re.fullmatch(r"[A-Z][A-Z0-9_]*", name):
        raise RuntimeError("Unexpected catalog identifier")
    return "[" + name + "]"


def plan():
    if hashlib.sha256(SNAPSHOT.read_bytes()).hexdigest() != SNAPSHOT_HASH:
        raise RuntimeError("Live snapshot changed; review before changing local constraints")
    snapshot = json.loads(SNAPSHOT.read_text())
    batches, model = manage.build_schema()
    model_hash = hashlib.sha256((json.dumps(model, ensure_ascii=False, indent=2) + "\n").encode()).hexdigest()
    if model_hash != snapshot["model_manifest_sha256"]:
        raise RuntimeError("Model sources changed since live comparison; review before applying")
    if snapshot["model_comparison"]:
        raise RuntimeError("Model columns/PK differ from captured catalog")
    constraints = []
    for table in sorted(model["tables"]):
        facts = snapshot["objects"][table]
        for index in facts["indexes"]["rows"]:
            if not index["is_unique_constraint"]:
                continue
            if (index["type_desc"] != "NONCLUSTERED" or index["is_disabled"]
                    or index["has_filter"] or not index["is_unique"]):
                raise RuntimeError("Unsupported captured constraint variant")
            columns = sorted((c for c in facts["index_columns"]["rows"]
                              if c["index_id"] == index["index_id"]), key=lambda c: c["key_ordinal"])
            if any(c["is_included_column"] or c["key_ordinal"] < 1 for c in columns):
                raise RuntimeError("Unsupported included/implicit column")
            keys = [{"name": c["name"], "descending": bool(c["is_descending_key"])} for c in columns]
            sql = "ALTER TABLE dbo." + quoted(table) + " ADD CONSTRAINT " + quoted(index["name"])
            sql += " UNIQUE NONCLUSTERED (" + ", ".join(quoted(c["name"]) + (" DESC" if c["descending"] else " ASC") for c in keys) + ");"
            constraints.append({"table": table, "name": index["name"], "columns": keys, "sql": sql})
    if len(constraints) != 28:
        raise RuntimeError("Captured constraint count differs from reviewed scope")
    return batches, model, snapshot, constraints


def rows(cursor, sql, args=()):
    cursor.execute(sql, args)
    return cursor.fetchall()


def identity(cursor):
    if rows(cursor, "SELECT DB_NAME()")[0][0] != manage.CATALOG:
        raise RuntimeError("Wrong local reference database")


def table_metadata(cursor, table):
    return rows(cursor, "SELECT c.name,t.name,c.max_length,c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id", ("dbo." + table,))


def expected_metadata(snapshot, table):
    return [(c["name"], c["type_name"], c["max_length"], bool(c["is_nullable"]), bool(c["is_identity"]), c["collation_name"])
            for c in snapshot["objects"][table]["columns"]["rows"]]


def constraint_metadata(cursor, table):
    return rows(cursor, "SELECT i.name,c.name,k.key_ordinal,k.is_descending_key,i.type_desc,i.is_disabled FROM sys.indexes i JOIN sys.index_columns k ON k.object_id=i.object_id AND k.index_id=i.index_id JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id WHERE i.object_id=OBJECT_ID(%s) AND i.is_unique_constraint=1 ORDER BY i.name,k.key_ordinal", ("dbo." + table,))


def expected_constraint(item):
    return [(item["name"], c["name"], n, c["descending"], "NONCLUSTERED", False)
            for n, c in enumerate(item["columns"], 1)]


def apply():
    batches, model, snapshot, constraints = plan()
    with closing(manage.connect("master", admin=True)) as connection:
        cursor = connection.cursor()
        if rows(cursor, "SELECT DB_ID(%s)", (manage.CATALOG,))[0][0] is None:
            cursor.execute("CREATE DATABASE [VerificationLegacyCatalog] COLLATE Chinese_Taiwan_Stroke_CI_AS")
    with closing(manage.connect(manage.CATALOG, admin=True)) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        identity(cursor)
        created = []
        try:
            for name, sql in batches:
                if rows(cursor, "SELECT OBJECT_ID(%s)", ("dbo." + name,))[0][0] is None:
                    cursor.execute(sql)
            # Fail before adding constraints if an existing table has drifted.
            for table in model["tables"]:
                if table_metadata(cursor, table) != expected_metadata(snapshot, table):
                    raise RuntimeError("Local catalog column mismatch: " + table)
            for item in constraints:
                actual = constraint_metadata(cursor, item["table"])
                if not actual:
                    # Empty reference only: never attempt data repairs to make a key fit.
                    if rows(cursor, "SELECT COUNT_BIG(*) FROM dbo." + quoted(item["table"]))[0][0]:
                        raise RuntimeError("Refusing new constraint on populated reference table")
                    cursor.execute(item["sql"])
                    created.append(item["name"])
                elif actual != expected_constraint(item):
                    raise RuntimeError("Existing constraint mismatch: " + item["table"])
            cursor.execute("IF USER_ID(%s) IS NULL CREATE USER [verification_migration] FOR LOGIN [verification_migration]", (manage.USER,))
            if rows(cursor, "SELECT IS_ROLEMEMBER('db_datareader',%s)", (manage.USER,))[0][0] != 1:
                cursor.execute("ALTER ROLE [db_datareader] ADD MEMBER [verification_migration]")
            cursor.execute("GRANT VIEW DEFINITION TO [verification_migration]")
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    manifest = {"schema_version": "verification.local-catalog.v1", "database": manage.CATALOG,
                "source_snapshot": str(SNAPSHOT.relative_to(manage.ROOT)), "source_snapshot_sha256": SNAPSHOT_HASH,
                "model_manifest_sha256": hashlib.sha256((HERE / "schema-manifest.json").read_bytes()).hexdigest(),
                "tables": sorted(model["tables"]), "views": sorted(manage.VIEWS), "unique_constraints": constraints,
                "source_data_imported": False,
                "limitations": ["Model columns/PK plus captured unique keys; not a full live database restore.",
                                "Two views retain historical repository definitions; eight extra modules not installed.",
                                "No jobs, external dependencies or physical source files copied.",
                                "No API/business acceptance implied."]}
    (HERE / "catalog-manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n")
    (HERE / "catalog-constraints.sql").write_text("-- LOCAL REFERENCE ONLY: use catalog.py apply; never execute against current DB.\n" + "\n".join(c["sql"] for c in constraints) + "\n")
    return {"status": "APPLIED", "database": manage.CATALOG, "new_constraints": len(created), "total_constraints": len(constraints)}


def verify():
    _, model, snapshot, constraints = plan()
    checks = []

    def check(name, actual, expected):
        checks.append({"name": name, "actual": actual, "expected": expected, "pass": actual == expected})
        if actual != expected:
            raise AssertionError(name)

    with closing(manage.connect(manage.CATALOG)) as connection:
        cursor = connection.cursor()
        identity(cursor)
        check("table names", sorted(r[0] for r in rows(cursor, "SELECT name FROM sys.tables")), sorted(model["tables"]))
        for table in sorted(model["tables"]):
            check(table + " columns and collation", table_metadata(cursor, table), expected_metadata(snapshot, table))
            wanted = [row for item in constraints if item["table"] == table for row in expected_constraint(item)]
            check(table + " unique keys", constraint_metadata(cursor, table), wanted)
            pk = rows(cursor, "SELECT c.name FROM sys.indexes i JOIN sys.index_columns k ON k.object_id=i.object_id AND k.index_id=i.index_id JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id WHERE i.object_id=OBJECT_ID(%s) AND i.is_primary_key=1 ORDER BY k.key_ordinal", ("dbo." + table,))
            check(table + " model PK", [r[0] for r in pk], model["tables"][table]["pk_in_ssdl"])
        check("view names", sorted(r[0] for r in rows(cursor, "SELECT name FROM sys.views")), sorted(manage.VIEWS))
        denied = False
        try:
            cursor.execute("UPDATE dbo.SYS_SEQ SET NOW_VALUE=NOW_VALUE WHERE 1=0")
        except pymssql.Error as error:
            denied = error.args[0] == 229
        check("developer has no catalog write access", denied, True)
    # Explicit fixture expectations: current physical UKs differ from business keys.
    with closing(manage.connect(manage.CATALOG, admin=True)) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        identity(cursor)
        try:
            for table in sorted(model["tables"]):
                check(table + " empty before fixture", rows(cursor, "SELECT COUNT_BIG(*) FROM dbo." + quoted(table))[0][0], 0)

            def insert(table, values):
                columns = {c["name"]: c for c in snapshot["objects"][table]["columns"]["rows"] if not c["is_identity"]}
                data = {name: (1 if c["type_name"] in {"int", "bigint"} else "X") for name, c in columns.items() if not c["is_nullable"]}
                data.update(values)
                cursor.execute("INSERT dbo." + quoted(table) + " (" + ",".join(quoted(c) for c in data) + ") VALUES (" + ",".join("%s" for _ in data) + ")", tuple(data.values()))

            def rejects_duplicate(label, table, values):
                code = None
                try:
                    insert(table, values)
                except pymssql.Error as error:
                    code = error.args[0]
                check(label, code, 2627)

            form = "QA_OPENDATA_STAT_AUDIT_FORM"
            insert(form, {"QA_OPENDATA_STAT_KEY": "FORM1", "CHECK_STATUS": "Processing"})
            rejects_duplicate("same period/stage/form/status rejected", form, {"QA_OPENDATA_STAT_KEY": "FORM2", "CHECK_STATUS": "Processing"})
            insert(form, {"QA_OPENDATA_STAT_KEY": "FORM3", "CHECK_STATUS": "Close"})
            check("same period/stage/form with different status allowed", rows(cursor, "SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM")[0][0], 2)
            result = "QA_OPENDATA_STAT_AUDIT_RESULT"
            insert(result, {"AUDIT_RESULT_KEY": "RESULT1", "UNIVERSITY_KEY": "SCHOOL1", "QA_OPENDATA_STAT_KEY": "FORM1"})
            insert(result, {"AUDIT_RESULT_KEY": "RESULT2", "UNIVERSITY_KEY": "SCHOOL1", "QA_OPENDATA_STAT_KEY": "FORM1"})
            check("different result keys allow same school/form", rows(cursor, "SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT")[0][0], 2)
            rejects_duplicate("same result physical UK rejected", result, {"AUDIT_RESULT_KEY": "RESULT1", "UNIVERSITY_KEY": "SCHOOL2", "QA_OPENDATA_STAT_KEY": "FORM1"})
            signature = "QA_OPENDATA_STAT_AUDIT_SIGNATURE"
            insert(signature, {"AUDIT_SIGNATURE_KEY": "SIGN1", "SECTION": None})
            rejects_duplicate("duplicate signature including NULL stage rejected", signature, {"AUDIT_SIGNATURE_KEY": "SIGN2", "SECTION": None})
            insert(signature, {"AUDIT_SIGNATURE_KEY": "SIGN3", "SECTION": "First"})
            check("NULL and First signature coexist", rows(cursor, "SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE")[0][0], 2)
        finally:
            connection.rollback()
        for table in sorted(model["tables"]):
            check(table + " empty after rollback", rows(cursor, "SELECT COUNT_BIG(*) FROM dbo." + quoted(table))[0][0], 0)
    second = apply()
    check("repeated apply creates no constraints", second["new_constraints"], 0)
    with closing(manage.connect(manage.REFERENCE)) as connection:
        check("original model remains without added UK", rows(connection.cursor(), "SELECT COUNT(*) FROM sys.indexes WHERE is_unique_constraint=1")[0][0], 0)
    result = {"status": "PASS", "captured_at": datetime.now(timezone.utc).isoformat(),
              "database": manage.CATALOG, "source_snapshot_sha256": SNAPSHOT_HASH, "checks": checks,
              "source_data_imported": False, "fixture_source": "synthetic; all fixture rows rolled back",
              "live_database": "NOT_ACCESSED", "formal_API_acceptance": "NOT_RUN", "WI-01_acceptance": "PARTIAL",
              "limitations": ["Rollback removes fixture rows; SQL Server identity counters may advance.",
                              "These checks validate selected physical key behavior, not new business invariants."]}
    CHECKS.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    return {"status": "PASS", "checks": len(checks), "unique_constraints": len(constraints), "database": manage.CATALOG}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["apply", "verify"])
    args = parser.parse_args()
    try:
        print(json.dumps(apply() if args.action == "apply" else verify()))
    except Exception as error:
        failure = {"status": "FAIL", "error_type": type(error).__name__,
                   "captured_at": datetime.now(timezone.utc).isoformat(),
                   "live_database": "NOT_ACCESSED", "formal_API_acceptance": "NOT_RUN"}
        if isinstance(error, (AssertionError, RuntimeError)):
            failure["check_or_guard"] = str(error)
        if args.action == "verify":
            CHECKS.write_text(json.dumps(failure, indent=2) + "\n")
        print(json.dumps(failure))
        raise SystemExit(1)
