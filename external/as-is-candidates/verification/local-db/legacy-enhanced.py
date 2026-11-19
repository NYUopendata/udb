"""Create an isolated writable legacy-schema sandbox in the guarded local container.

The source database and the two read-only reference databases are never written.
This is a structural fixture, not a production migration or data import.
"""

import argparse
from contextlib import closing
import hashlib
import json
import re
import uuid

import pymssql

import catalog
import manage


TARGET = "VerificationLegacyEnhanced"
MARKER = "udb.verification.purpose"
PURPOSE = "legacy-enhanced-sandbox"
EXTENSION_SCRIPTS = {
    1: manage.HERE / "legacy-enhanced-001.sql",
    2: manage.HERE / "legacy-enhanced-002.sql",
    3: manage.HERE / "legacy-enhanced-003.sql",
    4: manage.HERE / "legacy-enhanced-004.sql",
    5: manage.HERE / "legacy-enhanced-005.sql",
}


def connect(*, admin=False):
    port = manage.endpoint()
    secret = manage.credentials()
    connection = pymssql.connect(
        server="127.0.0.1", port=str(port),
        user="sa" if admin else manage.USER,
        password=secret["sa_password"] if admin else secret["password"],
        database=TARGET, login_timeout=3, timeout=30,
        charset="UTF-8", autocommit=True,
    )
    cursor = connection.cursor()
    cursor.execute("SELECT DB_NAME()")
    if cursor.fetchone()[0] != TARGET:
        connection.close()
        raise RuntimeError("Wrong local sandbox database")
    return connection


def marker(cursor):
    cursor.execute("SELECT CAST(value AS nvarchar(128)) FROM sys.extended_properties "
                   "WHERE class=0 AND name=%s", (MARKER,))
    row = cursor.fetchone()
    return row[0] if row else None


def inventory(cursor, model, snapshot, constraints):
    found_tables = sorted(row[0] for row in catalog.rows(cursor,
        "SELECT t.name FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id "
        "WHERE s.name='dbo'"))
    found_views = sorted(row[0] for row in catalog.rows(cursor,
        "SELECT v.name FROM sys.views v JOIN sys.schemas s ON s.schema_id=v.schema_id "
        "WHERE s.name='dbo'"))
    if found_tables != sorted(model["tables"]) or found_views != sorted(manage.VIEWS):
        raise RuntimeError("Legacy sandbox object set differs from reviewed snapshot")
    for table in sorted(model["tables"]):
        if catalog.table_metadata(cursor, table) != catalog.expected_metadata(snapshot, table):
            raise RuntimeError("Legacy sandbox column drift: " + table)
        expected_keys = [row for item in constraints if item["table"] == table
                         for row in catalog.expected_constraint(item)]
        if catalog.constraint_metadata(cursor, table) != expected_keys:
            raise RuntimeError("Legacy sandbox unique key drift: " + table)
        pk = catalog.rows(cursor, "SELECT c.name FROM sys.indexes i "
                          "JOIN sys.index_columns k ON k.object_id=i.object_id AND k.index_id=i.index_id "
                          "JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id "
                          "WHERE i.object_id=OBJECT_ID(%s) AND i.is_primary_key=1 "
                          "ORDER BY k.key_ordinal", ("dbo." + table,))
        if [row[0] for row in pk] != model["tables"][table]["pk_in_ssdl"]:
            raise RuntimeError("Legacy sandbox primary key drift: " + table)
    return {"tables": len(found_tables), "views": len(found_views),
            "unique_constraints": len(constraints)}


def apply():
    batches, model, snapshot, constraints = catalog.plan()
    with closing(manage.connect("master", admin=True)) as connection:
        cursor = connection.cursor()
        cursor.execute("SELECT DB_ID(%s)", (TARGET,))
        if cursor.fetchone()[0] is None:
            cursor.execute("CREATE DATABASE [VerificationLegacyEnhanced] "
                           "COLLATE Chinese_Taiwan_Stroke_CI_AS")
    with closing(connect(admin=True)) as connection:
        cursor = connection.cursor()
        current_marker = marker(cursor)
        if current_marker is not None:
            if current_marker != PURPOSE:
                raise RuntimeError("Legacy sandbox marker mismatch")
            return {"status": "ALREADY_APPLIED", **inventory(cursor, model, snapshot, constraints)}
        if catalog.rows(cursor, "SELECT COUNT(*) FROM sys.objects WHERE is_ms_shipped=0")[0][0]:
            raise RuntimeError("Unmarked database is not empty; refusing adoption")
        connection.autocommit(False)
        try:
            for _, sql in batches:
                cursor.execute(sql)
            for item in constraints:
                cursor.execute(item["sql"])
            cursor.execute("IF USER_ID(%s) IS NULL CREATE USER [verification_migration] "
                           "FOR LOGIN [verification_migration]", (manage.USER,))
            cursor.execute("ALTER ROLE [db_owner] ADD MEMBER [verification_migration]")
            cursor.execute("EXEC sys.sp_addextendedproperty @name=%s, @value=%s",
                           (MARKER, PURPOSE))
            result = inventory(cursor, model, snapshot, constraints)
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    return {"status": "APPLIED", **result}


