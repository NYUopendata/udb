# 設定模式建立取號及HTTP拒絕映射

WI-06 子成果。新增HTTP案例使用LegacyConsolidatedSql設定，不覆寫read/create/catalog DI；API依公開建構子使用SEQ_RPT。IdentitySession與grant仍是測試替身，不代表正式登入驗收。

## 隔離取號所有權

執行前唯讀確認固定VerificationLegacyConsolidated不存在SEQ_RPT。runner在setup交易以UPDLOCK/HOLDLOCK檢查：若已存在則拒絕採用、不消耗或重設；不存在時新增DESCRIPTION為本輪run的合成列，起始1000000避開其他合成序號範圍，將識別寫入恢復manifest。清理只刪符合ID與本輪DESCRIPTION的列，確認零殘留；沒有改動正式庫或既有序號。這是本地隔離fixture，不是正式序號初始化策略。

## 已驗結果

- 設定式POST建立成功，重送回相同結果，SEQ_RPT僅加1，只有一筆FORM與建立稽核。
- 另一資源ID及requestId嘗試同一期程／階段／表冊：409、REPORT_CONFIG_EXISTS；現有資源讀權限正常核對，沒有新增資料或再取號。
- 已截止期程：400、PERIOD_CLOSED，沒有FORM／LOG寫入或取號。

每個情境獨立期程，先執行再集中斷言；沒有窮舉欄位或以測試數量衡量品質。

## 證據

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log；既有重播、混合交易、權限及故障回滾回歸通過，合成資料與SEQ_RPT清理及schema核對通過。
- `dotnet build /tmp/wi0650-analyzer-q7y_m34n/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log／analyzer-scope.csproj，指定範圍新版CSR/CTR。

本輪未改API產品來源。WI-06-0049記錄的全API既有CSR失敗仍未修復，沒有以本輪範圍掃描覆蓋或改成PASS；接續處理那些診斷，再完成尚未遷移的repository。正式外部服務、歷史資料補正、獨立複核及部署仍待驗收。WI-06 PARTIAL。
