"""generate_erd.py

讀取 scan_result.json 與 schema_result.json，產出：
1. 單表 Mermaid schema + CREATE TABLE DDL（tables/）
2. DBA checklist（checklist.md）
3. ERD 聚類圖（erd/）
"""

import argparse
import json
import os
from collections import defaultdict
from datetime import datetime

import networkx as nx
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


def mermaid_rel_symbol(rel_type: str) -> str:
    """關聯類型轉 Mermaid 關聯符號。"""
    if rel_type == "formal_fk":
        return "||--o{"
    if rel_type == "audit_log":
        return "||..o{"
    return "}o--||"


# ---------------------------------------------------------------------------
# 產生器：單表 Schema
# ---------------------------------------------------------------------------


def generate_table_schemas(
    tables: dict, output_dir: str, jinja_env: Environment,
) -> int:
    """為每張表產出 Mermaid schema + CREATE TABLE 的 .md 檔。"""
    tables_dir = os.path.join(output_dir, "tables")
    os.makedirs(tables_dir, exist_ok=True)

    template = jinja_env.get_template("table_schema.md.j2")
    count = 0

    for table_name, info in sorted(tables.items()):
        columns = info.get("columns", [])
        if not columns:
            continue

        pk_set = set(info.get("pk", []))
        col_entries = []
        sql_col_defs = []

        for col in columns:
            m_type = mermaid_col_type(col)
            s_type = sql_col_type(col)
            is_pk = col["name"] in pk_set
            nullable = col["nullable"]

            col_entries.append({
                "name": col["name"],
                "mermaid_type": m_type,
                "sql_type": s_type,
                "is_pk": is_pk,
                "nullable": nullable,
                "default": col.get("default"),
            })

            # SQL 欄位定義
            parts = [f"    [{col['name']}]", s_type]
            if not nullable:
                parts.append("NOT NULL")
            if col.get("default"):
                parts.append(f"DEFAULT {col['default']}")
            sql_col_defs.append(" ".join(parts))

        # PK constraint
        pk_constraint = ""
        if pk_set:
            pk_cols = ", ".join(f"[{c}]" for c in info["pk"])
            pk_constraint = (
                f"    CONSTRAINT [PK_{table_name}] "
                f"PRIMARY KEY ({pk_cols})"
            )

        schema_name = info.get("schema", "dbo")
        rendered = template.render(
            table_name=table_name,
            schema_name=schema_name,
            table_type=info.get("type", "BASE TABLE"),
            columns=col_entries,
            sql_col_defs=sql_col_defs,
            pk_constraint=pk_constraint,
            generated_at=datetime.now().isoformat(timespec="seconds"),
        )

        filepath = os.path.join(tables_dir, f"{table_name}.md")
        with open(filepath, "w", encoding="utf-8") as f:
            f.write(rendered)
        count += 1

    return count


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
# 產生器：ERD 聚類圖
# ---------------------------------------------------------------------------


def build_relationship_graph(
    relationships: list[dict],
    tables: dict,
    include_log: bool = False,
) -> nx.Graph:
    """建立無向圖：node=表名，edge=UK 關聯。"""
    graph = nx.Graph()

    # 加入所有 BASE TABLE 作為節點
    for name, info in tables.items():
        if info.get("type") != "BASE TABLE":
            continue
        if not include_log and name.endswith("_LOG"):
            continue
        graph.add_node(name)

    # 加入邊
    for rel in relationships:
        child = rel["child_table"]
        parent = rel["parent_table"]
        rel_type = rel.get("type", "inferred_uk")

        if not include_log and rel_type == "audit_log":
            continue
        if child not in graph or parent not in graph:
            continue

        graph.add_edge(
            child, parent,
            column=rel["child_column"],
            rel_type=rel_type,
        )

    return graph


def find_dominant_prefix(table_names: list[str]) -> str:
    """找出表名群組中最常見的前綴。"""
    prefixes = defaultdict(int)
    for name in table_names:
        parts = name.split("_")
        if len(parts) >= 2:
            prefix = f"{parts[0]}_{parts[1]}"
            prefixes[prefix] += 1
        elif parts:
            prefixes[parts[0]] += 1
    if prefixes:
        return max(prefixes, key=prefixes.get)
    return "MISC"


