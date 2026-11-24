# WI-06-0066 專用空庫執行升降版測試

## 前輪對帳

- WI-06-0065 的提交為 `14c91bfb656af7d8fef1173064ec658fab43ead5`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `5b7c60ae4`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 授權

使用者在 2026-11-24 同意在同一個隔離 container 另開空庫：「可以，已經測試驗收完畢的空庫，就清除」。

- 使用同一個 container 與同一個 port，不新增 volume，也不動 `VerificationMigration` 的現有資料。
- 升降版測試通過後，就刪除空庫。

## 變更

**`local-db/manage.py`**

- 新增固定庫名 `VerificationMigrationEmpty`，並加入連線允許清單。
- `empty-create`：
  - 同名庫已存在時拒絕，不接管。
  - 開發帳號登入不存在時拒絕。
  - 以與原型庫相同的定序建庫，加上庫層級的擴充屬性 `udb.purpose=verification-migration-empty`。
  - 授權開發帳號為 db_owner，並核對庫內沒有任何使用者物件。
- `empty-drop`：
  - 只能刪除這個固定名稱的庫，而且會先確認擴充屬性標記，標記不符就拒絕。
  - 刪除前會中斷該庫的連線。
  - 刪除後核對庫確實已不存在。
- 其他資料庫仍沒有任何刪除路徑。

**`IsolatedSqlDatabase`**（新服務唯一的連線工廠，沒有正式庫連線路徑）

- 允許的目標資料庫從 `VerificationMigration` 擴為兩個固定名稱，大小寫必須完全相符。
- 開啟連線後，確認實際連到的庫就是設定中指定的庫，不再寫死原型庫名。

**測試**

- `SchemaMigrationTests` 的「無效目標不連線即拒絕」新增 3 個案例：
  - 名稱相近的 `VerificationMigrationEmpty2`。
  - 大小寫不同的 `verificationmigrationempty`。
  - 空庫搭配 sa 帳號。
- 最新 schema 表數斷言從 24 改為 25（`SchemaMigrationTests:297`、`BatchJournalMigrationTests:196`）：
  - 原因：migration 018 新增了 `verification.SchoolApplicabilityChange`。018 輪已同步各處的 `MAX(Version)=18`，但這兩處表數斷言因為共用庫無法回退，從未實際執行，所以沒有跟著更新。
  - 修改前已將原碼保存於 `test-problem-sources/WI-06-0066`，並附 SHA-256。其他斷言與情境不變。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 第一次在空庫執行 | 151 例中 136 例通過，15 例失敗，失敗全部是 Expected 24, Actual 25 | empty-migration-sql-first-run.log |
| 診斷後刪除保留的空庫 | DROPPED | empty-drop-after-first-run.log |
| 重新建空庫並執行 11 類 migration 測試，通過後刪庫 | **PASS 151／151，空庫已刪除** | empty-migration-sql-runner.py、empty-migration-sql.log |
| Verification.Sql.slnx 建置 | PASS | empty-db-build.log |
| Verification.slnx 建置與測試 | PASS | empty-db-unit-tests.log |

本輪通過的 11 類 migration 測試：

- ApplicabilityChange
- BatchJournal
- ConfigUpdate
- Progress
- ReminderJournal
- Schema
- SchoolRoster
- SourceChangeReceipt
- Stage
- SubmissionHistory
- UnlockGrant

先前記為環境前置不足的 Stage、Schema、SourceChangeReceipt、BatchJournal 四類，已在空庫實際執行並通過。

## 未宣稱

- 這些是原型 `verification` schema 在合成資料上的升降版證據。
- 不代表 WI-06 要求的 FORM／RESULT 舊表增強 schema，已完成帶資料的升版與回退。
