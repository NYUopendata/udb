"""SELECT-only formal vs local isolated table schema comparison."""

import json

from bootstrap_gate4 import TABLE, authority, digest, isolated
from replay_gate4 import DB, DOC


def metadata(connection):
    q = connection.cursor(as_dict=True)
    q.execute(f"""SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
        c.is_nullable,c.is_identity,c.collation_name
        FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
        WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id""")
    columns = q.fetchall()
    q.execute(f"""SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,
        c.name AS column_name FROM sys.indexes i
        JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
        JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
        WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND ic.key_ordinal>0
        ORDER BY i.name,ic.key_ordinal""")
    indexes = q.fetchall()
    return columns, indexes


def profile(indexes):
    keyed = {}
    for item in indexes:
        key = (item["name"], item["is_unique"], item["is_primary_key"])
        keyed.setdefault(key, []).append(item["column_name"])
    return sorted([{"unique": bool(key[1]), "primary": bool(key[2]),
                    "columns": value} for key, value in keyed.items()],
                  key=lambda item: (item["primary"], item["unique"], item["columns"]))


def main():
    formal_columns, formal_indexes, _, _, _ = authority()
    result = {"schema": "teacher14.gate4.schema.v1", "formalAccess": "SELECT only",
              "formalWrites": 0, "formalColumnsSha256": digest(formal_columns),
              "formalIndexProfile": profile(formal_indexes), "databases": []}
    assert len(formal_columns) == 11
    for database in DB.values():
        conn = isolated(database)
        columns, indexes = metadata(conn)
        conn.close()
        assert columns == formal_columns, database
        assert profile(indexes) == profile(formal_indexes), database
        assert all(item["is_nullable"] is False for item in columns)
        assert columns[0]["name"] == "rpt_seq" and columns[0]["is_identity"]
        result["databases"].append({"database": database, "columnsCompared": 11,
            "columnMetadataSha256": digest(columns), "indexProfile": profile(indexes),
            "mismatches": 0})
    (DOC / "evidence/gate4-schema-summary.json").write_text(
        json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({"databases": len(result["databases"]), "columns": 11,
                      "mismatches": 0, "formalWrites": 0}))


if __name__ == "__main__":
    main()
