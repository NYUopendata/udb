# Student internship institution narrative

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../student-internship-institution.contract.yaml`
- Changelog:
  - 1.2.0 / 2026-10-02: Faithful source-grain Rules, flat children in Shape, private parser, readonly query boundary and capacity/materialization corrections.
  - 1.1.0 / 2026-05-26: Closed dual-source acceptance, decoupled deterministic ids from lookup seed codes, and documented local `SYS_SYSTEM_DET` acceptance seeds.
  - 1.0.0 / 2026-05-26: Added the first internship student CLI slice contract for `學21 -> SIRD_STUDENT_INTERNSHIP_INSTITUTION` and `SIRD_STUDENT_INTERNSHIP_EQUITY`.

## Version 1.1.0

`學21` 已完成 dual-source normalized-workbook JSON replay 與 sequential MSSQL acceptance。真實 acceptance 使用 shared bootstrap renderer 建立 local MSSQL database，並補齊 slice-specific `SYS_SYSTEM_DET` seeds，讓高教司與技職司 `學21` 來源都能完成同一張 slice 的 lookup / persistence path 驗證。

這一版同時把 deterministic business key 改成只依賴 source-intrinsic values：`year`、`university_id`、`department_id`、`department_name`、`education_system_name`、`industry`。因此 acceptance DB 的 local `school_system_id` seed 只影響 lookup / persisted foreign-style value，不再影響 parent/detail linkage 或 artifact parity。

## Version 1.0.0

`學21` 是 student migration 在 `學1-1` 之後的下一張 internship slice。這張報表的實際權威來源不是人工切好的單檔，而是 156/OpenInfo 的兩份 raw multi-sheet workbook：高教司 `SRC-HEDB-INTERNSHIP-20-21` 與技職司 `SRC-TVEDB-INTERNSHIP-20-21`。兩份 workbook 的 `學21` sheet 形狀一致，都是 title row + grouped headers + subgroup headers 的 raw workbook，因此 SOP 主路徑先走 `normalize_student_excel.py` 扁平化，再交給 CLI `student-internship-institution import`。

這張 slice 的 target 不是單表，而是 parent/detail 兩張 raw tables：

- `SIRD_STUDENT_INTERNSHIP_INSTITUTION`
- `SIRD_STUDENT_INTERNSHIP_EQUITY`

Legacy 在 `StudentInternshipInstitution.Id` 內使用 `string.GetHashCode()` 產生 business key；CLI 明確改成 deterministic SHA-256 token 組合，避免 parent/detail linkage 隨 process 改變。這是本 slice 與 legacy 的刻意治理修正之一。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmStudentInternshipInstitution.cs`，真正的 mapping 與 persistence boundary 分別在：

- `CreateStudentInternshipInstitutionCommand.cs`
- `BatchInsertStudentInternshipInstitutionCommand.cs`
- `StudentInternshipInstitutionReport.cs`

CLI slice 對應 command 為 `student-internship-institution import`，由 student normalization tooling、worksheet reader、business rule stage、write plan、JSON persistence 與 MSSQL persistence 組成完整 import pipeline。

## Source Bindings

本 slice 綁定兩份原始來源：

| Source ID | Workbook | Worksheet | Observed rows |
| --- | --- | --- | --- |
| `SRC-HEDB-INTERNSHIP-20-21` | `(1階)學20、學21.學生實習(高教)(1141215).xlsx` | `學21` | `3337` |
| `SRC-TVEDB-INTERNSHIP-20-21` | `(1階)學20、學21.學生實習(技職冠華)-回填.xlsx` | `學21` | `3344` |

兩份 raw workbook 的 `學21` sheet 都有三層結構：

1. row 1：title `學21.學生實習機構及權益保障`
2. row 2：grouped headers（含 `投保情形(人次)` / `實習待遇(人次)`）
3. row 3：subgroup headers（`僅勞保`、`僅校外實習保險`、`兩者皆有`、`兩者皆無`、`工資`、`獎學金`、`津貼`、`無`）
4. row 4 起：data rows

## Normalization Bindings

