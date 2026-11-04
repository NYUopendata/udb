# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W01完成；尚未實作AI產品，所有AC仍待驗收。下一個邊界為W02固定回應契約與fixtures，再W05 Domain規則。

## Next Recommended Actions

- 依凍結Python製作合成資料與獨立固定回應oracle；先RED再移植字數、多選及predicate規則。
- 固定SQL契約並以隔離容器驗證三表與選定nullable欄，不修改正式資料。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w01-baseline.json`

## File Refs

- `core/design/ulist-expertise-ai/migration-plan.md`
- `core/design/ulist-expertise-ai/acceptance-spec.md`

## Command Refs

- `python3 -m unittest discover -s Scripts/ExpertiseCheck/expertise -p 'test_*.py' -v`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
