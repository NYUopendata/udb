# Narrative: student-stat-university-registration-rate-statistics

Version: 0.2.0
Status: implemented
Date: 2026-10-02

## Version 0.1.0

- Added the `學12-3 -> STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` student STAT slice contract.
- Bound the normalized-workbook SOP, raw `學12-3` compatibility path, nullable `FEATURES` / `FOREIGN_REGISTER_COUNT` semantics, and shared bootstrap acceptance facts.
- Recorded production-equivalent replay facts for `IPWEB_STAT_UNIVERSITY_REG_RATE_IT`: `146` committed rows, `RPT_SEQ=0..145`, `SEQ_RPT.NOW_VALUE=146`, and ordered write-plan / DB parity.

## Context Bindings

This slice imports **新生(含境外生)註冊率-以「校」統計** into HEIP `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` from the 統計處 workbook:

- `TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`
- worksheet `學12-3`

Legacy entry: `ImportExcel/OpenData/Student/FrmStatUniversityRegistrationRateStatistics.cs`

The legacy form differs from `學12-2` in four decisive ways:

1. it has **no** Published filter
2. target DDL has **no** `WEB_SITE` column, so CLI must not carry 12-2 website semantics forward
3. `FEATURES` is normalized with `HtmlDecodeGenerateCorrectWord()`, which only decodes numeric HTML entities
4. legacy parses `REGISTER_PERCENT` directly as decimal, but persistence lands in `DECIMAL(10,4)`; CLI rounds to 4 decimals explicitly so JSON and MSSQL artifacts converge

## Source Bindings

`學12-3` is a school-level STAT slice with one persisted row per university.

Observed source facts from the 114 workbook:

- raw rows: `146`
- real workbook title/unit merged width: `6` columns
- header row width: `12` columns
- distinct university ids: `146`
- `UNIVERSITY_ID = 1085` rows: `1`
- `FEATURES max len = 400`
- `percent > 4 decimals rows = 136`
- `percent max = 100`

The accepted raw header block is:

1. row 1: title `大專校院(含附設進修學校學制，不含附設空中進修學校)及宗教研修學院全校性新生註冊率`
2. row 2: unit `單位：%`
3. row 3: flat headers including `新生註冊率\n(含境外生)` and `境外新生實\n際註冊人數`

The workbook has **no** `學期` / `日間/進修` / `學制` / `Published` / `WEB_SITE` source columns. The raw feature header is `各學制招生特色說明`, while legacy flat-header mode expects `各校招生特色說明`.

## Normalization Bindings

SOP primary path:

`raw workbook -> normalize_student_excel.py -> normalized workbook -> student-stat-university-registration-rate-statistics import`

Bindings:

- script: `src/cli/tools/normalize_student_excel.py`
- config: `src/cli/config/student-normalization.headers.json`
- normalized artifact:
  - `/tmp/ipweb-stat-university-reg-rate-real/統計處-學生類-學12-3-新生含境外生註冊率-校統計-學12-3-student-stat-university-registration-rate-statistics-17dfacc4c97c.normalized.xlsx`
  - SHA-256 `63b89163b1741c1bfd904129016a2f99a5bf35f17f48ec4b06e024df6b5fa2ff`
  - data checksum `17dfacc4c97c6e97063e763c657f57ce534ea2074546c54b41ce6cdf0cb62425`
  - data rows `146`

The main normalization findings for this slice are:

1. title/unit rows materialize to **6** cells after OpenXML merged-cell fill
2. the raw feature header stays `各學制招生特色說明`
3. canonical normalized output must rename that header to `各校招生特色說明` for legacy-compatible flat-header replay

Reader-side raw header-block ingestion remains implemented for regression and fixture use, but it rejects `日間/進修` / `學制` headers so `學12-2` cannot be accidentally ingested as `學12-3`.

## Pipeline Bindings

Pipeline stages:

1. **ReadSource** -> `StatUniversityRegistrationRateStatisticsWorksheetReader`
2. **Validate** -> `StatUniversityRegistrationRateStatisticsHeaderMapBuilder`
3. **ApplyBusinessRules** -> university/period lookup, numeric parsing, legacy text normalization
4. **ShapeTarget**
5. **PrepareWrite**
6. **Commit**
7. **ProjectResult**

