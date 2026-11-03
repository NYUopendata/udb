# 驗收案例與實際證據對照

受審基準為 `52496412d` 加 I25 OpenXML產檔與快照跨校分組修正。本頁保留[驗收計畫](acceptance-plan.md)原64個CaseId、I31新增3項、I34～I36各新增1項，沒有將情境綱要或測試總數當成全部通過。原[準備度審查](qa-readiness-review.md)是規劃階段紀錄，不回寫為當時已有產品證據。

「已證」表示本列所列情境已有斷言與執行證據；「部分」表示有證據，但原案例仍有明列的變體或邊界未證；「未證」表示核心驗收尚未執行。已證不延伸為所有可能輸入均正確。涉及正式庫的證據只有先前唯讀擷取；I25沒有正式庫存取，所有資料庫測試均在全新loopback容器。

I30核定校本部修正後重新通過360項一般／79項容器測試，詳[I30證據](evidence/implementation-main-campus-i30.json)。R04已更新；以下I25全量數字保留為歷史結果，不宣稱已重跑全量。

I31核定全部網址檢查，382項一般／81項容器測試通過；新增R20～R22。I32核定院主管獨立招生檢查，最新394項一般／85項容器測試通過，更新R08。I34新增R23校級師資規則，最新403一般／90容器測試通過；I35新增R24學院欄位規則，最新415一般／95容器測試通過；I36新增R25全欄HTML規則，最新435一般／96容器測試通過；合計70項案例（68已證／1部分／1未證）。

## 執行與證據邊界

- T0：Python最新一般測試為I19的27項；I25未修改或重跑轉換器，重用I14由13份原始檔重新清洗並獨立逐格核對的完整標準套件，驗證輸入hash未變。
- T1／T2：.NET10、xUnit＋NSubstitute；I25最新348項通過，Release build／publish零警告零錯誤。包含11校／2檔舊元件合成XML基準、長名稱／同名學院／十一標號與跨校交錯快照回歸。一般協調測試才替換ports。
- T3：I25最新全新SQL Server容器77項通過，26表415欄metadata與DDL回讀一致，容器移除已確認。六項書冊拒絕案例改為目前實際契約，不再需要測試字型或免費key；真實交易、TCP故障及範圍保留案例皆重跑。
- T4：I25重用I14標準套件，在同一新容器真正執行四個CLI命令。200,782正常／WRONG記錄、3,271,139存庫值與原碼期望一致；181品質錯誤對原Form及核定差異，正常輸入集合仍由候選提供。三個寫入命令跨階段重送及全部匯入目標／五ledger保持。不是本輪重新執行Python清洗。
- T5：I25真正creat-book產15份／149校DOCX，714表／48,076格／466,300個非CR／LF／TAB文字字元、欄序、對齊及分節設定核對。第2檔真實EIO後清理、相同命令重試、既有結果拒絕不變皆通過。實際PMingLiU與逐頁視覺驗收仍未完成。
- T6：I25新CLI獨立建置／publish及容器runner fresh publish通過；舊資訊公開CLI未改且未重跑，I12的隔離建置證據保留。

重現命令：`src/ulist-cli/scripts/verify.sh`；在安裝[固定Python依賴](../../../tools/ulist-normalize/requirements.txt)的環境執行 `python -m unittest discover -s tools/ulist-normalize/tests -v`；`python3 docker/ulist-import-mssql/test-full-schema.py --output <新私人路徑>`。完整資料與字典重播見[連續驗收](command-sequence-acceptance.md)。I16執行產物見[歷史摘要](evidence/implementation-qa-cases.json)，I17執行與更正見[前批摘要](evidence/implementation-qa-boundaries.json)，I18執行見[排除差異摘要](evidence/implementation-qa-exclusions.json)，I19執行見[欄位與scope摘要](evidence/implementation-qa-fields-scope.json)，I20執行見[進程摘要](evidence/implementation-qa-cli-process.json)，I21執行見[目標與排序摘要](evidence/implementation-qa-target-order.json)，I22執行見[跨範圍保留摘要](evidence/implementation-qa-scope-preservation.json)，I23執行見[書冊依賴摘要](evidence/implementation-qa-book-dependencies.json)。

