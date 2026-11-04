# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W01/W02完成；W03a、W05a/b及W06a已完成獨立邊界。最新803一般測試通過。下一步W06b案件SQL查詢與RUN原子保存／恢復，再逐次執行器、API與CLI。

## Next Recommended Actions

- W06b核對實際QC/ROW_MAP及批次provider來源，測正常/WRONG、period歧義、重複QC與缺批次拒絕。
- SQL原子prepare保存設定／規則／原文快照；相同RUN_KEY重送恢復，驗DB提交結果不明與單RUN鎖。
- W07仍需驗14個未覆蓋封包oracle與HTTP失敗；W09/W10網站相容仍需Windows驗證。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06a-preparation.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/preparation.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewPreparation.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewSettingsFile.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewPreparationTests.cs`

## Command Refs

- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-restore --filter FullyQualifiedName~ReviewPreparationTests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
