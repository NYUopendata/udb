# 災難復原計劃 - RTO/RPO 規劃文件

## 文件資訊
- **建立日期**: 2026-01-12
- **負責單位**: 資訊部門
- **最後更新**: 2026-01-12
- **版本**: 1.0

---

## 一、RTO/RPO 定義

### RTO (Recovery Time Objective - 復原時間目標)
系統從故障到完全恢復運作的最長可接受時間。

### RPO (Recovery Point Objective - 復原點目標)
可接受的資料遺失時間範圍，即最後一次備份到系統故障之間的時間。

---

## 二、系統分級與 RTO/RPO 目標

### 🔴 關鍵系統 (Tier 1)

| 系統名稱 | 資料庫 | RTO | RPO | 優先級 | 備份頻率 |
|---------|--------|-----|-----|--------|---------|
| IP 正式系統 (114學年) | IP_114_PRODUCTION | 4小時 | 1小時 | P1 | 每小時差異備份 + 每日完整備份 |
| HEIP 正式系統 (114學年) | HEIP_114_PRODUCTION | 4小時 | 1小時 | P1 | 每小時差異備份 + 每日完整備份 |

**業務影響**: 影響全校教務、學務系統運作，影響範圍廣泛。

### 🟡 重要系統 (Tier 2)

| 系統名稱 | 資料庫 | RTO | RPO | 優先級 | 備份頻率 |
|---------|--------|-----|-----|--------|---------|
| IP 正式系統 (113學年) | IP_113_PRODUCTION | 8小時 | 4小時 | P2 | 每4小時差異備份 + 每日完整備份 |
| HEIP 正式系統 (113學年) | HEIP_113_PRODUCTION | 8小時 | 4小時 | P2 | 每4小時差異備份 + 每日完整備份 |

**業務影響**: 歷史資料查詢，影響報表產出。

### 🟢 一般系統 (Tier 3)

| 系統名稱 | 資料庫 | RTO | RPO | 優先級 | 備份頻率 |
|---------|--------|-----|-----|--------|---------|
| 測試環境 | 各測試資料庫 | 24小時 | 24小時 | P3 | 每週完整備份 |

---

## 三、復原程序 SOP

### 3.1 緊急聯絡清單

| 角色 | 姓名 | 聯絡電話 | Email | 責任範圍 |
|------|------|---------|-------|---------|
| 系統管理員 | loyc | xxx-xxxx | loyc@xxx | 系統復原、備份還原 |
| DBA | dba | xxx-xxxx | dba@xxx | 資料庫管理、效能調校 |
| 主管 | xxx | xxx-xxxx | xxx@xxx | 決策、對外溝通 |

### 3.2 故障通報流程

```
發現故障 → 評估影響範圍 → 啟動應變小組 → 執行復原程序 → 驗證系統 → 恢復服務
    ↓
 通知相關人員
```

### 3.3 復原執行步驟

#### Step 1: 評估與準備 (目標: 15分鐘內)
```powershell
# 1. 確認故障範圍
# 2. 確認最新可用備份
# 3. 通知相關人員
# 4. 準備復原環境
```

#### Step 2: 資料庫還原 (目標: 依 RTO 要求)
```sql
-- 還原完整備份
RESTORE DATABASE [IP_114_PRODUCTION] 
FROM DISK = N'F:\Backup\IP_114_PRODUCTION_Full_YYYYMMDD.bak'
WITH NORECOVERY, REPLACE, STATS = 10;

-- 還原差異備份
RESTORE DATABASE [IP_114_PRODUCTION] 
FROM DISK = N'F:\Backup\IP_114_PRODUCTION_Diff_YYYYMMDD_HHMM.bak'
WITH NORECOVERY, STATS = 10;

-- 還原交易記錄備份（如有）
RESTORE LOG [IP_114_PRODUCTION] 
FROM DISK = N'F:\Backup\IP_114_PRODUCTION_Log_YYYYMMDD_HHMM.trn'
WITH RECOVERY, STATS = 10;
```

#### Step 3: 系統驗證 (目標: 30分鐘內)
```sql
-- 1. 檢查資料庫狀態
SELECT name, state_desc, recovery_model_desc 
FROM sys.databases 
WHERE name LIKE '%PRODUCTION%';

-- 2. 檢查資料完整性
DBCC CHECKDB([IP_114_PRODUCTION]) WITH NO_INFOMSGS;

-- 3. 驗證關鍵資料表
SELECT COUNT(*) FROM SYS_B_USER;
SELECT MAX(TRX_DATE) AS 最後異動時間 FROM [關鍵資料表];

-- 4. 檢查使用者連線
SELECT * FROM sys.dm_exec_sessions WHERE database_id = DB_ID('IP_114_PRODUCTION');
```