I24[舊元件私人探測](book-renderer-compatibility.md)保留研究邊界；I25已改用產品OpenXML adapter並執行實際CLI。[I25最新證據](evidence/implementation-book-docx.json)包含兩次失敗、快照根因、有效RED→GREEN與最終全量通過。I25當時64案例為62已證／1部分／1未證；I31現況見上方新增案例說明。

## 70個案例（含I31新增3項、I34～I36各新增1項）

### 標準化與讀取

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| N01 | 已證 | [I14](command-sequence-acceptance.md)原始高教BIFF及12表逐格、原始座標、單列表頭核對；13來源hash未改。 |
| N02 | 已證 | [Python測試][py]反轉12檔manifest順序後semantic SHA相同；[I14](command-sequence-acceptance.md)重新封裝後semantic與fingerprint不變。沒有依輸入檔順序接關聯。 |
| N03 | 已證 | I14兩profile逐格核對涵蓋原始換行表頭；[Python測試][py]以姓名／公務電話與固定標準名稱對應，標準表全部表頭逐一相等。 |
| N04 | 已證 | [Python測試][py]未知／缺標題、重複姓名alias替換性別欄、未知非空資料欄皆結構拒絕；I16重複alias案另檢查診斷目錄沒有standard.xlsx與manifest。固定profile不做模糊alias猜測。 |
| N05 | 已證 | [Python測試][py]中段空列後仍讀第4列；稀疏第2欄不使第3欄錯位；第8列只有格式時第3～8列記blank；文字0與0001均保留。 |
| N06 | 已證 | [Python測試][py]未知「小計」保留輸出與來源，交CLI判定；合併資料／公式拒絕且不發布套件。I14的39列說明／標題依profile保留disposition；未新增小計刪除規則。 |
| N07 | 已證 | [來源關聯][relations]以相同校／院／系ID的HEDB、TVEDB資料直接斷言分別接hd、td；缺TVEDB學校不可借HEDB學校。I14完整兩來源合併回放。 |
| N08 | 已證 | I16[Python測試][py]只有標題的沿革→宣告空表及1筆標題provenance；manifest仍列來源但實體檔刪除→SourceHashMismatch且無輸出目錄。缺整張來源表另拒絕。 |
| N09 | 已證 | I16[Python測試][py]五種字串原文及Excel文字型別；I17[完整文字往返][text-db]消費真正Python套件，逐字核對reader、候選與容器姓名，結果Excel依五個獨立SourceRowId對帳且無公式。結果表不複製姓名，原文仍由provenance回復；合成套件重建semantic／fingerprint／provenance均相同。 |
| N10 | 已證 | [套件讀取][package]改XLSX但不改manifest時ArtifactHash拒絕；reader沒有DB依賴，錯scope的CLI亦在查詢前拒絕。 |
| N11 | 已證 | I16[Python測試][py]學院主管「單位名稱／姓名」→「學院名稱／教師姓名」；系聘「單位名稱」→學系名稱且工程學院不被覆蓋；原碼欄位對照另見I13。 |
| N12 | 已證 | I16[Python測試][py]從manifest補114／1／third，主管外部人員ID及系所單位類別維持空值與not_supplied；[候選測試][candidate]不同教師來源保留獨立鍵；I13驗證211筆空外部ID沒有虛造GUID。 |

