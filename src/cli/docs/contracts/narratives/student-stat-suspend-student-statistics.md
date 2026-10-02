# Narrative: student-stat-suspend-student-statistics

Version: 0.2.0
Status: implemented
Date: 2026-06-03

## Version 0.1.0

- Added the `學13 -> STAT_SUSPEND_STUDENT_STATISTICS` student STAT slice contract.
- Bound the normalized-workbook SOP, raw `學13` grouped-header compatibility path, alphanumeric university-id preservation, and the rule that university summary rows must be derived inside the same pipeline instead of via a standalone importer.
- Recorded production-equivalent replay facts for `IPWEB_STAT_SUSPEND_STUDENT_IT`: `322762` detail rows, `25330` derived university rows, `RPT_SEQ=0..322761 / 0..25329`, `SEQ_RPT.NOW_VALUE=348092`, and ordered write-plan / DB parity for both tables.

## Context Bindings

This slice imports **休學人數-以「系(所)」統計** into HEIP `STAT_SUSPEND_STUDENT_STATISTICS`, then derives `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS` inside the same CLI pipeline from the 統計處 workbook:

- `TO平台PART2_114學年公開指標資料_(休退學).xlsx`
- worksheet `學13`

Legacy entry: `ImportExcel/OpenData/Student/FrmStatSuspendStudentStatistics.cs`

Two reverse-analysis decisions are binding for this slice:

1. `FrmStatSuspendStudentStatistics` is the SSOT because it writes detail rows first and then groups them into the university summary table.
2. `FrmStatUniversitySuspendStudentStatistics` and 學基庫 `休學(全)` only provide coarse verification context; neither becomes a second importer.

## Source Bindings

`學13` is a department-level STAT slice with one raw row per `(學校, 系所, 日間/進修, 等級別, 性別)` grain.

Observed source facts from the 114 workbook:

- raw rows: `18986`
- row-level `學年度`: `113`
- distinct university ids: `148`
- distinct department ids: `2902`
- grouped header rows: `5` (`row 1 title`, `row 2 unit`, `row 3~5 grouped headers`)
- first data row: `6`
- `SuspendTotalMismatch` rows: `0`

The accepted raw header block is:

1. row 1: title `大專校院及宗教研修學院學生休學人數`
2. row 2: unit `單位：人`
3. row 3: base columns plus repeated `於學期底處於休學狀態之人數`
4. row 4: grouped totals / `學生自請休學原因` / `學校勒令休學原因`
5. row 5: the final reason headers, followed by `學校代號` and `科系代號(113版)`

The workbook lives under a `114年度` path, but every accepted row resolves to `113/2`; that data-year fact is part of the slice contract.

## Normalization Bindings

SOP primary path:

`raw workbook -> normalize_student_excel.py -> normalized workbook -> student-stat-suspend-student-statistics import`

Bindings:

- script: `src/cli/tools/normalize_student_excel.py`
- config: `src/cli/config/student-normalization.headers.json`
- normalized artifact:
  - `/tmp/ipweb-stat-suspend-student-real/統計處-學生類-學13-休學人數-系所統計-學13-student-stat-suspend-student-statistics-4f140f0c3c84.normalized.xlsx`
  - SHA-256 `85b022623c7c1dc13d79f32d419573ce63919b90e1a38a85f1bb021204aaf41f`
  - data checksum `4f140f0c3c84cb9becee773750995d13a249ae4f45cba5f51f1a8f516f2eb70e`
  - data rows `18986`
  - source header rows `1,2,3,4,5`
  - source data start row `6`

The main normalization findings for this slice are:

1. canonical flat headers rename raw `系所名稱` to `科系名稱`
2. raw `學校代號` and `科系代號(113版)` normalize to `學校代碼` / `科系代碼`
3. reader-side raw grouped-header ingestion remains implemented for regression and fixture use, but official closeout follows the normalized-workbook path

## Pipeline Bindings

Pipeline stages:

1. **ReadSource** -> `StatSuspendStudentStatisticsWorksheetReader`
2. **Validate** -> `StatSuspendStudentStatisticsHeaderMapBuilder`
3. **ApplyBusinessRules** -> university/period lookup, count parsing, suspend-total verification, alphanumeric university-id normalization
4. **ShapeTarget**
5. **PrepareWrite**
6. **Commit**
7. **ProjectResult**

Business-rule semantics:

- `semester` defaults to `"2"`
- `DATA_SOURCE = STAT`
- source `於學期底處於休學狀態之人數總計` is verification-only and never becomes a persisted pseudo-row
- every accepted source row expands to `17` detail rows: `1` normal student-total row + `16` suspend-reason rows
- university summary rows are derived by grouping detail rows on `(UNIVERSITY_KEY, LEVEL, DNS, TERM, FACTOR, IDENTITY_STATUS, SUSPEND_STATUS, GENDER)`; there is no standalone summary importer
- university ids normalize through `UniversityCode.FromText`, so codes such as `1R04` remain alphanumeric
- `DEPARTMENT_NAME` is normalized with Unicode NFKC to match SQL `varchar(100)` storage parity
- missing `UNIVERSITY_KEY` behaves like legacy active-school lookup miss and silently skips the row; the final acceptance seed covers all `148` source university ids, so the closeout replay keeps full coverage

## Persistence Bindings

Target tables:

- detail: `STAT_SUSPEND_STUDENT_STATISTICS`
- university summary: `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS`

Write defaults:

- `SUSPEND_SERIAL_KEY = 1`
- `DATA_SOURCE = STAT`
- `HAVE_DATA = Y`
- `ACTIVE = N`
- `TRX_USER_KEY = Robot`
- `TRX_USER_SERIAL_KEY = 1`
- detail-only `CLASS = ""`

Final acceptance facts:

- JSON replay `sourceRowCount = 18986`
- JSON replay `preparedRowCount = 348092`
- JSON replay `issues = 0`
- MSSQL replay `preparedRowCount = 348092`
- detail rows `322762` with `RPT_SEQ = 0..322761`
- university rows `25330` with `RPT_SEQ = 0..25329`
- `148` distinct persisted `UNIVERSITY_KEY`
- `2902` distinct persisted `DEPARTMENT_ID`
- `SEQ_RPT.NOW_VALUE = 348092`
- `RPT_MST_KEY = PERIOD-113-2`

## Acceptance DB Bindings

Current replay mode is **shared bootstrap acceptance DB closeout**.

Shared bootstrap acceptance DB:

- database: `IPWEB_STAT_SUSPEND_STUDENT_IT`
- `SYS_B_UNIVERSITY`: seeded from deterministic `學校清單` workbooks with `UNI-<UNIVERSITY_ID>` prefix
- shared bootstrap source dir:
  - `/tmp/ipweb-stat-suspend-student-university-source/high-student-internship.xlsx`
  - `/tmp/ipweb-stat-suspend-student-university-source/tvedb-student-internship.xlsx`
  - `/tmp/ipweb-stat-suspend-student-university-source/extra-school-list.xlsx`
- school seed result: `150` active universities selected with `conflict_count = 0`
- extra school seed rows: `1148`, `1195`, `1R04`
- `SYS_B_PERIOD`: one deterministic row `113/2 -> PERIOD-113-2`
- `SYS_SEQ`: `SEQ_RPT` initialized at `0`
- target tables: production DDL clones of both suspend tables

Final closeout facts:

- shared bootstrap JSON replay: `18986 -> 348092`, `issues = 0`
- shared bootstrap detail table: `322762` rows
- shared bootstrap university table: `25330` rows
- `summary_parity = 0`
- `suspend_total_rows = 0`
- ordered write-plan / DB parity:
  - detail canonical SHA-256 `293526583e387247510c55da511c65b8023ebd4267124dfddbbcb50fa8560425`
  - university canonical SHA-256 `a965312fb73e50b8ff1ba063df3a87960f1290c34a108b31c798b45f69c12473`

## Quality Bindings

- unit tests: `10`
- integration tests (reader): `2`
- functional tests: `5`
- python normalization tests: `1`
- focused .NET tests: `17`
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
