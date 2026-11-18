# WI-10 核章總表完成門檻與版本快照

已交付 Application 的 `GetAsync` 與 `ReadForDownloadAsync`、完整全校 snapshot 契約，以及隔離 SQL adapter。已接合 HTTP Get 及 [download 入口與文件協調](verification-summary-download.md)；正式版面 renderer 與檔案驗收尚待，未設定文件供應者時不提供下載。

## 業務與 legacy 對照

依 [API 審查稿](../../../external/as-is-candidates/verification/review/03-api-contract.md) 的 VerificationSummary／Get／Download、[資料驗收](../../../external/as-is-candidates/verification/review/04-data-and-acceptance.md) 及 WI-10-A01/A02：只有第一階段全校有適用表冊且目前全部完成，才可取得核章總表。個人只看到 3 張已完成，不代表全校 10 張中的另外 7 張可略過。問題備註仍算已檢核，備註原文必須進總表；撤回或資料版本不符則不算目前完成。零適用免核章，回 SignatureNotApplicable。

legacy [Preview](../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs) 取使用者 First 清單，並使用固定年度／期限；[列印 View](../../../slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml) 顯示校名、年度、期限、表冊名稱、完成狀態、問題備註與資料來源，後有承辦人／單位主管／校長核章格。這是現況參考，不將個人清單、固定年度、空清單解參考及曾有歷史回報即完成的行為照搬。

Q06 的正式版面、必要欄位／簽章位置與學校包／管理者全校包保留範圍，以及 X04 的獨立正式輸出樣本／一致版本供應仍未核定。本輪不製作替代 PDF／XLSX、不自行重寫表冊計算，也不宣稱畫面或輸出等價。

## 完整快照與一致性

repository 輸入只有校期 name，不能傳入個人可見表冊集合。輸出須在同一一致性讀取邊界取得：

- 校期核章要求版本、完整適用集合版本／來源版本／建立時間及預期表數。
- First 階段期程與版本、統一觀測時點。
- 全部目前適用表冊、各自設定、目前資料／回報版本與不可變回報內容。

每列重用既有 ReportCheckReadService 的目前有效回報判定，另核對與整校 root 的要求／集合／來源版本、時間、階段一致，檢查 name 與 reportId 不重複、不可變回報名稱／版本／資料／時間對得上、備註 UTF-16 有效。輸出不包含回報作者；歷史來源仍須具有有效作者識別，不能把不完整回報當完成。

任一列損毀、少列、版本混合或來源未知回 DataUnavailable；不假裝零表或只挑有效列。全部列先驗完整性，再判斷未完成，避免把損毀藏成一般待辦。預期表數為零且完整集合確定為空，才是免核章。已撤回項、目前資料與回報版本不同項回 ChecksIncomplete。這些讀取不改回報、核章或鎖定，也不授予逾期修改能力。

快照時效沿用明示的 SchoolProgressReadPolicy；未來或過期 snapshot 拒絕，來源查詢與再次驗權耗時也計入。generatedTime 是 snapshot 的觀測時間，以 UTC 表達，不以回應時間偽裝新鮮資料。

## 授權與錯誤

沿用既有精確校期 `DownloadSignatureSummary` 能力與 School-only 規則，Get 與條件讀取皆使用它。個別表冊 Read、Respond、校級進度 Read 或其他校期能力不能替代。每次讀取前後重新驗目前身分與有效指派，查不到校期也必須再次驗權。核章總表能力授權讀取該校完整 summary，不把個人表冊可見範圍當作分母。

Application 分清 InvalidRequest、Denied、AccessUnavailable、PersistenceUnavailable、NotFound、DataUnavailable、SignatureNotApplicable、ChecksIncomplete、SummaryOutdated。取消保留取消語意；未知例外不偽裝已知不存在或成功空結果。錯誤沒有 summary payload。

## 版本與後續下載接合

