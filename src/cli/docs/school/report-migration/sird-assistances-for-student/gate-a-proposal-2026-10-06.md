# 校10／11來源、契約與新版SOP補驗提案

候選範圍沿用 `student-sird-assistances-for-student import` 七stage；不另造importer。當前契約0.2及role amendment是權威，歷史技專303列驗收不是其他來源驗收。完整五份來源facts與SHA見source-facts-2026-10-06.json；皆唯讀XML numeric值逐格對照openpyxl一致，無formula／merged cells。

## 來源與grain

| Profile | 原件列／欄 | 期間／類別 | 本輪範圍 |
| --- | --- | --- | --- |
| moe-school10 | 教育部／高教司67／9 | 113/1；全A；67校，校期類別無重複 | 提案納入，DATA_SOURCE=MOE |
| hedb-school11 | 高教第三次374／13 | 113/1；B/C/D/E/F/其他校內助學措施；73校，校期類別無重複 | 提案納入，DATA_SOURCE=HEDB |
| tvedb-school11 | 技專第三次303／13 | 113/1；生活/緊急/研究生/校內住宿優惠/工讀；73校，校期類別無重複 | 提案重驗，DATA_SOURCE=TVEDB |
| 技專第三次校10 | 7329／14 | 系所／學制grain，缺學期、欄名不同 | 排除；不推學期／aggregate |
| 教育部／技職司校10 | 73／8 | 弱勢助學；缺學期及A/B經費 | 排除；不得推學期或補造金額 |

高教校10全A與高教校11無A互補，但DATA_SOURCE不同且保留各workbook單獨交易，不合併／dedup。技專「校內住宿優惠」原樣保留，不套「住宿優惠」D alias。校11原C兩欄只逐列驗A+B，絕不新增持久欄；校10沒有C，不生成C。第一、二次版本未納入。

Legacy FrmSirdAssistancesForStudent.ProcessSummary按完整路徑依次檢高教、技專、教育部；最後教育部覆寫為MOE，故校10不是HEDB。現CLI只允許HEDB|TVEDB，提案最小增量允許MOE（ReadSource與command同步）；explicit source參數不改為猜檔名。

## Normalization與現行行為

新增sheet-specific normalizer（遵循既有standalone normalizer模式，不改共享引擎），explicit profile選擇上述三flat：校11以原13欄逐cell保留；校10僅接受精確9欄，原9欄逐cell保留且附加B男女=0。B0是legacy未讀到該欄時Int32 model default，manifest必須記derived/default欄及來源9欄，不冒充source facts。輸出校10為11欄，不補C。不接受缺學期或deptgrain、不改原件、拒絕source/output/manifest覆寫與symlink。

保持既有required10欄Validate與structural failstop、Apply先全period驗證後lookup、六格signed Int32 TryParse各自0與負值、kind exact6映射+raw、male-major排序、一workbook一plan/transaction。校11高教numeric int與技專numeric string分別驗，校10原int四numeric合計保留。UniversityCode補4碼及shared v3 ACTIVE/nonold/QuerySingle是已核現行行為，與legacy Public原ID不pad／unfiltered不同；不回退。Report master ACTIVE Y/year/semester TOP1無order維持。

## SQL最小adapter增量

ERD16欄，nullable MEASURES_KIND/GENDER/COUNT/MOE_DOLLAR/SCHOOL_DOLLAR；兩money decimal(18,2)，RPT_SEQ int PK。離線nonidentity overlay明示不能證明正式identity。沿用校89已核guard模式：explicit Mssql/nonpreview→同transaction exact16欄type/length/precision/scale/nullability/PK/nonidentity→UPDLOCK讀SEQ_RPT及targetMAX→NOW_VALUE>MAX與Int32 allocator容量→key數量→現checked(hex-1)materialize→一次Bulk/Commit。不得runtime MAX repair或改allocator。合法key1..2147483648，terminal NOW=-2147483648下次拒絕；原memory-boundary測試只接mock metadata，不改原assertions。

## Gate與驗收

舊RED缺snapshot/build/discovery/rawlogs的完整鏈，保留historical_sequence_gap；隔離copy用鎖定舊tests及可編譯stub重建有效assertion RED→現行GREEN，只記remediation_red_green。新MOE、normalizer及SQLguards另本輪RED，完整ID/SHA/source snapshot/build0/discovery0/test process exit/TRX逐case後由root核可再fill。Expected鎖定已核七stage（Apply Effect），真Roslyn比對，不改Expected隱藏偏移。

D新loopback DB，先SQL manifest/root核可；production零連線、舊DB不reset。synthetic university/master refs明示，sentinel RPT_SEQ0/key1及NOW1。三profile各JSON零寫入、連續兩輪SQL no-reset（134/748/606各兩輪），每profile真CHECK late-row失敗全rollback及retry。驗原件→normalized所有欄→JSON現15plan欄→SQL16欄（含TRX_DATE）逐列及numeric sums、CP950中文、key、schema/refs前後；root獨立review後scope commit。未驗來源保持排除，不推正式發布完成。
