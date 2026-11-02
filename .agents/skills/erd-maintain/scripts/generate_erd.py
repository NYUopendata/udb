"""generate_erd.py

讀取 scan_result.json 與 schema_result.json，產出：
1. 單表 Mermaid schema + CREATE TABLE DDL（tables/）
2. VIEW 欄位定義（views/）
3. DBA checklist（checklist.md）
"""

import argparse
import json
import os
import re
from datetime import datetime

from jinja2 import Environment, FileSystemLoader

# ---------------------------------------------------------------------------
# 常數
# ---------------------------------------------------------------------------

_SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
_TEMPLATE_DIR = os.path.join(os.path.dirname(_SCRIPT_DIR), "templates")

# Mermaid erDiagram 型別對照
_MERMAID_TYPE_MAP = {
    "nvarchar": "nvarchar",
    "varchar": "varchar",
    "char": "char",
    "nchar": "nchar",
    "int": "int",
    "bigint": "bigint",
    "smallint": "smallint",
    "tinyint": "tinyint",
    "bit": "bit",
    "decimal": "decimal",
    "numeric": "numeric",
    "float": "float",
    "real": "real",
    "money": "money",
    "smallmoney": "smallmoney",
    "datetime": "datetime",
    "datetime2": "datetime2",
    "date": "date",
    "time": "time",
    "datetimeoffset": "datetimeoffset",
    "text": "text",
    "ntext": "ntext",
    "image": "image",
    "varbinary": "varbinary",
    "binary": "binary",
    "uniqueidentifier": "uniqueidentifier",
    "xml": "xml",
}


# ---------------------------------------------------------------------------
# 工具函數
# ---------------------------------------------------------------------------


def mermaid_col_type(col: dict) -> str:
    """將 INFORMATION_SCHEMA 欄位資訊轉為 Mermaid 顯示用型別字串。"""
    base = col["data_type"].lower()
    mapped = _MERMAID_TYPE_MAP.get(base, base)

    if col.get("max_length") is not None and base in (
        "nvarchar", "varchar", "char", "nchar", "varbinary", "binary",
    ):
        length = col["max_length"]
        if length == -1:
            return f"{mapped}_MAX"
        return f"{mapped}_{length}"
    if col.get("precision") is not None and base in (
        "decimal", "numeric",
    ):
        return f"{mapped}_{col['precision']}_{col.get('scale', 0)}"
    return mapped


def sql_col_type(col: dict) -> str:
    """產生 CREATE TABLE 用的 SQL 型別字串。"""
    base = col["data_type"].upper()

    if col.get("max_length") is not None and col["data_type"].lower() in (
        "nvarchar", "varchar", "char", "nchar", "varbinary", "binary",
    ):
        length = col["max_length"]
        if length == -1:
            return f"{base}(MAX)"
        return f"{base}({length})"
    if col.get("precision") is not None and col["data_type"].lower() in (
        "decimal", "numeric",
    ):
        return f"{base}({col['precision']}, {col.get('scale', 0)})"
    return base


def sanitize_mermaid_identifier(name: str) -> str:
    """將欄位名稱中不合法的 Mermaid identifier 字元替換為合法字元。
    
    Mermaid erDiagram 的 attribute identifier 不支援 - 等特殊字元，
    將其替換為 _ 以確保圖表正確渲染。
    """
    # 替換常見的不合法字元
    sanitized = name.replace("-", "_").replace(" ", "_").replace(".", "_")
    return sanitized


def identity_clause(col: dict) -> str:
    """Fail closed on old/incomplete metadata instead of losing DB ownership."""
    identity = col.get("is_identity")
    if type(identity) is not bool:
        raise ValueError(f"Unknown identity metadata; recapture column {col['name']}")
    if not identity:
        return ""
    values = []
    for field in ("identity_seed", "identity_increment"):
        value = col.get(field)
        if isinstance(value, bool) or not re.fullmatch(r"-?[0-9]+", str(value)):
            raise ValueError(f"Invalid {field} for column {col['name']}")
        values.append(int(value))
    replication = col.get("identity_not_for_replication")
    if values[1] == 0 or col["nullable"] or type(replication) is not bool:
        raise ValueError(f"Invalid identity metadata for column {col['name']}")
    clause = f"IDENTITY({values[0]}, {values[1]})"
    return clause + (" NOT FOR REPLICATION" if replication else "")


