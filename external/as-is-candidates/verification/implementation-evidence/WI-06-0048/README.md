# 既有建立 POST 接合 consolidated repository

WI-06 子成果。既有ReportConfigsController／ReportConfigCreationService未改；測試主機注入LegacyConsolidatedCreationRepository、LegacyConsolidatedConfigurationCatalog及既有read/close repository，執行真實HTTP路由、JWT簽章驗證、VerificationAccess與application授權，再進隔離SQL交易。

Host的Create授權為明確opt-in父期程，原Close情境不自動增加Create權限。建立用repository及目錄同樣opt-in注入，未替換其他未完成持久化服務。runner新增獨立HTTP_CREATE／HTTP_REVOKED／HTTP_FAULT期程，沿用恢復manifest與精確清理。

## 已驗情境

- 同一建立URL與requestId並行POST，兩個HTTP200回應內容相同；後續GET回應相同，包含名稱、OPEN與排序，SQL只留一筆FORM及Add稽核。
- 成功建立後撤銷Create授權，再POST同一requestId為403，原資料及稽核維持一筆；回執不能繞過目前權限。
- 指定合成資源的FORM_LOG trigger拋出51036，POST回500及no-store，不洩漏SQL表名或故障字串；FORM、LOG及序號取號一併回滾。

每個test各自對應冪等、撤權或故障原子性，沒有使用assert後再執行新動作的多階段斷言。

## 命令與範圍

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log。本輪HTTP與既有SQL/HTTP回歸通過；合成資料精確清理及schema驗證通過。
- `dotnet build /tmp/wi0648-analyzer-t8a9wj31/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log／analyzer-scope.csproj，指定來源新版CSR／CTR。

使用本地RSA簽署測試JWT並經實際middleware驗證；IdentitySession固定204替身，IAccessGrantSource為測試授權資料。故此為正式API程式入口對隔離SQL的整合驗證，不是正式IdentityServer/k3s或真實權限驗收。沒有對外寄信或存取正式資料庫。

## 下一步

尚未提供部署設定的consolidated持久化模式；目前靠測試Host明確注入，不能宣稱部署已轉用舊表。接續處理設定式DI與SQL guard，確保未完成服務仍fail closed；並補HTTP截止／重複業務鍵錯誤映射。真實外部服務、歷史資料補正及獨立複核仍待驗收，WI-06 PARTIAL。
