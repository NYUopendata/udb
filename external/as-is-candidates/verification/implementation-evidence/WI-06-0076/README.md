# WI-06-0076 核章歷史與附件讀取搬到舊表，並刪除原型歷史元件

## 前輪對帳

- WI-06-0075 的提交為 `802d5ce3a7501646e8bd7dd047fef4d67b620e97`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `12c148ab3`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 交付

**程式（不新增 schema）**

- `LegacyConsolidatedSignatureSubmissionHistoryRepository`（`ISignatureSubmissionHistoryRepository`）：
  - 由 SIGNATURE_LOG 提交列、attempt manifest、SYS_B_FILE 成員與 SYS_B_FILE_LOG 墓碑組成歷史。
  - 清單依 `SIGNATURE_AFTER_VERSION` 分頁，游標固定上限。
  - 任何不一致都回 DataUnavailable，fail closed。
- `LegacySignatureUploadManifestStore.LoadForVerificationAsync`：讀取已固定的 manifest，不加更新鎖。
- `LegacySignatureSummaryDigest`：總表摘要雜湊抽成共用類別，提交與歷史兩邊共用，行為不變。
- DI：`SignatureHistoryRuntime` 與歷史清單服務改用舊表 repository。

**刪除原型（先保存原碼與 SHA-256，見 removed-sources/SHA256SUMS）**

- `SqlSignatureSubmissionHistoryRepository.cs`
- `PreUploadCheckCommandTests.SignatureHistory.cs`（4 例）
- `PreUploadCheckCommandTests.SignatureHistoryList.cs`（2 例）

這 6 例原型情境在刪除前已逐一移植成舊表 HTTP 測試，只有一處例外：「manifest 被竄改」無法移植（見未宣稱）。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表路徑 SQL/HTTP（111 例，新增 7 例歷史） | PASS | consolidated-sql-third.log |
| Infrastructure CSR | PASS | infra-analyzers.log |
| 觸及的測試檔 CTR | 0 項 | sql-test-analyzers.log |
| Verification.slnx 建置與 API 測試 | PASS | unit-tests.log |
| 原型直接 SQL 測試 | PASS 642（648 減去刪除的 6 例） | prototype-sql.log |

### 過程紀錄

- 第一次（consolidated-sql-first.log）：先寫的 4 例全部通過。
- 第二次（consolidated-sql-second.log）：移植的竄改測試失敗。原因是產品角色對 attempt manifest 表沒有 UPDATE 權限（設計上只能新增）。
- 第三次：我沒有先重新建置就重跑，跑到的仍是舊的二進位檔，結果又是同一個失敗。重新建置後通過。

### 實際驗到的業務情境（HTTP，真實 DI，本機檔案儲存）

- **分頁**：
  - 三次提交後，每頁 1 筆，由舊到新翻頁。
  - 翻頁期間第四次提交，不會混進這次翻頁。
  - 最後一頁沒有下一頁 token；不分頁查詢共 4 筆，只有最新一組是目前組。
- **刪檔後的歷史**（含清理成功與清理待重試兩種情況）：
  - 被刪的檔標成已刪除，仍保留雜湊，下載回 404。
  - 另一個檔照常下載，內容一致。
  - 這組不再是目前組。
- **檔案列與 manifest 不一致**：回 503 SIGNATURE_DATA_UNAVAILABLE，連帶下載也回 503。
- **儲存的檔案內容被竄改**：回 500 SIGNATURE_FILES_INVALID；另一個檔不受影響。
- **本期出現沒有新系統提交的 HAVE_FILE=Y**：清單回 503，依期初切換裁定屬資料異常。
- **讀檔期間刪除提交**：讀完後重查，回已刪除，不回傳任何內容。

## 未宣稱

- **manifest 被竄改**：產品帳號無法改寫 manifest，所以 HTTP 測試觸發不了這個情境。manifest 解碼的完整性檢查與提交路徑共用，但沒有直接的舊表測試。
- **原型上傳、提交、總表、刪檔、manifest、native evidence verifier 這組元件不能在本輪刪除**：
  - 原型解鎖、適用性、來源變更、重新核章、批次等功能仍在用它們。
  - 約 20 個測試檔透過 SignatureFixture 依賴它們。
  - 依「逐步刪除」的裁定，要等這些功能各自搬到舊表時，才在同一輪一起刪除。
- 不宣稱 WI-06 或 WI-11 已驗收。
