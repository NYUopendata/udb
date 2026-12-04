# 實作進度

使用者目標為完成整體遷移，並以功能與邏輯等價為主。以下是實作證據，沒有取代原本四命令與端到端驗收範圍。

## I1：WI01基礎與部分WI04純規則，已完成

- [獨立solution與操作說明](../../../src/ulist-cli/README.md)：SDK 10.0.402、鎖定套件、獨立verify／publish。
- 17個不可變class primitive及FieldResult；型別相等不包含來源座標，原文與品質問題保留。
- 五個純規則：系主管、院主管、年限／學分0、年限錯誤呈現資格、代理姓名。
- 四命令只有入口，尚未執行匯入、比較、投影或書冊；非help回NotImplemented／exit4。
- [證據摘要](evidence/implementation-foundation.json)：160個測試通過；13份legacy純類別在test-only oracle直接編譯執行；年限規則有效RED→GREEN。

重現：在repository根目錄執行`src/ulist-cli/scripts/verify.sh`。不會連線DB或讀真實教師資料。第一批來源／測試詳見新CLI README。期望值為程式行為或使用者已確認例外，沒有套用矛盾的Shared舊測試期待。

## I2：來源清洗與CLI唯讀校區比對，已完成本批邊界

- [Python轉換器](../../../tools/ulist-normalize/README.md)：114高教／技專兩個明示profile、12張標準表、manifest／provenance、原文與格式追溯、錯誤Excel、來源hash及非循環批次fingerprint。
- 使用者指定整格NULL清洗為`-`；不轉0、不截字，數值合法性仍留CLI判斷。13份原始檔共534格替換；107,074來源列含39標題／說明列，107,032列輸出、3列表示錯誤。獨立回放逐格核對2,441,092格及所有來源座標／守恆，原檔hash未變。
- [校區補值](campus-enrichment.md)依最新指示只放CLI。QueryService一個參數化SELECT讀最新公開SECOND，Lookup建字典一次，SchoolMustHaveSingleDeliveryCampus.Apply確保每校一Y其餘N。缺Y或多Y整校待處理，原文與舊鍵保留。
- `import --compare-campuses-only`已可讀標準Excel並產生受限權限JSON比較報告；不寫DB、不改原Excel。完整import及錯誤Excel整合仍未完成。
- 正式庫僅唯讀schema／基準；查得最新114學期1 SECOND、149校、231筆校區。三表49欄metadata含三個IDENTITY，據此建立[容器DDL](../../../docker/ulist-import-mssql/campus-schema.sql)。沒有正式DB寫入或功能驗收。
- 容器使用獨立資料庫及唯讀查詢帳號，驗證7筆固定情境與完整235筆校區。最新規則後147校通過；2校5列缺乏可確認Y。226列精確補值、4列由同校唯一Y推導N；逐筆獨立比對通過，容器測畢移除。
- 測試：Python18通過；.NET178通過、0失敗0跳過，xUnit2.9.3＋NSubstitute6.2.0已實際使用。175前的測試數及9筆待處理屬單校唯一Y規則之前，不作最後結論。
- [本批證據](evidence/implementation-normalization-campus.json)只存摘要及hash，不含教師原文、校區列或憑證。全量產物保留在受限暫存目錄，未加入Git。

## I3：前後空白、最新年度SECOND及核定跳過

- 前一commit為`1d889e774`。Python清洗版本升為trim-whitespace-null-to-dash-v2，375格去前後空白、534格NULL→「-」，共909格；原始值與分步紀錄保留。全量13檔、107,074列及2,441,092格獨立回放通過，3列原有表示錯誤仍保留。
- 校區QueryService先找最新年度，再篩SECOND；最新年度只有FIRST時明確回報缺基準，不回退前一年。容器先驗證舊行為RED再修正GREEN。
- 空大校區已匹配Y。使用者核定元培4筆校區跳過自動補值，CLI明示skip scope並保留全部來源列與原因，不擴張到該校其他資料。
- 最新容器結果：148校231列通過唯一Y規則；元培1校4列SkippedDataIssue；未核定Unresolved為0。全部資料庫驗收仍只在容器，未變更正式庫。
- Python20測試、.NET179測試、Release build／publish及容器全量比對通過。最新證據：[implementation-trim-latest-year.json](evidence/implementation-trim-latest-year.json)。I2證據保留為歷史基準，不作最新行為結論。

## I4：完整目標schema與交易配號

- 前一commit為`3b7202f0f`。正式庫唯讀取得19目標表＋7參照表、415欄、20個IDENTITY及PK／unique；26表沒有CHECK／FK／trigger。產生可重現的容器DDL並回讀比對，教師表歷史column_id缺號明示排除，保留有序欄名及其餘擷取屬性。
- 查明IPEntities.GetsysKey使用SYS_SEQ計數表，Int32遞增後轉12碼大寫十六進位。新SqlReportKeyAllocator參與呼叫端交易，UPDLOCK／HOLDLOCK避免並行重號；不讀或使用正式配號值，不自建缺少的計數列。
- 11項獨立xUnit容器測試通過：格式、並行800鍵、資料與計數共同回滾、容量、空批／負數／缺列／跨連線交易，以及SqlBulkCopy精度與專長長度。配號實作前5項失敗、3項精度探測通過；完成後補長度及連線邊界，11項全通過。
- 真實numeric(18,0)批次寫入1.25→1、1.50→2、-1.50→-2；教師450字／查詢250字可完整保存，超長明確拒絕。未將格式文件的小數規格覆蓋現行DB；後續匯入結果須揭露儲存精度變化。
- [本批證據](evidence/implementation-schema-key-allocation.json)及[容器重現步驟](../../../docker/ulist-import-mssql/README.md)。只完成schema與配號底層，未完成字典、ledger、全表匯入或其餘命令，整體目標仍active。

## I5：全表package接收與來源關聯回放

- 前一commit為`4dda66c2f`。完成.NET串流12表reader、內嵌既有契約、manifest／四產物hash、來源座標及disposition守恆、跨語言semantic hash與fingerprint核對；不把十進位缺值`-`轉0。
- 建立來源隔離的學校、衍生學院、學系、學制及三路教師關聯。原先暫以重複父ID為拒絕，對照原碼與legacy實跑後撤回：父物件依首筆建立、每筆來源仍保留參照；不將此去重套用到教師。兩個有效RED→GREEN固定此行為。
- 29項新測試含20項package及9項關聯；暫時注入教師ID去重後3項測試失敗，還原後全部通過。缺產物分類另有有效RED→GREEN。最終208項一般測試、Release build／publish通過。
- 全量讀107,074來源紀錄、107,032標準列、2,441,092格，與Python hash／fingerprint一致；3筆前處理拒絕仍在Origins。以未修改的legacy模型關聯方法核對每筆父參照：706學院，106,310列關聯成立、722列缺父資料，5筆重用父參照；58筆舊教師ID去重拒絕為使用者已確認例外。
- [本批證據](evidence/implementation-package-relations.json)及[重現命令](../../../src/ulist-cli/README.md)。新增LegacyOracle引用只存在測試，未將legacy編進產品；原始資料沒有加入Git。本批沒有DB操作，不重跑未變更的SQL容器測試。
- 這是輸入與關聯接線，不是完整import驗收。欄位型別／品質規則、字典、WRONG映射、ledger、結果Excel及單一交易仍待串接。

## I6：完整import validate、候選投影及錯誤Excel

- 前一commit為`01d2b5cb8`。CLI已接通`import --mode validate`，共用I5reader，兩個QueryService分別一次載入參照及校區；不取號、不寫資料庫。依原Form／AppService投影17張匯入表（正常、關聯、四種WRONG與SBR_IMPORT_ERROR），品質問題保存候選，解析／長度／精度溢位／父資料問題明確拒絕。
- 新增國私立、校區分類、行政單位類型、沿革primitive與TeacherRoleClassifier、TeacherImportQuality、CampusImportQuality、OrganizationContactQuality、UniversityImportQuality、ProjectedCampusMustKeepSingleDelivery；原五個業務規則直接復用。保留校長角色先改、院主管姓名雙issue、院教師不可達分支及年限重複issue；35當量等使用者例外仍生效。
- 期間／學制／CITY基準唯讀取得1／39／22筆；技專學制碼有多筆，回到Public首筆選取並記279個多筆診斷，沒有變成整批拒絕。每批封存字典順序與hash，原無ORDER BY的跨次穩定性不宣稱已證明。
- 實際schema檢查與候選父參照連動；非法`-`數值不轉0、超長不截斷。結果含16筆numeric(18,0)預期儲存精度變化；四種WRONG依自身容量判斷，教師正常450字／WRONG100字分開。SQL escape不污染原字串，沿用N09。
- 全量容器`validate`：107,074來源身份獨立守恆；106,248 Accepted、15 AcceptedExistingParent、769 Rejected、3 RejectedNormalization、39標題說明；89,059正常教師、491學制WRONG、215教師WRONG、181個legacy issue候選。共1,253個結果問題／診斷，不能把issue數當拒絕列數。
- 校區模型原碼對非空ID取首筆，空ID產獨立身份。技專5065馬偕兩校區ID同0，首筆重用後唯一Y消失，新增候選階段明示檢查並拒絕兩筆待修正；沒有擴張核定skip。元培4筆各保留跳過原因，即使父候選重用也不漏記。2026-12-01 U24：技專該欄實為分類代碼，校區身分改為學校＋名稱＋地址，詳[校區補值](campus-enrichment.md)。
- `import-result.xlsx`有Summary／Accepted／Excluded／Rejected／Issues；附JSON摘要、參照與校區快照hash及程式hash。每列可定位原始provenance。檔案先寫私人暫存再發布新目錄，不覆蓋；所有Excel外來值為文字。
- 240項xUnit＋NSubstitute、Release build／publish通過；初始候選3個有效RED，校區身份／唯一Y／skip保留另3個有效RED，修正後全通過。容器實際CLI回exit2／Committed=false，檢查輸入hash、全來源身份、Issues列數及26表不變，唯讀帳號寫入被拒。測畢移除容器。
- [本批證據](evidence/implementation-candidate-validation.json)；[CLI操作](../../../src/ulist-cli/README.md)及[容器runner](../../../docker/ulist-import-mssql/README.md)。Form欄位映射與品質分支仍以靜態原碼＋手寫expected驗證，沒有全WinForms執行或寫入後逐欄等價證據，不能宣稱已完成commit。

