# 一覽表隔離資料庫驗收

本目錄只在獨立Docker容器建立資料庫。正式資料庫只允許讀取schema及所需基準資料，不執行CREATE、INSERT、UPDATE、DELETE或功能驗收。

`campus-schema-source.json`是透過slnOpenInfo/Web.config的IP_Conn唯讀查詢取得的三表metadata；`campus-schema.sql`保留欄位型別、nullable、collation、PK與三個RPT_SEQ的IDENTITY。範圍限校區QueryService所需SYS_B_PERIOD、SYS_B_UNIVERSITY、SYS_B_UNIVERSITY_AREA；不是完整19表初始化，也未宣稱包含正式庫全部索引、權限、觸發器或相依物件。

先在repository根目錄完成`src/ulist-cli/scripts/verify.sh`，再執行：

```sh
python3 docker/ulist-import-mssql/test-campus-query.py --report /private/campus-verification.json
```

需要Docker、Python openpyxl及pymssql，以及本機已有的SQL Server 2022 image。腳本解析該image的實際digest後啟動獨立容器，名稱含隨機尾碼、動態port只綁127.0.0.1、不掛載其他資料庫volume。帳密隨機產生於受限暫存目錄，測完移除容器。CLI使用db_datareader帳號，額外DENY資料寫入與EXECUTE；初始化由同一容器的獨立管理連線完成。

驗收涵蓋最新年度＋SECOND、最新年度缺SECOND不得退回前一年、同年THIRD不納入、明示舊年度、Y／N、重複舊列、無匹配、無效旗標、來源值不覆蓋及兩個相同來源值仍各自保留。加入每校恰好一Y／其餘N規則，缺Y整校待處理。核對7筆逐值結果、來源活頁簿hash、DB筆數及寫入拒絕；同批一次查詢由xUnit＋NSubstitute另驗證。

若要回放原始標準化結果，增加`--baseline-snapshot /private/latest-campus-baseline.json --standard-workbook /private/standard.xlsx`。snapshot是校區唯讀匯出，包含ReadCampusBaseline.sql欄名的rows陣列。資料只複製到新容器；查詢未使用的必要欄位以明示測試值初始化，因此此驗收不能延伸成所有legacy欄位等價。腳本逐筆獨立算預期值，另產生受限權限的comparison.json；不要將原始校區或教師資料加入Git。

重現本次核定跳過時，增加`--skip-campus-schools TVEDB:5009`；驗證器會逐列核對Skipped狀態與原值，跳過校不計入唯一Y已通過校數。

## 完整目標表與配號驗收

[full-schema-source.json](full-schema-source.json)為正式庫唯讀metadata，包含19張目標表及7張參照表、415欄、20個IDENTITY；[01-legacy-schema.sql](01-legacy-schema.sql)由此產生。保留順序、型別、長度、nullable、collation、identity、default及PK／unique／索引欄位。本次26表沒有CHECK、FK或trigger；若日後出現這些額外行為，產生器會拒絕略過，要求先補相容處理。正式庫教師表有歷史刪欄留下的column_id缺號，容器不仿造內部編號，仍逐一比對有序欄名及其餘已擷取屬性。不複製實體filegroup、統計資料、壓縮及伺服器設定。

唯讀collector與離線DDL產生器分離，collector只含固定SELECT，不執行產生的SQL；所有命令拒絕覆寫已有輸出：

```sh
python3 docker/ulist-import-mssql/schema_metadata.py --config /private/Web.config --output /private/new-schema.json
python3 docker/ulist-import-mssql/generate_schema.py --metadata /private/new-schema.json --output /private/new-schema.sql
```

容器整合測試是獨立xUnit專案，沒有正式連線設定參數；只有下列runner會建立臨時連線檔並傳給測試。先完成`src/ulist-cli/scripts/verify.sh`以還原並驗證CLI相依，再於`src/ulist-cli`還原整合測試專案；runner會重新publish本輪CLI：

```sh
cd src/ulist-cli
dotnet restore tests/IPWeb.Ulist.IntegrationTests/IPWeb.Ulist.IntegrationTests.csproj --locked-mode
cd ../..
python3 docker/ulist-import-mssql/test-full-schema.py --output /private/new-schema-verification.json
```

