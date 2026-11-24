# Verification API

資訊公開表冊檢核遷移的獨立.NET 10服務，沿用repository目前現代專案的SDK式專案、nullable、xUnit及slnx慣例。此目錄不引用.NET Framework專案或CLI報表匯入程式。業務範圍依[需求](../../external/as-is-candidates/verification/review/02-requirements-and-flow.md)，進度依[state](../../external/as-is-candidates/verification/state.json)。

## 建置與測試

從repository根目錄：

```sh
dotnet build src/verification/Verification.slnx --nologo
dotnet test src/verification/Verification.slnx --nologo --no-build
dotnet build src/verification/Verification.Sql.slnx --nologo
python3 src/verification/tools/run_sql_tests.py --results-directory /tmp/verification-sql-results
dotnet run --project src/verification/src/IP.Verification.Api --no-build --urls http://127.0.0.1:5089
```

本輪驗證SDK 10.0.402；測試套件版本固定於csproj。WebApplicationFactory測試真實ASP.NET pipeline，以測試組件注入故障Controller；故障路由不編譯進API。一般Api.Tests是HTTP pipeline與合成依賴驗證；獨立Sql.Tests另含Close的HTTP到真實隔離SQL交易測試。兩者都不是正式IdentityServer或完整業務驗收。

`dotnet run` 前必須由環境提供 [Identity 設定](contracts/identity.md)；缺漏或不合法時拒絕啟動。測試自行提供合成公鑰、token及session HTTP替身，不需正式設定或資料庫。

## 目前提供的行為

- GET `/_health/live`回200及`{"status":"alive"}`，只代表程序存活，不代表資料庫、身分服務或業務已就緒。
- 除明確匿名的liveness外，預設要求有效身分。未驗證的請求（含未知路由）回401；已驗證的未映射路由回404、NOT_FOUND及ROUTE_NOT_FOUND。已提供下列Create、Get、List、Update、Close、Initialize及核章前Respond／Withdraw入口，其餘未實作路由仍回404。
- GET `/v1/verificationPeriods/{period}/schoolVerifications/{school}` 提供校級完整進度、核章狀態與觀測時間，須明確配置進度時效；未知證據不回假計數，詳見[校級進度入口](contracts/school-progress-http.md)；[SQL 逾時及恢復](contracts/school-progress-failures.md)已在隔離容器驗證。
- GET `/v1/verificationPeriods/{period}/schoolVerifications` 提供目前授權學校的完整進度分頁，包含未開始及零適用學校；須同時啟用進度與分頁配置，詳見[全校進度清單入口](contracts/school-progress-list-http.md)。
- POST `/v1/verificationPeriods/{period}/schoolVerifications:initialize` 從伺服器完整來源一次建立本期學校名單與待檢集合；需精確管理能力、明確來源時效及儲存配置，禁止覆寫既有資料。詳見[初始集合入口](contracts/initial-school-assignment-http.md)。
- GET `/v1/verificationPeriods/{period}/stages` 與 `/v1/verificationPeriods/{period}/reportConfigs` 提供目前可讀設定的分頁清單，需明確配置分頁政策與共用金鑰；詳見[清單入口與配置](contracts/configuration-lists.md)。
- POST `/v1/verificationPeriods/{period}/stages`以必填query verificationStageId及明確帶時區的openTime／closeTime建立初始階段；GET `/v1/verificationPeriods/{period}/stages/{stage}`依參與權限讀取。詳見[期程入口](contracts/initial-stage.md)，既有期程不覆寫或重開。
- POST `/v1/verificationPeriods/{period}/reportConfigs`建立目錄查核後的設定；body為report／section／displayOrder，query可提供reportConfigId與requestId；詳見[建立入口](contracts/create-report-config-api.md)。預設目錄未配置時拒絕。
- GET `/v1/verificationPeriods/{period}/reportConfigs/{config}`取得目前設定及etag，要求獨立讀取能力，詳見[設定查詢](contracts/get-report-config.md)。
- PATCH `/v1/verificationPeriods/{period}/reportConfigs/{config}` 以精確Update能力、etag與query updateMask調整排序；無變更保留版本及時間，更新與稽核同交易。詳見[更新入口](contracts/report-config-update.md)，不修改學校集合或作業狀態。
- POST `/v1/verificationPeriods/{period}/reportConfigs/{config}:close`經精確管理能力及Application重驗權後關閉指定作業，保留學校完成／未完成事實；詳見[Close API與隔離設定](contracts/close-api.md)。預設權限及儲存未配置時拒絕，不會開放任意管理操作。
- POST `/v1/verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}:respond` 與 `:withdraw` 提供核章前回報／撤回，使用精確校方操作權與既有原子交易；詳見[命令入口](contracts/pre-upload-check-http.md)，重送仍須驗權，核章後流程待接合。
- Udb profile驗證RS256、issuer、audience、期限、唯一sub／auth_ver／user_key，再向固定session端點查證。session回401拒絕身分；其他非204、連線或逾時失敗回503，不離線放行。權限政策拒絕回403；身分成功不代表具有表冊權限。
- MVC請求解析／模型驗證失敗回400、INVALID_ARGUMENT及REQUEST_INVALID；不回傳輸入值或解析器原始訊息。
- 尚未送出回應時的未處理例外回500、INTERNAL及INTERNAL_ERROR，提供追蹤識別、no-store與中文訊息；Development也不把內部例外輸出給客戶端。已開始回應或用戶取消不偽造完整成功／錯誤回應。

