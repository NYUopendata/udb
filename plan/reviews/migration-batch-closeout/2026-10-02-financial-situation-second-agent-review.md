# FinancialSituation SH01 第二 agent 前置審查

審查日期：2026-10-02。範圍：contract／QA before implementation；依 migration-batch-closeout skill 檢查現行 stages、parser、SQL persistence/query、import/persistence YAML 與 narratives、既有 unit/functional tests，以及本批 SOP review。未修改 runtime 或契約，未執行 DB 寫入；本次未重跑 baseline 測試。

## Findings

- F01（阻擋前置 QA 通過）：`src/cli/docs/accounting/financial-situation/test-plan.md:20` 仍要求 ACTIVE=T，且文件聲稱 implemented，與使用者採認的 ACTIVE=N 相反。應修訂現行 QA 或明確將舊版隔離為歷史，並加入本批 source-grain、兩 profile TRACE、兩輪 school-level update 驗收基準。不得以目前 baseline 9+7 green 代替新版角色測試。
- F02（阻擋前置行為相容性基準通過）：narrative 2.0 僅記「每列第一個例外」，尚未定義各 profile 的實際 precedence。公立 `ReadRawRow` 先做 Year→UniversityId→AuditRange required checks，之後才 normalize/resolve university、parse year、依 NONE→OTHER parse counts；私校則 UniversityId required/normalize/resolve→Year required/parse→AuditRange required→TrackingTotalCount parse→detail reconciliation。重構若抽共同解析，會改變多重錯誤時回傳 issue。需在 packet 明列與測試至少公立缺 audit range + 未知學校、公立 invalid year + resolver failure、私校 resolver failure + missing year、同列兩個 invalid count，以及跨來源列 issue 順序。整數溢位目前屬非 AccountingImportException，經 Seed 映射 UnexpectedImportError，不可順手改成 InvalidCount。
- F03（阻擋精確契約語意通過）：import YAML 的 `unlabeled_total_fallback_target` 與 narrative Rule Bindings 只描述「無標籤 fallback」；現行 `ParsePrivateCpaTrackingCounts` 的判斷是 parsed sum=0，不是是否存在標籤。positive total=2、detail=`建議改進事項：0件` 現行仍 fallback IMPROVE=2 並產 TRACE，並非 mismatch。需明列零標籤與無標籤同走 parsed-sum-zero fallback，加入 fixture；total blank/zero/negative 時即使 detail 含標籤亦不解析明細，僅 NONE 與可選 TRACE。此項保留現行行為，不要求改 runtime。

## 可接受的設計與驗收條件

- 六具名 nullable integers 保留來源粒度、public blank 與 explicit zero，且 Shape 才建立 FinancialSituationRow，分工可接受。重複來源列不可合併；完全空 counts/trace 的公立來源仍須存在 business record、Shape 輸出零列。
- 公立 TRACE 存在條件為 trace text，FACTOR=null、RESULT明示值優先；私校 TRACE 存在條件為 tracking detail，FACTOR=detail。應涵蓋只有 RESULT 無 trace 的公立來源，避免錯增 TRACE。
- Shape 應即時 materialize，驗證來源集合執行後改動不改已產出的 rows；以 business property 型別與 stage 分離測試防止把已展開 target rows 包裝成 source record。
- trace 的 Rules output／Shape input 轉來源筆數已標 major；其餘七 stage 名称、final count 與資料值保持。Seed Effect/Pure 與直接七 binding 必須有既有或新增證據。
- ACTIVE=N、YEAR＋UNIVERSITY_KEY 查全部 N 列、incoming first RESULT/COMMENT 更新全部 existing rows、原列 LOG snapshot及insert-only配置SEQ，契約方向符合本次裁定與實際 runtime。須加入 incoming/existing筆數不同、同組兩筆不同文字取第一筆、同學校非N列不更新的驗收；stub query不能證明實際 SQL predicate。
- SOP 的三來源 normalization/hash、before/after逐欄 JSON 與隔離庫两輪全欄 main/log/SEQ 驗收足以支撐此次角色重構，但 persistence YAML acceptance.sheet_variants仍只列W2，應明示 W4 的本批驗收入口，避免誤稱既有 verifier 已涵蓋私校。

## 非本批阻擋與結案界線

DataTable nullability／length 與 AUDIT_RANGE annotation 差距、MT01 已明確獨立追蹤，不要求本批更改 persistence runtime，也不應宣稱完整 schema PASS 或 MT01完成。mixed rollback 可作現況驗證，不能據此抹除 mixed materialization差距。正式 DB 零寫入、不 push；保留使用者既有 upsert-handoff.md。

結論：設計方向接受；F01–F03 補入契約／QA 後可進 red-first 及 runtime重構。這是前置審查，尚非 implementation、build、資料庫驗收或 commit closeout PASS。

## 複核一

已讀取更新後 test-plan 2.0：ACTIVE=N、source-grain、三來源、兩profile precedence 與跨列累積已納入，F01／F02主體解除。建議前置階段 Status 標 planned／reviewed，等執行證據齊全再標 implemented。F03 尚待 parsed-sum-zero fallback契約与QA修正；overflow維持現況亦應在packet註明。

