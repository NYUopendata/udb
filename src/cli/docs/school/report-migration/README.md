# School Report Migration

Document metadata:
- Version: 0.6.0
- Status: active
- Last updated: 2026-05-21
- Owner: School report CLI migration
- Scope: `src/cli/docs/school/report-migration`
- Changelog:
  - 0.6.0 / 2026-05-21: Moved the school17 pilot packet out of `student/` into the school report-family root.
  - 0.5.0 / 2026-05-21: Moved this packet under the student report-family root.
  - 0.4.0 / 2026-05-20: Recorded school17 container MSSQL acceptance so the pilot slice now closes the shared-SOP gate set.
  - 0.3.0 / 2026-05-20: Added school rollout checklist plus 校17 contract-review/test-plan artifacts so the current pilot slice aligns with the shared SOP.
  - 0.2.0 / 2026-05-20: Linked migration entry to the shared report-migration SOP under `shared-workbook-normalization/`; clarified that accounting is the first adopter, not the SOP boundary.
  - 0.1.0 / 2026-05-19: Established the initial migration documentation entry point, worklog, and handoff boundary.

## Purpose

本資料夾記錄 school / 課程網系列表冊由既有 `ImportExcel` WinForms 匯入流程收斂到 CLI / pipeline 的盤點、決策、驗證與交接紀錄。

本線與 accounting migration convergence 分支分開處理；accounting 的未完成變更不在此分支重做或搬移。

共用 migration SOP 仍以 `../../shared-workbook-normalization/migration-sop.md` 為主。該 SOP 並不是 accounting 專屬；accounting 只是第一個完整採用這套流程的表冊系列。

目前清單含校1-1、校1-2離線migration及校17歷史pilot。校1-2已移回 `udb-school`／`refactor/school`，入口為 [校1-2 packet](moe-tuition-fee-standard/README.md)，最新交接為 [2026-10-05校1-2交接](handoff-2026-10-05-school12.md)。

## Reading Order

1. `../../shared-workbook-normalization/migration-sop.md`
   - 先讀共用 workbook normalization / CLI migration SOP。
   - school slice 也沿用同一組 contract-first、red-first、acceptance gate 與 evidence 紀錄順序。
2. `school-migration-checklist.yaml`
   - 若在處理 school / 課程網 pilot slice，先看 machine-readable rollout board。
3. `school-migration-checklist.md`
   - 讀取對應的人類可讀 rollout 狀態與 acceptance evidence。
4. `worklog.md`
   - 讀取目前已完成的盤點、分支來源、初始範圍與待辦事項。
5. `handoff.md`
   - 讀取下一位接手者應使用的工作目錄、分支、檢查點與風險。
6. 校17 report packet
   - `school-teacher-teaching-ratio-migration-contract-review.md`
   - `school-teacher-teaching-ratio-test-plan.md`
   - `school-teacher-teaching-ratio.md`
7. Future school checklist / report folders
   - 後續 school / 課程網表冊可沿用校17作為 reference slice。

## Current Artifacts

| File | Purpose |
| --- | --- |
| `worklog.md` | school migration pilot 工作紀錄。 |
| `handoff.md` | school migration 分支交接、下一步與 gate。 |
| `school-migration-checklist.yaml` | school / 課程網 pilot slice 的 machine-readable rollout board。 |
| `school-migration-checklist.md` | school / 課程網 pilot slice 的 human-readable rollout board。 |
| `school-teacher-teaching-ratio-migration-contract-review.md` | 校17 shared-SOP review packet，含 baseline、root cause matrix、QA review。 |
| `school-teacher-teaching-ratio-test-plan.md` | 校17 GWT / AAA / technical guard 測試設計。 |
| `school-teacher-teaching-ratio.md` | 校17 teacher teaching ratio reverse analysis、schema evidence、來源檔與 acceptance 紀錄。 |

## Scope Boundary

此階段先建立 migration 工作線與初始盤點，不直接修改既有 `ImportExcel` 行為。2026-05-20 依使用者指定，先完成校17 teacher teaching ratio CLI slice；此 slice 屬校務/課程網報表，不代表 student 系列表冊已完成 CLI 等價。
