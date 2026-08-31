# 校務評鑑測試設計

## 單元測試

1. 必要標題依宣告順序對應，且學校代碼維持文字格式。
2. 週期值與第三週期契約不一致時，資料列必須遭拒絕。
3. 分類或認可結果不在宣告值集合時，資料列必須遭拒絕。
4. 學校代碼須在 `UniversityQueryService` 查詢前正規化為四碼；找不到或無法解析的學校必須在寫入計畫前停止。
5. 寫入計畫保留來源順序、每一來源列建立一筆目標資料列，並套用所有稽核預設值。
6. 持久化資料模型與 DataTable 的欄位名稱、型別、順序及可為空意圖應符合目標 DDL。

## 功能測試

1. 固定且有效的十校、20 筆活頁簿應產生 20 筆計畫資料列與標準七階段追蹤；來源活頁簿尚待確認。
2. 缺少必要標題時，流程必須在 `ReadSource` 後停止且不得呼叫持久化作業。
3. 重複的週期、學校與分類組合必須在持久化前停止。
4. JSON 目標必須提供輸出路徑且不得產生資料庫副作用。
5. 同時指定乾跑與 MSSQL 目標時，必須傳回固定的目標衝突問題。

## 整合與驗收測試

1. 建立目標資料表、學校參照資料及 `SEQ_RPT`。
2. 將受控的 20 筆活頁簿重播至 JSON，並比較所有目標值的順序；活頁簿受控位置尚待確認。
3. 將同一活頁簿重播至驗收 SQL 資料庫，驗證 20 筆目標資料列、20 個配置鍵、由寫入前最大值之後開始的連續 `RPT_SEQ` 範圍、`HEDB`、`ACTIVE=N`、九筆六年效期結果、一筆三年效期結果及十筆備註；實際驗收紀錄尚待確認。

## 操作人員驗證命令

JSON 乾跑會透過 `UniversityQueryService` 以正規化後的學校代碼查詢，但不得寫入資料庫。執行前請設定本機且不納版控的 `appsettings.local.json`，並提供 `Opendata` 連線對應。來源活頁簿的受控路徑尚待確認；以下 `<來源活頁簿路徑>` 僅為待補的操作參數，不是已驗收的檔案位置。

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --file <來源活頁簿路徑> \
  --sheet 校務評鑑 --target json --output /tmp/institutional-evaluation.json

dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj \
  --filter FullyQualifiedName~InstitutionalEvaluation
```

進行 MSSQL 驗收時，必須使用隔離的驗收連線並明確啟用 `mssql` 目標。在該環境內驗證目標資料列與 `SYS_SEQ` 配置；乾跑不得對正式環境執行。驗收環境連線與執行紀錄尚待確認。

## 參考來源

- [校務評鑑匯入契約](../contracts/institutional-evaluation.contract.yaml)：測試規則與預期值來源。
- [校務評鑑匯入功能測試](../../tests/IPWeb.AccountingImport.FunctionalTests/InstitutionalEvaluationImporterFunctionalTests.cs)：功能測試實作來源。
- [學校查詢服務](../../src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs)：學校代碼查詢邊界。
- 20 筆來源活頁簿、隔離驗收連線及實際驗收紀錄：尚待確認。