def verify():
    _, model, snapshot, constraints = catalog.plan()
    with closing(connect()) as connection:
        cursor = connection.cursor()
        if marker(cursor) != PURPOSE:
            raise RuntimeError("Legacy sandbox marker missing or mismatched")
        result = inventory(cursor, model, snapshot, constraints)
        cursor.execute("SELECT IS_ROLEMEMBER('db_owner',%s)", (manage.USER,))
        if cursor.fetchone()[0] != 1:
            raise RuntimeError("Writable sandbox role missing")
        for table in model["tables"]:
            if catalog.rows(cursor, "SELECT COUNT_BIG(*) FROM dbo." + catalog.quoted(table))[0][0]:
                raise RuntimeError("Structural fixture contains data: " + table)
        if catalog.rows(cursor, "SELECT OBJECT_ID('dbo._WI06_WRITE_PROBE')")[0][0] is not None:
            raise RuntimeError("Previous writable probe remains")
        connection.autocommit(False)
        try:
            cursor.execute("CREATE TABLE dbo._WI06_WRITE_PROBE (Marker int NOT NULL)")
            cursor.execute("INSERT dbo._WI06_WRITE_PROBE (Marker) VALUES (1)")
            if catalog.rows(cursor, "SELECT Marker FROM dbo._WI06_WRITE_PROBE")[0][0] != 1:
                raise RuntimeError("Writable probe did not persist within transaction")
        finally:
            connection.rollback()
        if catalog.rows(cursor, "SELECT OBJECT_ID('dbo._WI06_WRITE_PROBE')")[0][0] is not None:
            raise RuntimeError("Writable probe did not roll back")
    return {"status": "PASS", **result, "all_tables_empty": True,
            "write_and_rollback_probe": "PASS",
            "source_data_imported": False, "live_database": "NOT_ACCESSED",
            "formal_api_acceptance": "NOT_RUN"}


