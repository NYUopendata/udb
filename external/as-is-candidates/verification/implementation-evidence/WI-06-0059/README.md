# WI-06-0059 適用集合與核章失效進入聚合

SchoolVerification協調集合、檢核與核章模型，保存層消費變更效果。保留未異動結果，移除保留歷史，重加清除目前完成參照；集合變更才遞增適用／要求版本並失效核章。同時對齊檢核、關閉及適用模型的表冊識別。沒有新增表欄，沒有正式庫寫入。

## 實際驗證

- build.log：dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet，退出0。
- domain-api.log：dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-build --verbosity quiet --filter 'FullyQualifiedName~VerificationWork|FullyQualifiedName~SchoolApplicability|FullyQualifiedName~PreUploadReportCheckPolicy|FullyQualifiedName~VerificationSummary'，退出0。
- sql-runner.py / sql.log：固定guard本機VerificationMigration；驗證適用集合增減、重加、同集合不變、已核章失效、與上傳競爭、歷史／稽核失敗回滾、HTTP重送與關閉保留學校結果，退出0。Identity、來源資料介接仍使用替身。
- consolidated-before-fix.log：本輪錯把目錄鍵最大長度套進FORM底層，既有長FORM_KEY回放／回滾測試失敗，退出1；未改測試。修復為領域使用原始持久化識別，API限制留在API映射。
- consolidated.log：python3 src/verification/tools/run_consolidated_sql_tests.py，修復後退出0；本輪fixtures清理完畢。這是容器舊表形狀的真實SQL／HTTP驗證，不是正式環境驗收。
- analyzer-scope.csproj / domain-analyzer.log：/tmp獨立harness編譯Domain及新增領域測試，CSR/CTR退出0。
- application-analyzers.targets / application-analyzer.log：完整Application Rebuild載入CSR，退出0。

沒有修改原有測試來源；不以執行案例數作為品質或功能完成指標。未執行實作前RED；中途捕捉到的回歸保留為失敗／修復證據，不改稱事前RED。獨立複核與整體驗收NOT_RUN。

## 尚缺條件

WI-06仍PARTIAL：本輪適用操作仍接IsolatedSql，完整舊表保存與schema收斂未完成；單檔刪除、期程更新、其他外部協調與各WI驗收仍待完成。下一步將核章單檔刪除的失效規則移入同一聚合，保留外部內容清除與失敗恢復，之後接續舊表整合。
