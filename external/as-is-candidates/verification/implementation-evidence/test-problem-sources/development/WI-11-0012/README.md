# WI-11-0012 舊規則測試原碼

- 來源提交：`b90f3b9009f3c92dc964a8b9c3829454baaedf8b`。
- 以下均為完整原檔快照，保留於編譯樹外；修改後不覆寫。
- 版本 14 斷言因新增 015 migration 過期；重傳拒絕斷言與最新裁定衝突。其他斷言保留其原始上下文，未標註者不推定為錯誤。

| 原檔 | 快照 | SHA-256 | 修正定位 |
|---|---|---|---|
| `src/verification/tests/IP.Verification.Sql.Tests/SignatureUploadJournalTests.cs` | `SignatureUploadJournalTests.cs.before-revision.cs` | `e0c1db338ed84569fb65444f1df5d7822b5ef202b769ee0650df957d4879691c` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/ReminderJournalMigrationTests.cs` | `ReminderJournalMigrationTests.cs.before-revision.cs` | `15201b14a1e15aa1bb2c23889a6309dd479ee4d8bcbdb2288eaacac0947ec44d` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/SchoolRosterMigrationTests.cs` | `SchoolRosterMigrationTests.cs.before-revision.cs` | `afc3c4679227e5124ff3249f93088497b13220cfba7cb6cb15ec0eaa003b4d2b` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/BatchJournalMigrationTests.cs` | `BatchJournalMigrationTests.cs.before-revision.cs` | `827f56c56a4981390ea92c5b006793c12cac087b80cd26e3290bbae770f1582f` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/ProgressMigrationTests.cs` | `ProgressMigrationTests.cs.before-revision.cs` | `2da9116fd0508e184ddfbb8914b39c5dd725c77be423cd4974d2efe7080c62a4` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/SourceChangeReceiptMigrationTests.cs` | `SourceChangeReceiptMigrationTests.cs.before-revision.cs` | `c02826a9425e531d5e5bef6c0777c446a85e25f5a7255449850195d6475f0240` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureSubmission.cs` | `PreUploadCheckCommandTests.SignatureSubmission.cs.before-revision.cs` | `f9898fbb9f34b7c4ee828401eedbe0e4a5b66ceb624153b8833edf3c1f4cac05` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/ConfigUpdateMigrationTests.cs` | `ConfigUpdateMigrationTests.cs.before-revision.cs` | `51ddda69f77c5ce68832cc49dd1b3e3905ae771e406867286dad4fb5268060fc` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/SubmissionHistoryMigrationTests.cs` | `SubmissionHistoryMigrationTests.cs.before-revision.cs` | `b856c27b5cfa072922de01bfe503d5e76c360a55539f708dfcc5cd0d8b977a96` | SchemaMigration Version=14 |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.Reseal.cs` | `PreUploadCheckCommandTests.Reseal.cs.before-revision.cs` | `0c8b2daf52aa45fcdf48ecf3447a4d7514ef3096cbdd68e14daf76c071791a49` | Reupload_without_current_unlock_does_not_create_a_second_submission |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureUploadApplication.cs` | `PreUploadCheckCommandTests.SignatureUploadApplication.cs.before-revision.cs` | `fb2ded66b1c6c87408ad07f45d7f2566245b8dfd51e09b97ee465209268f849d` | line 28: PostUploadPolicyRequired after deadline; actual PeriodClosed |
| `src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureUploadHttp.cs` | `PreUploadCheckCommandTests.SignatureUploadHttp.cs.before-revision.cs` | `2437a58f7c23e5d25dc48a606ba18d819977305578d1166648657a7598de9585` | line 63: SIGNATURE_LOCKED on second request; actual HTTP 200 |