def extension_fingerprint(cursor, *, strict=False):
    """Hash named structure, excluding SQL Server object IDs and timestamps."""
    queries = [
        "SELECT s.name,o.name,o.type_desc FROM sys.objects o "
        "JOIN sys.schemas s ON s.schema_id=o.schema_id "
        "WHERE s.name='verification_ext' ORDER BY o.type_desc,o.name",
        "SELECT t.name,c.column_id,c.name,ty.name,c.max_length,c.is_nullable,c.is_identity "
        "FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id "
        "JOIN sys.columns c ON c.object_id=t.object_id "
        "JOIN sys.types ty ON ty.user_type_id=c.user_type_id "
        "WHERE s.name='verification_ext' ORDER BY t.name,c.column_id",
        "SELECT s.name,t.name,i.name,i.is_unique,i.is_primary_key,k.key_ordinal,c.name "
        "FROM sys.indexes i JOIN sys.tables t ON t.object_id=i.object_id "
        "JOIN sys.schemas s ON s.schema_id=t.schema_id "
        "JOIN sys.index_columns k ON k.object_id=i.object_id AND k.index_id=i.index_id "
        "JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id "
        "WHERE s.name='verification_ext' OR i.name IN "
        "('UX_VE_LegacyPeriodScope','UX_VE_LegacyFormScope',"
        "'UX_VE_LegacySchoolScope','UX_VE_LegacyResultScope') "
        "ORDER BY s.name,t.name,i.name,k.key_ordinal",
        "SELECT fk.name,OBJECT_SCHEMA_NAME(fk.parent_object_id),OBJECT_NAME(fk.parent_object_id),"
        "OBJECT_SCHEMA_NAME(fk.referenced_object_id),OBJECT_NAME(fk.referenced_object_id),"
        "fkc.constraint_column_id,COL_NAME(fkc.parent_object_id,fkc.parent_column_id),"
        "COL_NAME(fkc.referenced_object_id,fkc.referenced_column_id) "
        "FROM sys.foreign_keys fk JOIN sys.foreign_key_columns fkc "
        "ON fkc.constraint_object_id=fk.object_id "
        "WHERE OBJECT_SCHEMA_NAME(fk.parent_object_id)='verification_ext' "
        "ORDER BY fk.name,fkc.constraint_column_id",
        "SELECT OBJECT_NAME(parent_object_id),name,definition FROM sys.check_constraints "
        "WHERE OBJECT_SCHEMA_NAME(parent_object_id)='verification_ext' ORDER BY name",
        "SELECT o.name,m.definition FROM sys.sql_modules m JOIN sys.objects o ON o.object_id=m.object_id "
        "WHERE OBJECT_SCHEMA_NAME(o.object_id)='verification_ext' ORDER BY o.name",
    ]
    if strict:
        queries.extend([
            "SELECT t.name,c.name,c.collation_name,c.precision,c.scale,c.is_computed "
            "FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id "
            "JOIN sys.columns c ON c.object_id=t.object_id "
            "WHERE s.name='verification_ext' ORDER BY t.name,c.column_id",
            "SELECT t.name,i.name,i.is_disabled,i.has_filter,i.filter_definition,i.is_unique_constraint "
            "FROM sys.indexes i JOIN sys.tables t ON t.object_id=i.object_id "
            "JOIN sys.schemas s ON s.schema_id=t.schema_id "
            "WHERE s.name='verification_ext' OR i.name IN "
            "('UX_VE_LegacyPeriodScope','UX_VE_LegacyFormScope',"
            "'UX_VE_LegacySchoolScope','UX_VE_LegacyResultScope') "
            "ORDER BY s.name,t.name,i.name",
            "SELECT name,is_disabled,is_not_trusted FROM sys.foreign_keys "
            "WHERE OBJECT_SCHEMA_NAME(parent_object_id)='verification_ext' ORDER BY name",
            "SELECT name,is_disabled,is_not_trusted FROM sys.check_constraints "
            "WHERE OBJECT_SCHEMA_NAME(parent_object_id)='verification_ext' ORDER BY name",
            "SELECT name,is_disabled FROM sys.triggers "
            "WHERE OBJECT_SCHEMA_NAME(object_id)='verification_ext' ORDER BY name",
            "SELECT OBJECT_NAME(parent_object_id),name,definition FROM sys.default_constraints "
            "WHERE OBJECT_SCHEMA_NAME(parent_object_id)='verification_ext' ORDER BY name",
        ])
    facts = [catalog.rows(cursor, query) for query in queries]
    return hashlib.sha256(json.dumps(facts, ensure_ascii=False, default=str,
                                   separators=(",", ":")).encode()).hexdigest()


def extension_ledger(cursor):
    cursor.execute("SELECT OBJECT_ID('verification_ext.SchemaMigration')")
    if cursor.fetchone()[0] is None:
        return None
    cursor.execute("SELECT Version,ScriptHash,SchemaHash FROM verification_ext.SchemaMigration ORDER BY Version")
    return cursor.fetchall()


def verify_extension():
    _, model, snapshot, constraints = catalog.plan()
    script_hashes = {version: hashlib.sha256(path.read_bytes()).hexdigest()
                     for version, path in EXTENSION_SCRIPTS.items()}
    with closing(connect()) as connection:
        cursor = connection.cursor()
        if marker(cursor) != PURPOSE:
            raise RuntimeError("Legacy sandbox marker missing or mismatched")
        base = inventory(cursor, model, snapshot, constraints)
        ledger = extension_ledger(cursor)
        if ledger is None or [row[0] for row in ledger] != [1, 2, 3, 4, 5]:
            raise RuntimeError("Extension ledger is missing or unknown")
        if any(row[1] != script_hashes[row[0]] for row in ledger) \
                or ledger[-1][2] != extension_fingerprint(cursor, strict=True):
            raise RuntimeError("Extension script or schema drift")
    return {"status": "PASS", **base, "extension_version": 5,
            "script_hashes": script_hashes, "extension_schema_hash": ledger[-1][2],
            "live_database": "NOT_ACCESSED", "formal_api_acceptance": "NOT_RUN"}


