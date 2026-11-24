# Legacy consolidated 隔離執行模式

`VerificationPersistence:Mode=LegacyConsolidatedSql` 選用沿用既有FORM／FORM_LOG的候選實作；不是正式切換授權。

由容器設定提供：

- `VerificationPersistence__Mode=LegacyConsolidatedSql`
- `VerificationPersistence__ConnectionString`：以secret注入，不寫入程式或版控。
- `VerificationPersistence__ExpectedMachine`：核定隔離SQL容器的MachineName。
- `VerificationPersistence__IdempotencyRetentionSeconds`：明確設定正數，沒有本模式自行猜定的預設保留期限。

現階段沿用LegacyConsolidatedSqlDatabase的嚴格guard：只接受127.0.0.1,14339、VerificationLegacyConsolidated、verification_migration及指定MachineName；拒絕整合登入、附掛檔案、failover與非核定目標。連線設定仍由環境注入，固定目標是隔離授權邊界，不能拿來連正式庫。錯誤模式、非正保留期限或不相容連線在options啟動驗證拒絕；schema升版由獨立工具執行，不在啟動時自動修改資料庫。

目前接線：表冊GET／Close、Create、PATCH顯示順序、建立目錄、學校檢核GET、學校檢核回覆／撤回（見下節），學校核章總表GET（WI-06-0070；VerificationProgress 啟用時），核章整組上傳（WI-06-0073；VerificationSignatures:Mode=IsolatedLocal 時），核章單檔刪除與清理重試（WI-06-0075），以及核章歷史清單、單筆與附件下載（WI-06-0076）。公開建構子的建立取號使用既有SEQ_RPT；隔離測試的自有sequence僅由internal建構子注入，不是對外設定或客戶端欄位。

## 單一持久化路徑（2026-11-24 起）

使用者要求不要雙入口。`VerificationPersistence:Mode` 只接受 `Unconfigured`（預設）與 `LegacyConsolidatedSql`；原型 `IsolatedSql` 入口已自API移除，設定此值會在啟動驗證拒絕。尚未遷移到舊表路徑的期程、清單、進度、總表下載文件、解鎖、催辦、批次等能力，在API上一律回不可用（fail closed），不會寫入任何資料。此清單是暫時未完成範圍，不能當作功能驗收完成。

原型 `verification` schema 的 Infrastructure 程式與其直接SQL測試暫時保留，僅作搬移時的行為參考，沒有任何API入口；每個能力搬到舊表路徑時，在同一輪刪除對應原型程式、表與測試。其他契約文件中描述 IsolatedSql 的段落屬原型歷史紀錄，以本節為準。正式IdentityServer、權限來源及外部服務設定另依原有容器設定，不因選擇持久化模式改為測試登入。

PATCH沿用FORM與FORM_LOG，需先執行legacy-form-update-audit-upgrade.py；只擴充稽核約束，沒有新增表欄。設定更新LOG保留TRX_MODE=Update、CLOSE_REASON=NULL與前後版本；Close仍有關閉原因。更新與Close/Create採相同期程鎖順序，真正變更才遞增serial與寫稽核；不變更的請求仍須通過ETag與不可變關聯檢查。

## 學校檢核回覆／撤回（WI-06-0068）

需先執行 `legacy-result-response-upgrade.py`。RESULT_LOG 只新增 REQUEST_ID、BEFORE_VERSION、AFTER_VERSION、REQUIREMENT_REVISION 四欄，以及回執索引；舊列一律為 NULL，不回填。歷史唯一鍵改為「表冊、學校、世代、回覆版本、事件類型」，因為撤回保留它所撤回的回覆版本。

同一交易內依序完成：

- **鎖定**：期別（共用）→ 表冊（共用）→ 學校表冊列與核章列（更新鎖）。不同學校不互相排隊。
- **RESULT（舊表業務列）**：
  - 第一次回覆：以 `SEQ_RPT` 取鍵，serial=1，ERROR_ID=已檢核。
  - 再次回覆：serial+1。
  - 撤回：serial+1 且 ACTIVE=N。
  - TRX_DATE 與 TRX_USER_* 沿用舊系統慣例。
- **RESULT_LOG**：只能追加（產品帳號 DENY UPDATE／DELETE）。TRX_MODE 為 Add／Update／Delete，並記錄事件、回覆版本、前後版本、核章需求版本、操作者與 requestId。
- **FORM_UNIVERSITY**：以 ROW_VERSION 做並行檢查；舊 ETag 回 409，不覆蓋。
- **SIGNATURE.REQUIREMENT_REVISION**：只改增強欄位，舊系統可見的核章列不動 serial。

