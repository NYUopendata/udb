# 學3-7（境外學位生數-按國別及年級別分）Pilot 特殊情境分析與改善建議

文件中繼資料：
- 版本：1.0.0
- 狀態：正式記錄（供後續改善與作業標準化）
- 更新日期：2026-06-10
- 適用範圍：`student-stat-foreign-student-statistics`（學3-7）

## 1. Pilot 目標與背景

本次 pilot 針對單一學校（`UNIVERSITY_KEY=0000000CEA79`）執行學3-7修正檔重匯，要求如下：
- 舊資料由 `ACTIVE='Y'` 轉為 `S`
- 匯入修正檔
- 不可影響目標範圍外資料

## 2. 特殊情境與根因

### 2.1 前台顯示合計為 0（非 raw data 錯誤）

根因為匯入 pipeline 的 `PrepareWrite` 預設寫入 `ACTIVE='N'`。  
若前台查詢條件固定取 `ACTIVE='Y'`，會出現「資料已匯入但前台合計為 0」的現象。

### 2.2 CLI 與 legacy 行為不一致（已修補）

學3-7 migration importer 原先未持久化 `ForeignTotal`（男/女），只寫四種身份別男/女。  
此行為與 legacy `FrmStatForeignStudentStatistics` 不一致，造成匯入展開與報表語意落差。

已修補後，學3-7展開改為：
- 每筆來源列 `1:10`（含 `ForeignTotal` 男/女）
- 224 筆來源列應對應 `preparedRowCount=2240`

## 3. Pilot 觀察到的作業風險

1. **批次狀態切換風險**：若未經審批直接 `N->Y`，會繞過既有人工審核流程。  
2. **版本錯用風險**：若使用修補前 binary，`preparedRowCount` 會落在舊值（1792）而非 2240。  
3. **批次誤操作風險**：未鎖定 `TRX_DATE` 執行狀態更新，可能誤改其他批次。  
4. **可追溯性風險**：若只保留口頭紀錄，無法在下次重作時快速複核當時條件。

## 4. 已完成的工程修補（程式層）

本次已完成以下實作與測試對齊：
- 學3-7補齊 `ForeignTotal` 男/女持久化
- 單元測試更新（by-grade row expansion 8 -> 10）
- 整合測試更新（aggregate prepared rows 31 -> 33）
- acceptance bootstrap SQL syntax 測試補強（foreign slice）

## 5. 作業治理決議（流程層）

本次確認的治理規則如下：
- **重匯後 `ACTIVE='N'` 不由代理自動轉 `Y`**
- `N->Y` 必須保留給人工/審批作業

此規則適用於學3-7與同類風險場景（涉及公開面資料啟用切換）。

## 6. 下次執行建議 SOP（精簡版）

1. Normalize 原始統計處 sheet。  
2. Dry-run 驗證：
   - `sourceRowCount` 是否符合來源筆數
   - `preparedRowCount` 是否符合預期（學3-7應為 2240）  
3. 匯入 MSSQL（保持 `ACTIVE='N'`）。  
4. 做不變性檢核（目標外筆數不得變動）。  
5. 產出待審批證據（批次 `TRX_DATE`、筆數、identity/gender 分布）。  
6. 經人工審批後才執行 `N->Y`。

## 7. 建議新增的防呆機制（下一步改善方向）

1. **CLI 顯式提醒**：當 target=mssql 且 `ACTIVE='N'` 時，輸出「需人工審批後啟用」警示。  
2. **批次保護 SQL 模板化**：固定要求 `TRX_DATE + UNIVERSITY_KEY + RPT_MST_KEY + DATA_TYPE + GRADE條件` 五重鎖定。  
3. **驗收關卡固定化**：將 `preparedRowCount`、`ForeignTotal` 覆核、目標外不變性加入 closeout checklist。  
4. **審批單連結**：將 `N->Y` SQL 與審批單編號綁定，避免無審批直接執行。

## 8. 參考證據（本次 pilot）

- 重匯 dry-run 結果：
  - `/tmp/ipweb-foreign37-run/artifacts/reimport-20260610-dryrun.stdout.json`
- 重匯 mssql 結果：
  - `/tmp/ipweb-foreign37-run/artifacts/reimport-20260610-mssql.stdout.json`
- 修正檔 normalized：
  - `/home/cys/.copilot/session-state/81229699-1c18-4fec-b681-c0a66a6c9d5d/files/foreign37-reimport/normalized/統計處-學生類-學3-7-境外學位生數-按國別及年級別分-學3-7修正後1037-student-stat-foreign-student-statistics-by-grade-07a517abf318.normalized.xlsx`