#### Step 4: 服務恢復
```powershell
# 1. 重啟應用程式服務
# 2. 測試關鍵功能
# 3. 監控系統效能
# 4. 通知用戶服務恢復
```

#### Step 5: 事後檢討
- 記錄實際復原時間
- 分析故障原因
- 更新復原程序
- 產出事件報告

---

## 四、定期演練計劃

### 4.1 演練頻率

| 系統等級 | 演練頻率 | 演練類型 | 負責人 |
|---------|---------|---------|--------|
| Tier 1 | 每季一次 | 完整還原演練 | loyc/dba |
| Tier 2 | 每半年一次 | 完整還原演練 | loyc/dba |
| Tier 3 | 每年一次 | 備份驗證 | loyc |

### 4.2 演練檢查清單

- [ ] 確認備份檔案可存取
- [ ] 執行完整還原到測試環境
- [ ] 驗證資料完整性
- [ ] 測試應用程式連線
- [ ] 記錄實際還原時間
- [ ] 比對 RTO 目標
- [ ] 更新文件與程序
- [ ] 產出演練報告

### 4.3 演練記錄

| 演練日期 | 資料庫 | 執行人員 | 實際RTO | 目標RTO | 狀態 | 備註 |
|---------|--------|---------|---------|---------|------|------|
| 2025-11-04 | IP_114_PRODUCTION | loyc | 11分鐘 | 4小時 | ✅ 通過 | 使用 IP_113 備份 |
| 2025-11-04 | HEIP_114_PRODUCTION | loyc | 7分鐘 | 4小時 | ✅ 通過 | 使用 HEIP_113 備份 |
| 2024-10-22 | IP_113_PRODUCTION | dba | 17分鐘 | 8小時 | ✅ 通過 | 使用 IP_112 備份 |
| 2024-10-22 | HEIP_113_PRODUCTION | dba | 5分鐘 | 8小時 | ✅ 通過 | 使用 HEIP_112 備份 |

---

## 五、備份策略

### 5.1 備份排程

#### 關鍵系統 (114 學年度)
```
每日 02:00  - 完整備份 (Full Backup)
每小時 :15  - 差異備份 (Differential Backup)
每 15 分鐘  - 交易記錄備份 (Transaction Log Backup) [可選]
```

#### 重要系統 (113 學年度)
```
每日 03:00  - 完整備份 (Full Backup)
每 4 小時   - 差異備份 (Differential Backup)
```

### 5.2 備份保留政策

| 備份類型 | 保留期限 | 儲存位置 | 備註 |
|---------|---------|---------|------|
| 完整備份 | 30天 | F:\Backup\ | 本機儲存 |
| 差異備份 | 7天 | F:\Backup\ | 本機儲存 |
| 交易記錄 | 3天 | F:\Backup\ | 本機儲存 |
| 月備份 | 12個月 | 異地備份 | 每月第一個完整備份 |
| 年備份 | 7年 | 異地備份 | 每年第一個完整備份 |

### 5.3 備份驗證

```sql
-- 每日自動驗證備份完整性
RESTORE VERIFYONLY 
FROM DISK = N'F:\Backup\[DatabaseName]_Full_[Date].bak'
WITH CHECKSUM;
```

---

## 六、監控與告警

### 6.1 監控項目

| 監控項目 | 檢查頻率 | 告警條件 | 處理動作 |
|---------|---------|---------|---------|
| 備份成功率 | 每小時 | 備份失敗 | 立即通知 DBA |
| 備份檔案大小 | 每日 | 異常變化 (±30%) | 檢查資料變化 |
| 磁碟空間 | 每小時 | <20% 可用空間 | 清理舊備份 |
| 資料庫狀態 | 每 5 分鐘 | 非 ONLINE 狀態 | 啟動應變程序 |
| 最後備份時間 | 每小時 | 超過 RTO 一半 | 檢查備份排程 |

### 6.2 監控 SQL 查詢