### 領域規則及來源關聯

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| R01 | 已證 | [BusinessRuleTests][business]主管存在／缺失、Y／N、一般／院設班別／空類別／NULL明列四種結果；違反只對應ERROR_DEP_M。[邊界測試][rule-boundary]另保留Any遇NULL的順序。 |
| R02 | 已證 | [來源關聯][relations]三路教師／主管重複來源均保留；[候選][candidate]相同人員ID兩筆不同鍵；I16[13主管案例][managers]三路各13筆同名同ID仍有13教師及13關係。不主張人員主檔去重。 |
| R03 | 已證 | [來源關聯][relations]母資料缺失／被拒、跨校跨院不誤接及[投影][projection]無孤兒；I17[順序案例][boundaries]反轉母子表及列，逐欄業務值／來源處置／問題重複基數不變，兩筆教師均接指定系鍵。前提為父ID唯一；重複父ID仍依原碼取首筆，不擴張為任意重排不變。 |
| R04 | 已證 | I30依使用者核定新增UL-R04：[校本部測試](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/MainCampusQualityTests.cs)覆蓋分類、空集合、被拒與跨校隔離；[原碼品質測試][quality]保留8筆舊問題，另計1筆核定「無校本部」；I34再加1筆「學校無任何師資」，舊問題數不改。容器比對品質錯誤、Excel及重送見[I30證據](evidence/implementation-main-campus-i30.json)。I15的181筆為修正前歷史證據，本輪未重跑全量來源。 |
| R05 | 已證 | [聯絡primitive][contacts]空／無／合法／非法；[代理規則][business]本列姓名與另一姓名空／不同值；[候選][candidate]IS_AGENT=Y且AGENT_NAME取TEACHER_NAME。 |
| R06 | 已證 | [專長primitive][contacts]空／問號與當量分開，251及emoji的UTF-16容量；[教師產製][material-plan]250／251；[真實SQL容量][storage]450／451及250／251，不截斷。 |
| R07 | 已證 | [原年限測試][business]Y／N、零值、不分及NULL區分；I17[候選案例][boundaries]Y／N／未知問號、3.5年及0學分，保留小數與精度調整診斷，Y有2筆issue、N／未知無issue；Additional含不分系只影響輸出資格。原Form品質oracle逐項一致。 |
| R08 | 已證 | [投影][projection]缺字典、重複字典首筆與診斷；I32依使用者核定修正院主管獨立招生條件。[院主管案例](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/CollegeManagerQualityTests.cs)驗有／無院系主管、Y／N、不分院、單位類別、多學制、缺／拒絕學制與跨院隔離；原迴圈保留，核定差異另計。[容器案例](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/CollegeManagerDatabaseTests.cs)驗資料鍵、錯誤表、ledger、Excel及重送。 |
| R09 | 已證 | I17[角色案例][boundaries]校長President、副校長V_President、兩詞並存仍先副校長、主任Manager、三路教師Teacher；每來源只有一筆正常教師候選，原Form品質結果一致。[WRONG投影][projection]仍保留原始角色。 |
| R10 | 已證 | I18[文件差異案例][document-rules]三路離職教師仍Accepted且EMPLOYED_STATE原文保留；校外教學仍Accepted且UNIVERSITY_TYPE=2。每案業務欄位與實際原Reader／AppService／DataTable投影相等。對照[格式儲存格](evidence/format-cells.json)表9／10／11第5列及表3第5列；沒有依文件額外刪列。 |
| R11 | 已證 | I18[匯入案例][document-rules]對內招生／特殊專班及Y／N均保留學制候選與兩分類欄，逐欄對原碼；[書冊SQL][book-db]同時有兩種標籤但STATUS=Y仍列學系及學士，改N才移除學院而保留學校。格式目錄第4列、表4第7列的文件排除不覆蓋原ExportDoc以STATUS篩選的條件；不延伸成完整DOCX驗收。 |
| R12 | 已證 | I16[ManagerMultiplicityTests][managers]行政／學院／系所主管各13筆；每筆Accepted、獨立TeacherKey、對應關係及來源守恆。未加文件12位上限。 |
| R13 | 已證 | [加權專長][contacts]35中、70英、69英＋標點、34中＋2英分別35／35／35.5／35，只有35.5超限，raw不截斷。 |
| R14 | 已證 | I19[合成高教BIFF][fields-generator]實際清洗4來源，6個非空欄位前後空白移除且raw保留；[原碼案例][document-rules]行政、學系、學制逐欄對原Reader／AppService／DataTable。[容器鏈路][fields-db]兩種傳真分機及學系分類保留於標準／provenance，依原碼不投影到DB；電話分機011／012仍正確，學制的不分系／院設班別實寫，4來源可由結果Excel追溯。180欄對照及外部ID缺值另見N12／I13，不虛造外部ID。 |
| R15 | 已證 | [PostalCode測試][primitive]012345通過；5／7碼、全形、字母及尾換行不通過，raw保留。 |
| R16 | 已證 | [代理規則][business]另一姓名空與不同值均取本列；[候選][candidate]AGENT_NAME與TEACHER_NAME相等。I13原碼輸入明示使用已核定代理例外。 |
| R17 | 已證 | [PrimitiveTests][primitive]連結原Shared類別對照，系碼6～8、講師Instructor、YesOrNo、學年／學期各有literal expected；不照矛盾Spec改寫。 |
| R18 | 已證 | [聯絡／專長][contacts]同值格式一致且反覆讀取不變；[投影][projection]院教師與系教師相同值仍依各路必填分支給不同issue；無法解析保留raw。 |
| R19 | 已證 | [PrimitiveTests][primitive]兩個class實例相等、hash一致、型別敏感；[架構][architecture-test]所有具體primitive sealed且無setter；R02／R12證明值相同不合併教師來源。 |

