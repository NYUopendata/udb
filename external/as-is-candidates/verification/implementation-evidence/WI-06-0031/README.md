# 既有 FORM 設定讀取

新增 internal LegacyFormConfigurationReader，在呼叫者的連線／選用交易內，以 QA_OPENDATA_STAT_KEY 與 PERIOD_KEY 查詢 ACTIVE=Y 的 FORM。查詢使用參數與既有精確鍵 UK；讀取後再精確比較鍵值，避免 SQL collation 的大小寫／尾端空白等值將不同資源識別混用。

回傳既有 FORM_KEY、serial、ROW_VERSION、CLOSED_AT_UTC；First/Second 映射為 first/second，Processing/Finished 映射為 OPEN/CLOSED。未知或 NULL 狀態明確失敗，不假造開放狀態；關閉時間保持 UTC，舊列缺值保留 null。沒有從 TRX_DATE 猜測建立時間、沒有新增欄位或表。

## 驗證

- 實際 Close 後讀回 CLOSED、serial=2、新版本及 UTC 關閉時間。
- 同一 FORM 鍵放在另一個期程查詢時不回傳資料。
- NULL 舊狀態不被當作 OPEN。

fixture 全部使用固定 VerificationLegacyConsolidated 的交易合成資料並回滾；原有 Close／回執情境一併執行。未改寫原測試來源，未連現行資料庫。

命令與結果：

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`：exit 0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py`：exit 0，sql.log，runner 清理完成。
- `dotnet build /tmp/wi0631-analyzer-lcelucfg/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`：exit 0，analyzer.log。本輪新版 CSR/CTR 範圍見 analyzer-scope.csproj，未宣稱全專案通過。

## API 接線界線

這是 Repository 使用的實際 SQL 讀取元件，尚未註冊 HTTP DI，也尚未實作完整 IReportConfigRepository。保留 LegacyFormConfiguration 中的原始鍵，尚未冒充公開 ReportConfigSnapshot。

reference-schema.sql 顯示 FORM_KEY 為 nvarchar(100)，而 ResourceIdentifier 限小寫英數／連字號、最多 63 字元。因此不能將任意 FORM_KEY 直接當 API reportId、截短或轉小寫；既有 API 名稱與 catalogue 的關係需一併映射。期程存在性、catalogue 對應與完整 DTO 時間來源須在 Repository 接線補齊；本輪只驗 FORM 的期程範圍，沒有宣稱驗過 SYS_B_PERIOD 關聯完整性。

下一輪查核 catalogue 資源命名與既有業務鍵來源，實作無額外純 ID 表的名稱映射，再整合完整 Repository 的讀取與 Close 原快照重播。WI-06 PARTIAL，HTTP、正式資料補正及獨立複核未完成。
