# WI-06 啟動與批次回應 analyzer 修復

Program 改用明確公開 Main 將啟動委派給 VerificationHost instance，HTTP options、404 與健康路由使用具名處理方法，服務註冊與 middleware 順序不變。BatchOperationJson 保留既有呼叫介面，由 BatchOperationProjection instance 負責建構 protobuf Operation、metadata、結果及錯誤；共用唯讀 JsonFormatter 設定不變。原始碼與雜湊保存於 ../analyzer-problem-sources/WI-06-0053。

## 實際驗證

- dotnet build src/verification/src/IP.Verification.Api/IP.Verification.Api.csproj --no-restore -t:Rebuild -m:1 --verbosity quiet -p:UseSharedCompilation=false -p:CustomAfterMicrosoftCommonTargets=/tmp/wi0649-api-analyzers.targets：exit 1，api-analyzer.log。本輪人工維護來源診斷已消除，全 API 尚有生成 BatchOperationReflection 靜態建構子的 CSR003.write.target。
- dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet：exit 0，build.log，完成於 analyzer 重建之後。
- dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore -m:1 --verbosity quiet --filter 'FullyQualifiedName~IdentityTests|FullyQualifiedName~BatchOperation|FullyQualifiedName~BatchAdmissionApiTests'：exit 0，api-tests.log。實際測試 host 啟動、登入拒絕與依賴不可用、已登入未知路由404、批次 pending/done/部分失敗、正式 protobuf Any/Status 格式、清單與授權；Identity/儲存仍為替身。未新增或修改測試，不以案例數作品質指標。

## 生成碼未解事項

research 的 RoslynAnalyzerBase 明確配置 Analyze | ReportDiagnostics，protobuf 檔案標示 auto-generated 仍會受分析。位置與雜湊見 generated-code-finding.json。沒有修改 obj 生成碼、停用 CSR、覆蓋 research 或將失敗改寫成 PASS。這是生成描述符初始化與目前 analyzer 政策的未解邊界，仍須獨立處理；不能聲稱已通過全 API analyzer。

本輪不涉及 SQL schema 或持久化修改，沿用前輪相關驗證，不重跑無關的資料庫測試。WI-06 仍 PARTIAL；下一輪接續 consolidated FORM 設定更新的業務成果，同時保留生成碼診斷為未完成驗收條件。沒有正式庫寫入、寄信、部署或 push。
