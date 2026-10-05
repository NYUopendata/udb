# 校17 現行來源與 SOP 缺口稽核

Root已核定四flat各獨立append及最小amendment；course-network原始件deferred。保留既有 `teacher-teaching-ratio` importer、雙表及現行契約，不重造 importer、不先修資料語意。校16已獨立提交077f39f3cd8969f275196bc0cf7679453b67f4dc，驗收容器已停且保留。

## 可取得來源：歷史 unavailable 不能再代表現在

[八份11410候選facts](source-audit-2026-10-06.json)保存每檔完整path/SHA、sheet/merged/formula/format及四flat完整值。舊mounted目錄與外部目前原件不是同一路徑；目前可讀不證明byte等於2026-05當時mounted原件，未找到當時SHA前不能宣稱同一版本。

- 技職司 `校17.專兼任教師授課比率-以「校」統計(每年3月、10月).xlsx`：147資料列／9欄；113下74＋114上73，74校，四allocation合計209835。全General，無公式／merged／blank。
- 技職司同名 ` - 修正.xlsx`：8列，113下5＋114上3，allocation合計7296，8個school/year/semester鍵全在147列base內。**獨立修正投影，不先覆蓋、聚合或去重；append重播並不等於套用修正成最新資料集。**
- 高教司flat113-2：74列／74校，allocation131795；高教司flat114-1：73列／73校，allocation134806；均9欄、General、無公式／merged／blank。與技職147的school/year/semester鍵無交集。
- 舊驗收同名技職原始 `回填1205修.xlsx` 現可讀，第二sheet「校17」有148資料列（113下74＋114上74），11merged／148formula／0.00% numeric style。Excel row81四allocation全空，原件cached percentage另須核；不能照搬歷史146→584的筆數，也不能以flat147冒稱此原件逐欄驗證已完成。
- 高教1205兩原始件：第一sheet空、第二sheet37欄並列舊112欄與新113下／114上投影，各1184formula／20merged；高教原始回填亦類似但右側semester='全'。須明確sheet/column/grain及cached formula authority，不能自動選第一個相似header或猜學期。

建議本輪直接來源驗收scope為三個完整flat（tech147、HEDB74/73）及8列修正flat的**獨立append transaction**，不宣稱四者合併後是最新資料集；原始course-network形態維持既有能力但本輪直接source gate先列deferred，需要先裁定row81/公式cache/區塊來源，不能偷補0或取代成flat。若root要求原始件也納入，先做純reader/NPOI/cache probe並另提最小profile amendment，未核前不進fill。

## 歷史證據與現在 SOP

舊contract review的first RED明載「型別不存在導致build fail」，且其後是已實作後補review packet；依現行SOP這不是可編譯stub的有效assertion RED。需保留 `historical_sequence_gap`，隔離copy原tests／可編譯stub重建 `remediation_red_green`，不得改稱原先test-first已通過。現有三測試檔UnitPersistence／FunctionalImporter／Command與其SHA要鎖定；新增guard／manifest／role變更另取本輪有效RED，不混入補救。

歷史container TierB與146／584、10446.36／4153.64／209731僅是當時artifact→DB紀錄，不是本次原件→DB，也没有當前兩輪noreset／eachprofile真rollbackretry的封存。需新D庫、當前schema/PK/identity/ref/pins、原件全欄／decimal精度、兩表原子rollback／identitygaps證據與root獨立oracle。

## 現行實作與最小候選 amendment

1. `TeacherTeachingRatioApplyBusinessRulesStage`目前 `[Stage("ApplyBusinessRules")]` 默認Pure但實際呼叫University及Period resolver。只修角色為已核shared ApplyEffect，建立當前型別Expected／真Roslyn；不為掃描通過而移查詢或改優先序。
2. SQL writer目前直接CreateContext→單clock→兩Bulk→Commit，沒有adapter層明示target guard、真schema／identity／PK／capacity／CP950 guard。兩表為12欄ratio＋10欄detail，lower_case；沿現有database identity/noKeepIdentity，不配置SEQ。需核ERD decimal precision/scale、雙表identity1_1 synthetic overlay與last_value容量；nonidentity不支援／正式metadata未驗明示。第二表lateCHECK要證明第一表也rollback，identitygap分表保存、不reseed。
3. 現有CLI沒有manifest，source reader將目前FilePath作dataSource regex。需在保既有bare-file呼叫的前提提出受控source provenance入口（original path/SHA/normalized SHA bytecopy），按original path分類而非tmp normalized filename；existingcontract source resolver次序與fallbackMOE不改。是否將manifest做新增選項先root核。
4. 新schema／provider guards必須assertion RED；現有JSON writer是否允許覆寫／input collision也需明確contract amendment才修，不假裝沿已核舊行為。所有新行為保持最小資料匯入範圍。

## 不可默改的 legacy／current 差異

legacy InactiveSchoolSpecification先Find(id) CURRENT/nonold首筆，再Period lookup→UniversityInfo Find(id,false)→兩Percent→四Count；current早期已核pipeline先parseYear/semester/Pad4、shared v3 ACTIVE/nonold resolver（沒有CURRENT）、period resolver，ratio*100 round2 away，allocation目前非負Int32且去comma。Legacy Count.TryParse0／負值可、Percent嚴格decimal regex；current允percent符號與科學記數，year可學年度／hyphen。這些是現有行為與legacy比較的實質差異，不應在補SOP時悄悄改回或擴稱完全等價；本輪建議保current契約已定行為並如實標差異，若要另改需root明確amendment／新RED。

Source rawXML decimal與NPOI formatted numeric的2dp最終ratio parity須逐格證明；formula百分比尤其不能把顯示百分數再乘100。來源唯讀、未連正式DB、未更改任何existing runtime／contract。下一步等root核定scope與最小amendment，才進contract/Expected lock與分離B。


## 已鎖來源數值證據

[rawXML→真NPOI→2dp parity](flat-precision-parity-2026-10-06.json)：四flat302列、604ratio格及1208allocation格全PASS；技職147ratio sums10542.51/4157.49，修正8為580.86/219.14，高教74為5575.07/1824.93，高教73為5502.20/1797.80。保每格XML原字、NPOI formatter字串、decimal乘100/away-from-zero2dp結果。精度比較不先把rawXML轉Pythonfloat。各profile來源SHA已鎖；原件均不修改。

## 原件驗收確認的分類事實更正

初次 technical_base JSON 比對揭露 A 契約 profile 的 MOE 推論錯誤。現存未改 `技.*專` 是完整 path regex，從目錄「技職司」跨到檔名「專兼任」命中，因此 technical_base／technical_correction 實際 TVEDB；高教維持 HEDB。Root 親核原 regex 與147列 JSON 後核可僅修契約事實／oracle，不改 runtime／Expected。初始鎖與更正鏈另存 reviewed-clarification-lock.json，原 acceptance 失敗留存；此為 oracle mismatch，非業務 RED。
