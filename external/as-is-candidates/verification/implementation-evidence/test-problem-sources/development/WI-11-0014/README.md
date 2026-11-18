# WI-11-0014 測試原碼封存

- 來源提交：`980d1a1c041ed35dc1368352afa8955a194319f5`。
- 快照完整保存於編譯樹外，不覆寫。
- migration 15 固定版本及 23 張表斷言將因新增 016 前進版過期；手動降版及 Fixture 清理順序需加入刪檔紀錄的外鍵依賴。其餘原始案例與斷言不推定有錯。

| 原檔 | 快照 | SHA-256 | 修正定位 |
|---|---|---|---|
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.cs` | `PreUploadCheckCommandTests.cs.before-revision.cs` | `4d264fdf916df22fd02e0a99ec6f3cf0f30a3b18d0a5833ab1a53037898a748e` | Fixture.DisposeAsync 刪除順序 |
| `src/verification/tests/IP.Verification.Sql.Tests/ConfigUpdateMigrationTests.cs` | `ConfigUpdateMigrationTests.cs.before-revision.cs` | `81764f1f26476fd600e77497f3573ff2e458b47ca34479bbcbf12d0c4d763f39` | SchemaMigration Version=15 斷言 |
| `src/verification/tests/IP.Verification.Sql.Tests/SignatureUploadJournalTests.cs` | `SignatureUploadJournalTests.cs.before-revision.cs` | `ac19e93d70c16022f5a2b76c35cf59deca62a7309692494172460fbaff203990` | SchemaMigration Version=15 斷言；手動降版先移除 016 表 |
| `src/verification/tests/IP.Verification.Sql.Tests/SchoolRosterMigrationTests.cs` | `SchoolRosterMigrationTests.cs.before-revision.cs` | `bb952d73bbc7d7dab96024a41672f6beec5e9bdc640a4c45c7f363a9cbe92661` | SchemaMigration Version=15 斷言 |
| `src/verification/tests/IP.Verification.Sql.Tests/ReminderJournalMigrationTests.cs` | `ReminderJournalMigrationTests.cs.before-revision.cs` | `b63fe994e0e9ed506fd4a132f3776c808750c6262848d4dabb2dd4d95cd0a8ae` | SchemaMigration Version=15 斷言 |
| `src/verification/tests/IP.Verification.Sql.Tests/BatchJournalMigrationTests.cs` | `BatchJournalMigrationTests.cs.before-revision.cs` | `402ed5b3ae876e86897f985ca0f6fac0edb01699bab8197f15e4ee213978666d` | SchemaMigration Version=15 與資料表數 23 斷言 |
| `src/verification/tests/IP.Verification.Sql.Tests/ProgressMigrationTests.cs` | `ProgressMigrationTests.cs.before-revision.cs` | `236920045c8c69cc86750f9aa93bd125503f98ed1092028588b34822d9dd8fa1` | SchemaMigration Version=15 斷言 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureSubmission.cs` | `PreUploadCheckCommandTests.SignatureSubmission.cs.before-revision.cs` | `e678cc24cd95100820757fb02f2ef3c56584c40b11b3fcdff4d84460653e19bc` | SchemaMigration Version=15 斷言；手動降版先移除 016 表 |
| `src/verification/tests/IP.Verification.Sql.Tests/SourceChangeReceiptMigrationTests.cs` | `SourceChangeReceiptMigrationTests.cs.before-revision.cs` | `409131427fc43f192e684cb338cca14be73e44a8e70ff55033dbb88e80492c03` | SchemaMigration Version=15 斷言 |
| `src/verification/tests/IP.Verification.Sql.Tests/SubmissionHistoryMigrationTests.cs` | `SubmissionHistoryMigrationTests.cs.before-revision.cs` | `6e9a65ac864c1561e376e532819530b5aa464b5d6a3e852c205b362899bef3cb` | SchemaMigration Version=15 斷言 |
| `src/verification/tests/IP.Verification.Sql.Tests/SchemaMigrationTests.cs` | `SchemaMigrationTests.cs.before-revision.cs` | `f9550a05fdd3618c06dc12a303ad7fe83485f9a27310f36edf81aceb94652fec` | 新增 migration 016 後的資料表數與最新版本斷言 |
