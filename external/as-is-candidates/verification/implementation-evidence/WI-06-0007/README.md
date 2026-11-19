# WI-06-0007：舊表寫入所需的期程與交易帳本

本輪只在固定可寫容器 `VerificationLegacyEnhanced` 套用 [v5 側表 DDL](../../local-db/legacy-enhanced-005.sql)。舊 `dbo` 表仍是主資料；沒有改動舊表欄位、PK、既有 unique constraint，沒有寫入現行資料庫，也沒有將 25 張隔離原型表當作正式 schema。

| 側表 | 本輪提供的持久化責任 | 尚待 API 交易驗證 |
| --- | --- | --- |
| `StageWindow` | 第 1／2 階段開關時間、管理者提前 Close 時間 | 舊 FORM 狀態與 UTC 截止的同一交易政策 |
| `SchoolState` | 學校要求版本，供第 1 階段檢核異動使核章失效 | 僅第 1 階段變動應增加核章要求版本 |
| `AuditEvent` | 操作者、操作、資源與版本的不可變稽核列 | 必須與舊 RESULT、目前指標及歷史同交易 |
| `IdempotencyRecord` | 請求雜湊、回執與有效期限 | 重送同結果、不同 payload 拒絕與逾期處理 |

`legacy-enhanced.py` 的 migration ledger 已由 v4 升至 v5，保留腳本 SHA-256 `40a10703af34111025d83b459176fa3e08d5f4f1fe22019f0aeb80b19fc0bf30` 與 schema 指紋 `8540a3dfb75a43da9276a67d6fc3e5d5ec294f49cba5f210adb4544f587f7df1`。重跑 `extend` 回傳 `ALREADY_APPLIED`，不重建資料。該可寫庫仍只有結構與回滾合成資料，沒有來源資料。

## 驗證與限制

- `legacy-enhanced.py verify-extension`：PASS，舊 29 表、2 View、28 個來源 UK 與 v5 側表指紋一致。
- `legacy-enhanced.py verify-bindings`、`legacy-result-scenarios.py`：PASS，先前跨期、跨校及撤回合成情境仍可回滾重現。
- `dotnet build src/verification/Verification.Sql.slnx --no-restore`：PASS，0 warning、0 error。
- 一般 API 測試初次執行因主機 `inotify` instance 配額而環境失敗；設定 `DOTNET_USE_POLLING_FILE_WATCHER=1` 後同一 API 測試專案重跑 PASS、無失敗。案例數只供執行範圍對帳，不作功能完成或品質指標。
- 新側表尚未經真實 API Repository 寫入；同交易、序號配置、授權、截止、冪等與故障回復皆 **NOT_RUN**。正式資料遷移與獨立複核亦 **NOT_RUN**，WI-06 維持 PARTIAL。

下一輪：在隔離舊表庫實作 `IReportRepository` 的 RESULT 寫入及讀取，於同一 SQL 交易處理舊 RESULT、有效指標、歷史、要求版本、稽核與冪等；以少量關鍵業務情境驗證成功、撤回與回滾。正式資料庫保持唯讀。
