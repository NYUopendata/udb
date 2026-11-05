# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W12b補齊精簡CLI作業說明；四個實際help、build及1421一般測試通過。W12a原始全量證據已重新核對有效；無新增產品功能。

## Next Recommended Actions

- 依S02最新範圍逐項對照兩份文件與現行測試證據，完成交付盤點；只修直接阻礙CLI作業的具體缺陷。
- 報價、費用、收據、網站及額外演練維持延後，人工業務可處理的事項不新增自動化。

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

- `core/design/ulist-expertise-ai/evidence/w12b-operations.json`

## File Refs

- `core/design/ulist-expertise-ai/operations.md`
- `core/design/ulist-expertise-ai/migration-plan.md`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