## I7：完整import commit、交易與結果恢復

- 前一commit為`000c85022`。接通CommitImportService、SqlImportBatchStore及CommittedImportReport；沿用I6候選／Domain規則，17目標表、SYS_SEQ、五張CLI ledger同一Serializable交易。並行同批只寫一次；所有新列ACTIVE=N。
- receipt保存當批實際參照／校區／規則hash及報告archive。相同操作先取原收據，不重查字典／基準、不配號、不重插；新BatchId須明示替換當前selection，舊業務列／人工資料不刪。first／second／third各自選定。
- 報告先在交易內私人暫存製作，提交後發布；前段失敗全回滾，後段失敗回Committed=true／exit5，可用原收據恢復。archive損壞不誤報回滾；提交回應無法確認時Committed=null。詳[交易與失敗語意](import-commit.md)。
- 3個協調測試有效RED→GREEN，新增6個一般測試；最終246項xUnit／NSubstitute、Release build／publish通過。容器19項包括原11項＋8項完整交易／恢復；合成正常候選全部欄位及參照逐值核對，四種WRONG皆實寫。
- 全量兩來源107,074列：200,963筆業務／關聯／錯誤列寫入，89,059正常教師、491學制WRONG、215教師WRONG及181個legacy issue；所有來源處置與1,253個issue保留。元培4筆skip原因、馬偕2筆校區拒絕及3筆前處理拒絕未遺失。
- 新連線核對DB增量、全部row map與原公開學校；重送原命令沒有新增或配號。Python直接讀標準Excel核對89,059教師的姓名／ID／專長／代理姓名、9,256學制三個decimal，另對全部issue欄位與Excel逐值比對。
- 全量CLI exit2／Committed=true；22.633秒是該次量測，不作SLA。來源hash不變；本批未連線正式DB。I8更正：I7的runner清理失效，殘留容器於I8才確認移除，原清理宣稱撤回。私有最新產物import-commit-i7-final.json及其-results/，合成交易證據commit-synthetic-i7-archive.json。
- [證據摘要](evidence/implementation-import-commit.json)。沒有原WinForms全欄位oracle、SQL提交瞬間斷線注入或其他三命令驗收，不能標整體完成。

## I8：教師專長差異、QC交易與可恢復報告

- 前一commit為`52a7903cd`。expertise-diff完成report／commit，正常教師三路與WRONG直接比較，不需要Teacher Query。QueryService一批載入SQL collation下的配對及相等事實，純Domain `ExpertiseDifference.Apply`保留NULL真值表。
- 本期依selection／row map指定批次，歷史明示公開年度／學期／section；不加入當期發布gate或教師去重。多筆歷史保留全部組合，投影身份含參與join的RPT_SEQ，避免同TeacherKey多版本被合併。
- QC、SYS_SEQ、操作收據、pair row map及報告archive同交易；fresh snapshot衝突拒絕、失敗回滾。既有人工QC不改動，同次操作不重送；報告發布失敗exit5，以OperationId恢復原報告。
- 正式來源只SELECT擷取113學期1 SECOND公開基準必要欄位，包含151校及83,011教師；未變更正式DB。九表快照存私人目錄，容器初始化後逐欄及重複次數回讀核對。與校區最新114 SECOND的用途分開。
- 全量容器：107,074原始來源先完成import，再比較89,274教師／主管來源與83,011歷史投影；89,313比較組合中18,317 Selected、70,996 Excluded、0儲存拒絕。獨立SQL對五個QC業務欄位及重複次數完全一致；唯讀報告、人工QC保留、報告恢復及重送均通過。
- 一般測試259、容器27全部通過，Release build／publish零警告零錯誤。差異規則初始7項有效RED；同TeacherKey實體版本案例先失敗，再補RPT_SEQ身份通過。含跨來源同名同校碼隔離、SQL大小寫／尾端空白、NULL、WRONG、快照衝突與QC回滾。
- 全量SQL曾因錯估基數採Nested Loops造成重複掃描；觀察實際request／plan後加入RECOMPILE、HASH JOIN、MAXDOP 2，沒有更改比較語意。最終比較／提交／恢復回放85.495秒是一次量測，不作SLA。
- 更正I7清理宣稱：runner教師姓名覆蓋容器名稱，造成殘留；I8核對用途／loopback／無mount後補移除。改用container_name，兩個runner均確認移除後才產Passed報告；本批全量與27項容器測試皆確認清理完成。
- [設計](expertise-diff.md)及[證據](evidence/implementation-expertise-diff.json)。沒有執行原WinForms整支程式或COMMIT瞬間網路故障注入；不把獨立SQL比對擴張為所有legacy功能等價。

## I9：教師查詢產製、原SQL等價及Unicode參照更正

- 前一commit為`b3bfc8681`。create-material-view完成preview／commit；QueryService批次載入三路聘任與字典，TeacherMaterialEligibility.Apply明示原碼資格。保留系聘允許缺／停用職級、院聘與行政聘要求啟用職級的差異，NULL轉空字串，未知專兼任保留原值但顯示空字串。
- 多學制只判資格、不展開教師；不同字典標籤保留原SQL全部組合及診斷，完全相同標籤不展開。教師來源與實際聘任身份各自保留，主管、WRONG及缺父來源都有排除原因。學校IMPORT_TYPE及period年度／學期篩選不可省略。
- SYS_RPT_TEACHER_QUERY、配號、操作收據、row map、archive及selection同一交易；fresh snapshot衝突拒絕，明示替換只更新selection，人工及歷史列保留。報告發布失敗可由OperationId恢復；同次操作不重插。
- ImportStorageContract補Big5 varchar位元組與可編碼性驗證；專長250字等實體限制保留，超容量明確拒絕，不截斷或變問號。初始純規則15項有效RED；補學校section／年度篩選時2項有效RED，修正後全通過。
- 一般測試284項、容器37項通過；Release build／publish零警告零錯誤。容器涵蓋28欄、NULL、複數學制／聘任、字典多值、並行重送、替換及失敗回滾、first／third隔離與缺父來源守恆。
- 全量新容器先匯入107,074來源，再處理89,274教師／主管來源；69,778 Selected、19,415 Excluded、81儲存拒絕。原FrmTeacherQuery SQL的21個業務欄位、重複基數及排序完全一致；生成鍵、狀態、時間、配號與row map另驗證。唯讀preview、人工其他section保留、報告恢復及重送都通過。
- 發現Python直接讀Big5 varchar會破壞字典文字，改為SQL端CAST nvarchar。I6～I8舊CITY fixture無法證明高教校區縣市碼正確，歷史hash與產物保留並明示限制；本批新匯出參照1期間／39學制／22CITY及14教師查詢字典只用正式SELECT。新容器回讀字典，另逐筆核對223校區縣市代碼；正式庫未寫入，元培4筆補值例外保留。
- 產品查詢曾因基數錯估／重複掃描逾時；依實際plan拆開來源保留與主投影、集合化字典／學制資格，再套用RECOMPILE／HASH JOIN／MAXDOP 2。最終產製與提交恢復105.219秒只為單次量測，不承諾SLA。
- 最新私有回放`material-full-i9-final.json`、容器`material-synthetic-i9-accepted.json`；兩者確認移除容器後才產Passed。詳[設計](teacher-material.md)、[參照更正](reference-unicode-correction.md)及[I9證據](evidence/implementation-teacher-material.json)。沒有執行原WinForms UI、書冊或COMMIT瞬間網路故障注入，整體目標仍active。

## I10：書冊查詢、內容組裝與DOCX結構，完整渲染待驗收

- 前一commit為`cde4f8f0f`。creat-book入口、一次批次唯讀QueryService、BookAssemblyService及獨立Documents adapter已接通。從選定import基礎表讀取七個結果集，不依賴Teacher Query，不用原硬編碼114／SECOND。
- 依原View及ExportDoc保留選校／字典重複、沿革DISTINCT、校區與表格不同電話格式、職稱簡化、代理分支、學制FOR XML PATH及實際COLLEGE_KEY排序。19項顯示規則先有效RED再GREEN；未無聲修正「不分院」未使用SEQ或部分職稱代理前綴消失的舊行為。
- 全量隔離容器先完成107,074來源匯入；唯讀書冊查詢149校，與逐校／院執行的原SQL全部值及重複次數一致，BookModel顯示欄位全部獨立核對。149校規劃15檔，469沿革、223校區、2,479行政主管、465學院、3,255實際院系主管、264其他單位；校／院／行政排序與來源處置守恆通過。
- 初版驗收把未被GetCollege選入書冊的207筆預取院主管也計入，與原UI呼叫範圍不符。保留失敗紀錄，改依選定學院核對並另外逐欄比對整份BookModel；最新`book-full-query-i10-diagnostic.json`已通過，沒有改產品資料讓測試轉綠。
- 正式來源只有SELECT取得7筆校序字典、79筆組織對照、35筆學制顯示對照；初始化與功能驗收全在新容器，回讀字典及書冊查詢前後表／配號不變，容器確認移除。SQL批次50.453秒只為單次量測。
- 312項一般測試、43項容器測試通過；Release build／publish零警告零錯誤。測試含小型合成DOCX的A4／字型宣告／灰底／重複表頭／不可拆列及頁面分隔，缺字型／授權拒絕、第2檔失敗清理；不把免費模式的小檔測試稱作完整DOCX驗收。
- 產品GemBox鎖2026.10.123；原25.3.30.1365只有net30，直接restore有NU1701，產品未壓掉告警。既有授權不能用於新版，PMingLiU也未找到，已詢問使用者設定位置。私有研究探測另證明舊套件加System.IO.Packaging可用原授權存301段合成DOCX，僅作後續舊版對照／版型研究，未切換產品依賴或宣稱完整跨平台支援。
- 所有書冊先在私人目錄製作，全部成功才發布；原始教師資料、授權及字型未加入Git。詳[書冊設計](book.md)及[I10證據](evidence/implementation-book-query.json)。仍需完整DOCX及逐頁渲染、其他匯入欄位、提交瞬間斷線與QA結案，整體目標active。

