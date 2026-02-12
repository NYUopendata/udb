"""scan_code_tables.py

掃描業務專案 .cs 程式碼中的 SQL 表引用。
產出 JSON，記錄每張表被哪些檔案、哪一行、以哪種模式引用。
"""

import argparse
import json
import os
import re
import sys
from collections import defaultdict
from datetime import datetime

# ---------------------------------------------------------------------------
# 掃描模式定義
# ---------------------------------------------------------------------------

# (a) Raw SQL DML：FROM / JOIN / INTO / UPDATE / DELETE FROM 後的表名
_RE_RAW_SQL = re.compile(
    r"""(?:FROM|JOIN|INTO|UPDATE|DELETE\s+FROM)"""
    r"""\s+\[?([A-Za-z_]\w*)\]?""",
    re.IGNORECASE,
)

# (b) Repository 泛型：IRepository<T> / IBaseRepository<T> / RepositoryBase<T>
_RE_REPO = re.compile(
    r"""(?:IRepository|IBaseRepository|RepositoryBase)\s*<\s*([A-Za-z_]\w*)\s*>""",
)

# (c) DbSet / IDbSet 宣告
_RE_DBSET = re.compile(
    r"""(?:DbSet|IDbSet)\s*<\s*([A-Za-z_]\w*)\s*>""",
)

# (d) LINQ from...in db.TABLE
_RE_LINQ = re.compile(
    r"""\bin\s+(?:\w+\.)*(?:db|HeipDb|_context|ipDb|heipDb|Db)\s*\.\s*([A-Za-z_]\w*)""",
    re.IGNORECASE,
)

# (e) ServiceBase 泛型中的 Entity 型別（第二個型別參數）
_RE_SERVICE_BASE = re.compile(
    r"""ServiceBase\s*<\s*[A-Za-z_]\w*\s*,\s*([A-Za-z_]\w*)""",
)

# (f) DataTable.TableName 屬性賦值（ADO.NET Bulk Insert 模式）
_RE_TABLE_NAME = re.compile(
    r"""\.TableName\s*=\s*"([A-Za-z_]\w*)""",
)

_PATTERNS = [
    ("raw_sql", _RE_RAW_SQL),
    ("repository_generic", _RE_REPO),
    ("dbset", _RE_DBSET),
    ("linq_from_in", _RE_LINQ),
    ("service_base", _RE_SERVICE_BASE),
    ("datatable_tablename", _RE_TABLE_NAME),
]

# ---------------------------------------------------------------------------
# 排除規則
# ---------------------------------------------------------------------------

# 排除的目錄（auto-generated entity / 建置產出）
_EXCLUDED_DIRS = {
    "bin",
    "obj",
    "packages",
    "IP_Web.DataAccess.IP",
    "IP_Web.DataAccess.Heip",
    "IP_Web.Model",
    ".git",
    "node_modules",
    "TestResults",
}

# 排除的檔案後綴
_EXCLUDED_SUFFIXES = (
    ".edmx",
    ".edmx.cs",
    ".Designer.cs",
    ".designer.cs",
    ".generated.cs",
    ".tt",
)

# Raw SQL 中的 SQL 關鍵字誤判排除
_SQL_KEYWORDS = {
    "SELECT", "WHERE", "SET", "VALUES", "NULL", "NOT",
    "AND", "OR", "ON", "AS", "IN", "EXISTS", "BETWEEN",
    "LIKE", "ORDER", "BY", "GROUP", "HAVING", "UNION",
    "ALL", "DISTINCT", "TOP", "INTO", "CASE", "WHEN",
    "THEN", "ELSE", "END", "IS", "ASC", "DESC", "WITH",
    "COUNT", "SUM", "AVG", "MAX", "MIN", "CAST", "CONVERT",
    "GETDATE", "ISNULL", "LEFT", "RIGHT", "INNER", "OUTER",
    "CROSS", "FULL", "DECLARE", "BEGIN", "COMMIT", "ROLLBACK",
    "TRANSACTION", "EXEC", "EXECUTE", "PROC", "PROCEDURE",
    "FUNCTION", "RETURN", "IF", "WHILE", "PRINT", "GO",
    "CREATE", "ALTER", "DROP", "TABLE", "VIEW", "INDEX",
    "CONSTRAINT", "PRIMARY", "KEY", "FOREIGN", "REFERENCES",
    "DEFAULT", "CHECK", "UNIQUE", "IDENTITY", "NVARCHAR",
    "VARCHAR", "INT", "BIGINT", "BIT", "DATETIME", "FLOAT",
    "DECIMAL", "CHAR", "TEXT", "NTEXT", "IMAGE", "MONEY",
}