### I31全部網址可達性

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| R20 | 已證 | UrlInspectionTests逐欄核對標準契約、共用觀察、拒絕來源與完整覆蓋；包含非HTTP與未提供。 |
| R21 | 已證 | HttpUrlAccessibilityTests使用真正本機HTTP驗證狀態、重新導向、逾時與不讀body；取消／併發另有測試。沒有全量真實網站連線結論。 |
| R22 | 已證 | UrlInspectionDatabaseTests核對存庫、Excel／JSON與共用觀察；ImportCliProcessDatabaseTests真正CLI封存及重送不重查網路。詳[I31證據](evidence/implementation-url-accessibility-i31.json)。 |

### I34每校至少一名師資

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| R23 | 已證 | [一般案例](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/UniversityTeacherQualityTests.cs)驗三路任一教師、僅主管、WRONG／拒絕列、品質問題仍計入、跨校／來源隔離及拒絕學校；舊物件獨立計算核定差異。[容器案例](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/UniversityTeacherDatabaseTests.cs)驗校級錯誤鍵、ledger、Excel、資料仍匯入及重送不增錯。詳[I34證據](evidence/implementation-university-teacher-i34.json)。 |

### I35學校本身為學院

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| R24 | 已證 | [一般案例](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/CollegeSchoolQualityTests.cs)驗兩欄皆無、單／雙欄不符、空值、-、原校名分類優先序、多學院及跨校、拒絕學校；舊分類產物及College物件獨立核對核定差異。[容器案例](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/CollegeSchoolDatabaseTests.cs)驗學院鍵／學校鍵、原值保留、ledger、Excel及重送。範圍是沿用既有來源關聯選出的正常衍生學院，未改首筆代表規則。詳[I35證據](evidence/implementation-college-school-i35.json)。 |

### I36全欄位HTML編碼

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| R25 | 已證 | [一般案例](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/HtmlEncodingImportTests.cs)逐一注入12表255欄，核對轉型／關聯前拒絕、多欄完整報錯、完整／片段編碼、合法&、父列與重用來源。[真正CLI案例][cli-process]讀Python合成Excel，validate全庫不變、commit保存1位合法教師並拒絕4列／列出5欄、Excel與ledger一致、重送全庫與報告hash不變。資料是合成來源，不宣稱13來源全量已重跑；詳[I36證據](evidence/implementation-html-encoding-i36.json)。 |

