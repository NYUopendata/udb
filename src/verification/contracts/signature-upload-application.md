# 整組核章上傳應用

WI-11-0008 將[請求綁定](signature-request-binding.md)、[整組保存](signature-group-storage.md)及[最終提交](signature-submission-transaction.md)接成單一應用操作。上傳成功即完成該次核章提交，不增加「確認完成」步驟。此文件保留當輪實作順序；[後續裁定](../../../external/as-is-candidates/verification/review/decisions-signature-replacement.md)允許截止前重傳、刪除單檔及修改檢核，單次上傳不鎖住學校。

## 執行流程

[SignatureUploadService](../src/IP.Verification.Application/SignatureUploadService.cs)接受校期、要求版本、summaryEtag、整組實際檔案bytes與可選requestId。順序如下：

1. 驗證校期、操作者、UUIDv4、整組限制與metadata，於第一次await之前複製整組內容；長度與SHA-256由服務端計算，不接受前端宣告值作證據。
2. 只驗證當前UploadSignature能力與精確校期，不額外要求DownloadSignatureSummary能力。
3. 唯讀查找相同requestId及語意內容的綁定。異內容立即回RequestIdReused，不產生新清單。
4. 查找原成功收據。已成功重送須當前仍有上傳權限，但不重新要求「尚未上傳」、原期程仍開放或原總表仍為當前版本；返回原結果且不重寫檔案。
5. 尚未成功時，唯讀確認目前上傳資格：原生核章歷史一致、完整適用表冊皆完成、第一階段作業期間有效、要求版本與summaryEtag一致。截止前已核章學校仍可提交新完整組；資格不符不新增綁定、清單或檔案。
6. 必要時提交requestId綁定及manifest，沿用整組保存服務寫入每檔並讀回校驗，保存儲存觀察。部分檔案成功不算核章成功。
7. 最終提交交易重新檢查權限、校期快照、檔案、期程，原子保存核章收據、證據、稽核並切換目前有效組。只有Committed／Replayed可回Success；不因上傳而鎖住截止前操作。

成功結果保留原收據及固定檔案metadata，供後續HTTP投影；不回傳檔案內容或儲存路徑。Replayed是內部結果標記，不是新增的公開資源欄位。

## 共用資格與恢復

[SqlSignatureSubmissionRepository](../src/IP.Verification.Infrastructure/SqlSignatureSubmissionRepository.cs)的InspectAsync與CommitAsync共用同一套資格規則。Inspect維持一致讀取交易，取得完整快照、核章事實及原收據，不寫資料、不存取檔案；ReadyToStore只是當時資格，不能代替最終交易重新驗證。Commit保留原有校期排他鎖與晚期截止檢查。

[SqlSignatureUploadRequestJournal](../src/IP.Verification.Infrastructure/SqlSignatureUploadRequestJournal.cs)的FindRequestAsync與PrepareRequestAsync共用綁定完整性檢查。Find不建立或更新紀錄，沒有requestId或沒有綁定時回null；到期但仍保留的綁定仍可恢復。兩次請求同時查不到時，後續Prepare仍以SQL交易序列化，只產生一個清單。

部分存檔、提交回滾或取消後，保留原嘗試與檔案，使用相同requestId及內容恢復。相同請求並行時可能有多筆儲存觀察，但有效核章收據及要求版本只生效一次。取消不吞掉OperationCanceledException；儲存階段會依原機制嘗試留下Cancelled觀察。

成功收據重播是「原操作已提交」的證明，不是目前檔案仍可讀、目前核章仍有效的保證。當前進度仍經[原生證據校驗](native-signature-evidence.md)；重播不自動補檔或解鎖。

## 驗證範圍

[八項隔離SQL應用情境](../tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureUploadApplication.cs)涵蓋：

- 整組成功立即鎖定；模擬未收到成功回應後，以新服務實例重送，截止後仍回原收據、不碰檔案；異內容及撤權分別拒絕。
- 第二檔保存失敗保留第一檔且不完成；重送沿用原清單及檔案識別。
- 最終稽核INSERT故障回滾核章與鎖定；檔案保留，重試只提交一次。
- 未完成、過期總表、非法輸入、拒絕授權、未開始／已截止、零適用及未知核章歷史，均不準備新檔案。
- 檔案保存期間撤回先提交，最終上傳拒絕；重送不額外寫檔。
- 第一請求在保存前受控等待，第二請求完成，第一恢復後得到同一收據；只有一組檔案與一筆提交。
- 第一檔後取消有觀察紀錄且無有效核章，新呼叫可恢復原嘗試。
- 第一次驗權時外部修改原輸入陣列，已擷取的內容與checksum仍保持一致。

使用真實受護欄限制的SQL容器及私有本地檔案，身份／資料為合成fixture，透過應用入口執行。回應遺失以丟棄首次呼叫結果並建立新服務實例模擬，未宣稱網路中斷、跨程序終止或產品HTTP驗收。既有最終提交的兩種撤回競爭順序、晚期截止、缺檔與撤權案例仍須回歸。

schema v11不變，既有案例及問題測試原始碼保留。本輪未新增傳輸協定、正式登入、歷史檔下載／保留政策、補完成或自助解鎖；解鎖後重新核章由WI-12接合。WI-11仍PARTIAL，下一輪接公開Create HTTP、依賴註冊、輸入與錯誤映射；正式儲存、完整AC03／09／23與獨立複核尚未完成。
