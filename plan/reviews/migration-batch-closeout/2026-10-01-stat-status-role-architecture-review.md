# STAT 休／退學：填充後 architecture gate

日期：2026-10-01。依 shared SOP 1.19.0，僅審查本 family 已填充 runtime／contracts 與 fresh Roslyn；不修改實作，不簽 final acceptance。

## Verdict

**Architecture gate PASS。** 七階段與 approved role design 相符，沒有新的繞路或擴充 engine；可繼續完整 QA／green／build／actual-source acceptance。

文件追蹤已關閉：兩份 contract 的 trace_change 現明示 Apply output／Shape input=accepted source，Shape output／Prepare input=detail＋summary，與 runtime 一致。原合寫歧義已修正，不需改 runtime。

## 獨立檢查

- Fresh `/tmp/student-stat-status-role-20261001/after-execution.json` 與 after-role-facts：26 pipelines／182 bindings、diagnostics 空，三個 compilation 均0errors；raw graph hash 及兩 slice stage source hash 與目前檔案一致。Wrapper candidates14→12是事實變化，不當作其他12個自動違規或自動通過。
- 兩份 SeedPipeline 無 diff，仍由既有 TrackedPipelineDefinition／TrackedPipelineExecutor 唯一編排七個 generic roles。Apply 為 Effect，lookup 透過既有 resolver ports；每 accepted department／gender 只建一個 RuledRow，counts 用 typed source-field dictionary 並以 ReadOnlyDictionary 包覆，沒有 target Row／factor／status construction。
- Rules 保留 required-cell、year／semester、school lookup、numeric／subtotal、period、department／text／gender／Class 的原次序。Report-only parser 移 stage-private；獨立比較 method bodies，suspension 僅 EnsureSuspendTotalMatches、dropout 僅三個 Ensure*subtotal／total methods 有 approved long arithmetic 差異，其他 conversion／normalization methods一致。Signed count lexical policy未改。
- Shape 為 Pure，展17／13 details並持有原 target tokens／defaults；逐行比較 measure specs，與原Apply順序／mapping一致。再從 details按原 grouping dimensions及 StringComparer.Ordinal keys 排序形成 university rows，未增加 department／Class group维度。Summaries 用 long sum 並驗完整 Int32上下界；SummaryCountOutOfRange 在Shape拋出，無 Prepare／Commit 旁路。Normal StudentTotal 真正保留，verification totals／subtotals不展targets。
- Prepare 直接投影已完成的 detail／university collections，僅計 local index、temporary keys／serial／audit defaults；GroupBy／Sum 已完全移出，不是 wrapper 換名。Stage trace 的 Apply／Shape input反映sourcegrain，Shape output／Prepare input反映兩target集合總數。
- 兩份新 QueryService僅materialize readonly DTO；獨立解讀C# raw literal indentation後，SQLruntime literal與原resolverexact，仍YEAR／SEMESTER及QuerySingleOrDefault，無ACTIVE／sort。Composition root接QueryService→resolver→Rules，trim／missing／unavailable row-field mapping保留，沒有新增public query helper。
- SQL兩adapter仍在同一context取得兩段SEQ_RPT keys。每key checked Int32−1／negative guard，兩DataTable完整materialize後才第一Bulk；第二集合後列badkey確實不會開始任何Bulk。之後兩Bulk及一次Commit，無新allocator／MAX query／auto repair。實際第二Bulk失敗的共同rollback仍待after驗收。
- Infra-onlynullablealignment對應DDL：detail DEPARTMENT_ID／COUNT／CLASS／IDENTITY_STATUS、university COUNT；Class原已nullable而保持。DataTable COUNT／IDENTITY_STATUS改AllowDBNull及DBNull materialization，business source／target counts仍required int，沒有變更負值政策或target欄位／排序／字串長度。
- HeaderMapBuilder保留既有Reader／Validate純結構用途，有contract必要性；numeric helper private化與typed DTO都是既有Seed泛型可承接的實作，不以static或public標籤直接判漂移。Readonlyschema-probe factory-selection工具不增加runtime能力。

## Gate 邊界

Before完整coverage已補150 actual reference涵蓋148來源校；baseline數字為suspend18986→322762details／25330summaries，dropout38989→506857details／39039summaries。Formal compiled red55中32assertion failures／23controls，其後focused55green為階段證據；此review不把它當完整QA或finalacceptance。

Expanded focused unit75／functional12 PASS 由主 agent 提供；本 reviewer 已核對兩份 role tests 的 signed range、至少三個 operands 的 cancellation、typed Shape 與 subtotal controls。這些 focused tests 不代替 full suite 或 acceptance。仍須 fullgreen／build及兩庫全欄before-afterJSON/source/DBoracle、兩輪重播、keys／SEQ、actualsecondBulkjointrollback與duplicateperiodzeroWrite。FormalreferenceNOT_RUN、其他familyopen不升格。
