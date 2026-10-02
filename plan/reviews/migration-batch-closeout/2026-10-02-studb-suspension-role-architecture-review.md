# 學基庫休學：實作後 architecture／tool gate

日期：2026-10-02。判定：**PASS**。無未解阻擋 finding；可進入 full green 與 DB acceptance。本文件不簽 final acceptance，也不將正式 reference NOT_RUN 升格。

基準為 contract 0.3.0／CHANGELOG 1.103.0、narrative、role QA packet，以及 [填充前 Design／QA PASS](2026-10-02-studb-suspension-role-design-review.md)。HEAD `454b2495ad54d00fec99cf6ef7ec16a028b70cf8` 加本輪未提交變更；runtime diff 僅 `StudbSuspensionPipelineStages.cs` 與 `SqlStudbSuspensionPersistence.cs`。已讀完整兩檔、importer、Seed definition／DI、Support／error mapper、Command、readonly QueryService、DataTable、production schema與既有 transaction／sequence implementation。

## 語意工具證據

Fresh raw graph：`/tmp/student-studb-suspension-role-20261002/after-execution-raw.json`；role projection：同目錄 `after-role-facts.json`；canonical slice projection：`src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-suspension/after-architecture-facts.json`。

已獨立執行唯讀 JSON／hash／symbol assertions，確認：

- Roslyn 5.0.0.0，IInvocationOperation／IObjectCreationOperation／IMethodReferenceOperation；三 project semantic compilation 0 errors，diagnostics 空。IP.Report.Domain7、CLI465、Contracts38 Compile files。
- raw graph SHA256 `693c882418e0e1e3b3d3512cf3f115151b499c7c7d7814e06b6e56350e812317` 與两 projection 記錄 exact；canonical slice 與 full projection 中本 pipeline exact。
- 現行 Stages SHA256 `9948404122734ae6408c8943618fc4d75208c8b66d9c14b6a34c46a46345d1ac` 與 projection exact，並逐檔對照 current diff／fresh source locations。
- 全37 pipelines／259 bindings，其中學生26／182、會計11／77；學生 queryInPureRules0、shapeCallsValueParser0。四個既有 wrapper 為 College、department／system／university registration，已核准的合法1:1模式，不因計數造新 DTO copy；本休學不是 wrapper finding。
- 本 pipeline 七個 stageBinding 有相同 `StudbSuspensionSeedPipeline.Definition`，順序與相鄰 input／output 均 exact。Importer.Import 的 resolved call 指向 Seed.Import；Seed.Import 的 executor call 明確傳入該 Definition。

Tool 未把 method group 或 deferred lambda 當作已執行效果。interface dispatch 以 Command concrete composition、DI registration、直接閱讀實作與 focused integration 的 fail-stop 證據補核；没有影響本次結論的未解析路徑。

## 預期與實際圖

下圖為填充前核准的預期設計；public command 只完成 grammar／provider composition，Seed 擁有 stage 順序及失敗停止。

```mermaid
flowchart LR
  C[Command] --> I[Importer]
  I --> E[Seed executor及指定Definition]
  E --> R[ReadSource: normalized workbook及year metadata]
  R --> V[Validate: headers rows positions]
  V --> A[Apply: positive year及原八counts與readonly keys]
  A --> S[Shape: 1比1 flatten及三keys容量]
  S --> P[Prepare: 單plan及技術projection]
  P --> K[Commit: persistence port]
  K --> O[ProjectResult]
```

下圖為 raw graph 加 concrete wiring／code review 確認的實際節點；虛線表示 definition 或 delegate／interface binding，不是額外执行入口。

```mermaid
flowchart LR
  C[StudbSuspensionCommand.Run] --> I[StudbSuspensionImporter.Import]
  I --> E[StudbSuspensionSeedPipeline.Import]
  D[StudbSuspensionSeedPipeline.Definition] -.傳入.-> E
  E -.七個typed stages.-> R[ReadSource]
  R --> V[Validate]
  V --> A[ApplyBusinessRules]
  A --> S[ShapeTarget]
  S --> P[PrepareWrite]
  P --> K[Commit]
  K --> O[ProjectResult]
  A --> Y[private ValidateAcademicYear]
  A --> N[原local Count]
  A -.既有readonly ports.-> Q[University resolver及HEIP QueryService]
  S --> L[private EnsureLength]
  K -.既有persistence port.-> SQL[SqlStudbSuspensionPersistence]
  SQL --> SEQ[既有SEQ_RPT同transaction]
  SQL -.Select委派由DataTable枚舉.-> H[private ReportSequence]
  SQL --> T[完整DataTable.Create]
  T --> B[BulkInsert]
  B --> TX[transaction Commit]
```

差異對照圖標記本輪與原實作的核准修正，其他邊界維持：

```mermaid
flowchart LR
  OV[原Validate含positive year] --> NV[Validate只結構]
  NV --> AR[Apply首先private year]
  OS[原Shape直接1比1flatten] --> NS[Shape增加三個12字容量後原flatten]
  OK[原Int32 hex再减1] --> NK[private wide hex减1及checked Int32非負]
  NK --> BT[原完整DataTable before Bulk及原transaction]
```

