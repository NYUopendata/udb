# CLI import migration：Roslyn 架構與實作審查

- 日期：2026-10-01
- 狀態：修正前分析快照；F2 境外學生編排旁路已在目前工作目錄修正，見 [修正後證據](execution-comparison/post-fix/README.md)。其餘發現尚未全部修正。
- 依據：`CHARTER.md` 的可靠性、資料完整性與長期維護要求，以及 `PRINCIPLES.md` 的分層、測試、既有模式要求。
- 範圍：本分支學生、共用 runtime、既有會計；主線會計及其共用 runtime。

目前具備可維護的基本骨架：型別化七階段 pipeline、獨立 Contracts / Domain、可替換 persistence、SQL transaction。但尚不能判定職責與邊界完全清楚。兩個優先問題是 **Debug 禁止寫入的契約可被 local 設定覆寫**，以及 **境外學生 importer 繞過既有 Seed pipeline，缺檔與寫入失敗直接拋出例外**。其餘主要問題是 pure 標記與實際 I/O 不符、跨報表共用能力寄居會計 namespace、重複的學生 runtime 支援程式與測試設定污染。

## 版本與分析方式

| 快照 | Git revision | 說明 |
| --- | --- | --- |
| 學生分支 | `2945b262c2a20c737eae11c657aebc215022ca3d` | `migration/student-report-migration`，本審查的修正前基線；目前工作目錄另有 F2 修正。 |
| 主線 | `5721e860781df84e69cd148a3e68ab864658c24d` | 已執行 `git fetch github1 master`；以 `github1/master` 審查。 |
| 會計收斂分支差異參考 | `e1e8b2e4017a44d65c530b9936e708bf697a545b` | `feature/accounting-migration-convergence`；只核對差異，未將它當成主線或宣告完成審查。 |

本機 `master` 是 `ea9334d91`，停在 2026-05-06；不用它代替較新的遠端主線。會計收斂分支另有 `FinancialRatio*` 五個 application 檔及 `OpenXmlStyledWorksheetReader.cs`，尚未列入主線會計快照的完整審查。

使用 .NET SDK 10.0.102 所附 Roslyn，從 MSBuild 取得實際 `Compile`、`ReferencePath`、`Analyzer` 與條件編譯常數，再建立 `CSharpCompilation`。Regex source generator 也有執行，兩個快照的語意 compilation 均為 **0 errors**。正式 build 另外執行 repository 的 analyzers。

節點是自行宣告的 class / record / struct / enum / interface，依賴由 semantic model 的實際 symbol 擷取，涵蓋型別引用、建構與方法呼叫。排除 generated 宣告與測試宣告；analyzers 原始碼另行人工核對。圖另保留 `Program` 的虛擬 entrypoint。

這是型別依賴圖，不是完整執行 call graph；interface 的實際實作由 command wiring 與原始碼核對，未推斷所有動態 dispatch / reflection / delegate 路徑。泛型、重複引用及不同 member 聚合為型別邊後，不應把邊數當作耦合嚴重程度分數。

## 審查基線與架構漂移判定（依使用者設計澄清）

本次審查的判準是忠實實作既定 Seed 可組合架構。七個 role 維持不變；各 stage 的泛型 input / output 可以承載單一來源、多來源集合或帶 reference data 的 batch；不同情境的實作透過既有 stage / 業務介面組裝。匯入流程的順序、停止規則與內部執行狀態由 Seed 管理。

已直接檢查本 CLI 實際引用的 Infrastructure.Seed / Contract 3.2.0 assembly，API 證據見 [seed-api.txt](seed-api.txt)：`IReadSourceStage<TRequest,TSourceBatch>`、`IValidateStage<TSourceBatch,TValidatedBatch>` 等介面以泛型 batch 串接，builder 為每個 role 綁定 stage 與下一個輸出型別。單一 worksheet 是目前報表實作選定的資料型別，不是 Seed 的能力上限。

[既有 migration SOP](../infrastructure-seed-pipeline-migration-sop.md) 的 direct-stage 規則要求：report stages 實作相應 Seed stage 介面、Seed 執行透過 explicit stage interface、public importer 委派給 Seed pipeline wrapper。[adoption plan](../infrastructure-seed-adoption-plan.md) 的 runtime contract 也明定 Seed owns stage order, halt-on-failure behavior, and internal step status。

