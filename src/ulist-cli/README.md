# 一覽表CLI

## 快速補建期間

```sh
# ULIST_CONNECTION 為已設定的連線環境變數；預設預覽學期0、1、2。
ulist period create --year 115 --connection-env ULIST_CONNECTION
ulist period create --year 115 --connection-env ULIST_CONNECTION --mode commit
# 只補第一學期
ulist period create --year 115 --semester 1 --connection-env ULIST_CONNECTION --mode commit
```

僅補缺少的期間；重跑保留既有鍵與資料。預設稽核操作者為Robot，可用`--operator`指定。遇到既有重複或停用期間則回報衝突；配號與新增共同交易回滾。此命令不依賴一覽表批次管理表，也不建立資料表。行為與退出碼見[期間建立契約](../../core/design/ulist-cli-migration/period-create.md)。

與資訊公開CLI獨立的.NET 10專案。import已可用`--mode validate`執行完整套件檢查、候選投影與錯誤Excel輸出；另保留唯讀校區比對子流程。`--mode commit`已接通批次交易、重送及結果恢復；`expertise-diff`已支援report／commit、比較Excel及QC提交恢復。`create-material-view`支援preview／commit、教師查詢資料與報告恢復；creat-book已接通查詢、內容與DOCX adapter；完整書冊逐頁版面仍待驗收。`export-errors`已支援兩來源分校／彙總／內部及拒絕來源補充報表。完整規劃與進度見[遷移索引](../../core/design/ulist-cli-migration/index.md)。

從repository根目錄執行：

```sh
src/ulist-cli/scripts/verify.sh
src/ulist-cli/artifacts/publish/ulist --help
```

腳本在此目錄使用global.json固定的SDK與NuGet lock檔，執行獨立restore、Release build、test、publish。產物只在本目錄artifacts，不覆蓋資訊公開CLI。完整import已在隔離容器驗收。

```sh
src/ulist-cli/artifacts/publish/ulist import --compare-campuses-only --input /private/standard.xlsx --config /private/Web.config --report /private/new-campus-comparison.json
```

IP_Conn設定格式與slnOpenInfo/Web.config相同；本命令只SELECT，先取最新年度，再篩SECOND；若最新年度缺SECOND則失敗，不退回前一年，可加--baseline-year及--baseline-semester重現指定範圍。QueryService一次載入清單，Domain依來源單位／校庫學校碼／校區名稱／地址精確比對，再套用每校恰好一Y其餘N規則。無Y或多Y整校待處理。JSON保留原始值、基準鍵及補值依據，報告不覆寫既有檔案。exit0表示比較完成且無問題、exit2表示有待處理列、exit3表示參數或執行失敗；Committed永遠false。

資料庫功能驗收只能使用[獨立容器](../../docker/ulist-import-mssql/README.md)。正式庫只允許唯讀取schema及所需基準，不得初始化或寫入。

## 已實作的邊界

- Domain primitives：學年度、學期、匯入版本、校／系統計代碼、是否旗標、性別、聘書職級、專兼任、姓名、專長、郵遞區號、電話、Email、網址、學分及年限，皆不可變class。
- FieldResult保留原文及問題；可表示但品質有問題的值不會被自動丟棄。NULL解析失敗與空字串／sentinel不同；整列處置由後續匯入協調者決定。
- 純規則：系主管必要性、院主管累積旗標、年限／學分0、年限錯誤輸出資格、代理姓名。
- Kernal ValueObject以固定commit的來源快照納入，僅修改namespace；來源與hash在Domain/Seed/provenance.json。沒有相鄰專案或本機絕對路徑依賴。

## 等價證據與限制

UnitTests中的LegacyOracle直接連結repository既有的26份純legacy原始碼，在.NET 10執行，包含原13份欄位類別及I5新增的學校／院系／教師關聯模型。IValidate僅補同簽名介面，使測試不必載入UI／DB相關ReportRow；沒有替換欄位的轉換或判斷。此oracle只用於測試，不會隨CLI發佈。

字面expected與新舊實跑涵蓋Shared代碼／格式、姓名、電話與專長可讀性。年限及院系主管規則依FrmRptQueryImport分支作靜態查核及獨立手寫expected，未執行舊WinForms。舊NULL例外改回可定位解析失敗，不能視為合法資料；35中文字當量、六碼郵遞區號、代理姓名依使用者明確調整，另有案例，不宣稱舊碼相同。

