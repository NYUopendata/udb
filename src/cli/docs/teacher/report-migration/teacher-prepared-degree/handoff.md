# Session Handoff

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Current State

使用者已裁定以整合教師數據為基準；教1-5只在STAT `1-5` 摘要驗收比較時對照「專科」與明細「副學士」。新14352正式參照快照驗收容器已重播114整合明細58,098列；STAT、技職、整合明細與教1-5 view驗收通過。[正式契約](../../../contracts/teacher-prepared-degree.contract.yaml)及[驗收紀錄](formal-acceptance-2026-10-07.json)為當前權威。

## Next Recommended Actions

- 保持此對照只適用已鎖定SHA的114 STAT `1-5` 工作表；其他年度或來源另驗。
- 正式環境發布與正式資料寫入須走獨立程序。

## Guardrails / Decisions to Preserve

- 原plan-work唯讀；正式DB已依本次授權執行SELECT-only查核，禁止正式寫入、ACTIVE發布、歷史rank更新。
- 原隔離容器udb-acceptance-teacher-20261003/127.0.0.1:14347不reset；14351容器保留共源匯入與回滾／重試資料；14352容器只保留教1-5完整來源驗收資料。
- 環境變數顯式隔離，正式資料庫僅SELECT。
- 長期測試不放本次日期/count/port等任務流程；本地runner與receipt在.local。
- 只本地commit，不push。
- Degree view由正式參照快照建置；既有容器不可重跑建置流程。

## Unresolved Blockers

- 114來源範圍無未決的學歷對照；跨年度「專科」名稱仍須逐來源核定。

## Open Questions

- 無。

## Evidence Refs

- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/isolated-partial-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/red-evidence.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/green-evidence.md`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/profile-label-evidence.md`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/formal-acceptance-2026-10-07.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/formal-degree-reference-2026-10-07.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/level-bootstrap-verification-2026-10-07.json`

## File Refs

- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/candidate.contract.yaml`
- `src/cli/docs/teacher/report-migration/inventory.json`

## Command Refs

- `python3 src/cli/.local/teacher-prepared-degree-acceptance-task.py approved-create-and-verify`
- `python3 src/cli/.local/teacher-degree-profile-evidence.py`
- `git diff --check`
