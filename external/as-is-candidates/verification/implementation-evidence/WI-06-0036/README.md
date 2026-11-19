# HTTP Close 稽核寫入故障與交易回滾

runner 在固定隔離 VerificationLegacyConsolidated 中，建立隨機具名 AFTER INSERT 觸發器；僅當 inserted.CLOSE_REASON 等於本次 UUID 產生的識別時 THROW 51036。其他合成請求不受影響。觸發器識別與字面值皆由 runner 生成，沒有外部輸入進入 DDL。

HTTP 故障案例使用真正的 Controller／Application／FORM Repository／SQL 交易。在 FORM 更新後的 LOG INSERT 階段注入錯誤，驗證 HTTP 500、Cache-Control no-store、回應沒有 SQL 表名或故障訊息；重新讀取完整 ReportConfigSnapshot 與原值相等，SQL serial 仍為 1，LOG 計數為 0。未將預期的注入錯誤當作正常關閉成功。Identity session 與授權資料仍為明示替身。

## 清理與中斷恢復

runner 在建立觸發器前寫入不含憑證的 `/tmp/verification-consolidated-WI06_RUN_*.json`，記錄本次資料庫、執行識別、合成 catalogue／report 鍵與觸發器名。setup 的目錄及觸發器同交易提交；finally 精確移除該觸發器與本次資料，再執行既有完整 schema verify，成功後才刪除恢復檔。若中斷或清理失敗，恢復檔保留；必須先核對實際 container／DB、具名物件與鍵再恢復，不直接重跑或刪除其他批次資料。

未放寬服務帳號 DDL 權限，未修改正式資料。觸發器只由既有隔離管理連線佈置及移除，完整 schema 校驗在注入前後執行。本輪最終清理與 schema verify 均通過。

## 驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`：exit 0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py`：exit 0，sql.log；新故障情境、既有 HTTP／SQL 回歸與清理通過。
- `dotnet build /tmp/wi0636-analyzer-oq652yog/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`：exit 0，無警告／錯誤。新版 CSR/CTR 範圍見 analyzer-scope.csproj，結果見 analyzer.log，未宣稱全專案通過。

此證據涵蓋單次稽核 INSERT 失敗，不涵蓋斷線、死鎖重試、程序重啟或所有 SQL 故障類型。未以測試數量推論品質，未做窮舉。

WI-06 PARTIAL。GET／Close 的隔離讀寫、授權撤回、並行及稽核失敗已有對應證據；正式 IdentityServer、其他建立／更新／清單 Repository、正式來源補正及獨立複核未完成。下一輪接續 catalogue 與建立表冊入口的既有 FORM 對應，避免只切換部分入口而讀寫不同資料庫。
