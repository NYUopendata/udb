# 交接：資訊公開表冊檢核遷移（2026-12-04）

## 位置

- 工作目錄：`/home/cys/core/projects/udb`
- 分支：`feature/openinfo-report-verification-migration`
- 最後一輪：WI-06-0079，提交 `eb7f4bf65`。下一輪 WI-06-0080 尚未開始。
- 本機比 `origin/feature/openinfo-report-verification-migration` 多 274 個提交（含本交接提交），全部未 push。
- 比 `origin/master` 落後 4 個提交（#336、#339、#341、#343）。模擬合併沒有衝突，但**更新方式尚待使用者決定**：merge（建議）、rebase（SHA 全變，需重新對帳 state.json）、或暫不更新。

## 必須遵守的使用者裁定

- 不自動 push。正式資料庫只能唯讀，寫入驗證只用隔離 SQL 容器。寄信限測試帳號。
- 只保留「舊表加增強欄位」單一路徑；功能逐一搬，同一輪刪除對應原型。降級策略：先封存再降級，不得遺失寫入。
- 期初切換：本期不會出現舊系統核章；出現就 fail closed。
- 禁止 emoji：程式碼、測試資料不得有 emoji 字元（測試用跳脫序列）；意見、核章檔名、表冊關閉原因、解鎖原因、適用性變更原因含 emoji 一律回 400。
- 等價對照 `src/verification/contracts/legacy-equivalence-matrix.md` 是驗收基準。全部列等價或已裁定前，不得刪除 verification schema。
- 資料版本（DATA_REVISION）：整期初始化先填固定初始版本；產生方式等 Q02 決定後再處理。
- 不得提交 `core/evidence/ulist-115-first-import/`、`external/import/`、`view/ulist-115-first-import/`。逐路徑 stage，不用 `git add .`。
- 修改既有問題測試前，先保存原碼與 SHA-256。

## 下一步

1. **WI-06-0080**：實作已裁定的三項欄位調整，各附先封存再降級腳本，並納入降級演練：
   - D1：SYS_B_FILE 與 SYS_B_FILE_LOG 增設 nvarchar(max) 完整檔名欄；`FILE_NAME` 改存 `CONVERT(varchar(150), @name COLLATE Chinese_Taiwan_Stroke_CI_AS)`（已實測：截斷停在完整字元，無法表示的字變 `?`）；移除 `NamesFit`；還原應用層 `SignatureSubmissionCommitStatus.InvalidRequest` 與其對應（只有 NamesFit 使用）；改寫 `File_name_the_legacy_column_cannot_hold_is_rejected_not_altered`（先保存原碼）。刪檔墓碑也要複製新檔名欄。FILE_NAME 屬於 UK，但 UK 另含 FILE_ID 與 FILE_PATH，不會撞鍵。
   - D3：FORM_UNIVERSITY 與 RESULT_LOG 的 `DATA_REVISION` 放寬為 nvarchar(max)。兩個 CHECK 約束（`CK_QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY_STATE`、`CK_QA_OPENDATA_STAT_AUDIT_RESULT_LOG_EVENT`）引用該欄，要在執行時讀出定義、刪除、改欄、照原定義重建。降級時若有值超過 128，拒絕降級。程式：`LegacyConsolidatedPreUploadCheckRepository` 第 175 行參數長度與第 275 行的 128 檢查。
   - D4：FORM_LOG 增設目錄版本欄，`LegacyFormCreationWriter.CreateAsync` 新增必填參數寫入（呼叫端：CreationRepository 與兩個測試檔）。
   - 新功能都要在 `legacy-consolidated.py` 的 verify_cursor 加漂移檢查，並加入 `result_response_rehearsal.py` 的降級與升版順序。
2. **WI-06-0081**：解鎖搬到舊表，同一輪刪除原型解鎖與其相依測試。
3. 之後依序搬：整期初始化（真正等價的前提）、適用性與名單、來源變更、批次、提醒、階段／清單／進度；最後刪除原型與 verification schema。

## 已知事項

- 寫含 `\uXXXX` 的檔案不要用 shell heredoc（會被轉成真正字元），改用 Write 工具或 Python。emoji 掃描要包含未加入版控的檔案：`implementation-evidence/WI-06-0079/scan_emoji.py`。
- zsh 不會對變數分詞；檔案清單用逐行讀取。
- 測試執行器不會自動重建，改完程式要先 `dotnet build Verification.Sql.slnx`。
- 每輪流程：回填前輪 SHA → 實作 → 測試（舊表 runner、API、原型 runner、CSR／CTR）→ 證據 README → state.json → 含 `Verification-Round` trailer 的提交。
