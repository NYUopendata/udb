# WI-06-0068 學校檢核回覆與撤回搬到舊表路徑（A01／A02）

## 前輪對帳

- WI-06-0067 的提交為 `be05b61358b7ed9354859237934687b270a2b862`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `306fe21c8`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 使用者裁定

舊表增強 schema 的降級策略採方案 1「先封存再降級」（2026-11-24 回覆「1」）。

## 交付

**Schema：`local-db/legacy-result-response.sql`，以升版腳本套用，可重複執行**

- RESULT_LOG 新增 REQUEST_ID、BEFORE_VERSION、AFTER_VERSION、REQUIREMENT_REVISION 四欄，加上約束與回執索引。舊列一律為 NULL，不回填。
- **修正 v1 候選設計的缺陷**：原唯一鍵只有（表冊、學校、世代、回覆版本）。撤回時會保留它所撤回的回覆版本，所以只要撤回就必定衝突；候選的約束雖允許 WITHDRAWN，卻從未實際驗證過。本輪改為唯一鍵加上事件類型。
  - 本輪首次執行測試時，撤回案例正是以重複鍵失敗，才發現此問題（consolidated-sql-first.log）。
- 降級（先封存再降級）與重新升版還原：`legacy-result-response-archive.py`、`-downgrade.py`、`-upgrade.py`。
  - 降級前把增強值與撤回事件複製到 `UDB_ARCHIVE_RESULT_LOG_RESPONSE`，逐列核對一致後，才移除增強結構並恢復原唯一鍵。
  - 重新升版在同一交易內還原，核對一致後才刪除封存表。
  - 降級只接受與目前審查版腳本相同的已套用版本，並先核對 schema 指紋，有漂移就拒絕。
- 本輪稍早套用過一版未提交的草稿（沒有換唯一鍵）。已在確認增強欄位為空、沒有任何資料後移除，指紋回到本輪開始前的值（remove-uncommitted-draft-feature.json），再套用正式版。

**寫入：`LegacyConsolidatedPreUploadCheckRepository`，已接上單一路徑的 DI**

- 領域判斷共用 `CheckWorkRestoration`（一期作業 aggregate），與原型路徑的規則相同。
- 讀取抽成 `LegacyCheckSnapshotReader`，沿用呼叫端交易。學校檢核 GET 與寫入共用同一份讀法。
- 鎖定順序：期別（共用）→ 表冊（共用）→ 學校表冊列與核章列（更新鎖），與表冊寫入相容，不同學校不互相排隊。
- RESULT 依舊系統 `DetailBaseController` 的語意：

  | 動作 | 寫法 |
  |---|---|
  | 新增 | 以 SEQ_RPT 取鍵，serial=1，ERROR_ID=已檢核 |
  | 修改 | serial+1 |
  | 撤回 | serial+1 且 ACTIVE=N |

  TRX_* 沿用 FORM 寫入元件的慣例。
- RESULT_LOG：產品帳號只能追加。記錄 Add／Update／Delete、事件、回覆版本、前後版本、核章需求版本、操作者與 requestId。
- FORM_UNIVERSITY 以 ROW_VERSION 做並行檢查。SIGNATURE 只更新增強欄位 REQUIREMENT_REVISION，舊系統可見的核章列不變。
- 回執：由保留期限內的原 RESULT_LOG 列重建，不另存 JSON，與 FORM_LOG 的建立回執做法一致。
- 截止前的最後時間檢查保留。
- 新增 `PreUploadCheckWriteStatus.InvalidRequest`（API 回 400）。合法的 API 輸入若超過舊欄寬度（200 個 UTF-16 單位），會拒絕而不截斷，符合 API 契約「資料庫相容層須檢查實際編碼長度」。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| Infrastructure CSR | PASS（0 項） | infra-analyzers.log |
| 新測試檔 CTR | 0 項。初版有 8 項動作／斷言交錯，已改為先讀取再斷言 | sql-test-analyzers.log |
| 舊表路徑 SQL/HTTP（guarded runner，68 例） | PASS | consolidated-sql.log |
| 帶資料的降級與還原演練（API 實際寫入的 9 筆增強資料，含 1 筆撤回） | PASS | downgrade-rehearsal.json |
| 升版、重複套用、指紋 | APPLIED → ALREADY_APPLIED → verify PASS | migration-*.log |
| Verification.slnx 建置與 API 測試 | PASS | unit-tests.log |
| 原型直接 SQL 測試（不經 API） | PASS | prototype-sql-runner.py、prototype-sql.log |

### 實際驗到的業務情境

- **回覆**：結果、結果紀錄、學校表冊列與核章需求版本同一交易寫入，serial 與舊使用者鍵正確。
- **重送**：同一請求回傳原回執，不新增任何舊表列。
- **requestId 重用**：同一 requestId 但改了備註時拒絕，不寫入。
- **A02**：先提交後，持同一舊 ETag 的請求回版本衝突，第一筆結果不被覆蓋。HTTP 回 409。
- **A01**：在結果紀錄寫入處注入失敗時，結果、學校表冊列、核章需求版本與 SEQ_RPT 取號全部回滾。關閉故障後以同一請求重試，只成功一次。
- **並行**：相同請求並行送出時，一筆提交、一筆重送，只有一筆結果。
- **撤回**：結果 serial+1 且 ACTIVE=N，留下 Delete／WITHDRAWN 歷史，學校表冊回到未完成。
- **已核章學校的修改**：fail closed（503），不寫入。
- **備註超過舊欄寬度**：拒絕，不截斷。
- **HTTP**：經真實 DI 回覆成功。

## 與原定計畫的差異：原型對應程式本輪未刪除

原型的 `SqlPreUploadCheckRepository` 仍被以下原型功能直接呼叫：

- 批次項目執行（交易內呼叫回覆／撤回）
- 核章提交（可信核章證據）
- 解鎖讀取（有效解鎖）
- 適用表冊異動（可信核章證據）

原型的 SQL 測試也以它建立前置狀態。若本輪就刪除它，這些原型程式與它們的 675 個直接 SQL 測試會一起失效。這些原型程式都沒有 API 入口，是否現在一併刪除，交由使用者決定。

## 未宣稱

- 不宣稱 WI-06 已驗收：
  - 核章失效、解鎖與資料來源補正尚未搬到舊表。
  - 正式資料與 IdentityServer 尚未接合。
  - 其他增強功能的降級尚未補齊。
- 正式資料庫未存取。
