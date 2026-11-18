# WI-10 核章總表下載協調

依據：[總表門檻與語意版本](verification-summary.md)、[DownloadVerificationSummary API 審查稿](../../../external/as-is-candidates/verification/review/03-api-contract.md)、[內容供應邊界](../../../external/as-is-candidates/verification/interfaces/content-storage-notification.md)。已交付 Application 協調、產品 HTTP download 入口及隔離接合測試；尚無正式 renderer 或可驗收的核章檔案。未設定文件供應者時明確拒絕下載。

## 能力與責任

下載接收已驗證 actor、總表 name 與期望 etag。先透過既有總表讀取用例，確認精確校期權限、完整適用集合、全部目前完成及指定版本。拒絕時不呼叫文件供應者。此流程不改檢核、核章、鎖定或歷史。

固定注入的可信文件供應者只收到已驗證的完整總表內容，不收到登入 actor、任意 URL、實體路徑或使用者指定反射型別。供應者負責核定版面及外部內容，不能用個人可見清單或查詢時的「最新資料」取代指定快照。

文件回覆須包含：

- 總表完整名稱與語意 etag，兩者必須與要求完全相同。
- 不透明 contentVersion，代表實際使用的版面、名稱、排序及外部內容來源版本；同一版本不得指向不同內容定義。
- mediaType、完整內容 bytes 及對這些 bytes 計算的 SHA-256。

contentVersion 與總表 etag 是不同責任。前者由供應者識別外部內容是否仍適用，後者由檢核服務識別校期、適用表冊、目前回報、備註及期程政策。SHA-256 則檢查實際 bytes 與供應者宣告的一致性，不能代替逐欄業務比對或證明列印版面正確。

## 交付前核對

1. 讀取並驗證目前總表與客戶端指定 etag；任何失敗保留既有分類。
2. 供應者依該內容產生文件。缺少供應內容或已知供應故障為 DocumentUnavailable，不回傳成功空檔。
3. 驗證名稱、etag、非空外部版本及內容、mediaType，並檢查明示的記憶體處理上限。複製 bytes 後計算 SHA-256，與宣告值比對。失敗為 DocumentInvalid。
4. 以同一總表及 contentVersion 詢問供應者是否仍為適用外部版本；已變更為 DocumentOutdated。
5. 所有供應者 I/O 完成後，再重新讀取目前總表及授權。若撤權、撤回、資料或要求版本改變，回傳對應的總表拒絕原因，文件欄位為空。即使先前遇到已知供應故障，也不能以供應故障掩蓋最後的授權拒絕。
6. 所有條件通過才回傳已複製且驗證的 bytes 及其版本、mediaType、checksum；不直接回傳供應者持有的緩衝區。

mediaType 必須是可解析的明確媒體型別，不能含控制字元或萬用字元；此檢查不是核定 PDF／HTML／其他格式的業務裁定。記憶體上限由呼叫端明示正整數，沒有預設數字；它是此緩衝實作的資源設定，不是 Q05 上傳格式／容量政策。供應者亦須在配置上限內產生內容，不能依賴已分配完超大內容後才拒絕來保護資源。

取消會保留取消語意，包括供應者同時回報已知故障的情況；未知例外交由上層錯誤處理，不偽裝已知不可用。任一非成功結果皆不攜帶文件。

## 一致性界線與後續入口

成功表示外部內容在產檔後核對時仍適用，且總表在最後讀取時符合目前狀態與授權。兩個來源不是同一個分散式交易；不宣稱鎖住外部版面、權限或資料直到使用者收完檔案，也不能撤回已交付的 bytes。

回傳結果只供當次請求立即交付，不能快取成跨請求放行憑證。HTTP 入口沿用 no-store、直接使用本次協調結果及安全錯誤映射，不回傳未經驗證的儲存位置。若需要串流大型檔案，須提供具版本約束的儲存／串流邊界，不得用本輪的記憶體緩衝結果宣稱已完成大型檔案串流驗收。

Q06 版面與資料包範圍、X04 正式供應者與獨立樣本仍待。沒有自行決定核章位置、格式或資料包功能，也沒有將一般資料包套用核章總表完成門檻。正式接合須另證明 contentVersion 的實際來源、跨期版本正確，以及逐列逐欄、排序、備註與版面符合核定結果。

## 本輪驗證

