# WI-13-0010：來源異動後檢核權限測試修正

原始完整測試檔 `PreUploadCheckCommandTests.SourceChangeRecheck.before-correction.cs.txt` 取自 Git `00202f109452013135d38dde76cfae9c09651ca8:src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SourceChangeRecheck.cs`，SHA-256 `9cf6f2af329f07144270f9ea014d7c6601dd68d135fd0f1b04c0c88433d60355`。此檔不可覆寫；註解與原碼分開。

原測試名稱 `Signed_school_can_recheck_only_changed_report_then_reseal_and_lock_again` 有兩個與最新業務裁定相反的暗示：供數批次只決定**自動重開**校表配對，不限制學校截止前可自行修改的其他有權表冊；重新上傳核章也不會立即鎖定。原測試實際已對未異動的 `c2` 成功回報，並在重傳後成功撤回 `c1`，名稱與執行行為互相矛盾。

本輪保留同一個業務情境，不增加測試列。改名後補上可觀察的關鍵斷言：批次只列 `s1/c1` 時，`c1` 的 SQL 狀態為 `PENDING`、資料版本更新且目前回報參照清空；`s1/c2` 除校期核章要求版本外，其報表、資料版本、回報序號、目前回報、狀態與 ETag 均維持原值。接著沿用原測試證明學校可自行回報 `c2`、重驗 `c1`、重新上傳核章，最後仍可撤回 `c1`。

首次執行曾因將資料庫儲存狀態誤寫成 `RECHECK_REQUIRED` 而失敗；對照 `SqlSourceChangeApplyRepository` 與既有 SQL 測試後改查實際 `PENDING` 加版本與回報參照。另一次失敗是 `VERIFICATION_SQL_MACHINE` 使用 Docker 容器名稱而非 SQL Server 回報的機器名；改為執行中容器 hostname 後通過。這兩次失敗不是產品驗收結果。

此案例只使用隔離 SQL 與合成可信來源。Q02/X03 正式來源、資料可見時點、正式 IdentityServer／UI 及獨立複核仍未通過。
