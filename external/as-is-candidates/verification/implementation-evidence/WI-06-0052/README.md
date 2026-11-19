# WI-06 控制器 analyzer 修復

ConfigurationListsController 原捕捉 page 的內嵌 callback 改為具名 ProjectStages/ProjectConfigs，整頁作為輸入，仍只在 Success 時映射資源與 nextPageToken。InitialSchoolAssignmentsController.Parse 與 SchoolApplicabilityChangesController.TryParse 是寫入 out 參數的 HTTP 解析操作，改為 controller instance 方法；JSON 格式、重複欄位、未知欄位及 requestId 判準不變。沒有改成不受檢查的 suppression，原始碼與來源雜湊保存於 ../analyzer-problem-sources/WI-06-0052。

## 驗證

- 全 API CSR：dotnet build src/verification/src/IP.Verification.Api/IP.Verification.Api.csproj --no-restore -t:Rebuild -m:1 --verbosity quiet -p:UseSharedCompilation=false -p:CustomAfterMicrosoftCommonTargets=/tmp/wi0649-api-analyzers.targets，exit 1。api-analyzer.log 已無這三個控制器診斷；仍有 Program、BatchOperationJson 與生成 protobuf 的既有診斷，不能宣稱全專案通過。
- 正常建置：dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet，exit 0，build.log；在 analyzer Rebuild 完成後恢復產物。
- API：dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore -m:1 --verbosity quiet --filter 'FullyQualifiedName~ConfigurationList|FullyQualifiedName~InitialSchoolAssignment|FullyQualifiedName~SchoolApplicability'，exit 0，api-tests.log。涵蓋資源與下一頁、過濾排序、重複輸入拒絕、逐層授權、初始化重送與適用集合規則。
- 實際 HTTP 與 SQL：python3 /tmp/wi0652-sql.py，exit 0，sql-http.log；命令完整保存為 sql-http-runner.py。使用既有 manage.guard 固定本地容器及 VerificationMigration 合成資料，未寫正式庫。InitialSchoolAssignmentSqlTests.Product_http 範圍驗證調整單校適用集合、重送、撤權、截止／版本衝突及故障拒絕。Identity/來源仍為替身，未宣稱正式接合。

既有測試原碼未修改，沒有新增排列組合案例。WI-06 仍 PARTIAL；下一步修復 Program 與 BatchOperationJson 診斷、查明生成碼分析邊界，再續接 consolidated 設定更新。正式輸出與獨立複核尚未完成。
