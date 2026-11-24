# WI-06-0075 核章單檔刪除與清理重試搬到舊表路徑

## 前輪對帳

- WI-06-0074 的提交為 `12c148ab3b811c6664fe46763ffb24b96c6bc0ec`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `250128113`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 交付

**Schema：`legacy-signature-deletion.sql`，以升版腳本套用，可重複執行**

- SYS_B_FILE_LOG 新增四欄：`DELETION_KEY`、`DELETE_REQUEST_ID`、`DELETE_REQUEST_KEY_SHA256`、`DELETE_REQUIREMENT_REVISION`。
- 以 DELETION_KEY 與請求雜湊各建唯一鍵，並建待清理索引。
- v1 候選既有的墓碑欄位（提交鍵、內容雜湊、儲存鍵、時間、操作者）沿用不動。
- 先封存再降級：四欄的值逐列封存核對後才移除，升版時還原。
- 依賴防護：signature-deletion 仍套用時，不能先降級 signature-submission。
- 草稿處理：初版 SQL 註解用詞不通。修正前先以降級移除剛套用的版本（0 筆資料），修正後重新套用。
  - 過程中我手動移除了一張空的封存表與其標記。其實升版本身就能還原空封存，所以這一步不必要；沒有任何資料受影響（migration-draft-downgrade.log）。

**程式**

- `LegacyConsolidatedSignatureAttachmentDeletionRepository`（`ISignatureAttachmentDeletionRepository`）：
  - 同一交易內完成：對 SIGNATURE 加排他鎖 → 確認目前這組與需求版本 → SYS_B_FILE 成員改為 ACTIVE=N、serial+1 → 追加 SYS_B_FILE_LOG 墓碑（TRX_MODE=Delete）→ 若是最後一個檔，HAVE_FILE=N、serial+1。
  - 提交後才刪內容，並標記清理完成；清理失敗時維持待清理。
  - `ReconcilePendingAsync` 只處理有紀錄的刪除意圖。
- DI：`SignatureAttachmentDeletionRuntime` 改用舊表 repository。背景清理 worker 沿用原有的 30 秒週期。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表路徑 SQL/HTTP（guarded runner，104 例，新增 7 例刪檔） | PASS（首次即全部通過） | consolidated-sql-first.log、consolidated-sql.log |
| 帶資料的四層降級與還原（7 筆刪除、16 筆提交連結、31 筆 attempt、15 筆結果增強） | PASS | downgrade-rehearsal.json |
| 升版、重複套用、指紋 | PASS | migration-*.log |
| Infrastructure CSR | PASS | infra-analyzers.log |
| 觸及的測試檔 CTR | 0 項 | sql-test-analyzers.log |
| Verification.slnx 建置與 API 測試 | PASS | unit-tests.log |
| 原型直接 SQL 測試 | PASS 648 | prototype-sql.log |

### 實際驗到的業務情境（HTTP，真實 DI，本機檔案儲存）

- **刪一個檔**：
  - 回 200；剩 1 個有效成員，並有 1 筆已清理的墓碑。
  - 檔案內容確實從磁碟移除。
  - HAVE_FILE 仍是 Y，因為還有檔。這組因缺檔而不完整。
- **同一 requestId 重送**：回 200，不新增墓碑。
- **刪光最後一個檔**：沒有有效成員、2 筆墓碑；HAVE_FILE=N，serial 由 2 變 3。
- **刪舊組的檔**：回 400 SIGNATURE_ATTACHMENT_NOT_CURRENT；不寫墓碑，檔案仍在。
- **儲存區無法刪除**：回 202；核章失效已提交，墓碑待清理，檔案仍在。
- **reconcile 補完清理**：墓碑標記為已清理，檔案移除。
- **刪檔後同一版本重新上傳**：不需解鎖。新的一組完整且成為目前組，serial 由 2 變 3。

## 未宣稱

- 核章歷史清單、單筆讀取與附件下載，尚未搬到舊表。
- 原型的上傳、提交、總表、刪檔、歷史元件與其相依測試，留待歷史搬移後一起刪除。
- 不宣稱 WI-06 或 WI-11 已驗收。
