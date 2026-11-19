# 聚合控制檢核／撤回與核章失效

正式責任與已接線範圍見 src/verification/contracts/verification-work-aggregate.md。原本static policy決定的時間、版本、回報狀態及計數轉移已搬到BCL-only Domain；SQL先前自行以root.HasSubmitted選擇失效證據，改為消費聚合的InvalidateSignature效果。讀取Service的共享投影移出，供資料對映與查詢使用，不再讓命令呼叫讀取Service。

## 證據

- domain-red.log：新聚合介面可編譯但業務方法尚未實作時，VerificationWorkTests行為失敗（exit1）。不是編譯失敗；實作後同情境通過。最初使用SchoolState整個record比較，實作後調整為要求版本與逐項CheckState比較，避免唯讀集合參照相等替代業務判準。
- dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet：exit0，build.log。
- dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-build --verbosity quiet --filter 'FullyQualifiedName~VerificationWorkTests|FullyQualifiedName~PreUploadReportCheckPolicyTests|FullyQualifiedName~ReportCheckRead|FullyQualifiedName~ReportCheckList|FullyQualifiedName~VerificationSummary'：exit0，domain-green.log；領域情境與原快照、查詢、總表回歸。
- python3 /tmp/wi0656-sql.py：exit0，sql.log；完整guard與filter保存為sql-runner.py。只寫固定本地VerificationMigration合成資料；選取既有回報撤回、跨目標隔離、併發、SQL/HTTP故障、資料重驗及核章後修改情境。未修改那些SQL案例原碼。
- dotnet build /tmp/wi0656-analyzer/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false：exit0，analyzer.log；Domain與新增領域案例CSR/CTR範圍見analyzer-scope.csproj。
- 完整Application Rebuild，CustomAfterMicrosoftCommonTargets=/tmp/wi0656-app-analyzers.targets：exit1，application-analyzer.log／application-analyzer-final.log。新CheckWorkRestoration與ReportCheckSnapshotProjection無診斷；本輪清單投影的既有CSR001已改具名映射並消除。其他既有BatchExecution、SourceChangePairValidation、InitialSchoolAssignment、ReminderStatusRead、ReportConfigUpdate、SchoolApplicabilityChange及Unlock相關Service仍有CSR診斷。不能再用「只剩protobuf生成碼」描述全程式；那只適用先前API層掃描。這些檔案本輪未變，不把它們當成新增Domain失敗，也不宣稱整體通過。

舊政策測試完整原碼見 ../test-problem-sources/WI-06-0056；只改接點呼叫，保留既有判準。新增模型沒有SQL/HTTP/檔案依賴。沒有新增資料表、資料庫升版、正式寫入、寄信、部署或push。WI-06仍PARTIAL；下一步將列印核章的全表完成條件與核章上傳狀態納入同一聚合，移除外部業務協調，並處理對應analyzer缺口。
