# WI-06-0064 資料來源異動的 SQL 存取責任整理

## 前輪對帳

- WI-06-0063 的提交為 `f270e94ccc167cf736ce5b69a737787388111620`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `9968ab661`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 本輪變更

修正資料來源異動相關 11 項 CSR003：套用 5 項、目前快照 4 項、重新檢核授權 2 項。業務行為與鎖定順序都不變。

**套用（`SqlSourceChangeApplyRepository`）**

- 刪除 `Command` 與 `Put`，各命令自行綁定參數。
- `ReadSchool`、`SubmissionConsistent`、`ChangeCheck`、`Receipt` 改為 instance 方法。

**重新檢核授權（`SqlSourceChangeRecheckAuthorization`）**

- 由 static class 改為沿用呼叫端交易的元件 `(SqlConnection, SqlTransaction)`。
- 呼叫端只有三處：上傳前檢核、原生核章證據驗證、來源套用。改為建立此元件再呼叫，交易所有權仍在呼叫端。

**目前快照（`SqlSourceChangeCurrentReader`，新增）**

- 原 `SqlSourceChangeCurrentRepository.ReadWithinTransactionAsync` 的交易內讀取，抽成沿用呼叫端交易的讀取器。
- 讀取順序維持「第一階段 → 設定 → 名冊 → 學校 → 檢核」。
- Repository 的 GET 與套用前的 preflight 共用這個讀取器。
- `@period` 改在各命令內綁定。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| Infrastructure CSR 分析（opt-in） | 資料來源異動相關檔都是 0 項。全專案從 19 項降到 8 項（皆為批次），仍為 FAIL | infra-analyzers-after-source-change.log、remaining-infrastructure-after-source-change.json |
| Verification.Sql.slnx 建置 | PASS | source-change-build.log |
| 隔離 SQL 容器（guard 核對目標）：檢核命令（含來源套用、重新檢核、連續來源批次、核章證據、解鎖、重新核章）、初次指派（含 preflight 與目前快照）、核章 journal | PASS | source-change-sql-runner.py、source-change-sql.log |
| `SourceChangeReceiptMigrationTests`「非空回執阻擋空 schema 回退」 | ENVIRONMENT_PRECONDITION_NOT_MET | receipt-migration-sql-runner.py、receipt-migration-sql.log |
| Verification.slnx 建置與測試 | PASS | source-change-unit-tests.log |

### 環境前置不足

- 這個案例需要空的 schema，才能驗證「清除後可回退」。
- 共用隔離庫中有非本輪擁有的業務資料，因此 `RevertEmptyAsync` 依設計拒絕回退。
- 本輪沒有改動 `SchemaMigrator`。
- 測試自己插入的回執已在 finally 中刪除，沒有刪除其他資料。
- 同檔另一案例「批次唯一且每組都對應既有檢核」為 PASS。

### 實際驗到的業務情境

- 150 校名冊中，來源批次只重新開啟指定的兩組學校與檢核；同批重送為冪等。
- 第二組失敗時，第一校的回執、檢核、待核章證據與稽核全部回滾。
- 只有受影響且已核章的檢核失效，原提交保留。
- 學校可以編輯其他檢核，並在不經解鎖的情況下重新提交。
- 來源批次在核章提交之後才完成時，舊 manifest 的核章嘗試會被拒絕。
- 等待核章提交期間的來源異動，只在上傳後重新開啟新的那一筆檢核。
- 連續兩批來源異動，兩筆變更的檢核都維持開啟，直到學校重新核章。
- preflight 只選出指定的配對，而且不寫入。過期或不完整的配對整批拒絕。
- 目前快照讀完 150 校；任何一校的適用集合不完整，就整份拒絕。
- 已提交的來源回執不需來源授權即可讀取，並能偵測帳本不完整。

## 未宣稱

- 不宣稱完整 Infrastructure CSR 通過，仍餘 8 項。
- 不宣稱 SQL 測試的 CTR 通過。
- 不宣稱 WI-06 已驗收。
- 本輪未接正式資料、正式來源權威，也未接 IdentityServer。