尚未驗證.NET Framework與.NET 10的所有正規表示式／MailAddress／URI差異、SQL collation的完整文字比較、所有業務欄位與舊WinForms的逐值等價、四命令端到端或書冊渲染；目前測試不能代替這些驗收。

I4另完成SqlReportKeyAllocator及獨立容器整合測試：重建19目標表＋7參照表，驗證12碼十六進位、並行配號、與業務列共同回滾、容量及小數／文字儲存邊界。I4當時尚未接完整交易；I7已接通，最新證據見下方提交說明。整合測試不放進一般無DB的solution驗證，使用[容器runner](../../docker/ulist-import-mssql/README.md)執行；缺容器設定直接失敗、不skip。

## 本批測試證據

312個一般.NET測試通過，使用xUnit2.9.3＋NSubstitute6.2.0。既有測試驗證235列只查校區QueryService一次；容器測試另驗證匯入、差異及查詢資料交易。最新容器結果與限制見[實作進度](../../core/design/ulist-cli-migration/implementation-progress.md)。書冊仍未完成。

本次元培校區資料依使用者決定跳過自動補值：在比較命令增加`--skip-campus-schools TVEDB:5009`。只影響指定來源／校庫學校碼的校區補值；原列仍輸出SkippedDataIssue與原因。沒有未處理錯誤時回ComparedWithSkips／exit0，不能把Skipped列計為已填值或已通過每校唯一Y。

## 全表輸入及關聯回放

`StandardImportPackageReader`串流讀12表，核對內嵌契約、表頭／欄序、四項產物hash、每列scope、來源座標、列數守恆、語意hash及content fingerprint。前導零及29位十進位文字保留；`-`仍是缺值標記，不能當合法數字。重複來源識別碼、公式、缺表、合併儲存格、缺產物及對帳不符明確失敗。清洗拒絕列保留在Origins，不會因未出現在標準Excel而消失。

`ImportSourceRelationService`先依來源隔離學校，再從學系建立學院及父參照。學校／學系重複父識別碼依原碼保留第一個父物件，全部來源列仍留在Rows並標記ReusesExistingParent；每筆教師列獨立，不套用此合併。行政人員依舊版掛學校，不新增行政單位存在的必要條件。關聯成功不等於欄位／業務驗證已通過。

下列是測試用回放器，不是額外產品命令；不接DB。於`src/ulist-cli`執行：

```sh
dotnet restore tests/IPWeb.Ulist.PackageReplay/IPWeb.Ulist.PackageReplay.csproj --locked-mode
dotnet run --project tests/IPWeb.Ulist.PackageReplay/IPWeb.Ulist.PackageReplay.csproj --no-restore -c Release -- /private/normalized-package /private/new-replay-report.json
```

I5實測107,074來源紀錄、107,032標準列、2,441,092格；與Python語意hash及fingerprint一致。以未修改的legacy關聯方法核對全部父參照，706個學院、5筆重用父參照；722筆父資料缺漏保留原因。58筆教師不再因舊ID去重被拒屬使用者明示例外。沒有執行WinForms、完整欄位／業務規則或DB寫入。

單元測試fixture全為合成資料，經真實Python normalizer產生；可用`tools/ulist-normalize/tests/build_cli_package_fixture.py --output <new-directory>`重建，不能放入正式來源或教師個資。此回放器只驗證package／關聯，完整提交使用下方CLI及容器runner。

## 完整匯入檢查與錯誤Excel

```sh
src/ulist-cli/artifacts/publish/ulist import --mode validate \
  --input /private/standard.xlsx --manifest /private/manifest.json \
  --year 114 --semester 1 --section first --source all \
  --connection-env ULIST_TEST_CONNECTION --result-dir /private/new-validation \
  --skip-campus-schools TVEDB:5009
```

連線只從指定環境變數讀取，不印出；資料庫功能驗收必須使用容器。期間／學制／縣市字典一批查詢一次，公函基準另一次；逐列只使用記憶體快照。目標期間須唯一。原Public學制查詢取首筆，多筆命中保留相同選取方式並記錄選中鍵及全部候選；沒有命中保留空字串，不自行新增拒絕條件。原查詢無ORDER BY，跨次穩定性不是舊碼保證；本次順序封存在結果快照，重送寫入時必須使用同一receipt／快照。

