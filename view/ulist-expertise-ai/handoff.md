# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W01/W02及W05a/W05b Domain邊界完成；W05策略接線與完整AC01仍待W07解析。下一步W03三表與nullable欄契約／隔離驗證，再W06執行器及W07 adapters。

## Next Recommended Actions

- 固定三表、FK/唯一性、nullable來源欄及LOG契約，隔離容器有效RED→GREEN。
- 保留14個API封包oracle待W07，不能降低AC01驗收。
- B04正式成果路徑已向使用者詢問；Windows網站環境及正式模型／預算仍待確認。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w05b-remarks.json`

## File Refs

- `src/ulist-cli/src/IPWeb.Ulist.Domain/ExpertiseReview/Remarks.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ExpertiseRemarkRulesTests.cs`

## Command Refs

- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-restore --filter FullyQualifiedName~ExpertiseRemarkRulesTests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