```sql
-- 檢查最近備份狀態
SELECT 
    d.name AS [資料庫名稱],
    MAX(b.backup_finish_date) AS [最後備份時間],
    DATEDIFF(HOUR, MAX(b.backup_finish_date), GETDATE()) AS [距今小時數],
    CASE b.type
        WHEN 'D' THEN '完整備份'
        WHEN 'I' THEN '差異備份'
        WHEN 'L' THEN '記錄備份'
    END AS [備份類型]
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset b ON d.name = b.database_name
WHERE d.name LIKE '%PRODUCTION%'
GROUP BY d.name, b.type
ORDER BY d.name, MAX(b.backup_finish_date) DESC;

-- 檢查備份失敗記錄
SELECT TOP 10
    bs.database_name,
    bs.backup_start_date,
    bs.backup_finish_date,
    DATEDIFF(MINUTE, bs.backup_start_date, bs.backup_finish_date) AS [備份時長_分鐘],
    bs.backup_size / 1024 / 1024 AS [備份大小_MB],
    bmf.physical_device_name
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bs.database_name LIKE '%PRODUCTION%'
ORDER BY bs.backup_start_date DESC;
```

---

## 七、風險評估與改善建議

### 7.1 目前風險

| 風險項目 | 風險等級 | 影響 | 改善建議 |
|---------|---------|------|---------|
| 單點備份儲存 | 🔴 高 | 備份儲存裝置故障將無法復原 | 建立異地備份機制 |
| 缺乏自動化監控 | 🟡 中 | 可能延遲發現備份失敗 | 建立監控告警系統 |
| 演練頻率偏低 | 🟡 中 | 實際復原時可能遇到問題 | 增加演練頻率 |
| 文件更新不及時 | 🟢 低 | 復原程序可能過時 | 建立文件審查機制 |

### 7.2 改善計劃

#### Q1 2026
- [ ] 建立異地備份機制
- [ ] 設定自動化監控告警
- [ ] 完成 Tier 1 系統演練

#### Q2 2026
- [ ] 實施交易記錄備份（降低 RPO）
- [ ] 建立備份壓縮機制
- [ ] 完成 Tier 2 系統演練

#### Q3 2026
- [ ] 評估 Always On 可用性群組
- [ ] 建立災難復原網站
- [ ] 完成全系統演練

#### Q4 2026
- [ ] 審查並更新 RTO/RPO 目標
- [ ] 產出年度演練報告
- [ ] 規劃次年度改善項目

---

## 八、附錄

### 附錄 A: SQL Server 復原模式說明

| 復原模式 | 優點 | 缺點 | 適用情境 |
|---------|------|------|---------|
| Simple | 維護簡單，不需要記錄備份 | 只能還原到最後一次備份 | 測試環境 |
| Full | 可以還原到任意時間點 | 需要定期備份交易記錄 | 正式環境 |
| Bulk-logged | 大量作業效能較佳 | 某些操作無法時間點還原 | ETL 作業 |

### 附錄 B: 常用復原指令

```sql
-- 查詢資料庫復原模式
SELECT name, recovery_model_desc 
FROM sys.databases 
WHERE name LIKE '%PRODUCTION%';

-- 變更復原模式
ALTER DATABASE [IP_114_PRODUCTION] SET RECOVERY FULL;

-- 檢查備份檔案內容
RESTORE FILELISTONLY 
FROM DISK = N'F:\Backup\IP_114_PRODUCTION_Full_20260112.bak';

-- 檢查備份標頭資訊
RESTORE HEADERONLY 
FROM DISK = N'F:\Backup\IP_114_PRODUCTION_Full_20260112.bak';
```

### 附錄 C: PowerShell 自動化腳本

```powershell
# 備份驗證腳本
$backupPath = "F:\Backup"
$databases = @("IP_114_PRODUCTION", "HEIP_114_PRODUCTION")

foreach ($db in $databases) {
    $latestBackup = Get-ChildItem $backupPath -Filter "$db*.bak" | 
                    Sort-Object LastWriteTime -Descending | 
                    Select-Object -First 1
    
    if ($latestBackup) {
        Write-Host "驗證備份: $($latestBackup.FullName)"
        # 執行 RESTORE VERIFYONLY
    }
}
```

---

## 文件維護記錄

| 版本 | 日期 | 修改者 | 修改內容 |
|------|------|--------|---------|
| 1.0 | 2026-01-12 | System | 初始版本建立 |

---

## 核准簽署

| 角色 | 姓名 | 簽名 | 日期 |
|------|------|------|------|
| 撰寫者 | | | |
| 審核者 | | | |
| 核准者 | | | |
