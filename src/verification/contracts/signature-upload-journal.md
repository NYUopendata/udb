# 核章上傳嘗試的持久清單

WI-11-0003；內部準備交易，供後續整組提交協調使用。接續[檔案保存介面](signature-file-storage.md)與[已確認上傳限制](../../../external/as-is-candidates/verification/review/decisions-signature-upload.md)，不新增校方完成按鈕或對外草稿流程。

## 寫檔前的必要紀錄

`ISignatureUploadJournal.PrepareAsync` 接受已驗證操作者、服務端產生的AttemptId、校期、核章要求版本、summaryEtag與整組檔案metadata。metadata包含顯示名稱、宣告媒體型別、實際bytes大小與SHA-256；大小及checksum須由接收端依內容計算，不能直接相信前端提供的宣告。

準備交易先鎖定既有校期的存在，再序列化同AttemptId的建立／重送，於一次提交中保留操作者、DB UTC時間、所有服務端檔案識別與metadata。外部檔案寫入必須等待此交易成功。檔名只作顯示，不能選擇磁碟位置；格式不新增白名單。

- `Created`：新清單已提交，可依固定檔案識別繼續保存。
- `Existing`：相同操作者主體、校期與完整計畫，返回原來的清單、識別、時間及原操作者，不重新產生檔案識別。
- `Conflict`：AttemptId已綁定其他主體、校期或不同內容；不返回原清單，不修改既有資料。
- `SchoolNotFound`：校期根紀錄不存在，不建立孤兒清單。

完整計畫比較包含要求版本、總表etag、檔案順序、顯示名稱、媒體型別、長度及checksum。checksum正規化為大寫十六進位。完整持久JSON另有SHA-256，涵蓋服務端識別、時間與操作者；讀取時同時比對header欄位、清單限制、識別非空／組內唯一及格式版本，不能將「有效JSON」當成可信證據。

`FindAsync` 用已驗權的操作者、校期與AttemptId恢復清單；不存在或主體／校期不符回null。日誌不授權業務操作，呼叫端仍須每次驗證目前權限。原始LegacyUserKey保留為當時操作者紀錄，不因同一issuer/subject稍後對應不同舊鍵而改寫。

## 與上傳完成的區別

準備清單**不**證明全校完成、不驗證最新summary仍有效、不證明檔案存在，也不建立有效SignatureSubmission。不修改SchoolVerification的版本、核章指標、HasSubmittedSignature或SchoolSignatureEvidence；進度不能因Prepare成功而轉綠。

呼叫端仍須完成目前權限／期程／全校完成檢查、整組保存及讀回校驗，並在最終資料庫交易重新驗證快照，原子提交核章metadata、歷史與鎖定。對外成功只能在最終交易之後回傳。

AttemptId是**內部**恢復識別，不是把公開API的可選requestId改成必填。外部requestId到同一次AttemptId的持久映射、未提供requestId的處理、回應遺失後對帳、終止／清理狀態仍待整組協調接合。儲存失敗或取消不代表可刪日誌；這輪沒有過期、刪除或補完成操作，不自行決定歷史保留期限。

## SQL與驗證範圍

[前向遷移010](../src/IP.Verification.Infrastructure/Migrations/010-signature-upload-attempt.sql)新增`verification.SignatureUploadAttempt`，FK綁定校期；header限制版本、操作者、正數核章版本、1–5檔及最多4,194,394 bytes。既有九版腳本與資料不改寫。空schema回退將新表納入檢查與依賴順序；有業務資料不得回退。

[SQL實作](../src/IP.Verification.Infrastructure/SqlSignatureUploadJournal.cs)只使用既有IsolatedSqlDatabase連線護欄。交易取消或連線狀態不明時，不假設尚未提交；上層須恢復同AttemptId查證，不直接生成新一組檔案。timeout／deadlock等依既有持久層失敗契約處理。

[測試](../tests/IP.Verification.Sql.Tests/SignatureUploadJournalTests.cs)涵蓋SQL清單與真實隔離檔案的對應、同識別並行準備、異內容拒絕、跨主體／學校拒絕、清單損毀、INSERT故障回滾及v9前向升級失敗後恢復。這些是產品內部入口與隔離依賴實測，沒有正式IdentityServer、HTTP上傳或獨立業務驗收。

WI-11-0004已接合[整組保存與儲存觀察](signature-group-storage.md)：部分保存失敗保留清單與證據，同AttemptId重試並記錄結果；尚缺最終提交／鎖定與撤回競爭、公開requestId映射、修復／孤兒清理處置、歷史讀權／保留及X05正式儲存證據。WI-11維持PARTIAL，AC03／AC09／AC23及獨立複核未完成。
