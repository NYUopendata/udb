# 行政檢核錯誤 Excel：舊版盤點與獨立命令設計

> 2026-11-06 行政覆核變更：以[行政覆核契約](administrative-review.md)為本次新規則。原版減行政版為 N，其餘本批錯誤為 Y；SBR 匯出及原因彙整只取 Y。原 internal 五類納入分校及彙總，internal 檔另行保留。下文 I39–I41 是歷史盤點，不再代表目前的分檔與 ACTIVE 政策。
>
> 2026-11-09 更新：
> - **網址覆核改以 SBR_IMPORT_ERROR 為準。** 某來源本批已有網址檢查錯誤時，網址表只匯出這些錯誤中 ACTIVE=Y 的資料列，不採用封存的可達性結果；本批沒有網址檢查錯誤的來源，才改用封存結果。網址檢查訊息只出現在網址表，不再併入欄位格式表的錯誤原因。舊的三張網址表不再被匯出讀取。
> - **新增 5 張表，排在舊 16 張之後。** 舊表的欄序與欄名不變，新版 CLI 寫入 SBR 的每一種錯誤都對應到一張表：
>
> | 表名 | 來源 | 列粒度 |
> |---|---|---|
> | 學校資料錯誤 | SYS_B_UNIVERSITY；SYS_B_UNIVERSITY_DETAIL、SYS_B_UNI_TEA、SYS_B_TEACHER 中 DATA_KEY 空白的學校層級錯誤 | 每校 1 列，錯誤原因合併 |
> | 校區資料錯誤 | SYS_B_UNIVERSITY_AREA | 每個校區 1 列；學校層級錯誤（無校本部等）另成 1 列，校區欄位空白 |
> | 學院資料錯誤 | SYS_B_COLLEGE、SYS_B_COLLEGE_GROUP | 每個學院 1 列；「學校無任何學院」的學院欄位空白 |
> | 學院主管資料欄位格式錯誤 | SYS_B_COL_TEA 中的主管 | 每筆錯誤 1 列；「學院無任何學院主管」仍放在原表 |
> | 院聘教師資料欄位格式錯誤 | SYS_B_COL_TEA 中 TEACHER_TYPE=Teacher 的教師 | 每筆錯誤 1 列 |
>
> - 「來源資料表」欄：校區沒有舊版的表名，所以用實際的來源表標示（高教「表3(基2).校區」、技專「表3.校區」）；其他新表沿用同類舊表的名稱。
> - 「學系無任何學制」（SYS_B_DEP_DET，DATA_KEY 為學系）還沒有對應的表，待決定。
> - 「學術主管無法匯入」「學制無法匯入」「教師無法匯入」只輸出到 internal 檔，不放入分校與彙總。

I39，2026-11-03。來源基準 `339e40a03`。這份盤點追蹤實際輸出分支，不將宣告的清單當成每份檔案的內容。完整 214 個欄位位置、欄名、GetAtomicValues 屬性、賦值運算式、來源標籤、原 SQL、排序及來源 SHA-256 收於[可重現盤點](evidence/error-export-inventory-i39.json)。I39原碼事實保留；I41命令已實作並完成合成容器驗收，最新進度與未驗範圍見末段。

## Outcome

新增獨立 `export-errors` 命令，按明示年度、學期、section、來源及匯入批次，只讀取指定資料後產出行政檢核 Excel。維持舊報表欄名、欄序及值語意，將新版未進業務表的拒絕來源另列可追溯報告；不得因舊版沒有對應工作表而漏掉。`import-result.xlsx` 繼續負責匯入當次收據。

## 實際檔案與格式

