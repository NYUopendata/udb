# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting，c540c9294585a1678a4e4f9b74b1e857e498fc7d 已提交。HP01/QL01/DOC01 VERIFIED，整體仍NOT_COMPLETE。

## Next Recommended Actions

- 容量batch：先契約與QA，compiled red，再修checked容量，fresh Roslyn獨立gate與SQL/來源驗收
- 測試重構另設fixture契約及覆蓋等價驗證，不以刪除或skip換green

## Guardrails / Decisions to Preserve

- 不改schema為Int64、不改查詢predicate、is_old、ID normalization或其他領域CLI
- 新SQL測試使用local master opt-in及自行建立/銷毀GUID唯一資料庫，不依賴既有SH01資料
- 保留原始來源、既有dirty；不push、正式DB零寫入；驗收skip必須明示

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/maintenance-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-02-accounting-maintenance-review.md`
- `plan/reviews/migration-batch-closeout/2026-10-02-test-delivery-review.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`

## Command Refs

- `test.py run --repo . --state-root /tmp/accounting-ql-green --type dotnet --solution src/cli/IPWeb.AccountingImport.slnx -- --no-restore`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase maintenance --reset`
