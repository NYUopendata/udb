# Narrative: student-stat-department-registration-rate-statistics

Version: 0.3.0
Status: implemented
Date: 2026-10-02

## Version 0.2.0

- Closed `學12-1` with shared bootstrap acceptance DB replay and promoted the slice to `CLI_DONE`.
- Recorded the production-equivalent seed path that restores university `1085` and lifts prepared rows from `7991` to `8005`.
- Bound final write-plan / DB parity, `RPT_SEQ=0..8004`, and `SEQ_RPT.NOW_VALUE=8005`.

## Version 0.1.0

- Added the first `學12-1 -> STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` student STAT slice contract.
- Bound the slice to the shared student normalized-workbook SOP.
- Recorded real-workbook JSON replay and local scratch MSSQL acceptance facts; shared bootstrap closeout remains pending.

## Context Bindings

This slice imports **新生(含境外生)註冊率-以「系(所)」統計** into HEIP `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` from the 統計處 workbook:

- `TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`
- worksheet `學12-1`

Legacy entry: `ImportExcel/OpenData/Student/FrmStatDepartmentRegistrationRateStatistics.cs`

The legacy form writes rows only when `Published == "1"`. It also relies on:

- `ImportExcel/OpenDataInputModel/Shared/Percent.cs` for legacy 2-decimal rounding
- `Infrastructure/Helper/Extension/StringExtension.cs` for numeric-entity-only HTML decode behavior
- companion worksheet `註冊率調整規則` as upstream documentation, not as runtime recomputation input

## Source Bindings

`學12-1` is a single-sheet STAT slice with one persisted row per published source row.

Observed source facts from the 114 workbook:

- raw rows: `8023`
- published rows (`1`): `8005`
- unpublished rows (`2`): `18`
- real workbook title/unit merged width: `11` columns
- header row width: `19` columns

The accepted raw header block is:

1. row 1: title `大專校院(含附設進修學校學制，不含附設空中進修學校)及宗教研修學院各學系(所、學位學程)新生註冊率`
2. row 2: unit `單位：%`
3. row 3: flat headers including `新生註冊率\n(含境外生)` and `境外新生實\n際註冊人數`

## Normalization Bindings

SOP primary path:

`raw workbook -> normalize_student_excel.py -> normalized workbook -> student-stat-department-registration-rate-statistics import`

Bindings:

- script: `src/cli/tools/normalize_student_excel.py`
- config: `src/cli/config/student-normalization.headers.json`
- normalized artifact:
  - `/tmp/ipweb-stat-department-registration-rate-final/normalized/統計處-學生類-學12-1-新生含境外生註冊率-系所統計-學12-1-student-stat-department-registration-rate-statistics-42e6c0851843.normalized.xlsx`
  - SHA-256 `ecb830189a69b3043516ecd363f0bf3d6c3fac5d0cf7ee8f05033b5444ec9680`
  - data checksum `42e6c085184323452a85dd57d5050ab1a61bde61b979b62ca2c1679b574ca55e`
  - data rows `8023`

The main normalization finding for this slice is that title/unit rows materialize to **11** cells after OpenXML merged-cell fill, not 19. The config must match that exact materialized shape or the preprocessor fails with `HeaderRowNotFound`.

Reader-side raw header-block ingestion remains implemented for regression and fixture use, but the accepted primary path is the normalized workbook.

## Pipeline Bindings

Pipeline stages:

1. **ReadSource** -> `StatDepartmentRegistrationRateStatisticsWorksheetReader`
2. **Validate** -> `StatDepartmentRegistrationRateStatisticsHeaderMapBuilder`
3. **ApplyBusinessRules** -> published filter, university/period lookup, numeric parsing, legacy text normalization
4. **ShapeTarget**
5. **PrepareWrite**
6. **Commit**
7. **ProjectResult**

Business-rule semantics:

- only rows with `是否公布註冊率 = 1` are kept
- `semester` defaults to `"1"`
- `DATA_SOURCE = STAT`
- `registerPercent` rounds to 2 decimals with `MidpointRounding.AwayFromZero`
- `FEATURES` keeps named entities such as `&reg;` unchanged and doubles single quotes to preserve legacy SQL-text parity
- missing `UNIVERSITY_KEY` behaves like legacy active-school lookup miss and silently skips the row
- `註冊率調整規則` is documented as an upstream invariant sheet; the importer does not recalculate percent from A/B/C/D/A1 at runtime

