# WI-06-0057 核章資格與上傳生命週期收斂

聚合以完整適用集合判斷列印資格，接受經I/O驗證的完整核章組後產生已提交版本；SQL保存消費聚合狀態。檢核修改使已提交版本失效。沒有新增表，也沒有正式資料寫入。

## 驗證

- domain-red.log：編譯成功，未實作行為失敗，退出1。
- build.log：Verification.Sql.slnx正常建置退出0。
- api-domain.log：VerificationWork、VerificationSummary、SignatureUpload範圍執行通過，退出0；新增案例涵蓋不完整載入不能列印、列印不完成、完整上傳、截止、缺檔、上傳後修改失效、第二階段不核章。
- sql-runner.py / sql.log：固定本機容器VerificationMigration，以合成資料驗證未全校完成不能列印、真實HTTP下載、部分檔案失敗、截止前重傳、上傳後修改、稽核故障與跨截止交易回滾，退出0。外部Identity仍為替身。
- analyzer-scope.csproj / analyzer.log：Domain及新增領域測試CSR/CTR，退出0。
- application-analyzers.targets / application-analyzer.log：修正前完整Application CSR退出1，保留原始診斷。application-analyzer-final.log：修正後完整Application CSR退出0，沒有停用或抑制規則。解析直接回傳資料、集合驗證移除不必要委派、清單版本使用明確投影；未增加服務層或移動責任以繞過掃描。
- 擴大API回歸涵蓋批次執行、初始指派、來源變更、適用集合、提醒狀態與設定更新；SQL增加解鎖建立及分頁／截止狀態，均退出0。原有測試程式未修改。

API測試命令：dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore -m:1 --verbosity quiet --filter 'FullyQualifiedName~VerificationWork|FullyQualifiedName~VerificationSummary|FullyQualifiedName~SignatureUpload|FullyQualifiedName~BatchExecutionService|FullyQualifiedName~InitialSchoolAssignment|FullyQualifiedName~SourceChangePairValidation|FullyQualifiedName~SchoolApplicabilityChangeService|FullyQualifiedName~ReminderStatus|FullyQualifiedName~ReportConfigUpdate'
SQL命令：python3 external/as-is-candidates/verification/implementation-evidence/WI-06-0057/sql-runner.py（憑證由既有本機guard讀取，不輸出）。Analyzer harness複製至/tmp獨立目錄建置；Application以CustomAfterMicrosoftCommonTargets載入附檔並Rebuild。

## 尚未滿足

完整Application診斷已修復並重驗通過，準備本輪原子提交。WI-06仍PARTIAL：LegacyConsolidatedSql學校入口、兩階段期程設定與關閉、適用集合、刪檔生命週期及獨立複核未完成。整體goal仍active。

範圍限制：完整Application CSR通過不等於所有層／所有歷史測試analyzer通過；API產生碼等既有整體診斷仍須獨立處理。沒有以案例數量評斷品質。
