# 建立表冊所需的既有目錄介接

新增 LegacyConsolidatedConfigurationCatalog 實作 IConfigurationCatalog，以既有可逆名稱還原 SYS_B_PERIOD.PERIOD_KEY 與 SBR_REPORT_DISPLAY.REPORT_DISPLAY_KEY，在 Serializable 交易內讀取。精確鍵不符不混用；查到多筆引用則回目錄不可用。SQL 例外轉為既有 CatalogUnavailableException，不把資料庫細節傳給 Application。

建立資格依已分析的 QaOpenDataStatFormController.BeforeAddorUpdate：期程 ACTIVE=Y；表冊 ACTIVE=Y 且 DISPLAY_ON_OPENDATA 為 Current 或 Test。First／Second 是該入口提供的兩個階段，映射為 first／second；是否已設定該階段及是否仍可作業，仍由建立 Repository 在交易內驗證，不由目錄代替期程政策。

Revision 為來源鍵、serial、年度／學期及實際資格欄位的確定性摘要，不僅依賴可能漏遞增的舊 serial。這是來源快照識別，不新增資料表／版本欄位，也不取代交易內重新核對資格。internal ReadAsync 可供後續建立 Repository 在同一交易重新讀取。

## 驗證

- 有效期程與 Current 目錄回可選、兩階段及非空來源版本。
- 未設定公開選取狀態的目錄仍可識別，但不能作為新建表冊的合格來源。

runner 只把當次合成主目錄設為 Current；其他隔離案例與清理流程維持，未寫現行資料庫。

命令：`dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`、`python3 src/verification/tools/run_consolidated_sql_tests.py`、`dotnet build /tmp/wi0637-analyzer-2q4usqgh/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`，最終均 exit 0。見 build.log、sql.log、analyzer.log；新版 CSR/CTR 範圍見 analyzer-scope.csproj，非全專案驗收。

## 建立入口的下一個結構缺口

ReportConfigCreationService 允許客戶端指定符合 ResourceIdentifier 的設定 ID（最多 63 字元），省略時也會產生 32 字元 GUID。既有 QA_OPENDATA_STAT_KEY 則只有 12 字元；前輪可逆 l 前綴名稱只能表示已有舊鍵，不能直接滿足任意合法的建立 ID。DisplayOrder 也是建立／更新 API 欄位，舊 FORM 沒有對應欄位，目錄 REPORT_SEQ 是跨期共用順序，不能直接挪用。

後續應以 FORM 本身的必要增強欄位容納公開資源 ID 與期別設定排序，保留原主鍵與有效業務 UK；不新增純 ID 對照表、不截短使用者 ID、不默默收窄 API 契約。這是待實作的技術缺口，不代表欄位已新增或正式 schema 已驗收。建立時間、更新時間及歷史回執需同時核對，不能只補欄位而遺漏歷史重播。

本輪只交付實際目錄 adapter，尚未接入建立 HTTP DI 或實作舊表 CreateAsync。WI-06 PARTIAL；下一輪先落實必要 FORM 增強與對應 migration，再接建立交易。正式 IdentityServer、資料單位補正及獨立複核仍待驗收。
