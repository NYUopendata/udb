# Session Handoff

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Current State

研4兩份契約profile離線完成；refactor/research HEAD682a5b886未變，worktree含研2/AcademicExchange與研4未提交成果。DB14349保留11573列/SEQ11572，正式驗證未做。

## Next Recommended Actions

- 使用者要求提交時再做範圍化stage/hooks/commit，保留其他表冊dirty資料。
- 正式部署前獨立核對identity/collation與正式學校參照；不得用本輪模擬fixture當正式證據。
- 其他歷史profile或下一張表冊另依SOP審查，不自動擴大本批範圍。

## Guardrails / Decisions to Preserve

- 原Excel唯讀，正式DB零連線；所有既存containers不reset。
- numeric-only binary64/G15只在ReadSource，來源raw/type核對；文字與後續金額使用decimal，真三位小數拒絕。
- 既有七stage、唯一executor、不改kernal，warning per-import snapshot及失敗保留。

## Unresolved Blockers

_(none)_

## Open Questions

- 是否另行commit/push；不屬本次已核准交付範圍。

## Evidence Refs

- `src/cli/docs/research/report-migration/intellectual-property/acceptance.md`
- `src/cli/docs/research/report-migration/intellectual-property/evidence-index.json`
- `src/cli/.local/research4-replay-20261004/receipt.json`
- `src/cli/docs/research/report-migration/intellectual-property/observed-graph-1.1.0-complete.json`

## File Refs

- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`
- `src/cli/docs/research/report-migration/intellectual-property/contract-1.1.0.yaml`

## Command Refs

- `test run --type dotnet --solution src/cli/IPWeb.AccountingImport.slnx`
- `test run --type pytest --project src/cli/tests/python`
- `research_intellectual_property_acceptance.py verify-replay (完整實際命令見acceptance.md)`