# ---------------------------------------------------------------------------
# 產生器：單表 Schema
# ---------------------------------------------------------------------------


def _render_schema_file(
    table_name: str, info: dict, dest_dir: str,
    template, generated_at: str,
) -> None:
    """渲染單一表/檢視的 Mermaid schema + DDL 並寫入檔案。"""
    columns = info.get("columns", [])
    if not columns:
        return False

    pk_set = set(info.get("pk", []))
    col_entries = []
    sql_col_defs = []

    for col in columns:
        m_type = mermaid_col_type(col)
        s_type = sql_col_type(col)
        is_pk = col["name"] in pk_set
        nullable = col["nullable"]
        original_name = col["name"]
        sanitized_name = sanitize_mermaid_identifier(original_name)

        col_entries.append({
            "name": original_name,
            "mermaid_name": sanitized_name,
            "needs_alias": sanitized_name != original_name,
            "mermaid_type": m_type,
            "sql_type": s_type,
            "is_pk": is_pk,
            "nullable": nullable,
        })

        parts = [f"    [{col['name']}]", s_type]
        if info.get("type", "BASE TABLE") != "VIEW":
            identity = identity_clause(col)
            if identity:
                parts.append(identity)
        if not nullable:
            parts.append("NOT NULL")
        sql_col_defs.append(" ".join(parts))

    pk_constraint = ""
    if pk_set:
        pk_cols = ", ".join(f"[{c}]" for c in info["pk"])
        pk_constraint = (
            f"    CONSTRAINT [PK_{table_name}] "
            f"PRIMARY KEY ({pk_cols})"
        )

    schema_name = info.get("schema", "dbo")
    view_definition = info.get("view_definition")  # 可能為 None（TABLE 或無定義的 VIEW）
    rendered = template.render(
        table_name=table_name,
        schema_name=schema_name,
        table_type=info.get("type", "BASE TABLE"),
        columns=col_entries,
        sql_col_defs=sql_col_defs,
        pk_constraint=pk_constraint,
        view_definition=view_definition,
        generated_at=generated_at,
    )

    filepath = os.path.join(dest_dir, f"{table_name}.md")
    with open(filepath, "w", encoding="utf-8") as f:
        f.write(rendered)
    return True


def generate_table_schemas(
    tables: dict, output_dir: str, jinja_env: Environment,
    include_log: bool = False,
) -> tuple:
    """為每張表/檢視產出 Mermaid schema + CREATE TABLE 的 .md 檔。

    BASE TABLE → tables/ 目錄，VIEW → views/ 目錄。
    回傳 (table_count, view_count) 元組。
    """
    tables_dir = os.path.join(output_dir, "tables")
    views_dir = os.path.join(output_dir, "views")
    os.makedirs(tables_dir, exist_ok=True)
    os.makedirs(views_dir, exist_ok=True)

    template = jinja_env.get_template("table_schema.md.j2")
    generated_at = datetime.now().isoformat(timespec="seconds")
    table_count = 0
    view_count = 0

    for table_name, info in sorted(tables.items()):
        tbl_type = info.get("type", "")
        if not include_log and table_name.endswith("_LOG"):
            continue

        if tbl_type == "VIEW":
            if _render_schema_file(
                table_name, info, views_dir, template, generated_at,
            ):
                view_count += 1
        else:
            if _render_schema_file(
                table_name, info, tables_dir, template, generated_at,
            ):
                table_count += 1

    return table_count, view_count


# ---------------------------------------------------------------------------
# 產生器：Checklist
# ---------------------------------------------------------------------------

_STATUS_IN_USE = "IN_USE"
_STATUS_UNUSED = "UNUSED"
_STATUS_CODE_ONLY = "CODE_ONLY"