### 資料庫與結果產物

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| D01 | 已證 | I16[test-full-schema.py][schema-runner]全新容器、26表415欄、identity／PK／unique等metadata對照；只排除歷史column_id缺號，DDL由固定metadata再生一致。 |
| D02 | 已證 | [ImportCommitDatabaseTests][import-db]合成完整12表逐欄／關係／ledger、新連線可見；I14／I15完整兩來源補足HEDB範圍，原碼欄位期望與存庫核對。 |
| D03 | 已證 | [候選][projection]品質錯誤、缺父及WRONG；[匯入容器][import-db]正常不留孤兒、四WRONG；I15錯誤內容與重複基數。品質oracle輸入正常集合來自候選，不能單靠它證明所有來源選入資格。 |
| D04 | 已證 | I16明確化[交易故障斷言][import-db]及全表／五ledger回滾；I17同檔加入實際UK校區鍵碰撞（2601／2627），先確認學校bulk已完成，再核對本批目標及ledger零殘留、SYS_SEQ回1000、原校區逐值保留。[SQL容量][storage]超長拒絕。沒有宣稱IDENTITY消耗值回復。 |
| D05 | 已證 | [匯入容器][import-db]三個並行同批操作僅一個新增、配號一次；I14同命令重送資料與報告hash不變，帶issue仍exit2。 |
| D06 | 已證 | [匯入容器][import-db]修訂明示replace、保留舊批及first／second／third獨立selection。I21[工具邊界][target-boundary]三種錯server／catalog於連線前拒絕，允許目標但缺marker亦拒絕並恢復；[真正CLI][cli-process]必要教師表缺失回exit3／ImportRejected，還原表後全部dbo資料列／ledger／配號不變，重送正常。非測試目標限制屬驗收工具；不宣稱產品只能連容器或已預檢所有schema差異。 |
| D07 | 已證 | I22[實際CLI][cli-process]先放入不同年度／provider／學期／section及同範圍舊批，共6批，包含正常、四種WRONG、品質與來源ledger。未明示替換回exit6且全表不變；明示替換成功後所有既有dbo列逐欄多重集合保留，新增數符合收據，原6份archive不改。只切換指定selection及增加SEQ_RPT；其他5個selection、另一配號與全部配號設定不變。七檔報告與全部表在重送後完全相同。歷史由合成fixture在記憶體改scope後重建候選，不宣稱六批都經Excel reader驗證；新批由真正CLI讀標準套件。 |
| D08 | 已證 | I6[validate runner][validate-runner]全量CLI使用SELECT-only帳號、明確拒DML、26表及配號不變；[協調測試][validation-test]兩QueryService各一次且報告來源守恆。 |
| D09 | 已證 | I20[真正CLI進程][cli-process]目的地被檔案占用→exit5／CommittedReportPending／Committed=true；唯一receipt與archive存在。刪期間基準使prepare不可用後原命令仍恢復七報告檔、exit2／AlreadyImported；再重送全部dbo表逐列hash（含五ledger與SYS_SEQ）、archive及報告位元hash不變。未用service回傳代替進程退出碼。 |
| D10 | 已證 | I20[進程案例][cli-process]報告TMPDIR為檔案→exit4／ImportFailed／false、所有dbo資料列及配號不變。三種真實TCP故障：COMMIT前中斷→exit4／false且回滾；回應遺失但可查證→exit2／AlreadyImported／true；查證也斷→exit4／CommitOutcomeUnknown／null，直連新連線證實已提交。各案恢復／再重送不重寫，逐表與報告hash不變。此新增證據限import進程；另兩命令維持三store×三故障原證據，不擴張成全量命令故障驗收。 |
| D11 | 已證 | [報告][committed-report]OpenXML驗證、實際鍵row-map、重送archive位元組相同；I14／I15新連線核對來源處置、問題與資料庫／ledger、原碼品質七欄及重複基數。 |

