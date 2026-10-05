# Session Worklog

## 最新：研5兩份契約來源離線完成（2026-10-05）

Contract 1.1.0、有效RED、七階段實作及Expected／Observed無偏移；.NET1726通過／1正式跳過，Python357通過。兩真Excel每輪140733／20646筆、20欄雙輪與rollback/retry通過，14355庫最終463492列／SEQ463491。正式schema/reference未驗證、本批提交、未push。

Coding共同lineage `a60eaaee209b266a47473e37893228655fc7e66db6e6d67525dd4e75ca3f7632`：[研5worklog](report-migration/teacher-research-sponsor/worklog.md)、[研5handoff](report-migration/teacher-research-sponsor/handoff.md)、[驗收證據](report-migration/teacher-research-sponsor/acceptance.md)。以下保留已提交歷史。


## 最新：研4（2026-10-04）

研4兩份契約來源已完成離線驗收，本批提交；正式參照未驗證、非18份歷史來源全覆蓋。詳見 [研4驗收](report-migration/intellectual-property/acceptance.md)、[研4worklog](report-migration/intellectual-property/worklog.md) 與 [研4handoff](report-migration/intellectual-property/handoff.md)。其他未提交表冊成果維持獨立，不納入本次commit。

以下保留既有紀錄。

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Summary

研1已依SOP完成contract/QA、Red、實作、架構審查、完整green、三來源隔離SQL雙輪與rollback/retry，root final review PASS_WITH_DISCLOSED_LIMITS；本地commit e8ceb3f7453be605b832f9e363533f671a05bc6b，未push。

## Completed Work

- 盤點研究類7暫定身分、17提供單位關係、134候選workbooks；只完成研1。
- 研1七階段與15欄provider-independent plan；原始source manifest hash綁定；統一normalization入口。
- 三來源85/85/74 rows，target每輪1020/1020/888 rows；兩輪不reset、全既有rows保持、bulkfail rollback及retry。
- 修正root發現的oracle空inlineStr physical-blank誤判；三來源逐cell datatype無歧義，expected重新核對一致。

## Recent Commits

- `e8ceb3f74 feat: 完成研1計畫經費匯入與離線驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`
- `ab022d227 feat: 新增校務評鑑 CLI 匯入 (#312)`
- `e9326f370 [codex] 初始化治理 scaffold (#310)`
- `df5332186 <feat>:(評1-3統計說明更新)</feat> (#313)`

## Verification Summary

.NET 1597 passed/1 formal-reference skipped；Python245 passed；freshRoslyn 0 semantic errors、7 slice bindings；最後CLI build0diagnostics。DB最終6877 rows含sentinel，SEQ_RPT6876。38檔scoped commit前cachedcheckPASS；無可執行pre-commit hook。

## Retained Issues / Follow-up

- Formal reference NOT_RUN；正式identity metadata NOT_VERIFIED。
- identity(101,3)、collation/CP950、UT- school keys與Public/Reg屬離線fixtures。
- 不宣稱normalizer所有formula/textblank通用等價；只驗三選定來源。
- 研2derived關係待設計審查；研3至研7未實作。

## Governance Delta

Root架構與final review分離；final finding以regression red→fix→全Pythongreen關閉。worklog/handoff由同一validated bundle與receipt產生，保留正式未驗限制。禁止push。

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

## 最新研6工作紀錄（2026-10-05）

本輪完成研6Contract鎖版、61項有效RED＋root修正5項RED、67專屬GREEN、Observed32/7/360/0、全.NET1747PASS／1formalSKIP、Python383PASS／28subtests，17來源JSON/兩輪SQL/rollback/retry與root獨立source oracle通過。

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
