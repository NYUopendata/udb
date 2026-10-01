# Thesis：獨立實作後 architecture gate

日期：2026-10-02。依 shared SOP／migration-batch-closeout 核對本批實際 runtime diff、Contracts、readonly QueryService、SQL adapter 與 fresh before／after Roslyn operation graph。只 review，不修改 runtime／DB、不執行 importer、不 commit。

## Findings／verdict

**PASS — 無阻擋 architecture finding。** 可進完整 green／build／真實 source與DB acceptance；本結果不等於 fullsource oracle 或 final closeout PASS。

## 實際節點與職責

Fresh after-execution SHA256 `a72112fb6c052144425df42308f7106a0d705022b3491892a6cc3dfee1e0dd4c` 與 canonical after-architecture-facts 相同，26 pipelines／182 bindings、三 project compilationErrors=0、diagnostics=[]；wrapper 7→6，queryInPureRules=0、Shape callsValueParser=0。

已追實際 construction 與 reachable calls：Apply 只構成 RawRow／RuledRow／business result／issues，透過既有 school／system ports lookup；RuledRow 為一来源 typed immutable context＋13 named decimals，無 Details／DataType／DataItem target分類。Shape 構成原 master Row（已無 Details）、13 flat DetailValue／ParentIndex 及 Batch，沒有 numeric parse／lookup；Prepare 只構成 WritePlan／MasterRow／DetailRow，從 flat detail ParentIndex 取既有 master placeholder，沒有 SelectMany 或 business分類。

獨立擷取 HEAD BuildDetails 的 13組 `(DataType, DataItem, rawMetric)`，逐項對照新 Shape 的 13 add calls：全數相同、source-major，A／A1／A2／A3／B／C1／C2／C3／D／E／F／G／H 順序與零值保留。Master context不做 NFKC或資料政策改寫；Prepare 各自索引、temporary keys／serial／audit保留原 final artifact 寫入模型。Trace 明示 Apply source count、Shape output及Prepare input master+detail count。

七階段仍由原 generic Seed唯一編排，SeedPipeline／Reader／HeaderMap／DataTables／DDL沒有本批修改。Accounting control 的 stageBindings／types／methods／calls 集合 before／after獨立排序比較相同。沒有新 engine、session、自行編排或 public business helper。

## Query／parser／persistence boundary

新 report-owned readonly EducationSystemDto 在 Queries，不引用 Student；resolver trim轉既有 ResolvedEduSystem及原 source row／field issues，原兼容 IDbConnectionFactory constructor只組既有模式 adapter。独立抽取原兩段 SQL與新 QueryService，忽略 indentation後完全相同：name-first、TOP1／ORDER、LTRIM/RTRIM、無新增ACTIVE filter；missing／blankkey後code fallback在同一connection，blank code略過。原trim parameters、NotFound／Unavailable、OOM filter保留，name query exception不偷渡fallback。

公開 report-only ValueParser刪除，原 year／school／requiredtext／grouping／source conversion收 Apply-private。Numeric保留 blank0、逗號移除、Float/scientific、非負decimal、含%原語意、fraction乘100及AwayFromZero round3；只補核准的percent multiply capacity guard與round後≤9999999.999。不把metrics改Int32、不設100%上界、不新增A/C subtotal blocking。Structured InvalidMetricValue保留原row／field／message，晚欄錯誤在Rules階段終止。

SQL diff限定兩側 offset checked與兩DataTable先完整Create再任何Bulk，符合contract materialization boundary。既有MAX SQL／兩table names、SEQ_RPTallocation／master1→detail13 interleaved business keys／temporary-master lookup、同transaction／兩Bulk／單次Commit保持。完整模型先建立、兩DataTable先完成，因此晚offset overflow或late detail metadata materialization錯誤都應零Bulk；actual第二Bulk DBconstraint failure的transaction rollback仍待真實验收，不以technical guards替代。

## 證據狀態與後續

主 agent已保存valid compiled47=13 assertionfail／34 controls及TRX；SQL token fixture初三假fail在正式red前修，compile失敗不算red。Filled focused unit40／functional7 PASS、必要CLIbuild0warning／0error由主 agent提供。本架構review未代跑fullsuite，完整green／sourceafter／DBafter尚待。

Design時已獨立驗兩raw／兩normalizedSHA pins全部相同；3667／949来源與原baseline master4616/detail60008/SEQ64624保留。TVEDB synthetic blank grouping只限既有宣告，source lexical不可改。新readonlyoracle工具及其adversarialtests需要另行審查／完整source重播，不能從目前架構gate推得驗收PASS。

後續需raw／normalized全matrix、whole before/after planexact、16/7 canonicalDDL-model-DataTable-actualDB、兩輪master9232/detail120016/SEQ129248與全部parentlinks／keys、actual第二Bulk jointrollback以及缺school／system fail-stop。正式reference仍NOT_RUN，授權source-derivedfixture不是正式DB驗收；其餘16pipeline不因本gate閉合。