def extend():
    _, model, snapshot, constraints = catalog.plan()
    script_hashes = {version: hashlib.sha256(path.read_bytes()).hexdigest()
                     for version, path in EXTENSION_SCRIPTS.items()}
    with closing(connect(admin=True)) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            cursor.execute("SET XACT_ABORT ON")
            cursor.execute("DECLARE @result int; EXEC @result=sys.sp_getapplock "
                           "@Resource='verification-ext-migration',@LockMode='Exclusive',"
                           "@LockOwner='Transaction',@LockTimeout=10000; SELECT @result")
            if cursor.fetchone()[0] < 0:
                raise RuntimeError("Extension migration lock unavailable")
            if marker(cursor) != PURPOSE:
                raise RuntimeError("Legacy sandbox marker missing or mismatched")
            inventory(cursor, model, snapshot, constraints)
            ledger = extension_ledger(cursor)
            if ledger is not None:
                versions = [row[0] for row in ledger]
                if versions not in ([1], [1, 2], [1, 2, 3], [1, 2, 3, 4], [1, 2, 3, 4, 5]) \
                        or any(row[1] != script_hashes[row[0]] for row in ledger) \
                        or ledger[-1][2] != extension_fingerprint(cursor, strict=versions[-1] >= 2):
                    raise RuntimeError("Existing extension ledger or structure differs")
                if versions[-1] == 5:
                    connection.commit()
                    return {"status": "ALREADY_APPLIED", "extension_version": 5}
            else:
                cursor.execute("SELECT SCHEMA_ID('verification_ext')")
                if cursor.fetchone()[0] is not None:
                    raise RuntimeError("Unversioned extension schema exists; refusing adoption")
            for version in (1, 2, 3, 4, 5):
                if ledger is not None and version <= ledger[-1][0]:
                    continue
                batches = [part.strip() for part in re.split(
                    r"(?im)^GO\s*$", EXTENSION_SCRIPTS[version].read_text()) if part.strip()]
                for sql in batches:
                    cursor.execute(sql)
                schema_hash = extension_fingerprint(cursor, strict=version >= 2)
                cursor.execute("INSERT verification_ext.SchemaMigration(Version,ScriptHash,SchemaHash) "
                               "VALUES(%s,%s,%s)", (version, script_hashes[version], schema_hash))
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    return {"status": "APPLIED", "extension_version": 5,
            "script_hashes": script_hashes, "extension_schema_hash": schema_hash}