### 專長差異

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| X01 | 已證 | [ExpertiseDatabaseTests][expertise-db]本期third／歷史second三路，未建立TeacherQuery亦可比較；I14全量原SQL選入與排除一致。 |
| X02 | 已證 | [真值表][expertise-truth]七組literal expected涵蓋無歷史／兩側NULL／單側NULL；[SQL][expertise-db]實際collation及NULL比較。 |
| X03 | 已證 | [差異候選][expertise-plan]兩來源×兩歷史=4筆；[SQL][expertise-db]相同TeacherKey的不同serial歷史仍產8組候選，不取第一筆。 |
| X04 | 已證 | [SQL][expertise-db]三路與WRONG按row-map批次、部門歷史接線；I14獨立SQL全量比較組合及選入值，無TRX_DATE推估。 |
| X05 | 已證 | [SQL][expertise-db]並行只寫6筆、自訂人工QC的狀態及文字不變；I14重送報告與配號不變。 |
| X06 | 已證 | [候選][expertise-plan]歷史251字無候選且明示HIS_EXPERTISE拒絕；[SQL][expertise-db]無對照年度／section及未選定revision拒絕。 |
| X07 | 已證 | [SQL][expertise-db]基準更改衝突、QC中途故障無QC／ledger／配號殘留；I16亦重跑真實TCP故障。 |

### 教師產製

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| M01 | 已證 | [MaterialDatabaseTests][material-db]三路28欄、增加學制仍4筆、增加一個兼任關係變5筆；新連線逐欄存庫，I14全量補足原SQL期望。 |
| M02 | 已證 | [原SQL排序案例][material-order]比較原九欄排序序列及同序群組完整20欄多重集合；職級文字10／2以固定期望驗10在2前且優先於姓名，林甲／陳甲用獨立原SQL核對；同名同序兩筆保留獨立教師／投影鍵，連續查詢穩定。原碼未指定同序鍵先後，故不要求任選順序相同。[SQL][material-db]另驗Full／Part、ISCED前4碼、NULL空字串及逐欄實寫；I14全量核對仍有效。 |
| M03 | 已證 | [Eligibility][material-eligibility]系聘缺rank保留、院／行政排除；[SQL][material-db]相同字典副本不增列、不同標籤4→8且保留診斷。 |
| M04 | 已證 | [SQL][material-db]並行重送一次，修改後需明示替換operation、原人工／已公開列保留；另一section有獨立selection。I14命令重送不增列。 |
| M05 | 已證 | [SQL][material-db]既有snapshot變更、空集合及寫入後故障不取代原selection。I18預置第3個將配發鍵的實際PK碰撞（2601／2627），確認新列／ledger及配號回滾，舊selection與113 SECOND人工列保留。另以同provider的TVEDB／all兩個不同operation競爭替換同一舊selection，僅一個成功、另一個明確衝突且只配號一次；此案資料內容相同，不宣稱不同即時DB快照可同時提交。 |
| M06 | 已證 | I9／I14[產製runner][material-runner]preview用唯讀帳號、新連線配號與資料不變；同snapshot再commit與恢復報告。 |

### 書冊

