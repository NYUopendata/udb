# PrivateCurrentExpenditure 架構符合性

基準48ff43153；import/persistence2.0、使用者明示恢復ToEven；三輪contract review先於compiled red。此圖不是runtime acceptance。

## 預期

```mermaid
flowchart LR
 I[Importer] --> E[Seed seven-stage definition]
 E --> R[Rules N business records and readonly lookup]
 R --> S[Pure Shape N to 10N]
 S --> P[Prepare unchanged technical plan]
 P --> C[Commit port]
 C --> A[SQL adapter allocated key minus one]
 A --> D[Complete constrained DataTable] --> B[Bulk then Commit]
```

## 實際與差異

```mermaid
flowchart LR
 BR[Before Rules target constructor in ten-type loop] --> AR[After Rules one business constructor]
 AR --> M[20 named decimals in source order]
 M --> SH[Shape ten target constructors]
 SH -. deferred SelectMany .-> TA[ToArray materialization]
 SQL[Before batch-local primary key] --> KEY[After allocated key checked subtraction]
 ROUND[Before AwayFromZero parser] --> EVEN[After user-approved legacy ToEven]
```

Rules保持完整required→Normalize→Resolve→Year→十組amount/percent原順序，catch首exception全部Issues；Shape不lookup/parse/round。Before loop的一個target constructor call-site（每源10次）變成Shape十個constructor call-sites；不混淆靜態邊數與runtime次數。刪除無caller的stage內expansion spec/raw switch，report parser保留，只更正核准rounding。

PrivateCurrentExpenditureSeedPipeline七binding與executor definition不變；ReportSequence私有helper僅adapter技術投影，必要性為核准SQLPK修正，不新增public入口。SQL Select在DataTable.Create完整列舉後才bulk，晚列失敗由context transaction dispose rollback。DataModel/DataTable string長度與NOTNULL依ERD，decimal SQL容量仍由DB執行，CLR decimal本身非precision/scale證明。

工具為既有Roslyn ExecutionScanner，以fresh MSBuild Compile／ReferencePath／package inputs解析三compilation，實測零errors；scoped reproducer：`plan/reviews/migration-batch-closeout/2026-10-02-private-current-expenditure-architecture.py`。事實見architecture-facts.json；未解析dispatch與deferred動態行為需來源審查/測試補足，不宣稱全域helper治理。獨立current_expenditure_review判定PASS，先於fullgreen及after acceptance；確認required／lookup／year／十組解析與issues順序不變、Shape無副作用、SQL先完整materialize。真實交易與來源結果另見acceptance.md，不由架構gate代替。
