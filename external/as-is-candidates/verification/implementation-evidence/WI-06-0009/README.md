# WI-06-0009：舊 RESULT 替換與交易回復、現行 API 入口對帳

本輪在前輪的 `LegacySqlReportRepository` 增加舊 RESULT 停用時的 `TRX_DATE`／`TRX_USER_KEY` 更新，並以固定可寫舊表容器的回滾式合成情境核對：再次回報保留兩次歷史及兩筆舊列、只有一筆有效列、目前指標與學校要求版本同步前進；第二次回報在清除指標及停用舊列後因缺 `SEQ_RPT` 失敗時，測試交易回到 savepoint，先前有效結果與歷史可恢復。所有 fixture 最終回滾，無來源資料匯入。

檢查實際註冊後發現現行 HTTP 命令使用 `IPreUploadCheckRepository`，前輪的 `IReportRepository` 候選尚未接入；詳見[逐能力接線差距](api-entry-gap.md)。本輪因此**不把舊 RESULT 底層測試升格為 API 功能驗收**。必要的撤回、適用集合、核章歷史／失效及一致讀取需先在舊表＋側表設計完成，再替換整組 DI。沒有接觸現行資料庫。

## 驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1`：PASS，0 warning/error。
- 固定容器的 `LegacySqlReportRepositoryTests` 聚焦回歸：PASS，包含再次回報唯一有效舊列及 savepoint 回復情境；數量不作質量或完成率指標。
- `legacy-enhanced.py verify`／`verify-extension`：PASS，舊 29 表仍空、2 View／28 來源 UK 與側表 v5 無漂移。這只證明本地隔離結構及 fixture 回滾。
- research 新版 CSR、CTR 的 opt-in 掃描：本輪修改的 Repository／測試檔沒有新增診斷；專案既存診斷使兩次掃描整體退出碼均為 1，**analyzer gate 未通過**。[原始日誌](analyzer-logs.tar.gz) SHA-256 `39cc2bdafedf94f336715bd20f81a42a3f135b2dedeebb6738d67da06a7f3cc5`。

## 尚缺

測試以 caller 持有的 SQL 交易與 savepoint 驗證回復，尚未驗證 public Repository 自行提交後讀回或真正 API DI；SQL 錯誤造成的 doomed transaction、並行衝突及截止邊界也未驗證。現行 `IPreUploadCheckRepository` 的回報／撤回與核章後修改政策、SIGNATURE／FILE／適用集合側表、正式資料對帳及獨立複核均未完成。WI-06 維持 PARTIAL。