目前語意快照 ETag 綁定格式版本、校期、核章要求版本、完整適用集合／來源版本、First 期程政策版本及 UTC 時間、全部 entry 的表冊／設定／資料／回報版本／備註。entry 先以 canonical name ordinal 排序，使用結構化序列化後 SHA-256 形成不透明 ETag，避免分隔字元歧義。這是目前語意快照的 canonical 順序，**不是核定的列印排序**。

generatedTime、讀取者與資料列技術 ETag 不參與內容 ETag；相同語意內容重讀不因時間或 reader 不同而失效。撤回後重新回報即使文字相同，新的回報／要求版本仍使舊總表失效。資料、備註、適用版本或期程政策改變同樣不能沿用舊版本。

`ReadForDownloadAsync` 要求非空 ETag，重新走完整授權與全校門檻；目前完整但 ETag 不符回 SummaryOutdated，已撤回／需重驗則回 ChecksIncomplete。此結果只是目前驗證過的內容，**不是可跨請求使用的放行憑證**。後續 renderer 必須綁定核定的版面版本、名稱／來源／排序等外部內容版本，完成產檔後再次核對當前授權與版本，才能釋出 bytes；不能只在產檔前檢查一次。本輪不宣稱已解決實際產檔與下載間的競爭。

## 本輪證據與後續

[VerificationSummaryReadTests](../tests/IP.Verification.Api.Tests/VerificationSummaryReadTests.cs) 覆蓋 10／9 與個人 3 表、零適用、撤回／來源改變、完整性、精確授權與撤權、穩定／過期 ETag、備註與版本保留、時效、取消及依賴錯誤。這是 Application 合成快照驗證；完整 SQL／既有 HTTP 回歸不代表新的 summary 已接到 SQL 或 HTTP。

Application 證據見 [WI-10-0001](../../../external/as-is-candidates/verification/implementation-evidence/WI-10-0001.json)。同交易 SQL snapshot 已於下節接合，後續接 summary HTTP；實際版面與資料包仍受 Q06／X04 驗收門檻約束。正式來源、獨立複核及業務驗收仍 NOT_RUN。

## WI-10-0002：隔離 SQL 一致性讀取

`SqlVerificationSummaryReadRepository` 使用受控容器連線及單一 Serializable 交易，依既有期程、設定、校期、表冊、適用集合、歷史回報順序讀取。交易完成前保留讀取鎖定，最後以資料庫 UTC 時間標記整份快照；不逐筆呼叫各自建立交易的 Get。完整集合不接受個人可見清單參數，歷史僅取每張表冊目前指向的回報，保留備註原文及作者供完整性驗證。

校期不存在才回 null；已有校期但集合指標未知時回傳無效證據，由 Application 判為 DataUnavailable。集合預期數、實際成員數與成功讀取數分開保留，缺漏不能因 join 或篩選消失。已移除表冊保留資料但不納入目前集合；完整零集合仍免核章。讀取不新增歷史、核章、稽核或冪等紀錄。

SQL 逾時、死結與連線不可用轉為 PersistenceUnavailable；不自動重試。取消保留取消語意，交易與連線釋放後可重新讀取。目標 guard 失敗與未分類程式／完整性錯誤不偽裝成已知不存在。Application 在 SQL 完成後再驗授權。

[隔離 SQL 案例](../tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.Summary.cs) 驗證全校 10／9、目前回報與備註、撤回／資料改變後舊版本失效、集合與來源缺漏、已移除與零適用、期程結束／表冊關閉的唯讀行為、並行交易提交／回滾、撤權、取消、逾時及連線池恢復。合成並行交易是讀取一致性故障／版本模擬，不是允許修改不可變歷史的產品入口。

本輪證據見 [WI-10-0002](../../../external/as-is-candidates/verification/implementation-evidence/WI-10-0002.json)。SQL 使用合成資料與授權來源；HTTP、正式 IdentityServer、實際輸出、獨立樣本及獨立複核仍未驗收。後續接合 summary HTTP，再依 Q06／X04 接合輸出。