runner建立全新loopback容器、固定測試DB及用途標記，重建26表後從catalog逐欄回讀比對；測試程式再次檢查loopback、測試DB名與用途標記，缺設定直接失敗。原11項xUnit涵蓋：12碼十六進位配號、8個並行交易共800鍵不重複、配號與業務列共同rollback、Int32容量、空批／負數／缺SEQ_RPT、跨連線交易拒絕，以及實際SqlBulkCopy小數儲存與教師450／查詢250字上限。

舊版IPEntities.GetsysKey是SYS_SEQ.NOW_VALUE的Int32計數，不是SQL SEQUENCE；新SqlReportKeyAllocator以UPDLOCK／HOLDLOCK參與呼叫端交易，不自行commit，不代填缺少的SEQ_RPT。其格式與容量依原碼，START_VAL／MAX_VAL／ID_LEN也不自行解讀成新規則。驗收計數由合成fixture起算，沒有讀取或使用正式配號值。

numeric(18,0)實測SqlBulkCopy把1.25→1、1.50→2、-1.50→-2。這是相容行為證據，完整匯入已將原值與實際儲存值差異列入結果，不能無聲捨入。書冊View只封存在metadata、未部署或驗收；字典種子及完整匯入已於I6／I7接線，教師差異於I8完成，查詢投影於I9接線，書冊仍待完成。

## 完整import validate容器回放

[reference_snapshot.py](reference_snapshot.py)只以固定SELECT讀指定年度／學期、SYS_SYSTEM_DET及CITY字典；不讀教師或正式配號值，不執行功能驗收。匯出到私人目錄：

```sh
python3 docker/ulist-import-mssql/reference_snapshot.py --config /private/Web.config --year 114 --semester 1 --output /private/new-reference-snapshot.json
```

[驗收runner](test-import-validation.py)不接受正式連線，建立新的loopback SQL容器與26表，以已封存的校區／字典作查詢fixture，其餘未使用必要欄位填合成值。CLI帳號只有SELECT並明確拒寫：

```sh
python3 docker/ulist-import-mssql/test-import-validation.py \
  --package /private/normalized-package \
  --references /private/new-reference-snapshot.json \
  --campuses /private/latest-campus-baseline.json \
  --output /private/new-import-validation.json --skip-campus-schools TVEDB:5009
```

runner實際呼叫已publish的CLI，逐一核對107,074來源身份在Accepted／Excluded／Rejected中恰好一次、Issues列數、輸入hash及26表前後筆數，並實測寫入權限拒絕。結果目錄只含私有產物，不加入Git。此驗收證明validate流程與結果守恆，不證明17表已寫入或全欄位與舊WinForms等價；容器測畢移除。

## 完整import commit、重送與恢復

[02-import-ledger.sql](02-import-ledger.sql)是CLI新增五表，不屬正式庫metadata。test-full-schema.py先驗證26表metadata，再初始化ledger；I7的19項容器xUnit中新增8項涵蓋完整候選逐欄寫入、四種WRONG、兩種中途失敗回滾、同批重送／並行、明示替換、section並存及報告發布／損壞狀態。缺隔離標記時拒絕測試。

[全量commit runner](test-import-commit.py)同樣不接受正式連線，建立新的loopback容器，CLI使用該容器限定的讀寫帳號：

```sh
python3 docker/ulist-import-mssql/test-import-commit.py \
  --package /private/normalized-package \
  --references /private/new-reference-snapshot.json \
  --campuses /private/latest-campus-baseline.json \
  --output /private/new-import-commit.json --skip-campus-schools TVEDB:5009
```

驗收107,074來源身份、200,963筆候選記錄、row map、issue與報告封存hash，重送原命令確認無重插或配號；原公開學校保留。獨立Python逐筆核對89,059教師姓名／外部ID／專長／代理姓名、9,256學制的三個decimal及所有issue欄位。報告依輸入資料可能exit2／Committed=true，代表成功提交但仍有資料問題。

與validate runner不同，這裡的容器本來就預期增加候選與ledger；另保留只讀帳號並確認拒寫。測完移除容器。未執行原WinForms全欄位oracle；數量、鍵及上述欄位核對不能代替全部業務等價。

## 教師專長差異驗收

[03-expertise-ledger.sql](03-expertise-ledger.sql)新增QC操作收據與pair row map兩表。I8執行27項容器測試；其中8項差異情境包含三路／WRONG、SQL collation及NULL、同TeacherKey不同實體版本、跨來源隔離、缺基準／未選定批次、並行冪等、快照衝突與QC失敗回滾。I9的`test-full-schema.py`另初始化04教師查詢ledger並加入該功能測試。