輸出目錄包含`import-result.xlsx`（Summary／Accepted／Excluded／Rejected／Issues）、JSON摘要、學制／縣市參照及校區比較快照與hash。來源每筆含座標、處置及代表父列；原值與清洗前完整文字由輸入provenance.jsonl追溯。報告採文字儲存格、不截字，私人暫存完成後原子發布新目錄；既有目錄不覆蓋。exit0表示無issue，exit2表示已產結果且有issue，Committed固定false。這不是寫入成功receipt。

候選投影涵蓋17張匯入表；另2張目標表屬後續差異及教師查詢命令。正常教師450字與WRONG教師100字容量分開，缺值保留SQL NULL、非法數值不變0、溢位及無法無損儲存的小數拒絕。品質規則由具名Domain物件執行，保留角色分類先後、重複錯誤及未執行的學院教師分支；六碼郵遞區號、35中文字當量與代理姓名保留已指定例外。SQL escape不加入資料值，單引號依N09保留原貌。

學分與修業年限若無法以decimal精確表示，會列`CreditValue.Precision`／`StudyDuration.Precision`並拒絕該列，保留原文；不接受解析器默默捨入或下溢成0。即使可由decimal精確表示，2.5等值也無法以目前numeric(18,0)無損儲存，會列`Storage.DecimalScale`並拒絕寫入，不再只提醒後繼續捨入；資料庫精度遷移需另行處理。

學分與兩項年限中的空白、`NULL`與標準缺值標記`-`投影為SQL NULL；其他非法文字仍拒絕，0維持0。招生中學制的缺值另列品質待確認，不能據此認定來源填錯。同來源單位、學校、學院、學系、學制與班別若有不同欄位值，整組列`Program.ConflictingValues`待確認；不自行補值、合併、挑第一筆或沿用去年資料。

校區外部ID重複依舊模型保留首筆，其他來源列記AcceptedExistingParent；空ID則依Location.Create的獨立身份行為保留每筆。候選建立後再次檢查每校一Y，防止唯一Y因父參照重用或欄位拒絕而消失。實際技專5065兩筆ID同為0，投影後會丟Y，已將兩筆列待修正；沒有擴大元培核定跳過範圍。元培四筆仍各有跳過原因。

一覽表聘書職級RANK儲存來源中文標籤，供API直接輸出及中文職級字典查詢，不寫入ContractRank.Id英文內部碼。Teacher的JOB_TITLE固定為「教師」；主管保留來源職稱，缺值以`JobTitle.Required`拒絕。詳細交叉查證見`core/design/ulist-cli-migration/conversion-write-integrity.md`。

## 完整匯入提交及恢復

上述命令改為`--mode commit`即執行單一交易；須先在隔離容器初始化[legacy schema及ledger](../../docker/ulist-import-mssql/README.md)，產品不自動建庫建表。全部候選、WRONG、issue、配號、來源結果與收據共同提交或回滾，ACTIVE=N。

相同BatchId與相同輸入／基準選項／skip決定重送，直接恢復原receipt及報告，不重查基準或重插。不同內容同BatchId回exit6；新修訂需新BatchId並明示`--replace-batch <目前選定批次>`，舊列與人工資料保留。其他section不受影響。

提交後報告寫不出時回exit5及Committed=true，以同一命令及可用目錄重送即可恢復。已存在且完全相同的報告不重寫；不同內容不覆蓋。有issue的原批重送仍回exit2；提交狀態不能確認時回exit4及Committed=null。六張工作表（含UrlChecks）的報告另附receipt.json、row-map.jsonl。完整語意與限制見[交易設計](../../core/design/ulist-cli-migration/import-commit.md)。

I7實際全量容器提交200,963筆業務／關聯／錯誤記錄，107,074來源全部可追蹤；重送未重配號或新增。Python獨立核對教師來源欄位、學制小數及issue欄位；未執行原WinForms全欄位oracle，不將部分逐值比對稱為全部業務等價。

## 教師專長差異

```sh
src/ulist-cli/artifacts/publish/ulist expertise-diff --mode report \
  --year 114 --section first --source all --batch <import-batch-id> \
  --baseline-year 113 --baseline-section second \
  --connection-env ULIST_TEST_CONNECTION --result-dir /private/new-expertise-report
```

