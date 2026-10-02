# 助學金七階段架構驗收

2026-10-01，實際Roslyn API解析符號／呼叫，三個production project編譯診斷0。與main會計11條pipeline固定snapshot對照。學生分支33條definitions、231角色綁定、33個Seed executor公共入口，編排旁路0；這不表示其他32個slice已重新驗證stage職責。

預期設計（contract先行）：

```mermaid
flowchart LR
    request --> ReadSource --> Validate --> ApplyBusinessRules --> ShapeTarget --> PrepareWrite --> Commit --> ProjectResult
    ApplyBusinessRules -. readonly DTO .-> QueryService
    Commit -. one call .-> PersistencePort
```

實際Roslyn節點與binding（虛線dispatch依据Seed契約，methodgroup不是已執行證據）：

```mermaid
flowchart TD
    entry["SirdAssistancesForStudentImporter.Import"]
    p0["SirdAssistancesForStudentSeedPipeline.Import"]
    entry -->|resolved call L11| p0
    p1["TrackedPipelineExecutor.Execute"]
    p0 -->|resolved call L34| p1
    subgraph configured[Roslyn 取得的 definition bindings；不是一般直接方法呼叫]
        s0["ReadSource<br/>SirdAssistancesForStudentReadSourceStage"]
        s1["Validate<br/>SirdAssistancesForStudentValidateStage"]
        s2["ApplyBusinessRules<br/>SirdAssistancesForStudentApplyBusinessRulesStage"]
        s3["ShapeTarget<br/>SirdAssistancesForStudentShapeTargetStage"]
        s4["PrepareWrite<br/>SirdAssistancesForStudentPrepareWriteStage"]
        s5["Commit<br/>SirdAssistancesForStudentCommitStage"]
        s6["ProjectResult<br/>SirdAssistancesForStudentProjectResultStage"]
        s0 -.binding order.-> s1 -.binding order.-> s2 -.binding order.-> s3 -.binding order.-> s4 -.binding order.-> s5 -.binding order.-> s6
    end
    p1 -.由 Seed 依 definition dispatch.-> s0
    h2["UniversityCode.FromText<br/>static helper，由 stage 呼叫"]
    s2 -->|resolved call L96| h2
    classDef seed fill:#e6f4ea,stroke:#188038;
    class p1 seed;
```

Apply保留303來源物件，Shape展開606男女列，Prepare一份plan，Commit一次呼叫port。ReadSource沿用現有flat OpenXml reader；查詢在QueryService／DTO，stage不直接Dapper。新的泛型資料型別與七個role實作沿用原Seed可組合設計。內部trace/error adapter只轉接Seed錯誤及紀錄，不執行跨role業務；DataTable schema factory是現有persistence邊界模式。無額外runtime／跨role public business helper。

[機器事實](architecture-facts-2026-10-01.json)。可重跑既有collect.py與ExecutionScanner，再執行本packet verify-architecture.py。

| 差異面向 | 判定 |
| --- | --- |
| 七角色順序／泛型相鄰型別／Seed executor definition | PASS，與預期一致 |
| Apply來源粒度／Shape展開／Prepare一plan／Commit單次 | PASS，Roslyn及runtime tests／fullacceptance交叉驗證 |
| 擴充必要性／介面／Pure Effect／依賴方向 | PASS，採原Seed泛型與port可行解，无额外編排或未核准業務helper |
| main會計11條對照snapshot | PASS編排；固定snapshot只作control，不宣稱本輪驗收main業務 |
| 未解決架構漂移 | 無；其他slice全域職責review仍在backlog |
