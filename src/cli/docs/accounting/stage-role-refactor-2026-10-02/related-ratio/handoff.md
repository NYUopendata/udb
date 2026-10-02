# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；EF01 commit a01e3800a，SH01-RelatedRatio acceptance PASS，最終review/commit待辦。不要開始下一張直到本批commit。

## Next Recommended Actions

- 完成SH01-RelatedRatio最終review與本地commit，記下commit reference
- 下一張建議PrivateAllIncomes：讀本handoff、audit-board及migration SOP，重新做契約/QA/red/架構/green/實際來源驗收，不沿用本張通過狀態

## Guardrails / Decisions to Preserve

- 只限新.NET accounting CLI，正式DB零寫入
- 驗收容器固定udb-acceptance-accounting-sh01、127.0.0.1:14337、IPWEB_ACCOUNTING_SH01_RELATED_RATIO；原始/normalized/config保留.local不提交
- 兩輪間不reset；replay --reset只能在整個replay前清固定本批DB
- target schema來自documented production ERD，references來自既有formal snapshot；不宣稱重新擷取正式target schema

## Unresolved Blockers

_(none)_

## Open Questions

- shared allocator容量另批獨立審查；不得由fake allocator邊界測試推定已修

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/architecture-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-sop-preflight.md`

## Command Refs

- `test.py run --repo . --type dotnet --project src/cli/IPWeb.AccountingImport.slnx`
- `test.py run --repo . --type pytest --project src/cli/tests/python`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-replay.py --phase after --reset`
