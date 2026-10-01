# Narrative: student-stat-foreign-student-statistics

Version: 0.4.0
Status: architecture restoration and full isolated MSSQL acceptance passed
Date: 2026-10-01

## Version 0.3.0

- Restored legacy-equivalent `ForeignTotal`(male/female) persistence for `學3-7` (`StudentsByNationAndGrade`).
- Added bootstrap SQL renderer acceptance test coverage for the foreign-student slice contract.
- Added SQL/Excel alignment assertions to by-grade business-rule tests.

## Version 0.2.0

- Rebound the slice to the shared student normalized-workbook SOP.
- Closed the historical 0.2.0 slice with shared bootstrap acceptance DB `IPWEB_STAT_FOREIGN_STUDENT_IT`.
- Recorded the production-DDL fix where sequential MSSQL imports must derive `RPT_SEQ` from the allocated `SEQ_RPT` key range instead of reusing per-plan zero-based `RptSeq`.

## Context Bindings

This slice imports **外國學生統計** into HEIP `STAT_FOREIGN_STUDENT_STATISTICS` from one 統計處 workbook:

- `TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`
- worksheets `學3-1~4`, `學3-5`, `學3-7`

Legacy entry: `ImportExcel/OpenData/Student/FrmStatForeignStudentStatistics.cs`

Although the table name also exists in IP ERD, the CLI write model, tests, and acceptance evidence all bind to the **HEIP** table shape.

## Source Bindings

The slice is one logical family but three worksheet grains:

| Worksheet | Raw shape | Data start row | Output meaning |
| --- | --- | ---: | --- |
| `學3-1~4` | 3-row grouped | `4` | `PERCENTAGE` rows with `NormalTotal`, `ForeignTotal`, `Foreign`, `Overseas`, `Hk`, `China` |
| `學3-5` | 4-row grouped | `5` | `NATION` rows with `GRADE=G` |
| `學3-7` | 4-row grouped | `5` | `NATION` rows with raw `GRADE` such as `191`; persist `ForeignTotal` male/female plus four identity groups male/female |

Observed source rows:

- `學3-1~4 = 9642`
- `學3-5 = 6612`
- `學3-7 = 29124`
- total `45378`

## Normalization Bindings

SOP primary path is now:

`raw workbook -> normalize_student_excel.py -> three normalized workbooks -> sequential CLI import`

Bindings:

- script: `src/cli/tools/normalize_student_excel.py`
- config: `src/cli/config/student-normalization.headers.json`
- outputs:
  - `學3-1~4` -> `/tmp/ipweb-stat-foreign-normalized-official/統計處-學生類-學3-1_4-境外學位生數-學3-1_4-student-stat-foreign-student-statistics-current-f6a2e65901b8.normalized.xlsx`
  - `學3-5` -> `/tmp/ipweb-stat-foreign-normalized-official/統計處-學生類-學3-5-畢業境外生數-按國別分-學3-5-student-stat-foreign-student-statistics-graduate-92b3e2b329e6.normalized.xlsx`
  - `學3-7` -> `/tmp/ipweb-stat-foreign-normalized-official/統計處-學生類-學3-7-境外學位生數-按國別及年級別分-學3-7-student-stat-foreign-student-statistics-by-grade-6ef060cb40e3.normalized.xlsx`

Normalized data checksums:

- current `f6a2e65901b84903326c07ba104c791d467180130390338c3ddce374eaed12ca`
- graduate `92b3e2b329e6cdd30f0ca6bd336e76470e5f51a391f7cc7c6c135d9d4e6fffd6`
- by-grade `6ef060cb40e37932b278cec22dff7bff889f0542af51e6efa280b762a22b63d9`

Reader-side raw workbook aggregation remains implemented only as a compatibility / regression path.

## Pipeline Bindings

1. **ReadSource** -> `StatForeignStudentStatisticsWorksheetReader` reads the requested worksheet collection; the normalized SOP submits each workbook separately.
2. **Validate** -> `StatForeignStudentStatisticsHeaderMapBuilder` enforces the current / graduate / by-grade sheet-kind contracts.
3. **ApplyBusinessRules** -> resolves `UNIVERSITY_KEY`, `RPT_MST_KEY`, parses counts / percent / nation / grade, and enforces `合計 = 男 + 女`; returns one typed ruled object per source row.
4. **ShapeTarget** -> expands each source row into 15 rows (`學3-1~4`), 8 rows (`學3-5`), or 10 rows (`學3-7`).
5. **PrepareWrite** -> assigns temporary dry-run keys `FS0000000001...`, rounds percent to 2 decimals, and projects fixed audit defaults.
6. **Commit** -> JSON artifact or SQL bulk insert with `SEQ_RPT`.
7. **ProjectResult** -> `StatForeignStudentStatisticsImportOutcome`.

## Persistence Bindings

SQL persistence uses `SqlStatForeignStudentStatisticsPersistence`.

Key write semantics:

- `DATA_SOURCE = STAT`
- `HAVE_DATA = Y`
- `ACTIVE = N`
- `FOREIGN_STUDENT_SERIAL_KEY = 1`
- `TRX_USER_KEY = Robot`
- `學3-1~4 -> DATA_TYPE=PERCENTAGE, GRADE=-`
- `學3-5 -> DATA_TYPE=NATION, GRADE=G`
- `學3-7 -> DATA_TYPE=NATION, GRADE=raw year text, includes ForeignTotal(male/female)`

Production-equivalent closeout found one real schema issue: `RPT_SEQ` is the primary key in HEIP DDL, so three sequential imports cannot reuse the zero-based `RptSeq` emitted by each individual write plan. The accepted implementation now derives persisted `RPT_SEQ` from the allocated `SEQ_RPT` key range, which allows:

- current: `0..144629`
- graduate: `144630..197525`
- by-grade: `197526..488765`

## Acceptance DB Bindings

Acceptance DB:

- database: `IPWEB_FOREIGN_SOP_20261001`
- bootstrap mode: shared renderer
- university key prefix: `UNI-`
- period seed: `114/1 -> RPTMST1141`
- deterministic school seed rows: `147`
- distinct `UNIVERSITY_KEY` used by imported rows: `147`

Sequential acceptance facts:

- `學3-1~4`: `9642 -> 144630`
- `學3-5`: `6612 -> 52896`
- `學3-7`: `29124 -> 291240`
- total prepared / committed rows: `488766`
- `RPT_SEQ = 0..488765`
- `SEQ_RPT.NOW_VALUE = 488766`
- grouped parity: 113/113 buckets matched across source, JSON and DB on 2026-10-01.

> Version 0.3.0 的 1:10 變更已於 2026-10-01 完整重播驗證；488766 為本輪實測，不沿用舊 430518／95 buckets。

This closes the slice as production-equivalent. Real production database writes remain outside the SOP boundary.

## Quality Bindings

- unit tests: `22`
- integration tests (reader): `4`
- integration tests (importer): `9`
- python normalization tests: `2`
- production-equivalent acceptance: passed

### Version 0.4.0

依既有七階段設計修正架構漂移：ApplyBusinessRules 產出每個來源列一個已解析、已查詢並完成數值檢核的 typed intermediate；ShapeTarget 才展開目前學生、畢業國別、年級國別列。Validate、PrepareWrite 的行為由各自 stage 擁有，不提供跨階段公開 helper。報表主檔查詢透過 QueryService 與唯讀 DTO，Resolver 僅處理鍵值與業務錯誤。SQL 條件、三種表格輸出語意與單次 Commit 邊界維持既有契約。