一覽表每年匯入一次，以section區分版本；差異命令不接受學期參數。本期使用年度、section及選定匯入批次；公開歷史依年度及section讀取，period透過SYS_B_UNIVERSITY.RPT_MST_KEY關聯SYS_B_PERIOD.PERIOD_KEY。QueryService一次批次SQL完成正常三路及WRONG配對，純規則保留SQL NULL語意，沒有教師去重、不需先執行create-material-view。report不配號不寫QC，輸出Selected／Excluded／Rejected及Issues Excel、比較快照與hash。

改為`--mode commit`將差異寫QC，配號、操作收據、pair row map及報告archive同交易。可加`--baseline-snapshot <report輸出的BaselineHash>`鎖定已檢閱基準。提交後發布失敗回exit5／Committed=true，以同scope加`--operation <OperationId>`恢復原報告；一般重送辨識相同快照不新增QC。既有人工QC保持原狀，不處理審核／發布生命週期。

I8全量容器比較89,274本期教師／主管來源與83,011歷史投影，18,317個差異組合寫QC，與獨立SQL五欄逐值及重複基數完全一致。完整行為、使用者例外及限制見[教師專長差異](../../core/design/ulist-cli-migration/expertise-diff.md)。

## 教師查詢資料

```sh
src/ulist-cli/artifacts/publish/ulist create-material-view --mode preview \
  --year 114 --semester 1 --section third --source all --batch <import-batch-id> \
  --connection-env ULIST_TEST_CONNECTION --result-dir /private/new-material-report
```

指定已選定的import批次；一個QueryService批次查詢載入三路聘任與字典，具名規則依原碼判斷資格。系聘允許職級缺值，院聘及行政聘須有啟用職級；多學制不重複展開教師，字典不同標籤則保留原SQL全部組合及診斷。原始教師來源身份與排除原因都保留。

改為`--mode commit`寫SYS_RPT_TEACHER_QUERY；可用`--snapshot <ContentHash>`鎖定preview內容。查詢資料、配號、receipt及報告archive共同交易；同次操作不重插。scope已有其他產製操作時明示`--replace-operation <old-operation-id>`，只更新選定操作，歷史與人工資料保留。

輸出teacher-material.xlsx五表、摘要、快照、receipt及row map。報告發布失敗回exit5／Committed=true，以相同scope加`--operation <OperationId>`恢復。完整行為與驗收限制見[教師查詢資料設計](../../core/design/ulist-cli-migration/teacher-material.md)。I6～I8參照匯出編碼限制及後續修正見[Unicode更正](../../core/design/ulist-cli-migration/reference-unicode-correction.md)。


## 書冊

```sh
src/ulist-cli/artifacts/publish/ulist creat-book --year 114 --semester 1 \
  --section first --source all --batch <import-batch-id> \
  --connection-env ULIST_TEST_CONNECTION --output-dir /private/new-books
```

只讀本批基礎表，一次批次載入七組資料；預設PMingLiU與10校一檔，可用`--layout`指定[版型](config/book-layout-v1.json)。以Open XML產生DOCX，無須GemBox授權或產檔主機安裝字型；文件仍宣告指定字型，不自行代換。完整書冊與sidecar全部完成後才發布，既有目錄不覆寫。舊實作的`--license-env`／`--font-dir`已移除，傳入會回BookRejected，不會默默忽略。

manifest版本為`ulist.book-result.v2`，記錄產出元件、版型、模型與檔案hash，並明示`FontRenderingVerified=false`。Created表示整套檔案已發布；實際字型與逐頁版面必須另作驗收，不能只憑OOXML宣告判定無缺字或截頁。最新執行證據與剩餘範圍見[書冊設計](../../core/design/ulist-cli-migration/book.md)。

原碼欄位驗收見[匯入欄位對照](../../core/design/ulist-cli-migration/import-field-equivalence.md)。`scripts/verify.sh`會先檢查test-only legacy方法擷取是否漂移；全量ProjectionReplay與容器runner另依該文件執行。它們不增加產品命令，也不連正式DB。

## 全部網址可達性

完整import的validate／commit預設檢查學校、行政單位與學系的全部網址欄位，結果Excel新增UrlChecks，保留每個來源的HTTP狀態、最終URL及檢查時間；未提供不算成功。相同網址本批只檢查一次（重新導向除外），預設8個併發、每網址10秒、最多5次重新導向。失敗列品質問題，首次提交封存結果；重送不重新連線。詳[規則與驗證](../../core/design/ulist-cli-migration/url-accessibility.md)。

