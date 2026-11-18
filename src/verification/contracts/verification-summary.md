# WI-10 核章總表完成門檻與版本快照

本輪交付 Application 的 `GetAsync` 與 `ReadForDownloadAsync`、完整全校 snapshot repository 契約及合成測試。尚無新的 SQL adapter、HTTP summary 路由、版面 renderer 或可下載檔案；不得把 Application 成功結果當作下載已交付。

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

完整證據見 [WI-10-0001](../../../external/as-is-candidates/verification/implementation-evidence/WI-10-0001.json)。下一輪接合同交易 SQL snapshot，再接 summary HTTP；實際版面與資料包仍受 Q06／X04 驗收門檻約束。正式來源、獨立複核及業務驗收仍 NOT_RUN。
