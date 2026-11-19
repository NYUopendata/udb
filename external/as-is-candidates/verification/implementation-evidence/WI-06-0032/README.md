# 既有業務鍵到 API 資源名稱

查核 legacy QaOpenDataStatFormController.BeforeAddorUpdate：FORM_KEY 來源是 SBR_REPORT_DISPLAY.REPORT_DISPLAY_KEY（varchar(12)），不是 REPORT_ID 或顯示名稱。SYS_B_PERIOD.PERIOD_KEY、QA_OPENDATA_STAT_KEY 也為 12 字元鍵；FORM.FORM_KEY 的 nvarchar(100) 容量不能推導業務鍵必須截短。

新增 LegacyResourceIdentifier：`l` 前綴＋嚴格 UTF-16LE 的小寫十六進位，最長 49 字元，符合目前 ResourceIdentifier 的 63 字元小寫英數規則。可逆、無對照表、不改舊資料；大小寫與 Unicode 不互相混用。解碼後重新編碼核對 canonical 表達，無效 UTF-16 與非 canonical 編碼拒絕。這是本地遷移候選名稱規則，非既有正式 API ID 的重新命名；正式切換前須一併確認 API/catalogue 使用一致策略。編碼不提供授權或保密。

新增 LegacyFormResourceReader：解碼期程與 FORM 資源鍵，呼叫既有 FORM reader，再核對 SYS_B_PERIOD 與 SBR_REPORT_DISPLAY 的精確引用。引用缺失、歧義或容量不符明確失敗；未額外新增 FK／Binding 表。回傳 ReportConfigSnapshot 的 name、reportId、stage、state、rowversion ETag、ClosedAt。沒有可靠來源的建立／更新時間及排序維持 null；不從舊 TRX_DATE 猜造。

呼叫者須提供交易以保持多次讀取的一致性；本輪測試使用 Serializable。尚未完整實作 IReportConfigRepository、Close 原快照重播與 HTTP DI。來源 catalogue 的階段適用／可建立規則不是本輪讀取既有設定的範圍。

## 驗證與修復

- 可逆名稱保留大小寫及 Unicode，大小寫不同鍵不碰撞。
- canonical 資源透過既有 FORM／period／catalogue 讀回 OPEN 設定，沒有純 ID 表。
- 孤兒 catalogue 引用不被包成有效資源。

首次 SQL 執行因 fixture 用服務帳號寫唯讀目錄而失敗（SQL 229）；錯誤原碼及對照見 ../test-problem-sources/WI-06-0032/README.md，原始輸出見 initial-sql-failure.log。修正為隔離 runner 先佈置、後清理當次目錄，未放寬服務權限。最終 SQL 及 runner 精確清理檢查通過；案例數量只供執行對帳。

命令：`dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`、`python3 src/verification/tools/run_consolidated_sql_tests.py`、`dotnet build /tmp/wi0632-analyzer-tl35twr0/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`；最終皆 exit 0，分別見 build.log、sql.log、analyzer.log。analyzer-scope.csproj 保存本輪新版 CSR/CTR 範圍，不代表全專案通過。

現行庫未寫入。WI-06 PARTIAL；下一步整合此讀取至 IReportConfigRepository，將 Close 回執從 FORM_LOG 還原原設定快照並驗證同一資源讀寫。完整 HTTP、正式來源對帳、獨立複核尚未完成。
