# Student Report Migration Handoff

Document metadata:
- Version: 1.3.0
- Status: active
- Last updated: 2026-05-27
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 1.3.0 / 2026-05-27: Closed `SirdGraudatedMasterAndDoctorateThesis`, recorded dual-source thesis acceptance closeout, and moved the next recommendation to `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`.
  - 1.2.0 / 2026-05-27: Closed `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`, recorded dual-source college-grand acceptance closeout, and moved the next recommendation to `SirdGraudatedMasterAndDoctorateThesis`.
  - 1.1.0 / 2026-05-27: Closed `SirdParticipationStatisticscs`, recorded `SYS_RPT_MST`-backed acceptance closeout, and moved the next recommendation to `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`.
  - 1.0.0 / 2026-05-27: Closed `學19 / MoePartTimeStudentAssistantAvgSalary`, recorded assistant-family closeout, and moved the next recommendation to `SirdParticipationStatisticscs`.
  - 0.9.0 / 2026-05-27: Closed `學18 / MoePartTimeStudentAssistantImplementation` and moved the next recommendation to `學19 / MoePartTimeStudentAssistantAvgSalary`.
  - 0.8.0 / 2026-05-26: Closed `學17 / MoePartTimeStudentAssistant` and moved the next recommendation to `學18 / MoePartTimeStudentAssistantImplementation`.
  - 0.7.0 / 2026-05-26: Closed `學20 / StudentInternshipSituation` and moved the next recommendation to `學17 / MoePartTimeStudentAssistant`.
  - 0.6.0 / 2026-05-26: Closed `學21 / StudentInternshipInstitution` and advanced the next recommendation to `學20 / StudentInternshipSituation`.
  - 0.5.0 / 2026-05-26: Rebound `學1-1` to the Python normalization path fed from the 156 統計處 multi-sheet raw workbook.
  - 0.4.0 / 2026-05-25: Closed the first STAT slice gates, updated gate semantics to production-equivalent acceptance DB sign-off, and advanced the slice to `CLI_DONE`.
  - 0.3.0 / 2026-05-22: Added first STAT slice implementation handoff and remaining gates.
  - 0.2.0 / 2026-05-21: Added student migration checklist and updated first-slice recommendation to internship `學20` / `學21`.
  - 0.1.0 / 2026-05-21: Preserved student-only handoff after moving school17 evidence to `../../school/report-migration/`.

## Current State

Student migration 目前已完成九張 slices：

- `STAT_STUDENT_STATISTICS` / `學1-1`
- `StudentInternshipInstitution` / `學21`
- `StudentInternshipSituation` / `學20`
- `MoePartTimeStudentAssistant` / `學17`
- `MoePartTimeStudentAssistantImplementation` / `學18`
- `MoePartTimeStudentAssistantAvgSalary` / `學19`
- `SirdParticipationStatisticscs` / `TVEDB 學15` + `HEDB 學19`
- `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` / `TVEDB 學2-3` + `HEDB 學20-2`
- `SirdGraudatedMasterAndDoctorateThesis` / `TVEDB 學2-4` + `HEDB 學20-3`

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

`student-migration-checklist.md` 已將 `STAT_STUDENT_STATISTICS`、`StudentInternshipInstitution`、`StudentInternshipSituation`、`MoePartTimeStudentAssistant`、`MoePartTimeStudentAssistantImplementation`、`MoePartTimeStudentAssistantAvgSalary`、`SirdParticipationStatisticscs`、`SirdCollegeGrandPeopleStatisticsAndDegreeInfo` 與 `SirdGraudatedMasterAndDoctorateThesis` 標記為 `CLI_DONE`；九張 slice 都以 production-equivalent acceptance DB sign-off 關閉。

目前 local acceptance 相關狀態：

