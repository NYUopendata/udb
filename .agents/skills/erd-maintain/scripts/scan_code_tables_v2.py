"""scan_code_tables_v2.py

反向掃描架構：從資料庫表名清單反向搜尋程式碼使用處。
比 pattern-based 方法更精確且不會遺漏任何使用模式。
"""

import argparse
import json
import os
import re
import sys
from collections import defaultdict
from datetime import datetime

# ---------------------------------------------------------------------------
# 排除規則（與 v1 相同）
# ---------------------------------------------------------------------------

_EXCLUDED_DIRS = {
    "bin", "obj", "packages", "node_modules", ".vs", ".git",
    "IP_Web.DataAccess.IP", "IP_Web.DataAccess.Heip", "IP_Web.Model",
    "TestResults", "test", "tests",
}

_EXCLUDED_SUFFIXES = (
    ".edmx.cs", ".Designer.cs", ".g.cs", ".designer.cs",
    ".edmx", ".tt", ".generated.cs",
)


def _should_exclude_dir(dir_name: str) -> bool:
    return dir_name in _EXCLUDED_DIRS


def _should_exclude_file(file_name: str) -> bool:
    for suffix in _EXCLUDED_SUFFIXES:
        if file_name.endswith(suffix):
            return True
    return False


def _find_project_dir(root: str, project_name: str) -> str | None:
    """在 root 下搜尋專案目錄，支援遞迴查找。"""
    # 1. 直接路徑優先
    direct_path = os.path.join(root, project_name)
    if os.path.isdir(direct_path):
        return direct_path
    
    # 2. 遞迴搜尋
    for dirpath, dirnames, _ in os.walk(root):
        dirnames[:] = [d for d in dirnames if not _should_exclude_dir(d)]
        if project_name in dirnames:
            return os.path.join(dirpath, project_name)
    
    return None


def gather_cs_files(root: str, projects: list[str]) -> list[str]:
    """收集指定專案目錄下所有 .cs 檔案路徑。"""
    files = []
    for project in projects:
        project_name = project.strip()
        project_dir = _find_project_dir(root, project_name)
        
        if not project_dir:
            print(f"[WARN] 專案目錄不存在，跳過：{project_name}", file=sys.stderr)
            continue
        
        rel_path = os.path.relpath(project_dir, root)
        print(f"[INFO] 掃描專案：{project_name} → {rel_path}", file=sys.stderr)
        
        for dirpath, dirnames, filenames in os.walk(project_dir):
            dirnames[:] = [d for d in dirnames if not _should_exclude_dir(d)]
            for fname in filenames:
                if fname.endswith(".cs") and not _should_exclude_file(fname):
                    files.append(os.path.join(dirpath, fname))
    return files


# ---------------------------------------------------------------------------
# 反向搜尋邏輯
# ---------------------------------------------------------------------------


def search_table_in_file(filepath: str, root: str, table_name: str) -> list[dict]:
    """在單一檔案中搜尋特定表名的所有出現位置。
    
    使用大小寫不敏感的全字匹配，捕捉所有可能的使用場景：
    - Raw SQL: FROM TABLE_NAME, JOIN TABLE_NAME
    - Repository<TABLE_NAME>
    - DbSet<TABLE_NAME>
    - LINQ: db.TABLE_NAME
    - DataTable.TableName = "TABLE_NAME"
    - 字串常數: "TABLE_NAME"
    """
    results = []
    
    # 建立正則表達式：全字匹配，大小寫不敏感
    # \b 確保是完整單字（不是子字串）
    pattern = re.compile(rf'\b{re.escape(table_name)}\b', re.IGNORECASE)
    
    try:
        with open(filepath, "r", encoding="utf-8-sig") as f:
            lines = f.readlines()
    except (OSError, UnicodeDecodeError):
        return results
    
    rel_path = os.path.relpath(filepath, root)
    
    for line_no, line in enumerate(lines, start=1):
        # 跳過註解行（簡易過濾）
        stripped = line.strip()
        if stripped.startswith("//") or stripped.startswith("/*") or stripped.startswith("*"):
            continue
        
        # 檢查是否包含表名
        if pattern.search(line):
            results.append({
                "file": rel_path.replace("\\", "/"),
                "line": line_no,
                "snippet": line.strip()[:100],  # 保留前 100 字元作為上下文
            })
    
    return results


