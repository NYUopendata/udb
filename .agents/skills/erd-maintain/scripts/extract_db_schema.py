"""extract_db_schema.py

連線 SQL Server，萃取表 schema、PK/UK 約束，並透過欄位命名慣例推斷隱式關聯。
產出 JSON 供 generate_erd.py 使用。
"""

import argparse
import json
import os
from collections import defaultdict
from datetime import datetime

import pyodbc

# ---------------------------------------------------------------------------
# 共用審計欄位（排除於關聯推斷，避免所有表都指向 SYS_B_USER）
# ---------------------------------------------------------------------------

_AUDIT_COLUMNS = {
    "TRX_USER_KEY",
    "TRX_USER_SERIAL_KEY",
    "TRX_DATE",
    "ACTIVE",
    "RPT_SEQ",
}

# ---------------------------------------------------------------------------
# SQL 查詢
# ---------------------------------------------------------------------------

_SQL_TABLES = """
SELECT TABLE_SCHEMA, TABLE_NAME, TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
ORDER BY TABLE_TYPE, TABLE_NAME
"""

_SQL_COLUMNS = """
SELECT
    c.TABLE_SCHEMA,
    c.TABLE_NAME,
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    c.IS_NULLABLE,
    c.COLUMN_DEFAULT,
    c.ORDINAL_POSITION,
    sc.is_identity AS IS_IDENTITY,
    CONVERT(nvarchar(40), ic.seed_value) AS IDENTITY_SEED,
    CONVERT(nvarchar(40), ic.increment_value) AS IDENTITY_INCREMENT,
    ic.is_not_for_replication AS IDENTITY_NOT_FOR_REPLICATION
FROM INFORMATION_SCHEMA.COLUMNS c
LEFT JOIN sys.columns sc
    ON sc.object_id = OBJECT_ID(QUOTENAME(c.TABLE_SCHEMA) + '.' + QUOTENAME(c.TABLE_NAME))
    AND sc.name = c.COLUMN_NAME
LEFT JOIN sys.identity_columns ic
    ON ic.object_id = sc.object_id AND ic.column_id = sc.column_id
ORDER BY c.TABLE_SCHEMA, c.TABLE_NAME, c.ORDINAL_POSITION
"""

_SQL_PK = """
SELECT
    s.name       AS TABLE_SCHEMA,
    t.name       AS TABLE_NAME,
    c.name       AS COLUMN_NAME,
    ic.key_ordinal AS KEY_ORDINAL
FROM sys.indexes i
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
JOIN sys.tables t ON i.object_id = t.object_id
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE i.is_primary_key = 1
ORDER BY t.name, ic.key_ordinal
"""

_SQL_UNIQUE = """
SELECT
    s.name       AS TABLE_SCHEMA,
    t.name       AS TABLE_NAME,
    i.name       AS INDEX_NAME,
    c.name       AS COLUMN_NAME,
    ic.key_ordinal AS KEY_ORDINAL
FROM sys.indexes i
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
JOIN sys.tables t ON i.object_id = t.object_id
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE i.is_unique = 1 AND i.is_primary_key = 0
ORDER BY t.name, i.name, ic.key_ordinal
"""

_SQL_FK = """
SELECT
    ps.name       AS PARENT_SCHEMA,
    pt.name       AS PARENT_TABLE,
    pc.name       AS PARENT_COLUMN,
    rs.name       AS REFERENCED_SCHEMA,
    rt.name       AS REFERENCED_TABLE,
    rc.name       AS REFERENCED_COLUMN,
    fk.name       AS FK_NAME
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
JOIN sys.tables pt ON fkc.parent_object_id = pt.object_id
JOIN sys.schemas ps ON pt.schema_id = ps.schema_id
JOIN sys.columns pc ON fkc.parent_object_id = pc.object_id
    AND fkc.parent_column_id = pc.column_id
JOIN sys.tables rt ON fkc.referenced_object_id = rt.object_id
JOIN sys.schemas rs ON rt.schema_id = rs.schema_id
JOIN sys.columns rc ON fkc.referenced_object_id = rc.object_id
    AND fkc.referenced_column_id = rc.column_id
ORDER BY pt.name, fk.name
"""

