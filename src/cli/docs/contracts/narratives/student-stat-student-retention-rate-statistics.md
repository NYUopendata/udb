# Narrative: student-stat-student-retention-rate-statistics

Version: 0.3.0
Status: implemented
Date: 2026-10-01

## Version 0.2.0

- Closed `學16` with shared bootstrap acceptance DB replay and promoted the slice to `CLI_DONE`.
- Recorded the accepted container-database path via bootstrap run dir override, removing the earlier local `sa` auth blocker.
- Bound final `147 -> 301` replay facts, `139` distinct `UNIVERSITY_KEY`, `RPT_SEQ=0..300`, `SEQ_RPT.NOW_VALUE=301`, and ordered write-plan / DB parity.

## Version 0.1.0

- Added the `學16 -> STAT_STUDENT_RETENTION_RATE_STATISTICS` student STUDB slice implementation and contract.
- Bound the raw grouped-header normalization path, five-system row-expansion mapping, and the fixed `DATA_SOURCE = STUDB` decision.
- Recorded real-workbook normalization facts and the current local JSON replay blocker (`UniversityLookupUnavailable` / `Login failed for user 'sa'`).

## Context Bindings

This slice imports **學士班以下就學穩定率-以「校(含學制班別)」統計** into HEIP `STAT_STUDENT_RETENTION_RATE_STATISTICS` from the 學基庫 workbook:

- `【學基庫】學生類_學16_1141205.xlsx`
- worksheet `學16.學士班以下就學穩定率`

Legacy entry: `ImportExcel/OpenData/Student/FrmStatStudentRetentionRateStatistics.cs`

Two legacy naming paths coexist:

1. `Procedure.OpenData.Student.Stat.StatStudentRetentionRateStatistics`
2. `Procedure.OpenData.Student.StuDB.StatStudentRetentionRate`

The CLI keeps the `student-stat-*` command family to match the checklist and legacy WinForms entry name, but fixes the persisted `DATA_SOURCE` to `STUDB` because the authoritative workbook is 學基庫. This also avoids the legacy filename-inference bug where `Initial()` only checks for `學生資料庫`, which does not match the current source filename.

## Source Bindings

`學16` is a single-sheet school-level STUDB slice. One source row may expand into up to five persisted `(DNS, LEVEL, SYSTEM_ID)` rows.

Observed source facts from the 114 workbook:

- raw data rows: `147`
- distinct university ids: `147`
- candidate persisted system rows: `301`
- real workbook grouped header rows: `4`
- grouped retention columns:
  - `4R` / 學士班(日間): `127`
  - `4T` / 學士班(進修): `92`
  - `2R` / 二專(日間): `5`
  - `2T` / 二專(進修): `35`
  - `5` / 五專(含7): `42`

The accepted raw grouped-header block is:

1. row 1: title `學16.學士班以下就學穩定率-以「校(含學制班別)」統計(每年10月)`
2. row 2~3: grouped headers `前一學年度就學穩定率(C)(C=B/A)` / `113學年度在學1年級學生人數(A)` / `114學年度在學2年級學生人數(B)=113學年度1年級學生仍為114學年度2年級學生人數`
3. row 4: system labels `學士班(日間)` / `學士班(進修)` / `二專(日間)` / `二專(進修)` / `五專(含7)`

The workbook does **not** provide:

- `學期`
- explicit `DATA_SOURCE`
- pre-expanded `(DNS, LEVEL, SYSTEM_ID)` rows

Observed retention-rate cells are fraction-scale values between `0.3552` and `1.0`, so the importer scales them to legacy persisted percent values.

## Normalization Bindings

SOP primary path:

`raw workbook -> normalize_student_excel.py -> normalized workbook -> student-stat-student-retention-rate-statistics import`

Bindings:

- script: `src/cli/tools/normalize_student_excel.py`
- config: `src/cli/config/student-normalization.headers.json`
- normalized artifact:
  - `/tmp/ipweb-x16-real/學基庫-學生類-學16-學士班以下就學穩定率-校含學制班別統計-學16.學士班以下就學穩定率-student-stat-student-retention-rate-statistics-a4e465ae91b9.normalized.xlsx`
  - SHA-256 `7a737bf8ba64b401434471cab6619ba7e99b095ca5c8ec6c107bb02fff37a6c2`
  - data checksum `a4e465ae91b95f985c4ca69fe27283ee5d4430aa58e940bfb85c26b76717c51c`
  - data rows `147`

