# Narrative: student-stat-drop-out-student-statistics

Version: 0.2.0
Status: implemented
Date: 2026-06-03

## Version 0.1.0

- Added the `學14 -> STAT_DROP_OUT_STUDENT_STATISTICS` student STAT slice contract.
- Bound the normalized-workbook SOP, raw `學14` grouped-header compatibility path, and the rule that `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS` must be derived inside the same pipeline instead of via a standalone importer.
- Recorded production-equivalent replay facts for `IPWEB_STAT_DROP_OUT_STUDENT_IT`: `506857` detail rows, `39039` derived university rows, `RPT_SEQ=0..506856 / 0..39038`, `SEQ_RPT.NOW_VALUE=545896`, `summary_parity=0`, and ordered write-plan / DB parity for both tables.

## Context Bindings

This slice imports **退學人數-以「系(所)」統計** into HEIP `STAT_DROP_OUT_STUDENT_STATISTICS`, then derives `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS` inside the same CLI pipeline from the 統計處 workbook:

- `TO平台PART2_114學年公開指標資料_(休退學).xlsx`
- worksheet `學14`

Legacy entry: `ImportExcel/OpenData/Student/FrmStatDropOutStudentStatistics.cs`

Two reverse-analysis decisions are binding for this slice:

1. `FrmStatDropOutStudentStatistics` is the SSOT because it writes detail rows first and then groups them into the university summary table; after-111 downstream summary view `_SQLVIEW_OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW.md` also reads from the detail table.
2. `FrmStatUniversityDropOutStudentStatistics` and 學基庫 `退學(全)` only provide verification context; the standalone summary form is a historical artifact because it lacks the detail-table `DROPOUT_STATUS` grain.

## Source Bindings

`學14` is a department-level STAT slice with one raw row per `(學年度, 學期, 學校, 系所, 班次, 日夜別, 等級別, 性別)` grain.

Observed source facts from the 114 workbook:

- raw rows: `38989`
- distinct university ids: `148`
- distinct department ids: `2913`
- grouped header rows: `5` (`row 1 title`, `row 2 unit`, `row 3~5 grouped headers`)
- first data row: `6`
- periods: `113/1`, `113/2`
- `DropOutTotalMismatch` rows: `0`
- `StudentInitiatedSubtotalMismatch` rows: `0`
- `UniversityOrderedSubtotalMismatch` rows: `0`

The accepted raw header block is:

1. row 1: title `大專校院及宗教研修學院學生退學人數`
2. row 2: unit `單位：人`
3. row 3: base columns plus repeated `學期間退學人數`
4. row 4: grouped totals / `學生自請退學` / `學校勒令退學`
5. row 5: the final subtotal / reason headers, followed by `學校代號` and `科系代號(113版)`

The workbook lives under a `114年度` path, but accepted rows split across `113/1` and `113/2`; those two periods are part of the slice contract.

## Normalization Bindings

SOP primary path:

`raw workbook -> normalize_student_excel.py -> normalized workbook -> student-stat-drop-out-student-statistics import`

Bindings:

- script: `src/cli/tools/normalize_student_excel.py`
- config: `src/cli/config/student-normalization.headers.json`
- normalized artifact:
  - `/tmp/ipweb-stat-drop-out-student-real/artifacts/統計處-學生類-學14-退學人數-系所統計-學14-student-stat-drop-out-student-statistics-0a2b4a6b8894.normalized.xlsx`
  - SHA-256 `ef77c90e554c4ab8a39025ca1c4b86cb8f5e90d03a9ae4591c24ba2cd2f7a5a6`
  - data checksum `0a2b4a6b8894b190fb5ef54fff86b92b838e34660853d83efe0959592be791a9`
  - data rows `38989`
  - source header rows `1,2,3,4,5`
  - source data start row `6`

The main normalization findings for this slice are:

