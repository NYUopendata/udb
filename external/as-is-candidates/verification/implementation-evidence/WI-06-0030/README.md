# Close 回執身分範圍與過期

沿用既有 FORM_LOG 查詢，新增代表性 SQL 風險情境，不新增資料表、不變更正式資料：

- 同 issuer、不同 subject，即使 legacy user key 與 requestId 相同，也不能取得原 Close 的成功回執。
- issuer 尾端多一個空白不能取得原 issuer 的回執；此案例針對 SQL 文字等值比較可能忽略尾端空白的風險，保留目前 varbinary 精確比對。
- 已過期的回執不讓舊版本 Close 轉為成功；FORM serial 保持 2，原 LOG 仍保留，沒有額外寫入。

fixture 直接建立合成已關閉 FORM 及完整回執。過期使用 SQL UTC 的前一天，未以 sleep 等待，並未修改不可變 LOG。所有本輪合成資料在各測試交易結束回滾。五分鐘保留期只供 fixture，不是產品設定。既有真實 Close 成功、重送與並行情境一併執行，未刪除或改寫原測試。

## 驗證與限制

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`：exit 0，見 build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py`：exit 0，見 sql.log。只連固定隔離容器；runner 清理完成。
- `dotnet build /tmp/wi0630-analyzer-lujhov1x/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`：exit 0，見 analyzer.log。analyzer-scope.csproj 保存本輪 CSR/CTR 範圍，採 WI-18-0022 新版二進位；不是全專案掃描。

這些結果只證明資料存取元件的回執隔離與過期處理，不證明 IdentityServer／授權服務拒絕越權，亦未測精確到期毫秒邊界或程序重啟。PreconditionFailed 是內部協調器結果，外層還須依狀態映射為 VersionConflict 或 AlreadyClosed。

## 正式 Repository 接線差距

已讀 SqlReportConfigRepository.cs、Application/Persistence/ReportConfiguration.cs 與 ReportConfigurationService.cs。現行 IReportConfigRepository 實作仍使用 verification.ReportConfig、VerificationStage、IdempotencyRecord、AuditEvent。此次沿用 FORM 的 Close 只回 serial/rowversion，不能直接當作完整 ClosedReportConfig：尚須從 FORM／LOG 重建 ReportConfigSnapshot，處理資源名稱的期程與精確 FORM 對應、完整時間欄位、重播原快照及錯誤映射。服務層每次 Close 都先授權的規則須保留；讀取與寫入必須一致遷移，不只換 Close。

下一輪實作 FORM 讀取映射並驗證期程範圍，再整合 Close 回執的原快照及 Repository。WI-06 維持 PARTIAL；HTTP、完整業務流程、正式資料補正與獨立複核尚未完成。