## 下一個完整功能邊界

1. WI08：查詢／內容已驗收；取得或解決GemBox授權與PMingLiU資源，再完成完整DOCX及逐頁渲染。舊套件私有探測可供版型對照研究，不能直接當產品驗收。
2. WI09：在I14已完成的同容器回放上接完整creat-book及最終QA交付。兩套CLI獨立建置已於I12完成，正常／WRONG欄位對照已於I13完成，正常集合的原Form品質迴圈已於I15對照；保留3筆來源表示錯誤與核定元培skip，不猜測有效資料。

## 目前不可宣稱已完成的項目

完整creat-book DOCX／渲染及全部QA關閉仍未完成。三個寫入store的提交瞬間網路故障已於I11驗收；正常／WRONG欄位已於I13逐值核對，正常集合的品質錯誤已於I15對照原迴圈；這些證據不能反證所有來源選入資格或原WinForms UI執行結果。最新庫114 SECOND與測試來源114 FIRST的校區比對驗證的是指定最新基準機制，不冒稱跨年度驗收。整體目標維持active。

## I11：三種提交網路故障，三個寫入store通過

I10已提交`3c9bf49a0`。本批新增容器TCP代理，涵蓋COMMIT送出前中斷、提交回應遺失、回應遺失且恢復連線不可用。import／expertise-diff／create-material-view各三案，52項容器測試全數通過。新連線確認收據、業務列、row map與配號；恢復／再次重送保持原archive且不重寫。沒有產品程式變更或正式DB存取。

證據見[提交網路故障驗收](commit-network-acceptance.md)及[I11摘要](evidence/implementation-commit-network.json)。私人最新為`commit-network-i11-all-stores.json`及TRX，容器移除已驗證；first的46項只涵蓋import。一般312項未在本批重跑，沿用I10且不冒稱本輪新結果。

下一步仍為書冊授權／字型與完整渲染、其餘import欄位等價對照、四命令整體回放與既有CLI獨立建置／QA。此批只關閉store提交瞬間斷線缺口，不代表整體完成。

## I12：命令參數錯誤與兩套CLI獨立建置

修正import缺必要參數時仍回NotImplemented／exit4的殘留入口；現在交由既有參數檢查回ImportValidationRejected／exit3、Committed=false。有效RED顯示原出口4與預期3不同；修正後312項一般測試、Release build／publish通過，0警告0錯誤。沒有更動匯入規則或DB交易。

兩個私有目錄分別只含既有CLI或新Ulist程式；兩者均建置並publish成功，產物沒有對方業務assembly。既有CLI以`bce8d1a77`已追蹤檔案封存，排除工作區其他未追蹤測試；建置203警告0錯誤，單元2666、架構152、分析器9項全部通過。沒有執行其餘測試專案或任何DB測試，不宣稱整套既有CLI回歸。

新Ulist獨立發佈仍需兩個共用資料資產：標準workbook契約與實體schema JSON，這不是依賴既有CLI。第一次publish命令誤帶僅restore支援的--locked-mode，MSB1001失敗已保留；改為locked restore後no-restore publish，最終v2通過，四命令help及import缺參數檢查通過。

證據見[I12摘要](evidence/implementation-independent-build.json)。本批沒有資料庫存取；I11的52項容器測試未重跑，歷史結果不冒稱本輪新驗收。剩餘工作是書冊完整DOCX／渲染、其餘import欄位等價、完整四命令回放與QA結案。

## I13：匯入欄位原碼對照與全量容器逐值核對

I12已提交`6c5bd7aa6`。直接擷取舊FrmRptQueryImport／AppService方法本文並連結原DataTable／domain／command，新增test-only欄位oracle。沒有修改產品業務程式。verify.sh檢查產生檔與原碼一致，314項一般測試與build／publish通過，零警告零錯誤。

全量200,782候選／3,471,921欄位值核對通過；新容器實際寫入200,782筆／3,271,139欄位值通過，16筆numeric精度變化明確核對。107,074來源守恆、200,963總寫入（含181 issue）、重送不取號／不插入及容器清理皆通過。字典及campus快照hash一致，未查正式庫。

既定差異分開計數：39欄單引號不加倍、211筆空外部教師ID不虛造GUID、元培1筆實際校區候選保留NULL；來源4列略過原因仍完整保留。原代理姓名／人工校區補值在oracle輸入前明示套用。詳[匯入欄位對照](import-field-equivalence.md)與[I13證據](evidence/implementation-import-projection.json)。

全量有14張正常／WRONG表，另外2張WRONG由合成案例覆蓋。此oracle不驗證候選資格或生成鍵；181 issue是報告對存庫，不能擴張成原Form完整品質判斷。完整WinForms未執行。下一步是書冊授權／字型及完整渲染、四命令同批回放與最終QA，不再將正常／WRONG欄位逐值核對列為缺件。

## I14：原始檔重播與同容器連續驗收

I13已提交`048a36c9d`。新增test-command-sequence.py，把既有完整import、原碼欄位oracle、專長差異、教師產製及BookReplay接在同一個新loopback容器。共用字典只初始化一次，仍各自回讀核對；沒有產品業務程式變更或正式資料庫存取。

13份原始檔重新清洗，107,074來源、107,032標準列、39說明列、3表示錯誤；375格去空白、534格NULL替換。獨立回放逐格核對2,441,092格及原始hash，Python20項測試通過，CLI PackageReplay再次驗證套件。新舊manifest僅產物位元組hash不同，語意與批次fingerprint相同。

同容器匯入200,963記錄，正常／WRONG的3,271,139存庫欄值對原碼期望一致。接續18,317筆專長QC、69,778筆教師產製與149校書冊內容，原SQL／BookModel逐值與重複基數通過。元培4來源只略過公函補值；馬偕2筆校區問題與原始3筆表示錯誤維持報告。

各階段後以新唯讀連線核對當批目標資料及全部五張import ledger有序hash，其中issue ledger為1,253筆。最後三個原命令重送，分別回AlreadyImported／AlreadyCompared／AlreadyMaterialized，exit2／0／2；資料、配號、報告hash均不變。最終測試配號100289058；QC18318與TeacherQuery69779各包含一筆保留的人工fixture。

最終私人證據`sequence-i14-final.json`，容器移除已驗證；first是使用舊套件且只凍結四表ledger的先前通過紀錄，保留其限制。完整DOCX未產生，full_four_command_acceptance及document_rendered明示false。一般314項與容器xUnit52項分別沿用I13／I11，本批未重跑，不混稱為本輪結果。

詳[連續驗收](command-sequence-acceptance.md)及[I14摘要](evidence/implementation-command-sequence.json)。更新worklog／handoff與目前進度，選擇性atomic coding commit、不push。下一步仍是完整書冊／渲染、原Form品質處置對照及64案例／6項QA發現逐項結案；整體目標active。

## I15：原Form品質迴圈與181筆錯誤的獨立對照

I14已提交`824ae5e52`。本批以test-document-writing檢查剩餘證據，優先補足181筆SBR_IMPORT_ERROR先前只有報告對DB的缺口。原樣擷取FrmRptQueryImport逐校迴圈、CheckUniversityComment、AddErrorMessageRow及郵件／網址檢查；原Reader／AppService／DataTable照常執行，DB配號／查詢以離線測試轉接替代，不執行原UI或bulk寫入。

106,954個正常物件的原迴圈產生69筆問題；依已核定六碼郵遞區號增加2筆、35中文字當量增加110筆，期望181筆，與新版候選七項組合及重複基數完全一致。58筆舊教師ID去重拒絕以明示測試轉接獨立保留。輸入集合由正常候選提供，因此此證據不獨立證明來源選入／拒絕資格，沒有改產品業務規則。

新增五個合成案例，驗證空子集合八筆問題、角色改寫後主管資格、學院主管雙姓名錯誤、Y／N與不分院、六筆零年限錯誤及核定例外。暫移除第二筆姓名錯誤後有效失敗，expected2／actual1；還原後319項一般測試與Release build／publish通過，零警告零錯誤。初次代理旗標fixture超容量及簡史欄名錯誤已修正，失敗紀錄保留，不列產品缺陷。

新loopback容器重新匯入107,074來源、200,963記錄，181筆錯誤的內容、來源、學校及DataKey均與原碼期望一致；正常／WRONG仍有3,271,139欄值及16項儲存精度調整核對通過。重送無新增或配號，容器已確認移除。本批正式庫未存取；52項容器xUnit沿用I11，不冒稱重跑。

最新私有產物為projection-quality-i15-first及import-quality-i15-first.json，均通過；詳[品質對照](import-quality-equivalence.md)及[I15證據](evidence/implementation-import-quality.json)。整體目標active；下一步64個CaseId／6項QA發現逐項映射、完整DOCX與版面驗收。worklog／handoff與本批測試原子提交，不push，其他工作檔保持原狀。


