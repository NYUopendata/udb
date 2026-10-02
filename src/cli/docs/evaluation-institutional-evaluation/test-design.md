# 校務評鑑測試設計

## 單元測試

1. 必要標題依宣告順序對應，且學校代碼維持文字格式。
2. `hedb-cycle3-114h2` 必須限定第三週期、112–114、`HEDB`、10 校 × 2 項；未指定 profile 時維持此行為。
3. `tvedb-cycle2-1150626` 必須限定第二週期、113–117、`TVEDB`、20 校 × 5 項，並拒絕缺列、多列、錯誤分類或契約外的評鑑值。
4. 技專 profile 必須驗證 69 筆「通過」、11 筆「有條件通過」及 20 筆值為 `-` 的備註，避免錯誤來源仍因總筆數相同而通過。
5. 學校代碼須在 `UniversityQueryService` 查詢前正規化為四碼；校務評鑑精確查詢必須限定 `ACTIVE='Y'` 且 `IS_OLD` 不為 `Y`，並以單筆語意拒絕主檔歧義。
6. 寫入計畫保留來源順序、每一來源列建立一筆目標資料列，並套用所有稽核預設值。
7. 持久化資料模型與 DataTable 的欄位名稱、型別、順序及可為空意圖應符合目標 DDL。

## 功能測試

1. 固定且有效的舊 profile 十校、20 筆活頁簿應產生 20 筆計畫資料列與標準七階段追蹤。
2. 固定且有效的新 profile 二十校、100 筆活頁簿應產生 100 筆 `TVEDB` 計畫資料列，且每校分類集合完整。
3. 技專 profile 少一校或少一分類時，流程必須在持久化前停止並回報筆數、校數或分類集合錯誤。
4. 缺少必要標題時，流程必須在 `ReadSource` 後停止且不得呼叫持久化作業。
5. 重複的週期、學校與分類組合必須在持久化前停止。
6. JSON 目標必須提供輸出路徑且不得產生資料庫副作用。
7. 同時指定乾跑與 MSSQL 目標時，必須傳回固定的目標衝突問題。
8. 未知 `--profile` 必須傳回固定的 `InvalidInstitutionalEvaluationProfile` 問題，不得退回預設 profile。

## 整合與驗收測試

1. 建立目標資料表、學校參照資料及 `SEQ_RPT`。
2. 將已核准且記錄 SHA-256 的七欄來源重播至 JSON，比較所有目標值與來源順序。
3. `tvedb-cycle2-1150626` 的 JSON artifact 必須恰為 100 列、20 個唯一學校 key、每校五個分類、週期 2／113–117、`TVEDB`、`ACTIVE=N`，且 `hasDatabaseSideEffects=false`。
4. G1 必須在 `accounting-import-mssql / IPWEB_ACCOUNTING_IT` 隔離容器建立 365 筆舊有效基準，執行真正的 `--target mssql`，並驗證 100 筆新資料列、100 個配置鍵、連續 `RPT_SEQ`、`ACTIVE=N` 與 365 筆舊資料未異動。
5. G1 必須在明確交易內執行新舊替換程序並 `ROLLBACK`，確認交易內為新 100 筆 `N→Y`、舊 100 筆 `Y→N` 與 200 筆 audit，且回滾後主表與 log 完全回復。
6. G1 必須清除校務評鑑主表、log 與測試 sequence，確認空狀態，再由乾淨容器狀態完整重跑第二次並取得相同業務結果。
7. 正式 MSSQL 候選列寫入只在 G2 明確核准後執行；啟用、舊列停用與 View DDL 不屬於 G1，仍須等待後續獨立 gate。
8. G2 寫入前必須以純 SELECT 證明 100 筆 `ACTIVE=N` 候選不會改變 live View；若 View 未篩選 `ACTIVE='Y'` 且會增加輸出群組，必須在寫入前停止並要求獨立 View 安全決定。
9. View 安全修正必須先在 production 明示交易中 `ROLLBACK`，驗證套用前、中、回滾後的新連線輸出皆為相同 73 列與相同語意雜湊；正式提交前 `@@TRANCOUNT` 必須為 1，提交及新連線必須為 0。
10. G2 提交後必須以新連線逐列驗證 100 筆、連續 `RPT_SEQ`、來源順序、20 校、分類與值分布、365 筆有效列及 log 不變，且 View 仍為相同 73 列。
11. code page 950 `VARCHAR NAME` 必須同時通過 SQL Server 端 `NVARCHAR` 文字比對與 CP950 原始 bytes 比對；pymssql 直接解碼輸出不得單獨作為驗收結果。
12. G3／G4 正式提交前必須在 production 將受治理 SP 定義與替換執行置於同一明示交易並 `ROLLBACK`；交易內須精確驗證新 100 筆 `N→Y`、舊 100 筆 `Y→N`、200 筆 audit、View 73 列、20 校符合新版來源及 53 校不變。
13. replacement rollback 後必須在同連線及新連線驗證 200 筆目標列、log 與 View semantic hash 完全回復，transaction count 為 0，且預演建立的 SP 未持久化。
14. SQL Server stored procedure definition 的 raw hash 必須保存；canonical 比對只能容許 `CREATE OR ALTER PROCEDURE` header 被伺服器儲存為 `CREATE PROCEDURE`，任何其他差異均停止。
15. replacement 不配置 `RPT_SEQ`；共享 `SEQ_RPT` 的並行漂移只記錄為資訊，不能使目標列、業務鍵、audit、View 或交易邊界的不一致通過。
16. production replacement 操作器必須分離 `preflight`、`commit`、`verify` mode；`commit` 只接受明確核准且 PatchId 相符的 gate request，`verify` 必須由另一個 process 的新連線證明目標列、Patch log、View 與 SP definition hash 等於 commit receipt。

## 操作人員驗證命令

JSON 預寫入會透過 `UniversityQueryService` 對指定環境執行唯讀學校查詢，但不得寫入資料庫。執行前須先依 workflow 建立 evidence ID、確認本機未追蹤連線設定與來源 SHA-256。技專批次命令如下：

```bash
IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT=Production \
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --profile tvedb-cycle2-1150626 \
  --file external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果\(台評會提供\)-1150626_ImportExcel.xlsx \
  --sheet 校務評鑑 \
  --target json \
  --output core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/json-prewrite.json

dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj \
  --filter FullyQualifiedName~InstitutionalEvaluation
```

正式 receipt 必須依 `test` 與 `build` skill 所宣告的 runtime 產生並保存於 evidence；上列 `dotnet` 命令是可讀的等價操作說明，不取代治理 runtime 的 event 證據。

## 參考來源

- [校務評鑑匯入契約](../contracts/institutional-evaluation.contract.yaml)：測試規則與預期值來源。
- [校務評鑑匯入功能測試](../../tests/IPWeb.AccountingImport.FunctionalTests/InstitutionalEvaluationImporterFunctionalTests.cs)：功能測試實作來源。
- [學校查詢服務](../../src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs)：學校代碼查詢邊界。
- [`IE-20260831-1150626-TVEDB-CYCLE2-01`](../../../../core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/README.md)：本批來源、差異與 preflight。
- [`IE-20260713-14-OPERATION` 重建證據](../../../../core/evidence/institutional-evaluation/2026-07-13-14-institutional-evaluation-operation/README.md)：舊 profile 的既有結果與證據限制。
- [校務評鑑認可結果匯入與發布 Workflow](../../../../core/operations/institutional-evaluation-import/README.md)：證據目錄、gate 與操作順序。