## WI-10-0005：Get HTTP 與受控 SQL 接合

`GET /v1/verificationPeriods/{period}/schoolVerifications/{school}/summary` 回傳 VerificationSummary 資源本體，沒有額外成功封裝。沿用既有 IdentityServer JWT／session、精確校期 DownloadSignatureSummary 能力及 School-only 規則；HTTP filter 先驗身分／範圍，Application 再於快照讀取前後驗權。單張表冊讀權或校級進度讀權不能替代核章總表能力。

啟用沿用 `VerificationProgress:Mode=Enabled` 與明示 MaximumSnapshotAgeSeconds；單筆總表不依賴分頁設定。Persistence 由既有 IsolatedSql 模式接合 SqlVerificationSummaryReadRepository；未設定時失敗關閉，沒有新增現行資料庫連線或登入系統。

Get 不接受 query 覆寫或 etag 條件，也不從 body 取得身分／學校／分母。輸出包含 name、school／period識別、signatureRequirementRevision、etag、generatedTime及entries。Int64要求／回報版本以十進位字串輸出；generatedTime沿用UTC RFC3339格式，精度保留至資料庫時間刻度。備註原文保留，回報作者不輸出。語意etag在內容不變時穩定；沒有提供下載URL或檔案成功宣告。

| 條件 | HTTP／ErrorInfo.reason |
| --- | --- |
| 輸入無效／含query | 400 INVALID_ARGUMENT／REQUEST_INVALID |
| 學校仍有目前未完成表冊 | 400 FAILED_PRECONDITION／CHECKS_INCOMPLETE |
| 已知完整零適用集合 | 400 FAILED_PRECONDITION／SIGNATURE_NOT_APPLICABLE |
| 未登入／缺精確能力 | 401 IDENTITY_REQUIRED／403 ACCESS_DENIED |
| 已知校期不存在 | 404 NOT_FOUND／RESOURCE_NOT_FOUND |
| 總表功能／資料庫未設定 | 503 VERIFICATION_SUMMARY_UNAVAILABLE／PERSISTENCE_UNAVAILABLE |
| 全校快照證據不完整 | 503 UNAVAILABLE／VERIFICATION_SUMMARY_DATA_UNAVAILABLE |
| 授權／身分來源不可用 | 沿用503 ACCESS_SOURCE_UNAVAILABLE／IDENTITY_UNAVAILABLE |
| 非預期錯誤 | 500 INTERNAL_ERROR，沿用安全追蹤識別，不外露依賴細節 |

成功與錯誤皆 no-store。Get 每次重新驗權及讀取，不以 If-None-Match 回304略過授權／版本檢查；etag僅為資源內容版本，未宣稱HTTP回應bytes的快取驗證器。

[OpenAPI](verification-summary.openapi.json)於WI-10-0005先交付Get，後於WI-10-0009加入DownloadVerificationSummary；下載接合與限制見[下載協調](verification-summary-download.md)。文件驗證是結構檢查，不宣稱完整AIP認證。既有資料包不因本次總表Get而被加上全校完成門檻。

[HTTP案例](../tests/IP.Verification.Api.Tests/VerificationSummaryApiTests.cs)僅補傳輸獨有的精確字串／時間、錯誤映射、無query、授權代表、未設定與取消；完整角色／不一致快照矩陣留在既有Application測試。[SQL接合案例](../tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SummaryHttp.cs)用產品Program／Controller／DI及真實容器SQL，驗全校10／9拒絕、全部完成後Get、撤回與新回報後重新驗證、SQL讀取中撤權不洩漏。Host使用合成JWT／session／授權來源，並非正式IdentityServer驗收。

本輪證據見 [WI-10-0005](../../../external/as-is-candidates/verification/implementation-evidence/WI-10-0005.json)。正式輸出、資料包、Q06／X04樣本及獨立複核仍待；Get完成不代表WI-10結案。
