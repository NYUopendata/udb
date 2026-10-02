# Student internship situation narrative

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../student-internship-situation.contract.yaml`
- Changelog:
  - 1.2.0 / 2026-10-02: Faithful source-grain Rules, flat children in Shape, private parser, readonly query boundary and capacity/materialization corrections.
  - 1.0.0 / 2026-05-26: Added the second internship student CLI slice contract for `學20 -> SIRD_STUDENT_INTERNSHIP_SITUATION`, `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS`, and `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`.

## Version 1.0.0

`學20` 是 student internship family 在 `學21` 之後的下一張 sibling slice。權威來源同樣是 156/OpenInfo 的兩份 raw multi-sheet workbook：高教司 `SRC-HEDB-INTERNSHIP-20-21` 與技職司 `SRC-TVEDB-INTERNSHIP-20-21`。這張報表的 raw sheet 不是 flat workbook，而是 title row + group header row + subgroup row + gender/detail row 的四層 header block，所以 SOP 主路徑先走 `normalize_student_excel.py` 扁平化，再交給 CLI `student-internship-situation import`。

這張 slice 的 target 不是單表，而是 1 個 parent table 加 2 個 detail tables：

- `SIRD_STUDENT_INTERNSHIP_SITUATION`
- `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS`
- `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`

Legacy 在 `StudentInternshipSituation.Id` 內使用 `string.GetHashCode()` 產生 business key；CLI 明確改成 deterministic SHA-256 token 組合，避免 parent/detail linkage 隨 process 改變，同時不依賴 acceptance/local lookup seed 的 `school_system_id`。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmStudentInternshipSituation.cs`，真正的 mapping 與 persistence boundary 分別在：

- `CreateStudentInternshipSituationCommand.cs`
- `BatchInsertStudentInternshipSituationCommand.cs`
- `StudentInternshipSituationReport.cs`

CLI slice 對應 command 為 `student-internship-situation import`，由 student normalization tooling、worksheet reader、business rule stage、write plan、JSON persistence 與 MSSQL persistence 組成完整 import pipeline。

## Source Bindings

本 slice 綁定兩份原始來源：

| Source ID | Workbook | Worksheet | Observed rows |
| --- | --- | --- | --- |
| `SRC-HEDB-INTERNSHIP-20-21` | `(1階)學20、學21.學生實習(高教)(1141215).xlsx` | `學20` | `1512` |
| `SRC-TVEDB-INTERNSHIP-20-21` | `(1階)學20、學21.學生實習(技職冠華)-回填.xlsx` | `學20` | `1449` |

兩份 raw workbook 的 `學20` sheet 都有四層結構：

1. row 1：title `學20.學生實習情形`
2. row 2：main grouped headers（`寒假實習`、`暑期實習`、`全學期/單一學期`、`學期期間實習`、`全學年實習`）
3. row 3：subgroup headers（`人次` / `總時數`；`全學年實習` 的計數欄是 `人數`）
4. row 4：gender/detail headers（`男` / `女` / `總時數`）
5. row 5 起：data rows

## Normalization Bindings

SOP primary path：

`raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-internship-situation import`

Preprocessor 使用 `src/cli/config/student-normalization.headers.json` 內兩個 mapping：

- `student-internship-situation-hedb`
- `student-internship-situation-tvedb`

兩者輸出的 flat headers 相同，只是輸出檔名前綴保留 `高教司` / `技職司`，讓後續 CLI 仍可從 normalized artifact path 推出 `data_source = HEDB | TVEDB`。normalized workbook 保留 `設立別`、`學校類別`、`學校名稱` 等 provenance columns，但 persistence 階段只寫 target 需要的欄位。

這張報表的 normalization 有兩個刻意 alias / semantic decisions：