重送與回執：

- 回執由保留期限內的原 RESULT_LOG 列重建。同一 requestId 但內容不同時，回 REQUEST_ID_REUSED。
- 不同 issuer 拿不到他人的回執。

拒絕情境：

- 備註超過 200 個 UTF-16 單位（舊欄寬度）時回 400，不截斷。
- 已核章學校修改檢核時，依裁定原核章立即失效（WI-06-0069）：
  - 新系統的核章提交（SIGNATURE.CURRENT_SUBMISSION_KEY 指向的 SIGNATURE_LOG 列）記錄了它簽署的需求版本。修改檢核會使學校需求版本 +1，該提交因版本落後而失效，提交紀錄完整保留，學校須依新版本重新上傳。
  - 新系統採期初切換（使用者 2026-11-24 確認）。舊系統核章（只有 HAVE_FILE=Y，沒有版本）只屬歷年期別，唯讀保留，不受本期修改影響。本期只接受新系統的整組提交；本期若出現只有 HAVE_FILE 的核章，視為資料異常並 fail closed（503，不寫入）。
  - 提交鍵指向不存在或範圍不符的紀錄時，也 fail closed。

降級採使用者裁定的「先封存再降級」：

- `legacy-result-response-downgrade.py` 先把增強值與撤回事件複製到 `UDB_ARCHIVE_RESULT_LOG_RESPONSE`，逐列核對一致後，才移除增強結構並恢復原唯一鍵。
- 重新升版時在同一交易內還原，核對一致後才刪除封存表。
- 舊欄位業務資料在任何步驟都不修改。

## 學校核章總表（WI-06-0070）

總表以一個 serializable 快照讀取學校目前完整的適用集合：

- **鎖定順序**：期別 → FORM → 學校期別的 SIGNATURE 列（之後核章提交時改為排他鎖）→ 學校表冊列 → 回覆歷史。
- **成員**：適用的 FORM_UNIVERSITY 列本身。預期筆數取自 SIGNATURE 的分派證據，由投影比對。
  - 筆數不符或證據未知時回 503，不會當成已知的空集合。
- **回覆內容**：取自 RESULT_LOG 中目前版本的 RESPONDED 列，包含當時的備註、資料版本與操作者。
- **ETag**：`summary-v1.<sha256>`。任何回覆變更都會改變 ETag 與核章需求版本。之後的核章上傳以此 ETag 綁定。

## 核章上傳嘗試 journal（WI-06-0072）

需先執行 `legacy-signature-upload-upgrade.py`。新增兩張表：

- `QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT`：寫入前預約的 manifest。
- `…_ATTEMPT_LOG`：每次檔案儲存的觀察紀錄。

為何需要新表：舊表的 SYS_B_FILE 只在整組提交成功後才寫入。預約的檔案 ID、整組計畫、requestId 對應與儲存結果，在舊表沒有對應位置。

這兩張表的規則：

- attempt 只是預約，不是提交，不修改 SIGNATURE、SIGNATURE_LOG 或 SYS_B_FILE。
- 產品帳號只能新增，不能修改或刪除。
- 採 UDB 命名，設唯一鍵，不設外鍵。

requestId 綁定：

- 綁定存在它所擁有的 attempt 列上，依驗證後的主體、操作與學校雜湊，並涵蓋整組計畫。
- 保留期限過後，綁定仍擁有原 attempt，不會因過期而重複預約。

降級（先封存）：兩張表全部屬於此功能。降級時先撤銷產品權限，再改名為 `UDB_ARCHIVE_*`，資料一列不動；重新升版時改回原名、核對內容雜湊並恢復權限。依賴防護：signature-upload 仍套用時，不能先降級 result-response。

已於 WI-06-0073 與整組提交一起接上 API。

## 核章整組提交（WI-06-0073）

需先執行 `legacy-signature-submission-upgrade.py`。SIGNATURE_LOG 新增兩欄：

- `SIGNATURE_ATTEMPT_KEY`：唯一。回應不確定時，以同一 attempt 重送就能找回原提交。
- `SIGNATURE_AFTER_VERSION`：提交後學校核章列的版本，即回執的 ETag。

提交時，在同一交易內依舊系統的上傳慣例寫入：

