# WI-12-0002 遷移版本預期測試原碼

這八個完整原碼快照取自父提交 `1dd7b4ce4b479b2155136c8ed0097a9fb566b72c`，保存在編譯樹外。它們在 v11 基線正確；新增 v12 後，只有「目前最高版本」與「業務表總數」的預期過時，v9/v10/v11歷史遷移故障檢查仍應保留。這是遷移演進造成的測試預期變化，未記成產品RED。

- `SchemaMigrationTests.cs` SHA-256 `d0773c1baa392830feeb5f963b5846bdbc176c643b32475b5d63147bccf36839`
- `SignatureUploadJournalTests.cs` SHA-256 `8559e1b534b6edf94b0aa51eaea87c27aecf732940dc928c37a0402d3dbefea2`
- `SchoolRosterMigrationTests.cs` SHA-256 `2eb1831ee3792ba8c4503c759a6f02c32636affaa458abd42c04b0df1bcc197d`
- `SubmissionHistoryMigrationTests.cs` SHA-256 `7ec722b356736b521ac2b2d0419d2e70ead2b421cd7f20bbe4b18f2c7f7bc06a`
- `ConfigUpdateMigrationTests.cs` SHA-256 `bccaddd62523460c3889d9a5609a35fff54267ed04fcf83f5a8c18e9f0293d1c`
- `ProgressMigrationTests.cs` SHA-256 `d3606ee5af4000d6321d8e70c06ca2349920f3af9058794b997583a6c8816864`
- `BatchJournalMigrationTests.cs` SHA-256 `90ba89746db76180e2cdb77fa2f690e6241e7b01911727d2dc62c9a57345f1ad`
- `PreUploadCheckCommandTests.SignatureSubmission.cs` SHA-256 `e4ab426e0911b5dacdf84493414605e705540677591702e0af00d33ee2b0f872`