[公開基準collector](expertise_baseline_snapshot.py)只執行九個固定SELECT，只取比較必要欄位，不取QC狀態、配號值或聯絡資訊。下列唯讀匯出不是正式DB功能驗收；原始資料不得加入Git：

```sh
python3 docker/ulist-import-mssql/expertise_baseline_snapshot.py \
  --config /private/Web.config --year 113 --semester 1 --section second \
  --output /private/new-expertise-baseline.json
```

[完整差異runner](test-expertise-diff.py)先在新容器跑完整import，再初始化該基準；未擷取的必要欄位與serial以明示合成值建立，不宣稱完整實體備份。初始化後逐欄回讀全部擷取值與重複次數：

```sh
python3 docker/ulist-import-mssql/test-expertise-diff.py \
  --package /private/normalized-package \
  --references /private/new-reference-snapshot.json \
  --campuses /private/latest-campus-baseline.json \
  --baseline /private/new-expertise-baseline.json \
  --output /private/new-expertise-verification.json --skip-campus-schools TVEDB:5009
```

runner不接受正式連線；比較expected由[獨立SQL](expected/expertise-diff.sql)產生，核對QC五個業務欄位及重複基數，另驗證唯讀report、人工QC保留、提交後報告恢復、重送不重插及Excel配對守恆。實際114 FIRST兩來源對113 SECOND基準：89,274本期來源、83,011歷史投影、89,313配對、18,317筆QC，沒有儲存拒絕。這是依原碼另寫SQL oracle，不是原WinForms實跑。

I8修正I7全量runner的容器名稱被教師姓名覆蓋問題；舊殘留已核對用途後移除，I7「測完移除」原宣稱更正。現在完整import／差異與schema runner均在移除容器並確認不存在後，才產生含`container_removed_verified=true`的Passed報告。容器限制3GiB、SQL記憶體1536MB，不同時堆疊多個驗收容器。

## 教師查詢資料驗收

[04-material-ledger.sql](04-material-ledger.sql)新增產製操作、投影對應與selection三表。一般容器測試涵蓋三路28欄、NULL與未知專兼任、學制去除多餘展開、字典多標籤、年度／section隔離、缺父來源保留、並行重送、替換、快照衝突及回滾。

[參照collector](material_reference_snapshot.py)只SELECT取得BUILD_TYPE／UNIVERSITY_TYPE／RANK，先將Big5 varchar文字轉nvarchar避免Python解碼破壞；容器回讀須完全一致。I9同時修正import參照collector，並新增所有寫入校區的COUNTY_ID來源對帳。歷史fixture的限制見[Unicode更正](../../core/design/ulist-cli-migration/reference-unicode-correction.md)。

```sh
python3 docker/ulist-import-mssql/material_reference_snapshot.py \
  --config /private/Web.config --output /private/new-material-references.json
python3 docker/ulist-import-mssql/test-teacher-material.py \
  --package /private/normalized-package \
  --references /private/new-reference-snapshot.json \
  --campuses /private/latest-campus-baseline.json \
  --material-references /private/new-material-references.json \
  --output /private/new-material-verification.json --skip-campus-schools TVEDB:5009
```

完整runner先在新容器執行import，再用[原FrmTeacherQuery查詢SQL](expected/teacher-material.sql)作獨立expected。比較21個業務欄位、重複基數及排序；生成鍵、狀態、時間、配號另驗證。另實測唯讀preview、人工其他section資料保留、提交後報告恢復及重送不重插。原WinForms UI未執行；書冊與全部匯入欄位等價仍需後續驗收。


## 書冊查詢與內容驗收

[書冊字典collector](book_reference_snapshot.py)只SELECT校序、ORAGAN_RELATION與SYS_QUERY_EDU_SYSTEM，Big5文字先在SQL端轉Unicode；不取教師或配號值。先建立參照快照，再建置容器專用測試程式：

```sh
python3 docker/ulist-import-mssql/book_reference_snapshot.py \
  --config /private/Web.config --output /private/new-book-references.json
cd src/ulist-cli
dotnet restore tests/IPWeb.Ulist.BookReplay/IPWeb.Ulist.BookReplay.csproj --locked-mode
dotnet build tests/IPWeb.Ulist.BookReplay/IPWeb.Ulist.BookReplay.csproj --no-restore -c Release
cd ../..
python3 docker/ulist-import-mssql/test-book-query.py \
  --package /private/normalized-package --references /private/new-reference-snapshot.json \
  --campuses /private/latest-campus-baseline.json --book-references /private/new-book-references.json \
  --output /private/new-book-query-verification.json --skip-campus-schools TVEDB:5009
```