因此境外學生的判定為 **已確認的架構漂移**：實作保留單 worksheet 的 Seed 型別接線，卻把多 sheet 的順序、合併、成功 trace 與 commit 移到 importer 重新編排，沒有運用既有泛型 batch / 介面組合能力。正確修正應在七階段內忠實承載多形式處理；不需要新增第八個 role、額外 executor 或獨立匯入流程。這是實作未遵循既定可行解空間，不是業務情境超出 Seed 能力。

漂移與改善建議分開判定：F2 是公共入口繞過 Seed 的確定漂移；F3 是 Pure / Effect 聲明不符實際 I/O；F4 / F5 的 ownership 與重複仍是維護風險，不能單憑不同報表有不同 stage 類別就稱為漂移。型別不同本來就是泛型組合設計所允許的變化。

## 七階段執行路徑對照（追加證據）

[方法節點與預期／實際比較](execution-comparison/README.md) 已重新以 Roslyn IOperation 擷取 public importer 的方法呼叫與泛型 definition binding。學生 32 個 importer 中 31 個找到 Seed executor 路徑，境外學生命中 static helper／直接 commit／manual trace 旁路；主線 11 個均找到 Seed 路徑。這是本次編排規則的量測，不是對其餘 importer 全面無錯的保證。

可直接開啟 [離線互動架構對照圖](execution-comparison/comparison.html) 或 [Mermaid 架構圖](execution-comparison/architecture-diagrams.md)。同一份有效表頭、零資料列 workbook 的獨立 probe 顯示：公共境外學生 importer 回報成功並呼叫 mock commit，現有 Seed 則回報 MissingDataRows 並停止。靜態 helper 旁路已確定跳過 Validate stage 的額外檢查。

## 架構節點與責任

| 節點群 | 學生快照型別數 | 主線型別數 | 實際責任與邊界判讀 |
| --- | ---: | ---: | --- |
| `IP.Report.Domain` | 7 | 7 | UniversityCode、ReportDataSource 等共用 value object；沒有反向依賴 CLI / Contracts。業務規則大量仍在 application parsers / stages，不能因此稱整個 CLI 已完成 DDD 分層。 |
| `IPWeb.AccountingImport.Contracts` | 579 | 163 | Request、各階段資料、write plan、outcome、persistence port、治理 attributes；沒有依賴 Domain / CLI。 |
| `Cli.Accounting` | 164 | 164 | 10 個會計 importer / Seed pipeline；既有會計 application 原始碼與主線沒有差異。也容納跨報表共用的 resolver 與 header helper。 |
| `Cli.Student` | 491 | 0 | 21 個 importer、21 個 Seed pipeline，以及報表解析與 business / target shaping；其中境外學生 Seed 未被實際 importer 使用。 |
| `Cli.CommandLine` | 33 | 12 | 本分支 32 個 command 加 policy；參數解析、設定載入、選擇 provider、建立 dependencies、呈現 JSON / exit code。 |
| `Cli.Infrastructure` | 144 | 53 | JSON / SQL persistence、DataModel / DataTable、sequence、交易 context。 |
| `Cli.Queries` | 7 | 7 | University SQL lookup 與 connection factory。學生的其他 Dapper resolver 則仍位於 `Cli.Student`。 |
| `Cli.Configuration` | 1 | 1 | Profile 選擇、檔案覆寫、連線 alias、target allowlist。 |
| `Cli.School` / 主線 `Cli.Evaluation` | 23 | 26 | 本分支 teacher-teaching-ratio 與主線 institutional-evaluation 為不同 slice；不能把數量差直接視為漏搬。 |
| 合計 | **1,449** | **433** | 原始碼型別數，排除虛擬 entrypoint。 |

學生快照有 **6,231** 組不同的內部來源→目標型別依賴；主線 **1,929** 組。Domain / Contracts 指向其他專案的禁止方向，兩個快照都未發現。CLI application、command、query、infrastructure 仍在同一 assembly，因此專案方向正確並不能證明內部層界正確。