1. raw workbook 寫的是 `暑期實習`，但 legacy command 與 CLI canonical header 使用 `暑假實習*`；preprocessor 與 CLI header aliases 會把 `暑期` 正規化成 `暑假`。
2. raw workbook 的 `全學年實習` 計數欄標示為 `人數`，但 target table 只有 generic `count` 欄位，CLI canonical header 仍用 `全學年實習人次男/女`。這是已記錄的語意折疊，不是 accidental drift。

Reader 也保留 raw grouped-header ingestion 的 compatibility path，能在 fixture / reverse-analysis 場景下直接接受四層 header block，但這不是 SOP 主路徑。

## Pipeline Bindings

Pipeline 使用 shared 七階段：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

Business rule 關鍵點：

- `data_source` 由檔名或 normalized artifact prefix 推出，保留五種允許值 `HEDB` / `TVEDB` / `MOE` / `STAT` / `ACCOUNTING`
- `university_key` 來自 `SYS_B_UNIVERSITY`
- `school_system_id` 來自 `SYS_SYSTEM_DET`
- 每筆 source row 產生：
  - 1 筆 situation parent row
  - 10 筆 period-stats detail rows（5 periods * male/female）
  - 5 筆 period-hours detail rows

## Persistence Bindings

Primary table 是 `SIRD_STUDENT_INTERNSHIP_SITUATION`，detail tables 是 `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS` 與 `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`。三表都不依賴 `SYS_SEQ`；CLI 以 write-plan order 給定 `rpt_seq` placeholder，並在 MSSQL persistence 階段填入 `trx_date`，其餘 audit 欄位固定寫 `Robot` / `1`。

CLI 不再複製 legacy `GetHashCode()` identifier；改以：

`{year}-S20-{university_id}-{department_id}-{sha256_12(department_name)}-{sha256_12(education_system_name)}`

確保 parent `id` 與 child `situation_id` 在不同執行中仍穩定一致，而且不會被 acceptance/local lookup seed 的 `school_system_id` 值影響。這個 identifier 另有 DDL guard：長度必須 `<= 50`，對應 `SIRD_STUDENT_INTERNSHIP_SITUATION.id VARCHAR(50)`。

## Acceptance DB Bindings

此 slice 使用 shared bootstrap renderer。實際 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SYSTEM_DET`
- `SIRD_STUDENT_INTERNSHIP_SITUATION`
- `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS`
- `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`

`SYS_B_PERIOD`、`SYS_SEQ`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL` 仍屬 shared baseline readiness，但不是本 slice 的實際 call-site query/write dependency。

因為 repo 沒有追蹤 production `SYS_SYSTEM_DET` reference data，acceptance DB 只 seed 以 `SYSTEM_NAME` 為 lookup key 的 deterministic local `SCHOOL_SYSTEM` codes。這些 local codes 只作 lookup readiness 與 persisted value smoke；contract 已要求 deterministic business key 不依賴 `SCHOOL_SYSTEM`，避免 acceptance seed 改變 parent/detail ids。

## Quality Bindings

最低測試集合包括：

- Python normalization 能把 `學20` 四層 grouped headers 扁平化
- flat-header import 會產生 situation/stats/hours write plan
- raw grouped-header compatibility path 可讀，且 `暑期 -> 暑假` alias 與 `全學年女欄位` 不會漏掉
- missing required header 在 `PrepareWrite` 前 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- `技職` 路徑仍可正確推得 `TVEDB`
- deterministic identifier 穩定、長度符合 DDL，且超長時 fail-fast
- JSON persistence 與 MSSQL persistence 都能正確寫出三張 target tables

## 2026-10-01 Stage effect amendment 1.0.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 1.2.0

角色與正確性修正採[逐項contract／QA](../../student/report-migration/stage-role-audit-2026-10-01/internship/contract-qa.md)，保留原source-intrinsic Id、原分類／zero／valid values／JSON與兩輪append。既有五來源mode保留。學20學制失敗保留structured原欄位，hours按DECIMAL(10,2)容量拒超界；Commit在任何Bulk前完成checked五offset及所有DataTables。Shared Seed不擴充。正式reference仍NOT_RUN。
