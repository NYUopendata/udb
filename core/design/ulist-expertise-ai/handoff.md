# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W12c完成最新範圍的CLI交付盤點與根help修正；建置、1421一般測試與8組help通過，既有329 SQL及15 DDL證據有效。交付範圍詳delivery-audit.md，正式作業與延後項未標完成。

## Next Recommended Actions

- 已記錄[ULIST-QUALITY-01：姓名與專長品質問題漏記](../../../external/issues/ulist-name-expertise-quality-coverage-issue.md)。2026-11-06已修正校長／副校長與院聘教師正常候選的品質問題累加；狀態partially_implemented。剩代理人姓名、WRONG／拒絕來源涵蓋及資料庫／Excel端到端驗收。最新1441個單元測試案例通過，Release建置零警告錯誤；未部署、未回補既有批次，不影響本批人工已全數複審的結論。

- 本輪CLI執行範圍已完成；依operations.md提供實際設定與業務範圍後使用。
- 只有使用者另次要求才啟動正式部署、正式批次、網站或延後功能；不要恢復報價、費用、收據及額外演練。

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

- `core/design/ulist-expertise-ai/evidence/w12c-delivery-audit.json`

## File Refs

- `core/design/ulist-expertise-ai/delivery-audit.md`
- `core/design/ulist-expertise-ai/migration-plan.md`
- `core/design/ulist-expertise-ai/acceptance-spec.md`
- `src/ulist-cli/src/IPWeb.Ulist.Cli/CliEntrypoint.cs`
- `plan/backlog/ulist-expertise-ai-migration/resources/execution-plan.md`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
