# 七階段預期與實際

九Roslyn checks PASS、無semanticerror，sourcehash／main固定5721e...见facts。預期七role與實際directgenericbindings一致；無額外編排器、public業務helper、degreequery。

```mermaid
flowchart LR
  I[Importer] --> Seed[既有Seed]
  Seed --> R[ReadSource Effect
Workbook＋Year114]
  R --> V[Validate Pure
結構／年份]
  V --> B[ApplyBusinessRules Effect
legacyconverter／校lookup／8program schoolDTO]
  B --> T[ShapeTarget Pure
每校八flatrows含零]
  T --> P[PrepareWrite Pure
單一plan／auditdefaults]
  P --> C[Commit Effect
既有SEQ＋Bulk同transaction]
  C --> O[ProjectResult Pure]
  B --> Q[既有University QueryService]
  C --> DB[(JSON或MSSQL)]
```

實際roletypes及reachableconstruct/call檢查：Apply造ProgramCount而不造target、Shape造target不parse、不degreequery，stages無Dapper，importer只委派Seed。37path接線0flag不是其他報表完整業務role驗收替代。Conditionalgate apply/skip見reverse；無新sharedruntime設計變更。
