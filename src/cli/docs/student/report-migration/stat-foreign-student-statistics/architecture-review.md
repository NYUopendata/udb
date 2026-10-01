# 境外學生：架構修正後審查

- 日期：2026-10-01；SOP 1.17.0、Seed SOP 1.3.0、slice contract 0.4.0。
- 範圍：目前工作目錄的 runtime 修正、Roslyn 符號與呼叫、角色職責及測試。基於既有七階段設計修復，未變更角色分工規範。
- **目前 architecture gate：PASS（本報表與三項已知漂移範圍）**。歷史 DB acceptance 保留；本輪隔離 MSSQL 完整重播與三方逐列／數值 parity 通過，見 acceptance-evidence.md。

| 原缺口 | 修正與證據 | 判定 |
| --- | --- | --- |
| AR01 跨角色公開 helper | 移除 PipelineStages 與無 caller 的 BuildOutcome。Validate／PrepareWrite 由對應 stage 擁有；每個 stage 保留一個 public Execute 與既有 Seed 介面接線。 | RESOLVED |
| AR02 展開責任漂移 | ApplyBusinessRules 只產出每列一個已解析、查詢及檢核的 typed intermediate；ShapeTarget 私有方法展開目標列。三形式 1→15／8／10；多表 Apply 3→3、Shape 3→33、單次 Commit。 | RESOLVED |
| AR03 查詢邊界漂移 | QueryService + Dapper 回傳唯讀 ReportMasterKeyDto；resolver 僅處理 key／業務錯誤。搬移前後 SQL 條件與排序相同。 | RESOLVED |

新增的 ruled row／counts／common values 是既有泛型 stage 的資料載體，QueryService 是既定查詢模式的具體實作；它們不另建 executor 或跨角色行為入口。本次不以 static／public 本身判錯。

[Roslyn 可互動比較](../../../shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/comparison.html)、[技術 guard](../../../shared-cli-runtime/roslyn-architecture-audit-2026-10-01/execution-comparison/conformance-fix/conformance-checks.json)、[事實摘要](architecture-review-facts.json) 提供接線、符號、來源 checksum 與逐項結果。學生 32／32、主線會計 11／11 入口可追到 Seed，43 份 definition 的七角色順序與泛型轉換相符；主線會計沿用先前唯讀 snapshot，未修改。

```mermaid
flowchart LR
  I[Importer] --> S[Seed Executor：七角色]
  S -.definition dispatch.-> V[Validate：表頭與表型]
  V --> A[ApplyBusinessRules：解析／keys／算術檢核]
  Q[QueryService + Dapper] --> D[唯讀 DTO]
  D -.resolver 介面接線.-> A
  A --> R[typed ruled rows：每來源列一物件]
  R --> T[ShapeTarget：15／8／10 列展開]
  T --> P[PrepareWrite：全表一份 plan]
  P --> C[Commit：一次提交]
  C --> O[ProjectResult]
  classDef pass fill:#e8f5e9,stroke:#2e7d32;
  class I,S,V,A,Q,D,R,T,P,C,O pass;
```

箭頭按角色聚合，介面／definition 虛線是接線證據，並非完整路徑敏感執行證明。結果只適用本次檢查範圍，不代表其他報表角色責任已全面審核。測試使用乾淨 CLI source copy 排除私人 appsettings.local.json；原始設定未變動。

CLI **561／561**（包含 22 個境外生單元案例及 9 個 importer 案例）、建置及空資料 probe 通過。舊實作先由三個角色粒度測試取得 red，再完成修正與 green。

## 歷史 FAIL 審查（修正前 snapshot）

以下紀錄與 public-helper-bypass-probe.json 描述 d4c6c2a 修正後、此次三項修正前的程式。其 FAIL 與來源行號僅屬歷史，已由上述結果關閉。

# 境外學生：修訂 SOP 架構符合性審查

