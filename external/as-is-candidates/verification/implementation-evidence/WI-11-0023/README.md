# WI-11-0023 核章歷史探索 API

本輪接上 `ListSignatureSubmissions` 與 `GetSignatureSubmission` HTTP 入口，沿用 WI-11-0022 已裁定的 `ReadSignatureAttachment` 精確校期能力。清單回傳已保存提交與附件識別，單筆回傳原提交 metadata、檔案摘要、刪除標記及當下證據指標；既有附件 GET 可用識別下載未刪內容。沒有以「曾上傳」推定目前完成，也沒有把被刪檔內容提供給歷史入口。

分頁沿用專案 AES 保護的 page token，綁定操作者、校期學校與頁大小，包含已開始清單的提交版本上界及到期時刻。每頁讀取後重新核對目前讀權；token 本身不授權。內部 SQL keyset cursor 及提交歷史為不可變資料，後續新提交不混入已開始的分頁。`isCurrentPointer` 只表示逐筆讀取時的校期指標，不是整頁同一時間的進度快照，也不保證外部檔案仍存在。

`verification-logs.tar.gz` 保存隔離 SQL HTTP 業務情境、上傳／附件讀取回歸、CSharpTestRule 與 CSharpRule 原始輸出。新測試檔沒有 CTR 診斷。首次 CSR 指出新服務內的 private static helper 與 lambda 逸出，完整修改前原碼保留在 `SignatureHistoryListService.before-csr.cs.txt`；改為明確逐筆驗證後，新檔沒有 CSR 診斷。全專案 analyzer rebuild 仍因其他既有診斷失敗，不能標為整體 analyzer 通過。代表情境確認穩定分頁邊界、跨操作者 token 拒絕、從清單取得附件識別後讀取，以及刪除後仍留摘要而內容不可讀。正式專案 `dotnet build --no-restore` 通過。測試數量只描述執行範圍，不作品質指標。

所有資料變動限受護欄的本機 `VerificationMigration` SQL 容器與私有檔案目錄，現行資料庫沒有查詢或寫入。仍缺正式 IdentityServer 資源授權來源、正式同等檔案儲存及容量／備援實測、程序／網路故障恢復、完整業務驗收及獨立複核；WI-11 維持 PARTIAL。下一輪優先核對歷史清單的資料一致性及可觀察故障邊界，再處理正式接合所需證據。