## 職責、必要性與差異判定

| Symbol／location | 實際行為與基準比對 | 判定 |
| --- | --- | --- |
| Validate.Execute，Stages:31 | 原 headers／rows／positions 沒有擴充，移除正值 year business invariant。原 structural errors 與 required-cell validation 保留。 | 符合核准設計 |
| Apply.Execute／ValidateAcademicYear，Stages:59／81 | 第一個 private 檢查在 counts 與兩 lookup 前，保原 InvalidYear、message、null row、Year。typed mixed errors 的結構優先差異已明載。CLI 原 positive `--year` before-read grammar 沒有修改。 | 符合核准設計 |
| Apply local Count／Query，Stages:64／70／71／74 | 原 signed Int32、NumberStyles.Integer／CurrentCulture strict解析、counts-before-query、school碼解析、university-required、HEIP Trim／missing empty／unavailable fail保持。Read-only Dapper exact-name parameter／unordered TOP1／no ACTIVE 保持。 | 無漂移 |
| Shape.Execute／EnsureLength，Stages:101／111 | 三key各12 UTF-16容量後，八具名counts與source school-degree粒度逐列 flatten，不 aggregate、subtotal rewrite、DTO copy、NFKC或truncate。FieldTooLong保row／field並在Prepare前停。 | 符合核准設計 |
| Prepare.Execute，Stages:122 | 原plan／order／audit／batch-local placeholder，沒有new business mapping。 | 無漂移 |
| SqlPersistence.ReportSequence，SqlPersistence:35 | allocated hex先轉wide，再checked减1／非負／checked Int32。僅adapter消費既有SEQ_RPT key，無新增allocator或MAX repair。 | 符合核准設計 |
| SqlPersistence.Commit，SqlPersistence:31 | Select是deferred；DataTable.Create逐列枚舉完畢才返回BulkInsert參數。晚列overflow／容量失敗均先於首Bulk，context Dispose保持未completed rollback；sequence與Bulk同transaction。 | 無漂移 |

新 private year／capacity／sequence helpers 各只服務對應既有角色，必要性可追溯Design／QA；原 local Count 保留、shared HEIP port仍有休學／退學兩個callers，沒有額外公共business入口或旁路。既有 IStage 委派經 SeedStageExecution 映射 errors，成功後才記trace；integration驗year與晚列Shape failure不進Prepare／Commit，trace只是執行結果投影。

Persistence model仍17欄與production欄名／型別／nullability／order對齊，DataTable的三keyMaxLength12及所有not-null不變。schema完整source-to-DB gate仍留給after acceptance；沒有新增legacy transient STATUS或其他欄位。

## Red、必要 build 與 focused 證據

已讀 canonical `compiled-red.json` 並直接解析兩份 TRX：Unit23＝11 assertion failures／12 controls；Integration4＝4 assertion failures／0 controls，共27＝15／12。所有失敗Output Message均為Assert.*，TRX errors／notExecuted／aborted皆0；不是compiler failure。相應新 role／query／integration draft與原year test調整均先於runtime fill。

已比對測試執行鏡像 `/tmp/ipweb-foreign-conformance-validation` 的兩runtime與四個相關test files和current workspace byte-exact，避免僅讀到另一套實作的green。`focused-green.log` 明確為Unit40／Integration7／Functional4 PASS；同一filter在Analyzer／Architecture assemblies沒有匹配case，**不計為這兩種測試已通過**。完整analyzer／architecture tests仍須full suite。

`essential-build.log` 為62既有warnings／0errors，如實保留warning，不宣稱零warning。必要build／focused執行證據用於語意解析與角色控制，不代表full green完成。reviewer本輪未重跑full suite、未執行DB mutation或自行填充runtime；另執行`git diff --check`通過。

## 後續 gate 與限制

此PASS僅關閉本休學slice的實作後架構／工具gate。接續full CLI／Python／build，再做before-after全631 JSON／兩輪1262 DB、全部17欄／schema／probe／八數值桶／1893 source-only小計／SEQ、actual negative rollback完整hash與149schools／8HEIP完整rows及schema還原，最後獨立final review／selective stage／hooks／impl與progress commits。

Reference仍為既有授權simulated；formal HEIP／school SQL acceptance **NOT_RUN**，正式資料需新隔離庫同source與actuallookup重播。Linux全legacybuild／test未跑。會計當前11／77是current control，不能推論主線歷史baseline已有11；其他25pipeline的簽核仍引用各自既有review。本次不把圖的節點數或合法wrapper計數當成全體資料驗收完成。

2026-10-02 全體收斂分類訂正：以上「會計11／77」依raw實際namespaces為Accounting10／70＋School.TeacherTeachingRatio1／7（非學生合計11／77）。學生26／182、37／259總數及所有簽核不變；目前精確分類與主線會計接線比對見final-role-facts.json。
