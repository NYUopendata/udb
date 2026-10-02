# FinancialSituation 限定角色重構 closeout review

本批：source-grain Rules／Shape目標展開、契約2.0、現行ACTIVE=N及school-group upsert不變。僅runtime兩檔；保留使用者dirty。

請檢查行為回歸、錯誤優先、private fallback、Shape materialization、Seed接線、source oracle及聲明邊界。先列findings及精確行號；無finding亦須列剩餘風險。schema enforcement／MT01不在本批，LOG既有28字日期失敗不可誤列成功驗收。

已驗：baseline16pass；red16pass6fail；fresh Roslyn0diagnostics/7bindings；CLI build0w0e；full.NET1713pass0fail9條件skip；Python245pass；三normalized source before/after首輪22/21/100全欄與numeric、JSON完全相同；第二輪皆原有colid15失敗，完整main/log/SEQ unchanged。正式DB零存取、不push。

來源程式：FinancialSituationPipelineStages.cs、FinancialSituationContracts.cs；legacy FrmAccountingFinancialSituation.cs歷史T語意由使用者裁定現行N取代。SQL/query runtime未改。

精確stage清單（handoff/worklog及此prompt後補）:

- `Docs/COE/2026-10-02-financial-situation-existing-log-date-overflow.md`
- `Docs/COE/README.md`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-architecture.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-bootstrap.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-second-agent-review.md`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-sop-review.md`
- `src/cli/docs/accounting/financial-situation/test-plan.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/acceptance.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/architecture-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/architecture.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/dependency-inventory.md`
- `src/cli/docs/contracts/CHANGELOG.md`
- `src/cli/docs/contracts/accounting-financial-situation-persistence.contract.yaml`
- `src/cli/docs/contracts/accounting-financial-situation.contract.yaml`
- `src/cli/docs/contracts/narratives/accounting-financial-situation-persistence.md`
- `src/cli/docs/contracts/narratives/accounting-financial-situation.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/FinancialSituationPipelineStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/Accounting/FinancialSituationContracts.cs`
- `src/cli/tests/IPWeb.AccountingImport.FunctionalTests/FinancialSituationImporterFunctionalTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/FinancialSituationRoleTests.cs`
- `src/cli/tests/python/test_financial_situation_role_oracle.py`