BookReplay不是產品命令；只接受loopback的UlistImportCommit及book-query用途標記，使用容器唯讀帳號。runner先完成全量import，再從原ExportDoc抽取SQL逐校／院產生expected；核對149校使用到的七組資料與BookModel全顯示欄位、排序及重複基數，確認查詢沒有改表或配號。原SQL期望集存私人目錄，不能加入Git。

I10只驗收BookModel。I25的runner接續執行真正`creat-book`，核對成套DOCX文字、表格、分節、字型宣告與manifest；仍明示document_rendered=false、full_book_command_acceptance=false，實際PMingLiU及版面另驗。產品改用Open XML，不再要求GemBox授權或主機字型才能寫DOCX，見[書冊設計](../../core/design/ulist-cli-migration/book.md)。

兩檔以上時，runner以本目錄`book_write_fault.c`建立測試用LD_PRELOAD攔截器；僅攔截私人暫存目錄中第2個DOCX的寫入，確認第1個檔案已存在，再回EIO。實際CLI必須回BookFailed／exit4，清除所有暫存且不發布結果；移除攔截器後同命令須產出整套。此驗收需要Linux的`cc`，攔截器不納入產品。查詢與CLI皆只接收容器唯讀帳號，寫入帳號不傳給子進程。

`test-import-projection.py`在新容器匯入後，依test-only ProjectionReplay從舊Reader／AppService／DataTable產生的期望逐欄核對。正常／WRONG全量與相容差異範圍見[匯入欄位對照](../../core/design/ulist-cli-migration/import-field-equivalence.md)。不接受正式連線參數，保留NULL及numeric儲存精度調整的明確證據。

I15的新oracle另含Quality，直接執行舊Form逐校品質迴圈及明訂格式例外。相同runner會額外核對SBR_IMPORT_ERROR的來源、學校與DataKey映射、四個訊息欄位及重複次數；收到舊I13 oracle時明示original_quality=null。邊界與原碼期望見[品質對照](../../core/design/ulist-cli-migration/import-quality-equivalence.md)，不把正常候選的品質一致推論為全部來源資格已獨立證明。

## 同容器連續驗收

[test-command-sequence.py](test-command-sequence.py)在同一個新容器連續執行import、expertise-diff、create-material-view、BookReplay原SQL比對及真正creat-book，最後再次執行三個原寫入命令。共用字典只初始化一次，各階段核對當批目標資料及全部五張import ledger的有序hash；重送後配號、資料筆數與報告hash不得變更。元培例外仍限公函補值。

必要輸入、重現命令及證據邊界見[連續驗收說明](../../core/design/ulist-cli-migration/command-sequence-acceptance.md)。I25成功狀態為VerifiedThroughDocxContent，four_cli_commands_executed為true；full_four_command_acceptance及document_rendered仍為false、visual_acceptance_pending為true，不將XML核對當逐頁渲染。


## CLI進程的報告與提交故障驗收

I20起`test-full-schema.py`在私人目錄重新publish CLI，透過`ULIST_CONTAINER_CLI_DLL`交給測試，不使用可能過期的工作目錄artifact；收據記錄publish狀態及CLI assembly hash。子進程連線只由其環境變數注入，不放參數或stdout。

[ImportCliProcessDatabaseTests](../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportCliProcessDatabaseTests.cs)實際啟動`dotnet ulist.dll import`，使用合成特殊文字套件及容器基準。驗證目的地被檔案占用時exit5／CommittedReportPending，移除期間基準後仍可從receipt恢復七個報告檔；再重送時所有dbo表逐列語意hash、配號及報告hash不變。暫存路徑是檔案時回exit4，資料與配號不變，恢復路徑後正常提交。

另用既有loopback TCP代理在COMMIT前、回應遺失、回應及查證連線均失敗三處注入；實際進程退出碼與Committed=false／true／null分別斷言，再以新連線核對及原命令重送。只將import進程列為本批新增證據；另外兩個命令的store級網路測試仍保留原邊界，不宣稱完成所有CLI全量故障回放。詳[網路驗收](../../core/design/ulist-cli-migration/commit-network-acceptance.md)。