## I16：64案例對照、來源邊界及報告故障斷言

I15已提交`9966ea3fc`。依test-document-writing逐項核對64個CaseId的斷言與證據；結果42已證、21部分、1未證，不以測試總數代替四命令驗收。QA-02／03原設計缺口解除，QA-01／04／05／06仍部分解除，具體缺口見[案例對照](qa-case-evidence.md)。

新增7項Python測試：實體來源遺失、只有表頭的合法空表、重複姓名alias、稀疏欄位與格式尾列、未知小計不漏列、五種特殊字串完整raw／Excel往返、主管別名與manifest／not_supplied。初次N12測試以zip讀稀疏Excel列，漏掉尾端空欄；改以契約完整寬度讀取，產品及期望不變，原失敗log保留。三路各13筆同名同ID主管仍各有獨立教師鍵與關係、來源全部Accepted；沒有新增12位上限。

I16增加BusinessOrReportFailureRollsBackAllRowsLedgerAndSequence的分支callback及錯誤訊息斷言，並核對全部候選表、五張ledger與配號共同回滾。I17更正：I16曾誤判原報告故障被教師寫入故障遮蔽；實際SqlImportBatchStore先建立archive再執行bulk，原failReport=true已能觸發報告失敗。I16變更屬明確化測試斷言，不是補回原本未執行的分支，也不是產品缺陷。

27項Python、322項一般xUnit及Release build／publish通過；全新loopback容器52項xUnit及26表415欄metadata回讀通過，容器移除已確認。沒有正式庫存取，沒有重跑完整原始資料／DOCX。I12／I14／I15共39份歷史私有產物hash重核一致；完整來源證據仍引用原批次，不冒稱本輪執行。

最新[摘要](evidence/implementation-qa-cases.json)保留程式／測試hash、失敗與成功log、容器TRX。未完整證明的22項案例明列於對照；下一步補可獨立執行的輸入順序、角色、特殊字串鏈路與SQL故障反例，再處理完整書冊資源與渲染。整體目標active，不push；元培只跳過公函補值、其他資料照常。


## I17：補足五個驗收情境並更正報告執行順序判讀

I16已提交`55497aa6d`。本批補足N09、R03、R07、R09及D04；64案例目前47已證、16部分、1未證，剩17項未完整證明，並未宣稱四命令完成。

N09由新合成來源產生器建立12張原始XLSX，實際呼叫Python normalizer產生標準套件；五個教師姓名分別含單引號、HTML、全形、emoji、等號開頭，同外部ID仍各自獨立。.NET reader、候選及新容器逐字相等；結果Excel可依五個來源ID追溯、沒有公式。原文在provenance，不假稱結果Excel另複製姓名。再生成一次套件，semantic／fingerprint／provenance均相同，無真實教師資料加入Git。

新增12個一般案例：父ID唯一時反轉表及列順序仍有相同業務值、關聯、處置與問題重複基數；校長／副校長／混合職稱／主管／三路教師各唯一角色；Y／N／未知招生狀態與3.5年、0學分保留原碼issue及不分系輸出資格。角色及年限另對照原Form品質oracle。資料鍵碰撞案例先證明學校bulk已執行，再讓既有校區UK衝突，全部本批表／五ledger與配號回滾，原有校區不變；不宣稱IDENTITY回復。

更正I16：原SqlImportBatchStore先buildReport，再InsertBatch與bulk，原failReport=true已能走到報告故障。I16稱「被教師寫入故障遮蔽」是審查誤判，已於歷史摘要、worklog、進度、handoff及案例對照修正並保留更正說明；新增明確分支與全表斷言仍有價值，但不當作補回未執行分支。

27項Python、334項一般xUnit、54項新容器xUnit通過，Release build／publish及整合測試專案建置零警告零錯誤。第一次容器runner因新增測試的OpenXML nullable編譯錯誤停止，測試未執行且容器已清除；補齊已驗證節點的nullability後，second完整通過並確認移除。沒有改產品業務程式、沒有存取正式庫或重跑全量資料／DOCX。

詳[最新案例對照](qa-case-evidence.md)及[I17證據](evidence/implementation-qa-boundaries.json)。剩餘優先處理文件排除差異、分類／傳真分機、CLI故障出口、替換競爭與書冊完整渲染；整體目標active。更新本批交接及atomic commit，不push，其他工作檔保持原狀。


## I18：文件排除差異與教師替換故障驗收

I17已提交`699629081`。新增7個一般測試固定文件與程式的差異：行政／院聘／系聘離職教師仍接受，校外教學校區對應2且保留；對內招生／特殊專班、Y／N學制均依原碼匯入。每案業務欄位對照實際legacy Reader／AppService／DataTable；格式儲存格的表名與列號已記入[案例對照](qa-case-evidence.md)。書冊容器案例確認兩標籤與STATUS=Y時仍列學系，改N才排除學院而保留學校，未新增文件限定的跨階段刪除。

教師產製新增實際第3個配發鍵碰撞，SQL回2601／2627；舊selection、舊4列、113 SECOND人工列保留，新列／ledger及配號回滾。另用TVEDB與all兩個operation競爭同一舊selection，只有一個成功，另一個回MaterialReplacementRequired，只配號4筆。這兩個請求的資料相同，沒有宣稱不同即時快照同時提交；沒有宣稱IDENTITY回復。

341項一般xUnit、57項全新容器xUnit通過；Release build／publish及整合專案建置零警告零錯誤。第一次同時啟動兩個build造成共用deps.json檔案占用，MSB4018；待一般測試結束後循序重建通過，屬建置排程問題，沒有改產品程式。容器26表415欄metadata回讀通過並確認移除；正式庫沒有存取。Python與全量原始資料本批未重跑，分別沿用I17及I14／I15證據。

本批補足R10／R11／M05，64案例為50已證、13部分、1未證；14項尚未完整證明，完整DOCX與渲染仍未完成。詳[I18證據](evidence/implementation-qa-exclusions.json)。下一步分類／傳真分機、CLI故障出口、年度／section矩陣及完整書冊；整體目標active。元培只跳過公函補值，其他資料照常；本批atomic commit、不push。


## I19：非空欄位完整鏈路與書冊年度／版本矩陣

I18已提交`79497eca8`。新增合成高教BIFF產生器，用固定hedb-114-v1 profile走真正Python normalizer；一檔12表、4筆資料，行政／學系傳真分機及學系／學制分類共6個非空值，前後空白去除、raw保留。重建套件semantic／fingerprint／provenance相同；xlwt 1.3.0僅用於重建測試BIFF，沒有加入產品執行依賴。

三個一般案例逐欄執行原Reader／AppService／DataTable：行政傳真分機原本不讀，學系FaxExtension讀取但未存入物件，學系兩分類未讀；學制Additional／SchoolSystemType才有映射。新容器由.NET reader讀套件、建立候選、提交並發布結果Excel；電話分機011／012及原傳真格式不變，991／992及學系分類不誤入DB，學制不分系／院設班別實寫，4來源可追溯。沒有為文件欄位新增業務映射。

書冊案例同容器有114 first／second／third、113 third及114 third舊批；4個選定批次逐一核對學校名稱、子資料鍵、校區及學院，舊批／錯年度各明確拒絕，5校資料保留。首次測試誤把原ORAGAN_RELATION LEFT JOIN空列當作學校資料；第二次又誤預期名單全空，實際後備查詢仍選入主管。讀取完整原SQL後固定：空字典列所有顯示欄為空且不列書冊，實際主管仍恰1筆。兩次失敗均為新增測試假設錯誤，產品未改；失敗TRX／log保留，容器均清理。

最終344項一般xUnit、27項Python及59項全新容器xUnit通過，build／publish及整合專案建置零警告零錯誤。26表415欄metadata回讀與容器移除通過；正式庫未存取，全量真實資料與完整DOCX本批未重跑。[I19證據](evidence/implementation-qa-fields-scope.json)保留成功／失敗hash與合成來源生成步驟。

R14／B05補足後，64案例目前52已證、11部分、1未證；12項仍待完整證明。下一步錯目標與CLI故障出口、範圍外不變、教師排序及完整書冊；目標active，元培仍只跳過公函補值。更新worklog／handoff並atomic commit、不push。


## I20：真正CLI進程的報告與提交故障恢復

I19已提交`dca054f48`。新增5項容器測試直接啟動本輪publish的`dotnet ulist.dll import`，沒有以handler或store替身代替退出碼。runner在私人目錄publish並記assembly hash，連線只注入子進程環境，不放參數或輸出。合成特殊文字套件及公開SECOND基準只存在測試容器。

報告目的地被檔案占用時，CLI回exit5／CommittedReportPending／Committed=true。刪除期間基準後原命令仍可從receipt恢復七個檔案，exit2／AlreadyImported；再重送後全部dbo資料列（含archive與SYS_SEQ）及報告hash不變。報告TMPDIR為檔案時回exit4／ImportFailed／false，全部資料列與配號保持操作前狀態、無結果目錄，修正路徑後正常提交。

COMMIT前斷線回exit4／false並回滾；完整回應被截斷且可查證時回exit2／AlreadyImported／true；查證連線也中斷時回exit4／CommitOutcomeUnknown／null。每案直連新連線查核，恢復後只提交一次，後續重送逐表資料／配號及報告hash不變。成功仍有品質issue，因此提交與重送均回2。沒有宣稱IDENTITY消耗回復，也沒有把import進程證據延伸成另兩命令全量故障驗收。