上述錯誤使用`error.code`（HTTP碼）、`status`、英文`message`及`details`；必含ErrorInfo與zh-TW LocalizedMessage。邏輯domain採`verification.udb`，不是正式DNS或已部署服務宣告。模型驗證目前只給通用request欄位違規，業務欄位、驗權及其他HTTP錯誤的映射隨對應切片加入；不宣稱全部AIP或AC已通過。

## 依賴與實作界線

WI-08 已新增[核章前單筆檢核／撤回規則](contracts/pre-upload-check-policy.md)：使用完整鎖定快照與明確未曾核章事實產生轉移計畫，保留問題備註與歷史、驗版本及期程。[schema v8 核章歷史事實](contracts/signature-write-facts.md)區分未知、未曾核章與已核章；舊列維持未知，新初始化同交易建立未曾核章事實且重送不重設。[核章前 Respond／Withdraw 交易](contracts/pre-upload-command-persistence.md)已接合完整集合／期程／核章歷史規則與原子歷史、要求版本、稽核及 receipt；[精確授權應用層命令](contracts/pre-upload-check-commands.md)已驗證回報／撤回及重送驗權、輸入與結果契約；[HTTP／DI 與 OpenAPI](contracts/pre-upload-check-http.md)已接合核章前操作；[原生未曾核章事實與校級進度](contracts/native-submission-progress.md)已接合初始化、回報及撤回後的紅黃狀態；上傳後解鎖、歷史查詢與正式驗收仍待完成。

首批四個第一階段查詢的 [OpenAPI 候選與審查界線](contracts/README.md)、[後續HTTP案例](contracts/first-read-test-plan.md) 已可閱讀；校級 Get／List 已映射，ReportCheck 兩個讀取操作也已提供隔離驗證candidate。Contracts專案提供精確的資源名稱解析，拒絕其他路徑與不合法ID，解析成功不代表通過授權。文件檢查命令見契約README。

**持久化只有一條路徑**：舊表補強（`VerificationPersistence:Mode=LegacyConsolidatedSql`），見[單一持久化路徑](contracts/legacy-consolidated-runtime.md#單一持久化路徑2026-11-24-起)；原型 IsolatedSql 入口已移除，下列描述原型的內容僅為歷史紀錄。Close API先前於原型以IsolatedSql配置與實際Repository接合；沒有正式DB模式、自動migration、內建帳密、SMTP、檔案儲存或登入端點。設定Create／Get已提供；[初始期程Create／Get用例](contracts/initial-stage.md)已完成HTTP與隔離SQL接合／升版驗證；正式目錄adapter仍未提供。[設定List用例與隔離SQL](contracts/configuration-lists.md)已提供精確集合／逐筆讀權、篩選排序及加密分頁；List HTTP／DI與OpenAPI已接合，正式授權來源及部署配置仍待驗收。[校級進度讀取用例](contracts/school-progress-read.md)已接合校級讀權、完整快照核對、截止原因及明確新鮮度政策；其[SQL完整快照讀取](contracts/school-progress-sql.md)與[Get HTTP](contracts/school-progress-http.md)已接合；核章確認來源預設未配置，資料列不能直接證明檔案有效；[schema v5](contracts/progress-snapshot-persistence.md)已新增保留歷史的適用集合及核章觀測證據，未知舊列不回填。[全校進度清單用例](contracts/school-progress-list.md)已提供完整名單來源契約、集合／逐校授權及分頁，[schema v6期別名單](contracts/period-school-roster.md)已提供版本／成員／統計代碼及未知與明確零校的區分；[SQL清單](contracts/school-progress-list-sql.md)已在同一交易核對完整名單、授權交集與共同校級快照；[清單HTTP／DI](contracts/school-progress-list-http.md)已接合明確進度／分頁配置與產品入口驗證。[初始完整集合HTTP／DI](contracts/initial-school-assignment-http.md)已接合來源完整性與隔離SQL原子建立；正式名單來源與進行中適用集合調整仍待完成；核章前學校回報已接合上述命令入口。Infrastructure已有僅可連專用容器的[schema migration與SQL測試](contracts/persistence.md)，SQL測試須另執行，不能以一般API測試通過代替。WI-05已完成身分消費端與[資源授權判斷](contracts/resource-authorization.md)的合成驗證；正式授權adapter尚未接合，預設拒絕取得資源，真實IdentityServer接合仍待完成；WI-06已建立隔離候選schema與[回報Repository一致交易](contracts/response-persistence.md)，核章前完整命令與API由WI-08接合，核章後流程仍待完成；之後依[切片](../../external/as-is-candidates/verification/migration/slices.md)實作。主機、parser及身分測試不代表檢核功能完成。

來源依據：既有[API契約](../../external/as-is-candidates/verification/review/03-api-contract.md)、[Google AIP-193](https://google.aip.dev/193)、[ASP.NET整合測試](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0)與[錯誤處理](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0)，查閱日期2026-11-18。本輪採用上述錯誤子集及測試主機，沒有宣稱Google認證或正式接合。
