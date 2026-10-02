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

實線是 resolved call；灰色區是有定義但未接上公共入口的七階段。本 snapshot 的 importer 已委派 Seed，角色行為修正見 conformance-checks.json 與 slice architecture-review.md。箭頭分支表示呼叫關係，不表示同時執行。

```mermaid
flowchart TD
    entry["StatForeignStudentStatisticsImporter.Import"]
    p0["StatForeignStudentStatisticsSeedPipeline.Import"]
    entry -->|resolved call L32| p0
    p1["TrackedPipelineExecutor.Execute"]
    p0 -->|resolved call L32| p1
    subgraph configured[Roslyn 取得的 definition bindings；不是一般直接方法呼叫]
        s0["ReadSource<br/>StatForeignStudentStatisticsReadSourceStage"]
        s1["Validate<br/>StatForeignStudentStatisticsValidateStage"]
        s2["ApplyBusinessRules<br/>StatForeignStudentStatisticsApplyBusinessRulesStage"]
        s3["ShapeTarget<br/>StatForeignStudentStatisticsShapeTargetStage"]
        s4["PrepareWrite<br/>StatForeignStudentStatisticsPrepareWriteStage"]
        s5["Commit<br/>StatForeignStudentStatisticsCommitStage"]
        s6["ProjectResult<br/>StatForeignStudentStatisticsProjectResultStage"]
        s0 -.binding order.-> s1 -.binding order.-> s2 -.binding order.-> s3 -.binding order.-> s4 -.binding order.-> s5 -.binding order.-> s6
    end
    p1 -.由 Seed 依 definition dispatch.-> s0
    classDef seed fill:#e6f4ea,stroke:#188038;
    class p1 seed;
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