- 日期：2026-10-01
- 判定：**FAIL；編排旁路已修正，完整架構符合性尚未通過。**
- 審查快照：`6d1654014`；相關 production source 與修正 commit `d4c6c2a9e7796393407c04cbcd91c28515fe8394` 相同。
- 基準：[共用 SOP 1.17.0 架構 gate](../../../shared-workbook-normalization/migration-sop.md#實作後架構掃描與設計符合性-gate)、[Seed SOP 1.3.0 Step 5a](../../../shared-cli-runtime/infrastructure-seed-pipeline-migration-sop.md#step-5a---post-implementation-architecture-scan-and-conformance-review)、[slice contract 0.3.0](../../../contracts/student-stat-foreign-student-statistics.contract.yaml)、[pipeline narrative](../../../contracts/narratives/student-stat-foreign-student-statistics.md#pipeline-bindings)。
- 範圍：重新執行 Roslyn method / operation graph extraction，加上 contract／source review；本輪只更新流程與審查證據，未修改 runtime。

## 符合項與未通過項

| 項目 | 判定 | 證據與意義 |
| --- | --- | --- |
| Importer 委派 Seed | PASS | 公共 `Import` 只呼叫對應 pipeline，取得 Seed executor 路徑，無 importer helper／commit／manual trace 旁路。 |
| 七角色與泛型接線 | PASS | 七角色順序、相鄰 input/output 與 executor definition 相符；ReadSource／Validate 以 worksheet 集合承接多 sheet，符合既有泛型能力。 |
| 同表、多形式、單一寫入邊界 | PASS（編排範圍） | 三種形式合併一份 plan；Commit stage 是既定提交角色。先前回歸已驗證三筆 source 展成 33 筆、一次 mock commit。 |
| Effect 聲明 | PASS（聲明範圍） | ApplyBusinessRules 已標 Effect，符合 resolver 可查資料庫的實際效果；這不代表查詢邊界也符合。 |
| 額外 helper 執行入口 | **AR01／FAIL** | 四個 public 方法涵蓋多個 role，其中 BuildOutcome 無 source caller；其餘可跳過 stage 的檢查或錯誤映射。未見此公開入口擴充的必要性與設計 review 依據。 |
| stage 職責 | **AR02／FAIL** | Narrative 指定 ShapeTarget 負責 15／8／10 列展開；實際展開在 ApplyBusinessRules，ShapeTarget 只包裝既有 rows。 |
| QueryService 邊界 | **AR03／FAIL** | RptMst resolver 直接 Dapper 查 SQL，沒有既定 QueryService／readonly DTO 查詢邊界；大學 resolver 則有使用 QueryService。 |

## AR01：未交代必要性的額外行為入口

[StatForeignStudentStatisticsPipelineStages.cs](../../../../src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsPipelineStages.cs) 的 public static class 同時公開：

| 方法 | 宣告位置 | Roslyn source callers |
| --- | ---: | --- |
| ValidateSource | L24 | ValidateStage 的 ValidateSheet（呼叫 L753） |
| ApplyBusinessRules | L32 | ApplyBusinessRulesStage 的 ApplySheetRules（呼叫 L804） |
| PrepareWrite | L64 | PrepareWriteStage.Execute（呼叫 L860） |
| BuildOutcome | L107 | 目前 production source graph 未找到；測試文字搜尋也無 caller |

判錯依據不是 static 或 public 本身：此類別公開多角色的替代執行入口，沒有對應 stage contract／效果標記。直接呼叫 ValidateSource 不會經過 ValidateSheet 的空資料檢查；直接呼叫 ApplyBusinessRules 不會經過 stage 的 AccountingImportException 映射；BuildOutcome 與 ProjectResult 的投影實作並存。

目前 importer 已不再呼叫它們，因此「當前入口旁路」已關閉；但這些公開入口仍存在。IPAC013 只檢查帶 Stage 屬性的型別之 Execute invocation，不保護這些 helper 方法；新的 architecture test 也只禁止境外 importer 直接呼叫，未證明其他 client 無法繞過。

重新核對時以外部暫存 .NET client 直接呼叫這組公開 API，取得 [公開 helper 路徑探測](public-helper-bypass-probe.json)：

| 相同輸入：有效畢業表頭、零資料列 | 結果 |
| --- | --- |
| ValidateStage.Execute | 拒絕，MissingDataRows |
| ValidateSource → ApplyBusinessRules → PrepareWrite → BuildOutcome | Success=true、PreparedRows=0、StageTraces=0、Persistence=null |

此探測只使用記憶體 DTO，沒有 workbook／DB IO，沒有呼叫 Commit。它驗證另一個 client 可以利用公開 helper API 跳過既定驗證與結果邊界，不表示目前 CLI importer 仍在走這條路。現有 importer 旁路修正的結論保持不變。

既有 Seed stage、泛型及介面可以承接此報表，不需要這個跨 role 的公開類別才能完成。可將行為收斂到所屬 stage／既有設計允許的物件；private 只是其中一種選擇。若要保留可對外使用的抽象，需先說明消費者、重用需求、邊界及既有設計的不足，完成設計 review，而非以「目前從 stage 內呼叫」代替必要性。

此判定為「repository 與本次 review 未見核准依據」，不推論作者意圖，不聲稱外部從未 review。共享 Seed error／trace support 有既有 adoption pattern；不能因為它使用 static 就一併判錯。不同報表的具體 DTO／stage 亦可由泛型設計容納。

## AR02：列展開越過契約指定的角色

[Pipeline narrative](../../../contracts/narratives/student-stat-foreign-student-statistics.md#pipeline-bindings) L74～75 將 key resolution、parsing、算術檢查交給 ApplyBusinessRules，將 15／8／10 的目標列展開交給 ShapeTarget。

實際呼叫鏈是：

`ApplyBusinessRulesStage.Execute -> ApplySheetRules -> public helper ApplyBusinessRules -> ExpandRows -> 三種 Expand* 方法`。

helper L44～46 已建立 raw row 並展開 target-grain rows；ShapeTargetStage.Execute L839～840 只把同一組 rows 放進 Batch。七個節點存在及 typed transition 相符，仍沒有忠實承載 narrative 的職責。

既有泛型 output 可以攜帶解析／規則檢查完成的中間物件，再由 ShapeTarget 處理 profile-specific expansion。這不需要新增第八角色。Source profile 判定仍可在 ShapeTarget 之前完成，與共用 SOP 的 dispatch 要求並不衝突。

若認為展開應屬於 business rule，應提出有理由的角色分工變更，review 後更新 narrative／contract／tests。不得直接修改 narrative 來追認目前程式。單純使用 switch 不構成漂移，問題是實際行為與已宣告角色不符。

## AR03：報表主檔查詢未經既定 QueryService 邊界

[DapperStatForeignStudentStatisticsRptMstKeyResolver](../../../../src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsRptMstKeyResolvers.cs) L15～31 在 Resolve 內直接建立 connection 並執行 QuerySingleOrDefault。Command L205 確實建構此 resolver；stage 經介面與 Func binding 使用它，圖中不把 delegate binding 偽裝成直接執行 call。

本項依據是共用 SOP 明示的查詢／資料邊界，不依 class 命名判錯。Resolver 本身有介面，SQL 使用參數且回傳不可變 string；未發現 SQL injection，也不主張七階段禁止讀取。共用 SOP 的核心策略要求 DB read 透過 QueryService + Dapper，並在 business logic 使用前 materialize readonly DTO。大學 lookup 透過 DapperUniversityQueryService 回傳 UniversityKeyDto，報表主檔 lookup 沒有相同分離。

slice contract 列出 resolver call-site，narrative 也允許 ApplyBusinessRules 做 key resolution；這些並未授權免除共用 QueryService 邊界。Effect 標記已正確，但不能替代讀取、規則與 DTO 邊界。

可在既有 QueryService／readonly DTO 模式內分離 SQL read，由 resolver 消費其結果並保留查詢 predicate、來源 DB、錯誤碼及 row/field attribution。不需要新增 pipeline role，也不因本項要求推導出全 workbook 預載或批次查詢的新契約。若欲把 resolver 本身正式定義為查詢 adapter，需先提出設計變更與取捨。

## 設計追溯與現有證據的限制

- slice contract／narrative 仍為 0.3.0，日期 2026-06-10；test-design 還記錄 importer 1 case，與本次新增 9 個 importer 案例的實際測試面不同。後續修正需同步角色、必要 public API 變更、test packet 與 review reference。
- 先前 551/551 CLI 測試與空資料 probe 是編排修正的既有證據；本輪沒有 runtime 變更，因此未重跑全部測試，也未將其冒充本 gate 的 PASS。
- 既有 CLI_DONE／DB acceptance 是歷史驗收事實，本次不重算或刷新資料驗收。新架構 gate 為 FAIL，不能以舊完成標記宣告目前完整 closeout 通過。
- 本輪 Roslyn compilation 0 semantic errors，學生 32/32 入口可解析到 Seed，境外 importer 的舊編排規則無命中；但 AR01～03 為設計符合性審查結果，並非既有 analyzer diagnostics。
- 解析圖不含完整 path-sensitive CFG，也未全面解算 reflection／delegate dispatch。BuildOutcome 無 source caller 不代表所有外部 reflection 消費者均不存在；如保留它，需提出實際消費證據。

## 標記差異的架構圖

綠色表示本項符合，紅色表示尚未解決的設計差異，灰色表示目前 source 未發現使用的入口。此圖依角色聚合方法，不是完整 CFG。

```mermaid
flowchart LR
  subgraph expected[預期角色責任]
    E3[ApplyBusinessRules：解析／key／算術檢查] --> E4[ShapeTarget：15／8／10 列展開]
    EQ[QueryService + Dapper] --> ED[readonly DTO] --> E3
  end
  subgraph actual[實際：Seed 編排已接通]
    I[Importer] --> S[Seed Executor：七角色]
    S -.definition dispatch.-> A3[ApplyBusinessRules：已展開目標列]
    A3 --> A4[ShapeTarget：只包裝相同 rows]
    V[ValidateStage] --> H[公開 PipelineStages：跨 role 行為入口]
    A3 -->|經 ApplySheetRules| H
    P[PrepareWriteStage] --> H
    R[RptMst resolver：直接 Dapper SQL] -.介面／delegate binding.-> A3
    U[BuildOutcome：無 source caller]
  end
  classDef pass fill:#e8f5e9,stroke:#2e7d32;
  classDef fail fill:#ffebee,stroke:#c62828,stroke-width:2px;
  classDef unused fill:#eeeeee,stroke:#757575,stroke-dasharray:5 5;
  class E3,E4,EQ,ED,I,S pass;
  class A3,A4,H,R fail;
  class U unused;
```

## 後續處理與關閉條件

1. AR01：收斂多角色的替代入口，移除無用途的重複投影，或先提出必要性明確的設計變更；保留公共 stage API 時依 contract 處理相容性。
2. AR02：依既有契約回復 ShapeTarget 展開職責，或 review 角色分工變更；測試驗證三形式語意及單一 plan／commit。
3. AR03：回到既有 QueryService／DTO 邊界，或 review resolver-as-query-adapter 的設計變更；保持 legacy SQL predicate 與錯誤歸屬。
4. 在每項可觀察缺口修正前先補 red-first technical guards，更新必要契約／review 追溯；不要加入 blanket static/public 禁令。
5. 修正後重跑 Roslyn、架構符合性 review 與受影響測試；green／acceptance 若再改動角色或接線，回到架構 gate。

[Roslyn 事實摘要](architecture-review-facts.json) 保存 symbols、caller sites、bindings、source checksum、snapshot 與逐項判定。Gate 在 AR01～03 修正或核准變更完成前維持 FAIL。重新核對維持此結論，並加入 AR01 的獨立行為探測；沒有只因 static/public 而增加缺陷。本輪沒有代替使用者核准這些設計變更，也沒有自動重寫 contract 以消除差異。
