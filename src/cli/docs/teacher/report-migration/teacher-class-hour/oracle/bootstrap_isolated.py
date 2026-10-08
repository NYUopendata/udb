"""Create a new local SQL acceptance database; never connects to production."""
from __future__ import annotations

import argparse
from hashlib import sha256
import json
from pathlib import Path
import pymssql

DB = "IPWEB_TEACHER_CLASS_HOUR_20261008"
SOURCE_DB = "IPWEB_TEACHER_REAL_20261007"
TABLE = "SIRD_TEACHER_STATISTICS"
REFERENCES = ("SYS_B_UNIVERSITY", "SYS_RPT_MST", "SYS_SEQ")


def connection_parts(config: Path) -> dict:
    text = json.loads(config.read_text())["ConnectionStrings"]["HEIP_Conn_Test"]
    items = dict(part.split("=", 1) for part in text.split(";") if "=" in part)
    items = {k.strip().lower(): v.strip() for k, v in items.items()}
    host, port = items.get("server", items.get("data source", "")).split(",", 1)
    return {"server": host, "port": int(port), "user": items.get("user id", items.get("uid")),
            "password": items.get("password", items.get("pwd")), "login_timeout": 5}


def sql_type(column: dict) -> str:
    kind = column["type_name"].lower()
    if kind in ("nvarchar", "nchar"):
        return f"{kind}({column['max_length'] // 2 if column['max_length'] > 0 else 'MAX'})"
    if kind in ("varchar", "char"):
        return f"{kind}({column['max_length'] if column['max_length'] > 0 else 'MAX'})"
    if kind == "decimal":
        return f"decimal({column['precision']},{column['scale']})"
    assert kind in ("int", "bigint", "smallint", "tinyint"), kind
    return kind


def row_hash(cursor, table: str, database: str) -> tuple[int, str]:
    cursor.execute(f"SELECT * FROM [{database}].dbo.[{table}]")
    names = [x[0] for x in cursor.description]
    values = [tuple(str(v) if v is not None else None for v in row) for row in cursor.fetchall()]
    values.sort(key=lambda row: json.dumps(row, ensure_ascii=False, separators=(",", ":")))
    blob = json.dumps({"columns": names, "rows": values}, ensure_ascii=False, separators=(",", ":")).encode()
    return len(values), sha256(blob).hexdigest()


def main(config: Path, schema_path: Path, database: str = DB, expected_target_rows: int = 0) -> dict:
    assert database in (DB, "IPWEB_TEACHER_CLASS_HOUR_ROLLBACK_20261008")
    assert expected_target_rows in (0, 81682, 30430)
    schema = json.loads(schema_path.read_text())
    assert schema["database"] == "HEIP_114_PRODUCTION" and schema["table"] == f"dbo.{TABLE}"
    assert len(schema["columns"]) == 45 and not schema["indexes"] and not schema["keyConstraints"]
    fields = []
    for c in schema["columns"]:
        identity = " IDENTITY(1,1)" if c["is_identity"] else ""
        required = "NULL" if c["is_nullable"] else "NOT NULL"
        fields.append(f"[{c['name']}] {sql_type(c)}{identity} {required}")
    ddl = f"CREATE TABLE dbo.[{TABLE}] (" + ", ".join(fields) + ")"
    parts = connection_parts(config)
    assert parts["server"] == "127.0.0.1" and parts["port"] == 14349, "Refusing non-isolated endpoint"
    conn = pymssql.connect(**parts, database="master", autocommit=True)
    cur = conn.cursor()
    cur.execute("SELECT COUNT(*), MAX(collation_name) FROM sys.databases WHERE name=%s", (SOURCE_DB,))
    found, collation = cur.fetchone()
    assert found == 1 and collation == "Chinese_Taiwan_Stroke_CI_AS"
    cur.execute("SELECT COUNT(*) FROM sys.databases WHERE name=%s", (database,))
    created = cur.fetchone()[0] == 0
    if created:
        cur.execute(f"CREATE DATABASE [{database}] COLLATE Chinese_Taiwan_Stroke_CI_AS")
    conn.close()
    conn = pymssql.connect(**parts, database=database, autocommit=True)
    cur = conn.cursor()
    cur.execute("SELECT name FROM sys.tables")
    existing_tables = {row[0] for row in cur.fetchall()}
    if not created:
        assert existing_tables == {*REFERENCES, TABLE}, "Refusing to reuse changed acceptance database"
    refs = []
    for table in REFERENCES:
        if created:
            cur.execute(f"SELECT * INTO dbo.[{table}] FROM [{SOURCE_DB}].dbo.[{table}]")
        src_count, src_sha = row_hash(cur, table, SOURCE_DB)
        local_count, local_sha = row_hash(cur, table, database)
        assert src_count == local_count, table
        if table != "SYS_SEQ" or expected_target_rows == 0:
            assert src_sha == local_sha, table
        refs.append({"table": table, "sourceRows": src_count, "isolatedRows": local_count,
                     "sourceRowsSha256": src_sha, "isolatedRowsSha256": local_sha})
    if created:
        cur.execute(ddl)
    cur.execute("SELECT name, max_length, precision, scale, is_nullable, is_identity FROM sys.columns WHERE object_id=OBJECT_ID(%s) ORDER BY column_id", (f"dbo.{TABLE}",))
    actual = cur.fetchall()
    assert len(actual) == 45
    for a, e in zip(actual, schema["columns"]):
        assert a == (e["name"], e["max_length"], e["precision"], e["scale"], int(e["is_nullable"]), int(e["is_identity"])), (a, e["name"])
    cur.execute("SELECT COUNT(*) FROM sys.indexes WHERE object_id=OBJECT_ID(%s) AND index_id > 0", (f"dbo.{TABLE}",))
    assert cur.fetchone()[0] == 0
    cur.execute(f"SELECT COUNT(*) FROM dbo.[{TABLE}]")
    target_rows = cur.fetchone()[0]
    assert target_rows == expected_target_rows
    conn.close()
    return {"schema": "ipweb.teacher.class-hour.isolated-bootstrap.v1", "database": database, "endpoint": "127.0.0.1:14349",
            "referenceSource": SOURCE_DB, "formalReferenceSnapshot": "formal-reference-bootstrap-2026-10-07.json",
            "formalTargetSchemaSha256": sha256(schema_path.read_bytes()).hexdigest(),
            "targetColumns": 45, "targetIdentity": "RPT_SEQ IDENTITY(1,1)", "targetIndexes": 0,
            "targetRowsAtCheck": target_rows, "references": refs,
            "overlayLimit": "Reference values copied from verified 2026-10-07 formal snapshot; SELECT INTO does not preserve its reference indexes or constraints. Target columns/identity/nullability/types match current formal metadata; target has no formal indexes or constraints.",
            "productionAccess": "none by this script", "productionWrites": 0}


if __name__ == "__main__":
    p = argparse.ArgumentParser()
    p.add_argument("config", type=Path)
    p.add_argument("schema", type=Path)
    p.add_argument("--database", default=DB)
    p.add_argument("--expected-target-rows", type=int, default=0)
    a = p.parse_args()
    print(json.dumps(main(a.config, a.schema, a.database, a.expected_target_rows), ensure_ascii=False, indent=2))
