"""Create an isolated writable legacy-schema sandbox in the guarded local container.

The source database and the two read-only reference databases are never written.
This is a structural fixture, not a production migration or data import.
"""

import argparse
from contextlib import closing
import json

import pymssql

import catalog
import manage


TARGET = "VerificationLegacyEnhanced"
MARKER = "udb.verification.purpose"
PURPOSE = "legacy-enhanced-sandbox"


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


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["apply", "verify"])
    args = parser.parse_args()
    try:
        print(json.dumps(apply() if args.action == "apply" else verify()))
    except Exception as error:
        # Database driver messages may include connection details; do not print them.
        print(json.dumps({"status": "FAIL", "error_type": type(error).__name__,
                          "live_database": "NOT_ACCESSED"}))
        raise SystemExit(1)
