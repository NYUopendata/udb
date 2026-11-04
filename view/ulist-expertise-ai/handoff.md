# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W01/W02完成；W05a字數／分類118案例通過，W05仍缺備註及策略；AC01仍部分。

## Next Recommended Actions

- W05b實作備註引文驗證、逐選項工作與彙整，先以剩餘Python案例取得有效RED。
- W03固定SQL契約並隔離驗證，再接W06/W07產品。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w05a-rules.json`

## File Refs

- `src/ulist-cli/src/IPWeb.Ulist.Domain/ExpertiseReview/Classification.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ExpertiseReviewRulesTests.cs`

## Command Refs

- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-restore --filter FullyQualifiedName~ExpertiseReviewRulesTests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