The main normalization finding for this slice is that the source is a **4-row grouped header block**. The CLI reader intentionally accepts only canonical flat headers for `學16`; raw compatibility is not implemented on the reader side because the year-embedded grouped headers must be canonicalized first.

Canonical normalized headers:

- `學校代碼(統計處) -> 學校代碼`
- `前一學年度就學穩定率(C)(C=B/A)+學士班(日間) -> 前一學年度就學穩定率學士班(日間)`
- `113學年度在學1年級學生人數(A)+二專(進修) -> 前一學年度1年級學生人數二專(進修)`
- `114學年度在學2年級學生人數(B)...+五專(含7) -> 當學年度2年級學生人數五專(含7)`

## Pipeline Bindings

Pipeline stages:

1. **ReadSource** -> `StatStudentRetentionRateStatisticsWorksheetReader`
2. **Validate** -> `StatStudentRetentionRateStatisticsHeaderMapBuilder`
3. **ApplyBusinessRules** -> year / university normalization, five-system expansion, period lookup, retention scaling
4. **ShapeTarget**
5. **PrepareWrite**
6. **Commit**
7. **ProjectResult**

Business-rule semantics:

- `semester` defaults to `"1"`
- `DATA_SOURCE = STUDB`
- `UniversityCode.FromText` normalizes school ids while preserving alphanumeric ids such as `1R04`
- only systems with non-blank retention-rate cells produce output rows
- each kept system row requires both paired counts:
  - `前一學年度1年級學生人數`
  - `當學年度2年級學生人數`
- retention-rate persistence uses legacy percent semantics:
  - fraction-scale cells are multiplied by `100`
  - values are rounded with `MidpointRounding.AwayFromZero` to `2` decimals

System expansion mapping:

1. `學士班(日間) -> DNS=D, LEVEL=B, SYSTEM_ID=4R`
2. `學士班(進修) -> DNS=N, LEVEL=B, SYSTEM_ID=4T`
3. `二專(日間) -> DNS=D, LEVEL=2, SYSTEM_ID=2R`
4. `二專(進修) -> DNS=N, LEVEL=2, SYSTEM_ID=2T`
5. `五專(含7) -> DNS=D, LEVEL=5, SYSTEM_ID=5`

## Persistence Bindings

Target table: `STAT_STUDENT_RETENTION_RATE_STATISTICS`

Write defaults:

- `STUDENT_RETENTION_RATE_SERIAL_KEY = 1`
- `DATA_SOURCE = STUDB`
- `HAVE_DATA = Y`
- `ACTIVE = N`
- `TRX_USER_KEY = Robot`
- `TRX_USER_SERIAL_KEY = 1`

The current implementation prepares zero-based `RPT_SEQ` placeholders in JSON mode and allocates `STUDENT_RETENTION_RATE_KEY` from `SEQ_RPT` during MSSQL commit.

Current implementation-level parity facts:

- normalized real workbook `sourceRowCount = 147`
- candidate system rows before lookup filtering = `301`
- automated tests cover header mapping, fraction-scale percent conversion, non-blank system expansion, JSON artifact generation, and MSSQL write-plan projection
- final shared bootstrap replay persists `301` rows across `139` distinct `UNIVERSITY_KEY`; the `8` source universities with all system metrics blank remain verification-only and do not produce persisted rows

## Acceptance DB Bindings

Current replay mode is **shared bootstrap acceptance DB closeout**.

Shared bootstrap acceptance DB:

- database: `IPWEB_STAT_STUDENT_RETENTION_RATE_IT`
- bootstrap run dir: `/tmp/ipweb-x16-bootstrap/run`
- connection override: generated `appsettings.local.json` pointing to container `localhost,14334`
- `SYS_B_UNIVERSITY`: seeded from `/tmp/ipweb-stat-suspend-student-university-source` with `UNI-` prefix, `selected_row_count = 150`
- `SYS_B_PERIOD`: one deterministic row `114/1 -> PERIOD-114-1`
- `SYS_SEQ`: `SEQ_RPT` initialized at `0`
- target table: production DDL clone of `STAT_STUDENT_RETENTION_RATE_STATISTICS`