def binding_scenarios():
    """Exercise the binding's key business boundaries with rollback-only fixtures."""
    verify_extension()
    prefix = "W6" + uuid.uuid4().hex[:8].upper()
    period_key = prefix + "A"
    foreign_key = prefix + "B"

    def seed(cursor, *, form_period=period_key, form_stage="First", form_status="Processing"):
        cursor.execute("""
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,
                TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            OUTPUT INSERTED.RPT_SEQ VALUES(%s,1,115,1,'Y','2026-11-19 00:00:00','WI06',1)
            """, (period_key,))
        period_seq = cursor.fetchone()[0]
        cursor.execute("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,
                QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,
                ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            OUTPUT INSERTED.RPT_SEQ VALUES(%s,1,%s,%s,'REPORT1',%s,
                'Y','2026-11-19 00:00:00','WI06',1)
            """, (prefix, form_period, form_stage, form_status))
        form_seq = cursor.fetchone()[0]
        cursor.execute("INSERT verification_ext.PeriodBinding(PeriodId,LegacyPeriodSeq,LegacyPeriodKey) "
                       "VALUES('wi06-period',%s,%s)", (period_seq, period_key))
        return form_seq

    def bind(cursor, form_seq, *, stage="first", form_period=period_key, config="c1", report="r1"):
        cursor.execute("""
            INSERT verification_ext.ReportBinding(PeriodId,ConfigId,ReportId,Stage,
                LegacyFormSeq,LegacyPeriodKey,LegacySection,LegacyFormKey)
            VALUES('wi06-period',%s,%s,%s,%s,%s,'First',%s)
            """, (config, report, stage, form_seq, form_period, prefix))

    with closing(connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            form_seq = seed(cursor)
            bind(cursor, form_seq)
            cursor.execute("""
                SELECT p.PERIOD_KEY,f.FORM_KEY,r.ReportId
                FROM verification_ext.ReportBinding r
                JOIN verification_ext.PeriodBinding b ON b.PeriodId=r.PeriodId
                JOIN dbo.SYS_B_PERIOD p ON p.RPT_SEQ=b.LegacyPeriodSeq
                JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.RPT_SEQ=r.LegacyFormSeq
                WHERE r.PeriodId='wi06-period' AND r.ConfigId='c1'
                """)
            if cursor.fetchone() != (period_key, "REPORT1", "r1"):
                raise RuntimeError("Bound form is not readable through the old rows")
            cursor.execute("""
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,
                    QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,
                    ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                OUTPUT INSERTED.RPT_SEQ VALUES(%s,1,%s,'First','REPORT1','Close',
                    'Y','2026-11-19 00:00:00','WI06',1)
                """, (prefix + "X", period_key))
            duplicate_form_seq = cursor.fetchone()[0]
            try:
                bind(cursor, duplicate_form_seq, config="c2", report="r1")
            except pymssql.Error as error:
                if error.args[0] != 2627:
                    raise RuntimeError("Unexpected duplicate logical report error") from None
            else:
                raise RuntimeError("Duplicate logical report was accepted")
        finally:
            connection.rollback()

    def rejected(*, form_period=period_key, stage="first", expected_code=51061):
        with closing(connect()) as connection:
            connection.autocommit(False)
            cursor = connection.cursor()
            try:
                form_seq = seed(cursor, form_period=form_period)
                try:
                    bind(cursor, form_seq, stage=stage, form_period=form_period)
                except pymssql.Error as error:
                    if error.args[0] != expected_code:
                        raise RuntimeError("Unexpected binding rejection code") from None
                else:
                    raise RuntimeError("Invalid binding was accepted")
            finally:
                connection.rollback()

    rejected(form_period=foreign_key)
    rejected(stage="second")

    def immutable(table, expected_code):
        if table not in ("PeriodBinding", "ReportBinding"):
            raise RuntimeError("Unexpected binding table")
        with closing(connect()) as connection:
            connection.autocommit(False)
            cursor = connection.cursor()
            try:
                form_seq = seed(cursor)
                bind(cursor, form_seq)
                try:
                    cursor.execute("UPDATE verification_ext.[" + table + "]" +
                                   " SET CreatedAtUtc=DATEADD(second,1,CreatedAtUtc) "
                                   "WHERE PeriodId='wi06-period'")
                except pymssql.Error as error:
                    if error.args[0] != expected_code:
                        raise RuntimeError("Unexpected immutable binding error") from None
                else:
                    raise RuntimeError("Binding update was accepted")
            finally:
                connection.rollback()

    immutable("PeriodBinding", 51062)
    immutable("ReportBinding", 51063)
    with closing(connect()) as connection:
        cursor = connection.cursor()
        cursor.execute("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%s", (period_key,))
        if cursor.fetchone()[0] != 0:
            raise RuntimeError("Rolled back legacy period remains")
        cursor.execute("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM "
                       "WHERE QA_OPENDATA_STAT_KEY IN (%s,%s)", (prefix, prefix + "X"))
        if cursor.fetchone()[0] != 0:
            raise RuntimeError("Rolled back legacy form remains")
        cursor.execute("SELECT COUNT(*) FROM verification_ext.PeriodBinding WHERE PeriodId='wi06-period'")
        if cursor.fetchone()[0] != 0:
            raise RuntimeError("Rolled back period binding remains")
    return {"status": "PASS", "valid_binding_old_row_read": "PASS",
            "duplicate_logical_report_rejected": "PASS",
            "cross_period_rejected": "PASS", "cross_stage_rejected": "PASS",
            "binding_update_rejected": "PASS",
            "fixture_rollback": "PASS", "live_database": "NOT_ACCESSED",
            "api_repository_acceptance": "NOT_RUN"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["apply", "verify", "extend", "verify-extension", "verify-bindings"])
    args = parser.parse_args()
    try:
        actions = {"apply": apply, "verify": verify,
                   "extend": extend, "verify-extension": verify_extension,
                   "verify-bindings": binding_scenarios}
        print(json.dumps(actions[args.action]()))
    except Exception as error:
        # Database driver messages may include connection details; do not print them.
        print(json.dumps({"status": "FAIL", "error_type": type(error).__name__,
                          "live_database": "NOT_ACCESSED"}))
        raise SystemExit(1)