正式檢查僅連到公開IP：DNS全部回應及每次新連線均驗證，直接連已驗證IP以防DNS重綁定，重新導向同樣受限。不使用環境HTTP代理；本機、內網、metadata等被政策攔截時記錄`DestinationBlocked`，表示未發出該目的地請求，而不是宣稱網站不存在。隔離測試代理須另明示設定，限制見網址檢核契約。

先執行validate再提交時，可在原commit命令加上：

```sh
--reuse-url-results /private/new-validation --url-results-max-age-minutes 60
```

只接受相同套件、scope、規則及檢查實作的完整validate結果；預設60分鐘，可設1～1440分鐘。期限按每筆原始檢查時間判斷，成功與失敗結果一併重用，不改寫檢查時間。commit仍重新讀取資料庫字典、公函基準並重建候選與品質問題。過期、缺檔、毀損、版本或輸入不符會執行新檢查；JSON的`UrlInspectionReuse`記錄Reused／Fresh及原因，`UrlInspectionSha256`供快照完整性核對。舊報告缺少此hash時重新檢查。此為本機受信任作業結果重用，hash不是數位簽章。validate不接受重用參數；不加參數就重新檢查。

## 行政錯誤報表

```sh
src/ulist-cli/artifacts/publish/ulist export-errors \
  --year 114 --semester 1 --section third --source all --batch <import-batch-id> \
  --input /private/standard.xlsx --manifest /private/manifest.json \
  --connection-env ULIST_TEST_CONNECTION --output-dir /private/new-error-reports
```

獨立唯讀命令，一次批次查詢指定且仍被選定的匯入批次。HEDB、TVEDB各產生分校、彙總與內部報表，沿用舊16種／214欄格式，其後另加學校、校區、學院、學院主管、院聘教師5張新表；無資料的表與檔案省略。另有`supplemental/{source}.xlsx`提供來源問題、拒絕列標準原值及全部封存網址結果。人工專長錯誤讀取既有檢核結果，不寫QC、不寄信。

必須提供同批標準套件，以便輸出未進業務表的拒絕原值；來源未產出標準列時明示Unavailable及原檔座標。網址使用匯入收據封存結果，沒有重測；舊批次缺少UrlInspection時回ImportUrlInspectionMissing，不假裝沒有網址錯誤。

整批完成才發布目錄，拒絕覆蓋。`error-export.json`記錄範圍、快照、檔案hash與工作表列數；成功匯出回exit0／Committed=false，報表中有錯誤不表示匯出失敗。`--snapshot <SnapshotHash>`可鎖定查詢結果；被取代批次或快照不同回exit6，參數／套件問題回3，技術問題回4。

I41：463一般測試、100新容器測試通過，包含真正import→唯讀export-errors、4筆HTML拒絕原值、全DB資料hash與HTTP請求數不變。尚未重跑最新13檔149校完整來源及歷史行政Excel逐格基準。詳細[盤點、格式與驗收範圍](../../core/design/ulist-cli-migration/error-export.md)。

## 批次公開與移除

```sh
src/ulist-cli/artifacts/publish/ulist approve --batch batch-id --mode preview --connection-env ULIST_TEST_CONNECTION
src/ulist-cli/artifacts/publish/ulist remove --batch batch-id --mode preview --connection-env ULIST_TEST_CONNECTION
```

改為`--mode commit`執行；年度、學期及section由批次取得。可指定`--operation <GUID>`保存重試身分，輸出JSON列出每張表的所屬／影響列數。approve只將正常業務與目前選定教師整理資料的ACTIVE由N改Y，WRONG、錯誤、QC與CHECK_STATUS不變。remove刪除該批及衍生列，保留歷史收據／對照；批次外引用會整筆拒絕，已移除BatchId不可重新使用。

升級前需安裝[操作紀錄表DDL](../../core/operations/database/ulist/002-create-batch-operation.sql)，CLI不自動建表。所有功能驗收僅使用容器；完整交易、重試、退出碼及限制見[批次命令設計](../../core/design/ulist-cli-migration/batch-lifecycle.md)。

聘書職級缺值（空白、NULL、-）在正常及 WRONG 表均存 SQL NULL；「無」等明確來源文字保持原文。校長職稱包含判斷保留既有優先序：副校長 → V_President，其餘校長 → President，其他維持原始角色。
