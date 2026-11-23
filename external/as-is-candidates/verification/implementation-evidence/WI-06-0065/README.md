# WI-06-0065 批次回覆的 SQL 存取責任整理與 Infrastructure CSR 清零

## 前輪對帳

- WI-06-0064 的提交為 `5b7c60ae404d69d6e659a3d5b58234eb462387da`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `f270e94cc`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 本輪變更

修正批次相關最後 8 項 CSR003：項目執行 4 項、批次受理與 journal 3 項、操作清單 1 項。業務行為、鎖定順序與錯誤分類都不變。

**批次受理與 journal（`SqlBatchRespondRepository`）**

- 刪除 `Scope`、`Put` 與 internal `Operation` 命令工廠。
- 受理查重、操作新增、項目新增、journal 讀取（表頭、筆數、項目）及學校鎖定，都改在各自的命令內綁定期別、學校與操作參數。
- 新增 `SchoolOf`，只負責把批次 parent 解析為學校資源名稱。原本 parent 無效時會在空值處失敗，現在改為拋出明確的 ArgumentException。各呼叫端在進入前都已驗證 parent，所以實際行為不變。
- SQL 不可用的判斷移到 catch filter。

**項目執行（`SqlBatchItemExecutor`）**

- 刪除 `Item` 與 `Put`。項目佔用與結果發布改在命令內綁定期別、學校、操作與序號。
- `Publish` 改為 instance 方法。
- 「可辨識的儲存故障」判斷移到 catch filter，錯誤碼集合不變：-2、1205、1222、1101、1105、9002、40501、50000，以及 Class ≥ 20。

**操作清單（`SqlBatchOperationListRepository`）**

- 刪除 `Bound`，上下界游標參數直接在查詢命令上綁定。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| Infrastructure CSR 分析（opt-in，已在 csc 命令列確認載入分析器） | **PASS，0 項** | infra-analyzers-after-batch.log、remaining-infrastructure-after-batch.json |
| Verification.Sql.slnx 建置 | PASS | batch-build.log |
| 隔離 SQL 容器（guard 核對目標）：批次協調、主機、項目執行、操作 API、操作清單、受理 repository，以及檢核命令 | PASS | batch-sql-runner.py、batch-sql.log |
| `BatchJournalMigrationTests`：V8 升版逐段失敗回退 5 例，以及 journal 有資料時阻擋空回退 1 例 | ENVIRONMENT_PRECONDITION_NOT_MET | batch-migration-sql-runner.py、batch-migration-sql.log |
| Verification.slnx 建置與測試 | PASS | batch-unit-tests.log |

### 環境前置不足

- `BatchJournalMigrationTests` 共 6 例，都要先回到空 schema，`RevertEmptyAsync` 會被拒絕。
- 原因是共用隔離庫中有非本輪擁有的業務資料。
- 本輪沒有改動 `SchemaMigrator` 或 migration，也沒有刪除其他資料。

### 實際驗到的業務情境

**受理**

- 保留選取順序與無效欄位，受理時不執行檢核。
- 相同請求並行送出時只建立一個操作。
- 同一 id 但語意改變時拒絕，原操作不受影響。
- 超過保證期，或新受理上限降低後，保留的操作仍可回放，且不會延長保留。
- 身分與 parent 範圍必須完全相符。
- 寫入後段失敗時整體回滾，同一請求可以恢復。
- 損毀的 journal 讀取與回放都回報不可用，也不會被覆寫。

**項目執行**

- 9 筆成功、1 筆版本衝突時，失敗項保留原序號；新請求只修復失敗項。
- 無效輸入記為持久失敗，不產生業務效果。
- 執行時重新檢查目前的業務前置條件與存取權。
- 同一序號並行時只提交一次。
- 後段 SQL 失敗時全部回滾。
- 寫 journal 時跨過截止，業務寫入回滾，項目記為期程已截止。
- 撤回之後，原本的成功回執仍保留。

**協調**

- 只有在加鎖證明交易沒有提交後，才把可辨識的儲存故障記為 STORAGE_ROLLED_BACK。
- 無法辨識的 SQL 故障不會被改判為已確認的儲存失敗。
- 補記失敗不會遞迴，也不會宣稱已終結。
- 取消發生在業務寫入之後時，不會製造假的儲存失敗。
- 實際已提交但回應遺失時，新服務不會重做成功的項目。
- 第一筆提交之後權限或期程改變，會影響剩餘的項目。

**清單與 HTTP**

- 時間相同時依 ordinal 排序分頁，排除較新的受理與其他學校。
- 回傳頁或預讀頁的 journal 損毀時，整頁失敗。
- 讀取過程中權限被撤銷時，資料與「不存在」都不揭露。
- 逾時與取消會釋放讀取。

## 未宣稱

- Infrastructure CSR 已清零，但 SQL 測試的 CTR 尚未處理。
- 不宣稱 WI-06 已驗收。
- 本輪未接正式資料，也未接 IdentityServer。