SOP primary path：

`raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-internship-institution import`

Preprocessor 使用 `src/cli/config/student-normalization.headers.json` 內兩個 mapping：

- `student-internship-institution-hedb`
- `student-internship-institution-tvedb`

兩者輸出的 flat headers 相同，只是輸出檔名前綴保留 `高教司` / `技職司`，讓後續 CLI 仍可從 normalized artifact path 推出 `data_source = HEDB | TVEDB`。normalized workbook 保留 `設立別`、`學校類別`、`學校名稱` 等 provenance columns，但 persistence 階段只寫 target 需要的欄位。

Reader 也保留 raw grouped-header ingestion 的 compatibility path，能在 fixture / reverse-analysis 場景下直接接受 title + group + subgroup header block，但這不是 SOP 主路徑。

## Pipeline Bindings

Pipeline 仍使用 shared 七階段：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

Business rule 關鍵點：

- `data_source` 由檔名或 normalized artifact prefix 推出，保留五種允許值 `HEDB` / `TVEDB` / `MOE` / `STAT` / `ACCOUNTING`
- `university_key` 來自 `SYS_B_UNIVERSITY`
- `school_system_id` 來自 `SYS_SYSTEM_DET`
- 每筆 source row 產生：
  - 1 筆 institution parent row
  - 8 筆 equity/detail rows

## Persistence Bindings

Primary table 是 `SIRD_STUDENT_INTERNSHIP_INSTITUTION`，detail table 是 `SIRD_STUDENT_INTERNSHIP_EQUITY`。兩表都不依賴 `SYS_SEQ`；CLI 以 write-plan order 給定 `rpt_seq` placeholder，並在 MSSQL persistence 階段填入 `trx_date`，其餘 audit 欄位固定寫 `Robot` / `1`。

CLI 不再複製 legacy `GetHashCode()` identifier；改以：

`{year}-S21-{university_id}-{department_id}-{sha256_12(department_name)}-{sha256_12(education_system_name)}-{sha256_12(industry)}`

確保 parent `id` 與 child `internship_id` 在不同執行中仍穩定一致，而且不會被 acceptance/local lookup seed 的 `school_system_id` 值影響。

## Acceptance DB Bindings

此 slice 使用 shared bootstrap renderer。實際 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SYSTEM_DET`
- `SIRD_STUDENT_INTERNSHIP_INSTITUTION`
- `SIRD_STUDENT_INTERNSHIP_EQUITY`

`SYS_B_PERIOD`、`SYS_SEQ`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL` 仍屬 shared baseline readiness，但不是本 slice 的實際 call-site query/write dependency。

因為 repo 沒有追蹤 production `SYS_SYSTEM_DET` reference data，acceptance DB 只 seed 以 `SYSTEM_NAME` 為 lookup key 的 deterministic local `SCHOOL_SYSTEM` codes。這些 local codes 只作 lookup readiness 與 persisted value smoke；contract 已要求 deterministic business key 不依賴 `SCHOOL_SYSTEM`，避免 acceptance seed 改變 parent/detail ids。

## Quality Bindings

最低測試集合包括：

- Python normalization 能把 `學21` grouped headers 扁平化
- flat-header import 會產生 institution/equity write plan
- raw grouped header block compatibility path 可讀
- missing required header 在 `PrepareWrite` 前 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- `技職` 路徑仍可正確推得 `TVEDB`
- deterministic identifier 穩定且長度符合 DDL
- JSON persistence 與 MSSQL persistence 都能正確寫出兩張 target tables

## 2026-10-01 Stage effect amendment 1.1.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 1.2.0

角色與正確性修正採[逐項contract／QA](../../student/report-migration/stage-role-audit-2026-10-01/internship/contract-qa.md)，保留原source-intrinsic Id、原分類／zero／valid values／JSON與兩輪append。既有五來源mode保留。學20學制失敗保留structured原欄位，hours按DECIMAL(10,2)容量拒超界；Commit在任何Bulk前完成checked五offset及所有DataTables。Shared Seed不擴充。正式reference仍NOT_RUN。
