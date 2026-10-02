# 七階段 Seed：Roslyn 實際執行路徑與預期設計對照

日期：2026-10-01。此頁與同層圖為修正前快照。境外學生入口已修正，見 [修正後驗證與互動圖](post-fix/README.md)。

本比較以使用者的既定可組合七階段 Seed 設計與現有 migration SOP 為基準。重點是公共 importer 的實際呼叫路徑是否遵循設計，不以 class 存在、helper 是否 static 或 namespace 外觀代替判定。

**境外學生已確認逃出既定編排邊界：七階段定義存在，但公共入口沒有使用它，直接呼叫 stage 所使用的 helper 與 persistence，並自行製作 trace。**同一份空資料 fixture 在現有 Seed 會被 Validate 擋下，在公共 importer 卻回報成功並呼叫 mock commit。

## 架構圖與節點證據

- **[離線互動對照圖](comparison.html)**：可切換主線／學生共 43 個 importer，並點選節點查看 role binding、實際 input/output 與 source location。預設顯示境外學生旁路。
- **[Mermaid 架構圖](architecture-diagrams.md)**：預期七階段、境外學生實際路徑、會計 CashFlows 對照三張圖。
- [預期設計圖原始碼](expected.mmd)、[境外學生實際圖原始碼](foreign-actual.mmd)、[CashFlows 對照圖原始碼](cash-flows-control.mmd)。
- [全部 importer 比較 CSV](importer-comparison.csv)、[完整比較與判定 JSON](comparison.json)、[預期設計模型](expected-design.json)。
- [學生方法節點與呼叫圖](student-method-graph.json)、[主線方法節點與呼叫圖](main-method-graph.json)。
- [空資料行為探測](empty-source-probe.json)。

互動圖及 Mermaid 的左右／上下順序是架構與 role 對照視圖；並非 Roslyn CFG 的完整分支或迴圈展開圖。境外學生前三段位於 importer 的 sheet 迴圈內，後續合併與提交在迴圈外。Mermaid 中實線是解析到的方法呼叫；definition / dispatch 虛線與灰色區是設定及其可達狀態，不偽裝成直接方法呼叫。

## 比較結果

| Snapshot | Public importer | 七階段 definitions | Role bindings | 找到 Seed executor 路徑 | 本次編排規則命中的 importer |
| --- | ---: | ---: | ---: | ---: | ---: |
| 學生分支 `2945b262c2a20c737eae11c657aebc215022ca3d` | 32 | 32 | 224 | 31 | **1：境外學生** |
| 主線 `5721e860781df84e69cd148a3e68ab864658c24d` | 11 | 11 | 77 | 11 | 0 |

兩個快照的全部 definitions 都具備正確七 role 順序，且相鄰泛型 output / input 相符。42 個找到 executor 的公共入口，也已核對實際 `Execute(Definition, request)` 的 definition field argument 與該 pipeline 的 bindings 相符。

這說明 **definition 結構正確和公共入口忠實執行是兩個不同檢查**。31 / 32 並不代表另外 31 個已完成所有架構與業務驗收；本輪只檢查下列編排旁路，前份審查中的 Pure / Effect、共用 ownership、設定 gate 等問題仍存在。

## 境外學生的確切旁路

以下來源均在 [StatForeignStudentStatisticsImporter.cs](../../../../src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsImporter.cs)。方法 symbol 與 stage helper 的對應由 Roslyn 解析；不是以方法名稱相似做猜測。

| importer 實際呼叫 | 位置 | 原本應承載它的 stage | 確認的差異 |
| --- | ---: | --- | --- |
| `reader.Read(sheetRequest)` | L43 | `ReadSourceStage` | importer 自行讀取每張 sheet。 |
| `StatForeignStudentStatisticsPipelineStages.ValidateSource(source)` | L47 | `ValidateStage` | 直接進 helper，跳過 stage wrapper 的額外檢查。 |
| `StatForeignStudentStatisticsPipelineStages.ApplyBusinessRules(...)` | L50 | `ApplyBusinessRulesStage` | importer 直接執行規則並合併結果。 |
| `StatForeignStudentStatisticsPipelineStages.PrepareWrite(...)` | L87 | `PrepareWriteStage` | importer 直接建立 write plan。 |
| `persistence.Commit(writePlan, request)` | L92 | `CommitStage` | importer 自行啟動提交，不經 Seed Commit stage。 |

其中 L47、L50、L87 是 **三條 static helper 旁路**。另於 L84 直接建立 Batch、L95 建立成功 Outcome，承擔 ShapeTarget / ProjectResult 的資料工作；這兩點在互動圖標為直接 DTO 建立，不當成 stage invocation。

Importer 還在 L45、48、56、85、90、93、103 手動建立 StageTrace。這些是成功 trace 的 DTO，不是 Seed executor 的實際 step status。多 sheet 時 trace 可能超過七筆；本比較不以 trace 筆數本身判定漂移，而是判定其編排權威位於 importer，且沒有 Seed 執行路徑。

對應的 `StatForeignStudentStatisticsSeedPipeline` 有完整七角色，但在此公共入口的可解析呼叫路徑中不可達。以 source-level graph 未發現使用它，不等同聲稱所有可能的 reflection 外部呼叫都不存在。

## 繞過 static helper 的實際後果

[ValidateStage](../../../../src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsPipelineStages.cs) 的公共 Execute 除了呼叫 `ValidateSource`，還檢查 `Headers.Count` 與 `Rows.Count`。`ValidateSource` helper 本身主要建立 header map 與判定 sheet kind，沒有相同的 zero-data guard。

使用同一份有效 `學3-5` 表頭、零資料列 XLSX，以及 recording persistence / fake resolvers，取得：