def generate_erd_clusters(
    tables: dict,
    relationships: list[dict],
    output_dir: str,
    jinja_env: Environment,
    include_log: bool = False,
    max_cluster_size: int = 15,
) -> int:
    """產出 ERD 聚類圖。"""
    erd_dir = os.path.join(output_dir, "erd")
    os.makedirs(erd_dir, exist_ok=True)

    graph = build_relationship_graph(relationships, tables, include_log)
    template = jinja_env.get_template("erd_cluster.md.j2")

    # 取得 connected components（排序以確保確定性）
    components = list(nx.connected_components(graph))
    # 對每個 component 排序，再對所有 components 排序以保證穩定輸出
    components = [sorted(comp, key=str.upper) for comp in components]
    components.sort(key=lambda c: (len(c), sorted(c, key=str.upper)), reverse=True)

    # 分離孤立表與聚類
    clusters = []
    isolated = []

    for comp in components:
        if len(comp) == 1:
            isolated.extend(comp)
        else:
            clusters.append(comp)  # 已排序，無需再 sorted()

    # 聚類已在上方排序（大→小，同大小則按字母）

    # 大聚類拆分（使用 community detection 簡化版：依前綴再分組）
    final_clusters = []
    for cluster_tables in clusters:
        if len(cluster_tables) <= max_cluster_size:
            final_clusters.append(cluster_tables)
        else:
            # 依前綴子分組
            sub_groups = defaultdict(list)
            for name in cluster_tables:
                parts = name.split("_")
                prefix = f"{parts[0]}_{parts[1]}" if len(parts) >= 2 else parts[0]
                sub_groups[prefix].append(name)
            # 確定性排序：先按前綴排序，再按表名排序
            for prefix in sorted(sub_groups.keys(), key=str.upper):
                sub_tables = sorted(sub_groups[prefix], key=str.upper)
                final_clusters.append(sub_tables)

    # 產出每個聚類檔案
    cluster_index = []
    for idx, cluster_tables in enumerate(final_clusters, start=1):
        prefix = find_dominant_prefix(cluster_tables)
        filename = f"cluster_{idx}_{prefix}.md"

        # 收集此聚類內的關聯
        table_set = set(cluster_tables)
        cluster_rels = []
        for rel in relationships:
            child = rel["child_table"]
            parent = rel["parent_table"]
            if child in table_set and parent in table_set:
                if not include_log and rel.get("type") == "audit_log":
                    continue
                cluster_rels.append(rel)

        # 收集欄位（供 erDiagram entity block）
        cluster_table_info = {}
        for tname in cluster_tables:
            if tname in tables:
                info = tables[tname]
                pk_set = set(info.get("pk", []))
                cols = []
                for col in info.get("columns", []):
                    cols.append({
                        "name": col["name"],
                        "mermaid_type": mermaid_col_type(col),
                        "is_pk": col["name"] in pk_set,
                    })
                cluster_table_info[tname] = cols

        rendered = template.render(
            cluster_id=idx,
            prefix=prefix,
            tables=cluster_tables,
            table_info=cluster_table_info,
            relationships=cluster_rels,
            mermaid_rel_symbol=mermaid_rel_symbol,
            generated_at=datetime.now().isoformat(timespec="seconds"),
        )

        filepath = os.path.join(erd_dir, filename)
        with open(filepath, "w", encoding="utf-8") as f:
            f.write(rendered)

        cluster_index.append({
            "id": idx,
            "prefix": prefix,
            "filename": filename,
            "table_count": len(cluster_tables),
            "tables": cluster_tables,
        })

    # 產出孤立表檔案
    if isolated:
        isolated_info = {}
        for tname in sorted(isolated):
            if tname in tables:
                info = tables[tname]
                pk_set = set(info.get("pk", []))
                cols = []
                for col in info.get("columns", []):
                    cols.append({
                        "name": col["name"],
                        "mermaid_type": mermaid_col_type(col),
                        "is_pk": col["name"] in pk_set,
                    })
                isolated_info[tname] = cols

        rendered = template.render(
            cluster_id=0,
            prefix="ISOLATED",
            tables=sorted(isolated),
            table_info=isolated_info,
            relationships=[],
            mermaid_rel_symbol=mermaid_rel_symbol,
            generated_at=datetime.now().isoformat(timespec="seconds"),
        )
        filepath = os.path.join(erd_dir, "isolated_tables.md")
        with open(filepath, "w", encoding="utf-8") as f:
            f.write(rendered)

    # 產出聚類索引
    index_content = f"# ERD 聚類索引\n\n"
    index_content += f"> 自動產生於 {datetime.now().isoformat(timespec='seconds')}\n\n"
    index_content += f"| # | 前綴 | 表數 | 檔案 | 包含表 |\n"
    index_content += f"|---|------|------|------|--------|\n"
    for ci in cluster_index:
        tables_preview = ", ".join(ci["tables"][:5])
        if len(ci["tables"]) > 5:
            tables_preview += f" ...等 {len(ci['tables'])} 張"
        index_content += (
            f"| {ci['id']} | {ci['prefix']} | {ci['table_count']} "
            f"| [{ci['filename']}]({ci['filename']}) "
            f"| {tables_preview} |\n"
        )
    if isolated:
        index_content += (
            f"| - | ISOLATED | {len(isolated)} "
            f"| [isolated_tables.md](isolated_tables.md) "
            f"| 無關聯孤立表 |\n"
        )

    index_path = os.path.join(erd_dir, "README.md")
    with open(index_path, "w", encoding="utf-8") as f:
        f.write(index_content)

    return len(final_clusters)


