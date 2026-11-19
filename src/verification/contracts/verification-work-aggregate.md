# 一期表冊檢核作業聚合

依使用者確認，聚合控制一期檢核生命週期，對外提供核心業務行為，內部model協作；不能只包裝既有Service/Repository流程。本輪已落實檢核／撤回的部分，尚未完成開始、列印、上傳、調整適用與關閉全部入口。

## 已實作的責任

`IP.Verification.Domain`只依賴BCL。`VerificationWork`以期別識別，持有本次明確載入的學校／表冊狀態，公開Respond及Withdraw。未載入的學校或表冊不能被當作不存在、已完成或空集合；操作超出載入範圍時拒絕執行。

內部`SchoolVerification`協調`ReportCheck`與`SignatureRequirement`；`WorkWindow`判斷開始含、截止不含。核心狀態不可從外部修改；觀察輸出為唯讀快照。檢核回報增加回報序號、撤回清除目前完成參照；兩者同步提升該校核章要求版本，已有核章歷史時產生核章失效的保存效果。其他學校不變。版本衝突、資料版本衝突、截止、表冊關閉、非完成項撤回及序號上限均不改狀態。

## 接線與仍存在的邊界

既有HTTP/API契約維持。`CheckWorkRestoration`將交易內快照核對與映射為聚合狀態，將聚合結果映射回既有保存契約；不包含期程、回報序號、核章失效的業務決策。舊static PreUploadReportCheckPolicy實作已移除，原資料契約保留於CheckWorkContracts。

ReportCheckReadService只處理授權／讀取；共用快照投影已移出，命令不再呼叫讀取Service。投影驗證資料對映的一致性，聚合負責合法操作與狀態變更。查詢不載入整期聚合。

SqlPreUploadCheckRepository仍負責交易、讀取鎖、歷史真實性、去重回執、rowversion、追加歷史及稽核；依聚合產生的InvalidateSignature保存效果建立失效證據，不自行用HasSubmitted決定是否失效。保存中跨截止的最後防護仍存在，不能因搬移規則取消原子回滾。這是現有IsolatedSql入口的模型接線，不代表LegacyConsolidatedSql已支援全部學校作業，也不代表所有repository業務責任已清除。

## 驗證與限制

新領域案例保護：單校修改及其他校隔離、撤回與核章失效不可分離、截止拒絕零狀態變更。既有快照完整性與命令案例改呼叫新接點，保留原斷言與原碼；部分歷史測試仍有多段動作／斷言問題，本輪不將其判為優良設計。

真實SQL回歸保護：回報撤回再回報、共同版本競爭、不同表冊共用學校要求版本、稽核/回執故障回滾、上傳後修改及重新核章。Identity與其他外部來源仍為替身。

新增Domain與領域測試CSR/CTR通過。完整Application CSR另有未收斂的既有Service診斷；完整專案與獨立驗收未通過，不以新範圍通過替代整體要求。
