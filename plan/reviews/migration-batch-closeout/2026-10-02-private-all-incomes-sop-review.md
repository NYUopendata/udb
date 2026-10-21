# SH01 PrivateAllIncomes／財2-6

狀態 VERIFIED；程式與驗收commit `7bab1d788238cabbb247227fa178b831213b2e6d`。使用者已明示同意恢復ToEven，實作／fullgreen／真實來源驗收與三輪QA完成。基線00306cdca；前slice已commit，依handoff選本張。其他既有dirty未stage。新.NET CLI範圍，不建置net4.8、不寫正式庫。下列Round1提案／待決文字保留歷史，最新決策以末節為準。

## 基線與根因

新跑完整.NET baseline1635pass／0fail／3skip（未設定舊school及RelatedRatio兩個SQL連線）。真實W3來源SHA256 `4afde92c00242274c0fecb009f433f42ee45aed645855a77e5fa0bc14d831e63`；共用normalization成功102列、21欄，normalized檔SHA256 `5b355807f2d8fbe52e380e14ca006899700ec479298eaaeb999083bf5a29ffde`。

用core operation新建udb-acceptance-accounting-incomes／127.0.0.1:14338／IPWEB_ACCOUNTING_SH01_PRIVATE_ALL_INCOMES，8table readiness PASS。Refs既有formal snapshot，target用documented ERD而非本次live capture。Before JSON102→816、SQL首輪816／SEQ816、14欄parity PASS，加總RPT_SEQ332520／NT250401058／INCOMES_PERCENT20400；第二輪PK碰撞，回滾留816／816。第一次replay誤引用RelatedRatio verifier已修正、固定本批DB reset後重跑before，不把執行錯誤算runtime缺陷。

| 根因 | 契約 | 測試 |
| --- | --- | --- |
| Rules擁有八類target展開、Shape只是包裝 | import2.0來源粒度business record，Shape擁有8N | P01/P02/P03 |
| 每批writeplan序號當SQL PK，真實第二輪失敗 | persistence2.0同交易key減1checkedInt32 | P08/P09/P12/P13 |
| DataTable預設NULL/無長度與15欄ERD不同 | allNOTNULL、九字串maxlength | P10/P11/P13 |
| 正式oracle的RPT_SEQ無非零offset、NT投影四位 | 配號及decimal15,5逐值核 | P14 |
| oracle ToEven、CLI AwayFromZero；金額文件四位與runtime不符 | 保留既有CLI，明示既存legacy差異，不擴張runtimerounding修正 | P15控制與oracle red |

## 預期設計與限制

```mermaid
flowchart LR
 I[Importer] --> E[Seed definition seven bindings]
 E --> R[Rules N readonly source-grain records]
 R --> Q[readonly QueryService]
 R --> S[Pure Shape N to 8N fixed income types]
 S --> P[unchanged Prepare write plan]
 P --> C[Commit port]
 C --> A[SQL allocated keys and complete constrained DataTable]
 A --> B[Bulk and transaction commit]
```

Business record八組具名decimal，無可變dictionary/list代替來源grain。保留ReadRawRow全部required優先，再Normalize／Resolve／Year，再八組amount→percent。TOTAL來源值即第八類，不重算、不丟棄。Shape立即ToArray，無lookup/parse/rounding。刪除因搬移而無caller的stage內expansion spec／raw field switch；不碰report parser或sharedruntime。公開trace明示breaking；source／JSON值保持。新增SQLprivate helper只為核准adapter配號，沿同交易allocator；不改sharedallocator。

## QA packet

GWT：有效兩校來源按原順序保留所有收入與TOTAL；任一列錯誤不得提交已完成列；重複匯入各有獨立key，失敗時資料與配號共同回滾。

| Case | AAA / assertion | 類型 |
| --- | --- | --- |
| P01 | 兩school/year與16不同數值，Rules回2business records、逐具名metric核 | technical red |
| P02 | 同fixture Shape回16完整record，所有識別/year/type/amount/percent及TOTAL原值核 | control/shape |
| P03 | fullimport Rules2→2 Shape2→16、七trace | observable red |
| P04 | 後TotalPercent空且Year非法，MissingCellValue優先且零lookup | error control |
| P05 | lookup throw2Issues且Year非法，兩issues全部保留優先 | error control |
| P06a | 首組amount及percent非法，首amount錯誤 | error control |
| P06b | 首組percent及後組amount非法，首percent優先 | error control |
| P06c | 多列錯誤含後合法列，issues依來源序、後列lookup保留 | error control |
| P07 | 前合法後非法，persistence calls0 | no partial write |
| P08 | allocatedkey65hex→RPT100，不用batch index | red |
| P09 | key2147483648→intmax；key2147483649/0在bulk前失敗 | adapter-only boundary |
| P10 | 15欄name/order/CLR/NotNull metadata/9length與ERD | schema red |
| P11 | 第二列universitykey13字，完整materialization前零bulk/commit | red |
| P12 | 真實source兩輪中間不reset，1632列14欄/sums/keys/SEQ、JSONbeforeafter、date/schema | source acceptance |
| P13 | 真實SQLlate materialization與latePKcollision，全部rowsJSON/SEQ前後相等 | transaction |
| P14 | Python真xlsx非零start与NT五位projection | oracle red |
| P15 | 正負1.225／1.235恢復ToEven；金額五位保留，oracle原ToEven不改 | parsing red/control |

已有commandguard／missingheader／一般formatparser tests重用，不新增重复。Compile red先於fill；freshRoslyn＋獨立architecture gate先於fullgreen。依序三輪contract、三輪QA；agent PO-perspective不等於真人PO簽核。