| ID | 判定 | 已核對的斷言、證據與剩餘範圍 |
|---|---|---|
| B01 | 已證 | [BookAssemblyTests][book-assembly]0／1／10／11校→0／1／1／2檔；非連續ROWID命名1-19及21-21，來源均有Selected結果。 |
| B02 | 已證 | I25[完整命令][book-runner]以原SQL逐值核對149校BookModel，再讀15份實際DOCX核對全部文字及714表48,076格；469沿革、223校區與電話／傳真特殊顯示均在鏈路內。[合成原版型][book-document]另含多校區、空欄及換行。字型呈現另屬B07。 |
| B03 | 已證 | [SQL][book-db]代理主管及其他單位保留原規則、不跨章去重；I25完整DOCX逐校、逐章及表格內容與原SQL核對過的模型一致。[11校舊版XML][book-document]固定章節分節、學校頁面分隔與第二檔，不將分隔屬性當逐頁無截字證據。 |
| B04 | 已證 | [SQL][book-db]停招、多學制、不分院依原CollegeKey順序；I25完整模型與DOCX逐欄及順序核對。[合成原版型][book-document]同名學院仍按輸入順序保留，長校院系名稱與中文標號至十一均與舊元件XML相等。長名稱的實際排版屬B07。 |
| B05 | 已證 | I19[書冊SQL][book-db]容器同時保留114 first／second／third、113 third及114 third舊批，逐一指定4個選定批次，只列該校及其校區／學院，各查詢實際資料鍵均屬指定校。舊批回ImportBatchNotSelected、錯年度回ImportBatchNotFoundForScope，5校資料均保留。原行政字典LEFT JOIN空列各欄為空、不列主管，原後備查詢的實際主管仍只列1筆。此案驗BookModel及SQL；I25的完整DOCX內容見B02／B03，實際版面另列B07。 |
| B06 | 已證 | I25重跑[真正書冊CLI][book-cli-dependencies]六案：缺UNIVERSITY_TYPE／BUILD_TYPE依原INNER JOIN回EmptyScope／exit3，缺表／欄位回BookDatabaseFailed／exit4與SQL208／207；無效版型及已移除license-env參數回exit3。所有dbo資料列、配號／ledger與輸出不變。I23的字型／授權前置條件已隨OpenXML替換移除，不再將它們當DOCX產檔要求。 |
| B07 | 未證 | [完整及合成DOCX][book-document]與I25內容驗證已固定A4、字型宣告、repeat header、cantSplit及分節；但實際PMingLiU、長名稱／多頁表格與逐頁無截字仍未驗收，XML屬性不能替代視覺證據。 |
| B08 | 已證 | I25[完整命令][book-runner]以測試用[原生攔截器][book-fault]僅對第2份DOCX注入EIO，記錄第1份已存在；真正CLI回exit4／BookFailed／false，成品與暫存全清除。移除攔截器後原命令回exit0，完整15份內容及manifest hash通過。已存在目錄回exit3且全部產物hash不變；子程序只持有容器唯讀帳號，表筆數／配號及跨階段全部匯入列／ledger保持。[小型案例][book-document]另以真正renderer故障後重試兩檔。 |
| B09 | 部分 | [顯示][book-display]及[舊元件合成XML][book-document]固定電話、代理替換、標號、灰底與原版型；I25完整DOCX內容已核對。仍缺實際PMingLiU及舊／新逐頁比較、頁尾孤章與聯絡欄版面驗收。 |

## 六項準備度發現的目前處置

| 發現 | 目前判定 | 依據與未結事項 |
|---|---|---|
| QA-01 | 部分解除 | 純規則決策、各路rank、無校本部舊缺陷與正常／WRONG／品質分流均有實作及原碼對照。R10／R11已由I18補足；R14由I19補足非空欄位鏈路；I15正常集合由候選提供，不宣稱已獨立證明全部選入資格。 |
| QA-02 | 此項設計缺口已解除 | 固定兩來源profile、manifest／provenance、SourceRowId與非循環fingerprint；Python→.NET實際消費、重封裝／重排／改值／重複列／空表／not_supplied皆有證據。I17另補N09完整文字鏈路，未更改資料身份規則。 |
| QA-03 | 此項設計缺口已解除 | 正式唯讀metadata封存、26表415欄容器回讀、identity與12碼配號、numeric精度變化、450／250容量、ledger及替換實寫。D04碰撞已由I17補足，D06工具目標與缺表回滾由I21補足，不把模型庫等同正式實寫。 |
| QA-04 | 列明契約缺口已解除 | 狀態／提交／issue／exit對照與恢復介面已固定。I20實際import進程補足有issue重送、查證連線仍失敗時null、報告補齊再重送及基準不可用仍恢復；全部表／配號及報告不重寫。I18 M05已有不同operation競爭同一舊selection；三store TCP原證據仍保留界限。此結論不代表其他書冊或scope案例完成。 |
| QA-05 | 部分解除 | 已採現有View封存的五段UNION ALL及原排序條件，first全量／third合成BookModel已核對。B05年度／section／批次矩陣已由I19補足；I25已解除新版商業授權相依並驗完整DOCX內容；PMingLiU實際渲染仍待驗收。 |
| QA-06 | 部分解除 | 原64個ID、I31新增3項、I34～I36各新增1項已映射到實際斷言、邊界、命令及剩餘情境；I16補7項Python案例與三路13主管；I17補N09／R03／R07／R09／D04，並更正I16對報告執行順序的誤判。I18補R10／R11／M05，I19補R14／B05，I20補D09／D10，I21補D06／M02，I22補D07，I23補B06，I25補B02／B03／B04／B08並按新介面重驗B06。表中「部分／未證」不得視為測試已完成。 |

