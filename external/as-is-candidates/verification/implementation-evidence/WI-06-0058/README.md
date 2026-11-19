# WI-06-0058 一期作業的階段與表冊關閉

聚合持有兩階段各自期程及表冊關閉模型。CloseReport禁止後續修改，但不改各校完成事實或分母。階段建立不覆寫既有日期。SQL保存聚合輸出，舊FORM繼續遞增serial並同交易寫稽核。

## 證據與命令

- build.log：dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet，退出0。
- domain-api.log：API測試 --no-build，filter為VerificationWork、StageConfiguration、ReportConfiguration，退出0。新領域案例直接觀察關閉後學校無法回報且仍未完成、版本衝突不關閉、建立第二階段不覆寫第一階段。
- sql-runner.py / sql.log：本機guard固定VerificationMigration；實際資料庫驗證兩階段獨立日期、競爭建立、故障回滾、到期回執不重建、HTTP關閉保留學校結果與回放。退出0。
- consolidated.log：python3 src/verification/tools/run_consolidated_sql_tests.py，退出0。實際VerificationLegacyConsolidated的FORM關閉、回放、序號、HTTP與故障回滾；本輪所屬fixtures已清理。Identity等外部依賴仍為替身。
- schema.log：python3 external/as-is-candidates/verification/local-db/legacy-consolidated.py verify，退出0；schema與前輪一致、0 FK，正式資料庫未存取。
- analyzer-scope.csproj / domain-analyzer.log：獨立/tmp harness編譯Domain與新增領域測試，CSR/CTR退出0。
- application-analyzers.targets / application-analyzer.log：完整Application Rebuild並載入CSR，退出0。

沒有修改歷史測試，也沒有用案例數量衡量品質。沒有執行本輪實作前的有效RED，不將建置錯誤或既有測試當作RED證據。獨立複核及整體驗收NOT_RUN。

## 邊界與下一步

WI-06仍PARTIAL。階段建立仍在IsolatedSql，舊表階段建立/更新尚未接線；學校檢核與核章完整舊表保存、單檔刪除及適用集合仍待收斂。下一輪先處理聚合適用集合變更與核章失效，沿用已核定移除後重加須重新檢核規則，再整合舊表持久化。
