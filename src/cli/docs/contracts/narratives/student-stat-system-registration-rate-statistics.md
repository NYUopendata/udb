# Narrative: student-stat-system-registration-rate-statistics

Version: 0.2.0
Status: implemented
Date: 2026-10-02

## Version 0.1.0

- Added the `學12-2 -> STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` student STAT slice contract.
- Bound the normalized-workbook SOP, legacy 4-decimal rounding, literal `WEB_SITE = "-"`, and shared bootstrap acceptance facts.
- Recorded production-equivalent replay facts for `IPWEB_STAT_SYSTEM_REG_RATE_IT`: `720` committed rows, `RPT_SEQ=0..719`, `SEQ_RPT.NOW_VALUE=720`, and ordered write-plan / DB parity.

## Context Bindings

This slice imports **新生(含境外生)註冊率-以「校、學制」統計** into HEIP `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` from the 統計處 workbook:

- `TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`
- worksheet `學12-2`

Legacy entry: `ImportExcel/OpenData/Student/FrmStatSystemRegistrationRateStatistics.cs`

The legacy form differs from `學12-1` in three decisive ways:

1. it does **not** read or filter a Published column
2. it hard-sets `WEB_SITE = "-"` because the workbook has no website source column
3. it rounds `REGISTER_PERCENT` to **4** decimals with `MidpointRounding.AwayFromZero`

## Source Bindings

`學12-2` is a single-sheet STAT slice with one persisted row per source row.

Observed source facts from the 114 workbook:

- raw rows: `720`
- real workbook title/unit merged width: `8` columns
- header row width: `14` columns
- distinct university ids: `146`
- `UNIVERSITY_ID = 1085` rows: `5`
- distinct `(DNS, LEVEL)` combinations: `14`
- `dns = D/N/P/V`
- `level = 2/5/B/C/D/M/X`

The accepted raw header block is:

1. row 1: title `大專校院(含附設進修學校學制，不含附設空中進修學校)及宗教研修學院各學制新生註冊率 (含境外生)`
2. row 2: unit `單位：%`
3. row 3: flat headers including `新生註冊率\n(含境外生)` and `境外新生實\n際註冊人數`

The workbook has **no** `學期` / `是否公布註冊率` / `招生特色說明資訊網` source columns.

## Normalization Bindings

SOP primary path:

`raw workbook -> normalize_student_excel.py -> normalized workbook -> student-stat-system-registration-rate-statistics import`

Bindings:

- script: `src/cli/tools/normalize_student_excel.py`
- config: `src/cli/config/student-normalization.headers.json`
- normalized artifact:
  - `/tmp/ipweb-stat-system-reg-rate-real/統計處-學生類-學12-2-新生含境外生註冊率-校學制統計-學12-2-student-stat-system-registration-rate-statistics-08c425c2acee.normalized.xlsx`
  - SHA-256 `198f5563710052b90d2a960baa06ea4d5b377a7767f05b4cf234c32d6ad509f6`
  - data checksum `08c425c2aceefc68dc7e28cc69eb82358c94cf94297ebd24ae7c071291495a73`
  - data rows `720`

The main normalization finding for this slice is that title/unit rows materialize to **8** cells after OpenXML merged-cell fill, and the real title text includes the suffix ` (含境外生)`. The config must also preserve the wrapped header `境外新生實\n際註冊人數`; otherwise the preprocessor fails with `HeaderRowNotFound`.

Reader-side raw header-block ingestion remains implemented for regression and fixture use, but the accepted primary path is the normalized workbook.

## Pipeline Bindings

Pipeline stages:

1. **ReadSource** -> `StatSystemRegistrationRateStatisticsWorksheetReader`
2. **Validate** -> `StatSystemRegistrationRateStatisticsHeaderMapBuilder`
3. **ApplyBusinessRules** -> university/period lookup, numeric parsing, legacy text normalization
4. **ShapeTarget**
5. **PrepareWrite**
6. **Commit**
7. **ProjectResult**