- `ProcessSummary` 先產生 `internal/hedb.xlsx`、`internal/tvedb.xlsx`，各自至多 5 張表。
- 分校清單來自 `GetUniversity`：114 年、FIRST，以 `UNIVERSITY_ID` 排序。呼叫端又排除 Tech；因此分校 `{UniversityType}/{UniversityId}-{UniversityName}.xlsx` 與 `hedb_total.xlsx` 實際只涵蓋非 Tech。
- 分校與彙總各至多 11 張表。彙總是在每校累加後重寫，最後檔包含所有已處理學校。新版應完成整批才發布。
- 下表列出的是 16 類的總清單；分校表按總清單跳過內部類別。內部表順序依序為學術主管無法匯入、學制無法匯入、教師無法匯入、學系無任何主管、學院無任何學院主管。
- 每表只有第一列標題。值依 `GetAtomicValues`，不依屬性宣告次序。SQL 值先 `ToString().Trim()`，DB NULL 因此為空字串；真正的 model null 在 writer 才變成一個半形空白。所有格子均為文字，沒有公式。
- `CreateErrorSheet` 沒有設定欄寬、樣式、合併、凍結或篩選。零列就省略工作表，零工作表不寫 Excel；不得加一張空白表冒充相同結果。
- `AbstractErrorItem` 僅 Add/AddRange，不去重。SQL DISTINCT 包含未輸出的 TRX_DATE 時，不可再依輸出的儲存格去重。
- 寄信、固定 Windows 路徑、逐校重寫彙總不是新版功能。

## 工作表、查詢與特殊條件

一般查詢多使用 FIRST、114 年、學校 key/type；以下保留個別額外條件與例外。詳細 join 與完整 SQL 見 JSON，不可只依工作表名稱重建條件。

| 工作表 | 範圍／欄數 | 方法 | 必須保留或明示處理的條件 |
|---|---|---|---|
| 學術專長錯誤 | 分校／15 | GetExpertiseError | QC + 人工 QCT_EXPERTISE_ERROR；ERROR_ID != A；INNER JOIN 檢核使用者；沒有 ACTIVE 篩選。學年度來自 QC period |
| 學術主管無法匯入 | 內部／18 | GetCanNotImportManager | WRONG 的 Manager、來源、學校type、FIRST、年度、TRX_DATE > 2025/11/06；DISTINCT 含日期。SQL 選教師外部ID但報表不輸出該欄 |
| 學制無法匯入 | 內部／16 | GetCanNotImportEduSystem | WRONG、來源、日期、STATUS=Y、學制字典INNER JOIN；**沒有年度／section條件**，學校join只用來源學校ID，可跨期倍增；原因追加「請確認學系資料」 |
| 教師無法匯入 | 內部／16 | GetCanNotImportTeacher | WRONG Teacher、來源、日期、年度、FIRST；男女轉中文、其他為-；院系名稱有CASE；固定原因「學系資料無此學院/學系」 |
| 學校網址連結無效 | 分校／7 | GetUniversityWebAddressError | 外部結果表，以校名join學校，年度／FIRST／key、IsAccess=False；固定「無效連結」 |
| 學系無任何主管 | 內部／9 | GetDepartmentNotHaveManager | SBR SYS_B_DEP_TEA、ERROR_DEP_M；DATA_KEY對學系key；學校／學院／群組／系join |
| 學系資料欄位格式錯誤 | 分校／16 | GetDepartmentInfoError | SBR SYS_B_DEPARTMENT；錯誤字典INNER JOIN；網址 NOT LIKE %無%；原因以FOR XML PATH串接同系全部錯誤 |
| 學系網址連結無效 | 分校／12 | GetDepartmentWebAddress | 外部結果表，以拼字UniversiName對校名；IsAccess=False |
| 學制資料欄位格式錯誤 | 分校／18 | GetEduSystemInfoError | SBR SYS_B_DEP_DET；STATUS=Y；Additional、系名、COMMENT均NOT LIKE %不分系%；固定錯誤文案，非直接IE.COMMENT |
| 行政主管資料欄位格式錯誤 | 分校／15 | GetAdminManagerInfoError | SYS_B_UNI_TEA；TeacherType為Manager/V_President/President；錯誤字典INNER JOIN；無DISTINCT |
| 學院無任何學院主管 | 內部／7 | GetCollegeNotHaveManager | SYS_B_COL_TEA、comment完全相等、UNIVERSITY_SORT=Uni；非單純讀所有ERROR_COL_M；無ORDER BY |
| 學系主管資料欄位格式錯誤 | 分校／16 | GetDepartmentManagerInfoError | SYS_B_DEP_TEA、Manager、錯誤字典INNER JOIN；無ORDER BY |
| 一級行政單位教師資料欄位格式錯誤 | 分校／11 | GetUnitTeacherInfoError | SYS_B_UNI_TEA、TEACHER、錯誤字典INNER JOIN |
| 學系教師資料欄位格式錯誤 | 分校／12 | GetDepartmentTeacherInfoError | SYS_B_DEP_TEA、TEACHER、錯誤字典INNER JOIN；學系代碼用DEPARTMENT_ID，非ISCED_ID |
| 行政單位及各類中心基本資料表欄位格式錯誤 | 分校／17 | GetUnitInfoError | SYS_B_UNIT；網址 != 本單位無專門網址；原因依校key+單位key串接、未限定TABLE_NAME；無ORDER BY |
| 行政單位及各類中心網址連結無效 | 分校／9 | GetUnitWebAddressError | 外部結果表，以校名join；IsAccess=False |

