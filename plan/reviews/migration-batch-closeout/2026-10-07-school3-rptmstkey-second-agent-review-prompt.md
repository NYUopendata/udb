# 校3 RPT_MST_KEY 變更審查

請以 code review 角度，唯讀檢查 `/home/cys/core/projects/udb-school` 的 staged diff。先列 findings 並依嚴重度排序，引用檔案與行號；若沒有 findings，明確註記並列剩餘風險。請勿修改檔案或執行正式資料庫寫入。

## 批次與範圍

- CLI SQL 目標表 `SIRD_GRADUATE_CREDIT_STRUCTURE` 第4欄由 `YEAR` 改為正式表既有 `RPT_MST_KEY nvarchar(12) NOT NULL`，仍直接寫入來源 `YEAR` 學年度字串；JSON/domain `YEAR` 保留。
- 更新 schema guard 測試、隔離 SQL 驗收 runner、契約和校務清單。本批實作與文件精確範圍為12個檔案，另保存審查 prompt／結果；無其他 worktree 變更。
- 舊程式：`ImportExcel/OpenData/School/FrmSirdGraduateCreditStructure.cs` 與 `ImportExcel/ReportProcessing/Processors/SirdGraduateCreditStructureProcessor.cs`。新目標：`src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/GraduateCreditStructureDataTable.cs`、`SqlGraduateCreditStructurePersistence.cs` 及 `src/cli/tools/acceptance/school_graduate_credit_structure_acceptance.py`。

## 已執行驗證

- `git diff --cached --check`：通過；repo 無可執行 pre-commit hook。
- `dotnet build src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj --no-restore --configuration Debug --verbosity minimal`：0 warning、0 error。
- `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --configuration Debug`：2,493 passed、0 skipped。
- 新隔離 SQL 驗收收據：`src/cli/.local/udb-acceptance-school3-rptmstkey-20261007/acceptance-replay-v2/receipt.json`，SHA-256 `31df73d4a3adbf1713ad52f1a2d93b38a6d21acf4ad033b539db3a8d0abad682`。兩來源原件 OOXML 獨立 oracle 對 JSON/SQL 20 欄、兩輪不重設、兩次真 bulk 回滾與重試、schema/sequence 負向案例通過；264,421 final rows（含 sentinel）、`SEQ_RPT=290872`。

## 已知差異與限制

- 舊 writer 使用 `YEAR` 欄名／欄序；正式庫唯讀查核顯示該位置實際為 `RPT_MST_KEY`，且全表該欄儲存學年度字串。此次依使用者決議修正 CLI 目標欄名，不查 `SYS_RPT_MST` 主檔鍵。
- 正式匯入程式保留；驗收庫參照資料為 synthetic，由來源衍生。正式參照驗收、正式匯入切換與部署不在本批範圍。
- `refactor/school` 本地既有61個未推送提交；對 `origin/master` 為63個提交、約1,223檔的 school 分支範圍。請特別指出 PR 範圍或清單完成狀態是否有明顯誤述。

## 審查重點

1. 來源 YEAR → DataModel YEAR → DataTable `RPT_MST_KEY` → SQL bulk 的值與 schema 是否正確，schema guard 是否在 sequence allocation 前拒絕不符。
2. JSON `YEAR` 與 SQL `RPT_MST_KEY` 的 acceptance oracle 是否真正分開，逐欄比較、identity 和 rollback 檢查是否可信。
3. 清單 `18/18 MIGRATION_DONE` 的定義、正式邊界與未提交／未部署狀態是否一致。
4. Staged 範圍、機密資訊、測試缺口與 PR 風險。