## Guardrail 與 dependency inventory

- Header matrix apply：W3 merged／wrapped表頭經共用mapping變21欄，來源列保持102，checksum與manifest留.local。
- Verification-only totals skip：FrmAccountingPrivateAllIncomes明確把TOTAL寫入IncomesList與target，保留第八類，不新增pseudo total。
- Companion summary skip：legacy僅此target，無獨立summary table。
- Identifier apply：既有UniversityCode與Dapper QueryService，before102校成功；完整reference coverage仍核oracle map非空，不補假key。
- Run-dir apply：固定本批14338與DB雙guard、顯式環境override、cwd.local。只在replay起始--reset，兩輪間不reset。
- SYS_B_UNIVERSITY／OPENDATA_B_SBRD_UNIVERSITY_MTL：實際lookup，formal snapshot schema/rows；SYS_SEQ：實際allocator，起始0；ACCOUNTING_PRIVATE_ALL_INCOMES：target，ERD DDL、初始空；SYS_B_PERIOD／SYS_RPT_MST／SSYS_COMBOBOX_LIST／SYS_SYSTEM_DET僅baseline readiness。既有受信snapshot hash非獨立payload來源证明。
- Sharedallocator unchecked Int32容量：defer給shared_cli_infrastructure_maintainer，獨立contract及真實SQL邊界red後再改；不以本批fakekeycase宣稱已解。
- Legacy midpoint差異另標known existing CLI behavior；本slice不改runtime，不能宣稱所有legacy數值等價。

## Round1 review／接續位置

獨立reviewer related_ratio_sop_review：Architecture PASS_WITH_CONDITIONS；QA要求P06拆成amount優先、percent先於後組amount、跨列issues三個目的單一的case；PO-perspective未通過legacy等價gate。

已核舊Math.Round(decimal,2)為ToEven，而CLI明示AwayFromZero；例如1.225分別1.22／1.23。查現有會計文件、review、issues及parser git history，未找到此表冊明示採AwayFromZero的核准依據。不能只修contract／oracle就自行視為核准例外，亦不能將真實corpus通過視為所有midpoint等價。

待使用者選擇：恢復legacy ToEven並重審契約／補red後修runtime，或明示保留既有CLI作為例外（保留legacy oracle對照，不抹除差異）。在決定前不進入red／fill，不commit未完成slice。102→816首輪baseline、第二輪collision及完整normalization產物留.local；14338容器保留816列與SEQ816供接續，下一次before重跑需明示只reset本批庫。

## 使用者決策／Round2基準

使用者對「建議修回舊程式ToEven，是否照此修正」回答「是」。核准範圍為財2-6的正負midpoint恢復legacy，不延伸其他表冊。import2.0已同步明示breaking numeric修正；保留oracle ToEven。P06拆三個目的單一案例，P15改真正runtime red／controls，不再以oracle改AwayFromZero消除差異。真實來源若無midpoint，before/after JSON應相同；若有，須逐值由source ToEven獨立oracle證明差異恰為核准項，不排除整個percent欄。

## Contract Round2／Round3、red與架構gate

獨立reviewer在runtime修改前完成Round2與Round3：PO-perspective／architecture／QA皆PASS；P06三目的案例與P15正負中點red/control完整。Round1保留AwayFromZero的提案、表中runtime不改及待人工決定文字均已被使用者ToEven核准取代，不是現行規則。

編譯成功的.NET red共10項失敗：business grain、trace、配號正反邊界、schema、late materialization與±1.225；Python2failed／4controls通過：非零RPT_SEQ起點及NT五位投影。其後修改五個runtime檔（含Contracts），正式oracle仅修非零offset和decimal投影，不改RoundHalfEven。

Fresh Roslyn after：0errors、1718types／4652methods／16568calls／266bindings，scoped七binding与executor definition不變；Rules一business constructor、Shape八target callsites。獨立architecture PASS先於fullgreen；明示靜態callsite不等於runtime執行次數。Build skill SUCCESS／0diagnostics。

## QA Round1

獨立reviewer核native TRX：1659passed／0failed／1skip，本slice及RelatedRatio四個SQL rollback全Passed；Python230passed。102→816→1632，14欄／三numeric sums／SEQ／JSON／date／15欄schema PASS。TOTAL fixture特意不同於detail sum；正負ToEven、NT第五位、非零起點與全row rollback均有獨立證據。判定PASS，無正確性阻擋。

非阻擋finding：複用測試XML仍有RelatedRatio Txx編號，已修為本批P08/P09/P10/P11/P13；只變註解。最終facts與effectiveness需於Round2/3覆核。

## QA Round2／Round3 closeout

Round2 PASS：獨立reviewer核acceptance文件／facts／hash／TRX、ToEven核准界線、七面向effectiveness及跨slice TOTAL/rounding注意事項一致；歷史proposal明確被取代。Round3 PASS：核29個staged files、diffcheck、五runtime檔及oracle兩行；未混入既有AGENTS／學生／report／upsert-handoff／external/import／view變更，無embedded credential或source rows。無剩餘正確性／文件阻擋。

core.hooksPath未設定，預設.git/hooks/pre-commit不存在；git diff --cached --check PASS。coding session validate、worklog render receipt與handoff共用lineage已成功；依SOP第24/25步scoped commit後刷新commit reference，不push。共用allocator容量、documentedERD非livecapture、formal lookup單一skip及其他三SH01/HP01/QL01/MT01/DOC01均保留限制，不將本批PASS外推。