## Persistence Bindings

Target table: `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS`

Write defaults:

- `DEPARTMENT_REGISTRATION_SERIAL_KEY = 1`
- `DATA_SOURCE = STAT`
- `HAVE_DATA = Y`
- `ACTIVE = N`
- `TRX_USER_KEY = Robot`
- `TRX_USER_SERIAL_KEY = 1`

Current acceptance facts:

- `sourceRowCount = 8023`
- shared bootstrap JSON `preparedRowCount = 8005`
- `issues = 0`
- shared bootstrap MSSQL `committedRowCount = 8005`
- shared bootstrap `RPT_SEQ = 0..8004`
- shared bootstrap `SEQ_RPT.NOW_VALUE = 8005`
- shared bootstrap `DEPARTMENT_REGISTRATION_KEY` parity: `8005` distinct keys, all length `12`

The final `8023 -> 8005` reduction decomposes into:

- `18` unpublished rows skipped by the business rule

The earlier local scratch replay only reached `7991` rows because its ad-hoc lookup DB inherited a stale active-school set that excluded university `1085`. The shared bootstrap school-list seed restores `UNI-1085`, so the final production-equivalent replay persists those `14` rows and removes the false lookup-miss delta.

## Acceptance DB Bindings

Current replay mode is **shared bootstrap acceptance DB closeout**.

Shared bootstrap acceptance DB:

- database: `IPWEB_STAT_DEPT_REG_RATE_IT`
- `SYS_B_UNIVERSITY`: seeded from deterministic `學校清單` workbooks with `UNI-<UNIVERSITY_ID>` prefix
- `SYS_B_PERIOD`: one deterministic row `114/1 -> PERIOD-114-1`
- `SYS_SEQ`: `SEQ_RPT` initialized at `0`
- target table: production DDL clone of `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS`
- shared bootstrap source dir:
  - `/tmp/ipweb-stat-dept-reg-rate-university-source/high-student-internship.xlsx`
  - `/tmp/ipweb-stat-dept-reg-rate-university-source/tvedb-student-internship.xlsx`
- school seed result: `147` active universities selected with `conflict_count = 0`

Real-workbook replay succeeded from temporary run directories with local `appsettings.local.json` overrides, because the repo-tracked CLI local connection file no longer matched the running container credentials.

Final closeout facts:

- shared bootstrap JSON replay: `8023 -> 8005`, `issues = 0`
- shared bootstrap MSSQL replay: `8005` committed rows
- write-plan / DB ordered parity: passed across all persisted business columns
- `UNI-1085` rows restored: `14`

## Quality Bindings

- unit tests: `7`
- integration tests (reader): `2`
- functional tests: `5`
- python normalization tests: `1`
- CLI solution build: passed
- real-workbook normalized JSON replay: passed
- local scratch MSSQL acceptance: passed
- shared bootstrap closeout: passed

## 2026-10-01 Stage effect amendment 0.2.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## 2026-10-02 Role amendment 030

三份註冊率source與target都是合法1:1，Shape保留identity，不造假展列或新DTOcopy。Rules負責既有解析／lookup／公布filter；Prepare只有typed值投影、temporarykeys/audit。Public report-only parser收Apply private，Period resolver經report readonly QueryService／DTO，原QuerySingleOrDefault SQL無TOP1/order/ACTIVE維持，duplicate仍Unavailable；unknownschool skip原行為保留。

原count非負Int32及decimal整數表現保留，超界結構化InvalidCount。Percent保留系所2位／學制全校4位AwayFromZero，round後受DECIMAL(10,4)容量，不另加100%上限。FEATURES依legacy numeric-entity-only decoder還原（本真實source沒有numeric entities），named entities與原批准quote doubling保留；decode／doubling後再次檢查persisted長度以FieldTooLong failstop，不截字。SystemFOREIGN_REGISTER_COUNT infra nullable對齊DDL，上游blank仍0；Uni blank foreign仍null。

JSON本地RptSeq不變；MSSQL依同transaction SEQ_RPT配key轉checked Int32減一且不得負，以免第二輪非identityPK碰撞。Before全部來源／JSON／DB欄位一致，未觀測name丟值，target不追加NFKC。三份學12-1/2/3同raw來源hash由本packet鎖定，before只有System nullablemodel例外；正式reference NOT_RUN。