## 驗收工具的目標限制與錯schema

[ContainerTargetBoundaryTests](../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ContainerTargetBoundaryTests.cs)固定三個非允許的server／database組合，確認在連線前回IsolatedContainerRequired；在已驗證容器暫移用途marker，則回ContainerMarkerMissing，finally恢復後可重連。這是驗收工具的操作限制，不新增「產品只能連容器」條件，也不授權正式寫入。

I21的[真正CLI測試](../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportCliProcessDatabaseTests.cs)暫時改名必要教師表，實際SqlBulkCopy以InvalidOperationException包住SQL 208，現有CLI因此回exit3／ImportRejected／Committed=false。還原表名後核對所有dbo資料列、ledger與SYS_SEQ保持原狀，重送才正常提交。本案證明必要表缺失時拒絕與交易回滾；不是宣稱產品在所有DML前已掃描所有schema差異。完整415欄metadata另由runner初始化時核對。


I22另在相同真正CLI測試類加入跨年度／來源／學期／section／批次保留案例：6批合成歷史含正常、四種WRONG與品質錯誤。明示替換只改對應selection與SEQ_RPT增量，全部舊資料／封存、多重集合、其他配號與設定保持；重送後全表及七檔報告完全不變。最新71項容器測試通過，詳[跨範圍證據](../../core/design/ulist-cli-migration/evidence/implementation-qa-scope-preservation.json)。


## 書冊依賴拒絕的實際進程

目前[BookCliDependencyDatabaseTests](../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/BookCliDependencyDatabaseTests.cs)使用fresh publish CLI及容器合成書冊資料，測兩種必要選校字典缺失、缺表、缺欄位、無效版型及已移除的license-env參數。資料／ledger／配號全表hash不變，沒有DOCX或成品／暫存目錄；I25的77項整合測試通過。

I23曾使用DejaVu Sans及免費key通過舊adapter的前置檢查；[歷史證據](../../core/design/ulist-cli-migration/evidence/implementation-qa-book-dependencies.json)保留當時邊界。I25移除這兩項執行相依，改驗目前CLI的實際契約；沒有將替代字型當作正式版面驗收。

## 行政錯誤報表（I41）

`test-full-schema.py`另初始化`05-error-report-schema.sql`的QCT_EXPERTISE_ERROR／SYS_B_USER兩表，共33欄。DDL由[I39正式庫唯讀metadata](../../core/design/ulist-cli-migration/evidence/error-export-schema-i39.json)產生，runner核對DDL重現性與container catalog逐項相等。原26表415欄契約保持；只在測試容器增加這兩表，產品命令沒有DDL。

[ErrorReportDatabaseTests](../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ErrorReportDatabaseTests.cs)執行全部13個舊查詢投影，核對SBR原因聚合的批次範圍、多重列、人工專長篩選、錯scope／來源、過期selection與封存hash損毀。[ErrorReportCliDatabaseTests](../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ErrorReportCliDatabaseTests.cs)由fresh publish真正執行import與export-errors，以只讀SQL登入匯出；確認4筆HTML拒絕原值、5個HTML問題，所有dbo表hash及HTTP請求數不變。合成驗收不等同最新全量來源回放。

新worktree先執行`dotnet restore src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/IPWeb.Ulist.IntegrationTests.csproj --locked-mode`，再從repository根目錄執行runner。整合測試刻意不列入無DB的solution驗證；使用獨立loopback容器並於結束後刪除。

## 批次核心建表來源（I42）

正式維護的三表DDL為[001-create-import-batch-core.sql](../../core/operations/database/ulist/001-create-import-batch-core.sql)，作業規範見[批次管理核心SOP](../../core/operations/database/ulist/README.md)。`test-full-schema.py`與`test-import-commit.py`皆透過`import_ledger_schema.py`載入；loader核對核心定義與既有`02-import-ledger.sql`前三表逐字一致，再載入其原有SOURCE_RESULT／ISSUE兩表。02檔保留作相容性對照，正式核心建表應使用core/operations內的獨立腳本。

全schema runner新增首表建立後故障回滾、同名衝突物件保持原狀、唯讀schema檢視22欄／8個PK欄位／2個FK檢查。xUnit另驗證跨連線持久化、重跑建表拒絕且不改既有資料、複合主鍵、FK非cascade及孤兒關聯拒絕。錯誤明細兩表與既有SBR_IMPORT_ERROR本批沒有變更。
