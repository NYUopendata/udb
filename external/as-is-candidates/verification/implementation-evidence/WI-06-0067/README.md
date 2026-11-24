# WI-06-0067 移除原型 API 入口，持久化只保留舊表路徑

## 前輪對帳

- WI-06-0066 的提交為 `306fe21c824eb64328c609051ebe9f9aeda5233a`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `14c91bfb6`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 使用者裁定（2026-11-24）

- 使用者發現 API 同時有兩條入口：原型 `Mode=IsolatedSql`（`verification` schema 的 25 張新表），以及舊表補強 `Mode=LegacyConsolidatedSql`。使用者表示「你做了雙入口……，我不要這樣」。
- 執行方式：先在本輪拆掉雙入口；之後各能力逐一搬到舊表路徑，並在同一輪刪除對應的原型程式。使用者回覆「可以」。
- 已核定但另排一輪的方向 B：正式部署的連線由環境變數或容器注入；本機隔離模式維持寫死的防護。

## 變更

**API 註冊**

- 涉及 `PersistenceRegistration`、`BatchOperationRegistration`、`BatchExecutionRegistration`、`ReminderRegistration`、`UnlockGrantRegistration`、`SignatureEvidenceRegistration`、`SignatureUploadRegistration`。
- `Mode` 只接受 `Unconfigured`（預設）與 `LegacyConsolidatedSql`。設定為 `IsolatedSql` 時，啟動驗證會拒絕。
- 產品程式已沒有任何地方建立 `IsolatedSqlDatabase`。
- 已接上舊表路徑的能力：表冊設定 GET、Close、Create、PATCH，建立目錄，以及學校檢核 GET。
- 其他能力一律註冊為不可用，API 回 503，不會寫入：期程、設定清單、進度、摘要、檢核回覆歷史、學校檢核寫入、檢核清單、初始化、適用表冊異動、核章證據、上傳、刪檔、歷史、解鎖、催辦、批次受理、清單與執行。
- 批次 worker 啟用時只會記錄「discovery unavailable」警告，不會推斷完成或寫入。

**測試**

- `IP.Verification.HttpProcessHarness` 專案整個移除，它是以原型模式啟動 API 的子程序 harness。
  - `Sql.Tests` 對它的專案參考與複製 target 一併移除。
- 經由 API（含子程序 host）以原型模式啟動的 SQL 測試，共 143 個方法：
  - 23 個檔案整檔移除。
  - 7 個檔案只移除相關方法，以及只服務這些方法的 host 與輔助程式。
  - 移除前，原碼、SHA-256 與移除清單已保存於 `test-problem-sources/WI-06-0067/manifest.json`。
  - 這份原碼是之後搬移到舊表路徑時，業務情境的對照來源。
- `BatchAdmissionApiTests` 使用替身 repository 驗證 API 行為。它的設定原本指向原型模式，現在改為單一路徑，測試判準不變。原碼已保存。
- 原型 Infrastructure 的直接 SQL 測試（不經 API）暫時保留，作為搬移時的行為參考。

**文件**

- `contracts/legacy-consolidated-runtime.md` 新增「單一持久化路徑」一節。
- README 標明原型 IsolatedSql 描述只是歷史紀錄。

## 執行中發現並處理的環境問題

- 第一次辨識失效測試時，`BatchHostSqlTests` 先建立故障 trigger `verification.wi09_host_fault`，再於 `try` 之外啟動 API。
- API 因原型入口已移除而啟動失敗，`finally` 沒有執行，trigger 殘留在原型庫，導致後續 207 例出現 schema drift。
- 這個 trigger 由本輪的測試執行產生。核對其定義相符後已刪除，漂移檢查恢復通過（fixture-trigger-cleanup.json）。
- 發生問題的測試已隨原型 API 入口一起移除。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 移除前辨識：以原型模式啟動 API 的失效案例 | 全部失敗原因皆為啟動驗證拒絕 IsolatedSql，或子程序 host 無法啟動 | api-bound-sql-identify.log、failed-by-cause.json、removal-plan.json |
| Verification.slnx 建置與 API 測試 | PASS | unit-tests.log |
| Verification.Sql.slnx 建置 | PASS | 本輪建置 |
| 舊表路徑 LegacyConsolidated SQL/HTTP（guarded runner） | PASS | consolidated-sql.log |
| 原型直接 SQL 測試（排除 migration 與舊表；不經 API） | PASS | prototype-sql-runner.py、prototype-sql.log |
| 拋棄式空庫 migration 測試，通過後刪庫 | PASS 151／151，已刪庫 | empty-migration-sql.log |

## 未宣稱

- 雙入口已從 API 移除，但多數能力尚未搬到舊表路徑，目前不能使用。
- 不宣稱 WI-06 已驗收。
- 下一步是第一個搬移能力：學校檢核回覆／撤回寫入 RESULT、RESULT_LOG 與 FORM_UNIVERSITY（A01／A02），並在同一輪刪除對應的原型程式。
