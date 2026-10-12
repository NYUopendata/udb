# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；50561b4eeb4d50964fed1ee3a464ffa19891ae63完成FinancialSituation schema／MT01修正與驗收。EF01、SH01五張及MT01已驗證，HP01／QL01／DOC01待辦，整體NOT_COMPLETE。

## Next Recommended Actions

- 按SOP審查HP01各report私有parser之caller、責任與必要性，不直接全面刪除
- QL01保留既定current／old學校判定；DOC01另批核歷史handoff，不混入既有dirty

## Guardrails / Decisions to Preserve

- ACTIVE=N、YEAR＋UNIVERSITY_KEY整組upsert及原serial WHERE保持，不退回舊WinForms insert-only
- 舊WinForms無mixed update／LOG路徑，但也沒有完整DataTable length/nullability防護；不能稱舊版已全防護
- 只在udb-acceptance-accounting-financial／127.0.0.1:14341／IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION驗收；最後main100／LOG100／SEQ100
- reset只在每profile兩輪開始前，不在兩轮之間；documented ERD＋既有reference snapshot，非live capture
- M04非durable mixed-commit證據；SQLbyte、serial與allocator容量限制保留；不push、不動正式DB

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/materialization-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-materialization-review.md`
- `Docs/COE/2026-10-02-financial-situation-existing-log-date-overflow.md`

## Command Refs

- `test.py run --repo . --verification-plan-file /tmp/financial-mt-green-plan.json`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase materialization --reset`
