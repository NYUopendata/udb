# WI-06-0073 核章整組提交與 HTTP 上傳搬到舊表路徑

## 前輪對帳

- WI-06-0072 的提交為 `9a2d523a7d14eeea306f68119f6b74afab501aed`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `b0fdd3583`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 交付

**Schema：`legacy-signature-submission.sql`，以升版腳本套用，可重複執行**

- SIGNATURE_LOG 新增 `SIGNATURE_ATTEMPT_KEY`（唯一，用於重送）與 `SIGNATURE_AFTER_VERSION`（回執的 ETag）。
- 先封存再降級：兩欄的值逐列封存並核對一致後才移除，升版時還原。
- 依賴防護：
  - signature-submission 仍套用時，不能先降級 signature-upload。
  - signature-upload 仍套用時，不能先降級 result-response。

**程式**

- `LegacyConsolidatedSignatureSubmissionRepository`（`ISignatureSubmissionRepository`）：
  - 以舊表總表快照判斷資格，提交時對 SIGNATURE 加排他鎖。
  - 依舊系統的上傳慣例，在同一交易內寫 SYS_B_FILE、SIGNATURE、SIGNATURE_LOG。
  - 寫入前在交易內讀回每個檔並驗證大小與雜湊；最後再驗權並核對截止時間。
- DI：`SignatureUploadRuntime` 在單一路徑上，接上舊表的 request journal、journal 與提交元件。
- 新增 `SignatureSubmissionCommitStatus.InvalidRequest`，API 回 400：
  - 情況：檔名無法原樣存進舊欄 `FILE_NAME varchar(150)`。
  - 處理：拒絕上傳，不改字。

**原型對應程式本輪未刪除（依方案 1）**

原型的上傳 journal、提交與總表讀取元件，目前只剩原型測試使用。但原型提交測試檔中的 `SignatureFixture`，被約 18 個尚未搬移的原型測試檔用來建立核章狀態，包括解鎖、資料來源補正、歷史與刪檔。所以這些原型程式留到刪檔、歷史、解鎖搬移時一起刪除。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表路徑 SQL/HTTP（guarded runner，93 例，新增 7 例 HTTP 上傳） | PASS | consolidated-sql.log |
| 帶資料的三層降級與還原（5 筆提交連結、19 筆 attempt、13 筆結果增強） | PASS | downgrade-rehearsal.json |
| 升版、重複套用、指紋 | PASS | migration-*.log |
| Infrastructure CSR | PASS | infra-analyzers.log |
| 本輪新增的測試檔 CTR | 0 項。CTR 共 18 項，都在既有的原型測試檔 | sql-test-analyzers.log |
| Verification.slnx 建置與 API 測試 | PASS | unit-tests.log |
| 原型直接 SQL 測試 | PASS 648 | prototype-sql.log |

### 實際驗到的業務情境（HTTP，真實 DI，本機檔案儲存）

- **整組上傳**：
  - SIGNATURE 的 serial 由 1 變 2、`HAVE_FILE=Y`，目前提交指向新的一組。
  - SIGNATURE_LOG 留下一筆簽署版本 1 的提交列。
  - SYS_B_FILE 兩列，`FILE_ID` 為「…-SignatureFile」。
- **同一 requestId 重送**：回傳同一筆提交，不新增任何舊表列。
- **總表過期**：取得總表後修改檢核，再用舊 ETag 上傳，回 400 SUMMARY_OUTDATED，不寫入。
- **同一版本不經解鎖重傳**：目前提交改指向新的一組，第一組保留，serial 由 2 變 3。
- **上傳後修改檢核**：學校需求版本由 1 變 2；已提交的那一組簽署版本為 1，所以失效，學校須重新上傳。
- **檔名含資料庫字碼頁無法保存的字元**：回 400，不寫入。
- **有未完成表冊**：回 400 CHECKS_INCOMPLETE。

## 尚未驗證（舊表路徑待補）

- WI-11-A01：第二個檔案持久化失敗時，整次上傳不結束；暫存檔可追蹤清理；重試不會重複產生有效提交。
- WI-11-A02 的另一個順序：先撤回、再以舊快照上傳時被拒絕。本輪只以「先修改回覆」驗證了過期拒絕，撤回順序尚未直接驗證。
- 核章刪檔、歷史讀取與附件讀取尚未搬移。
- 總表下載文件尚未設定。

## 未宣稱

不宣稱 WI-06 或 WI-11 已驗收。正式資料庫未存取。
