# 既有 FORM Repository 的 HTTP 接合證據

新增隔離 WebApplicationFactory host，使用現有 Program／ReportConfigsController／JWT 驗證／VerificationAccess／ReportConfigurationService，僅在測試 DI 將 IReportConfigRepository 換成 LegacyConsolidatedReportConfigRepository。其他 persistence 維持 Unconfigured，未切換全域正式設定，不讓建立／更新入口繼續寫入不同原型庫。

業務情境：有管理權限時 GET 讀回 etag，Close 成功；撤銷管理權限後以相同 requestId 與內容重送，HTTP 回 403，SQL FORM 保持 CLOSED。這證明重送仍須通過當次授權，不會因已存在回執而繞過管理權限。

依賴界線：HTTP routing、JWT 簽章驗證、Controller、Application authorizer 及 SQL Repository 為實際程式；JWT 由測試 RSA key 簽發，Identity session 與 IAccessGrantSource 為明示替身，未連正式 IdentityServer，也未寄信。WebApplicationFactory 使用 in-process HTTP server，非 k3s 或外網部署驗收。

runner 為此情境佈置獨立合成 report catalogue 鍵，與共用期程／帳號同屬本次隨機執行資料；測試只新增第一階段 FORM，避免與前輪第二階段及其他 rollback fixture 的有效業務 UK 衝突。結束按精確鍵與執行標記清理並核對無殘留；未放寬服務 SQL 權限。

## 驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`：exit 0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py`：最終 exit 0，sql.log；HTTP 情境與既有資料層情境通過，清理完成。
- `dotnet build /tmp/wi0634-analyzer-5imz2kd7/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`：最終 exit 0，無警告／錯誤。範圍及新版 CSR/CTR 設定見 analyzer-scope.csproj，結果見 analyzer.log。不是全專案 analyzer 驗收。

首次掃描的 host lambda 診斷與臨時專案版本衝突均已修正，原碼／初始輸出見 ../test-problem-sources/WI-06-0034/README.md。修正後重新建置與執行 SQL／HTTP 情境，未改測試目的或規避診斷。

WI-06 PARTIAL。尚缺新 Repository 的完整並行／SQL 故障映射、正式 IdentityServer 證據，以及建立／更新／清單等其他 Repository 遷移。下一輪處理完整 Repository 並行重送及 HTTP 失敗回應，不能以前輪較小的協調器測試代替這些範圍。
