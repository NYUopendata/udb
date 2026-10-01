# 七階段架構驗收

本slice9checksPASS；實際MSBuildCompile inputs＋Roslyn無error，main固定5721e860781df84e69cd148a3e68ab864658c24d。source哈希見architecture-facts。

```mermaid
flowchart LR
  CMD[Command composition] --> I[Importer]
  I --> S[既有 SeedPipeline]
  S --> R[ReadSource Effect
workbook＋YEAR metadata]
  R --> V[Validate Pure
headers／year]
  V --> B[ApplyBusinessRules Effect
strict8counts／lookup ruled DTO]
  B --> T[ShapeTarget Pure
一對一 flat target]
  T --> P[PrepareWrite Pure
單一plan]
  P --> C[Commit Effect
既有SEQ＋Bulk同交易]
  C --> O[ProjectResult Pure]
  B --> Q[QueryService readonlyDTO]
  Q --> DB[(SYS_HEIP_EDU_SYSTEM／University)]
  C --> SQL[(MSSQL或JSON artifact)]
```

與預期一致：importer僅Seed委派，Apply不建target、Shape不parse；stage無Dapper，education查詢parameterized exactname、unsorted、noACTIVE。SourceYEAR113meta、strictcount、sequencecontinuity偏差均先contract/QA裁定；使用既有genericstages/interfaces與sequenceport，無額外engine／public業務helper。模擬只有驗收seed配置，不侵入runtime。

Readonly sourcewrapper、ruled Counts與flattarget循角色交接，非把所有階段移到helper再接空stage。九technicalchecks不取代人工legacy/code review，35條Seed接線PASS不代表其他舊報表業務role全部重審完成。