# C# 常見型別名稱（避免 Repository<string> 之類的誤判）
_CSHARP_TYPES = {
    "string", "int", "long", "bool", "double", "float", "decimal",
    "byte", "char", "object", "void", "var", "dynamic",
    "String", "Int32", "Int64", "Boolean", "Double", "Object",
    "DateTime", "Guid", "TimeSpan", "Nullable",
    "List", "Dictionary", "IEnumerable", "IList", "ICollection",
    "Task", "Action", "Func", "Expression", "Type",
}

# Raw SQL 模式中常見的假陽性（非真實表名）
_FALSE_POSITIVES = {
    "DATAROW", "EXCEL", "INFORMATION_SCHEMA", "DYNAMICARGLIST",
    "ABORTTRANSACTION", "ABORTTRAN", "APPLYTRANSACTIONLOG",
    "BACKUP", "RESTORE", "CHECKPOINT", "DBCC",
    "OPENDATASOURCE", "OPENQUERY", "OPENROWSET", "OPENXML",
    "COLUMNS", "TABLES", "VIEWS", "ROUTINES", "PARAMETERS",
    "SCHEMATA", "DOMAINS", "TABLE_CONSTRAINTS",
    "REFERENTIAL_CONSTRAINTS", "CHECK_CONSTRAINTS",
    "COLUMN_DOMAIN_USAGE", "COLUMN_PRIVILEGES",
    "TEMPDATA", "TEMPORARYDATA", "TEMP", "VARIABLE",
    "ABORTTRAN",
    "LOOPCOUNT", "ROWCOUNT", "ERROR", "TRANCOUNT",
    "HEIP", "HEDB", "PERIOD",
}


def _is_valid_table_name(name: str, pattern_type: str) -> bool:
    """判斷擷取的名稱是否為合理的表名。"""
    upper = name.upper()
    if upper in _SQL_KEYWORDS:
        return False
    if name in _CSHARP_TYPES:
        return False
    if upper in _FALSE_POSITIVES:
        return False
    if len(name) < 3:
        return False
    # Raw SQL 模式額外過濾純數字、單字母開頭小寫（可能是變數）
    if pattern_type == "raw_sql":
        if name[0].islower():
            return False
        if name.isdigit():
            return False
    return True


# ---------------------------------------------------------------------------
# 檔案收集
# ---------------------------------------------------------------------------


def _should_exclude_dir(dir_name: str) -> bool:
    return dir_name in _EXCLUDED_DIRS


def _should_exclude_file(file_name: str) -> bool:
    for suffix in _EXCLUDED_SUFFIXES:
        if file_name.endswith(suffix):
            return True
    return False


def _find_project_dir(root: str, project_name: str) -> str | None:
    """在 root 下搜尋專案目錄，支援遞迴查找。
    
    先嘗試直接路徑，若不存在則遞迴搜尋。
    """
    # 1. 直接路徑優先（效能考量）
    direct_path = os.path.join(root, project_name)
    if os.path.isdir(direct_path):
        return direct_path
    
    # 2. 遞迴搜尋整個 repo
    for dirpath, dirnames, _ in os.walk(root):
        # 跳過排除目錄以加速搜尋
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
        
        # 顯示找到的實際路徑
        rel_path = os.path.relpath(project_dir, root)
        print(f"[INFO] 掃描專案：{project_name} → {rel_path}", file=sys.stderr)
        
        for dirpath, dirnames, filenames in os.walk(project_dir):
            # 就地修改 dirnames 以跳過排除目錄
            dirnames[:] = [
                d for d in dirnames if not _should_exclude_dir(d)
            ]
            for fname in filenames:
                if fname.endswith(".cs") and not _should_exclude_file(fname):
                    files.append(os.path.join(dirpath, fname))
    return files


# ---------------------------------------------------------------------------
# 掃描邏輯
# ---------------------------------------------------------------------------