1. canonical flat headers rename raw `系所名稱` to `科系名稱`
2. raw `學制名稱` / `日間/進修` / `學制` normalize to `班次` / `日夜別` / `等級別`
3. raw `學校代號` and `科系代號(113版)` normalize to `學校代碼` / `科系代碼`
4. reader-side raw grouped-header ingestion remains implemented for regression and fixture use, but official closeout follows the normalized-workbook path
5. `學期間退學人數總計`、`學生自請退學小計`、`學校勒令退學小計` stay in the normalized workbook as verification-only columns and are not persisted

## Pipeline Bindings

Pipeline stages:

1. **ReadSource** -> `StatDropOutStudentStatisticsWorksheetReader`
2. **Validate** -> `StatDropOutStudentStatisticsHeaderMapBuilder`
3. **ApplyBusinessRules** -> university/period lookup, count parsing, subtotal verification, alphanumeric university-id normalization
4. **ShapeTarget**
5. **PrepareWrite**
6. **Commit**
7. **ProjectResult**

Business-rule semantics:

- `DATA_SOURCE = STAT`
- each accepted source row expands to `13` detail rows: `1` normal student-total row + `12` dropout-reason rows
- raw `學期間退學人數總計` / `學生自請退學小計` / `學校勒令退學小計` are verification-only and never become persisted pseudo-rows
- `DROPOUT_STATUS` keeps the legacy tokens `StudentInitiatedSuspend` / `UniversityOrderedSuspend`; the migration does not rename them to new dropout-specific text
- factor mapping is fixed as `L001..L012`
- university summary rows are derived by grouping detail rows on `(RPT_MST_KEY, DATA_SOURCE, UNIVERSITY_KEY, LEVEL, DNS, FACTOR, IDENTITY_STATUS, GENDER, DROPOUT_STATUS)`; there is no standalone summary importer
- university ids normalize through `UniversityCode.FromText`, so codes such as `1R04` remain alphanumeric
- `DEPARTMENT_NAME` is normalized with Unicode NFKC to match SQL `varchar(100)` storage parity
- missing `UNIVERSITY_KEY` behaves like legacy active-school lookup miss and silently skips the row; the final acceptance seed covers all `148` source university ids, so the closeout replay keeps full coverage

## Persistence Bindings

Target tables:

- detail: `STAT_DROP_OUT_STUDENT_STATISTICS`
- university summary: `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS`

Write defaults:

- `DROP_OUT_SERIAL_KEY = 1`
- `DATA_SOURCE = STAT`
- `HAVE_DATA = Y`
- `ACTIVE = N`
- `TRX_USER_KEY = Robot`
- `TRX_USER_SERIAL_KEY = 1`

Final acceptance facts:

- JSON replay `sourceRowCount = 38989`
- JSON replay `preparedRowCount = 545896`
- JSON replay `issues = 0`
- MSSQL replay `preparedRowCount = 545896`
- detail rows `506857` with `RPT_SEQ = 0..506856`
- university rows `39039` with `RPT_SEQ = 0..39038`
- `148` distinct persisted `UNIVERSITY_KEY`
- `2913` distinct persisted `DEPARTMENT_ID`
- `SEQ_RPT.NOW_VALUE = 545896`
- `RPT_MST_KEY = PERIOD-113-1 / PERIOD-113-2`
- raw subtotal parity:
  - `StudentInitiatedSuspend = 29608`
  - `UniversityOrderedSuspend = 53791`
  - `dropout_total = 83399`

## Acceptance DB Bindings

Current replay mode is **shared bootstrap acceptance DB closeout**.

Shared bootstrap acceptance DB:

- database: `IPWEB_STAT_DROP_OUT_STUDENT_IT`
- `SYS_B_UNIVERSITY`: seeded from deterministic `學校清單` workbooks with `UNI-<UNIVERSITY_ID>` prefix
- shared bootstrap source dir:
  - `/tmp/ipweb-stat-suspend-student-university-source/high-student-internship.xlsx`
  - `/tmp/ipweb-stat-suspend-student-university-source/tvedb-student-internship.xlsx`
  - `/tmp/ipweb-stat-suspend-student-university-source/extra-school-list.xlsx`