[下載協調測試](../tests/IP.Verification.Api.Tests/VerificationSummaryDownloadTests.cs)使用實際 Application 授權／總表用例與合成 repository、文件供應者及 bytes。驗證前置拒絕不產檔、產檔中變更拒絕、外部版本變更、校期／etag 綁定、checksum、內容上限、媒體型別、取消、已知與未知供應錯誤，以及供應者緩衝區異動不改變已驗證內容。

既有總表測試保留完整權限及全校完成矩陣；本輪只補下載協調的差異，不複製全部底層矩陣。測試 bytes 沒有列印版面意義，測試用三個 bytes 上限也不是部署政策。實際執行與限制見 [WI-10-0007](../../../external/as-is-candidates/verification/implementation-evidence/WI-10-0007.json)。WI-10 保持 PARTIAL。

## WI-10-0009：HTTP、DI 與 SQL 接合

`GET /v1/verificationPeriods/{period}/schoolVerifications/{school}/summary:download?etag=...`，使用既有 IdentityServer 身分與精確校期核章總表能力。query只接受一個小寫`etag`，值不可空白；不接受重複參數、其他query欄位或request body。opaque etag必須URL編碼後傳遞，不trim或重組。未登入／越權在query處理及資料讀取之前拒絕。

`VerificationSummaryDownload:Mode`預設`Unconfigured`。設定`Enabled`必須明示正整數`MaximumDocumentBytes`，並啟用既有`VerificationProgress`。DI預設文件供應者永遠回報不可用；正式供應者需由受信任程式註冊，不從設定字串反射任意型別或下載任意URL。

成功回傳本次已驗證的完整bytes與供應者媒體型別，使用`Content-Disposition: attachment`、服務端固定basename `verification-summary`及`X-Content-Type-Options: nosniff`。basename未添加推定格式的副檔名，不接受供應者或用戶傳入檔名／路徑。成功與錯誤都`no-store`；沒有HTTP ETag／Last-Modified，Range及If-None-Match不能使入口回206／304略過完整驗證。

| 情境 | HTTP與原因 |
| --- | --- |
| query／body／name不合法 | 400 INVALID_ARGUMENT／REQUEST_INVALID |
| 指定總表etag與目前完整內容不同 | 409 ABORTED／ETAG_MISMATCH；沿用API審查稿的條件版本規則 |
| 全校尚未完成／已知零適用 | 400 FAILED_PRECONDITION／CHECKS_INCOMPLETE或SIGNATURE_NOT_APPLICABLE |
| 產檔後外部版面／來源版本失效 | 400 FAILED_PRECONDITION／SUMMARY_OUTDATED；與query etag不符分開 |
| 未登入／撤權或越權 | 401 IDENTITY_REQUIRED／403 ACCESS_DENIED |
| 目前校期已知不存在 | 404 RESOURCE_NOT_FOUND |
| 下載或總表讀取功能未設定 | 503 SUMMARY_DOWNLOAD_UNAVAILABLE |
| 文件供應者未設定／已知不可用 | 503 SUMMARY_DOCUMENT_UNAVAILABLE |
| 文件校期、版本、媒體型別、處理上限或checksum無法驗證 | 503 SUMMARY_DOCUMENT_INVALID |
| 授權、儲存或快照證據不可用 | 沿用503 ACCESS_SOURCE_UNAVAILABLE、PERSISTENCE_UNAVAILABLE或VERIFICATION_SUMMARY_DATA_UNAVAILABLE |
| 未知例外 | 500 INTERNAL_ERROR，安全追蹤識別；不回傳依賴內容 |

錯誤回傳既有JSON error封裝，不附檔案Content-Disposition，不洩漏部分檔案或實體位置。取消傳到文件供應者，取消後相同client可重新發出完整請求。

[OpenAPI](verification-summary.openapi.json)記錄Get及download。媒體型別使用binary內容宣告，未藉OpenAPI核定正式文件格式；文件檢查不等於AIP認證。

[HTTP測試](../tests/IP.Verification.Api.Tests/VerificationSummaryDownloadApiTests.cs)驗證附件bytes、傳輸輸入、授權代表、錯誤、預設不可用及取消；[SQL接合測試](../tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SummaryDownloadHttp.cs)使用產品Program／DI與真實隔離SQL、合成JSON文件供應者，核對完整兩表與備註、產檔中實際撤回後拒絕、重新回報後舊etag拒絕與新版本成功。合成JSON僅證明內容傳到HTTP，沒有宣稱它就是核章版面。

實際驗證見[WI-10-0009](../../../external/as-is-candidates/verification/implementation-evidence/WI-10-0009.json)。正式IdentityServer接合、正式文件供應者、Q06／X04、業務驗收及獨立複核仍待。
