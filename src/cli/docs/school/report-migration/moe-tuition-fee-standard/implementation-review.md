# 校1-2 實作驗證

Runtime 路徑：`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardStages.cs`、`MoeTuitionFeeStandardImporter.cs`、`CommandLine/MoeTuitionFeeStandardCommand.cs`、`Infrastructure/Persistence/*MoeTuitionFeeStandard*.cs`。Program 只增加此命令分派；共用 query/allocator/normalizer 行為未改。

Fresh Roslyn 使用既有 `docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/collect.py` 取得當前 MSBuild Compile/ReferencePath/Analyzer/defines/lang，接 `reproduce/execution-roslyn/ExecutionScanner.csproj` semantic scanner。輸出 `src/cli/.local/school12/green/review-roslyn.json`，不是由 Expected 合成；本 packet `architecture.py observed` 比對鎖定 Expected 與該輸出。工具版本由實際 scanner 回報 Roslyn 5.3；不宣稱為其他 Agent scanner。

Readonly lookup 與單次 clock 在 ReadSource；Validate/Rules/Shape/Prepare/ProjectResult 無 DB/file/clock side effects；Commit 經 persistence port。真實入口至 importer、單一 TrackedPipelineExecutor、七階段 binding 由 semantic calls 核對；graph 無法單獨證明資料等價或 runtime 行為，另由 tests 與真來源/SQL驗收提供證據。

額外反例：manifest schema/path/source hash/output hash、leaf/parent symlink、unsupported numeric format、styled physical blank、7 種 runtime schema drift（identity/length/nullability/codepage/order/count/type），均驗失敗在sequence配置前。parent symlink/styled blank的2個失敗先保存 `hardening-red.trx` 再修；高教 format3 的2個新增失敗先保存 `format3-red.trx` 再修，原 Gate B snapshot 不回填。

兩來源 in-process 真來源 JSON smoke 使用模擬 IUniversityQueryService 與 fixed clock，路徑 `src/cli/.local/school12/smoke/`，不等於 SQL 驗收。技專為 73 source/285 target；高教為 74 source/1184 target。

排版整理使用 Roslyn NormalizeWhitespace，全部 source/test token 序列逐一相同，收據 `src/cli/.local/school12/format/receipt.json`。排版後 build skill成功、71項校1-2測試通過；fresh `review-scanner-provenance.json` 核對現有source SHA、27types/7bindings/270calls/0drift，Expected未修改。

既有scanner以source行次序列舉stage binding；NormalizeWhitespace一度合併鏈行造成順序誤差，保留失敗掃描並恢復每stage一行後重掃。token序列未變，Expected與比較判準未改。