- school seed result: `150` active universities selected with `conflict_count = 0`
- extra school seed rows: `1148`, `1195`, `1R04`
- `SYS_B_PERIOD`: deterministic rows `113/1 -> PERIOD-113-1`, `113/2 -> PERIOD-113-2`
- `SYS_SEQ`: `SEQ_RPT` initialized at `0`
- target tables: production DDL clones of both dropout tables

Final closeout facts:

- shared bootstrap JSON replay: `38989 -> 545896`, `issues = 0`
- shared bootstrap detail table: `506857` rows
- shared bootstrap university table: `39039` rows
- period split:
  - detail `PERIOD-113-1 = 254046`, `PERIOD-113-2 = 252811`
  - university `PERIOD-113-1 = 19552`, `PERIOD-113-2 = 19487`
- `summary_parity = 0`
- allowed `DROPOUT_STATUS` values: `-`, `StudentInitiatedSuspend`, `UniversityOrderedSuspend`
- factor coverage: `-`, `L001..L012`
- ordered write-plan / DB parity:
  - detail canonical SHA-256 `4a1a28de6263bc9ad1053f8dcea9350178443ee8479d08e0d8770d1e4db0d99d`
  - university canonical SHA-256 `dcbf0d906f783481a4288b9715eeea11ca6839dc7473f520da3a386c31102491`

## Quality Bindings

- unit tests: `9`
- integration tests (reader): `2`
- functional tests: `5`
- python normalization tests: `1`
- focused .NET tests: `16`
- CLI solution build: passed
- real-workbook normalized JSON replay: passed
- shared bootstrap closeout: passed

## 2026-10-01 Stage effect amendment 0.1.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 0.2.0

本輪source/target分工重審：Rules每筆accepted系所×性別保留一筆已lookup與驗證的source business model，typed source field counts包含verification context，不先落factor/status/STAT或target列。Shape依既有順序展detail並在同pipeline推導university target summary，保留零值／group keys／ordinal sort／legacy tokens（退學StudentInitiatedSuspend與UniversityOrderedSuspend照留）。Prepare僅對已Shape兩集合配置audit／JSONlocalplaceholder，單plan單port單transaction不變。Rules／Shape／Prepare中間trace改已宣告粒度，最終JSON全欄全序保持。

report-only public numeric helper既有stageprivate足以承接，不需替代engine；sharedHeader recognition有ReadSource及Validate兩使用者，屬已存在presentation alias契約。period SQL轉QueryService先readonlyDTO materialize，YEAR/SEMESTER、singleordefault及duplicatefail語意不變。

Both nonidentity RPT_SEQ PK repeat collision改在Commit adapter沿既有SEQ_RPT各table已配置keys，checkedInt32−1及nonnegative；JSONlocalindex保留。Existingsequence須涵蓋target存量，未授權自動MAXrepair。兩tabledata與sequence及第二Bulk失敗必須共同rollback。

ProductionDDL：detailDEPARTMENT_ID／COUNT／CLASS／IDENTITY_STATUS nullable；summaryCOUNT nullable。DataModel與DataTable如實對齊；business仍required Int32，不因persistencenullable放寬來源。

Subtotal原Int32加法會wrap或未映射overflow，改Int64比對以回原subtotal mismatch issue；summary Shape用Int64算後驗targetInt32範圍，超界SummaryCountOutOfRange（Field Count）在Prepare前failstop，不跨stage建公共業務helper。既有signed integer文字parse policy保持，沒有默改numeric interpretation。

Audit readonly schema probe增加optional factory method（defaultCreate），用於既有兩factory的DataTables，非runtime架構擴充。Formalreference未提供，source-derivedbootstrap fixture的驗收不得升格正式碼；本輪實際sourceSHA及全部cells另pin，不混歷史provenance。