def generate_checklist(
    tables: dict,
    tables_in_code: dict,
    output_dir: str,
    jinja_env: Environment,
    include_log: bool = False,
    include_views: bool = False,
) -> None:
    """產出 checklist.md，比對 DB 表與程式碼引用。"""
    template = jinja_env.get_template("checklist.md.j2")
    rows = []

    # 收集所有已知表名（DB + 程式碼）
    all_tables = set(tables.keys()) | set(tables_in_code.keys())

    for name in sorted(all_tables):
        in_db = name in tables
        in_code = name in tables_in_code

        # 過濾
        if in_db and not include_log and name.endswith("_LOG"):
            continue
        if in_db and not include_views:
            tbl_type = tables.get(name, {}).get("type", "")
            if tbl_type == "VIEW":
                continue

        if in_db and in_code:
            status = _STATUS_IN_USE
        elif in_db and not in_code:
            status = _STATUS_UNUSED
        else:
            status = _STATUS_CODE_ONLY

        ref_count = 0
        projects = []
        patterns = []
        if in_code:
            code_info = tables_in_code[name]
            ref_count = code_info.get("ref_count", 0)
            projects = code_info.get("projects", [])
            patterns = code_info.get("patterns", [])

        db_type = ""
        if in_db:
            db_type = tables[name].get("type", "")

        rows.append({
            "name": name,
            "db_exists": in_db,
            "db_type": db_type,
            "code_exists": in_code,
            "ref_count": ref_count,
            "projects": ", ".join(projects) if projects else "-",
            "patterns": ", ".join(patterns) if patterns else "-",
            "status": status,
        })

    # 統計
    in_use = sum(1 for r in rows if r["status"] == _STATUS_IN_USE)
    unused = sum(1 for r in rows if r["status"] == _STATUS_UNUSED)
    code_only = sum(1 for r in rows if r["status"] == _STATUS_CODE_ONLY)

    rendered = template.render(
        rows=rows,
        in_use_count=in_use,
        unused_count=unused,
        code_only_count=code_only,
        total=len(rows),
        generated_at=datetime.now().isoformat(timespec="seconds"),
    )

    filepath = os.path.join(output_dir, "checklist.md")
    with open(filepath, "w", encoding="utf-8") as f:
        f.write(rendered)




# ---------------------------------------------------------------------------
# 產生器：總索引
# ---------------------------------------------------------------------------


def generate_readme(
    output_dir: str,
    db_name: str,
    table_count: int,
    checklist_stats: dict,
    view_count: int = 0,
) -> None:
    """產出總索引 README.md。"""
    content = f"""# ERD 文件：{db_name}

> 自動產生於 {datetime.now().isoformat(timespec='seconds')}

## 概覽

| 項目 | 數量 |
|------|------|
| BASE TABLE | {table_count} |
| VIEW | {view_count} |
| IN_USE | {checklist_stats.get('in_use', 0)} |
| UNUSED | {checklist_stats.get('unused', 0)} |
| CODE_ONLY | {checklist_stats.get('code_only', 0)} |

### 統計口徑說明

- **`BASE TABLE` / `VIEW`**：實際存在於資料庫中的資料表與檢視數量。
- **`IN_USE` / `UNUSED` / `CODE_ONLY`**：依據程式碼掃描結果標記的物件狀態，**統計範圍預設僅包含 `BASE TABLE`**（排除 `VIEW` 與 `_LOG` 表）。
  - `IN_USE`：資料庫存在且程式碼有引用
  - `UNUSED`：資料庫存在但程式碼無引用（候選移除）
  - `CODE_ONLY`：程式碼引用但資料庫中無此表
- 若使用 `--include-views` 或 `--include-log` 參數，統計範圍會擴展至對應物件類型。
- 詳細的物件清單與引用情況請參閱 [checklist.md](checklist.md)。

## 文件索引

- [checklist.md](checklist.md) — DBA 審視用清單（IN_USE / UNUSED / CODE_ONLY）
- [tables/](tables/) — BASE TABLE Mermaid Schema + CREATE TABLE DDL
- [views/](views/) — VIEW Mermaid Schema + 欄位定義
"""
    filepath = os.path.join(output_dir, "README.md")
    with open(filepath, "w", encoding="utf-8") as f:
        f.write(content)


