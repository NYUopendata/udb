"""run_all.py

整合入口：串聯 extract → scan → generate 三步驟。
使用反向掃描架構：先取得 DB 表名，再搜尋程式碼。
"""

import argparse
import os
import sys

from scan_code_tables_v2 import scan_all_tables
from extract_db_schema import (
    build_connection_string,
    connect,
    extract,
    load_config,
)
from generate_erd import run as generate_run

import json


def parse_args():
    parser = argparse.ArgumentParser(
        description="erd-maintain 整合執行：scan → extract → generate",
    )
    parser.add_argument(
        "--config",
        help="config.json 設定檔路徑",
    )
    parser.add_argument(
        "--root",
        default=os.path.dirname(
            os.path.dirname(
                os.path.dirname(
                    os.path.dirname(os.path.abspath(__file__))
                )
            )
        ),
        help="倉庫根目錄（預設：自動偵測）",
    )
    parser.add_argument(
        "--include-log", action="store_true",
        help="包含 _LOG 表",
    )
    parser.add_argument(
        "--include-views", action="store_true",
        help="包含 VIEW",
    )
    parser.add_argument(
        "--max-cluster-size", type=int, default=15,
        help="聚類表數上限",
    )
    return parser.parse_args()


def main():
    args = parse_args()

    # 載入設定
    if args.config:
        cfg = load_config(args.config)
    else:
        # 嘗試預設路徑
        default_cfg = os.path.join(
            os.path.dirname(os.path.abspath(__file__)), "config.json",
        )
        if os.path.exists(default_cfg):
            cfg = load_config(default_cfg)
        else:
            print("[ERROR] 找不到 config.json，請提供 --config 參數")
            sys.exit(1)

    # 解析資料庫設定（支援新舊兩種格式）
    if "databases" in cfg:
        # 新格式：多資料庫陣列
        databases = cfg["databases"]
        if not isinstance(databases, list) or not databases:
            print("[ERROR] databases 必須為非空陣列")
            sys.exit(1)
    elif "database" in cfg:
        # 舊格式：單資料庫物件（向後兼容）
        db_cfg = cfg["database"]
        databases = [{
            "name": db_cfg.get("name", ""),
            "host": db_cfg.get("host", "localhost"),
            "port": db_cfg.get("port", 1433),
            "user": db_cfg.get("user", "sa"),
            "password": db_cfg.get("password", ""),
        }]
    else:
        print("[ERROR] 設定檔缺少 'databases' 或 'database' 欄位")
        sys.exit(1)

    scan_cfg = cfg.get("scan", {})
    projects = scan_cfg.get("projects", [])

    filter_cfg = cfg.get("filter", {})
    output_cfg = cfg.get("output", {})
    output_dir_rel = output_cfg.get("dir", "Docs/ERD")
    include_log = not filter_cfg.get("exclude_log_tables", True)
    include_views = not filter_cfg.get("exclude_view_tables", True)

    # CLI 旗標覆蓋 env 設定
    if args.include_log:
        include_log = True
    if args.include_views:
        include_views = True

    projects = [p for p in projects if p]
    output_dir = os.path.join(args.root, output_dir_rel)

    if not projects:
        print("[ERROR] 未指定掃描專案（SCAN_PROJECTS）")
        sys.exit(1)

    # 驗證所有資料庫設定完整性
    for i, db in enumerate(databases, 1):
        required = ["name", "host", "user", "password"]
        missing = [k for k in required if not db.get(k)]
        if missing:
            print(f"[ERROR] 資料庫 #{i} 缺少必要欄位：{', '.join(missing)}")
            sys.exit(1)

    # 暫存檔路徑
    work_dir = os.path.dirname(os.path.abspath(__file__))

    # === 循環處理每個資料庫（新架構：Extract → Scan → Generate）===
    print()
    print(f"[INFO] 共 {len(databases)} 個資料庫待處理")
    print(f"[INFO] 新架構：Extract (DB) → Scan (Code) → Generate (Docs)")
    
    for idx, db_cfg in enumerate(databases, 1):
        db_name = db_cfg["name"]
        host = db_cfg["host"]
        port = db_cfg.get("port", 1433)
        user = db_cfg["user"]
        password = db_cfg["password"]
        
        print()
        print("=" * 60)
        print(f"資料庫 {idx}/{len(databases)}：{db_name}")
        print("=" * 60)
        
        schema_json = os.path.join(work_dir, f"_schema_{db_name}.json")
        scan_json = os.path.join(work_dir, f"_scan_{db_name}.json")
        
        # === Step 1: Extract DB Schema ===
        print(f"Step 1/3：萃取 {db_name} Schema")
        conn_str = build_connection_string(host, port, user, password, db_name)
        try:
            conn = connect(conn_str)
            schema_result = extract(conn, db_name)
            conn.close()
        except Exception as e:
            print(f"[ERROR] 無法連線或萃取資料庫 {db_name}：{e}")
            continue
        
        with open(schema_json, "w", encoding="utf-8") as f:
            json.dump(schema_result, f, ensure_ascii=False, indent=2)
        smeta = schema_result["metadata"]
        print(f"  表：{smeta['base_table_count']}，"
              f"檢視：{smeta['view_count']}，"
              f"推斷關聯：{smeta['inferred_relationship_count']}")
        
        # 取得所有表名（從 tables dict 的 keys）
        all_tables = list(schema_result["tables"].keys())
        print(f"  [INFO] 將在程式碼中搜尋 {len(all_tables)} 個表名")
        
        # === Step 2: Scan Code (反向搜尋) ===
        print(f"Step 2/3：反向掃描程式碼（搜尋表名使用處）")
        scan_result = scan_all_tables(args.root, projects, all_tables)
        
        with open(scan_json, "w", encoding="utf-8") as f:
            json.dump(scan_result, f, ensure_ascii=False, indent=2)
        scan_meta = scan_result["scan_metadata"]
        print(f"  檔案：{scan_meta['files_scanned']}，"
              f"發現：{scan_meta['tables_found']} 個表有引用")
        
        # === Step 3: Generate ERD Documents ===
        print(f"Step 3/3：產出 {db_name} ERD 文件")
        generate_run(
            scan_path=scan_json,
            schema_path=schema_json,
            db_name=db_name,
            output_base=output_dir,
            include_log=include_log,
            include_views=include_views,
            max_cluster_size=args.max_cluster_size,
        )
        print(f"  [DONE] {os.path.join(output_dir, db_name)}")
        
        # 清理此資料庫的暫存檔
        for tmp in [schema_json, scan_json]:
            if os.path.exists(tmp):
                os.remove(tmp)
    
    print()
    print("=" * 60)
    print(f"全部完成！共處理 {len(databases)} 個資料庫")
    print(f"輸出目錄：{output_dir}")
    print("=" * 60)
    print("=" * 60)


if __name__ == "__main__":
    main()
