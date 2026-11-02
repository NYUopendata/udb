# 研7實作與架構對照

鎖定Expected未改。Fresh semantic observed位於observed-graph.json：32型別、7binding、359calls、semantic0、結構差異0。全量原始facts為/tmp/research7-observed-roslyn.json；資料來源為/tmp/research7-observed-inputs的三project真實MSBuild reference/source/defines/lang，不是字串掃描。

## 實際入口與責任

- src/cli/src/IPWeb.AccountingImport.Cli/Program.cs → CommandLine/CooperativeCommand.cs：只解析參數、設定、組shared query/adapter及CooperativeImporter。dry-run+mssql在settings/adapter前拒絕。
- Research/CooperativeImporter.cs：單一research.cooperative.import TrackedPipelineDefinition，七泛型binding依Expected，TrackedPipelineExecutor.Execute接同一Definition；每次import新context與SpinOutWarningState，不共享前次warning。
- Research/CooperativeStages.cs：Validate九欄與原檔類別；Rules只用已物化SpinOutSource snapshot/values，解析來源與補零，warning同步capture；Shape category2 ID與固定四從；Prepare精確14/9欄、CP950/precision capacity與單clock。沒有新query或寫入入口。
- src/cli/src/IPWeb.AccountingImport.Contracts/Research/CooperativeContracts.cs：readonly source wrapper、business與shaped為不同records，無直接persistence model穿入前四角色。
- shared ReadSource仍SpinOutReadSourceStage（原始與normalized hash/逐格驗證、unsupported拒絕、read-only snapshot），Commit仍SpinOutCommitStage只呼ISpinOutPersistence，ProjectResult仍SpinOutProjectResultStage。不改共用reader/query/adapter或研6各runtime檔。

## Dispatch與效果手動核對

Command按target只建立JsonSpinOutPersistence或SqlSpinOutPersistence，傳入CooperativeImporter；Importer.AddSingleton(persistence)綁已核准ISpinOutPersistence，同介面被Commit DI注入。SQL adapter擁有schema check、DB-owned identity guard、單transaction主bulk後子bulk與rollback；JSON CreateNew且輸入collision guard。這些現有shared檔本輪byte未變；表冊新stage無adapter或SQL直接呼叫，沒有第八stage或第二executor。

Pure標記Validate/Rules/Shape只有字串/immutable collections/numeric及per-import diagnostic warning state；Path.GetFileName只做字串、不讀檔。Prepare為Effect，因clock与encoding provider註冊；Read與Commit為Effect。未添加helper旁路；業務方法均private Core，公開Execute由既有Seed error mapping/context執行。已有public stage可直接單測不代表公開CLI可繞Validate。

結構工具只證明宣告及語意呼叫/binding符合，無法取代DI執行期/SQL/業務值驗收。新79測試及獨立14來源SQL驗收尚待本gate通過後執行完整GREEN。新acceptance oracle先23有效RED，再23PASS；第一輪system python無pytest記為工具失敗，改已知Agent venv後才取得真正RED/GREEN。
