# 四份既有 SIRD Shape 的職責驗收

2026-10-02；進修交換、雙聯學位、就學情形、延畢。先完成八來源 before whole JSON／DB／schema／SEQ 與 baseline observed text loss，再簽 design、compiled red、fill、fresh Roslyn／independent architecture、full suites、two-round full-field acceptance／actual Bulk rollback、staged final review／commit。其餘 pipeline 不代 PASS。

| 邊界 | 預期 | 必要 QA |
|---|---|---|
| Rules | 原來源粒度：1→1，具名 counts，原學校→學制→報表主檔→欄值 priority；private 原 parser | 真實 stage 執行、非法值原 row/field；2種 data source 與高教優先，空count只Study/Delay為0，其餘仍fail |
| Shape | 原2／2／4／10及zero/source-major順序；不增加偽wrapper／DTOcopy | 全tuple／兩來源／兩校；College/Dept 原文字留Rules，必要 target normalization只Shape |
| Target mapping | Continuing ISCED=dept、External=""；Joint二者=dept；Study已有ISCED、External="-"；Delay現mapping正確 | 把前三者target欄移Shape；immutable Batch target properties。Prepare使用shape值，變更Dept不應重新推導既成ISCED／External |
| Prepare | 只投影既成target，RptSeq/tempkeys/audit技術defaults，singleplan | 不parse、不query、不展列；target identity／counts不變 |
| Parser | 移各Apply-private；Shape constants/literals自有，不依public parser | 額外public入口先red；原有效/invalid學期、date10類、degree8類、Delay未知status→InvalidStatus；Study/Delay未知gender保留原文 controls |
| Queries | 沿既有QueryService pattern，每report readonly EducationSystemDto/ReportMasterKeyDto＋port；resolver只業務成功判定／trim／structuredissues | 原SQL aliases/text/predicates/TOP1/order，教育code-first、sameconn、missing/blankkey才fallback；只驗Key，不加Id門檻；masteractive/year/semester，Unavailable與OOM |
| Persistence | 四checked offsets；原MAX SQL／SEQ allocator／一表transaction；單DataTable完整建立再Bulk | Int32Max合法，lateoffsetoverflow零Bulk/Commit；lateDataTable失敗零Bulk；actual Bulk failure target四表+SEQ共同hash unchanged |
| Nullable | Study COUNT infra int?及DBNull符合production DDL，業務仍int/blank0 | reflection先red、DBNull實際materialization、19schema/model欄全核；其餘24/26/21欄 |

保留 HeaderMapBuilder：ReadSource與Validate共享header結構辨識，有既有必要性；SeedStageExecution為內部error/trace adapter，不是額外public數值能力。不用static blanketban。會計control不改，泛型SeedPipeline／stage介面與七序不改。

既有差異：Continuing原WinForms全Male再全Female，現contract已採source-major paired，此批保持current批准順序；Joint未知學位hardfail為既有narrative決策，保持。不得宣稱所有orderedlegacy完全等價。

原始／normalized lexical matrix不normalize；VARCHAR text loss如baseline確證，限定Shape target名稱NFKC且列出原欄/原文/結果/次數，NVARCHAR合作名及進修交換全部name不處理。正式Reference資料未供應，isolated fixture仍採使用者授權source-derived union；相同PK只可內容完全一致再dedup，TOP1策略不變。正式references驗收 NOT_RUN。

完整 before eightprofiles all ordered plans/source lexical/DB all fields/schema PASS：Exchange23408／Joint8894／Study64044／Delay127810，SEQ224156。唯一observed text loss為Study.DEPARTMENT_NAME44列，逐RptSeq/source/actual全部限定於before-text-loss-facts.json。四schema probes強制驗証，before限定允許StudymodelCOUNT nonnullable與Delay DataTableCOUNT nullable兩處deviation，after無例外。NFKC僅Study.Shape.DepartmentName；Joint/Delay/Exchange名稱全部保留原值，不處理college或合作名稱。

四schema probe另確認Delay DataTable COUNT AllowDBNull=true不符DDL NOTNULL／model int；本批只將DataTable flag對齊false，business blank0仍不變。新增compiled red及nullable fullschema gate。