_SQL_VIEW_DEFINITIONS = """
SELECT
    s.name AS TABLE_SCHEMA,
    v.name AS VIEW_NAME,
    m.definition AS VIEW_DEFINITION
FROM sys.views v
JOIN sys.schemas s ON v.schema_id = s.schema_id
LEFT JOIN sys.sql_modules m ON v.object_id = m.object_id
ORDER BY v.name
"""

# ---------------------------------------------------------------------------
# 連線
# ---------------------------------------------------------------------------


def load_config(config_path: str) -> dict:
    """讀取 JSON 格式設定檔。"""
    with open(config_path, "r", encoding="utf-8") as f:
        return json.load(f)


def build_connection_string(
    host: str, port: int, user: str, password: str, db: str,
) -> str:
    return (
        f"DRIVER={{ODBC Driver 17 for SQL Server}};"
        f"SERVER={host},{port};"
        f"DATABASE={db};"
        f"UID={user};"
        f"PWD={password}"
    )


def connect(conn_str: str) -> pyodbc.Connection:
    print(f"[INFO] 連線至資料庫...")
    conn = pyodbc.connect(conn_str, timeout=30)
    print(f"[INFO] 連線成功")
    return conn


# ---------------------------------------------------------------------------
# 資料萃取
# ---------------------------------------------------------------------------


def fetch_tables(conn: pyodbc.Connection) -> list[dict]:
    cursor = conn.cursor()
    cursor.execute(_SQL_TABLES)
    rows = cursor.fetchall()
    return [
        {
            "schema": r.TABLE_SCHEMA,
            "name": r.TABLE_NAME.upper(),  # 規範化為大寫
            "type": r.TABLE_TYPE,
        }
        for r in rows
    ]


def fetch_columns(conn: pyodbc.Connection) -> dict[str, list[dict]]:
    cursor = conn.cursor()
    cursor.execute(_SQL_COLUMNS)
    columns: dict[str, list[dict]] = defaultdict(list)
    owners: dict[str, tuple[str, str]] = {}
    for r in cursor.fetchall():
        # 規範化表名為大寫
        table_name = r.TABLE_NAME.upper()
        owner = (r.TABLE_SCHEMA, r.TABLE_NAME)
        if table_name in owners and owners[table_name] != owner:
            raise ValueError(f"Ambiguous schema/table document name: {table_name}")
        owners[table_name] = owner
        columns[table_name].append({
            "name": r.COLUMN_NAME,
            "data_type": r.DATA_TYPE,
            "max_length": r.CHARACTER_MAXIMUM_LENGTH,
            "precision": r.NUMERIC_PRECISION,
            "scale": r.NUMERIC_SCALE,
            "nullable": r.IS_NULLABLE == "YES",
            "default": r.COLUMN_DEFAULT,
            "ordinal": r.ORDINAL_POSITION,
            "is_identity": None if r.IS_IDENTITY is None else bool(r.IS_IDENTITY),
            "identity_seed": r.IDENTITY_SEED,
            "identity_increment": r.IDENTITY_INCREMENT,
            "identity_not_for_replication": (
                None if r.IDENTITY_NOT_FOR_REPLICATION is None
                else bool(r.IDENTITY_NOT_FOR_REPLICATION)
            ),
        })
    return dict(columns)


def fetch_primary_keys(conn: pyodbc.Connection) -> dict[str, list[str]]:
    cursor = conn.cursor()
    cursor.execute(_SQL_PK)
    pks: dict[str, list[str]] = defaultdict(list)
    for r in cursor.fetchall():
        pks[r.TABLE_NAME.upper()].append(r.COLUMN_NAME)
    return dict(pks)


def fetch_unique_indexes(conn: pyodbc.Connection) -> dict[str, list[dict]]:
    cursor = conn.cursor()
    cursor.execute(_SQL_UNIQUE)
    uniques: dict[str, list[dict]] = defaultdict(list)
    for r in cursor.fetchall():
        uniques[r.TABLE_NAME.upper()].append({
            "index_name": r.INDEX_NAME,
            "column": r.COLUMN_NAME,
        })
    return dict(uniques)


