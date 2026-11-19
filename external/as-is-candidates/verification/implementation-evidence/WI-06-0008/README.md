# WI-06-0008：隔離舊 RESULT 的第一階段 Repository

本輪新增 [`LegacyEnhancedSqlDatabase`](../../../../../src/verification/src/IP.Verification.Infrastructure/LegacyEnhancedSqlDatabase.cs) 與 [`LegacySqlReportRepository`](../../../../../src/verification/src/IP.Verification.Infrastructure/LegacySqlReportRepository.cs)。前者只接受固定 `127.0.0.1,14339`、`VerificationLegacyEnhanced`、`verification_migration`，連線後再次檢查實際 machine、READ_WRITE 與 `legacy-enhanced-sandbox` marker；沒有現行資料庫路徑。後者實作第一階段 `IReportRepository` 的讀取與回報；授權仍由呼叫端負責，尚未替換 API DI。

回報交易讀取已綁定的期別、FORM、學校與 CheckCurrent；檢查來源資料版本、ETag、FORM 處理狀態、UTC 期程及提前 Close。它以 `SYS_SEQ.SEQ_RPT` 單次原子 UPDATE 配置舊 12 碼鍵，再寫舊 RESULT、完整備註歷史、目前有效指標、學校要求版本、稽核與冪等回執。超過舊 `COMMENT` 200 字元的備註在舊列存 NULL，完整文字存側表，不截斷；相同 RequestId 重送取原回執。序號缺失時失敗關閉，不能猜一個鍵。已完成結果的替換路徑會先清除目前指標並停用舊列，再新增有效列；此替換路徑尚未單獨驗證。

## 實際驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1`：PASS，0 warning/error。
- 固定容器的 `LegacySqlReportRepositoryTests`：PASS。回滾式合成情境檢查舊 RESULT 與完整歷史、要求版本／稽核／冪等同交易可見；缺 `SEQ_RPT` 無回報或帳本列；相同 RequestId 重送不增列；提前 Close 拒絕寫入。測試用同一開放 SQL 交易執行並回滾，**未驗證 public API DI 或正式提交後讀回**。
- `legacy-enhanced.py verify`／`verify-extension`：PASS；舊 29 表仍空、2 View 與 28 個來源 UK 一致，側表 ledger v5 無漂移。無來源資料匯入，現行 DB 未接觸。
- research 新版 CSharpRule／CSharpTestRule 以 opt-in 掃描新檔：最終新產品檔無 CSR 診斷，新測試檔無 CTR 診斷；專案整體仍因既存診斷而掃描退出碼 1，不能標整體 analyzer gate 通過。[原始掃描輸出](analyzer-logs.tar.gz) SHA-256 `353c045f2fa2aa7243a14896b41e185b4e201fd091a00d5c7d1dd3b48408ce11`。
- 首次 CTR 掃描指出新測試的 CTR002；修正前[完整測試原碼](../test-problem-sources/development/WI-06-0008/README.md)已保存，修正後該檔無診斷。沒有修改或豁免 analyzer 規則。

## 尚缺

第一階段撤回、已完成結果替換、並行衝突及真正故障後回復尚待實際 SQL 情境；public Repository 提交與 API DI 尚未驗證；SIGNATURE／NOTIFY／FILE 的舊表增強、正式資料映射、舊站並行、獨立複核均未完成。WI-06 維持 PARTIAL。下一輪先驗證替換與撤回如何維持舊 RESULT 和側表的一致性，再評估安全改接 API；正式資料庫維持唯讀。
