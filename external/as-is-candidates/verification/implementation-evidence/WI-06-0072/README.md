# WI-06-0072 核章上傳嘗試 journal 搬到舊表路徑

## 前輪對帳

- WI-06-0071 的提交為 `b0fdd35836a07e435ea1198b96e633945adb8979`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `a5a55a076`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 先核對：重傳是否需要解鎖

原型在已提交的學校，只在「有有效解鎖」時才消耗解鎖紀錄。沒有解鎖時同樣可以重傳（`SqlSignatureSubmissionRepository.cs:94-104,198`）。這與〈核章覆蓋〉裁定「截止前合法修改使核章失效，重新上傳不需解鎖」一致，沒有衝突。

另外，原型在 migration 015 已移除「同一需求版本只能一筆提交」的唯一鍵，允許同一版本反覆提交完整組；學校的目前提交指標會指向最新的一組。

## 交付

**Schema：`legacy-signature-upload.sql`，以升版腳本套用，可重複執行**

- `QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT`：寫入前預約的 manifest。
  - 內容：預約的檔案 ID、整組計畫、需求版本、操作者，以及選用的 requestId 綁定。
  - requestId 綁定以雜湊建唯一鍵；保留期限過後，綁定仍擁有原 attempt。
- `QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG`：每次儲存一筆觀察紀錄，以 RUN_KEY 建唯一鍵。
- 為何需要新表：舊表的 SYS_B_FILE 只在整組提交成功後才寫入，預約與儲存結果在舊表沒有對應位置。
- 兩張表都採 UDB 命名，設唯一鍵，不設外鍵。產品帳號只能新增，不能修改或刪除。
- 降級（先封存）：撤銷產品權限，並把兩張表改名為 `UDB_ARCHIVE_*`，資料不動。重新升版時改回原名、核對內容雜湊並恢復權限。
- 依賴防護：signature-upload 仍套用時，不能先降級 result-response。

**程式**

- `LegacySignatureUploadManifestStore`：沿用呼叫端交易。
  - 鎖定順序：學校期別的 SIGNATURE 列 → attempt。
  - manifest 雜湊以固定時間比較，解碼時重新驗證全部欄位。
- `LegacyConsolidatedSignatureUploadJournal`（`ISignatureUploadJournal`）：
  - 預約：同一 attempt 加相同計畫回 Existing，計畫不同回 Conflict。
  - 儲存觀察：同一 run 加相同內容回 Existing，結果不同或 manifest 被竄改回 Conflict。
  - 查詢。
- `LegacyConsolidatedSignatureUploadRequestJournal`（`ISignatureUploadRequestJournal`）：
  - requestId 綁定涵蓋主體、操作、學校與整組計畫。
  - 重送前會再確認所擁有的 attempt 計畫與綁定雜湊一致。
- 本輪尚未接上 DI，下一輪與整組提交一起接。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表路徑 SQL/HTTP（guarded runner，86 例，本輪新增 12 例） | PASS | consolidated-sql.log |
| 帶資料的降級與還原演練（13 筆 attempt，加上 11 筆增強資料） | PASS | downgrade-rehearsal.json |
| 升版、重複套用、指紋 | APPLIED → ALREADY_APPLIED → PASS | migration-*.log |
| Infrastructure CSR | PASS；初版有 1 項 CSR001（以 lambda 傳完整性檢查），已改為回傳雜湊後在 journal 端比對 | infra-analyzers.log |
| 觸及的測試檔 CTR | 0 項 | sql-test-analyzers.log |
| Verification.slnx 建置與 API 測試 | PASS | unit-tests.log |

### 實際驗到的情境

- 預約 attempt 時，檔案 ID 不重複；學校的 SIGNATURE 列（serial、HAVE_FILE、目前提交、需求版本、rowversion）完全不變。
- 同一 attempt 加相同計畫回 Existing；計畫改變回 Conflict，不新增列。
- requestId：
  - 建立後可在資格判斷前先查到。
  - 重送回原 attempt。
  - 改檔案時衝突，不新增列。
  - 同一 subject 但不同 issuer，各自擁有自己的 attempt。
- 相同請求並行送出時，只預約一筆。
- 儲存觀察：
  - 每個 run 只記一次，同一 run 重送回 Existing。
  - 同一 run 但結果不同，或 manifest 被竄改，回 Conflict。
- 產品帳號對 attempt 的 UPDATE 與 DELETE 被拒絕（229）。

## 未宣稱

- 整組提交、HTTP 上傳與檔案驗證尚未搬移。
- 原型上傳相關程式，依方案 1 留待提交搬移輪一起刪除。
- 不宣稱 WI-06 或 WI-11 已驗收。