## 複核二：contract／QA gate PASS

已複核 import YAML、narrative 與 test-plan：F03 已以 parsed sum=0（包含 zero-valued labels）明示 fallback，nonpositive total跳過detail parsing、overflow維持UnexpectedImportError，QA亦包含對應fixture。import與test-plan目前標planned，未提前宣稱實作完成。F01–F03全部解除，contract／QA前置gate PASS，可進 red-first 與Rules／Shape實作。

此PASS只涵蓋前置設計及QA packet；runtime architecture、Roslyn、red/green、before/after artifacts、本機DB acceptance與closeout仍須後續證據。schema enforcement與MT01仍未關閉。

## 實作後獨立架構 gate：PASS，可進 green

已逐項檢查兩個 runtime檔案diff（FinancialSituationPipelineStages.cs、FinancialSituationContracts.cs）、architecture.py、architecture.md及facts，並獨立讀取before／after Roslyn JSON驗證graph SHA256與facts相符，兩份diagnostics皆0、FinancialSituation bindings皆7。此處未重跑或代稱完整green。

無阻擋finding。Rules兩profile只建立FinancialSituationBusinessRow，六nullable integer具名欄位與HasTrace／TraceFactor讓來源粒度與目標列分離。private dictionary改用FinancialSituationField enum僅保留解析分類，不把target Situation token帶入business record；五類解析regex、sum、positive filtering及sum=0 fallback等價。total>0前提使改寫後先判sum=0再判不相等，與原先先判相等再判sum=0有相同可達分支。

Public仍先ReadRawRow required checks，再normalize／resolve／year，六個constructor arguments依NONE→OTHER由左至右解析；private required／lookup／year／range／total順序未變。AccountingImportException仍跨來源逐列累積；private mismatch雖建立暫存business record，最後issues gate仍整批throw，不會流入Shape。既有overflow仍未另行捕捉，沒有改分類。

Shape local AddCount僅依nullable.HasValue構造target row；零與公立負數保留、blank跳過。六個呼叫加TRACE固定順序，foreach保留重複來源順序，ToArray在Execute內即時完成。Roslyn的兩個target constructor ownership分別解析至Shape.Execute與Shape.AddCount；無parser／resolver／persistence呼叫。私校正數篩選留在Rules，Shape沒有重新做業務判斷。Read／Validate／Prepare／Commit／ProjectResult與Seed definitions本批未改。

架構與靜態等價 gate PASS，允許開始green與after replay；不得據此宣告runtime全項驗收完成。主agent回報baseline本機第二輪因既有TRX_DATE投影長度造成LOG寫入失敗、state rollback一致，屬既有persistence缺陷；本次review未獨立重做DB失敗重現，不要求擴大Rules／Shape範圍修SQL。完整SOP gate、schema enforcement、MT01與兩輪成功驗收仍保持未完成，後續需精確区分等價失敗重現與成功update證據。

## 限定批次 closeout review：PASS，完整 acceptance 仍 BLOCKED

已審查24個staged檔案清單、staged diff check（無錯誤）、新增role與oracle tests、replay程式、acceptance facts／文件、COE及audit board。本次未重跑整套測試或DB。本批僅兩個runtime檔案改動Rules／Shape與business record；QueryService／persistence未加入staged範圍。使用者原有upsert-handoff等其他dirty檔案未納入這24檔。

無阻擋本次限定refactor提交的finding。資料oracle直接用openpyxl讀normalized XLSX，不以CLI輸出建立expected；獨立依profile展開、按school群組推導key、對本機DB首輪17欄（日期採格式檢查）逐欄核對、檢查三個numeric sums與SEQ，JSON等價另外執行。oracle的public TRACE與私校sum=0 fallback、nonpositive total另有人工fixture測試，足以支持本次三份指定來源的Tier A首輪驗證；不宣稱為任意Excel格式通用oracle。

獨立查核acceptance-facts與本機原始證據：5份green TRX雜湊全部一致；兩份compiled red在`/tmp/udb-financial-red/`的雜湊也一致。facts列green1713通過／0失敗／9略過，red16通過／6預期失敗；三來源before及after皆8→22、8→21、36→100，secondSuccess=false且完整state rollback相等。Python245通過與CLI build結果採主agent執行證據，本review未重跑。主agent將把red及baseline移存本機.local並補證據路徑，不改測試结果。

replay exit0只代表限定首輪及既有失敗等價檢查通過；`fullAcceptanceSuccess=false`、`fullSopSignoff=false`、board `ROLE_VERIFIED_ACCEPTANCE_BLOCKED`與SH01 `IN_PROGRESS`互相一致。第二輪沒有成功LOG snapshot，也沒有實證完整school-level update成功，不能把rollback成功當更新成功。COE保留日期投影、schema enforcement與MT01後續契約／red-first及兩輪重驗，未擴大本次修改範圍。

允許以「Rules／Shape角色重構＋已驗等價範圍＋既有驗收阻擋證據」提交；本review不授予FinancialSituation完整migration完成、SH01完成或完整SOP sign-off。review追加內容尚須由主agent重新stage後執行最終cached diff check及既定commit hook。
