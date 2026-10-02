# 七階段 Seed：預期、實際與對照

## 預期設計

七個 role 固定，generic batch / 情境實作可組合；由 Seed 執行。

```mermaid
flowchart TD
    entry[Public Importer.Import] --> executor[Seed TrackedPipelineExecutor]
    subgraph pipeline[七階段：由 Seed definition 與 executor 管理]
        r0["ReadSource<br/>來源集合 batch"]
        r1["Validate<br/>已驗證的多形式 batch"]
        r2["ApplyBusinessRules<br/>以介面組合不同情境物件"]
        r3["ShapeTarget<br/>同一目標 schema 的 batch"]
        r4["PrepareWrite<br/>完整 write plan"]
        r5["Commit<br/>一次交易提交"]
        r6["ProjectResult<br/>投影 outcome"]
        r0 --> r1 --> r2 --> r3 --> r4 --> r5 --> r6
    end
    executor --> r0
    r2 -.組合／分派.-> h1[國別規則物件]
    r2 -.組合／分派.-> h2[年級規則物件]
    r2 -.組合／分派.-> h3[畢業規則物件]
    r6 --> outcome[CLI outcome]
    classDef seed fill:#e6f4ea,stroke:#188038;
    class executor,r0,r1,r2,r3,r4,r5,r6 seed;
```

## 境外學生：實際路徑

實線是 resolved call；灰色區是有定義但未接上公共入口的七階段。紅色線路表示 importer 取代了階段編排。箭頭分支表示呼叫關係，不表示同時執行；目前 importer 依來源行號按順序呼叫，並自行迴圈與合併。

```mermaid
flowchart TD
    entry["StatForeignStudentStatisticsImporter.Import"]
    entry --> loop[選擇 sheets／foreach／合併 allRows：importer 自行控制]
    b0["StatForeignStudentStatisticsWorksheetReader.Read<br/>instance method；L43<br/>繞過 ReadSource stage"]
    loop --> b0
    b1["StatForeignStudentStatisticsPipelineStages.ValidateSource<br/>static helper；L47<br/>繞過 Validate stage"]
    loop --> b1
    b2["StatForeignStudentStatisticsPipelineStages.ApplyBusinessRules<br/>static helper；L50<br/>繞過 ApplyBusinessRules stage"]
    loop --> b2
    b3["StatForeignStudentStatisticsPipelineStages.PrepareWrite<br/>static helper；L87<br/>繞過 PrepareWrite stage"]
    loop --> b3
    b4["IStatForeignStudentStatisticsPersistence.Commit<br/>interface port；L92<br/>繞過 Commit stage"]
    loop --> b4
    loop --> traces[手動建立 StageTrace／outcome]
    subgraph unused[存在但公共入口未使用的 Seed definition]
        s0["ReadSource<br/>StatForeignStudentStatisticsReadSourceStage"]
        s1["Validate<br/>StatForeignStudentStatisticsValidateStage"]
        s2["ApplyBusinessRules<br/>StatForeignStudentStatisticsApplyBusinessRulesStage"]
        s3["ShapeTarget<br/>StatForeignStudentStatisticsShapeTargetStage"]
        s4["PrepareWrite<br/>StatForeignStudentStatisticsPrepareWriteStage"]
        s5["Commit<br/>StatForeignStudentStatisticsCommitStage"]
        s6["ProjectResult<br/>StatForeignStudentStatisticsProjectResultStage"]
        s0 -.binding order.-> s1 -.binding order.-> s2 -.binding order.-> s3 -.binding order.-> s4 -.binding order.-> s5 -.binding order.-> s6
    end
    classDef bypass fill:#fce8e6,stroke:#c5221f;
    classDef unused fill:#f1f3f4,stroke:#80868b,stroke-dasharray:5 5;
    class entry,loop,traces,b0,b1,b2,b3,b4 bypass;
    class s0,s1,s2,s3,s4,s5,s6 unused;
```

## 會計 CashFlows：對照路徑

實線為 source-level resolved call，虛線為 definition binding / Seed 契約 dispatch。這個對照證明 checker 能區分 delegation 與 helper 旁路，並非完整業務驗收。

```mermaid
flowchart TD
    entry["CashFlowsImporter.Import"]
    p0["CashFlowsSeedPipeline.Import"]
    entry -->|resolved call L27| p0
    p1["TrackedPipelineExecutor.Execute"]
    p0 -->|resolved call L30| p1
    subgraph configured[Roslyn 取得的 definition bindings；不是一般直接方法呼叫]
        s0["ReadSource<br/>ReadSourceStage"]
        s1["Validate<br/>ValidateStage"]
        s2["ApplyBusinessRules<br/>ApplyBusinessRulesStage"]
        s3["ShapeTarget<br/>ShapeTargetStage"]
        s4["PrepareWrite<br/>PrepareWriteStage"]
        s5["Commit<br/>CommitStage"]
        s6["ProjectResult<br/>ProjectResultStage"]
        s0 -.binding order.-> s1 -.binding order.-> s2 -.binding order.-> s3 -.binding order.-> s4 -.binding order.-> s5 -.binding order.-> s6
    end
    p1 -.由 Seed 依 definition dispatch.-> s0
    h1["HeaderMapBuilder.Build<br/>static helper，由 stage 呼叫"]
    s1 -->|resolved call L51| h1
    h2["CashFlowsValueParser.InferDataSource<br/>static helper，由 stage 呼叫"]
    s2 -->|resolved call L77| h2
    classDef seed fill:#e6f4ea,stroke:#188038;
    class p1 seed;
```
