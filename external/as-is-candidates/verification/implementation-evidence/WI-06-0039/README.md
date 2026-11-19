# 資源 ID 與設定快照接線

FORM 資源讀取改以 `(PERIOD_KEY,RESOURCE_ID)` UK 查到原 QA_OPENDATA_STAT_KEY；公開 ID 不再強制解碼成 12 字元舊鍵。期程及 report catalogue 仍用既有可逆名稱。精確鍵檢查及有效列限制保留，查詢參數長度與型別對應資料欄位。

Close 先鎖階段，再以 RESOURCE_ID 取得 FORM 更新鎖，沿用原協調器以舊鍵處理交易／稽核。writer 同時設定 UPDATED_AT_UTC，並將 RESOURCE_ID、DISPLAY_ORDER、CREATED_AT_UTC、UPDATED_AT_UTC 複製到 FORM_LOG；歷史回應核對資源名稱並只讀該 LOG 的排序與時間，不用現在 FORM 的值代填。

既有 ConfigurationReader 回傳排序及 UTC 時間，ResourceReader 對應 ReportConfigSnapshot。未知歷史值仍為 NULL；新 Close 的更新時間與 CLOSED_AT_UTC 使用同一 SQL UTC 時刻。沒有新增資料表、欄位或 FK，本輪使用前輪 form-config-1。

## 驗證

- Repository 以明確 63 字元 ID 操作仍保留 12 字元舊主鍵。Close 後將目前排序改為 99、更新時間改變，再重送同請求：回應仍為原排序 7、原建立／更新時間與原版本；目前 FORM 則具有新版本／排序。
- 既有 HTTP 並行 Close 與稽核故障案例改用 63 字元 ID：路由、驗證、授權替身、Repository 到 SQL 全路徑通過，包含相同回應／單次稽核及失敗回滾。
- 舊編碼名稱 fixture 明確保存既有 RESOURCE_ID，仍能讀取／Close；舊列未知時間 fixture 保留 NULL。

測試修改前原碼與對照見 ../test-problem-sources/WI-06-0039/README.md。沒有增加窮舉參數或以案例數量宣稱品質。

最終命令：`dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`、`python3 src/verification/tools/run_consolidated_sql_tests.py`、`dotnet build /tmp/wi0639-analyzer-q3_ms45s/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`，均 exit 0，見 build.log、sql.log、analyzer.log。新版 CSR/CTR 範圍見 analyzer-scope.csproj，非全專案驗收；SQL 清理、臨時觸發器移除與 schema 核對通過。

WI-06 PARTIAL。本輪完成新增欄位的 GET／Close／回執接線，不代表 POST 建立表冊已完成。下一輪查核舊鍵序號分配並實作 Create 交易、catalogue 同交易重驗及建立回執。正式 IdentityServer、其他更新／清單 Repository、正式補正與獨立複核仍待完成；未寫現行資料庫、不切換全域 DI。
