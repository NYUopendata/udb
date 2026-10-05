# Session Handoff

## 最新入口：研5（2026-10-05）

研5兩份113第三次profile離線完成，本批提交、未push。見 [研5handoff](report-migration/teacher-research-sponsor/handoff.md) 與 [驗收結果](report-migration/teacher-research-sponsor/acceptance.md)。專用14355保留463492列／SEQ463491；正式schema/reference及其餘歷史profile未驗證。其他表冊未提交成果保留，不自動開始研6。


## 最新：研4（2026-10-04）

研4兩份契約來源已完成離線驗收，本批提交；正式參照未驗證、非18份歷史來源全覆蓋。詳見 [研4驗收](report-migration/intellectual-property/acceptance.md)、[研4worklog](report-migration/intellectual-property/worklog.md) 與 [研4handoff](report-migration/intellectual-property/handoff.md)。其他未提交表冊成果維持獨立，不納入本次commit。

以下保留既有紀錄。

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Current State

refactor/research 已本地提交研1 e8ceb3f7453be605b832f9e363533f671a05bc6b；review PASS_WITH_DISCLOSED_LIMITS，未push。隔離容器udb-acceptance-research-20261003保留供review，不reset。

## Next Recommended Actions

- 先完成本次worklog/handoff與board治理收尾commit。
- 按順序查研2derived/report view證據並交contract/QA設計；未核准前不建立第二importer。

## Guardrails / Decisions to Preserve

- 只在udb-research worktree作業；正式DB零連線、原始Excel唯讀。
- Formal reference NOT_RUN、offline identity/collation/key限制不改標。
- 每slice獨立SOP gates；不得將研1驗收當研2或其他表冊完成。
- 禁止push、禁止操作其他容器，已驗庫不reset。

## Unresolved Blockers

_(none)_

## Open Questions

- 研2唯一具名候選檔已標刪除，其derived view與registry輸出是否足以形成既有研1衍生驗收，需root審定。

## Evidence Refs

- `plan/reviews/migration-batch-closeout/2026-10-03-research-1-second-agent-review.md`
- `src/cli/docs/research/report-migration/research-1-acceptance.md`
- `.local/research-1-acceptance/replay/receipt.json`
- `.local/research-1-acceptance/source-cell-type-audit.json`
- `/tmp/research-1-inline-blank-fullgreen`
- `/tmp/research-1-fullgreen/trx`
- `/tmp/build-diagnostics-nl0nxktv.json`

## File Refs

- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`
- `src/cli/docs/contracts/research-industry-cooperative-research-project.contract.yaml`

## Command Refs

- `git diff --cached --check`
- `coding commit generate -> validate -> commit`
- `build collect -> execute --catalog /tmp/research-1-build-catalog.json --target research-cli`
- `test run --type pytest --project src/cli/tests/python`
- `research_industry_acceptance.py verify-replay`

## 最新研6交接（2026-10-05）

研6全17來源離線驗收完成，root四gate獨立PASS；主2011／從8041，正式schema/reference尚未驗證。待root選擇性stage/hooks/commit後記錄實際hash，禁止push，不開始研7。

[研6worklog](report-migration/spin-out/worklog.md)、[研6handoff](report-migration/spin-out/handoff.md)、[驗收](report-migration/spin-out/acceptance.md)、[root驗收審查](report-migration/spin-out/root-acceptance-review.md)。以上新增研6狀態；前文研2／研3及研4／研5歷史紀錄與共同lineage保持。

研6已提交 `68cd35dfd945574e849fba39d34fd56d8465f0b3`；範圍與保留項目見 `report-migration/spin-out/commit-receipt.md`。

## 最新研7交付（2026-10-05）

研7全部14來源離線migration完成，root四gate獨立PASS；新cooperative command、共用同表persistence、category2/investment0，.NET1826PASS/1formalSKIP、Python406PASS。每輪320来源+261模擬補零＝581主/2324從，兩輪不reset及child真rollback/retry通過，最終1239/4953。正式schema/reference未驗；待root scoped commit，禁止push。

[研7worklog](report-migration/cooperative/worklog.md)、[研7handoff](report-migration/cooperative/handoff.md)、[驗收](report-migration/cooperative/acceptance.md)、[root審查](report-migration/cooperative/root-acceptance-review.md)。既有研2、研3候選及其他dirty保持，未開始其他slice。

研7已提交 `6eddc39a8fc4f97c1ae3b3b98acd5c50198fdd2e`；[提交紀錄](report-migration/cooperative/commit-receipt.md)。未push。

## 最新研3進度（2026-10-05）

研3選定11410最新第三次兩來源，資料年度113，離線migration完成。Contract1.0.1／七階段／新research-authorization CLI；InvalidCount整批拒絕且公開原file/row/column/raw，原numeric精度不round。最新Observed為research-authorization/observed-graph-amended2.json，原numeric→normalizedtext僅同raw承載，其他歷史/failed圖保留。

.NET1918PASS／1既有formal SKIP、Python435PASS；每輪123來源→861列，兩輪不reset、五schema／三sequence／十InvalidCount真CLI負向與bulk rollback/retry通過，最終2150列/SEQ2150。正式schema NOT_VERIFIED、reference NOT_RUN，113 SIM校與identity(101,3)/CP950僅offline。root獨立原XML／live SQL／negative／rollback／20lock審查PASS，待scoped commit，不push。

[研3驗收](report-migration/research-authorization/acceptance.md)、[交接](report-migration/research-authorization/handoff.md)、[修訂](report-migration/research-authorization/amendment.md)。研2及其他既有dirty保持；研7已提交不改。

研3已提交 `9aa327a43061d24cab7c11318b65aeecc6517d6d`；[提交紀錄](report-migration/research-authorization/commit-receipt.md)。離線驗收完成，正式schema／reference未驗證，未push。
