# 財2-8 提交前第二 agent review

請以 code review 檢查行為回歸、legacy差異、缺漏驗證、stage邊界與測試。

批次：Rules來源粒度／Shape七類、SQL同交易key減一的RPT_SEQ、十四欄DataTable約束、第五位與offset oracle。Legacy為 `ImportExcel/OpenData/Financial/FrmAccountingPrivateCapitalExpenditure.cs`；目標為本清單 runtime。刻意差異為中間trace與SQL RPT_SEQ；JSON、金額、TOTAL、LIBEARY及lookup不變。三碼缺CURRENT保留原空key，完整reference coverage和原因另列。

驗證：contract／QA及獨立架構PASS先於fullgreen；compiled red unit10、functional1、Python2。CLI dotnet build PASS、solution1705passed/0failed/1skip、Python242passed、最終兩項真SQL rollback PASS。兩輪102→714→1428/SEQ1428；十三欄、兩sums、完整schema、日期、JSON一致。fresh Roslyn0errors、七binding不變。git diff --cached --check PASS；core.hooksPath未設定，預設pre-commit不存在。

請逐項審查 staged diff、acceptance facts與原始native TRX（位於.local），先依嚴重度列findings；若無阻擋請明示並列剩餘限制。不把fake allocator測試當shared allocator容量驗收。原始workbook／SQL／references／credential／DLL與既有dirty不得納入commit。

精確 staged 檔案（此 prompt 與後續 review report 另納入文件）：

- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-architecture.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-bootstrap.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-replay.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-sop-review.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/acceptance.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/architecture-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/architecture.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/dependency-inventory.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/effectiveness.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/handoff.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/worklog.md`
- `src/cli/docs/contracts/CHANGELOG.md`
- `src/cli/docs/contracts/accounting-private-capital-expenditure-persistence.contract.yaml`
- `src/cli/docs/contracts/accounting-private-capital-expenditure.contract.yaml`
- `src/cli/docs/contracts/narratives/accounting-private-capital-expenditure-persistence.md`
- `src/cli/docs/contracts/narratives/accounting-private-capital-expenditure.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/PrivateCapitalExpenditurePipelineStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/PrivateCapitalExpenditureDataTable.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlPrivateCapitalExpenditurePersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/Accounting/PrivateCapitalExpenditureContracts.cs`
- `src/cli/tests/IPWeb.AccountingImport.FunctionalTests/PrivateCapitalExpenditureRoleFunctionalTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/PrivateCapitalExpenditureRollbackSqlTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/PrivateCapitalExpenditurePersistenceBoundaryTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/PrivateCapitalExpenditureRoleTests.cs`
- `src/cli/tests/python/test_private_capital_expenditure_acceptance_oracle.py`
- `src/cli/tools/acceptance/verify_private_capital_expenditure_mssql_acceptance.py`
