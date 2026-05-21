# School Migration Checklist

Document metadata:
- Version: 1.3.0
- Status: active
- Last updated: 2026-05-21
- Changelog:
  - 1.3.0 / 2026-05-21: Moved the school rollout board to `school/report-migration/`.
  - 1.2.0 / 2026-05-20: Added school17 acceptance DB dependency inventory and evidence tier closeout.
  - 1.1.0 / 2026-05-20: Recorded school17 container MSSQL acceptance and promoted the pilot slice to `CLI_DONE`.
  - 1.0.0 / 2026-05-20: Established the school-series rollout board and recorded 校17 as the first shared-SOP pilot slice.

## Scope

這份 checklist 是目前 school / 課程網 CLI migration 的 active rollout board，位於 school report-family root。

Shared SOP：`../../shared-workbook-normalization/migration-sop.md`

Machine-readable checklist：`school-migration-checklist.yaml`

## Status Legend

- `DISCOVERED`：已完成盤點，確認這張表在 migration 範圍內。
- `CLI_PENDING`：contract、實作或 acceptance gate 尚未全部關閉，不能標記完成。
- `CLI_DONE`：shared SOP 所需 gate 已完成，包含 row/value/numeric MSSQL acceptance。

## Slice Checklist

| Report | Legacy source | Target tables | State | Evidence state | Next action |
| --- | --- | --- | --- | --- | --- |
| `school_17` / `校17` | `FrmStatTeacherTeachingRatio.cs` | `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`, `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION` | `DISCOVERED`, `CLI_DONE` | contract、reverse analysis、schema guard、functional/unit tests、156 JSON acceptance、container MSSQL acceptance、verifier output 已記錄 | 作為後續 school slice 的 shared-SOP reference slice。 |

## Gate Snapshot: 校17

- [x] Contract entry exists and remains machine-readable.
- [x] Legacy form/table equivalence is reviewed.
- [x] Source headers are locked for legacy flat headers and 校17 course-network header block.
- [x] XLSX DTO、business row、write plan、persistence data model 已分層。
- [x] Persistence adapters cover JSON artifact provider 與 MSSQL dual-table bulk insert.
- [x] DataTable column order、non-nullability、string max length 與 ERD DDL 對齊，並有 unit guards。
- [x] Dry-run / JSON path 仍需做 DB reference lookup，但不寫 DB。
- [x] Acceptance DB dependency inventory 已記錄，區分 actual call-site dependencies 與 shared baseline readiness。
- [x] Source fixture governance 與 evidence tier 已記錄；目前為 Tier B，mounted source direct compare 不可得。
- [x] Container MSSQL acceptance 已完成；`full_time_teacher_teaching_ratio`、`part_time_teacher_teaching_ratio`、`allocation` numeric sums 均與 parity anchor 一致。

Acceptance closeout notes：
- Reused container：`accounting-import-mssql`；isolated DB：`IPWEB_SCHOOL17_ACCEPTANCE_IT`。
- 因原先記錄的 mounted 156 原始檔在本次 runtime 不可見，DB gate 以 `/tmp/ipweb-school17-acceptance/school17-artifact.json` materialize 的等價 legacy workbook 完成 closeout。
- Verifier：`src/cli/tools/verify_teacher_teaching_ratio_mssql_acceptance.py`，結果檔 `/tmp/ipweb-school17-mssql-acceptance/school17-mssql-verification.json`。
