# 核章整組檔案保存與失敗恢復

WI-11-0004，內部應用入口。依[核定限制](../../../external/as-is-candidates/verification/review/decisions-signature-upload.md)、[持久清單](signature-upload-journal.md)與[檔案介面](signature-file-storage.md)接合。此成果尚未提供HTTP上傳或最終核章提交。

## 保存流程與結果

接收整組實際內容、顯示名稱與宣告媒體型別。先檢查1–5檔、非空、每檔與整組至多4,194,394 bytes；沒有副檔名／媒體型別白名單。第一次非同步I/O前複製內容，大小與SHA-256由實際bytes計算。呼叫端仍須在HTTP接收／解碼前限制緩衝，不能以此服務取代傳輸層限制。

檢查操作者目前具備該校UploadSignature能力後，先提交完整持久清單，核對返回清單的主體、校期、要求版本、總表etag及逐檔metadata，再使用已保留識別寫檔。每次Save回條須符合識別、大小、checksum；整組保存後逐檔Read並獨立校驗實際bytes。顯示名稱不作為磁碟路徑。

全部檔案讀回成功，且儲存觀察已提交後，再查一次目前上傳權限，才返回內部`FilesVerified`與清單。失權不返回可繼續提交的清單。這個結果**不是核章提交成功**；不修改校級版本、核章狀態、歷史或鎖定，也不令報表轉綠。

| 情況 | 可觀察結果與恢復 |
|---|---|
| 第二檔寫入失敗 | 記錄Unavailable及失敗檔識別；不返回已驗證清單；前一檔與持久清單保留 |
| 檔案缺少、內容不符、同識別內容衝突 | 回FileUnavailable／IntegrityMismatch／ContentConflict；不可提交有效核章 |
| 提供者暫存清理失敗 | 記錄CleanupRequired、失敗檔與不透明TemporaryId；不暴露磁碟路徑 |
| 請求取消 | 使用獨立有期限的token嘗試記錄Cancelled，再傳遞取消；期限由組態明確提供 |
| 非預期提供者錯誤 | 嘗試記錄UnexpectedFailure並傳遞原錯誤；若紀錄也失敗，以AggregateException保留兩者 |
| 稽核寫入／提交失敗 | 已保存檔仍保留；不得回FilesVerified；可辨識暫時不可用映射JournalUnavailable，其餘錯誤傳遞 |
| 重試 | 相同AttemptId與內容取回原檔案識別，核對既存檔並補存缺檔，再讀回整組；每次執行另記RunId |

取消後若連線也不可用，Cancelled觀察可能無法提交；錯誤保留此事實，先前已提交的manifest仍是對帳入口。紀錄回NotFound／Conflict也不能當成成功；取消／非預期錯誤路徑仍傳遞原失敗。沒有日誌不表示檔案沒寫入，不能因此刪檔或換一組識別盲目重試。

## 儲存觀察的持久語意

沿用既有AuditEvent，操作StoreSignatureFiles。AuditId是本次內部RunId；RequestId存內部AttemptId，與公開API可選requestId的映射無關。Reason保存格式版本、完整持久manifest雜湊、結果、失敗檔識別與必要TemporaryId。操作者記錄本次實際identity，原建立者仍保存在immutable manifest。

SQL交易依校期根、manifest、audit順序鎖定；先驗證完整已提交清單與傳入內容一致、操作者主體及校期相符、失敗檔屬於該清單，才插入觀察。BeforeVersion與AfterVersion都是當時讀到的同一校期版本，表示觀察而非校期變更。

相同RunId、操作者與完整觀察重送回Existing，保留原時間與版本；即使校期稍後有異動也不改寫舊觀察。相同RunId綁定其他內容回Conflict。SQL與正式既有DB隔離，沒有新增schema或改寫既有DDL。

## 已驗證與仍缺條件

[應用測試](../tests/IP.Verification.Api.Tests/SignatureGroupStorageTests.cs)驗證輸入快照、整組超限、權限拒絕／撤銷、不可信manifest或回條、讀回缺少／損壞、紀錄失敗、取消與非預期錯誤。[SQL測試](../tests/IP.Verification.Sql.Tests/SignatureUploadJournalTests.Storage.cs)使用真實隔離SQL與本地檔案，驗證第二檔失敗恢復、觀察重送／衝突、稽核INSERT故障及寫檔後取消；重試沿用原識別，校期仍未提交核章。

這些是內部產品入口實測，identity與檔案內容為合成fixture。未驗證程序遭終止或遠端儲存中斷；新提供者實例恢復不能替代process-kill驗收。既有process回歸只證明其原本批次流程。

後續須接全校完成／期程／有效總表檢查、最終metadata與立即鎖定交易、撤回及來源異動競爭、公開requestId映射與回應遺失對帳。歷史讀權、保留處置、正式儲存X05及獨立驗收仍待完成。此輪沒有自動清除已保存證據，也未註冊正式HTTP或DI入口；WI-11維持PARTIAL。