首輪5個新案例漏填合成基準校UNIVERSITY_KIND／UNIVERSITY_SORT，停於初始化而非CLI；59既有案例通過。補齊後second的64項通過，再加刪基準恢復斷言後third的64項通過。全部容器已清除；失敗／成功log與TRX保留於[I20證據](evidence/implementation-qa-cli-process.json)。344一般xUnit及Release build／publish通過，零警告零錯誤；Python沿用I19的27項，本批未重跑。

D09／D10補足，QA-04列明契約缺口解除。64案例目前54已證、9部分、1未證；剩D06／D07、M02與7項書冊案例，整體目標active。產品程式未改、正式庫未存取，未重跑完整真實來源或DOCX。元培仍只跳過公函補值；更新worklog／handoff後atomic commit、不push。


## I21：驗收目標、缺表拒絕與教師排序

I20已提交`0d68ec2cf`。核對使用者邊界與原碼後釐清D06：非測試DB拒絕是本次驗收工具的操作限制，不擅自加成未來產品CLI只能連容器。驗收計畫已明列此區別，沒有放寬正式庫禁止寫入。

新增三種錯server／catalog測試，於連線前回IsolatedContainerRequired；允許的容器暫移marker則回ContainerMarkerMissing，finally恢復後可連線。另在容器暫改必要教師表名稱，實際SqlBulkCopy以InvalidOperationException包住SQL 208；CLI回exit3／ImportRejected／false。還原表後所有dbo資料列、ledger及SYS_SEQ與操作前完全相同，重送正常提交。這是缺表失敗與零持久殘留證據，不稱產品在DML前已預檢所有schema差異。

M02直接執行FrmTeacherQuery獨立SQL，比較原九欄排序序列及同序群組完整20個文字欄位多重集合。固定職級文字10在2前、優先於姓名；中文姓名林甲／陳甲順序對原SQL；兩個同名同序教師仍有獨立來源鍵，連續查詢順序相同。原碼九欄同值後無指定先後，測試不把新版穩定tie-break當成原碼保證，沒有改產品排序。

第一輪69通過、1新增缺表案例誤預期exit4；查原CLI分類並新增底層例外型別／SQL 208斷言後，改固定exit3，第二輪70項全通過。兩輪容器均清除。344一般xUnit、Release build／publish及整合專案建置通過，零警告零錯誤；Python沿用I19，沒有正式庫存取、全量真實來源或DOCX重播。

D06／M02補足後64案例為56已證、7部分、1未證，剩D07與7項書冊案例。詳[I21證據](evidence/implementation-qa-target-order.json)。目標active，元培只跳過公函補值；worklog／handoff與測試證據atomic commit、不push。

## I22：跨年度、來源、學期、section與批次的完整既有資料保留

- 前一commit為`c38174de9`。D07補足，64案例為57已證／6部分／1未證；7個剩餘案例皆為書冊。只有測試與文件變更，正式庫未存取。
- 在全新容器先放入6批合成歷史，涵蓋不同年度、來源、學期、section、同範圍舊批及拒絕批；確保正常資料、四種WRONG、品質錯誤及ledger不是空集合。真正CLI不帶replace回exit6且所有表不變；帶明示替換才成功。
- 核對所有dbo表的既有完整資料列多重集合，包含報告archive、NULL、timestamp與trace；新增筆數核對新收據。只允許指定selection切換及SEQ_RPT合法增加，其他5個selection、另一計數列與配號設定均相同。再次同命令回AlreadyImported，全表與7檔報告hash完全不變。
- 歷史資料為記憶體修改合成fixture後重建候選，無宣稱所有歷史來自重新驗證的標準Excel；新批由真正CLI讀固定套件。來源共19列（12標題／7資料），不可只用輸出資料列當來源守恆總數。
- 71項容器xUnit通過，26表415欄DDL回讀一致，fresh publish成功、容器移除已驗證。首次70通過1失敗是上述來源數誤假設，修正後通過；保留失敗紀錄。一般344項沿用I21，Python27項沿用I19，未重跑全量或DOCX。
- [本批證據](evidence/implementation-qa-scope-preservation.json)含來源與私人產物hash。下一輪從剩餘書冊依賴、實際文件與渲染驗收繼續；授權／字型問題已問未答，不重複詢問。

## I23：書冊命令的依賴失敗與唯讀證據

- 前一commit為`842155ea8`。新增六個真creat-book進程反例，B06補足；64案例58已證／5部分／1未證，剩6項皆涉及實際文件或渲染。產品程式未改、正式庫未存取。
- 缺UNIVERSITY_TYPE或BUILD_TYPE必要選校字典時沿用原INNER JOIN，回EmptyScope／exit3且來源校仍1；缺校區表或組織SEQ欄回BookDatabaseFailed／exit4與SQL208／207；缺授權或字型明確回exit3。全dbo資料與配號／ledger保持，無DOCX及成品／暫存目錄。
- 為走到SQL錯誤分支，測試明示使用既有DejaVu Sans及免費key；所有反例都在Render前結束，沒有分拆文件或把此字型當正式PMingLiU替代品。原View已轉參數化SQL，B06不再誤列固定View為必要部署。
- 全新容器77項xUnit通過，26表415欄DDL回讀一致、fresh publish成功且容器移除已驗證。整合build零警告錯誤；一般344項沿用I21、Python27項沿用I19。沒有完整原始資料／DOCX重播。
- [證據摘要](evidence/implementation-qa-book-dependencies.json)含來源、測試字型與私人產物hash。完整文件與版面仍需有效資源；先前授權／字型問題已問未答，不重複詢問。

## I24：舊授權的完整DOCX私人相容性探測

- 前一commit為`27d8c2c32`。目前產品adapter直接改用舊25.3.30.1365時建置失敗：NU1701警告與FontFile缺少的CS0246。未壓警告、未修改產品套件。
- 原樣擷取CreateDocument及其兩個helper，排除新版字型檢查後，舊組件搭配System.IO.Packaging 10.0.2可在.NET10存出完整149校／15份DOCX。I14 BookModel雜湊與封存一致；714表、48,076格與466,300個非CR／LF／TAB文字字元順序比較全部相符。原10校分檔且使用有效舊授權，沒有免費切碎。
- 私人探測不等於目前CLI：沒有呼叫產品Render、沒有字型／版面渲染，沒有完整故障重試。64案例仍58已證／5部分／1未證，6個書冊案例仍未結。
- 原授權暫存0600檔已刪除，真實DOCX維持私人700目錄／600檔案，Git只存摘要及hash。無資料庫存取；77容器、344一般、27Python皆沿用既有通過證據，沒有重跑。
- [相容性調查](book-renderer-compatibility.md)及[證據](evidence/implementation-book-renderer-compatibility.json)保留成功與失敗邊界。下一步利用既有OpenXML套件實作同版型的DOCX adapter，以消除自行增加的新版商業授權相依；不能把本輪探測當完整驗收。PMingLiU實際渲染仍缺資源，先前問題不重問。

## I25：實際DOCX產檔、快照修正與四命令連續驗收

- 前一commit為`52496412d`。書冊改用既有DocumentFormat.OpenXml 3.5.1，保留原BookModel、10校分檔、PMingLiU宣告、A4及原版型。移除新增GemBox授權／主機字型前提與舊參數，manifest為ulist.book-result.v2，FontRenderingVerified=false。產品不降用net30、不抑制相容性警告；發布前清空本專案既有publish目錄，避免殘留已移除元件。
- 舊元件以無個資的11校合成模型產生獨立XML基準，含兩檔、多校區、空值、特殊文字、長校院系名、同名學院及中文十一標號。新版body內容／格式／分節對照及OpenXmlValidator通過。首次對照發現末段缺空pPr、table-style的tblLayout不符schema，修正後通過；fixture與資產hash可追溯，真實書冊未加入Git。
- 全量first停在第2檔故障marker未出現，未保留該子程序狀態，不推定其原因。second新增診斷確認exit6／BookSnapshotChanged：2,479主管列的跨校交錯順序不同，所有逐校順序與多重集合、BookModel文件內容均相同。診斷摘要另有nested Values造成的TypeError，已修正，從已保存兩份快照獨立重算確認根因。
- BookSnapshotTableOrder.Apply對六個子清單穩定按學校鍵分組，保留校內SQL順序及重複次數；Universities出版順序不動，仍一次SQL批次。school-groups.v1納入規則hash。回歸先得到有效1失敗／2通過，再實作轉綠；更早一輪另有fixture缺聯絡欄的失敗，未當成產品缺陷。一般348項及最新77項新容器測試全部通過，Release build／publish零警告錯誤。
- 最終third重用I14標準套件，107,074來源在同一新容器真正執行四命令。正常／WRONG的200,782記錄及3,271,139存庫值對原碼一致；181品質問題對原Form及核定差異，正常集合仍由候選提供。專長QC18,317、教師查詢69,778，保留既有品質及拒絕資料。
- 真正creat-book以唯讀帳號與固定快照：第2檔EIO、exit4／BookFailed／false，先確認第1份已存在，清除暫存且無成品；移除攔截器後同命令exit0，產15份／149校、714表／48,076格／466,300文字字元，內容／順序／對齊／分節及manifest hash一致。既有結果回exit3且檔案不變。三個寫入命令跨階段重送exit2／0／2、報告及匯入目標／全部五ledger不變；容器已確認移除。
- Python27項沿用I19，清洗及逐格回放沿用I14，本批未重新清洗。正式庫未存取、沒有正式寫入。元培TVEDB:5009四列只略過公函補值；馬偕未核定跳過。第一次與第二次失敗容器也已清除，私人紀錄保留。
- B02／B03／B04／B08補足，64案例為62已證／1部分／1未證；剩B07／B09的實際PMingLiU與逐頁版面，整體目標仍active。新版商業授權問題已取消，字型問題已問未答、不重問。詳[I25證據](evidence/implementation-book-docx.json)。本批更新worklog／handoff並atomic commit，不push，其他工作檔及stash保留。