Business-rule semantics:

- no Published filter exists for this slice; all `146` source rows remain eligible
- `semester` defaults to `"1"`
- `DATA_SOURCE = STAT`
- `registerPercent` rounds to 4 decimals with `MidpointRounding.AwayFromZero`
- `FEATURES` decodes numeric HTML entities only, then doubles single quotes for legacy SQL-text parity
- `FEATURES` and `FOREIGN_REGISTER_COUNT` are nullable and stay nullable through JSON and MSSQL persistence

## Persistence Bindings

Target table: `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS`

Write defaults:

- `UNIVERSITY_REGISTRATION_SERIAL_KEY = 1`
- `DATA_SOURCE = STAT`
- `HAVE_DATA = Y`
- `ACTIVE = N`
- `TRX_USER_KEY = Robot`
- `TRX_USER_SERIAL_KEY = 1`

Final acceptance facts:

- JSON replay `sourceRowCount = 146`
- JSON replay `preparedRowCount = 146`
- JSON replay `issues = 0`
- shared bootstrap MSSQL `committedRowCount = 146`
- shared bootstrap `RPT_SEQ = 0..145`
- shared bootstrap `SEQ_RPT.NOW_VALUE = 146`
- shared bootstrap `UNIVERSITY_REGISTRATION_KEY` parity: `146` distinct keys, all length `12`
- persisted `FEATURES` null rows: `0`
- persisted `FOREIGN_REGISTER_COUNT` null rows: `0`

## Acceptance DB Bindings

Current replay mode is **shared bootstrap acceptance DB closeout**.

Shared bootstrap acceptance DB:

- database: `IPWEB_STAT_UNIVERSITY_REG_RATE_IT`
- `SYS_B_UNIVERSITY`: seeded from deterministic `學校清單` workbooks with `UNI-<UNIVERSITY_ID>` prefix
- `SYS_B_PERIOD`: one deterministic row `114/1 -> PERIOD-114-1`
- `SYS_SEQ`: `SEQ_RPT` initialized at `0`
- target table: production DDL clone of `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS`
- school seed result: `147` active universities selected with `conflict_count = 0`

Final closeout facts:

- shared bootstrap JSON replay: `146 -> 146`, `issues = 0`
- shared bootstrap MSSQL replay: `146` committed rows
- `146` distinct `UNIVERSITY_KEY`
- `UNI-1085` rows: `1`
- write-plan / DB ordered parity: passed across all persisted business columns

## Quality Bindings

- unit tests: `8`
- integration tests (reader): `2`
- functional tests: `5`
- python normalization tests: `1`
- CLI solution build: passed
- real-workbook normalized JSON replay: passed
- shared bootstrap closeout: passed

## 2026-10-01 Stage effect amendment 0.1.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## 2026-10-02 Role amendment 020

三份註冊率source與target都是合法1:1，Shape保留identity，不造假展列或新DTOcopy。Rules負責既有解析／lookup／公布filter；Prepare只有typed值投影、temporarykeys/audit。Public report-only parser收Apply private，Period resolver經report readonly QueryService／DTO，原QuerySingleOrDefault SQL無TOP1/order/ACTIVE維持，duplicate仍Unavailable；unknownschool skip原行為保留。

原count非負Int32及decimal整數表現保留，超界結構化InvalidCount。Percent保留系所2位／學制全校4位AwayFromZero，round後受DECIMAL(10,4)容量，不另加100%上限。FEATURES依legacy numeric-entity-only decoder還原（本真實source沒有numeric entities），named entities與原批准quote doubling保留；decode／doubling後再次檢查persisted長度以FieldTooLong failstop，不截字。SystemFOREIGN_REGISTER_COUNT infra nullable對齊DDL，上游blank仍0；Uni blank foreign仍null。

JSON本地RptSeq不變；MSSQL依同transaction SEQ_RPT配key轉checked Int32減一且不得負，以免第二輪非identityPK碰撞。Before全部來源／JSON／DB欄位一致，未觀測name丟值，target不追加NFKC。三份學12-1/2/3同raw來源hash由本packet鎖定，before只有System nullablemodel例外；正式reference NOT_RUN。