```mermaid
flowchart TD
    P[Program 路由] --> C[Command：參數與組裝]
    C --> CFG[CliSettings / TargetPolicy]
    C --> I[Importer]
    I --> S[Seed 七階段編排]
    S --> R[ReadSource / Reader]
    R --> X[OpenXML]
    S --> V[Validate / Parser]
    V --> D[Domain value objects]
    S --> B[ApplyBusinessRules]
    B --> L[University / Period / Master resolver]
    L --> Q[Dapper / SQL 查詢]
    S --> T[ShapeTarget / PrepareWrite]
    S --> K[Commit / Persistence port]
    K --> J[JSON adapter]
    K --> SQL[SQL adapter / DataTable]
    SQL --> TX[DbContext / sequence / transaction]
    I -.境外學生實際入口.-> F[手動多 sheet 編排 / static helper]
    F --> K
```

預期責任：command 管輸入與組裝，Seed 管順序與停止規則，reader 管來源格式，business 管語意轉換，prepare 管寫入計畫，persistence 管實際副作用。圖中 `ApplyBusinessRules → SQL` 與境外學生旁路是本次確認的邊界缺口。

完整節點與證據：

- [學生型別清單](student-nodes.csv)、[主線型別清單](main-nodes.csv)
- [學生語意依賴圖](student-graph.json)、[主線語意依賴圖](main-graph.json)
- [Importer / Seed 接線清單](pipeline-inventory.csv)
- [學生→會計依賴位置](cross-family-dependencies.csv)
- [量測與測試結果](summary.json)

圖 JSON 使用索引減少重複：`nodes[].file` 指向 `files[]`；每條 edge 的欄位依序為來源 node index、目標 node index、kind、引用位置數、第一個引用的 file index、line。節點 attributes 保留 stage 名稱與 Pure / Effect 宣告，source location 可回查原始碼。虛擬 entrypoint 不列入上述型別總數。

## 發現與優先順序

### F1 — P1：Debug 非寫入契約可被 local allowlist 覆寫，主線已有

[CliSettings.LoadDefault](../../../src/IPWeb.AccountingImport.Cli/Configuration/CliSettings.cs) 先選 environment，再按 base / environment / local 順序載入；`LoadFile` 第 192–205 行會清空並替換 AllowedTargets。[PersistenceTargetPolicy](../../../src/IPWeb.AccountingImport.Cli/CommandLine/PersistenceTargetPolicy.cs) 只檢查最後 allowlist。

明確指定 environment=Debug，但 local 設定含 Test 的 `json,mssql` allowlist 時，最後仍為 `EnvironmentName=Debug`、`mssqlAllowed=true`。以合成設定在乾淨主線與學生快照均重現，未連接資料庫。這與 [runtime 契約](../../contracts/narratives/accounting-cli-runtime.md)「Debug allows JSON only」不一致。

影響：以 Debug 啟動並選 MSSQL 的使用者，可能通過預期應拒絕的寫入 gate。此次只驗證 gate，沒有實際寫入。建議將 profile 的 target 上限與 local 設定取交集，讓設定只能縮減權限；若產品決定允許放寬，必須同步改契約與驗收。補「明確 Debug + Test local 設定」案例。

### F2 — P1：境外學生公共入口繞過七階段 Seed，已確認架構漂移，本分支新增

[StatForeignStudentStatisticsImporter](../../../src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsImporter.cs) 第 31 行自行編排多 sheet；第 38 行在 try 區塊外執行 `ResolveSheetNames`，第 92 行也直接呼叫 persistence。[SeedPipeline](../../../src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsSeedPipeline.cs) 雖定義七階段，但 Roslyn 未發現任何其他原始碼型別引用它。其餘 31 個 importer 都引用自己的 Seed pipeline。

重現結果：未指定 sheet 且檔案不存在，直接拋 `StatForeignStudentStatisticsImportException`，訊息是「Workbook has no worksheets」；有效學3-5 workbook 加上模擬寫入失敗，直接拋 `IOException`，沒有回傳失敗 outcome。Command 的 `importer.Import` 呼叫沒有外層轉換這些例外的邊界。這不是只有命名或風格問題，是可觀察的錯誤處理差異。