- **SYS_B_FILE**：每個檔一列。
  - `FILE_KEY` 由 `SEQ_RPT` 取號，`FILE_ID` 為「`{FILE_KEY}-SignatureFile`」，`DATA_KEY` 為 `AUDIT_SIGNATURE_KEY`。
  - `FILE_PATH` 存檔案儲存區的 blob 鍵（`{附件ID}.blob`），附件 ID 因此可以對回檔案。
  - `CONTENT_SHA256` 由伺服器計算。
- **SIGNATURE**：`CURRENT_SUBMISSION_KEY` 指向新的一組，`HAVE_FILE=Y`，serial+1。並行以 ROW_VERSION、需求版本與前一組提交檢查。
- **SIGNATURE_LOG**：寫入提交列（TRX_MODE=Update），記錄簽署的需求版本、總表雜湊、檔案數、操作者與 attempt。

業務規則：

- 截止前重傳不需解鎖，同一需求版本可以多次提交；目前指標指向最新一組，前一組保留。
- 總表 ETag 或需求版本不符時回 400 SUMMARY_OUTDATED；有未完成表冊時回 400 CHECKS_INCOMPLETE。
- 舊欄 FILE_NAME 是 `varchar(150)`。資料庫字碼頁無法原樣保存的檔名回 400，不改字。
- 本期出現只有 HAVE_FILE 的核章時，視為資料異常（503）。
- 修改已核章學校的檢核後，該組因需求版本落後而失效（見 WI-06-0069）。

## 核章單檔刪除（WI-06-0075）

需先執行 `legacy-signature-deletion-upgrade.py`。SYS_B_FILE_LOG 新增四欄：

- `DELETION_KEY`：唯一。
- `DELETE_REQUEST_ID`。
- `DELETE_REQUEST_KEY_SHA256`：唯一，依主體與學校綁定。
- `DELETE_REQUIREMENT_REVISION`。

依裁定「刪除內容，只保留檔案摘要與刪除紀錄，核章立即失效」：

- **先失效（同一交易）**：
  - 對學校期別的 SIGNATURE 加排他鎖，確認被刪的是目前這組、且屬於目前的需求版本。
  - SYS_B_FILE 成員改為 ACTIVE=N，serial+1。
  - 追加 SYS_B_FILE_LOG 墓碑：TRX_MODE=Delete，帶舊欄位快照、內容雜湊、待清理的儲存鍵與操作者。
  - 這組核章因缺檔而不完整。
  - 依舊系統規則，目前這組最後一個檔被刪時，`HAVE_FILE=N`，serial+1。
- **後清理**：
  - 交易提交後才刪除檔案內容，成功後標記 `CONTENT_DELETED_AT_UTC`，並清空儲存鍵。
  - 清理失敗時回 202，墓碑維持待清理；背景 worker 以 `ReconcilePendingAsync` 重試，只處理有紀錄的刪除意圖。
- **重送**：同一 requestId 回原結果；同一 requestId 改刪其他檔回 REQUEST_ID_REUSED；已刪過的檔回原墓碑。
- 舊組的檔不能刪，回 400 SIGNATURE_ATTACHMENT_NOT_CURRENT。
- 刪檔後可直接依同一需求版本重新上傳完整組，不需解鎖。

## 核章歷史與附件讀取（WI-06-0076）

不新增 schema。一筆核章提交由以下資料組成：

- SIGNATURE_LOG 的提交列：需求版本、總表摘要、操作者、attempt 鍵；
- 該次 attempt 固定下來的 manifest；
- SYS_B_FILE 中屬於這組的成員。

讀取規則：

- 清單依 `SIGNATURE_AFTER_VERSION` 由舊到新分頁。分頁游標固定上限，翻頁期間新提交的那組不會混進來。
- 「目前組」的條件：學校仍指向這組、需求版本相符，而且沒有任何檔被刪。少了檔的組不是有效核章。
- 被刪的檔只有在成員停用、且 SYS_B_FILE_LOG 墓碑的路徑、大小、雜湊都吻合時，才標成已刪除。
- 以下情況一律回 503 SIGNATURE_DATA_UNAVAILABLE，不推測、不補值：
  - 成員與 manifest 不一致；
  - 缺少成員；
  - 摘要雜湊不符；
  - 本期出現沒有新系統提交的 `HAVE_FILE=Y`（期初切換下屬資料異常）。
- 附件下載會驗證大小與雜湊，不符時回 500 SIGNATURE_FILES_INVALID。
- 讀檔期間若有刪除提交，讀完後重查，丟棄已讀到的內容，回 404。
- 沒有需求版本的歷年期別不在此路徑提供。