- bootstrap renderer 會在 temporary run dir 產生 `appsettings.local.json` connection override；任何 repo-local 或 temp-run secret 檔都必須保持 untracked，不可提交。
- `accounting-import-mssql` container 已重新初始化；最新 accepted student DB 為 `IPWEB_STUDENT_THESIS_IT`，目前保留 thesis dual-table結果：master `4616` rows、detail `60008` rows、master `RptSeq=0..4615`、detail `RptSeq=0..60007`、`SEQ_RPT.NOW_VALUE=64624`。
- shared bootstrap renderer 現在已支援 `SYS_RPT_MST` seed / verify / smoke，可直接供後續需要 `RPT_MST_KEY` lookup 的 slices 重用。
- `src/cli/tools/acceptance_db/university_seed.py` 已修補 openpyxl 生成 workbook 的 `/xl/...` worksheet target path parsing；local acceptance 額外用最小 `extra-school-list.xlsx` 補 `1148` / `1R04` 兩筆 school ids。
- 最新 thesis acceptance 額外固定兩個 slice-specific quirks：TVEDB raw `學2-4` 沒有 `學籍分組`，須由 normalizer 補 blank canonical 欄位；HEDB normalized workbook 的 fraction cell 可能以 scientific notation 出現，CLI parser 已支援。

## Initial Evidence

第一輪已確認的主要來源：
- `ImportExcel/OpenData/Student/*.cs`：student WinForms 匯入入口。
- `ImportExcel/OpenDataInputModel/Student`：student input model、command、DTO 與 read model。
- `ImportExcel/Procedure.cs`：student / HEIP student 表冊代碼常數。
- `Docs/ERD/HEIP_114_PRODUCTION/tables`、`Docs/ERD/IP_114_PRODUCTION/tables`：target table `CREATE TABLE` DDL source。
- `/home/cys/mnt/openinfo/.../114年度/原始資料來源`：156/OpenInfo source workbook candidates。
- `src/cli/docs`：既有 accounting CLI 文件慣例，可作為 student 文件結構參考。

## Gate

Student 表冊進入 CLI migration 前，至少需要完成：
- legacy form pipeline 反查。
- 目標資料表與 business key 確認。
- source workbook 樣本確認。
- header flattening / normalization 規則確認。
- dry-run 或 normalized output 驗證。
- persistence 等價驗證；若涉及資料庫寫入，需有 container 或正式測試庫證據。

## Current Acceptance Gate Reference

最新 slice 的 closeout source of truth 是 `student-sird-graudated-master-and-doctorate-thesis/acceptance-evidence.md`：

- production-equivalent acceptance DB sign-off：已完成。
- evidence tier：Tier B（source copy replay artifact -> DB verification）。
- SOP primary path：雙方校庫 raw workbook -> `normalize_student_excel.py` -> normalized workbook -> CLI import。
- HEDB `sourceHeaderRows=[1,2,3,4]`、`sourceDataStartRow=5`；TVEDB `sourceHeaderRows=[1]`、`sourceDataStartRow=2`。
- TVEDB raw `學2-4` 沒有 `學籍分組`；normalized workbook 會在尾端補 blank canonical `學籍分組`，之後 importer 再 fallback 成 `"-"`。
- thesis dual-table acceptance 已驗證 combined master `4616`、detail `60008`、master `RptSeq=0..4615`、detail `RptSeq=0..60007`、`SEQ_RPT.NOW_VALUE=64624`。
- HEDB blank-rate / TVEDB percent-literal spot checks 與 DB 一致，且 HEDB scientific-notation fraction literals 已被 acceptance 鎖住。
- acceptance `SYS_B_UNIVERSITY` seeds 使用 114 學校清單 + 最小補丁 `extra-school-list.xlsx`，以覆蓋停辦/宗教研修學院 school ids `1148`、`1R04`。
- 真實 production database 不在本 slice SOP 驗收邊界內。

## Suggested Next Slice

本 slice 已完成。若要繼續 student 系列，下一張建議直接接：

- `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS` / TVEDB `學5` + HEDB `學8(上下)`

理由：

- 使用者已明示所有非統計處 student 類表冊都要以 HEDB + TVEDB 同一張 slice 驗收，`學5` / `學8(上下)` 也不例外。
- checklist 已明確列出雙來源候選：TVEDB `學生類.xlsx / 學5` 與 HEDB `114【校庫】學生類.xlsx / 學8(上下)`。
- thesis 已把 dual-source normalized workbook、`SYS_B_UNIVERSITY`/`SYS_SYSTEM_DET` lookup、`SEQ_RPT` allocation 與 acceptance DB SOP 再跑通；下一張可沿用同一條雙方校庫 closeout 路徑，轉進單表 continuing-education slice。
