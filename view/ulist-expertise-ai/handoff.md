# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06b3完成原子prepare獨立邊界；63項SQL測試、15項DDL檢查、812一般測試通過。W06尚缺執行協調鎖／attempt／恢復，CLI未接線。

## Next Recommended Actions

- W06c固定單RUN協調鎖及失鎖停派工契約；HTTP不持有SQL長交易，成功job續跑不得新增呼叫。
- 完成Started/Unknown/ArtifactPending逐次attempt與收據對帳；統一RUN→RESULT→ATTEMPT鎖順序，補COMMIT真實斷線注入。
- W07接14個未覆蓋封包oracle、HTTP失敗及API隱私驗證；W08用SqlReviewPreparationService接prepare，不能自行串兩個獨立交易。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06b3-atomic-prepare.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/atomic-prepare.md`
- `core/design/ulist-expertise-ai/contracts/run-persistence.md`
- `core/design/ulist-expertise-ai/contracts/case-query.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewPreparationService.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewPreparationService.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewRunStore.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewCaseQuery.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewAtomicPrepareDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewCaseDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewQueryScopeTests.cs`
- `docker/ulist-import-mssql/test-expertise-review-schema.py`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06b3-final2.json --store-tests --case-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
