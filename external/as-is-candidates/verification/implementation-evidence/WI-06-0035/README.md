# 完整 HTTP／Repository 的相同 Close 並行請求

新增獨立業務情境：以同一 etag、requestId、原因透過 Task.WhenAll 發出兩個 HTTP Close。實際經過 JWT 驗證、VerificationAccess、Controller、Application、LegacyConsolidatedReportConfigRepository 及 SQL 交易；兩個回應皆 200 且內容完全相同。直接查 FORM 與 LOG，確認 serial=2、Close 稽核只有一筆，不將 HTTP 成功碼單獨當作資料一致性證據。

此案例是代表性並行發送，未強制特定 SQL 鎖等待排程，也不是壓力／負載測試。Identity session、授權來源與測試簽章依前輪仍為替身；未驗正式 IdentityServer。

HTTP 測試拆為 partial 檔案共用既有 host；新增情境使用當次獨立目錄鍵，避免同一期／階段／目錄的有效 UK 與其他案例碰撞。共享 stage fixture 使用交易內 UPDLOCK/HOLDLOCK 的存在檢查，只在缺少時建立；這僅是測試佈置，不改產品期程功能。runner 清理新增目錄並核對當次資料無殘留。未改寫或移除舊問題測試，未新增資料表，未切換正式 DI，未寫現行庫。

命令：

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`：exit 0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py`：exit 0，sql.log；新並行情境、既有回歸與清理通過。
- `dotnet build /tmp/wi0635-analyzer-qkg0lx4a/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`：exit 0，無警告／錯誤。本輪新版 CSR/CTR 範圍見 analyzer-scope.csproj、結果見 analyzer.log，不宣稱全專案通過。

WI-06 PARTIAL。下一輪補 HTTP SQL 失敗的保密回應及交易回滾；正式外部服務證據、其他建立／更新／清單 Repository 遷移與獨立複核尚未完成。