`CanNotImportDepartment` 是未接線模型，15個標題但只有14個值；對應查詢回傳null，實際報表分支沒有它。不能把它算成第17種既有功能，也不能將它的欄位錯位帶入新版。

另外 SQL 的 NULL 比較會排除 NULL，不能直接換成把空值都保留的記憶體判斷。沒有 ORDER BY 的查詢不能宣稱舊版有穩定列序。FOR XML PATH 未使用 TYPE/value 解碼，可能保留XML編碼；不要將此呈現語意與新版拒絕來源HTML規則混為一談。

## 資料來源與缺口

| 資料 | 已有來源 | 缺口與處理方向 |
|---|---|---|
| 214個舊欄位 | JSON逐欄記錄model、SQL alias／運算式及固定來源標籤 | 不以標準匯入欄名取代舊行政報表標題；例如學校代碼／學校統計處代碼仍依各表 |
| 正常與WRONG資料 | 26表schema、ROW_MAP | 要以批次row map先限縮各表，不能只限定U年度再join全部WRONG；日期截點改用明示batch，不使用今天或舊硬碼 |
| SBR錯誤及原因串接 | SBR_IMPORT_ERROR + ledger | 限縮SBR自身的ROW_MAP，連內層原因串接也要限批次；不能只在最外層WHERE加batch |
| 人工專長檢核結果 | QC_TEACHER_EXPERTISE、QCT_EXPERTISE_ERROR、SYS_B_USER、字典 | 現有容器缺QCT與USER兩表；本次已唯讀查得實體metadata（11／22欄），尚未加入DDL與驗收。QC差異候選不是人工錯誤結果，不能互相替代 |
| 舊網址結果 | 三張外部結果表 | 本次schema唯讀確認是USER_TABLE，8／13／10欄，非View；新版用已封存UrlChecks，不能讀沒有batch身份的舊表或重新發網路請求 |
| HTML等列級拒絕原值 | StandardImportPackageReader + 來源列識別碼 | ISSUE/SOURCE_RESULT只有座標、規則、處置，沒有完整業務原值；需驗證同批standard.xlsx與manifest，再讀該列。不可從相同教師ID的其他來源列補值 |
| Python表示錯誤／說明列 | provenance與normalization-errors | 未輸出的標準列無完整原值時明示Unavailable及原檔座標，不能補空白後聲稱原值已取回 |
| 沒有舊表對應的新規則、更多URL欄位 | ISSUE與封存UrlChecks | 另列補充報表，保留規則／原始定位／值及拒絕處置；不能悄悄塞入名稱不相符的舊表 |