def scan_all_tables(root: str, projects: list[str], table_names: list[str]) -> dict:
    """對每個資料庫表名，反向搜尋程式碼中的使用處。
    
    Args:
        root: 倉庫根目錄
        projects: 要掃描的專案清單
        table_names: 從資料庫萃取的表名清單
    
    Returns:
        {
            "tables_in_code": {
                "TABLE_NAME": {
                    "references": [...],
                    "ref_count": N,
                    "projects": [...]
                }
            },
            "scan_metadata": {...}
        }
    """
    cs_files = gather_cs_files(root, projects)
    print(f"[INFO] 共找到 {len(cs_files)} 個 .cs 檔案待掃描")
    print(f"[INFO] 將搜尋 {len(table_names)} 個資料庫表名")
    
    tables: dict[str, dict] = {}
    
    for table_name in table_names:
        # 規範化表名為大寫，與 generate_erd.py 一致
        table_name_normalized = table_name.upper()
        table_refs = []
        project_set = set()
        
        for fpath in cs_files:
            # 搜尋時使用原始表名（大小寫不敏感的 regex）
            hits = search_table_in_file(fpath, root, table_name)
            for hit in hits:
                table_refs.append(hit)
                # 取第一層目錄作為專案名稱
                project_set.add(hit["file"].split("/")[0])
        
        if table_refs:
            # 結果使用規範化的大寫表名
            tables[table_name_normalized] = {
                "references": table_refs,
                "ref_count": len(table_refs),
                "projects": sorted(project_set),
            }
    
    return {
        "tables_in_code": tables,
        "scan_metadata": {
            "scan_time": datetime.now().isoformat(),
            "files_scanned": len(cs_files),
            "tables_searched": len(table_names),
            "tables_found": len(tables),
            "projects": projects,
        }
    }


# ---------------------------------------------------------------------------
# CLI
# ---------------------------------------------------------------------------


def main():
    parser = argparse.ArgumentParser(
        description="反向掃描：從資料庫表名清單搜尋程式碼使用處",
    )
    parser.add_argument("--root", required=True, help="倉庫根目錄")
    parser.add_argument(
        "--projects", required=True,
        help="專案清單（逗號分隔）",
    )
    parser.add_argument(
        "--tables", required=True,
        help="資料庫表名清單（JSON 檔案或逗號分隔字串）",
    )
    parser.add_argument("--output", required=True, help="輸出 JSON 檔案路徑")
    
    args = parser.parse_args()
    
    # 解析專案清單
    projects = [p.strip() for p in args.projects.split(",") if p.strip()]
    
    # 解析表名清單
    if os.path.isfile(args.tables):
        # 從 JSON 檔案讀取
        with open(args.tables, "r", encoding="utf-8") as f:
            data = json.load(f)
            if isinstance(data, list):
                table_names = data
            elif "tables" in data:
                # 從 schema extract 結果讀取
                table_names = [t["table_name"] for t in data["tables"]]
            else:
                raise ValueError("無法從 JSON 解析表名清單")
    else:
        # 逗號分隔字串
        table_names = [t.strip() for t in args.tables.split(",") if t.strip()]
    
    # 執行掃描
    result = scan_all_tables(args.root, projects, table_names)
    
    # 輸出結果
    with open(args.output, "w", encoding="utf-8") as f:
        json.dump(result, f, ensure_ascii=False, indent=2)
    
    meta = result["scan_metadata"]
    print(f"\n[DONE] 檔案：{meta['files_scanned']}，"
          f"搜尋：{meta['tables_searched']} 個表，"
          f"發現：{meta['tables_found']} 個表有引用")


if __name__ == "__main__":
    main()
