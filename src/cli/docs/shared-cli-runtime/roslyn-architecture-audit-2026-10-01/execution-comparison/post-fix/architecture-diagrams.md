# 修正後：境外學生已接回七階段 Seed

前三個角色透過泛型 worksheet 集合承載多表，後續形成一份 plan 並提交一次。實線為解析到的方法呼叫，虛線為 definition binding 與 Seed dispatch。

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
    h4["StatForeignStudentStatisticsPipelineStages.PrepareWrite<br/>static helper，由 stage 呼叫"]
    s4 -->|resolved call L860| h4
    classDef seed fill:#e6f4ea,stroke:#188038;
    class p1 seed;
```