正式庫本次僅讀sys catalog，未查教師／使用者資料，未寫入。metadata見[唯讀schema證據](evidence/error-export-schema-i39.json)，私有暫存`/tmp/ulist-error-export-schema-i39.json`；已確認5張缺表共64欄。容器DDL擴充需先審查constraint，再重建與回讀比對。

## 命令與架構設計

預期參數為 `export-errors --year … --semester … --section third --source HEDB|TVEDB|all --batch … --input standard.xlsx --manifest manifest.json --connection-env … --output-dir …`。I41命令已接線；使用者核定高教、技專都產生分校／彙總／內部報表。

1. 使用現有ImportScope與套件reader，驗證範圍、hash、batch fingerprint；錯套件不產出報表。
2. `IErrorReportQueryService`在一次連線、一個唯讀交易、一個批次命令取得批次／selection、row map、業務表、issues與人工檢核結果。不得每校／每列查詢。資料依provider+內部key識別，不能用校名或外部教師ID當唯一鍵。
3. 讀取已提交archive並驗證SHA-256，取得當次URL結果，不觸發重測。人工QC當前結果另計快照hash，不能宣稱與匯入當時凍結在同一時間。
4. 應用層具名ReportProjection組裝16類，獨立處理篩選／去重資格／列序；Infrastructure只讀SQL與寫Excel。每個舊欄位映射可單獨測試。
5. 補充拒絕／新規則報表使用不同檔案與明示格式版本，不改變舊16種欄序。保留一來源多issue，來源不去重。
6. Excel全為文字；限制31字sheet名、列數／字數，檔名去除路徑字元並檢查撞名。整批在受限暫存目錄完成，再一次rename發布；既存目錄拒絕覆蓋。摘要記錄檔案hash、scope、來源及每表列數，無錯誤時也保留摘要，但不製造空Excel。

## Verification Surface

| 案例 | 可接受證據 |
|---|---|
| ER01 16表／214欄 | test-only編譯原model，以每個屬性不同sentinel驗證Headers與GetAtomicValues；對照新版writer讀回欄名和值 |
| ER02 多重列 | DISTINCT含日期、沒有DISTINCT、同教師不同來源列都保留原SQL多重集合；不能用Distinct全輸出值 |
| ER03 篩選邊界 | 每個特殊條件的正反例，包含字典不存在、NULL、含無網址、不分系、STATUS=N、人工A／非A／使用者不存在 |
| ER04 批次隔離 | 容器同年同section不同批次、不同provider／年／section、同名學校、相同外部ID；只選指定批次，SBR聚合也隔離 |
| ER05 分檔與空表 | 核定來源範圍、檔名、sheet順序、空表省略、全空只有摘要、無寄信 |
| ER06 拒絕追溯 | HTML拒絕列零業務記錄仍帶原值；同教師ID不串列；錯manifest拒絕；來源缺值明示Unavailable |
| ER07 網址快照 | 匯入時失敗、匯出時網頁已恢復仍輸出封存結果；拒絕列URL與更多欄位不漏；測試證明零HTTP |
| ER08 只讀與發布 | 容器只讀帳號、前後資料hash不變、一次query；中途IO失敗不留半套；文字含=與HTML不成公式、不被解碼 |
| ER09 真正命令 | 合成原Excel→Python→import→export-errors→OpenXML逐格讀回，獨立字面期待；不是只測組裝函式 |

現有435一般／96容器測試是I36產品證據，不包含ER01–ER09。本次盤點不改寫既有QA完成數，也不宣稱舊Windows Form已執行產檔。

## Constraints、Boundaries、Iteration Policy、Blocked Stop Condition

- Constraints：既有四命令不得退化；三組deferred規則不恢復；不寫QC、不寄信、不修改來源Excel、不對正式庫做功能驗收。
- Boundaries：限一覽表CLI、test-only oracle、此設計資料夾、對應issue與容器初始化；正式庫僅schema SELECT；報表／憑證／原始個資不進Git。
- Iteration Policy：先提交盤點；再以獨立欄位契約與writer測試完成第一實作邊界；之後加入批次query、補充拒絕、CLI與容器端到端。每個邊界更新worklog／handoff與atomic commit。
- Blocked Stop Condition：範圍決策未回覆時不實作受影響分檔；schema無法確認時停止該查詢，不猜欄位；資料無法對到同批來源時明確拒絕或Unavailable，不改用別批資料。安全或等價測試失敗，保留失敗證據並修正，不標完成。


