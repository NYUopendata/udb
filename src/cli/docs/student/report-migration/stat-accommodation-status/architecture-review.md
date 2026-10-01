# 七階段架構檢查

2026-10-01；本slice verdict PASS；語意模型MSBuild實際Compile inputs，Roslyn metadata見architecture-facts。學生34個importer均找到Seed路徑／238bindings，主線固定5721e860781df84e69cd148a3e68ab864658c24d為11／77。全域數量不代表其他slice逐stage業務職責皆已驗收。

```mermaid
flowchart LR
  CLI[Command composition] --> I[Importer]
  I --> S[SeedPipeline 既有七角色泛型]
  S --> R[ReadSource Effect\n校8/9 source profiles]
  R --> V[Validate Pure\nheaders/period/grade]
  V --> B[ApplyBusinessRules Effect\n數字/readonly lookup DTO]
  B --> T[ShapeTarget Pure\n每來源一列]
  T --> P[PrepareWrite Pure\n單一combined plan]
  P --> C[Commit Effect\n一個transaction port]
  C --> O[ProjectResult Pure\n結果與trace]
  B --> Q[QueryService]
  Q --> D[(reference DB)]
  C --> J[JSON artifact]
  C --> M[(MSSQL target)]
```

預期與實際一致：多profile組合在ReadSource/typedbatch中、一次Seed執行、一次plan／Commit；不由importer直接呼叫stage。Apply建ruled DTO、Shape建target；數字只在Apply解析。Validate/Shape/Prepare沒有Dapper；QueryService讀取readonlyDTO，未加mock分支或排序／ACTIVE政策。正式與模擬reference只差驗收庫seed，沒有新增public業務helper／dispatcher。

首次Shape使用延遲投影constructor，technicalguard的nondeferred可達圖看不到constructor；改成明確逐列構造的等價實作，freshRoslyn後10checks全PASS，再跑完整green。guard限制保留，未把檢查條件放寬為假PASS。

DataTable是現有persistence schema adapter模式；內部stage parsing是private helper，沒有跨職責公開繞路。必要的查詢／persistence ports由contract明載；未宣稱public/static一律違規。
