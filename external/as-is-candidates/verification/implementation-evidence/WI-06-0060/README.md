# WI-06-0060 核章單檔刪除與組有效性

聚合內SignatureGroup保存附件組狀態，SchoolVerification協調組刪除與核章有效性；實際SQL上傳同時提供組與附件識別。刪必要檔即未完成，不提升檢核要求版本；舊組不得使新組失效。外部保留檔案內容清除、摘要／稽核與清理重試。

## 驗證與證據

- domain-red.log：新增領域案例可編譯，未實作DeleteSignatureAttachment時退出1；不是編譯錯誤充當RED。
- build.log：dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet，退出0。
- domain-api.log：dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore -m:1 --verbosity quiet --filter 'FullyQualifiedName~VerificationWork|FullyQualifiedName~SignatureUpload|FullyQualifiedName~SignatureAttachment'，退出0。涵蓋刪除失效但不變要求版本、錯組不改狀態、截止拒絕、重傳保護新組。
- sql-runner.py / sql.log：固定本機guard的VerificationMigration，退出0。實際SQL／HTTP驗證刪除後綠轉黃、接續刪同組其他檔、原要求重送／另要求重複刪除、清理失敗重試、背景恢復、拒絕已刪內容下載、重傳、跨截止回滾與適用集合失效。Identity仍為替身；不是正式驗收。
- analyzer-scope.csproj / domain-analyzer.log：/tmp獨立harness編譯Domain及新增領域測試，CSR／CTR退出0。
- application-analyzers.targets / application-analyzer.log：完整Application Rebuild掛入CSR，退出0。

本輪未改原有測試、未新增表欄、未寫正式庫。不以測試數量衡量品質。完整所有層analyzer及獨立驗收不能由上述局部範圍推定，後者NOT_RUN。

## 尚缺與下一步

WI-06仍PARTIAL。先將已收斂的學校檢核讀寫與核章證據接往FORM／RESULT既有表增強，核對正式DI入口而不只做候選Repository；保留容器隔離、UK及原子稽核。期程更新、來源異動／解鎖領域責任與其他WI成功條件仍未完成。