## Current progress（I40）

已完成[ErrorReportCatalog](../../../src/ulist-cli/src/IPWeb.Ulist.Application/ErrorReportCatalog.cs)與[ErrorReportWorkbookWriter](../../../src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ErrorReportWorkbookWriter.cs)。[24項新測試](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ErrorReportWorkbookTests.cs)以原model逐欄驗證16種214欄，並檢查空值、原文字串、多重列、空表、失敗不發布及不覆蓋。一般測試總數459通過；Release build／publish通過。ER01已完成，ER02／ER05／ER08只有writer部分證據；其他仍待query與CLI驗收。

分校範圍問題仍待答覆；兩張人工檢核表schema已查明，但尚未加入容器初始化。`export-errors`當時仍無可執行入口（I41已完成）。此邊界不存取資料庫、不改匯入規則。


## Current progress（I41）

使用者已核定兩個來源都輸出。新增`export-errors`產品命令，操作範例見[CLI說明](../../../src/ulist-cli/README.md)。目前schema為原26表加QCT_EXPERTISE_ERROR／SYS_B_USER共28個legacy表、448欄；ledger另計。schema只由容器初始化安裝，產品不執行DDL。

輸出組織：`hedb/{schoolType}/{code}-{name}.xlsx`、`tvedb/{schoolType}/{code}-{name}.xlsx`、`hedb_total.xlsx`／`tvedb_total.xlsx`、`internal/{source}.xlsx`、`supplemental/{source}.xlsx`，以及`error-export.json`清單。檔名不安全字元替換、同路徑碰撞追加內部school key，仍撞名即拒絕。無資料的表／Excel省略，整批成功才發布新目錄。

補充檔含「來源問題」「拒絕列原值」「網址檢查紀錄」，有單列標題；來源列識別碼、檔／sheet／row、學校識別及處置均保留。原值為**清洗後標準套件的格值**，清洗前原文仍循provenance追查；無標準列則Unavailable，不造空值假裝還原。HTML及公式字樣保持文字。所有URL紀錄包括成功／未提供／失敗；舊三張無效網址工作表只取失敗，沒有業務學校可掛接的拒絕來源仍留補充檔。

已完成ER01與ER06的合成案例；ER02驗證日期造成的相同輸出多重列；ER03驗證人工專長A／非A、缺人員、不依ACTIVE排除、學系無網址篩選；ER04驗證scope／provider／selection拒絕與未映射錯誤不得混進串接；ER05驗證兩來源分檔與空表；ER07真實CLI證明零新增HTTP；ER08真實SELECT-only帳號與全部dbo表hash不變，單元驗證整批IO失敗不發布；ER09以Python合成套件走真正import→export-errors逐格讀回。

[實測證據](evidence/implementation-error-export-i41.json)：463一般、100容器測試通過，Release build／publish零警告錯誤。全部13個SQL投影已在容器執行。仍未窮盡ER03每項篩選與NULL正反例、ER04所有跨期多批組合，未跑最新13來源149校全量，沒有實跑舊Windows Form或取得歷史行政報表逐格基準；因此不宣稱完整歷史產檔等價。

`--snapshot`可鎖住查詢內容hash，人工QC變更會使內容快照改變。缺封存UrlInspection、來源套件不符、來源座標不符或選定批次已替換時拒絕，不退回無batch的舊網址表。成功匯出回exit0／Committed=false；3為參數／套件／來源契約問題，4為技術失敗，6為選定批次／快照衝突。尚有資料錯誤不表示匯出失敗，以清單的Issues、RejectedSources、FailedUrls查閱。
