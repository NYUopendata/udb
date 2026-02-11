---
name: erd-maintain
description: |
  掃描業務專案中的 SQL 表引用，連線資料庫比對 schema，產出 Mermaid ERD 圖、
  CREATE TABLE DDL、IN_USE/UNUSED checklist。
  關鍵字：ERD, schema, mermaid, database, DBA, unused table, table audit, SQL scan
---

# erd-maintain Skill

## 用途

從**實際業務專案的 `.cs` 程式碼**中掃描 SQL 表引用（Raw SQL、LINQ、Repository 泛型、DbSet），
連線 SQL Server 取得完整 schema，比對兩者後產出以下文件：

1. **單表 Schema 文件**（Mermaid `erDiagram` + `CREATE TABLE` DDL）
2. **Checklist**（標記 `IN_USE` / `UNUSED` / `CODE_ONLY`，供 DBA 審視是否移除）
3. **ERD 聚類圖**（依 UK 欄位命名慣例推斷關聯，自動聚類產出分組 ERD）

## 前置條件

- Python 3.9+
- ODBC Driver 17 for SQL Server
- SQL Server 讀取權限（至少 `INFORMATION_SCHEMA` 與 `sys` catalog 讀取）
- 安裝依賴：`pip install -r scripts/requirements.txt`

## 執行流程

### Step 1：掃描程式碼表引用

```bash
cd .agents/skills/erd-maintain
python scripts/scan_code_tables.py \
  --root <repo_root> \
  --projects "IP_Web.Domain.Student,IP_Web.Service.System,ImportExcel,slnOpenInfo" \
  --output scan_result.json
```

掃描策略（6 種模式）：
- **(a) Raw SQL DML**：`FROM / JOIN / INTO / UPDATE / DELETE FROM` 後的表名
- **(b) Repository 泛型**：`IRepository<T>` / `IBaseRepository<T>` / `RepositoryBase<T>`
- **(c) DbSet 宣告**：`DbSet<T>` / `IDbSet<T>`（排除 EDMX 生成檔）
- **(d) LINQ from...in**：`from x in db.TABLE_NAME`
- **(e) ServiceBase 泛型**：`ServiceBase<TVM, TEntity, ...>` 的 Entity 型別參數
- **(f) DataTable.TableName**：`obj.TableName = "TABLE_NAME"`（ADO.NET Bulk Insert 模式）

**排除規則**：
- 排除 `IP_Web.DataAccess.IP/`、`IP_Web.DataAccess.Heip/`、`IP_Web.Model/` 的 auto-generated entity
- 排除 `.edmx`、`.edmx.cs`、`.Designer.cs`、T4 生成檔
- 排除 `bin/`、`obj/`、`packages/` 目錄

### Step 2：萃取資料庫 Schema

```bash
python scripts/extract_db_schema.py \
  --host <host> --port 1433 \
  --user <user> --password <password> \
  --db <db_name> \
  --output schema_result.json
```

或使用 config.json：

```bash
python scripts/extract_db_schema.py --config scripts/config.json --output schema_result.json
```

查詢內容：
- `INFORMATION_SCHEMA.TABLES` → 表與檢視清單
- `INFORMATION_SCHEMA.COLUMNS` → 欄位定義
- `sys.indexes + sys.index_columns` → PK / Unique 約束
- `sys.foreign_keys`（補充用，多數表可能沒有正式 FK）

**UK 關聯推斷**（核心邏輯）：
1. 建立 PK 登記簿：`{PK_COLUMN_NAME} → TABLE_NAME`
2. 子表非 PK 欄位名稱若匹配登記簿中的 PK 欄位名 → 推斷為隱式關聯
3. 排除共用審計欄位（`TRX_USER_KEY`、`TRX_USER_SERIAL_KEY`）
4. `_LOG` 表與主表的關聯標記為「審計關聯」

### Step 3：產出文件

```bash
python scripts/generate_erd.py \
  --scan scan_result.json \
  --schema schema_result.json \
  --db-name IP \
  --output <repo_root>/Docs/ERD
```

可選參數：
- `--include-log`：包含 `_LOG` 表（預設排除）
- `--include-views`：包含檢視（預設排除）
- `--max-cluster-size 15`：聚類上限，超過則細分

### 整合模式

```bash
python scripts/run_all.py --config scripts/config.json --root <repo_root>
```

一次執行 scan → extract → generate 全流程。

**多資料庫支援**：
- config.json 使用 `"databases"` 陣列，可配置多個資料庫
- 程式碼掃描僅執行一次（共用）
- 每個資料庫獨立萃取 schema 並產出 ERD
- 輸出目錄：`Docs/ERD/<DB_NAME>/`

範例 config.json 結構：
```json
{
  "databases": [
    {
      "name": "IP_114_PRODUCTION",
      "host": "140.125.243.100",
      "port": 1433,
      "user": "OpenInfo",
      "password": "your_password"
    },
    {
      "name": "HEIP_114_PRODUCTION",
      "host": "140.125.243.100",
      "port": 1433,
      "user": "OpenInfo",
      "password": "your_password"
    }
  ],
  "scan": { "projects": [...] },
  "filter": { ... },
  "output": { "dir": "Docs/ERD" }
}
```

向後兼容舊格式（單資料庫 `"database": {...}` 物件）。

## 輸出結構

```
Docs/ERD/{db_name}/
├── README.md                       # 總索引
├── checklist.md                    # DBA 審視用清單
├── tables/
│   ├── SYS_B_UNIVERSITY.md         # 單表 Mermaid + CREATE TABLE
│   ├── SYS_B_DEPARTMENT.md
│   └── ...
└── erd/
    ├── README.md                   # 聚類索引
    ├── cluster_1_SYS.md            # 系統管理表群 ERD
    ├── cluster_2_SBR.md            # 報表基礎表群 ERD
    └── isolated_tables.md          # 無關聯孤立表
```

## 觸發時機

- Sprint 結束時定期維護
- Schema 變更 PR 提交前
- DBA 清理計畫啟動時
- 新 Domain 模組開發啟動前（了解現有 schema）

## 注意事項

- `config.json` 含資料庫密碼，**禁止提交至版控**（已列入 `.gitignore`）
- 掃描對象為**實際業務專案**，不含 EDMX（EDMX 是 DB 鏡像，比對無意義）
- 關聯推斷基於 `_KEY` 欄位命名慣例（UK 模式），非 `sys.foreign_keys`
- `_LOG` 表預設排除以避免 ERD 膨脹，可透過 `--include-log` 開啟

## 版本歷史

### v1.1.0 (2026-02-11)

**聚類確定性改進**：
- 修正 `nx.connected_components()` 非確定性順序問題
- 修正子分組拆分時 `dict.values()` 迭代順序不穩定
- 確保相同資料庫 schema 每次生成的 cluster_id 一致
  - `components` 按（大小, 字典序）排序
  - `sub_groups` 按前綴字典序排序後迭代
- **重要**：此版本修復前產生的 cluster 檔案可能包含重複（相同表集合被分配不同 cluster_id），建議清理並重新生成

**影響**：
- 解決 PR #286 發現的 cluster 重複問題（如 cluster_91_SYS_CHART.md 與 cluster_92_SYS_CHART.md）
- 減少文件膨脹（從 204 個重複檔案 → 105 個唯一 cluster）
- 改善索引/連結一致性