def fetch_foreign_keys(conn: pyodbc.Connection) -> list[dict]:
    cursor = conn.cursor()
    cursor.execute(_SQL_FK)
    return [
        {
            "child_table": r.PARENT_TABLE.upper(),
            "child_column": r.PARENT_COLUMN,
            "parent_table": r.REFERENCED_TABLE.upper(),
            "parent_column": r.REFERENCED_COLUMN,
            "fk_name": r.FK_NAME,
            "type": "formal_fk",
        }
        for r in cursor.fetchall()
    ]


def fetch_view_definitions(conn: pyodbc.Connection) -> dict[str, str]:
    """提取所有 VIEW 的 SQL 定義。"""
    cursor = conn.cursor()
    cursor.execute(_SQL_VIEW_DEFINITIONS)
    view_defs = {}
    for r in cursor.fetchall():
        view_name = r.VIEW_NAME.upper()
        # definition 可能為 None（系統視圖或加密視圖）
        view_defs[view_name] = r.VIEW_DEFINITION if r.VIEW_DEFINITION else None
    return view_defs


# ---------------------------------------------------------------------------
# UK 關聯推斷
# ---------------------------------------------------------------------------


def infer_relationships(
    tables_info: dict[str, dict],
    pk_map: dict[str, list[str]],
    formal_fks: list[dict],
) -> list[dict]:
    """透過欄位命名慣例推斷隱式 UK 關聯。

    邏輯：
    1. 建立 PK 登記簿：{PK_COLUMN_NAME} → TABLE_NAME
    2. 對每張表的每個非 PK 欄位，若名稱存在於登記簿 → 推斷為關聯
    3. 排除共用審計欄位
    4. 排除已有正式 FK 的關聯（避免重複）
    """
    # 1. 建立 PK 登記簿（僅單欄 PK 或第一欄 PK）
    pk_registry: dict[str, str] = {}
    for table_name, pk_cols in pk_map.items():
        for col in pk_cols:
            # 若多張表共用同名 PK 欄位，以第一個為準
            if col not in pk_registry:
                pk_registry[col] = table_name

    # 2. 建立正式 FK 集合（避免重複推斷）
    formal_fk_set = set()
    for fk in formal_fks:
        formal_fk_set.add(
            (fk["child_table"], fk["child_column"], fk["parent_table"])
        )

    # 3. 推斷
    inferred = []
    for table_name, info in tables_info.items():
        table_pks = set(pk_map.get(table_name, []))
        for col_info in info.get("columns", []):
            col_name = col_info["name"]

            # 跳過 PK 欄位本身
            if col_name in table_pks:
                continue

            # 跳過審計欄位
            if col_name in _AUDIT_COLUMNS:
                continue

            # 查 PK 登記簿
            if col_name in pk_registry:
                parent_table = pk_registry[col_name]

                # 跳過自參照（除非是明確的 FATHER_ / PARENT_ 前綴）
                if parent_table == table_name:
                    # 允許 FATHER_xxx_KEY 這類自參照
                    if not any(
                        col_name.startswith(prefix)
                        for prefix in ("FATHER_", "PARENT_")
                    ):
                        continue

                # 跳過已有正式 FK
                if (table_name, col_name, parent_table) in formal_fk_set:
                    continue

                # _LOG 表關聯特殊標記
                rel_type = "inferred_uk"
                if table_name.endswith("_LOG"):
                    rel_type = "audit_log"

                inferred.append({
                    "child_table": table_name,
                    "child_column": col_name,
                    "parent_table": parent_table,
                    "parent_column": col_name,
                    "type": rel_type,
                })

    return inferred


# ---------------------------------------------------------------------------
# 主流程
# ---------------------------------------------------------------------------


