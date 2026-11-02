# 研2 Derived Report — 設計／QA v1.1

狀態：BASE_23_BEHAVIOR_RED_APPROVED_EXTENSION_RED_REQUIRED。Root已核准原23案valid RED及pure fill；追加10案CI/overflow另走RED。112年78校真來源profile不是完成核准。正式契約為 `research-2.contract.yaml`；原candidate及v1.0 RED hash保留。沒有新增 importer、修改 view、安裝 view 至驗收庫或執行歷史 SQL。

## 實際證據

Registry `report-8048056fd4ad1b65` 對應標題與 `OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW` 註解相符。Read-only service 為 `Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIndustryCooperativeResearchProjectService.cs`：一般查 ACTIVE=Y、audit查N，排序YEAR／UNIVERSITY_ID。ViewModel 的 D_5 是教師數，D_6小計、D_7/G、D_8/E、D_9/O、D_10每師平均。

DDL `Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW.md`：84–86行僅取PROJECT_CATEGORY=A的G/E/O；89行來源即研1 raw table。99–162行以三張教師表 UNION ALL，190行僅按年度／校碼 inner join；184–194行計算小計／均值、MTL歷史group key及D_6>0。

實際依賴8個物件列於候選contract。它們不同於研1單純匯入依賴；不能因研1已驗收便聲稱研2已可完成。`src/cli/src` 對本report view/materialized table反查無實作；不代表必須建立第二個raw importer。

## 盤點更正

原先「研2只有已刪除具名workbook」不完整：`105-112研2...xlsx` 因跨年檔名前綴被分到combined，实际是11欄／652列研2歷史彙總候選，SHA `56ea308746fc98a5eaf1284d2ffdc06b47d316e7122329258f08f4e1049e6ea3`。原始source inventory總數134不變；單表候選109、combined25；研2候選2份（含1份deleted）。

另1份教育部已刪除輸出為13欄／646列，SHA `eeef2f046f427d1f2e102ad2455064096915e94b1fd2f4bfad08b3595a16f9ca`，仍排除正式選用。兩份不可因同名就混為一版本，也不因有彙總輸出就認定底層raw／teacher sources齐全。

只讀算術核查：兩檔校年皆無重複；652／646列各自小計=G+E+O、教師非零、mean符合subtotal/teacher四捨五入2位，均無不符。這只證明檔案內部一致，不是migration／view等價驗收。113年研1來源與105–112輸出不在同年度，禁止拿來當一組正式parity。

## 待決選項

1. 建議：接受研2是研1衍生報表，後續只做獨立 readonly derived verifier；先用明示synthetic fixture刻畫既有view語意，不改view，不創第二importer。真實來源驗收保持NOT_RUN，直到匹配年度raw+teacher版本完整。
2. 若要修view：必須另行核准業務契約（分母0、年度分流、ACTIVE/SEMESTER對應、MTL去重）；這是report SQL修正而不是匯入migration，不能由本次推定授权。
3. 若本次只追匯入migration：研2可標「derived/no new importer」但不能標來源驗收完成；需root明示此類清單的completion定義，再依序進研3。

## 不可自行決定的 Legacy 邊界

- View註解105／106–109／110+分來源，但SQL沒有年度range filter；重疊teacher來源可使UNION ALL後同校年多列。
- 教師ACTIVE及第三來源SEMESTER分組未納入最終join；不可自行first-wins或硬配期別。
- 正小計＋零教師會進入 `subtotal>0 OR teacher>0` 分支，具有divide-by-zero風險；不偷改成AND／NULLIF／0。
- missing teacher由inner join消失；MTL重複亦可能倍增；這些只做特例characterization，不先「修正」成主觀正確。
- 舊view歷史key投影不等於新匯入current-school lookup；不擅改read模型沿用current lookup。

## QA 候選

| 場景 | 預期／授權界線 |
| --- | --- |
| G/E/O各A、其他9桶存在 | 僅3個A金額進D_7/8/9；T/N不可混入小計 |
| 同校年多代表單位 | 依viewgroup跨代表單位加總，不分DATA_SOURCE |
| 教師正數及half midpoint | 依SQLdecimal20,3除法／ROUND2／decimal20,2；不是直接double |
| 小計0或負值／Air／缺教師 | 刻畫existing view排除，不能從匯入拒收這些raw列 |
| 正小計＋零教師 | 刻畫既有divide-error；業務修正需新契約 |
| 多teacher來源／semester／ACTIVE | 刻畫可能多列，列出差異，不靜默去重 |
| MTL current／noncurrent／missing／duplicates | 核existing歷史key／null／倍增，不套用匯入lookup策略 |
| source 105–112 candidate | 先辨source版本、matched raw+teacher coverage；無資料不得自行補真值 |
| 隔離view characterization | 待review明示專屬schema bundle，不reset研1驗收庫 |

## 測試與 Behavior RED

獨立 oracle 從8物件唯讀snapshot推導15欄結果；不呼叫SQL、不寫資料、不引用生產view的計算結果作expected。後續adapter只能對明示隔離endpoint/expectedDB做固定SELECT，與schema/staging操作分離。歷史collation大小寫等價尚需SQL characterization，不能宣称任意collation等價。

`tests/python/test_research_derived_acceptance.py` 以test名稱的R01–R08對應正式contract規則。各fixture為synthetic，不能替代真來源：

- R01 三A桶／9個排除桶、多代表單位及DATA_SOURCE；輸入不得改動。
- R02/R05 6個單目標排除case皆保留有效對照校，避免空stub造成假PASS。
- R03/R04 三教師来源、無年度range、ACTIVE不配對、semester分組、period DISTINCT只對整合來源、raw ACTIVE分組。
- R06 4個decimal case，包括midpoint、非整除、負分母、大額。
- R05 zero denominator專案期望錯誤；空stub不拋error必須以DID NOT RAISE assertion失敗。
- R07 4種MTL狀態與duplicate multiplicity。
- R08 全欄差異、重複列遺失、無序同值multiset比較。

先保留可import/compile的inert stub（characterize空list、compare無結果），不得用NotImplementedError當RED。依SOP1.19.1保存同快照hash、compile、discovery、完整stdout/stderr、runner真exit/JUnit逐案，再交root判RED；未通過review不fill。DB bundle另審，研1驗收庫不可reset。

112來源逐值實證與metadata差異見 `research-2-source-coverage.md`。原view校名由SYS_B_UNIVERSITY投影，不是來源raw校名；不得把預期輸出回填reference，亦不得刪法人前綴當新規則。8數值/識別欄吻合與3metadata欄待核分開報告，formal reference仍NOT_RUN。

## v1.1 追加語意 QA

R09六案：Current/current、Full/full、raw校key尾空格、teacher校key大小寫/尾空格、period key大小寫/尾空格、MTL校碼尾空格。僅明示offline CI ASCII token及U+0020尾空白域；不是任意Unicode collation模擬器，不聲稱accent/width/kana/general grouping等價。R10四案：SUM(int)超過2147483647；decimal(20,3)分子/分母各超出17整數位；最終decimal(20,2)超出18整數位。獨立sql_mean邊界使用aggregate，不偽稱單筆NT允許超過schema decimal(12,0)。decimal38 SUM和SQLoptimizer錯誤順序保持未characterize限制。10案先編譯/discover/RED交root，再fill；原23案review維持有效。