Final closeout facts:

- shared bootstrap JSON replay: `147 -> 301`, `issues = 0`
- shared bootstrap MSSQL replay: `301` committed rows
- `139` distinct `UNIVERSITY_KEY`
- `1` distinct `RPT_MST_KEY` (`PERIOD-114-1`)
- `RPT_SEQ = 0..300`
- `SEQ_RPT.NOW_VALUE = 301`
- write-plan / DB ordered parity: passed

The earlier `UniversityLookupUnavailable / Login failed for user 'sa'` failure was an execution-path issue, not importer logic. Running from the bootstrap run dir with the generated container-database override resolves the lookup path and yields the accepted replay.

## Quality Bindings

- unit tests: `8`
- integration tests (reader): `2`
- functional tests: `5`
- python normalization tests: `1`
- CLI solution build: passed
- targeted `.NET` tests: passed (`15/15`)
- real-workbook normalization: passed (`147` rows)
- real-workbook JSON replay: passed (`301` prepared rows)
- shared bootstrap MSSQL replay: passed (`301` committed rows)

## 2026-10-01 Stage effect amendment 0.2.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 0.3.0

本輪預期分工：Rules 每所已辨識來源學校保留一筆，內含按來源五學制順序的 typed 業務數值；空率不解析相應人數、unknown school 在 required cells／校碼處理後略過。Shape 負責五種學制的 DNS／LEVEL／SYSTEM_ID 與 STUDB 目標列投影，保留 source-major、零值與二位 AwayFromZero 百分比。Prepare 只配置 audit／JSON placeholder，Commit 沿既有單一 port。Apply 與 Shape input trace 改為接受學校粒度；最終完整 ordered writeplan 不變。

Report-only public ValueParser 沒有其他 production 使用者，既有 stage private 能完整承接，不需擴充公共入口。HeaderMapBuilder 有 ReadSource 格式辨識及 Validate 欄位契約兩個使用者；共用單一 alias 規則有必要，不含 numeric、lookup 或 target projection，保留並審查。SeedStageExecution 為既有 Seed error／trace bridge，不自行編排。

Period SQL 移至 Queries QueryService，先 materialize readonly DTO 再由 resolver 處理 notfound／unavailable；YEAR／SEMESTER、QuerySingleOrDefault、重複列失敗及 trim 不變。

真實第二次匯入在 RPT_SEQ 非 identity PK 撞值，不能以 legacy 每批從零當正確行為。SQL adapter 使用同 transaction 已配置的 SEQ_RPT key，checked Int32 減一；零或 conversion overflow 在 Bulk 前失敗。既有 sequence 必須涵蓋 target 存量，這不是自動修復正式 DB 的 MAX engine。JSON 仍用 batch-local index。Counts 必須為 0..Int32.MaxValue，超界報 InvalidCount，防 decimal.ToInt32 overflow 漏出數值驗證。17 欄 DDL／DataModel／DataTable皆 nonnull，無 schema 變更。

本輪真實來源 SHA 與早期來源不同：使用目前可取得的唯讀原檔及現有 mapping 重新證明 147 rows／18 cells 不變，不沿用早期 SHA 宣稱原檔相同。正式 reference 尚未提供，接受來源衍生 fixture，不能升格正式碼驗收。

### 0.3.0 驗收

147來源／18cells raw OpenXML tokens exact；same before/after CLI input SHA f8dcf38c6924c07be1526264d63512a18a2b8eaa89bd30b11463c71e71f4bdb5，重新normalizedbinary896862704a3296e949f110b0cca7c094f8616dae8622d9389f64b25d0b48226a，兩者完整tokens同源。149校fixture涵蓋147學校，8校allratesblank保留業務學校而無target；5桶127/92/5/35/42及所有17欄DB parity。兩次301→602，RPT_SEQ0..601／SEQ602、真實Bulk CHECK failure後共同rollback、duplicateperiod147issues零write。786CLI／84Python／build0，formalreferenceNOT_RUN。詳packet，不沿用歷史sourceSHA。