應保留目前「多 sheet 全部驗證後一次 commit」語意，忠實改用既有七階段 Seed；各 stage 以 batch 集合與介面組合承接不同格式，importer 只委派。可行的資料流如下（下列是資料責任示意，不是新 role 或已實作的型別名稱）：

| 七階段 role | 本情境應承載的資料與責任 |
| --- | --- |
| ReadSource | 讀取所選來源集合，回傳多 worksheet 的 source batch。 |
| Validate | 驗證來源集合、判定各形式，回傳 validated batch；任一不可接受錯誤依契約使流程失敗。 |
| ApplyBusinessRules | 依各形式載入 / 分派對應規則物件，透過共用業務介面產出 typed rule result。 |
| ShapeTarget | 將不同形式的結果整理成同一 target schema 的 batch。 |
| PrepareWrite | 產生一份完整 write plan。 |
| Commit | 透過 persistence 介面，在一次交易提交完整 plan。 |
| ProjectResult | 將執行結果投影為既有 CLI outcome；Seed 的 step 狀態仍為內部執行權威。 |

單 worksheet 的資料型別與 stage binding 需要調整，但 Seed foundation 不因多 sheet 而需要新增 role 或另一套編排器。各格式內部可有迴圈 / helper；禁止的漂移是讓 importer 自己取代七階段的執行權威。補缺檔、壞 XLSX、零 worksheets、多 sheet 任一驗證失敗、JSON 寫入失敗及 SQL adapter 失敗的公共入口測試；驗收應確認沒有部分提交、後續 stage 在失敗後未執行，以及公共入口確實進入 Seed。

### F3 — P2：Pure 宣告與資料庫查詢不符，主線已有、學生擴大

[StageAttribute](../../../src/IPWeb.AccountingImport.Contracts/Governance/ContractAttributes.cs) 預設為 Pure。[StatStudentStatisticsApplyBusinessRulesStage](../../../src/IPWeb.AccountingImport.Cli/Student/StatStudentStatisticsPipelineStages.cs) 第 74 行沒有指定 Effect，第 100 / 106 行卻呼叫 University / Period resolver。Command 接的是 Dapper implementation；[Period resolver](../../../src/IPWeb.AccountingImport.Cli/Student/StatStudentStatisticsPeriodKeyResolvers.cs) 第 19 行執行 SQL。University lookup 也逐次建立 connection 並查詢。

學生快照有 **32** 個 Pure ApplyBusinessRules stage，其中 **31** 個由語意圖直接找到 resolver call；境外學生另經 static helper 與 delegate 呼叫 resolver。主線 **11 / 11** 都直接呼叫 resolver。這是讀取副作用，不是資料庫寫入，但仍不具純函式的可重現性。

[StageShapeAnalyzer](../../../src/IPWeb.AccountingImport.Analyzers/StageShapeAnalyzer.cs) 只以 constructor / member 的型別名稱比對 DbContext、SqlConnection 等禁止字串。`IUniversityKeyResolver` 不含這些名稱，因而通過 IPAC012；現有 analyzer 測試通過不能證明沒有 I/O。

最小修正可先正確標示 Effect，保持既有七階段順序。若採用 reference snapshot，也應透過七個 role 內的 effect 實作與 typed batch 承載；具體放置位置 須依資料就緒順序與既有契約決定，不能因此自行新增第八階段或在 importer 外查詢後重編流程。避免為此建立涵蓋所有報表業務規則的大型 generic stage。若需要效能演化，batch / cache lookup 也應限定於當次匯入，避免跨次資料過期；本次未做效能 benchmark。

### F4 — P2：共用能力寄居會計 namespace，學生 family 無法獨立演化

學生 application 對會計 application / contracts 有 **137** 組不同型別依賴，來自 **93** 個學生型別：`HeaderMapBuilder`（30 個來源型別）、`IUniversityKeyResolver`（63）、`AccountingImportException`（22）、會計 `ValidationIssue`（22）。完整位置見 CSV；各項來源數有重疊，不可直接相加。

這些多數是合理的共用能力，但 ownership 表達錯誤。例如共用 university resolver 的錯誤 field 取自 `CashFlowsField.UniversityId`，使學生 lookup failure 的語意依賴會計報表。多個 Dapper resolver 也與學生 business stages 同 namespace。未發現學生直接依賴會計 persistence；不要把所有跨 namespace 引用都誤判為跨業務資料存取。

