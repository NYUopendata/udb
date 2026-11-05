# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

S02依使用者指示僅確保CLI可執行作業；撤回W07f未提交報價測試。W12a的37/16720案CLI全流程證據保留。

## Next Recommended Actions

- 僅處理直接妨礙CLI讀案、執行、保存、查詢、續跑及匯出的缺陷；沒有具體缺陷不新增功能。
- 核價、費用核對、例外確認與交接交由人工業務流程；不恢復報價、費用、收據或額外演練工作。

## Guardrails / Decisions to Preserve

- AI新備註1至75碼點、純文字、禁止表情符號；人工既有規則不變。
- 保護既有41項變更，不推送、不做正式寫入或付費呼叫。
- 既有執行所需內部紀錄保留，不因延期展開移除重構；舊契約的費用／收據條件不再作本輪門檻。
- 網站及Windows驗收、正式切換與Python退役延後。

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/s02-execution-only.json`

## File Refs

- `core/design/ulist-expertise-ai/migration-plan.md`
- `core/design/ulist-expertise-ai/acceptance-spec.md`
- `plan/backlog/ulist-expertise-ai-migration/resources/execution-plan.md`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