def scan_file(filepath: str, root: str) -> list[dict]:
    """掃描單一 .cs 檔，回傳所有表引用記錄。"""
    results = []
    try:
        with open(filepath, "r", encoding="utf-8-sig") as f:
            lines = f.readlines()
    except (OSError, UnicodeDecodeError):
        return results

    rel_path = os.path.relpath(filepath, root)

    for line_no, line in enumerate(lines, start=1):
        for pattern_name, regex in _PATTERNS:
            for match in regex.finditer(line):
                name = match.group(1)
                if _is_valid_table_name(name, pattern_name):
                    results.append({
                        "table": name.upper(),
                        "file": rel_path.replace("\\", "/"),
                        "line": line_no,
                        "pattern": pattern_name,
                    })
    return results


def scan_all(root: str, projects: list[str]) -> dict:
    """掃描所有目標專案，彙整表引用資料。"""
    cs_files = gather_cs_files(root, projects)
    print(f"[INFO] 共找到 {len(cs_files)} 個 .cs 檔案待掃描")

    tables: dict[str, dict] = defaultdict(lambda: {
        "references": [],
        "ref_count": 0,
        "patterns": set(),
        "projects": set(),
    })

    for fpath in cs_files:
        hits = scan_file(fpath, root)
        for hit in hits:
            tbl = hit["table"]
            tables[tbl]["references"].append({
                "file": hit["file"],
                "line": hit["line"],
                "pattern": hit["pattern"],
            })
            tables[tbl]["ref_count"] += 1
            tables[tbl]["patterns"].add(hit["pattern"])
            # 取第一層目錄作為專案名稱
            tables[tbl]["projects"].add(hit["file"].split("/")[0])

    # 序列化前轉換 set → list
    serializable = {}
    for tbl, info in sorted(tables.items()):
        serializable[tbl] = {
            "references": info["references"],
            "ref_count": info["ref_count"],
            "patterns": sorted(info["patterns"]),
            "projects": sorted(info["projects"]),
        }

    return {
        "tables_in_code": serializable,
        "scan_metadata": {
            "projects_scanned": projects,
            "files_scanned": len(cs_files),
            "tables_found": len(serializable),
            "timestamp": datetime.now().isoformat(timespec="seconds"),
        },
    }


# ---------------------------------------------------------------------------
# CLI
# ---------------------------------------------------------------------------


def parse_args():
    parser = argparse.ArgumentParser(
        description="掃描業務專案 .cs 程式碼中的 SQL 表引用",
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
        "--projects",
        default=(
            "IP_Web.Domain.Student,IP_Web.Domain.System,"
            "IP_Web.Domain.Teacher,IP_Web.Domain.School,"
            "IP_Web.Domain.Finance,IP_Web.Domain.Evaluation,"
            "IP_Web.Domain.ReportBase,IP_Web.Domain.ReportVerification,"
            "IP_Web.Domain.Ulist,IP_Web.Domain.Manage,"
            "IP_Web.Domain.UniversityMaterial,IP_Web.Domain.Common,"
            "IP_Web.Service.System,IP_Web.Service.ReportBase,"
            "IP_Web.Service.Report,IP_Web.Service.Ulist,"
            "IP_Web.Service.Base,ImportExcel,ExportExcel,"
            "slnOpenInfo,OpenDataInputModel"
        ),
        help="逗號分隔的掃描目標專案目錄（相對於 root）",
    )
    parser.add_argument(
        "--output",
        default="scan_result.json",
        help="輸出 JSON 檔路徑（預設：scan_result.json）",
    )
    return parser.parse_args()


def main():
    args = parse_args()
    projects = [p.strip() for p in args.projects.split(",") if p.strip()]
    print(f"[INFO] 掃描根目錄：{args.root}")
    print(f"[INFO] 目標專案：{len(projects)} 個")

    result = scan_all(args.root, projects)

    with open(args.output, "w", encoding="utf-8") as f:
        json.dump(result, f, ensure_ascii=False, indent=2)

    meta = result["scan_metadata"]
    print(f"[DONE] 掃描完成")
    print(f"       檔案數：{meta['files_scanned']}")
    print(f"       偵測到表數：{meta['tables_found']}")
    print(f"       輸出：{args.output}")


if __name__ == "__main__":
    main()
