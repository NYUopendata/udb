# Close 提交後重送與並行請求

本輪沿用 FORM 與 FORM_LOG，未新增資料表。新增獨立業務情境：

- 首次 Close 提交後，以另一連線及新協調器重送，回傳原 serial/rowversion，且只保留一次 Close 稽核。
- 兩個獨立連線並行提交相同請求，結果為一次 Written、一次 Replayed，回傳相同版本且只寫一次稽核。

並行情境使用 Task.WhenAll 發動，未控制特定 SQL 鎖等待順序；不將此證據宣稱為所有排程壓力測試。新連線重送不是程序重啟測試。

## 隔離資料與清理

測試 runner 先驗證固定 VerificationLegacyConsolidated 容器結構。每次執行產生隨機 WI06_RUN 識別，放入合成 FORM 的 FORM_KEY。測試使用受限服務帳號；結束時 runner 才以既有容器管理連線，在交易內只清理該識別且 TRX_USER_KEY=WI06 的 FORM_LOG 與 FORM，確認當次 FORM 已清空。未放寬服務帳號刪除歷史的權限，未操作現行資料庫或其他執行的資料。

## 驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`：exit 0，無警告或錯誤。
- `python3 src/verification/tools/run_consolidated_sql_tests.py`：exit 0；上述情境及既有版本衝突、回滾與權限檢查通過；當次合成資料清理成功。原始結果見 sql.log，數量僅供執行範圍對帳，不是品質指標。
- `dotnet build /tmp/wi0629-analyzer-2c_s3tnv/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`：exit 0。analyzer-scope.csproj 保存實際範圍，使用 WI-18-0022 新版 CSR/CTR；結果見 analyzer.log。本輪範圍通過不代表全專案 analyzer 驗收。

跨主體、回執過期、程序重啟、正式 HTTP Repository 接線與完整業務授權／期程流程尚未驗證。保留期 5 分鐘只是 fixture。WI-06 維持 PARTIAL；下一步補齊回執邊界與正式 Repository 接線，不宣稱功能結案。
