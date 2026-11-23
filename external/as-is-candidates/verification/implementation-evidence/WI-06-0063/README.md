# WI-06-0063 檢核回覆與表冊設定建立的 SQL 存取責任整理

## 前輪對帳

- WI-06-0062 的提交為 `9968ab661b9efcca9a4e17da2d1d600dacd68e45`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `20832fd37`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 本輪變更

修正 `SqlReportRepository` 的 5 項與 `SqlReportConfigCreationRepository` 的 4 項 CSR003，業務行為不變。

**檢核回覆（`SqlReportRepository`）**

- 刪除 `Command` 與 `AddActor`。期別、學校、檢核與操作者參數，改在回覆寫入、稽核、學校版本鎖定、檢核讀取各自的命令內綁定。
- `ReadWritePolicy`、`SchoolRevision`、`ReadCheck` 改為沿用呼叫端交易的 instance 方法。
- 原本「先鎖學校、再鎖檢核」的順序不變。

**表冊設定建立（`SqlReportConfigCreationRepository`）**

- 刪除 `Bind` 與 `Identity`。既有設定查詢、新增、稽核、回執改在各自的命令內綁定參數。
- `ReadReceipt` 改為 instance 方法。
- 回執 PayloadHash 原本由匿名物件產生，改為具名 record `ConfigPayload`。屬性名稱與順序保持原樣，既有回執的雜湊不受影響。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| Infrastructure CSR 分析（opt-in） | 這兩個檔都是 0 項。全專案從 28 項降到 19 項，仍為 FAIL | infra-analyzers-after-report.log、remaining-infrastructure-after-report.json |
| Verification.Sql.slnx 建置 | PASS | report-build.log |
| 隔離 SQL 容器（guard 核對目標）：回覆 repository、legacy 回覆、表冊設定建立、更新、HTTP、截止關閉、檢核讀取、全校進度、期程 | PASS | report-sql-runner.py、report-sql.log |
| Verification.slnx 建置與測試 | PASS | report-unit-tests.log |

### 實際驗到的業務情境

**檢核回覆**

- 回覆保留歷史，檢核、學校核章需求版本與稽核一起原子前進。
- 重送回傳原回執，即使之後已有新的成功回覆。
- 同一 requestId 改送不同內容時拒絕，而且在 ETag 檢查之前就拒絕。
- 不同身分不能重用他人回執。
- 用同一個舊 ETag 並行寫入時，只有一筆成功。
- 相同請求並行送出時只提交一次。
- 最後一步失敗時全部回滾，重試只提交一次。
- 資料版本變更不會被目前的 ETag 掩蓋。
- 回執過期後，仍須通過目前版本的檢查。

**表冊設定建立**

- 建立時寫入真實稽核中繼資料，不會因此把任何學校標記為完成。
- 並行建立重複設定時，設定、稽核、回執各只有一筆。
- 同一期程的設定 ID 或表冊重複時回報衝突；另一期程可以使用同一表冊。
- 期程缺失、已逾期，或仍有未綁定的檢核時，都不會建立設定。
- 期程開始前可設定，但不會開放學校作業。
- 最後一步失敗時全部回滾，原請求可以重試。
- 回執過期不會繞過唯一性，也不會重複建立。
- 同一 requestId 換目標視為重用；其他操作者拿不到這份回執。
- 設定關閉後，原回執不變，GET 回傳目前的中繼資料。

## 環境限制

`SchemaMigrationTests` 與 `StageMigrationTests` 需要空的 schema。共用的隔離庫中有非本輪擁有的資料，因此本輪沒有執行，也沒有刪除任何資料。

## 未宣稱

- 不宣稱完整 Infrastructure CSR 通過，仍餘 19 項。
- 不宣稱 SQL 測試的 CTR 通過。
- 不宣稱 WI-06 已驗收。
- 本輪未接正式資料，也未接 IdentityServer。
