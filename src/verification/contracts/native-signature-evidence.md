# 原生核章證據與進度讀取

WI-11-0006，接續[最終提交交易](signature-submission-transaction.md)，讓既有Get／ListSchoolVerification在核章成功且整組檔案可校驗時回COMPLETED／SUBMITTED。這是API進度語意；UI尚未實作，未宣稱正式儲存或業務驗收完成。

## 確認的對象

[SqlNativeSignatureEvidenceVerifier](../src/IP.Verification.Infrastructure/SqlNativeSignatureEvidenceVerifier.cs)只確認呼叫端已捕獲的完整SignatureEvidenceObservation，不改抓較新的校期版本。它查驗同校期、同EvidenceId的原生提交與證據，精確比較核章要求、提交要求、資源參照、觀察時間與來源版本。

接著查驗不可變manifest：主體、校期、要求版本、總表etag、完整manifest hash及時間必須和原生收據一致；manifest內每個檔案識別與metadata也由既有decoder驗證。原生SourceRevision必須綁定同一manifest hash；只存在非空reference或一筆成功觀察都不夠。

本版只確認目前v11建立的原生首次提交觀察，ObservedRequirementRevision等於SubmittedRequirementRevision。未知來源、舊站匯入證據、缺少原生收據或解鎖／來源異動後的新觀察，不能擅自轉成可信原生提交；後續WI-12／13須建立相應觀察契約。

SQL只讀取不可變提交、證據及manifest，不讀取當前SchoolVerification。使用一致性交易完成比對後，釋放SQL連線與鎖，才逐檔讀回實體內容並獨立比較長度與SHA-256。若校期在這期間改變，驗證仍只支持原先捕獲的觀察，不把新校期版本混入舊進度快照。既有應用服務繼續檢查snapshotTime、freshness及目前查詢權限。

## 進度與失敗語意

| 狀況 | 讀取結果 |
|---|---|
| 全校檢核已完成，尚未核章提交 | IN_PROGRESS／AWAITING_SIGNATURE，對應黃色 |
| 原生整組提交已成功，證據與所有實體檔校驗通過 | COMPLETED／SUBMITTED，對應綠色 |
| 任一檔缺少、不可讀、checksum不符或證據綁定不符 | 資料異常，不回業務完成色；Get／List沿用503 SCHOOL_PROGRESS_DATA_UNAVAILABLE |
| 儲存未設定、依賴逾時或可辨識SQL不可用 | 驗證未確認，不能當成沒有提交或完成 |
| 校期零適用 | 仍依既有完整集合判斷NOT_REQUIRED；不新增核章義務 |

失敗不改HasSubmittedSignature、目前證據指標、收據、稽核或歷史，也不能解鎖學校。檔案恢復且重新通過整組校驗後，讀取可再次顯示完成；沒有永久快取先前通過結果。本介面不提供附件下載，亦不授予上傳、修復或刪檔權。

SQL及檔案共用明確的依賴期限。呼叫者取消照常傳遞；依賴自身逾時回未確認。只將已知檔案／連線不可用與manifest內容損毀視為證據未確認，目標資料庫護欄、非預期程式錯誤仍保留錯誤，不能偽裝資料不存在。

## 產品設定與隔離

[DI註冊](../src/IP.Verification.Api/SignatureEvidenceRegistration.cs)使用VerificationSignatures：

- Mode預設Unconfigured，維持拒絕確認；啟用值為IsolatedLocal，且VerificationPersistence必須為IsolatedSql。
- RootPath必須為絕對路徑，位於web root之外；儲存或web root及祖先路徑含symbolic link／reparse point時拒絕設定，避免僅靠字串比較被別名繞過。
- DependencyTimeoutSeconds必須明確為有效正值；沒有自訂隱藏預設期限。
- 未設定、非法路徑或期限不合法不會自動降級為可信核章。錯誤訊息不包含儲存路徑或連線祕密。

本輪不變更部署設定、不操作正式資料庫、不增加HTTP路由。LocalSignatureFileStore仍要求維運提供受控私有目錄；這不是對同OS帳號的任意並行改檔或任意新增靜態檔案路由作安全保證。正式部署需驗證實際web／檔案權限邊界。

## 驗證與剩餘工作

[SQL及產品HTTP測試](../tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.NativeSignatureEvidence.cs)使用真實隔離DB與本地檔案，經原生提交後驗Get／List完成語意、未設定拒絕確認、缺檔不解鎖、恢復後可確認；另驗精確觀察綁定、manifest／收據損毀、期限／取消／錯誤DB護欄，以及relative root、無效timeout、web root與web root符號連結的啟動拒絕。身分token與session回應是合成fixture，查詢走產品Program／DI及既有授權入口。

本輪沒有新增一般測試矩陣，既有測試只擴充fixture設定入口與暴露其私有測試目錄供故障注入，不移除原案例。測試內刪檔只模擬私有fixture檔案遺失，產品沒有刪檔操作。

尚缺整組上傳應用與HTTP入口、公開可選requestId映射、上傳程序終止／回應遺失對帳、解鎖後重新核章、正式IdentityServer與儲存證據、歷史讀權／保留及獨立複核。WI-11維持PARTIAL；正式同等儲存驗收、完整AC及UI仍未完成。