建議先明確共用 header normalization、reference lookup port 與共用 issue 語意的歸屬，再移到既有 shared/runtime 的適當位置。報表特定 aliases、count 規則與 schema 繼續由各 family 擁有。Namespace / port boundary 的架構測試應同時涵蓋會計與學生，而非只檢查三個 assembly。

### F5 — P2：學生 runtime 支援重複，治理測試仍偏向會計

21 個學生報表各有 Context、StageExecution、ErrorMapper、ValidationError、UnexpectedError，共 **105** 個支援型別；會計 10 個報表共用 **5** 個支援型別。每個 command 也重複 options / profile / provider 組裝，`Program.cs` 用逐項條件路由。新增報表同時需要修改入口、command、pipeline、support、contracts、persistence，錯誤映射很容易分歧。

現有 architecture suite 共 8 tests，其中 importer→Seed 的正向規則只枚舉 10 個會計 importer，故 F2 的學生旁路仍可全部綠燈。不能把已有 assembly 方向檢查當成學生 family 邊界保障。

建議只共用穩定 runtime 機制：錯誤轉換、trace 與 execution support；保留 typed stage input/output 與報表-specific rules。針對全體 public importer 加入進入 Seed executor、七 role 接線、fail-stop 與失敗 outcome 的驗收，再考慮減少 command 重複。現有 IPAC013 只檢查呼叫目標是否為 `[Stage]` 型別的 `Execute`；直接呼叫未標記的 static helper 不會觸發。F2 正是透過這種路徑繞過架構治理，因此必須從公共入口的實際執行路徑補強，不能只檢查是否存在 Seed class。先保行為、再分批收斂，不宜一次重寫所有 importer。

### F6 — P2：測試會載入操作者設定，工作目錄測試不可重現

目前工作目錄的 local 設定被 csproj 複製到 test bin，因此原始執行為 **539 passed / 2 failed**；兩項失敗分別是 `CliSettingsTests.LoadDefault_keeps_direct_opendata_connection_for_backward_compatibility` 與 `CashFlowsCommandTests.Debug_environment_rejects_mssql_target_before_database_lookup`。單獨重跑後者仍失敗。只有讀取 profile 名稱與 allowlist 來判別原因，沒有保存 local 連線字串。

不含 local 設定的同 revision 快照則 **541 / 541 passed**。這說明不應把兩項失敗直接歸為學生移植 regression，也不應忽略 F1：測試污染與實際 gate 契約漏洞是兩件相關但不同的事。

建議讓設定測試明確指定 settings root / sources，避免從 test bin 讀操作者設定；另外保留公共 CLI 的真實設定覆寫測試。不要靠搬走個人設定或修改測試預期來掩蓋這個問題。

### F7 — P2：分支與主線的連線環境變數行為分歧，需確認相容性決策

主線 `CliSettings.GetConnectionString` 第 73 行優先讀 `IPWEB_ACCOUNTING_IMPORT_<NAME>_CONNECTION_STRING`；學生分支刪除該段。同一個合成 `OPENDATA` sentinel，主線採用、學生忽略。

這是已確認的行為差異；是否為錯誤取決於部署是否仍依賴此介面，本次未取得取消支援的決策證據。整合主線之前應明確保留或正式停用，並加入驗收與契約變更說明。不可只確認會計 application 沒差異，就判定整條會計 CLI 無 regression。

## 已確認的正向證據

- 會計 application、既有 analyzers、SQL database context 在學生分支與主線沒有原始碼差異。
- Domain / Contracts 沒有禁止的跨專案方向；現有架構 suite 8 項與 analyzer suite 9 項均通過。
- [SqlAccountingDbContext](../../../src/IPWeb.AccountingImport.Cli/Infrastructure/Database/SqlAccountingDbContext.cs) 的 BulkCopy 使用同一 transaction、CheckConstraints，未 commit 時 dispose 嘗試 rollback；[sequence service](../../../src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/ISysSequenceService.cs) 的 UPDLOCK 與序號更新也傳入該 transaction。
- 抽查學生 SQL persistence 的 key allocation、DataTable 建立與 commit 順序一致；查詢值使用 parameters。這是 source-level 核對，未等同全部表的 SQL 驗收。
- 模擬學生 university lookup failure，輸出保留 `UniversityLookupUnavailable`、row=2、field=`UniversityId`；沒有把它誤判為 generic unexpected error。此探測是對 F4 的負向假設排除。
- 境外學生的正常多 sheet 聚合有 integration fixture 覆蓋；F2 指的是失敗邊界與雙重編排，沒有宣稱正常結果必然錯誤。