# ---------------------------------------------------------------------------
# 主流程
# ---------------------------------------------------------------------------


def run(
    scan_path: str,
    schema_path: str,
    db_name: str,
    output_base: str,
    include_log: bool,
    include_views: bool,
) -> None:
    # 載入資料
    with open(scan_path, "r", encoding="utf-8") as f:
        scan_data = json.load(f)
    with open(schema_path, "r", encoding="utf-8") as f:
        schema_data = json.load(f)

    tables = schema_data["tables"]
    tables_in_code = scan_data.get("tables_in_code", {})

    # 輸出目錄
    output_dir = os.path.join(output_base, db_name)
    os.makedirs(output_dir, exist_ok=True)

    # Jinja2 環境
    jinja_env = Environment(
        loader=FileSystemLoader(_TEMPLATE_DIR),
        keep_trailing_newline=True,
    )

    # 1. 單表 Schema（BASE TABLE → tables/，VIEW → views/）
    print("[INFO] 產出單表 Schema...")
    table_count, view_count = generate_table_schemas(
        tables, output_dir, jinja_env, include_log=include_log,
    )
    print(f"       產出 {table_count} 個表 + {view_count} 個檢視 schema 文件")

    # 2. Checklist
    print("[INFO] 產出 Checklist...")
    generate_checklist(
        tables, tables_in_code, output_dir, jinja_env,
        include_log=include_log, include_views=include_views,
    )

    # 計算 checklist 統計（for README）— 套用與 checklist 相同的過濾條件
    all_names = set(tables.keys()) | set(tables_in_code.keys())
    
    def should_include(name: str) -> bool:
        """判斷表是否應納入統計（與 generate_checklist 邏輯一致）"""
        if name not in tables:
            return True  # CODE_ONLY 表（不在 DB 中）總是納入
        # 過濾 _LOG 表
        if not include_log and name.endswith("_LOG"):
            return False
        # 過濾 VIEW
        if not include_views:
            tbl_type = tables[name].get("type", "")
            if tbl_type == "VIEW":
                return False
        return True
    
    filtered_names = [n for n in all_names if should_include(n)]
    in_use = sum(1 for n in filtered_names if n in tables and n in tables_in_code)
    unused = sum(1 for n in filtered_names if n in tables and n not in tables_in_code)
    code_only = sum(1 for n in filtered_names if n not in tables and n in tables_in_code)

    # 3. 總索引
    print("[INFO] 產出總索引...")
    generate_readme(
        output_dir, db_name, table_count,
        {"in_use": in_use, "unused": unused, "code_only": code_only},
        view_count=view_count,
    )

    print(f"[DONE] 所有文件已產出至：{output_dir}")


# ---------------------------------------------------------------------------
# CLI
# ---------------------------------------------------------------------------


def parse_args():
    parser = argparse.ArgumentParser(
        description="產出 Mermaid ERD、CREATE TABLE DDL、Checklist",
    )
    parser.add_argument(
        "--scan", required=True, help="scan_result.json 路徑",
    )
    parser.add_argument(
        "--schema", required=True, help="schema_result.json 路徑",
    )
    parser.add_argument(
        "--db-name", required=True, help="資料庫名稱（用於輸出子目錄）",
    )
    parser.add_argument(
        "--output", required=True, help="輸出根目錄",
    )
    parser.add_argument(
        "--include-log", action="store_true",
        help="包含 _LOG 表（預設排除）",
    )
    parser.add_argument(
        "--include-views", action="store_true",
        help="包含 VIEW（預設排除）",
    )
    return parser.parse_args()


def main():
    args = parse_args()
    run(
        scan_path=args.scan,
        schema_path=args.schema,
        db_name=args.db_name,
        output_base=args.output,
        include_log=args.include_log,
        include_views=args.include_views,
    )


if __name__ == "__main__":
    main()
