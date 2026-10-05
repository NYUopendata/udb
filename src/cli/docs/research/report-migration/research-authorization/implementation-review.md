# 研3 Implementation／Observed 審查包

已依 root Expected gate 填充，尚待 root Gate3 審查；完整 GREEN 與隔離庫重播尚未執行。Contract／Expected 不改寫。

## Fresh semantic evidence

- Targeted build skill：`/tmp/research3-filled-build.json`，success；實際 log `/tmp/build-log-3lplqku3.json`。
- 全新 MSBuild inputs：`/tmp/research3-filled-inputs`。
- Roslyn semantic scan：`/tmp/research3-filled-roslyn.json`，stdout `/tmp/research3-filled-scan.log`。
- `python3 src/cli/docs/research/report-migration/research-authorization/architecture.py observed --roslyn /tmp/research3-filled-roslyn.json`：31 types、7 bindings、324 calls、0 semantic error、0 drift。
- `observed-graph.json` 保留實際 calls；Expected 與 Contract hash 均維持。

## Runtime 全文

路徑基底 `src/cli/src/IPWeb.AccountingImport.Cli/`：

- `Research/ResearchAuthorizationStages.cs`：七角色；ReadSource hash／原normalized逐格且numeric type一致，Rules 精確字串係數/scale 整數檢查，無浮點或decimal round-trip；Shape 每來源列依七固定順序保留零與負值；Prepare 一次batch clock／CP950。
- `Research/ResearchAuthorizationImporter.cs`：唯一 definition／一次 TrackedPipelineExecutor；每次建立 diagnostic state，失敗 outcome 投影完整 SourceFile/Row/Column/Field/RawValue。
- `Queries/ResearchAuthorizationUniversityQueryService.cs`：原始全表三欄 materialized snapshot，無filter/order，ReadSource唯一入口。
- `Infrastructure/Persistence/ResearchAuthorizationDataTable.cs`：精確15欄順序/type/length/nullability，nullable unit=>DBNull。
- `Infrastructure/Persistence/JsonResearchAuthorizationPersistence.cs`：input path保護及CreateNew；序號placeholder，不呼叫SQL。
- `Infrastructure/Persistence/SqlResearchAuthorizationPersistence.cs`：交易內全部15欄名稱/type/length/precision/scale/nullability/order/identity/CP950 guard；同交易UPDLOCK/ROWLOCK讀SEQ_RPT，missing/negative/容量超Int32拒絕，之後既有allocator，再bulk與commit。Identity由DB生成。
- `CommandLine/ResearchAuthorizationCommand.cs`：query/adapters於唯一composition root建置；public JSON錯誤包含七欄issue。
- 另 `src/cli/src/IPWeb.AccountingImport.Contracts/Research/ResearchAuthorizationContracts.cs` 為全部immutable中間DTO／port。

## 人工 dispatch／無旁路判定

Program只導向command；command依target唯一選JSON或SQL adapter。Importer只註冊七個角色及其明示依賴；ReadSource持query介面、Commit持persistence介面；Validate/Rules/Shape没有DB或File依賴。SQL唯一配置sequence與bulk的入口在adapter，Rules只建立純record並向per-import記憶體diagnostic state保存原始錯誤。Dapper透過既有context之Connection/Transaction執行，不建立另一交易。相同context交給sequence服務與BulkInsert，Dispose會處理未commit回滾。

Graph是symbol/callsite結構證據，不能單靠324calls證明介面動態dispatch、SQL內部動作順序、反射或例外rollback。以上是程式全文人工判定；其實際效果仍須後續測試／真SQL否證。B25須真SQL驗missing、negative、exhaustion；D02須真CLI+隔離DB驗exit2/structured raw/no-write。

正式schema/reference仍未查證；隔離測試計畫見dependency-inventory.md。

## 1.0.1 來源相容性修訂

上述初次觀察保留為歷史。真實normalizer產物的numeric→inlineString見amendment.md；以原始型別為業務權威、raw逐字比對，僅放行original numeric→normalized text。反向仍拒絕。最新fresh Graph請依root amendment review指定 `observed-graph-amended2.json`，舊Observed不改寫。