def extract(conn: pyodbc.Connection, db_name: str) -> dict:
    print("[INFO] 萃取表清單...")
    raw_tables = fetch_tables(conn)

    print("[INFO] 萃取欄位定義...")
    columns = fetch_columns(conn)

    print("[INFO] 萃取 PK 約束...")
    pks = fetch_primary_keys(conn)

    print("[INFO] 萃取 Unique 約束...")
    uniques = fetch_unique_indexes(conn)

    print("[INFO] 萃取正式 FK 約束...")
    formal_fks = fetch_foreign_keys(conn)

    print("[INFO] 萃取 VIEW 定義...")
    view_definitions = fetch_view_definitions(conn)

    # 組裝 tables 字典
    tables_info = {}
    for tbl in raw_tables:
        name = tbl["name"]
        tables_info[name] = {
            "schema": tbl["schema"],
            "type": tbl["type"],
            "columns": columns.get(name, []),
            "pk": pks.get(name, []),
            "unique_indexes": uniques.get(name, []),
        }
        # 如果是 VIEW，加入 definition
        if tbl["type"] == "VIEW" and name in view_definitions:
            tables_info[name]["view_definition"] = view_definitions[name]

    print("[INFO] 推斷 UK 關聯...")
    inferred = infer_relationships(tables_info, pks, formal_fks)

    base_tables = sum(
        1 for t in raw_tables if t["type"] == "BASE TABLE"
    )
    views = sum(1 for t in raw_tables if t["type"] == "VIEW")

    print(f"[INFO] 正式 FK：{len(formal_fks)} 個")
    print(f"[INFO] 推斷 UK 關聯：{len(inferred)} 個")

    return {
        "tables": tables_info,
        "formal_fk_relationships": formal_fks,
        "inferred_relationships": inferred,
        "metadata": {
            "db_name": db_name,
            "base_table_count": base_tables,
            "view_count": views,
            "formal_fk_count": len(formal_fks),
            "inferred_relationship_count": len(inferred),
            "timestamp": datetime.now().isoformat(timespec="seconds"),
        },
    }


# ---------------------------------------------------------------------------
# CLI
# ---------------------------------------------------------------------------


def parse_args():
    parser = argparse.ArgumentParser(
        description="從 SQL Server 萃取 schema 與推斷 UK 關聯",
    )
    parser.add_argument("--host", help="SQL Server 主機")
    parser.add_argument("--port", type=int, default=1433, help="連接埠")
    parser.add_argument("--user", help="登入帳號")
    parser.add_argument("--password", help="登入密碼")
    parser.add_argument("--db", help="資料庫名稱")
    parser.add_argument(
        "--config",
        help="config.json 設定檔路徑（可取代個別連線參數）",
    )
    parser.add_argument(
        "--output",
        default="schema_result.json",
        help="輸出 JSON 檔路徑",
    )
    return parser.parse_args()


def main():
    args = parse_args()

    # 從 config.json 或 CLI 參數取得連線資訊
    if args.config:
        cfg = load_config(args.config)
        db_cfg = cfg.get("database", {})
        host = db_cfg.get("host", "localhost")
        port = db_cfg.get("port", 1433)
        user = db_cfg.get("user", "sa")
        password = db_cfg.get("password", "")
        db_name = db_cfg.get("name", "")
    else:
        host = args.host
        port = args.port
        user = args.user
        password = args.password
        db_name = args.db

    if not all([host, user, password, db_name]):
        print("[ERROR] 缺少連線參數。請提供 --config 或個別連線參數。")
        raise SystemExit(1)

    conn_str = build_connection_string(host, port, user, password, db_name)
    conn = connect(conn_str)

    try:
        result = extract(conn, db_name)
    finally:
        conn.close()

    with open(args.output, "w", encoding="utf-8") as f:
        json.dump(result, f, ensure_ascii=False, indent=2)

    meta = result["metadata"]
    print(f"[DONE] 萃取完成")
    print(f"       BASE TABLE：{meta['base_table_count']}")
    print(f"       VIEW：{meta['view_count']}")
    print(f"       正式 FK：{meta['formal_fk_count']}")
    print(f"       推斷 UK 關聯：{meta['inferred_relationship_count']}")
    print(f"       輸出：{args.output}")


if __name__ == "__main__":
    main()
