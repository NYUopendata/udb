# PrivateCapitalExpenditure 架構符合性

基準 `bd19bf1312495aae3655747703a0172728c7e585`；使用者核准財2-8 草案，import／persistence 2.0 與獨立 contract／QA PASS 先於 compiled red。實作後 fresh Roslyn 與獨立 capital_review 架構 gate PASS，先於完整 green 及 after acceptance。此判定不代表執行期或資料驗收完成。

## 預期

```mermaid
flowchart LR
 I[Importer] --> E[既有 Seed 七階段 definition]
 E --> R[Effect Rules 每來源一個 business record 與 readonly lookup]
 R --> S[Pure Shape N 到 7N]
 S --> P[Prepare 既有 technical plan]
 P --> C[Commit port]
 C --> A[SQL adapter 同交易 allocated key 減一並檢查]
 A --> D[完整 constrained DataTable] --> B[Bulk 後 Commit]
```

Rules 保持整列 required→normalize→lookup→year→七金額解析順序；每列首個 exception 的全部 issues 按來源序收集。Shape 不查詢、不解析、不捨入，立即 materialize 七類 rows。TOTAL 原值與 LIBEARY token 不變。

Seed 七 bindings 與 executor definition 保持不變。SQL 私有 key projection 僅承擔核准的技術配號責任，不新增 public 入口或 shared helper。SQL 在完整 DataTable materialize 後才 bulk。XLSX DTO、來源 business record 與 persistence model 分離。

## 分析限制

Semantic call graph 不證明實際執行次數。Shape lambda 的 deferred 路徑由 ToArray、來源審查與測試補證；interface dispatch、交易 rollback 與來源 parity 須另行審查／驗收。CLR decimal 不證明 SQL precision/scale。

## 實際與差異

```mermaid
flowchart LR
 BR[Before Rules target constructor 在七類迴圈] --> AR[After Rules 一個 business constructor]
 AR --> M[七個具名 decimal]
 M --> SH[Shape 七個 target constructor call-sites]
 SH -. deferred lambda .-> TA[ToArray 完整 materialization]
 SQL[Before SQL batch-local index] --> KEY[After allocated key checked subtraction]
 SC[Before 寬鬆 DataTable] --> CS[After 十四欄 NOT NULL 與九字串長度]
```

Fresh MSBuild inputs 重建三個 semantic compilation，before／after 均零 errors。`architecture-facts.json` 保留七 bindings、executor Definition、constructor calls 與 graph hashes。Rules 原有一個 target constructor call-site（每來源七次）移為 Shape 七個 call-sites，不將靜態邊數當執行次數。Rules 改用一個來源 business constructor；無 caller 的 expansion spec 與 raw-field switch 移除。Parser／lookup／Seed definition 未修改。

重現工具：`plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-architecture.py`。掃描來自既有 `reproduce/collect.py` 及 `execution-roslyn/ExecutionScanner.csproj`，未修改工具。
