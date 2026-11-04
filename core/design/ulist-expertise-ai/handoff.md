# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W01/W02完成；W03a、W05a/b、W06a及W06b1完成獨立邊界。最新13項RUN資料庫測試、15項DDL檢查、803一般測試通過；W06整體仍未完成。

## Next Recommended Actions

- W06b2實作案件SQL查詢：核對QC/ROW_MAP、批次provider、正常/WRONG、period歧義、重複QC與缺批次拒絕；不猜來源。
- 接prepare查詢與保存交易邊界，再做執行協調鎖、逐次嘗試／恢復；補COMMIT連線中斷真正fault injection。
- W07仍需14個封包oracle與HTTP失敗契約；W09/W10網站相容仍需Windows驗證。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06b1-run-persistence.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/run-persistence.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewRunStore.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewRunStore.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewRunDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/IPWeb.Ulist.ReviewDatabaseTests.csproj`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/packages.lock.json`
- `docker/ulist-import-mssql/test-expertise-review-schema.py`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06b1-green3.json --store-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
