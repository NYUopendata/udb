# FinancialSituation SH01 架構符合性

基準 `a239d45fd`。import／persistence 2.0與獨立contract/QA gate先於red及implementation。使用者裁定保留現行業務行為，只重整Rules／Shape。

## 預期圖

```mermaid
flowchart LR
 I[Importer] --> E[既有Seed definition七階段]
 E --> V[Validate header與profile]
 V --> R[Effect Rules解析與lookup 每來源一business record]
 R --> S[Pure Shape按七類展開]
 S --> P[既有Prepare]
 P --> C[既有Commit port與adapter]
```

來源business row使用六個具名nullable integer、trace presence及文字。來源DTO、business row、target row與persistence model各自分離。Rules保留兩profile的required順序、lookup時機、count parser／mismatch與錯誤累積；Shape無外部依賴，只展開並立即materialize。SQL與Seed未變。

## 實際與差異圖

```mermaid
flowchart LR
 BR[Before Rules直接建target rows] --> AR[After兩profile各一business constructor]
 AR --> SH[Shape六個AddCount呼叫]
 SH --> T[nullable有值才建target]
 AR --> TR[HasTrace才建TRACE]
 T --> A[ToArray立即收斂]
 TR --> A
 BS[Before Shape包裝] --> A
```

Fresh before/after MSBuild semantic compilation均無errors，七bindings及executor Definition不變。Rules不再建target row，Shape兩個constructor call-site（具名計數共用local AddCount與TRACE）。local function為Shape私有實作細節，六個呼叫由Roslyn解析，未新增public helper或替代pipeline。

公共trace變更為Rules N→N、Shape N→M，最後prepared仍M。private counts採field enum解讀標籤，business record不含Situation target token。

## 限制

Static call graph不代表執行次數或實際資料等價；案例與三來源replay另驗。既有DataTable schema enforcement與SQL LOG日期投影問題不在此角色修改範圍，完整SOP gate不可用架構PASS替代。

事實與工具：`architecture-facts.json`、`plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-architecture.py`。完整graph與MSBuild inputs保留`/tmp/udb-financial-*`。
