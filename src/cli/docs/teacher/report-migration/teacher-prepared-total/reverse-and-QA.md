# 教1-3 候選契約與 QA

狀態：candidate0.0.3 已移交正式 contract1.0.0；root 核准九案實際 RED、P10 padding 回歸 RED、pure fill 及 SQL view；SQL 全欄已通過，待最後 review/commit。鎖原test SHA `edf9ad2ec3b00fb6f8225e46a475c0fde764d9f2edafb123594d29e48a43a2a0`。RED stub實際回傳sentinel dict（非空dict、非NotImplemented），完整snapshot保存。前張已本地提交3c7c305ffa＋dad069cceb。

## 邊界

教1-3由已提交的教師整合明細派生，沒有第二個writer，不增加CLI入口。交付為獨立純oracle、來源與既有view等價驗收以及獨立表冊進度。只有view DDL會於核准後建立到專屬隔離庫；現有116,199列與SEQ116,198不修改。

來源：`/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/`底下兩個profile皆保留：

- `統計處/TO平台PART1_114學年公開指標資料_(教師類).xlsx`／`1-3`：4133×75，資料4113列，7識別欄＋68numeric；必須用year/school/deptcode/deptname比對，不能只deptcode，因同碼可有不同系所名稱。
- `技職司/原始資料/(1階)教1-3~教1-5及教10、教11(技職悅音)-回填.xlsx`／`教1-3`：172×20，144校-編制列、73校；前列含空樣板與勾選提示，不能當資料。6識別欄＋14numeric與view欄序一致。

只讀初查：統計處279,684格全相符、0未覆蓋raw bucket；技職2016格全相符。這不是已完成SQL驗收，也不把114候選核定推展至112/113。

## Legacy消費

`StatUniversityRegularTeacherPreparedByTotalService.cs:56`依audit分ACTIVE=N/Y，依year/buildtype/schooltype/schoolkey/編制條件讀取，最後按YEAR／UNIVERSITY_ID排序；沒有自訂Excel匯入handler。

原view讀整合表REGULAR=Full，join SYS_RPT_MST、SYS_B_UNIVERSITY（排Air）、MTL；Current用key，非Current用group key。分組含年度/學校/編制/ACTIVE，不含semester且不filter DATA_SOURCE。不得為驗收方便另加semester、distinct或改歷史合校規則。

Period子查詢DISTINCT三欄`RPT_MST_KEY,YEAR,SEMESTER`，相同key不同semester仍可產生兩個join匹配並在不含semester的group累加。MTL是inner join，missing會無輸出；`CASE WHEN state!='Current' THEN group_key ELSE key END`遇NULL比較為UNKNOWN，走ELSE key，不得誤寫為NULL走groupkey。單純raw oracle不模擬上述SQLjoin；當前真來源fixture只覆蓋單期、Current及唯一匹配。

13桶＝一般4rank、專案4rank、技術兩種類合併4rank、OTHER1桶；TOTAL僅13桶相加。OTHER依指定rank，無teacher-kind篩選；before86助教與unknown rank不入桶。原SQL另有`Other`碼，但現legacy raw映射不能產生此碼；保留DDL、不虛構新中文alias。

## QA 單目標案例草案

| ID | Given／When | Then |
|---|---|---|
| P01 | 一般教師四rank含男女 | 四個normal欄正確加總 |
| P02 | 專案四rank | 僅project四欄 |
| P03 | 技術人員與技術教師同rank | 相加到technology，不拆兩桶 |
| P04 | 指定OTHER rank、任意teacher kind | OTHER加總 |
| P05 | 專任正例 control＋同校／另一校兼任高值 | 只保留專任group/count，拒絕 reject-all 假通過 |
| P06 | 同校編制內外 | 各自獨立group |
| P07 | unknown／before86 rank的Full列 | 既有group仍存在，13桶及TOTAL為0 |
| P08 | 混合13桶 | TOTAL=sum13，不是所有raw COUNT |
| P09 | 不同校／年度 | 不互相混合 |
| P10 | 校碼`-1` | 字面PadLeft為`00-1`，不可zfill成`-001` |
| P11 | width非17 | oracle ValueError；不改importer行為 |
| P12 | Full列編制label不在鎖定來源domain | oracle ValueError；不擅自新增importer skip |

P10為root fill review指出的新回歸RED；P11/P12為fill後補足既有明示domain guards的negative characterization，不宣稱先前九案已覆蓋。新版本0.0.3鎖此差異，P10先實際斷言RED後才能修rjust。

候選oracle `appointment_totals`位於現有report_oracles/teacher_integration.py，無IO、DB、CLI或日期／來源筆數常數。stub需可編譯／載入並回傳不完整行為，而非NotImplemented。鎖test IDs及SHA，collection／逐test assertions／完整log／實際exit由root確認RED後才能fill。

## 驗收與架構 gate

- 對source17列先做完整dept68格對照，再校/編制聚合並與技職14欄交叉比。
- report oracle純函式與IO runner分開；這張不改.NET runtime，freshRoslyn沿前張hash無漂移＋明示不適用新pipeline接線，不編造第二套pipeline。
- root審原view DDL後只在既有teacher隔離DB建立view；114期仍使用既有兩批，280groups×14＝3920cells核對2倍期望，不能追加第三批。
- 原view共有25欄；另外11metadata/key/ACTIVE共3080cells亦逐欄驗（含中文顯示、In/Out ID），確認exact multiset與280唯一keys，不可dictionary覆寫duplicate。原source宗教研修標籤與view宗教研修學院由SQL既有CASE明列對照。
- SYS_RPT_MST／SYS_B_UNIVERSITY／MTL完整快照hash前後不變。另設合成SQL relation QA：missing MTL、duplicate MTL、NULL state、nonCurrent groupkey、same reportkey不同semester（distinct仍2列）。實施方式需SQL gate另審；不把本次單期unique fixture宣稱覆蓋所有關聯。
- 全targetrows／SEQ前後hash一致，包括sentinel及115retry；formalReference NOT_RUN。
- 只在這張所有gate通過及獨立review後commit，才可進教1-4。