| 路徑 | Success | 是否呼叫 mock commit | Issues |
| --- | --- | --- | --- |
| 真正的 public importer | **true** | **是** | 空 |
| 現有 internal Seed pipeline | **false** | **否** | `MissingDataRows` |

為比較既有兩條實作，探測程式以 reflection 呼叫 internal Seed；未改 production code、未連資料庫。這是驗證條件被跳過的確切行為證據；前份探測另外已確認缺檔與 persistence exception 在手動入口直接拋出。

## 本次審查規則

這些是分析工具的 audit rule id，不是現有 Roslyn analyzer 的新 diagnostic id。

| Rule | 判定依據 |
| --- | --- |
| `DRIFT01` | 公共 Import 的可解析方法呼叫路徑沒有通往 Seed executor。 |
| `DRIFT02` | Importer 直接呼叫同一 report 的既有 stage 所使用的內部實作方法／port；包括三條 static helper 旁路。通用 List.Add、LINQ 等不歸為 report stage 實作。 |
| `DRIFT03` | Importer 直接呼叫應由 Commit stage 使用的 persistence interface port。 |
| `DRIFT04` | 有對應的七階段 definition，公共入口卻未使用。優先使用 constructor wiring 對應；沒有 wiring 時用精確 request type 作候選匹配。 |
| `DRIFT05` | 沒有 Seed 路徑的 importer 自行建立 stage trace，不能以 trace 宣稱執行了 Seed。 |

境外學生命中以上五種徵象；它們描述同一個旁路根因，不是五個不同 importer 缺陷。

**Static helper 由 stage 呼叫可以是合法的內部實作。**CashFlows 對照圖保留 stage→static helper 的正常呼叫，且沒有命中上述規則。核心判準是 helper 是否被用來替代七階段的介面與執行權威。單純把 helper 改成 instance method，也不會消除旁路。

現有 `IPAC013` 只檢查對 `[Stage]` 型別 `Execute` 的 invocation。境外學生呼叫的是未標記 helper 的其他方法，沒有命中這項保護。Architecture tests 的 importer delegation 規則也只列會計，沒有覆蓋學生。

## Roslyn API 與圖的可信範圍

在先前 MSBuild `Compile` / `ReferencePath` / `Analyzer` inputs 上重新建立 CSharpCompilation，沿用實際 LangVersion、defines 與 Regex source generator。兩個快照 semantic errors 均為 0。

使用：

- `GetDeclaredSymbol` 建立 type / method / constructor / stage metadata 節點。
- `GetOperation` 的 `IInvocationOperation` 建立解析到的呼叫邊。
- `IObjectCreationOperation` 記錄建構，包括 manual StageTrace / DTO。
- `IMethodReferenceOperation` 記錄 delegate binding；不把 method group 畫成已執行的 call。
- Seed generic builder method 的實際 type arguments 與 stage interfaces 取得七角色 input/output binding。
- Executor invocation 的 definition field reference 比對實際使用的 definition。

學生圖取得 1,449 個 source type、3,982 個 method symbols、14,472 個 call / construction / delegate-binding sites；主線為 433、1,152、3,635。Method symbols 包括 external API 與無 source body 的 constructor，不等於 source method 數。

圖 JSON 的 `files` 為檔案表；types / methods 的 file 是索引。`calls` 的各欄位由 `edgeColumns` 說明，包含 source / target method index、kind、line、deferred、receiver type、trace label 與 definition argument。

限制：方法圖會包含不同條件分支的可能呼叫，沒有完整 path-sensitive CFG / dominance 分析。Lambda 內呼叫標為 deferred；本輪 reachability 不把它們當作無條件執行。介面與 delegate 實際 dispatch 未全面解算；Seed→stage dispatch 由已解析 definition 及既有 Seed contract 表示。圖證明旁路的位置與候選路徑，再以 source 核對／行為探測確認，不能代替所有資料與 DB acceptance。沒有單從程式形狀推定 agent 當時的意圖。

## 驗證與重現

驗證項目：43 個 definition 的 role 順序／typed transitions、42 個 actual definition arguments、境外學生三條 helper 旁路、CashFlows 合法 static helper 的負向對照，以及 zero-data 行為差異，均已核對。沒有更動 production code，因此未重跑已完成的 541 / 190 項完整 CLI suite；本次另跑新 collector、comparison、離線圖產生與獨立 probe。

工具在 [reproduce/execution-roslyn](../reproduce/execution-roslyn/) 與 [reproduce/execution-compare](../reproduce/execution-compare/)。以下從 repository root 執行；先依父報告建立／build 乾淨學生與主線快照，再 collect 各自 MSBuild inputs：

```sh
dotnet run --project src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-roslyn -- /tmp/ipweb-audit-replay/student /tmp/ipweb-audit-replay/student-inputs /tmp/ipweb-audit-replay/student-execution.json
dotnet run --project src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-roslyn -- /tmp/ipweb-audit-replay/main /tmp/ipweb-audit-replay/main-inputs /tmp/ipweb-audit-replay/main-execution.json
python src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-compare/compare.py --student /tmp/ipweb-audit-replay/student-execution.json --main /tmp/ipweb-audit-replay/main-execution.json --output /tmp/ipweb-audit-replay/comparison
python src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-compare/render.py /tmp/ipweb-audit-replay/comparison
dotnet run --project src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-compare/probe.csproj -p:AuditCliProject=/tmp/ipweb-audit-replay/student/src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj
```

Probe 輸出可保存為 JSON，再以 `verify.py <student-raw.json> <main-raw.json> <comparison.json> <probe.json>` 核對。圖產生器可對未來 revision 重跑，baseline rule 不應僅因新增報表而改成放寬 importer 編排邊界。
