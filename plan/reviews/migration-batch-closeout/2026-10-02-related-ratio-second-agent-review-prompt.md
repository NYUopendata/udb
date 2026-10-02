# RelatedRatio 最終批次審查

請以 code review 複核行為回歸、legacy等價、schema與交易失敗、SOP完整性；先列findings與行號，無findings亦列限制。

本批將財1-5 Rules保留N個business record、Shape固定展開4N；SQL序號改為交易allocated key減1，DataTable約束對齊documented ERD。對照基線a01e3800a的RelatedRatioPipelineStages／SqlRelatedRatioPersistence；legacy比率、lookup、錯誤順序與本批before真實來源replay一致。明示差異為trace粒度與SQL RPT_SEQ，其餘JSON內容一致。共用allocator未改。

驗證：test skill .NET1637pass/0fail/1skip（舊formal lookup）、Python224pass；本批2個SQL rollback均非skip。Build skill target cli Debug PASS。fresh Roslyn三compilation零錯誤、7 bindings不變。固定local14337 DB真實46列來源→兩輪368列、SEQ368，ordered values/numeric sums/日期/schema均PASS。QA前兩輪已完成並修正式oracle非零start及五位decimal。共享allocatorint容量獨立defer，owner與完成條件見audit-board。

git diff --cached --check已PASS；core.hooksPath未設定、.git/hooks/pre-commit無可執行hook。worklog/handoff由coding同lineage與receipt產生；目前明確保留commit待辦，提交後再更新commit reference。原有學生、report-migration及AGENTS變更未stage。

精確staged範圍（此prompt與後續review收據將另外加入）：

QA第3輪追加：`src/cli/docs/shared-cli-runtime/infrastructure-seed-agent-effectiveness-evaluation.md` 本次七面向§20，以及 `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/test-facts.json` native TRX摘要。均不改runtime。

- `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-architecture.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-bootstrap.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-replay.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-sop-preflight.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/acceptance.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/architecture-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/architecture.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/handoff.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/worklog.md`
- `src/cli/docs/contracts/CHANGELOG.md`
- `src/cli/docs/contracts/accounting-related-ratio-persistence.contract.yaml`
- `src/cli/docs/contracts/accounting-related-ratio.contract.yaml`
- `src/cli/docs/contracts/narratives/accounting-related-ratio-persistence.md`
- `src/cli/docs/contracts/narratives/accounting-related-ratio.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/RelatedRatioPipelineStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/RelatedRatioDataTable.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlRelatedRatioPersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/Accounting/RelatedRatioContracts.cs`
- `src/cli/tests/IPWeb.AccountingImport.FunctionalTests/RelatedRatioRoleFunctionalTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/RelatedRatioRollbackSqlTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/RelatedRatioPersistenceBoundaryTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/RelatedRatioRoleTests.cs`
- `src/cli/tests/python/test_related_ratio_acceptance_oracle.py`
- `src/cli/tools/acceptance/verify_related_ratio_mssql_acceptance.py`
