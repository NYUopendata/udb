# QA 根因分析：YEAR_TYPE='N/A' 與 TRX_DATE 型別錯誤

**日期：** 2026-04-24  
**分析方式：** rubber-duck agent review（獨立推理）  
**問題觸發：** W1 財2-1/2-2/2-3 production 匯入後，YEAR_TYPE='N/A'；TRX_DATE SqlBulkCopy 型別錯誤

---

## 問題描述

執行了一系列自檢（normalize dry-run、unit tests、functional tests、acceptance SQL），但仍有以下兩個問題在 production 才被發現：

1. `YEAR_TYPE='N/A'`：三張表匯入後 YEAR_TYPE 全部為 N/A，需重匯
2. `TRX_DATE` 型別不相容：`DateTime` DataTable 欄位搭配 SqlBulkCopy 寫入 `varchar(19)` DB 欄失敗

---

## 根因分析

### 根因 1：第一道防線失效 — build/test gate 沒有真正執行

test project 在 `TRX_DATE` 型別錯誤時其實**編譯失敗**，但 solution-level build/test gate 對失敗的 test project 沒有正確回報（exit code 被忽略或 build script 沒有串接所有 project）。結果是「測試通過」的假象讓問題穿透到 production。

**直接影響：** TRX_DATE 型別錯誤在 CI 沒被擋下  
**改善方向：** build/test script 確保所有 project 編譯成功才算 pass，任何 project 編譯失敗視為整體失敗

---

### 根因 2：MSSQL SqlBulkCopy 路徑從未被端到端測試

所有 functional tests 走 `--target json`（in-memory/JSON 輸出路徑），從未實際打到 `SqlBulkCopy`。`TRX_DATE=DateTime` 傳給 `varchar(19)` 的型別不相容問題，只有在 MSSQL BCP 協議下才會爆出來。

**直接影響：** DataModel 型別錯誤在測試環境完全看不到  
**改善方向：** 補充至少一個 MSSQL container integration test（SQL Server LocalDB 或 testcontainers），覆蓋 SqlBulkCopy 完整路徑

---

### 根因 3：Filename regex 是隱性的跨元件契約，測試 fixture 偶然通過

Python normalize 工具輸出的檔名，與 CLI 端 `ReportYearType.cs` / `ReportDataSource.cs` 的 regex 推斷之間，存在一個**沒有被任何 contract test 鎖定的隱性依賴**。

具體情況：
- `ReportDomainTests` 的 fixture 檔名 `"會計處私校財2-1.normalized.xlsx"` 剛好含有 `私` 字，偶然符合 `私.*校` regex，測試通過
- 真實的 normalize 輸出（當時）沒有前綴，不含關鍵字，regex 得到 N/A
- 測試「偶然通過」的假象遮蔽了「生產環境會失敗」的事實

**直接影響：** YEAR_TYPE='N/A' 進入 production  
**改善方向（根治）：** 改由 normalize manifest 顯式傳遞 `yearType`/`dataSource`，消滅 filename regex 這條隱性路徑  
**改善方向（止血）：** 補充「normalize 前綴格式 → CLI 正確推斷」的 contract test；normalize 輸出檔名加明確前綴（已實作）

---

### 根因 4：驗收腳本只驗 numeric sum，不驗 metadata

`verify_*.py` 驗收腳本只比對資料列數與數值加總，完全沒有驗 `YEAR_TYPE`、`DATA_SOURCE`、`TRX_DATE` 格式等 metadata 欄位。即使 `YEAR_TYPE='N/A'` 也會通過驗收。

**直接影響：** YEAR_TYPE='N/A' 通過驗收關卡，未被即時發現  
**改善方向：** 在 `verify_*.py` 補充 metadata 斷言，例如：
```python
assert all(r['YEAR_TYPE'] != 'N/A' for r in rows if 'YEAR_TYPE' in columns)
assert all(r['DATA_SOURCE'] == 'ACCOUNTING' for r in rows)
assert all(re.match(r'\d{4}/\d{2}/\d{2}', r['TRX_DATE']) for r in rows)
```

---

### 根因 5（深層）：沒有 pre-import schema preflight

匯入前沒有任何機制驗「即將寫入的 metadata 是否符合 DB schema 業務規則」。例如：此表有 YEAR_TYPE 欄位，但推斷值是 N/A → 應拒絕匯入。

**直接影響：** 資料帶著錯誤 metadata 被寫入，後來才發現需重匯  
**改善方向：** 在 CLI commit stage 前加 preflight gate；若 `YEAR_TYPE='N/A'` 且該表不允許 N/A，直接 fail 並輸出可讀錯誤訊息

---

## 改善建議優先序

| 優先 | 改善項目 | 成本 | 狀態 |
|------|----------|------|------|
| 🔴 高 | `verify_*.py` 補 YEAR_TYPE/DATA_SOURCE/TRX_DATE 驗證 | 低 | 待實作 |
| 🔴 高 | CLI fail-fast：N/A 不允許時拒絕匯入 | 低 | 待實作 |
| 🟡 中 | normalize 輸出檔名加明確前綴（避免 regex 誤判） | 低 | ✅ 已完成（`78ddef475`） |
| 🟡 中 | 補充 normalize → CLI filename regex 的 contract test | 低 | ✅ 已完成（`f686bede8`） |
| 🟡 中 | 補 MSSQL container integration test（SqlBulkCopy 路徑） | 中 | 待實作 |
| 🟢 低 | 改由 manifest 顯式傳遞 yearType/dataSource（根治） | 高 | 待評估 |
| 🟢 低 | build/test gate 確保所有 project 編譯成功 | 低 | 待實作 |

---

## 附記：各表 ACTIVE 值不一致問題

分析過程中還發現：各表 ACTIVE 合法值不統一（`Y`/`N`/`T`/`E`），沒有 contract 文件說明每張表的業務語意。`ACCOUNTING_FINANCIAL_SITUATION` 使用 `ACTIVE='T'` 代表有效，是 legacy 設計，曾在 code review 中被誤判為錯誤。

**改善方向：** 在 contracts YAML 或文件中明確標註每張表的 ACTIVE 合法值與語意。

---

*分析來源：rubber-duck agent independent review，2026-04-24*
