# RelatedRatio 架構符合性

基準：import／persistence contract 2.0.0，三輪契約審查先於red。Before `a01e3800a`，after為同分支worktree；其他既有學生變更不屬本批。工具為既有ExecutionScanner，實際MSBuild Compile／ReferencePath／package輸入；三個compilation無semantic error。

## 預期圖（契約）

```mermaid
flowchart LR
  I[Importer] --> E[Seed executor / report Definition]
  E --> R[ReadSource] --> V[Validate] --> B[Rules N business rows]
  B --> S[Shape 4N target rows] --> P[Prepare technical plan] --> C[Commit port] --> O[Project]
  B --> Q[readonly university resolver / QueryService]
  C --> A[SQL adapter: allocated keys to checked RPT_SEQ]
  A --> M[complete constrained DataTable] --> W[Bulk then Commit]
```

## 實際圖（Roslyn＋來源確認）

```mermaid
flowchart LR
  I[RelatedRatioImporter] --> E[RelatedRatioSeedPipeline.Definition / executor]
  E --> B[RelatedRatioApplyBusinessRulesStage]
  B --> BR[RelatedRatioBusinessRow constructor x1]
  BR --> S[RelatedRatioShapeTargetStage]
  S -. deferred SelectMany lambda .-> TR[RelatedRatioRow constructors x4]
  S --> TA[ToArray materializes expansion]
  TA --> P[unchanged PrepareWrite]
  P --> C[Commit port / SqlRelatedRatioPersistence]
  C -. deferred projection .-> K[private ReportSequence]
  C --> DT[RelatedRatioDataTable.Create enumerates all rows]
  DT --> BC[BulkInsert] --> CM[Commit]
```

## 差異圖

```mermaid
flowchart LR
  OLD[Before Rules] --> X[4 target constructors: moved out]
  NEW[After Rules] --> Y[1 source business constructor: added]
  SH[After Shape] --> X
  IDX[Before batch-local SQL PK] --> FIX[After allocated key minus one]
  OPEN[Before nullable/unlimited DataTable] --> DDL[After NOTNULL/length constraints]
```

| Symbol／位置 | 原差異與處理 | 基準 |
| --- | --- | --- |
| RelatedRatioApplyBusinessRulesStage.Execute／RelatedRatioPipelineStages.cs | target constructor四處移至Shape；保留required/lookup/parse/error順序 | import2.0 role_boundaries |
| RelatedRatioShapeTargetStage.Execute／同檔 | 展開固定四ratio並ToArray；無lookup/parser/persistence | import2.0 ShapeTarget |
| RelatedRatioSeedPipeline.Definition／RelatedRatioSeedPipeline.cs | 七個typed binding及executor definition均未變 | import2.0 pipeline |
| SqlRelatedRatioPersistence.ReportSequence／SqlRelatedRatioPersistence.cs | 新增report-private key轉型，沿既有student策略，不新增共用allocator | persistence2.0 RPT_SEQ |
| RelatedRatioDataTable.CreateSchema／RelatedRatioDataTable.cs | NOTNULL及字串長度對齊13欄ERD；decimal CLR維持decimal | persistence2.0 materialization |

原始scoped symbols、source lines、deferred flags、graph hashes見 `architecture-facts.json`；執行重現入口為 `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-architecture.py`。介面／delegate綁定由既有Seed definition與來源確認，不把deferred constructor邊當成已執行。新增business record是核准角色邊界資料型別；不新增adapter、executor、lookup或helper旁路。

判定：獨立實作後架構審查 PASS；可進完整 green／acceptance。本圖不取代green、source parity、schema或真實rollback證據。定向 Roslyn facts 以獨立來源審查補足，並非全域 helper-call 治理證明。共用 allocator 容量及 SQL decimal 容量仍各自受既有邊界限制。