# ---------------------------------------------------------------------------
# 產生器：總索引
# ---------------------------------------------------------------------------


def generate_readme(
    output_dir: str,
    db_name: str,
    table_count: int,
    cluster_count: int,
    checklist_stats: dict,
) -> None:
    """產出總索引 README.md。"""
    content = f"""# ERD 文件：{db_name}

> 自動產生於 {datetime.now().isoformat(timespec='seconds')}

## 概覽

| 項目 | 數量 |
|------|------|
| DB 表數 | {table_count} |
| ERD 聚類 | {cluster_count} |
| IN_USE | {checklist_stats.get('in_use', 0)} |
| UNUSED | {checklist_stats.get('unused', 0)} |
| CODE_ONLY | {checklist_stats.get('code_only', 0)} |

## 文件索引

- [checklist.md](checklist.md) — DBA 審視用清單（IN_USE / UNUSED / CODE_ONLY）
- [tables/](tables/) — 單表 Mermaid Schema + CREATE TABLE DDL
- [erd/](erd/) — ERD 聚類圖（依 UK 關聯自動分組）
  - [erd/README.md](erd/README.md) — 聚類索引

## 關聯推斷說明

本 ERD 的關聯**並非來自正式 FK 約束**，而是透過欄位命名慣例（`_KEY` 後綴）推斷：

1. 掃描所有表的 PK 欄位，建立 `{{PK_COLUMN}} → TABLE` 登記簿
2. 若子表的非 PK 欄位名稱匹配登記簿中的 PK 欄位名 → 推斷為隱式關聯
3. 排除共用審計欄位（`TRX_USER_KEY`、`TRX_USER_SERIAL_KEY`）
4. `_LOG` 表預設排除（可透過 `--include-log` 開啟）

關聯類型標記：
- `||--o{{` 正式 FK
- `}}o--||` 推斷 UK（欄位命名慣例）
- `||..o{{` 審計 LOG 關聯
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
    max_cluster_size: int,
) -> None:
    # 載入資料
    with open(scan_path, "r", encoding="utf-8") as f:
        scan_data = json.load(f)
    with open(schema_path, "r", encoding="utf-8") as f:
        schema_data = json.load(f)

    tables = schema_data["tables"]
    tables_in_code = scan_data.get("tables_in_code", {})

    # 合併正式 FK + 推斷 UK
    all_rels = (
        schema_data.get("formal_fk_relationships", [])
        + schema_data.get("inferred_relationships", [])
    )

    # 輸出目錄
    output_dir = os.path.join(output_base, db_name)
    os.makedirs(output_dir, exist_ok=True)

    # Jinja2 環境
    jinja_env = Environment(
        loader=FileSystemLoader(_TEMPLATE_DIR),
        keep_trailing_newline=True,
    )

    # 1. 單表 Schema
    print("[INFO] 產出單表 Schema...")
    table_count = generate_table_schemas(tables, output_dir, jinja_env)
    print(f"       產出 {table_count} 個表 schema 文件")

    # 2. Checklist
    print("[INFO] 產出 Checklist...")
    generate_checklist(
        tables, tables_in_code, output_dir, jinja_env,
        include_log=include_log, include_views=include_views,
    )

    # 計算 checklist 統計（for README）
    all_names = set(tables.keys()) | set(tables_in_code.keys())
    in_use = sum(1 for n in all_names if n in tables and n in tables_in_code)
    unused = sum(
        1 for n in all_names if n in tables and n not in tables_in_code
    )
    code_only = sum(
        1 for n in all_names if n not in tables and n in tables_in_code
    )

    # 3. ERD 聚類圖
    print("[INFO] 產出 ERD 聚類圖...")
    cluster_count = generate_erd_clusters(
        tables, all_rels, output_dir, jinja_env,
        include_log=include_log,
        max_cluster_size=max_cluster_size,
    )
    print(f"       產出 {cluster_count} 個聚類")

    # 4. 總索引
    print("[INFO] 產出總索引...")
    generate_readme(
        output_dir, db_name, len(tables), cluster_count,
        {"in_use": in_use, "unused": unused, "code_only": code_only},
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
    parser.add_argument(
        "--max-cluster-size", type=int, default=15,
        help="聚類表數上限（超過則依前綴拆分，預設 15）",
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
        max_cluster_size=args.max_cluster_size,
    )


if __name__ == "__main__":
    main()
