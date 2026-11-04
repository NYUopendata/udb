# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06b2案件來源查詢完成獨立邊界。最新51項SQL測試、15項DDL檢查、811一般測試通過；查詢與保存尚未原子整合，W06整體未完成。

## Next Recommended Actions

- W06b3把查詢與RUN保存整合，驗兩步間原文／QC人工狀態變更不能產生不一致RUN；保持重送原快照語意。
- 完成單RUN執行協調鎖、失鎖停派工、逐次attempt與恢復；補真正COMMIT斷線fault injection。
- W07接14個未覆蓋封包oracle、HTTP失敗及API輸入隱私驗證；W09/W10另需Windows網站驗證。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06b2-case-query.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/case-query.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewPreparation.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewCaseQuery.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewCaseQuery.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewCaseDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewRunDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewQueryScopeTests.cs`
- `docker/ulist-import-mssql/test-expertise-review-schema.py`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06b2-final.json --store-tests --case-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
