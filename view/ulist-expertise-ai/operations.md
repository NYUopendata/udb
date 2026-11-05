# 學術專長審查 CLI 作業

本輪只處理讀案、執行、保存、查詢、續跑及匯出。核價、費用核對、例外確認與交接由人工業務流程處理；不需要報價設定。完整參數及退出碼見 [CLI契約](contracts/cli.md)。

## 執行前

使用已建置的 `ulist`。資料庫須已安裝本案SQL結構；`run` 不會自動安裝。連線字串放在環境變數（下例名稱為 `ULIST_CONNECTION`），API金鑰放 `OPENAI_API_KEY`，均不寫在命令列。

管理者提供兩個檔案，操作者不需逐次輸入方法或模型：

- `ULIST_REVIEW_SETTINGS_FILE`：已確認的方法與模型設定；未指定時讀程式目錄 `config/expertise-review.json`。
- `ULIST_REVIEW_RULES_FILE`：已確認的完整審查準則；未指定時讀程式目錄 `config/expertise-review-rules.json`。

設定格式見 [準備契約](contracts/preparation.md)，不要使用測試準則代替正式準則。另準備已存在、可寫、無符號連結的絕對目錄，保存執行資料；同一RUN續跑沿用該目錄。

## 一次作業

下列 `<…>` 皆須換成實際值；不是可直接執行的預設。年度、批次及預期案件數由業務確認。

```text
ulist expertise-review prepare --year <年度> --section <first或second或third> --source <HEDB或TVEDB或all> --batch <批次ID，多批以逗號分隔> --expected-count <案件數> --actor <操作者> --connection-env ULIST_CONNECTION
```

核對回傳的案例數、方法與模型，保存 `RunKey`。筆數不符時先查核業務範圍，不為通過而隨意更改預期筆數。

```text
ulist expertise-review run --run-key <RunKey> --actor <操作者> --artifact-dir <執行資料絕對目錄> --connection-env ULIST_CONNECTION
ulist expertise-review status --run-key <RunKey> --connection-env ULIST_CONNECTION
ulist expertise-review export --run-key <RunKey> --output <報表路徑.xlsx> --connection-env ULIST_CONNECTION
```

`run` 回傳 `Completed` 且退出碼為0表示本RUN完成；`status` 可核對 `Cases` 與 `CompletedCases`。匯出後核對案件數及需人工複核的內容。AI新備註限75碼點純文字，既有人工規則維持；CLI不會把AI完成當成人工審查完成。

`export` 不呼叫API；省略 `--output` 時輸出「自動化學術專長審查結果.xlsx」。既有檔案預設不覆寫；確定要替換才加 `--overwrite`，程式會先備份。

## 未完成時

| 結果 | 下一步 |
|---|---|
| Partial（2） | 查詢狀態、匯出供人工複核；不把部分成功記為全案完成。 |
| InvalidArguments／ConfigurationUnavailable（3） | 修正參數、部署檔或環境變數後再執行。 |
| Failed／OperationFailed（4） | 查詢狀態與診斷，先確認原因；不能由退出碼推論資料未保存。 |
| CommitOutcomeUnknown（4） | 先依RunKey查核已保存結果，避免直接重做。 |
| ReportPending（5） | 確認輸出目錄、權限與空間後重跑export。 |
| RunBusy／ReviewConflict／ExportExists（6） | 依狀態確認現有程序、資料或檔案；不要同時啟動同一RUN。 |
| Cancelled（130） | 保留執行目錄，查詢狀態後以同RunKey續跑。 |

一般續跑使用原 `run` 命令，沿用凍結設定；成功工作不再送API。Unknown呼叫不會自動重送，須人工確認後使用既有 `--retry-unknown` 契約；不要刪執行資料或另建RUN來繞過未知狀態。拒答及無效結果交人工複核。

既有Python成果承接使用 `import-python report/commit`，另見CLI契約；歷史RUN可查詢及匯出，不能用run重新派工。
