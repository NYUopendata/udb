# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W01/W02完成；W05 Domain及W03a SQL已分邊界提交。W03整體仍缺網站相容，W05完整策略接線／14個API封包oracle仍待；下一步W06設定凍結／SQL執行器。

## Next Recommended Actions

- W06先固定部署設定、自動載入與作業快照，缺失／無效拒絕建RUN；已建RUN不受設定檔修改影響。
- 依storage契約接隔離SQL prepare、run lease、逐次attempt及恢復；再接API adapters。
- W09網站EF/LOG與同案人工流程、W10派工計數仍需Windows驗證。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w03a-storage.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/storage.md`
- `docker/ulist-import-mssql/06-expertise-review.sql`
- `docker/ulist-import-mssql/test-expertise-review-schema.py`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w03a-green2.json`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
