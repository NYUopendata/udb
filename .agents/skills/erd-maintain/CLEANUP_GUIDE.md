# ERD Cluster 重複檔案清理與重新生成指南

## 問題說明

由於 v1.0 版本的 `generate_erd.py` 中聚類分配邏輯非確定性，導致：
- 同一表集合在不同執行時被分配到不同的 cluster_id
- HEIP_114_PRODUCTION 產生了 **204 個 cluster 檔案**，其中包含 **98 組重複**
- 範例：`cluster_91_SYS_CHART.md` 與 `cluster_92_SYS_CHART.md` 內容相同，僅 cluster_id 和時間戳不同

**影響**：
- 文件膨脹（實際應為 105 個唯一 cluster）
- 索引/連結混亂
- README 統計不準確

## 解決方案

### Step 1：清理現有重複檔案

```powershell
# 備份現有 ERD（可選）
Copy-Item "Docs\ERD\HEIP_114_PRODUCTION\erd" "Docs\ERD\HEIP_114_PRODUCTION\erd.backup_$(Get-Date -Format 'yyyyMMdd_HHmmss')" -Recurse

# 刪除所有 cluster 檔案（保留 isolated_tables.md）
Remove-Item "Docs\ERD\HEIP_114_PRODUCTION\erd\cluster_*.md" -Force
```

### Step 2：重新生成 ERD（使用 v1.1.0+）

確保已拉取最新的 `feat/erd-maintain-skill` 分支：

```bash
git pull origin feat/erd-maintain-skill
```

執行生成器（需要資料庫連線）：

**選項 A：使用 config.json（推薦）**

1. 創建或更新 `.agents/skills/erd-maintain/scripts/config.json`：

```json
{
  "databases": [
    {
      "name": "HEIP_114_PRODUCTION",
      "host": "140.125.243.100",
      "port": 1433,
      "user": "OpenInfo",
      "password": "your_password_here"
    }
  ],
  "scan": {
    "projects": [
      "IP_Web.Service.*",
      "IP_Web.Domain.*",
      "ImportExcel*/",
      "ExportExcel*/"
    ]
  },
  "output": {
    "dir": "Docs/ERD"
  }
}
```

2. 執行完整流程：

```bash
cd .agents/skills/erd-maintain
python scripts/run_all.py --config scripts/config.json --root ../../../
```

**選項 B：分步執行**

```bash
cd .agents/skills/erd-maintain

# 1. 掃描程式碼
python scripts/scan_code.py --root ../../../ --output scan_result.json

# 2. 萃取 DB schema
python scripts/extract_db_schema.py \
  --host 140.125.243.100 \
  --port 1433 \
  --user OpenInfo \
  --password your_password_here \
  --db HEIP_114_PRODUCTION \
  --output schema_result.json

# 3. 產出 ERD
python scripts/generate_erd.py \
  --scan scan_result.json \
  --schema schema_result.json \
  --db-name HEIP_114_PRODUCTION \
  --output ../../../Docs/ERD
```

### Step 3：驗證結果

```powershell
# 檢查 cluster 檔案數量
$clusterCount = (Get-ChildItem "Docs\ERD\HEIP_114_PRODUCTION\erd\cluster_*.md").Count
Write-Host "Total cluster files: $clusterCount"

# 計算不重複的 cluster ID
$uniqueIds = Get-ChildItem "Docs\ERD\HEIP_114_PRODUCTION\erd\cluster_*.md" |
  ForEach-Object { if ($_.Name -match 'cluster_(\d+)_') { [int]$matches[1] } } |
  Sort-Object -Unique |
  Measure-Object |
  Select-Object -ExpandProperty Count
Write-Host "Unique cluster IDs: $uniqueIds"

# 檢查是否有重複的前綴
$dupes = Get-ChildItem "Docs\ERD\HEIP_114_PRODUCTION\erd\cluster_*.md" |
  ForEach-Object { $_.Name -replace 'cluster_\d+_', 'cluster_X_' } |
  Group-Object |
  Where-Object { $_.Count -gt 1 }

if ($dupes.Count -eq 0) {
    Write-Host "✅ No duplicates found!"
} else {
    Write-Host "❌ Found $($dupes.Count) duplicate prefixes"
    $dupes | Select-Object Name, Count
}
```

**預期結果**：
- 總檔案數 = 不重複 cluster ID 數（應為 105 左右）
- 無重複的前綴

### Step 4：更新文件

檢查並更新 `Docs/ERD/HEIP_114_PRODUCTION/README.md`：

```markdown
| 項目 | 數量 |
|------|------|
| DB 表數 | 602 |
| ERD 聚類 | 105 |  <!-- 確認此數字與實際 cluster ID 數一致 -->
```

### Step 5：提交更新

```bash
git add Docs/ERD/HEIP_114_PRODUCTION/
git commit -m "chore(erd): Regenerate HEIP_114_PRODUCTION clusters with deterministic assignment

- Removed 98 duplicate cluster files (204 → 105 unique)
- Cluster IDs now stable across regenerations
- Fixes indexing and linking issues"
git push origin feat/erd-maintain-skill
```

## 技術細節：v1.1.0 改進

### 修正的非確定性問題

1. **nx.connected_components() 順序**：
   ```python
   # v1.0 (非確定性)
   components = list(nx.connected_components(graph))
   
   # v1.1.0 (確定性)
   components = [sorted(comp, key=str.upper) for comp in components]
   components.sort(key=lambda c: (len(c), sorted(c, key=str.upper)), reverse=True)
   ```

2. **dict.values() 迭代順序**：
   ```python
   # v1.0 (非確定性)
   for sub_tables in sub_groups.values():
       final_clusters.append(sorted(sub_tables))
   
   # v1.1.0 (確定性)
   for prefix in sorted(sub_groups.keys(), key=str.upper):
       sub_tables = sorted(sub_groups[prefix], key=str.upper)
       final_clusters.append(sub_tables)
   ```

### 確定性保證

- 相同的資料庫 schema → 相同的 cluster_id 分配
- 表名大小寫不影響排序（統一使用 `str.upper()`）
- 可重現的輸出，便於版本控制與 code review

## 常見問題

### Q1: 為什麼有 204 個檔案但只有 105 個 cluster ID？

A: 生成器被執行了兩次（10:18:21 AM 與 10:28:51 AM），每次因非確定性產生不同的 cluster_id，導致相同表集合產生多個檔案。

### Q2: 我需要清理 IP_114_PRODUCTION 嗎？

A: 檢查是否有重複檔案：

```powershell
$dupes = Get-ChildItem "Docs\ERD\IP_114_PRODUCTION\erd\cluster_*.md" |
  ForEach-Object { $_.Name -replace 'cluster_\d+_', 'cluster_X_' } |
  Group-Object |
  Where-Object { $_.Count -gt 1 }
Write-Host "Duplicate prefixes: $($dupes.Count)"
```

如果有重複，按照相同步驟清理並重新生成。

### Q3: 我沒有資料庫連線怎麼辦？

A: 請聯繫有權限的人員執行重新生成，或使用現有的 `schema_result.json`（如果可用）。

### Q4: 重新生成會影響單表文件嗎？

A: 不會。`tables/` 目錄下的單表文件不受影響，僅 `erd/cluster_*.md` 需要重新生成。

## 相關資源

- PR #286: 初始 ERD 維護技能實作
- Commit 79a08f1f6: 聚類確定性修復
- `.agents/skills/erd-maintain/SKILL.md`: 完整技能文件
