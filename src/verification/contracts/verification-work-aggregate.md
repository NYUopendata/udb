# 一期表冊檢核作業聚合

依使用者確認，聚合控制一期檢核生命週期，對外提供核心業務行為，內部model協作；不能只包裝既有Service/Repository流程。已落實檢核／撤回，以及核章列印資格與上傳完成狀態；尚未完成開始、調整適用與關閉全部入口。

## 已實作的責任

`IP.Verification.Domain`只依賴BCL。`VerificationWork`以期別識別，持有本次明確載入的學校／表冊狀態，公開Respond、Withdraw、PrepareSignature及UploadSignature；InspectSignatureUpload供耗時I/O前後與提交前重驗資格。未載入的學校或表冊不能被當作不存在、已完成或空集合；操作超出載入範圍時拒絕執行。

內部`SchoolVerification`協調`ReportCheck`與`SignatureRequirement`；`WorkWindow`判斷開始含、截止不含。核心狀態不可從外部修改；觀察輸出為唯讀快照。檢核回報增加回報序號、撤回清除目前完成參照；兩者同步提升該校核章要求版本，已有核章歷史時產生核章失效的保存效果。其他學校不變。版本衝突、資料版本衝突、截止、表冊關閉、非完成項撤回及序號上限均不改狀態。

## 接線與仍存在的邊界

既有HTTP/API契約維持。`CheckWorkRestoration`將交易內快照核對與映射為聚合狀態，將聚合結果映射回既有保存契約；不包含期程、回報序號、核章失效的業務決策。舊static PreUploadReportCheckPolicy實作已移除，原資料契約保留於CheckWorkContracts。

ReportCheckReadService只處理授權／讀取；共用快照投影已移出，命令不再呼叫讀取Service。投影驗證資料對映的一致性，聚合負責合法操作與狀態變更。查詢不載入整期聚合。

SqlPreUploadCheckRepository仍負責交易、讀取鎖、歷史真實性、去重回執、rowversion、追加歷史及稽核；依聚合產生的InvalidateSignature保存效果建立失效證據，不自行用HasSubmitted決定是否失效。保存中跨截止的最後防護仍存在，不能因搬移規則取消原子回滾。這是現有IsolatedSql入口的模型接線，不代表LegacyConsolidatedSql已支援全部學校作業，也不代表所有repository業務責任已清除。

## 驗證與限制

新領域案例保護：單校修改及其他校隔離、撤回與核章失效不可分離、截止拒絕零狀態變更。既有快照完整性與命令案例改呼叫新接點，保留原斷言與原碼；部分歷史測試仍有多段動作／斷言問題，本輪不將其判為優良設計。

真實SQL回歸保護：回報撤回再回報、共同版本競爭、不同表冊共用學校要求版本、稽核/回執故障回滾、上傳後修改及重新核章。Identity與其他外部來源仍為替身。

新增Domain與領域測試CSR/CTR通過。WI-06-0057並修正Application既有Service診斷，完整Application CSR通過；完整專案所有層與獨立驗收尚未通過，不以已掃描範圍替代整體要求。

## WI-06-0057 核章生命週期

列印資格由聚合的學校模型判定：必須明確知道完整適用集合且全部檢核完成；未完整載入不得以局部完成放行。沒有適用表冊為無需核章，第二階段不要求學校核章。列印只讀、不改完成狀態，仍保留既有截止後查閱／列印行為。

上傳前後均核對作業時間與核章要求版本。檔案I/O層驗證實際內容與摘要後，聚合才接受完整檔案組，記錄本次核章要求已提交。資料庫保存使用聚合輸出的版本與核章歷史狀態。交易提交前再次透過聚合核對截止，跨截止則全部回滾。截止前重傳仍允許；後續檢核修改同步清除已提交版本、要求重新核章。

SignatureWorkRestoration只將已核對的完整學校快照還原為模型；摘要讀取與SQL上傳皆採同一資格判定。檔案內容驗證、授權、ETag、回執與資料庫交易仍由外層處理。本輪未新增資料表。

限制：這仍接於IsolatedSql學校入口；LegacyConsolidatedSql完整接線、內含兩階段的期程設定模型、單檔刪除及管理者關閉生命週期尚待收斂，不宣稱單一aggregate的全部作業已完成。