## 驗證結果與限制

| 驗證 | 主線乾淨快照 | 學生乾淨快照 |
| --- | ---: | ---: |
| Roslyn semantic errors | 0 | 0 |
| `dotnet build` errors | 0 | 0 |
| Unit | 114 / 114 | 332 / 332 |
| Functional | 55 / 55 | 167 / 167 |
| Integration（fixture） | 4 / 4 | 25 / 25 |
| Architecture | 8 / 8 | 8 / 8 |
| Analyzer | 9 / 9 | 9 / 9 |
| 總計 | **190 / 190** | **541 / 541** |

原工作目錄建置有 40 warnings、0 errors，警告主要在測試 nullable / xUnit 用法。以上測試透過 `test` skill 的 `test run` 執行。另有 [學生探測](student-probes.json) 與 [主線設定探測](main-config-probe.json)；全部使用假 resolver、假 persistence、合成設定或 XLSX fixture，未做 SQL Server 寫入。

本次未驗證：正式資料庫 schema 與全部欄位映射、真實來源 Excel 與 legacy 匯入逐欄等價、Python normalization 全流程、SQL rollback / sequence 的真實併發行為、重跑匯入策略、負載效能，以及會計收斂分支新增 FinancialRatio slice。上述屬額外 acceptance 證據，不能由 Roslyn 或 fixture 測試推導。

## 修正與演化順序

1. 先修 F1 / F2，補公共入口 regression cases，確保明確 Debug 不通過寫入 gate、境外學生失敗可回傳一致 outcome，且多 sheet 維持一次交易。
2. 整合前決定 F7 的環境變數相容性；完成 F6 的設定隔離，讓 local、CI 與部署驗證一致。
3. 修正 F3 的 Pure / Effect 聲明及 enforcement；再按需要建立 reference snapshot，讓計算與 I/O 分界可被測試。
4. 逐批收斂 F4 / F5 的 shared ports 與 runtime support，補全 family 邊界測試。每批保留現有 fixtures 與報表結果，避免把 21 個學生規則塞進單一共用 class。
5. 完成各報表真實資料與 DB acceptance 後，再依更動頻率考慮獨立 Application / Infrastructure assemblies 或 family modules。目前更急迫的是可驗證的邊界，沒有證據要求直接轉為 microservices。

## 重現

可重現的 Roslyn collector / scanner 與隔離探測程式在 [reproduce/](reproduce/)。以 repository root 為起點，將輸出放在獨立暫存目錄：

```sh
mkdir -p /tmp/ipweb-audit-replay/student
git archive 2945b262c2a20c737eae11c657aebc215022ca3d src/cli | tar -x -C /tmp/ipweb-audit-replay/student
dotnet build /tmp/ipweb-audit-replay/student/src/cli/IPWeb.AccountingImport.slnx
python src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/collect.py /tmp/ipweb-audit-replay/student /tmp/ipweb-audit-replay/student-inputs
dotnet run --project src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/roslyn -- /tmp/ipweb-audit-replay/student /tmp/ipweb-audit-replay/student-inputs /tmp/ipweb-audit-replay/student-raw-graph.json
dotnet run --project src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/probes -p:AuditCliProject=/tmp/ipweb-audit-replay/student/src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj
dotnet test /tmp/ipweb-audit-replay/student/src/cli/IPWeb.AccountingImport.slnx --no-build --no-restore
```

主線改用上表的完整 revision，config-only probe 使用 `reproduce/config-probe`，同樣指定 `AuditCliProject`。scanner 輸出保留每個 resolved reference site；本資料夾的圖是上述資料聚合與索引後的版本。原始 MSBuild inputs 帶機器絕對路徑，應當次產生，不應當作跨機器 canonical artifact。
