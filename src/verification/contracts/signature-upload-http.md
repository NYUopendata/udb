# 核章整組上傳 HTTP

WI-11-0009；接合[完整上傳應用](signature-upload-application.md)。本輪提供Create入口及明確啟用的隔離儲存DI，沒有歷史下載／清理、解鎖、UI或正式部署。

## 請求與回應

`POST /v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions`

依[AIP-133](https://google.aip.dev/133)，parent位於路徑，body直接是資源，不再包一層signatureSubmission；成功200回SignatureSubmission。可選UUIDv4 requestId放query，依[AIP-155](https://google.aip.dev/155)綁定目前主體、校期及完整語意內容。未提供時不承諾一般重送去重；截止前以新完整組再次提交會切換目前有效核章，原組留歷史。

| 位置 | 欄位 | 規則 |
|---|---|---|
| body | signatureRequirementRevision | 必填正整數，支援精確int64十進位字串或整數JSON；回應固定字串 |
| body | summaryEtag | 必填、僅輸入；須與當前全校總表一致 |
| body | files | 必填、1–5筆有序整組 |
| files元素 | displayName、contentType | 必填字串；不新增副檔名／MIME白名單，名稱僅作顯示。displayName 含 emoji 時回 400 REQUEST_INVALID，在預留 attempt 之前就拒絕（使用者裁定 2026-11-24；判定同 `EmojiTextPolicy`，見 pre-upload-check-commands.md） |
| files元素 | content | 必填、僅輸入、base64編碼實際bytes；不可為空 |
| 回應 | name、actor、createTime、state | 伺服器產生；首次成功state=CURRENT，重送回原成功資源 |
| 回應files元素 | attachmentId、sizeBytes、sha256 | 伺服器固定識別、實際bytes長度與SHA-256；另保留名稱及宣告媒體型別 |

依[AIP-203](https://google.aip.dev/203)，body的name／actor／createTime／state及files內attachmentId／sizeBytes／sha256視為輸出欄位，輸入時忽略，不接受為權威值。未知欄位、重複輸入欄位、錯誤或重複query、格式不符均拒絕。回應不包含content、summaryEtag、requestId、內部AttemptId或磁碟路徑。actor由既有IdentityServer驗證後的伺服器feature取得。

## 有界傳輸

[JSON讀取器](../src/IP.Verification.Api/Transport/SignatureUploadJson.cs)接受未壓縮UTF-8 application/json或application/*+json。HTTP總容量上限為**6,291,456 bytes（6 MiB）**，這是K03的小檔傳輸實作預算，不取代[已確認檔案限制](../../../external/as-is-candidates/verification/review/decisions-signature-upload.md)。最大合法單組base64約5.59MB，其餘空間容納JSON與metadata；不接受無上限metadata或編碼空白。

有Content-Length時可先拒絕；讀取串流仍實際累計，沒有長度時最多讀到上限加一個byte即拒絕。另設定ASP.NET請求上限；JSON深度最多32。解碼後每檔及整組仍不得超過**4,194,394 bytes**，包含剛好上限；不以客戶端sizeBytes／checksum代替實際內容。

輸入解析之前先經既有IdentityServer登入狀態與精確UploadSignature授權。通過HTTP輸入後，應用仍重新驗權與查證全校條件；只授予UploadSignature即可上傳，不額外要求下載能力。附件不公開為靜態網站資源，也不因contentType為HTML而執行或呈現。

## 設定與失敗語意

[DI](../src/IP.Verification.Api/SignatureUploadRegistration.cs)沿用VerificationSignatures：Mode=IsolatedLocal、絕對私有RootPath及明確DependencyTimeoutSeconds，必須搭配VerificationPersistence.Mode=IsolatedSql與既有DB護欄。預設Unconfigured回503，不進行保存。核章上傳及目前進度校驗共用同一ISignatureFileStore；原有web root／路徑別名檢查繼續生效。

DependencyTimeoutSeconds用於完整應用操作期限及原有檔案／觀察依賴期限；HTTP讀取仍使用呼叫者取消及主機傳輸控制。內部期限取消回503；呼叫者斷線取消不製造成功回應。逾時不代表交易一定未提交，提供requestId時應以相同內容重送查證，不刪除嘗試或補完成。

| HTTP | ErrorInfo.reason | 含義 |
|---|---|---|
| 400 | REQUEST_INVALID、REQUEST_ID_REUSED | 欄位／檔案限制不符，或相同識別用於不同內容 |
| 400 | CHECKS_INCOMPLETE、SIGNATURE_NOT_APPLICABLE、SUMMARY_OUTDATED | 全校資格或核章快照不符 |
| 400 | PERIOD_NOT_OPEN、PERIOD_CLOSED、SIGNATURE_LOCKED | 期程或其他實際鎖定條件拒絕提交；不能只因曾上傳而拒絕截止前重傳 |
| 401／403 | IDENTITY_REQUIRED／ACCESS_DENIED | 沿用身分及精確校期授權 |
| 404 | RESOURCE_NOT_FOUND | 已驗權範圍內找不到校期／嘗試 |
| 413／415 | SIGNATURE_REQUEST_TOO_LARGE／SIGNATURE_MEDIA_TYPE_UNSUPPORTED | HTTP容量或傳輸格式不符 |
| 503 | SIGNATURE_UPLOAD_UNAVAILABLE、SIGNATURE_FILES_UNAVAILABLE、SIGNATURE_DATA_UNAVAILABLE | 未設定、內部期限、整組保存／讀回或資料驗證不可用 |
| 503 | PERSISTENCE_UNAVAILABLE、ACCESS_SOURCE_UNAVAILABLE、SIGNATURE_FILE_CLEANUP_REQUIRED | 既有依賴不可用或需對帳 |
| 500 | SIGNATURE_FILES_INVALID、INTERNAL_ERROR | 檔案完整性異常或未預期故障；不揭露SQL訊息、儲存路徑或檔案內容 |

所有入口回應no-store。成功後立即形成目前有效核章；截止前仍可依權限修改檢核、再次上傳或刪除目前組內單檔，狀態依有效證據重算。[後續裁定](../../../external/as-is-candidates/verification/review/decisions-signature-replacement.md)取代本文件原先的上傳即鎖定規則。成功重送回原資源不等於目前證據仍有效。正式完整錯誤／傳輸壓力量測與歷史資源狀態仍須後續驗收。

## 證據邊界

[八項HTTP情境](../tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureUploadHttp.cs)使用產品Program、真實容器SQL及私有檔案：整組上傳／實際actor／輸出欄位忽略／重送／進度轉綠／撤回受鎖、可選requestId、五檔精確容量與int64最大值、非法請求與傳輸邊界、第二檔故障恢復、最終SQL故障回滾與訊息清理、未設定與過期總表、依賴逾時後重送。

JWT由fixture簽章，session及授權來源是替身；HTTP為TestServer，無Content-Length測試是串流HttpContent。不是正式IdentityServer、真實TCP／Kestrel傳輸、網路中斷、程序終止或壓力驗收。K03已有小檔接合與實際容量證據，仍不宣稱正式傳輸方案或吞吐量驗收。

測試複查辨識的錯誤預期、非單一失敗因素案例，均保留[原始碼與診斷](../../../external/as-is-candidates/verification/implementation-evidence/test-problem-sources/development/WI-11-0009/README.md)。未刪除既有測試，也未把測試預期錯誤當產品缺陷。

WI-11仍PARTIAL；尚缺程序／網路中斷、正式同等儲存、歷史讀權與保留裁定、完整AC03／09／23及獨立複核。解鎖後重新核章仍由WI-12處理，沒有從本輪推導正式發布授權。