## I17更正與剩餘工作

I16曾誤判報告失敗測試被教師寫入故障遮蔽。重新讀取SqlImportBatchStore.CommitAsync確認buildReport在InsertBatch及bulk之前，原failReport=true已可觸發報告失敗。I16新增callback／錯誤訊息／全表斷言仍有效，但不稱原分支缺測；歷史摘要與交接已加上更正。

目前70項案例：68項已證、1項部分、1項未證。剩餘案例為B07／B09，均需要實際字型及逐頁視覺證據。

## 下一輪順序與停止條件

四命令已實際執行至DOCX內容核對。後續使用實際PMingLiU及預定文字處理器，比較舊／新版完整頁面與長內容邊界；不得由新版輸出反推golden。案例失敗保留原輸入、產物及分類原因，再修正重跑。

字型問題只阻止B07／B09視覺驗收，不影響已驗DOCX內容；新版GemBox授權問題已取消，不再要求使用者提供。先前字型問題已問未答，不重複詢問，也不用替代字型或免費切碎文件冒充完成。元培僅略過4筆校區公函補值，其他資料照常；馬偕未核定跳過。正式庫禁止寫入，所有DB驗收限容器。

[py]: ../../../tools/ulist-normalize/tests/test_normalize.py
[relations]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ImportSourceRelationTests.cs
[package]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/StandardImportPackageTests.cs
[candidate]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ImportCandidateTests.cs
[projection]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ImportProjectionTests.cs
[quality]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/LegacyQualityTests.cs
[managers]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ManagerMultiplicityTests.cs
[business]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/BusinessRuleTests.cs
[rule-boundary]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/RuleBoundaryTests.cs
[contacts]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ContactAndExpertiseTests.cs
[primitive]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/PrimitiveTests.cs
[architecture-test]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ArchitectureTests.cs
[storage]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ContainerDatabaseTests.cs
[import-db]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportCommitDatabaseTests.cs
[schema-runner]: ../../../docker/ulist-import-mssql/test-full-schema.py
[validate-runner]: ../../../docker/ulist-import-mssql/test-import-validation.py
[validation-test]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ImportValidationWorkflowTests.cs
[commit-workflow]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ImportCommitWorkflowTests.cs
[committed-report]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/CommittedImportReportTests.cs
[expertise-db]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ExpertiseDatabaseTests.cs
[expertise-plan]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ExpertisePlannerTests.cs
[expertise-truth]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ExpertiseDifferenceTests.cs
[material-db]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/MaterialDatabaseTests.cs
[material-plan]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/TeacherMaterialPlannerTests.cs
[material-eligibility]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/TeacherMaterialEligibilityTests.cs
[material-runner]: ../../../docker/ulist-import-mssql/test-teacher-material.py
[book-db]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/BookDatabaseTests.cs
[book-assembly]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/BookAssemblyTests.cs
[book-display]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/BookDisplayTests.cs
[book-document]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/BookDocumentTests.cs
[cli-test]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/CliTests.cs

[boundaries]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ImportAcceptanceBoundaryTests.cs
[text-db]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportTextRoundTripDatabaseTests.cs

[document-rules]: ../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/DocumentOnlyRuleTests.cs

[fields-generator]: ../../../tools/ulist-normalize/tests/build_nonempty_fields_fixture.py
[fields-db]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportNonemptyFieldsDatabaseTests.cs

[cli-process]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportCliProcessDatabaseTests.cs

[target-boundary]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ContainerTargetBoundaryTests.cs
[material-order]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/MaterialOrderingDatabaseTests.cs

[book-cli-dependencies]: ../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/BookCliDependencyDatabaseTests.cs

[book-runner]: ../../../docker/ulist-import-mssql/test-book-query.py
[book-fault]: ../../../docker/ulist-import-mssql/book_write_fault.c
