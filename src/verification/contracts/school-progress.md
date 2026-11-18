# WI-07 第一階段校級進度核心

本輪是 Application 層的純投影，尚未接入 SQL 校期讀取、正式 API、UI 或即時更新。名稱與 enum 為內部型別，不宣告為已核定 HTTP wire schema。IdentityServer 與既有資源授權邊界不變。

依據：BR12/17、AC17/26、UI-P01–06，以及 [Q01 零適用／提前 Close 裁定](../../../external/as-is-candidates/verification/review/decisions-progress-and-close.md)。

## 輸入責任

`SchoolProgressFacts` 由可信讀取端提供指定校期完整適用集合，不能由 client body 或個人清單生成。`ExpectedReportCount` 是同一快照的全校應檢核數，與集合筆數核對；不是另一次查詢的最新計數。讀取端必須以同一交易／可靠版本讀出完整集合及核章證據。

每個 `ReportProgressFact.RequirementRevision` 是讀取該列時的校期核章要求版本；不是該表上次異動時的版本，也不替代 dataRevision 或 responseRevision。上游必須依目前資料／回報版本判定有效 Completed、Pending 或 RecheckRequired，不能把歷史完成當目前完成。來源變動與撤回的持久化流程留給相應 WI。

`SignatureProgressFact.ObservedRequirementRevision` 為同一讀取快照版本；`SubmittedRequirementRevision` 為有效證據所屬要求版本，null 表示已查證沒有提交。整個 Signature 為 null 表示未知；有適用表冊時不能把未知當未上傳。上游負責核章提交有效性、檔案持久可讀與要求版本對照，本投影不自行認證附件。

## 結果

| 已驗證輸入 | 進度 | 核章 | 後續 UI 對照 |
|---|---|---|---|
| 全校應檢0且已知集合為空 | NoChecksRequired | NotApplicable；RequiresSignature=false | 無需檢核，不列三色 |
| 有表冊，完成0 | NotStarted | AwaitingChecks | 紅色／未開始；不表示從未操作 |
| 部分完成 | InProgress | AwaitingChecks | 黃色／進行中 |
| 全部完成，沒有當次有效核章 | InProgress | AwaitingSignature | 黃色／待核章上傳 |
| 全部完成，核章版本符合當次要求 | Completed | Submitted | 綠色／全部完成 |
| 不完整、跨範圍、重複、未知或矛盾快照 | DataUnavailable | Unknown，義務與計數為null | 資料異常／待更新，不冒充0、免檢核或綠色 |

完成數來自不同有效表冊；個人只看到3張不縮小全校10張分母。過期核章不能轉綠；Pending 與 RecheckRequired 均不計入目前完成數。對零適用而言沒有核章義務，歷史附件不改變此結果；null 集合仍是未知，不能冒充空集合。

提前 Close 已確認保留未完成；本投影不根據 Close 或截止刪表／改完成數。Close 命令、期間判斷、禁止後續寫入、稽核與並行交易尚待獨立實作。核章下載／上傳的零適用拒絕入口亦未實作。

## 驗證與限制

`SchoolProgressTests` 以固定期別、學校及版本的合成資料驗證四校矩陣、零適用、全校分母、重驗／撤回後計數、跨校／跨期／Second 混入、重複表冊、混合版本及未知核章。25案先因未實作失敗，再實作同一入口。最早一次 nullable 編譯錯誤不計為業務 RED。

這些測試不能證明正式讀取端傳入完整、同版本且最新的資料；版本標記可檢出不一致，不能替代實際 SQL 交易、IdentityServer 授權或即時新鮮度量測。沒有正式入口或150校延遲驗收，也沒有獨立複核；WI-07 保持 PARTIAL。

WI-07-0012 已將本投影接上[校級可信讀取用例](school-progress-read.md)：先驗校級權限，再核對完整快照、First期程與明確新鮮度政策。SQL適用集合完整性／核章證據及正式HTTP仍待接合；本文件前述25案是原輪純投影證據，不代表新增用例或SQL已驗收。
