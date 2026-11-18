# 核章上傳請求的持久綁定

WI-11-0007。接續[上傳清單](signature-upload-journal.md)、[整組檔案保存](signature-group-storage.md)與[最終提交](signature-submission-transaction.md)。本輪提供內部持久介面；公開HTTP上傳及應用協調尚未接合。

## 同一次請求恢復同一組檔案

`ISignatureUploadRequestJournal.PrepareRequestAsync` 接受已驗證操作者、校期、核章要求版本、summaryEtag、依順序排列的完整檔案metadata及可選UUIDv4 requestId。檔案長度與SHA-256必須由呼叫端依持有的實際bytes計算。呼叫端每次仍須驗證當前UploadSignature權限，不能以找到綁定取代驗權；新增上傳須檢查作業資格。已成功的同請求重送，應於驗權後恢復原成功收據，不能因上傳已鎖定而拒絕原結果。

有requestId時，去重鍵涵蓋issuer、subject、內部PrepareSignatureUpload操作、校期及requestId。LegacyUserKey不作主體識別；重送仍保留首次準備時的操作者紀錄。語意內容涵蓋要求版本、summaryEtag及檔案順序、名稱、媒體型別、實際大小與checksum；checksum先正規化。

- 新請求：伺服器產生AttemptId與檔案識別，在同一SQL交易提交綁定及完整manifest；之後才允許寫檔。
- 同鍵同內容：返回原manifest、AttemptId、檔案識別、建立時間及操作者。部分檔案已保存時，可依既有檔案介面確認原內容後續存。
- 同鍵異內容：Conflict，不返回舊manifest，不改綁定。公開入口後續須對應REQUEST_ID_REUSED。
- 未提供requestId：每次產生新的內部AttemptId，不承諾一般重送去重；最終核章要求唯一性仍由提交交易保護。
- 校期不存在：SchoolNotFound，不新增綁定或manifest。
- 綁定、manifest或兩者關聯損毀：拒絕恢復，不把損毀視為不存在，不另建一組。

## 交易與期限

[SQL實作](../src/IP.Verification.Infrastructure/SqlSignatureUploadRequestJournal.cs)沿用schema v11的IdempotencyRecord，獨立內部操作名稱避免與最終CreateSignatureSubmission成功收據混淆。ResponseJson只保存版本、AttemptId及manifest完整雜湊，**不是對外成功結果**。讀取比對去重鍵所有欄位、原始語意雜湊、manifest雜湊及原操作者／校期，不能只相信有效JSON。

交易按校期根、去重鍵、manifest順序鎖定，綁定INSERT失敗時manifest一起回滾。既有PrepareAsync抽出共用交易內實作，仍可獨立保存內部AttemptId。不修改學校版本、核章指標、完成狀態或核章歷史。

最短保證期限由建構參數明確提供，使用資料庫UTC；沒有將候選24小時改成既定規則。本輪不提供清理器。**已到期但仍存在的綁定仍恢復原嘗試**，不能僅憑時間已過就忽略可能已有檔案的上傳。未來清理必須先對帳未完成嘗試、檔案與核章收據，並依核定保留政策處理；不得將一般到期快取清理無條件套用到這個內部操作。目前其他命令的到期刪除均限其完整KeyHash，不會清除此操作。

綁定提交後若回應遺失，有requestId的客戶端再次提交相同內容可恢復原清單；無requestId時不作此保證。最終提交成功收據重播、失敗後恢復、錯誤對外映射仍需由完整上傳應用接合；應用層還需唯讀查找既有綁定，區分成功重送與新增準備，避免先按新增作業資格拒絕重送。本介面不直接保存檔案、不公開下載、不自動解鎖、不將準備成功當成全校核章完成。

## 驗證與未完成邊界

[六項SQL情境](../tests/IP.Verification.Sql.Tests/SignatureUploadJournalTests.RequestBinding.cs)驗證同鍵並行只建立一次、實際部分寫檔後以新repository／provider恢復原識別、內容各欄位衝突、主體與校期隔離、無requestId、故障回滾、到期但保留的綁定、損毀拒絕及非法輸入。使用受護欄限制的隔離SQL容器與合成檔案；不是正式身分、產品HTTP上傳、程序終止或正式儲存驗收。

新增測試曾因partial類別helper同名而無法編譯；[原始碼及診斷](../../../external/as-is-candidates/verification/implementation-evidence/test-problem-sources/development/WI-11-0007/README.md)已保存。修正前建置失敗不列為產品行為RED。沒有刪除原測試或展開參數組合增加案例數。

WI-11維持PARTIAL。仍缺完整上傳應用／HTTP、最終成功回應遺失的入口驗證、歷史檔讀權及保留裁定、正式同等儲存、AC03／09／23與獨立複核；解鎖後重新核章由WI-12接合。