## I27／I28：外部資源阻塞確認與交接

I27、I28均無新增功能或驗收進展。兩次實際fc-list確認仍無PMingLiU，未收到新的字型位置或可存取渲染環境；tracked工作樹沒有其他變更。連同I26已連續三個goal turn確認同一外部缺口，符合blocked門檻，不能以狀態文件更新算成產品進展。

剩B07／B09必須使用實際字型進行舊／新版逐頁比較。現有348一般、77容器測試、149校15份DOCX及62已證案例保持；本輪不重跑、不存取資料庫、不改產品。目標未完成，依規則標記blocked，停止無意義的重複確認。字型問題已提出，不重問；GemBox授權不再需要。

恢復條件是取得先前詢問的可用字型位置或具備該字型的可存取渲染環境，再執行長姓名／簡史／多頁表格、缺字截字、聯絡欄及孤章檢查。不可改用其他字型或縮小完成定義。[阻塞稽核證據](evidence/completion-resource-blocked-i28.json)保留I27／I28觀察；無正式庫寫入、不push，其他工作檔與stash保留。

## I29：下載並確認 PMingLiU 字型

使用者指示「下載」後，已從原微軟 HKSCS2004 套件的 Internet Archive 封存取得檔案；原微軟下載連結目前回傳404。套件SHA-256與[Fontist公式](https://github.com/fontist/formulas/blob/v5/Formulas/mingliu.yml)一致，只解壓字型，未執行安裝程式。

- 私有資源目錄：`/home/cys/.local/share/udb/ulist/font-resources/hkscs2004-6.90`；`fonts/MINGLIU.TTC`的第1號face為PMingLiU（新細明體），內部版本6.90。另保留`MINGLIUB.TTC`的ExtB字型。
- 渲染程序需設定`FONTCONFIG_FILE=/home/cys/.local/share/udb/ulist/font-resources/hkscs2004-6.90/fonts.conf`。實際`fc-match PMingLiU`已命中上述TTC第1號face；沒有變更全域字型安裝，不能再以未帶此設定的`fc-list`判定資源不存在。
- 原程式只指定字型名稱，未鎖版本；本次取得6.90，不宣稱與舊操作主機的字型檔完全相同。下載來源、套件／字型hash及內部metadata見[下載證據](evidence/font-resource-download-i29.json)。EXE／TTC保留在repository外，不加入Git。
- I28的缺字型資源條件已解除；B07／B09仍待實際渲染與舊／新版逐頁檢查，本次沒有新增頁面驗收結論，也未更動產品的`FontRenderingVerified=false`。現有62已證／1部分／1未證不變。
- 本批僅下載、字型辨識與交接文件更新，未存取資料庫、未重跑功能測試、不push。下一步使用上述環境設定及既有私有DOCX，驗證長姓名／簡史／多頁表格、缺字截字、聯絡欄與孤章。

## I30：核定新增有效校本部檢查

- 使用者明示「新版的新增校本部有效檢查，驗證可用則移除舊流程使用的方式」。新增`MainCampusCanNotBeEmpty.Apply`（UL-R04），每校可匯入校區至少一筆分類0（本部／校本部）。空集合、僅分校、未知分類或校本部被拒時產生一筆校級「無校本部」品質問題；公函Y不等於校本部，校本部為N仍可通過，允許多筆校本部。
- Application按學校關聯分組呼叫，使用已預取的候選清單，不新增DB查詢；錯誤以學校來源定位，DATA_KEY空、SYS_B_UNIVERSITY_AREA／U_AREA／ERROR_ADDRESS，進入SBR_IMPORT_ERROR及結果Excel。沿用品質問題可匯入的既有處置，不改成整校拒絕。被拒的學校不產生孤兒錯誤。
- 新版已移除保留舊失效判斷的相容處理及「不應報無校本部」斷言。legacy原碼與生成的原迴圈保留歷史基準；oracle另從原Organization校區物件獨立判斷，列ApprovedMainCampusRequired，不呼叫新版規則計算期望。
- 驗收含有／無校本部、空集合、拒絕校區、跨校隔離、多筆校本部、分類與公函旗標獨立，以及容器中的錯誤表／Excel／重送。360項一般測試、79項全新容器測試及Release build／publish通過，零警告零錯誤，容器移除已確認。執行結果及失敗迭代見[I30證據](evidence/implementation-main-campus-i30.json)。原全量181個品質問題屬I25以前證據，本批未重跑13份原始資料或149校全量；不得沿用舊數字當成本版新結果。
- 正式DB未存取；全部DB驗收只在新建loopback容器。原始輸入、使用者開啟Excel的lock檔與其他工作檔不動；不push。既有收據／封存報告不回寫，舊批重送仍取原結果；要對既有來源套用新規則，使用validate或依既有修訂批流程重新匯入。
- 下一輪：本項核定修正與其他格式差異分開。QA-01完整來源選入資格的獨立證據、B07／B09逐頁版面仍待處理，不因本批完成宣稱整體完成。PMingLiU已於I29可用，不再列為缺資源。

## I31：全部網址欄位可達性檢查

- 使用者明確要求「網址可達性，所有的url都需要被檢驗」。完整import的validate與首次commit納入學校／行政單位／學系全部網址欄位，包括後續拒絕來源；純校區比較不當作完整匯入。每個欄位保留結果，相同正規URL僅共用網路觀察。
- 新增不可變HttpWebsiteAddress、純規則UrlMustBeReachable.Apply（UL-R23）、IUrlAccessibilityProbe與HTTP adapter。Prepare在寫入交易前完成，預設8併發、每網址連同redirect共10秒、最多5次redirect；不額外存取DB。僅HTTP／HTTPS，正常驗憑證、不送應用程式帳密、不存Cookie。空／無／-／NULL列NotProvided，不冒充成功。
- 結果Excel新增UrlChecks，JSON同步保存來源、HTTP碼、最終URL、錯誤分類與時間；失敗進Issues／ledger，有正常目標者另進SBR_IMPORT_ERROR。拒絕來源不製造孤兒鍵。既有7檔封存不增檔，同批重送與報告恢復不重查網路；舊收據不回寫。
- 一般382項、全新容器81項、獨立Python產物檢查6項全部通過；Release build／publish零警告零錯誤，容器移除已確認。HTTP驗收使用受控本機伺服器；真正CLI以不轉送的本機代理處理合成網址。新案例R20～R22使清單為67項（65已證／1部分／1未證）。[I31證據](evidence/implementation-url-accessibility-i31.json)及[規則](url-accessibility.md)保留細節。
- 完整驗收runner同步支援UrlChecks及來源覆蓋對帳，舊品質oracle另核對核定URL錯誤數量，其他原錯誤仍須逐值相等。本批未重跑13來源／149校四命令全量或實連所有真實網站；不能宣稱真實網站全部可達。表示錯誤而無法產生標準列的儲存格仍是前處理拒絕，不聲稱完成網路檢查。
- 正式DB未存取、不push；保留其他工作檔與Excel lock。下一輪可使用新validate取得真實輸入的當下網址清單，提交仍限獨立容器驗收；QA-01完整來源資格、B07／B09逐頁版面與其他未核定格式差異仍未結案。

## I32：院主管獨立依招生狀態檢查

- 使用者明確指定「學院內仍有一個學系且沒有停招、學院不是不分院、沒有主管時回報學院無任何學院主管」，並指示修正。UL-R06改用所屬可匯入學系中是否有STATUS=Y學制；不依賴系主管缺漏，也不套系主管的單位類別篩選。已有院主管、全停招、不分院或沒有可用學制時不產此錯誤；缺學制仍有原本的獨立問題。
- Application使用已建立的院→系→學制關聯，在記憶體彙整，不新增DB查詢；CollegeManagerCanNotBeEmpty.Apply保留純規則介面，參數改名hasRecruitingDepartment。系主管規則、主管角色分類及其他品質條件不改。
- 每院一筆Quality，來源與DATA_KEY指向學院，維持SYS_B_COL_TEA／C_MANAGER／ERROR_COL_M及「學院無任何學院主管」。容器驗證SBR_IMPORT_ERROR、ledger、Excel定位與同批重送不新增；舊收據不回寫，新validate或依修訂批流程才套用新規則。
- Legacy原始碼與自動擷取迴圈保持不變。測試adapter從舊College物件獨立判斷，將新增錯誤列ApprovedCollegeManagerRecruitingDepartment；不使用新版規則產expected，不宣稱與原缺系主管旗標完全相同。
- 有效RED重現系主管已齊仍漏院主管；初版跨院fixture外部ID超長造成測試資料被拒，改為短ID後再取得正確RED。修正後394一般測試、85全新容器測試與Release build／publish通過，零警告零錯誤，容器已移除。新增12個一般案例、4個容器案例；R08更新，67案例總數不變。詳[I32證據](evidence/implementation-college-manager-i32.json)。
- 本批未存取正式資料庫、未重跑13來源／149校四命令全量或真實網址連線；其他未核定規則不擴張。保留無關工作檔，不push。下一輪仍有QA-01完整來源資格、B07／B09逐頁版面與最新全量回放；不將本批測試當整體結案。若測例失敗先定位來源／關聯／規則，不修改舊原碼或預期來迎合新版；任何正式寫入需求不在本輪界線內。

## I33：重核業務規則與剩餘清單

以I32 commit `8c988e538`重新比對使用者列出的11組規則及網址要求。結論為6組已有實作、6組文字／程式落差；其中院主管已修正、系主管已有條件式實作，不能再列整組未做。先前漏列的「學校本身為學院時兩個學院欄位應填無」補入部分落差；現況能保留無，但沒有依校名強制檢查。行政12位不是上限，錯誤教師仍比較前期，不保證一律入QC。

[完整清單](business-rule-review-i33.md)保留每項程式依據，另列B07／B09、QA-01及最新全量回放4件驗收工作。67案例數與I32的394一般／85容器通過維持原證據，不將其換算為全部文字規則完成。本輪僅靜態比對及文件更新，未重跑產品測試、未存取資料庫或真實網站、未改業務規則；文件連結與輸入hash另驗。下一輪從清單選定具體差異後按核定範圍實作；正式DB禁止寫入，資料庫驗收限容器。無關工作檔保留，本批atomic commit、不push。

## I34：每校至少一名師資

- 使用者選定「每校至少一名師資」要求實作。新增純規則UniversityTeacherCanNotBeEmpty.Apply（UL-R24）；三種教師表成功保留的Teacher任一存在即通過，主管／校長角色、WRONG及拒絕列不計。已接受但有品質issue、尚未公開ACTIVE=N的教師仍計入；不新增專兼任、離職或停招篩選，不改教師來源獨立規則。
- Application從已通過父關聯閉合檢查的正常教師候選，依來源關聯解析後的SchoolSourceRowId建立集合，一次彙整三路；同外部校碼不同provider不混合，不新增任何DB查詢。被拒學校不製造孤兒校級問題。
- 無師資時每校一筆「學校無任何師資」，Quality／SYS_B_TEACHER／U_TEACHER／ERROR_TEACHER，DATA_KEY空、UNIVERSITY_KEY為該校，進入SBR_IMPORT_ERROR、ledger與Excel。保留正常學校寫入，沒有新增整校拒絕。同批重送沿用archive，不重複錯誤；舊收據不回寫。
- 原Form及生成原迴圈不改；獨立oracle從舊Organization的三路聘任物件檢查Teacher，新增ApprovedUniversityTeacherRequired。原空子集合的8筆錯誤保留，另計校本部與師資各1筆，共10筆，不修改舊答案。
- 新增9個一般及5個容器案例。有效RED為4失敗／5通過；實作後403一般、90全新容器、Release build／publish全部通過，零警告零錯誤且容器移除已確認。覆蓋三路任一、只有主管、WRONG／拒絕、品質問題仍計入、跨校／provider與拒絕學校，以及存庫／Excel／重送。詳[I34證據](evidence/implementation-university-teacher-i34.json)。
- 驗收新增R23，總68案例（66已證／1部分／1未證）；業務比對清單改為7組已有實作／5組落差，另4件驗收收尾。本輪未重跑13來源／149校四命令全量、真實網站或其他新增規則。正式DB未存取；無關工作檔保留，不push。
- 下一輪從剩餘5組具體規則逐項核定，或處理QA-01、B07／B09及最新全量回放。失敗須保留原輸入與分類原因，不能修改舊碼預期迎合新版；所有資料庫功能驗收仍限容器，正式寫入不在授權範圍。

## I35：學校本身為學院的欄位檢查

- 使用者指定「做學校本身為學院時」。新增純規則CollegeSchoolFieldsMustBeNone.Apply（UL-R25），沿用舊AddUniversityRow產生的UNIVERSITY_SORT；含學院為Col，含專科則覆蓋為Tra，不新增另一套校名分類。
- 每個正常衍生學院的「校庫學院唯一識別碼」及「學院名稱」皆須為「無」；單欄或雙欄不符、空值或-都產一筆品質問題。原值、學院由學系首筆衍生的既有代表規則及關聯保留；不自動改名、合併或把教師移到其他學院。
- 錯誤為Quality／SYS_B_COLLEGE／U_COLLEGE／ERROR_COL，DATA_KEY指向該學院、UNIVERSITY_KEY指向所屬學校，來源定位代表學系列。同步寫入SBR_IMPORT_ERROR、ledger及Excel；重送沿用封存結果，不回寫舊收據。不新增DB查詢，缺學院仍由原校級規則處理。
- 原Form及生成原迴圈不改；oracle讀原AddUniversityRow的分類及舊College物件，另列ApprovedCollegeSchoolFields核定差異。正常集合來源仍由候選提供，不宣稱解除QA-01。
- 新增12個一般與5個容器案例。最初10個情境有效RED為6失敗／4通過，實作後通過，另補-與多學院／跨校案例。完整415一般、95新容器測試通過；Release build／publish零警告零錯誤。首次容器測試有新增測試區域變數同名的CS0136編譯錯誤，修正後完整重跑通過；失敗log保留。成功容器清除已確認，詳[I35證據](evidence/implementation-college-school-i35.json)。
- 驗收新增R24，總69案例（67已證／1部分／1未證）；業務清單為8組已有實作／4組落差。未重跑13來源／149校四命令全量或全部真實網址，正式資料庫未存取。未使用plan skill、未修改無關工作檔、不push。
- 下一輪剩全校不可皆停招、12位主管與去年人數、全欄HTML檢查、失敗教師全部送檢；另有QA-01、B07／B09及最新全量回放。失敗保留輸入、產物與分類原因；缺少必要來源證據或容器目標無法確認時停止相依階段，所有DB驗收僅限容器。

## I36：全欄位HTML編碼拒絕

- 使用者選擇剩餘第3項，並明確核定補齊完整編碼：&amp;、&nbsp;、&#123;、&#x4E00;。原式前綴排除導致的漏檢已另加完整形式，保留原片段判斷；詳[規則契約](html-encoding.md)。新增HtmlEncodingMustBeAbsent.Apply（UL-R26），不解碼／改寫原文。
- CLI在轉型、關聯選取及重用父列前掃描所有標準欄位；逐欄列錯，命中來源直接Rejected，不產該列正常或WRONG業務候選。子列沿用既有父關聯拒絕路徑。錯誤進入ledger與Excel，不虛造無業務鍵拒絕列的SBR_IMPORT_ERROR；一般&及標籤本身不受本編碼規則拒絕，其他規則仍適用。
- 新增20個一般情境（其中一個逐一驗12表255欄）及1個真正CLI容器案例。有效RED為13失敗／6通過。首次實作後有1個測試fixture錯誤：沿革表為空；補合成沿革列後255欄全部驗過，另補重用來源不能略過。完整435一般、96容器測試通過，Release build／publish零警告零錯誤，成功容器移除已確認。
- 合成來源產生器新增HTML模式，真正normalizer輸出標準Excel保留編碼；原模式semantic hash核對不變。CLI validate全庫不變，commit驗4個拒絕教師來源、5欄錯誤與1名合法教師，來源座標及Excel正確；重送全庫／報告hash與網路請求次數不變。所有網路測試限定本機端點。Python產品清洗邏輯未改，不把HTML業務規則搬入Python。
- 原legacy與正常候選品質oracle未改；新來源拒絕規則另以明示輸入／預期及CLI實測證明，不宣稱QA-01全量來源資格已解除。驗收新增R25，總70案例（68已證／1部分／1未證），業務清單9組已有實作／3組落差。詳[I36證據](evidence/implementation-html-encoding-i36.json)。
- 正式DB未存取；未重跑13份／149校四命令、全部真實網址或書冊渲染。原已提交receipt不回寫，無關工作檔不動，不push。維持每批atomic commit及交接。
- 下一輪剩不可全校學系皆停招、12位主管及去年人數比較、失敗教師一律送檢；另有QA-01、B07／B09與最新全量回放。測試失敗保留輸入及證據後分類修正；必要來源證據不足或無法確認容器目標時停止相依階段，正式寫入仍禁止。

## I37：三組剩餘規則暫時擱置

I37（2026-11-03）：使用者指定將剩餘三組規則暫時擱置，已記錄於[ULIST-DEFERRED-01](../../../external/issues/ulist-all-departments-not-recruiting-issue.md)、[ULIST-DEFERRED-02](../../../external/issues/ulist-administrative-manager-count-issue.md)、[ULIST-DEFERRED-03](../../../external/issues/ulist-failed-teachers-mandatory-review-issue.md)。保留未完成狀態，待使用者明確指示才恢復；QA-01、B07／B09與最新全量回放不在本次擱置範圍。

本輪只新增issue及更新索引、規則清單與交接，不修改產品行為或既有驗收證據。最新產品測試仍為I36的435一般／96容器通過，未在本輪重跑；本輪核對文件連結、狀態與git diff。未存取資料庫，不push，無關工作檔保留。

## I38：記錄獨立錯誤報表命令與先行盤點

I38（2026-11-03）：獨立行政檢核Excel命令已記錄為[ULIST-REPORT-01](../../../external/issues/ulist-error-report-command-inventory-issue.md)，狀態needs_inventory。先完整盤點舊查詢、工作表／欄位、分檔及新版拒絕來源，再設計與實作；export-errors僅為暫定名稱，目前匯入結果Excel尚未等同舊行政報表。

本批只完成紀錄，未實作命令或完成全部盤點。issue列出舊輸出入口、SQL／模型、檔案組織、scope與批次、新版拒絕來源的原值取得及驗收基準；須區分舊宣告類別與實際輸出分支。既有三組規則仍擱置，報表追溯不等於恢復全部失敗教師入QC，寄信亦不納入。

已同步external/issues索引、遷移大綱與交接；本輪驗證文件連結及git diff，不修改產品或資料庫、不重跑產品測試，不push。最新產品證據維持I36的435一般／96容器通過；後續盤點與實作各自更新worklog、handoff及原子提交。


## I39：行政錯誤輸出盤點

I39（2026-11-03）：已完成[行政錯誤輸出盤點與設計](error-export.md)，追到16種報表、214個欄位位置及原SQL；正式庫僅唯讀取得缺少5表共64欄metadata。舊版分校／彙總只處理高教，技專範圍已詢問；新版query、拒絕來源補充與真正CLI驗收仍待完成。

可重現擷取器保留欄名／屬性賦值／來源標籤／SQL與hash；未接線的CanNotImportDepartment欄位錯位另列，不算既有功能。已區分SQL DISTINCT含未輸出日期、來源表NULL與model null、空表省略、人工QC與差異候選。HTML拒絕完整原值須由同批標準套件取回，不能用不同教師來源列補值。

本批以擷取器--check、JSON解析、文件連結及git diff檢查驗證；未執行正式庫業務查詢／寫入，未跑產品或容器測試，I36的435／96仍是歷史產品證據。使用coding提交鏈建立原子提交，不push。下一邊界先實作可獨立驗證的Excel欄位契約與writer，再接query與CLI。


## I40：行政報表欄位契約與Excel輸出器

I40（2026-11-03）：[報表欄位契約與Excel輸出器](error-export.md)完成；16種／214欄由test-only原模型逐欄比對，459一般測試（新增24項）、Release build／publish通過。query、批次隔離、補充拒絕報表、分檔與export-errors入口尚未實作；本批未跑DB／容器驗收，技專分校範圍仍待使用者答覆。見[I40證據](evidence/implementation-error-workbook-i40.json)。

ErrorReportCatalog保留舊版16種名稱與欄序；ErrorReportSheet複製來源列，避免寫檔前被外部修改。ErrorReportWorkbookWriter只寫文字、model null→單一空白、不再去重，零列不產表、全空不產檔；檢查欄數、重複表、字數、XML字元，暫存後發布且拒絕覆蓋。Unix暫存檔權限600。

測試直接編譯既有16種model與GetAtomicValues，再逐格讀回OpenXML；不宣稱已測SQL條件或分檔。本輪先修正跨平台UnixCreateMode靜態檢查及測試nullability編譯錯誤，再完成459測試零失敗／零跳過與零警告建置。沒有變更既有四命令入口、SQL或容器初始化。

下一輪：先取得技專分校／彙總範圍決定，擴充兩張人工檢核表的容器DDL與schema回讀，實作一次批次唯讀QueryService與同批來源套件核對，再接補充報表、分檔與真正CLI。需新增ER02–ER09容器／命令驗收，不能以本批writer測試宣稱命令完成。


## I41：獨立export-errors命令與容器驗收

I41（2026-11-03）：使用者核定兩來源都輸出分校／彙總／內部報表；獨立`export-errors`已接通一次唯讀批次查詢、16種舊欄位報表及補充來源／拒絕原值／封存網址報表。463一般／100新容器測試通過，真正CLI以唯讀帳號匯出，資料庫hash及HTTP請求數不變。詳[命令與驗收](error-export.md)、[證據](evidence/implementation-error-export-i41.json)。最新13檔149校全量回放尚未重跑。

SqlErrorReportQueryService以同一唯讀交易／一次參數化SELECT批次取得13類舊查詢投影、ledger與封存。正常、WRONG、SBR及內層原因串接均限row map批次；取消舊日期截點，保留個別字典join、NULL語意、額外排除及SQL多重列。人工專長結果讀QCT/USER且不修改QC，既有WRONG教師QC仍可納入，不恢復deferred全WRONG送檢規則。

ErrorReportPlanner讀同批標準套件還原拒絕列，source座標逐項比對；原值意指清洗後標準格文字，不聲稱還原清洗前整張原Excel。來源未產標準列明示Unavailable，沒有猜值。網址驗證archive hash及完整欄位集合，沿用原始檢查結果，缺快照明確拒絕。補充檔獨立於舊16表，保留全部issue／URL，原始來源仍以provenance追溯。

所有來源各有分校、彙總、內部及補充檔；同名／同外部ID跨來源不混用。空表省略，整批暫存後才發布；既有目錄拒絕覆蓋。export成功回exit0／Committed=false，不因報表包含錯誤而回匯入的exit2。

容器新增QCT_EXPERTISE_ERROR與SYS_B_USER兩表33欄，DDL依I39正式庫唯讀metadata產生並回讀相等。首次runner因worktree缺integration assets停止並清除容器；locked restore後以全新容器重跑100測試零失敗／零跳過並確認移除。一般463測試及Release build／publish通過；本批未再存取正式庫。

剩餘完整驗收：ER03全部特殊條件正反例、ER04完整跨期多批矩陣、最新13來源149校全量輸出及歷史行政Excel逐格基準尚未完成；不可將本批合成驗收擴張為完整歷史格式等價。本批功能與合成驗收可交接使用，三組擱置規則維持原狀。


## I42：三張批次管理核心表與持久化SOP

I42（2026-11-03）：使用者確認維持SELECTION的年度／學期／section／來源欄位後，已建立[三張批次核心表建表SQL與SOP](../../operations/database/ulist/README.md)。不修改業務表、不整併錯誤表；核心DDL與既有schema一致，正式資料庫未建表或變更。

三表22欄：BATCH保存收據與報告；SELECTION依YEAR／SEMESTER／SECTION／PROVIDER複合PK選批次；ROW_MAP依BATCH_ID／TARGET_TABLE／TARGET_KEY複合PK追蹤實寫資料。兩個FK僅參照BATCH_ID，NO_ACTION且啟用可信任；範圍一致性沿用CLI交易檢查，不新增複合FK。選定批次不代表公開，不新增整批公開／刪除命令。

建表腳本使用獨立連線與同一交易，任何同名物件已存在就拒絕；不DROP、不ALTER、不自動修復部分schema。容器先注入建立首表後故障，確認完全回滾，再確認衝突view保留，最後用同一份正式DDL初始化。full-schema及全量commit runner共用loader並與原02前三表逐字核對。原SOURCE_RESULT／ISSUE只沿用既有容器定義，不擴張本次核定三表或決定錯誤表整併。

新增核心整合測試：既有已提交資料跨連線保留、重跑建表51041且全DB內容不變、PK/FK結構、孤兒FK547與重複selection2627。本批產品執行碼未變動，仍無DDL自動安裝；正式庫未存取。驗收結果以[I42證據](evidence/implementation-batch-core-i42.json)為準。

I42驗收完成：463一般／103新容器測試通過，Release build／publish零警告錯誤。交付的唯讀檢視SQL實跑確認22欄、8個主鍵欄位、2個FK；建表中途失敗及衝突物件保護通過，容器移除已驗證。詳[I42證據](evidence/implementation-batch-core-i42.json)。

唯讀檢視新增實測時抓出欄位總數誤列23，已修正為22（10＋5＋7）；DDL欄位完全未變。最終證據使用container-verified版本，早期container及container-final僅為過程紀錄。已完成Python語法、DDL相容性及文件連結檢查；本批不push，不執行正式庫DDL。


## I43：指定批次移除與公開

I43（2026-11-03）：完成指定批次`remove`／`approve`，只需batch、mode及connection-env；年度／學期／section讀取批次主檔。使用者核定approve正常業務與目前選定教師整理資料，WRONG／錯誤／QC／CHECK_STATUS不變。新增操作收據表，原三張核心表不變；詳[批次命令與DDL](batch-lifecycle.md)。472一般／119新容器測試通過，Release build／publish零警告錯誤，容器移除已驗證，正式DB未存取。見[I43證據](evidence/implementation-batch-lifecycle-i43.json)。

remove刪除17張匯入表所屬列與本批全部material／expertise衍生列，僅解除匹配selection；保留原收據、來源、對照及archive作歷史證據。ULIST_BATCH_OPERATION保存remove標記、各表計數、UTC及登入身分；已移除BatchId不可重新import／approve／恢復下游收據，重新匯入必須新BatchId。

兩命令共用既有匯入交易鎖及Serializable交易，preview全庫hash不變，commit資料與稽核同交易。固定目標白名單，無效表名／鍵欄、目標缺失／歧義、跨批共用鍵及已知批次外引用拒絕；不刪人工相依資料。approve只處理N→Y，既有Y不改，日後新產製資料仍為N，需再次明確公開。

新增9項一般及16項容器案例，涵蓋真正CLI、未知／大小寫批次、其他批次與歷史投影隔離、人工QCT引用阻擋、錯誤映射、全交易回滾、並行移除／公開、兩命令各三種提交網路故障與GUID重試。首輪抓出SQL參數化暫存表作用域、第二輪抓出collation衝突，修正後v3全119通過；不把失敗過程當驗收。

下一輪部署新版前必須安裝002操作紀錄DDL及既有必要ledger；本輪未執行正式DDL／寫入、不push。此為新功能合成驗收，未重跑13來源149校最新全量、歷史行政Excel及DOCX逐頁驗收；三組擱置規則維持原狀。必要schema、所有權或容器身份不明時停止相依寫入，保留失敗證據後修正；不得擅自擴大到批次外資料。


## I44：本機CLI部署

I44（2026-11-03）：使用者指定本機部署，已安裝`/home/cys/.local/bin/ulist`，PATH可直接呼叫。`/home/cys/.local/share/udb/ulist/current`指向`releases/c5339927c95ca787f07aff1e42d11fe811c73861`；版本化目錄保留deployment.json及全部檔案hash。主程式與I43容器驗收hash相同；62個產物hash、七命令help及七項缺參數拒絕皆由工作樹外驗證。產品程式未改，未重跑一般／容器全套測試，沿用I43證據；正式DB未存取、未建表，未設定連線。詳[本機部署證據](evidence/deployment-local-i44.json)。

這是首次本機安裝，沒有前一release可切回。日後升級採新release並切換current；不可刪除既有font-resources。CLI入口保留呼叫者工作目錄與參數，沒有自動連線或建表。資料庫命令仍需明確connection-env及已初始化相依schema；正式庫寫入限制不因安裝解除。
