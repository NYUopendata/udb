# 境外學生：七階段 Seed 編排修正

日期：2026-10-01。狀態：程式修正已提交為 `d4c6c2a9e7796393407c04cbcd91c28515fe8394`，並通過 CLI 驗證。主線對照仍使用原審查快照 `5721e860781df84e69cd148a3e68ab864658c24d`；學生為修正後 `d4c6c2a9e7796393407c04cbcd91c28515fe8394`；修正前基線為 `2945b262c2a20c737eae11c657aebc215022ca3d`。

**此 snapshot 的歷史設計符合性 review：FAIL；後續實作已修正。** [依修訂 SOP 重新審視](../../../../student/report-migration/stat-foreign-student-statistics/architecture-review.md) 當時發現公開跨 role helper、ShapeTarget 職責及 QueryService 邊界待處理；本頁綠色與 DRIFT01～05 無命中只代表編排旁路已修正。

公共 importer 現在只委派 `StatForeignStudentStatisticsSeedPipeline.Import`。Seed 維持既有七角色，順序、失敗停止及階段執行仍由 Seed 管理。

- ReadSource 透過 reader 載入所選來源集合：指定 sheet、三種支援名稱或第一張 fallback；缺檔回傳 `FileNotFound`。
- Validate 的泛型輸入與輸出承載 worksheet 集合，每張執行完整檢查；空資料回傳 `MissingDataRows`。
- ApplyBusinessRules 逐張轉換三種既有形式並合併規則結果；使用 resolver 查詢，因此邊界標為 Effect。
- ShapeTarget、PrepareWrite、Commit、ProjectResult 保留原本 stage；所有形式形成一份 plan，序號及暫存 key 跨表連續，只提交一次。
- 任一角色失敗即停止後續角色；Validate／ApplyBusinessRules 會收集該角色內各表的 validation issues，不跨過失敗角色繼續其他角色。
- stage 內仍呼叫 public static helper，尚不能判為必要且已核准的擴充；入口不呼叫 helper、reader 或 persistence，不自行建立 StageTrace。

## 修正前後與可視化

[修正後互動架構圖](comparison.html) 預設顯示境外學生，可切換全部 43 個入口、點選 stage 查看泛型 input/output 與來源。綠色表示本次編排檢查符合，其他架構與業務驗收仍須另外確認。

| 編排檢查 | 修正前 | 修正後 |
| --- | --- | --- |
| 學生入口找到 Seed 路徑 | 31 / 32 | 32 / 32 |
| 主線入口找到 Seed 路徑 | 11 / 11 | 11 / 11，沿用基線 |
| 境外學生旁路規則 | DRIFT01～05 | 無命中 |
| 七角色與相鄰泛型型別 | 43 definitions 相符 | 43 definitions 相符 |
| 公共入口實際 executor definition | 42 相符 | 43 相符 |
| 空資料 | 回報成功並呼叫 mock commit | `MissingDataRows`，不呼叫 commit |

[修正前紅色旁路圖](../comparison.html)、[修正後 Mermaid](architecture-diagrams.md)、[比較 JSON](comparison.json)、[CSV](importer-comparison.csv)、[空資料探測](empty-source-probe.json) 分別保留證據。方法圖為 source-level 呼叫與 definition binding，不代表完整 path-sensitive CFG。

## 驗證

- 回歸測試先在修正前入口執行：9 個案例中 6 個失敗，重現空資料、手動 trace、缺檔及提交例外問題；修正後 9 / 9 通過。
- 三形式案例保持 3 筆 source、33 筆 prepared、一次 commit，檢查三種 DATA_TYPE / GRADE、連續序號及唯一暫存 key。
- 回歸涵蓋多表中空資料／規則失敗不提交、指定 sheet、fallback、缺檔、提交例外。
- 新增學生架構保護：學生 importer 只持有對應 Seed pipeline；境外學生不得直接呼叫 helper、reader 的讀取方法或 persistence。用修正前 importer 替換驗證副本後，兩項保護均失敗；修正後通過。
- CLI solution 的 551 個測試全部通過：Unit 332、Functional 167、Integration 33、Architecture 10、Analyzer 9。
- 測試使用包含相同 production/test 原始碼的暫存副本，排除 `bin`、`obj` 及私有 local 設定。本機設定原檔未移動或修改。範圍為 CLI solution，未宣告 legacy 全 solution 通過。
- `dotnet build` CLI solution 通過；Roslyn semantic compilation 0 errors；`git diff --check` 通過。
- 使用 mock persistence／fake resolvers，未執行資料庫驗收或寫入。

## 重現

收集工具、比較器與 renderer 位於 [reproduce](../../reproduce/)。在 repo 根目錄執行；`<inputs>`、`<raw.json>` 為自選暫存輸出路徑：

```sh
python src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/collect.py "$PWD" <inputs>
dotnet run --project src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-roslyn/ExecutionScanner.csproj -- "$PWD" <inputs> <raw.json>
python src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-compare/verify-fixed.py <raw.json> comparison.json empty-source-probe.json
```

空資料探測使用相同 probe 加 `--expect-fixed`；不帶旗標仍保留修正前探測契約，應搭配修正前快照執行。修正後工具另提供 source-relative HTML links，支援此較深層目錄。

本次修正範圍是 F2 編排旁路，以及該 stage 實際查詢所需的 Effect 標記。Debug 設定 gate、其他報表 Pure／Effect 標記、共用 ownership 與支援程式重複仍是原審查的待處理項目。

三項設計漂移已在後續實作修正，見 [conformance-fix](../conformance-fix/README.md)；本目錄保存第一輪接回 Seed 的歷史 snapshot。