Business-rule semantics:

- no Published filter exists for this slice; all `720` source rows remain eligible
- `semester` defaults to `"1"`
- `DATA_SOURCE = STAT`
- `WEB_SITE = "-"`
- `registerPercent` rounds to 4 decimals with `MidpointRounding.AwayFromZero`
- `FEATURES` doubles single quotes to preserve legacy SQL-text parity

## Persistence Bindings

Target table: `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS`

Write defaults:

- `SYSTEM_REGISTRATION_SERIAL_KEY = 1`
- `DATA_SOURCE = STAT`
- `HAVE_DATA = Y`
- `ACTIVE = N`
- `TRX_USER_KEY = Robot`
- `TRX_USER_SERIAL_KEY = 1`

Final acceptance facts:

- JSON replay `sourceRowCount = 720`
- JSON replay `preparedRowCount = 720`
- JSON replay `issues = 0`
- shared bootstrap MSSQL `committedRowCount = 720`
- shared bootstrap `RPT_SEQ = 0..719`
- shared bootstrap `SEQ_RPT.NOW_VALUE = 720`
- shared bootstrap `SYSTEM_REGISTRATION_KEY` parity: `720` distinct keys, all length `12`
- persisted `WEB_SITE` values: only `"-"`

## Acceptance DB Bindings

Current replay mode is **shared bootstrap acceptance DB closeout**.

Shared bootstrap acceptance DB:

- database: `IPWEB_STAT_SYSTEM_REG_RATE_IT`
- `SYS_B_UNIVERSITY`: seeded from deterministic `學校清單` workbooks with `UNI-<UNIVERSITY_ID>` prefix
- `SYS_B_PERIOD`: one deterministic row `114/1 -> PERIOD-114-1`
- `SYS_SEQ`: `SEQ_RPT` initialized at `0`
- target table: production DDL clone of `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS`
- school seed result: `147` active universities selected with `conflict_count = 0`

Final closeout facts:

- shared bootstrap JSON replay: `720 -> 720`, `issues = 0`
- shared bootstrap MSSQL replay: `720` committed rows
- `146` distinct `UNIVERSITY_KEY`
- `UNI-1085` rows: `5`
- write-plan / DB ordered parity: passed across all persisted business columns

## Quality Bindings

- unit tests: `7`
- integration tests (reader): `2`
- functional tests: `5`
- python normalization tests: `1`
- CLI solution build: passed
- real-workbook normalized JSON replay: passed
- shared bootstrap closeout: passed

## 2026-10-02 Role amendment 020

三份註冊率source與target都是合法1:1，Shape保留identity，不造假展列或新DTOcopy。Rules負責既有解析／lookup／公布filter；Prepare只有typed值投影、temporarykeys/audit。Public report-only parser收Apply private，Period resolver經report readonly QueryService／DTO，原QuerySingleOrDefault SQL無TOP1/order/ACTIVE維持，duplicate仍Unavailable；unknownschool skip原行為保留。

原count非負Int32及decimal整數表現保留，超界結構化InvalidCount。Percent保留系所2位／學制全校4位AwayFromZero，round後受DECIMAL(10,4)容量，不另加100%上限。FEATURES依legacy numeric-entity-only decoder還原（本真實source沒有numeric entities），named entities與原批准quote doubling保留；decode／doubling後再次檢查persisted長度以FieldTooLong failstop，不截字。SystemFOREIGN_REGISTER_COUNT infra nullable對齊DDL，上游blank仍0；Uni blank foreign仍null。

JSON本地RptSeq不變；MSSQL依同transaction SEQ_RPT配key轉checked Int32減一且不得負，以免第二輪非identityPK碰撞。Before全部來源／JSON／DB欄位一致，未觀測name丟值，target不追加NFKC。三份學12-1/2/3同raw來源hash由本packet鎖定，before只有System nullablemodel例外；正式reference NOT_RUN。
