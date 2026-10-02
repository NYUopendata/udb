# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；FinancialSituation角色重構已驗證，完整SOP ACCEPTANCE_BLOCKED。尚未開始下一個batch。 角色重構與證據commit f62516d3105a43712f5727f448b78a87bae4f2d0。

## Next Recommended Actions

- 先讀本handoff／audit-board／COE，下一步針對TRX_DATE query投影提出獨立contract／QA／SQL red及修正；需另驗三來源兩輪成功更新
- schema enforcement與MT01需獨立review、混合write materialization／joint rollback驗證；通過前不標SH01完成

## Guardrails / Decisions to Preserve

- 使用者核准保留ACTIVE=N與YEAR＋UNIVERSITY_KEY整組更新，只有Rules／Shape重整
- 公立TRACE FACTOR=null、RESULT fallback；私校parsed sum=0含零label走fallback，nonpositive total不解析明細
- 固定udb-acceptance-accounting-financial/127.0.0.1:14341/IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION
- before DLL與source保留；reset僅固定DB且兩輪之間不得reset
- 既有formal snapshot與documented ERD非本次live capture；來源、local連線及reference rows不提交
- 不push、正式DB零寫入、保留既有dirty upsert-handoff等檔案

## Unresolved Blockers

- 既有LOG日期投影28字超varchar19，before/after第二輪皆失敗
- 完整DataTable／DataModel schema enforcement gate未通過

## Open Questions

- MT01與schema/date修正批次範圍需明確，不以本次role PASS代替其驗收

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/architecture-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-sop-review.md`
- `Docs/COE/2026-10-02-financial-situation-existing-log-date-overflow.md`

## Command Refs

- `test.py run --repo . --verification-plan-file /tmp/financial-situation-trx-plan.json`
- `AGENT_PYTHON_BIN=/tmp/udb-capital-venv/bin/python test.py run --repo . --type pytest --project src/cli/tests/python`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase after --reset`
