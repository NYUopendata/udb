# 校17 Teacher Teaching Ratio Migration

Document metadata:
- Version: 1.6.0
- Status: implemented
- Last updated: 2026-05-21
- Scope: `teacher-teaching-ratio import`
- Source report: 校17.學校課程數由專兼任教師授課數及其比率-以「校」統計
- Changelog:
  - 1.6.0 / 2026-05-21: Recorded production tunnel import acceptance, production `rpt_seq` IDENTITY behavior, and separate HEIP/IP connection binding for university/period lookup.
  - 1.5.0 / 2026-05-21: Recorded shared-bootstrap-renderer MSSQL acceptance rerun and `UNI-` university key prefix binding.
  - 1.4.0 / 2026-05-21: Added the formal shared bootstrap renderer command for 校17 acceptance DB artifacts.
  - 1.3.0 / 2026-05-20: Added acceptance DB dependency matrix and evidence tier classification from the pilot review.
  - 1.2.0 / 2026-05-20: Recorded disposable-container MSSQL acceptance, verifier output, and the school17 sign-off closeout.
  - 1.1.0 / 2026-05-20: Added shared-SOP schema verification evidence, provider parity anchor, and links to the backfilled school checklist/review/test-plan artifacts.
  - 1.0.0 / 2026-05-20: Recorded the initial 校17 implementation, 156 source-file evidence, and remaining MSSQL acceptance gate.

## Legacy Reverse Analysis

WinForms 入口：
- `ImportExcel/AgentMain.cs#button14_Click_1`
- 呼叫 `ProcRptImportTime(Procedure.OpenData.Teacher.Moe.StatTeacherTeachingRatio)`
- Processor：`ImportExcel/ReportProcessing/Processors/StatTeacherTeachingRatioProcessor.cs`
- Form：`ImportExcel/OpenData/School/FrmStatTeacherTeachingRatio.cs`

Legacy command 欄位來源：
- `ImportExcel/OpenDataInputModel/School/StatTeacherCourseRatios/Commands/CreateTeacherTeachingRatioCommand.cs`
- 必要 header：`學年度`, `學期`, `學校代碼`, `專任教師授課數必修`, `專任教師授課數選修`, `兼任教師授課數必修`, `兼任教師授課數選修`, `專任教師授課比率`, `兼任教師授課比率`

Legacy persistence 行為：
- `ImportExcel/OpenDataInputModel/School/StatTeacherCourseRatios/Commands/BatchInsertTeacherTeachingRatioCommand.cs`
- 每一列來源資料寫入 1 筆 ratio 主表與 4 筆 course allocation 明細。
- `InactiveSchoolSpecification` 會排除查不到現行學校的列。
- 比率使用 legacy `Percent.Parse` 行為，來源小數會乘以 100 並四捨五入到 2 位。

## Target Tables

從 legacy DataTable 解析出的表名：
- `sird_regular_adjunct_teacher_ratio`
- `sird_regular_course_teaching_allocation`

ERD DDL 來源：
- `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_adjunct_teacher_ratio.md`
- `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_course_teaching_allocation.md`
- `Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW.md`

CLI persistence 修正：
- legacy DataTable 欄位使用 `TRX_USER_KEY`，但 ERD 實體欄位是 `trx_user`。
- 新 CLI 的 SqlBulkCopy 採 name mapping，因此 DataTable 欄位使用 ERD 實際欄名 `trx_user`。
- Formal production schema confirms both target `rpt_seq` columns are `IDENTITY(1,1)`. CLI SqlBulkCopy does not use `KeepIdentity`, so production generates `rpt_seq`; container bootstrap DDL must not be treated as proof that production requires caller-supplied `rpt_seq` values.

## Acceptance DB Dependency Matrix

Shared bootstrap contract：`src/cli/docs/contracts/shared-acceptance-db-bootstrap.contract.yaml`

校17 actual call-site dependencies：

| Object | Role | Required by school17 call-site | Call-site refs | DDL source | Seed / reset / verification |
| --- | --- | --- | --- | --- | --- |
| `SYS_B_UNIVERSITY` | University lookup | Yes | `DapperUniversityQueryService.cs` | `Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_B_UNIVERSITY.md` | Seed current-school rows from accepted source/artifact; reset by delete/reseed; verify selected school ids resolve to `UNIVERSITY_KEY`. |
| `SYS_B_PERIOD` | Period lookup | Yes | `PeriodKeyResolvers.cs` | `Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_PERIOD.md` | Production lookup uses `ulist` / `IP_Conn_Production`; container acceptance may co-locate the table but must preserve the source database distinction. |
| `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO` | Target report raw table | Yes | `SqlTeacherTeachingRatioPersistence.cs` | `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_adjunct_teacher_ratio.md` | Starts empty; reset before import; verify row count, ordered values, and ratio sums. |
| `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION` | Target report raw table | Yes | `SqlTeacherTeachingRatioPersistence.cs` | `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_course_teaching_allocation.md` | Starts empty; reset before import; verify row count, ordered values, and allocation sum. |

Shared baseline readiness objects not used by current school17 call-site：

| Object | Baseline role | School17 status | Required handling |
| --- | --- | --- | --- |
| `SYS_SEQ` | Report key sequence | Not used by current writer | Formal shared bootstrap should create and seed `SEQ_RPT = 0`; school17 verifier does not compare sequence position. |
| `SSYS_COMBOBOX_LIST` | Legacy combobox reference | Not used by current command | Formal shared bootstrap should create and seed deterministic minimum rows. |
| `OPENDATA_B_SBRD_UNIVERSITY_MTL` | University view projection | Not queried by current command | Formal shared bootstrap should create local projection and seed from `SYS_B_UNIVERSITY`. |
| `SYS_SYSTEM_DET` | Legacy system detail reference | Not queried by current command | Formal shared bootstrap treats it as baseline required; school17 only verifies readiness, not business parity. |

校17 bootstrap seed must use `UNI-` as the `SYS_B_UNIVERSITY.UNIVERSITY_KEY` prefix because the accepted school17 source replay artifact expects `UNI-<school id>` keys. Accounting first-adopter seed remains `UT-<school id>`.

Formal shared renderer command：

```bash
IPWEB_MSSQL_CREDENTIAL=<local-test-db-credential> \
python3 src/cli/tools/bootstrap_acceptance_db.py render \
  --slice-contract src/cli/docs/contracts/school-teacher-teaching-ratio.contract.yaml \
  --output-dir src/cli/.local/school17-bootstrap \
  --database IPWEB_SCHOOL17_ACCEPTANCE_IT \
  --university-source-dir <source-fixture-dir> \
  --period 113/2=PERIOD-113-2 \
  --period 114/1=PERIOD-114-1 \
  --connection-string-output src/cli/src/IPWeb.AccountingImport.Cli/appsettings.local.json
```

The generated `bootstrap-summary.json` records checksum provenance for the contracts, ERD sources, source workbooks, and generated non-secret SQL artifacts. Local connection override hashes are redacted because those files contain credentials. This is the formal path for future re-acceptance; the previous hand-written container bootstrap is retained only as pilot evidence.

## Source Workbook

156 上找到的 11410 原始驗收檔：

`/home/cys/掛載/wd_data/windows_backup/E/計畫業務/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)校17-大專校院-專兼任教師授課比率表(技職子瑜)-回填1205修.xlsx`

實際目錄沒有 `資訊公開/課程網` 這層；校17候選檔集中在 `資訊公開/教育部/{技職司,高教司}` 與 `原始資料`/公告檔資料夾。

此檔 `校17` sheet 為多列表頭，CLI reader 會壓平成 legacy header，不修改來源檔。

## CLI Implementation

新增命令：

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  teacher-teaching-ratio import \
  --file <xlsx> \
  --sheet 校17 \
  --target json \
  --output <artifact.json>
```

新增主要模組：
- `IPWeb.AccountingImport.Contracts/School/TeacherTeachingRatioContracts.cs`
- `IPWeb.AccountingImport.Cli/School/*`
- `JsonTeacherTeachingRatioPersistence`
- `SqlTeacherTeachingRatioPersistence`

SOP packet：
- Rollout checklist：`src/cli/docs/school/report-migration/school-migration-checklist.yaml`
- Contract review：`src/cli/docs/school/report-migration/school-teacher-teaching-ratio-migration-contract-review.md`
- Test plan：`src/cli/docs/school/report-migration/school-teacher-teaching-ratio-test-plan.md`

## Schema Verification Evidence

比對基準：
- ERD DDL：`Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_adjunct_teacher_ratio.md`
- ERD DDL：`Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_course_teaching_allocation.md`
- Data model：`src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/TeacherTeachingRatioDataModel.cs`
- DataTable builder：`src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/TeacherTeachingRatioDataTables.cs`
- Automated guard：`src/cli/tests/IPWeb.AccountingImport.UnitTests/School/School17_TeachingRatio/TeacherTeachingRatioPersistenceTests.cs`

主表 `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`：

| Column | ERD SQL | Nullability | CLI data model | DataTable schema |
| --- | --- | --- | --- | --- |
| `rpt_seq` | `INT` | `NOT NULL` | `int rpt_seq` | `int`, ordered #1, `AllowDBNull = false` |
| `serial_number` | `INT` | `NOT NULL` | `int serial_number` | `int`, ordered #2, `AllowDBNull = false` |
| `id` | `VARCHAR(50)` | `NOT NULL` | `string id` | `string`, ordered #3, `MaxLength = 50`, `AllowDBNull = false` |
| `data_source` | `VARCHAR(25)` | `NOT NULL` | `string data_source` | `string`, ordered #4, `MaxLength = 25`, `AllowDBNull = false` |
| `period_key` | `VARCHAR(12)` | `NOT NULL` | `string period_key` | `string`, ordered #5, `MaxLength = 12`, `AllowDBNull = false` |
| `university_key` | `VARCHAR(25)` | `NOT NULL` | `string university_key` | `string`, ordered #6, `MaxLength = 25`, `AllowDBNull = false` |
| `full_time_teacher_teaching_ratio` | `DECIMAL(10,2)` | `NOT NULL` | `decimal full_time_teacher_teaching_ratio` | `decimal`, ordered #7, `AllowDBNull = false` |
| `part_time_teacher_teaching_ratio` | `DECIMAL(10,2)` | `NOT NULL` | `decimal part_time_teacher_teaching_ratio` | `decimal`, ordered #8, `AllowDBNull = false` |
| `active` | `VARCHAR(1)` | `NOT NULL` | `string active` | `string`, ordered #9, `MaxLength = 1`, `AllowDBNull = false` |
| `trx_date` | `VARCHAR(19)` | `NOT NULL` | `string trx_date` | `string`, ordered #10, `MaxLength = 19`, `AllowDBNull = false` |
| `trx_user` | `VARCHAR(12)` | `NOT NULL` | `string trx_user` | `string`, ordered #11, `MaxLength = 12`, `AllowDBNull = false` |
| `trx_user_serial_key` | `INT` | `NOT NULL` | `int trx_user_serial_key` | `int`, ordered #12, `AllowDBNull = false` |

明細表 `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION`：

| Column | ERD SQL | Nullability | CLI data model | DataTable schema |
| --- | --- | --- | --- | --- |
| `rpt_seq` | `INT` | `NOT NULL` | `int rpt_seq` | `int`, ordered #1, `AllowDBNull = false` |
| `serial_number` | `INT` | `NOT NULL` | `int serial_number` | `int`, ordered #2, `AllowDBNull = false` |
| `teacher_course_id` | `VARCHAR(50)` | `NOT NULL` | `string teacher_course_id` | `string`, ordered #3, `MaxLength = 50`, `AllowDBNull = false` |
| `teacher_type` | `VARCHAR(20)` | `NOT NULL` | `string teacher_type` | `string`, ordered #4, `MaxLength = 20`, `AllowDBNull = false` |
| `course_type` | `VARCHAR(20)` | `NOT NULL` | `string course_type` | `string`, ordered #5, `MaxLength = 20`, `AllowDBNull = false` |
| `allocation` | `INT` | `NOT NULL` | `int allocation` | `int`, ordered #6, `AllowDBNull = false` |
| `active` | `VARCHAR(1)` | `NOT NULL` | `string active` | `string`, ordered #7, `MaxLength = 1`, `AllowDBNull = false` |
| `trx_date` | `VARCHAR(19)` | `NOT NULL` | `string trx_date` | `string`, ordered #8, `MaxLength = 19`, `AllowDBNull = false` |
| `trx_user` | `VARCHAR(12)` | `NOT NULL` | `string trx_user` | `string`, ordered #9, `MaxLength = 12`, `AllowDBNull = false` |
| `trx_user_serial_key` | `INT` | `NOT NULL` | `int trx_user_serial_key` | `int`, ordered #10, `AllowDBNull = false` |

補充：
- `DECIMAL(10,2)` precision / scale 由 ERD DDL 與 SQL schema 驗收約束；CLI 端的 data model / DataTable 以 CLR `decimal` 表示，ratio rounding 行為由 importer tests 與 final MSSQL numeric-sum acceptance 保證。
- `trx_user` 仍維持 ERD 欄名，不沿用 legacy ordinal bulk insert 時的 `TRX_USER_KEY`，避免 SqlBulkCopy name mapping 漂移。

## Validation Evidence

Red-first baseline：
- 新增 tests 後，implementation 前 functional build 失敗於缺少 `IPWeb.AccountingImport.Cli.School` 與 `IPWeb.AccountingImport.Contracts.School` 型別。

Green tests：
- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter TeacherTeachingRatio -v minimal`
- Result：6 passed.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter TeacherTeachingRatio -v minimal`
- Result：7 passed.
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal`
- Result：Unit 114 passed, Functional 51 passed, Architecture 8 passed, Integration 4 passed, Analyzer 9 passed.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --no-restore -v minimal`
- Result：4 passed.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --no-restore -v minimal`
- Result：9 passed.

156 source acceptance：
- Source rows read：148.
- Rows imported after current-school filtering：146.
- Prepared rows：730 = 146 ratio rows + 584 allocation rows.
- Output artifact：`/tmp/ipweb-school17-acceptance/school17-artifact.json`.
- Database side effects：false.

Container MSSQL acceptance：
- Reused container：`accounting-import-mssql`.
- Isolated acceptance DB：`IPWEB_SCHOOL17_ACCEPTANCE_IT`.
- Bootstrap DDL：`SYS_B_UNIVERSITY`、`SYS_B_PERIOD`、`SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`、`SIRD_REGULAR_COURSE_TEACHING_ALLOCATION` 全部由 ERD `CREATE TABLE` 區塊建立。
- Lookup seed：以 `/tmp/ipweb-school17-acceptance/school17-artifact.json` 建立 `73` 筆 current-school `SYS_B_UNIVERSITY` rows 與 `2` 筆 `SYS_B_PERIOD` rows，保留 `UNI-*` / `PERIOD-*` parity。
- 因本次 runtime 讀不到先前記錄的 11410 mounted 156 原始檔，persistence closeout 改用從已驗收 156 write-plan materialize 的等價 legacy 9 欄 workbook：`/tmp/ipweb-school17-mssql-acceptance/school17-legacy-equivalent.xlsx`。
- Temp local config：`/tmp/ipweb-school17-mssql-acceptance/appsettings.local.json`.
- JSON replay：`/tmp/ipweb-school17-mssql-acceptance/school17-generated-artifact.json`，結果 `sourceRowCount = 146`、`preparedRowCount = 730`，與既有 parity baseline 逐列一致（忽略 `universityResolutionMode` trace token）。
- MSSQL commit：`/tmp/ipweb-school17-mssql-acceptance/school17-mssql-outcome.json`，結果 `sourceRowCount = 146`、`preparedRowCount = 730`、`committedRowCount = 730`。
- Verifier：`src/cli/tools/verify_teacher_teaching_ratio_mssql_acceptance.py`.
- Verification output：`/tmp/ipweb-school17-mssql-acceptance/school17-mssql-verification.json`.
- Verifier result：
  - Primary rows：`146 / 146`
  - Detail rows：`584 / 584`
  - `full_time_teacher_teaching_ratio` sum：`10446.36`
  - `part_time_teacher_teaching_ratio` sum：`4153.64`
  - `allocation` sum：`209731`
  - Ordered business values：no mismatches
  - Allowed provider-only difference：`trx_date`

Evidence tier：
- Tier B：source replay artifact -> DB verification.
- Direct mounted-source Tier A was not available in this runtime because the original mounted 11410 path could not be read.
- Supporting replay evidence：`/tmp/ipweb-school17-acceptance/school17-source.xlsx` replayed to `/tmp/ipweb-school17-evidence-review/source-replay-artifact.json`; verifier compared that artifact to `IPWEB_SCHOOL17_ACCEPTANCE_IT` with no mismatches.

Shared bootstrap renderer rerun（2026-05-21）：
- Renderer：`src/cli/tools/bootstrap_acceptance_db.py`.
- Output workspace：`/tmp/ipweb-school17-shared-bootstrap-acceptance`.
- Source fixture：`/tmp/ipweb-school17-acceptance/school17-source.xlsx`.
- Source artifact used by verifier：`/tmp/ipweb-school17-acceptance/school17-artifact.json`.
- Generated DB bundle used to rebuild `IPWEB_SCHOOL17_ACCEPTANCE_IT`:
  - `00-create-database.sql`
  - `01-shared-reference-schema.sql`
  - `02-slice-target-schema.sql`
  - `03-reference-seed.sql`
  - `04-reset-target-tables.sql`
  - `90-verify-bootstrap.sql`
- Bootstrap verify result：`active_university_count = 147`、`active_period_count = 2`、`seq_rpt_now_value = 0`.
- Initial rerun finding：default accounting `UT-` university key prefix did not match school17 accepted artifact. 校17 contract now binds `acceptance_db.university_key_prefix: UNI-`.
- MSSQL import outcome：`sourceRowCount = 148`、`preparedRowCount = 730`、`committedRowCount = 730`.
- Verifier output：`/tmp/ipweb-school17-shared-bootstrap-acceptance/school17-mssql-verification.json`.
- Verifier result：
  - Primary rows：`146 / 146`
  - Detail rows：`584 / 584`
  - `full_time_teacher_teaching_ratio` sum：`10446.36`
  - `part_time_teacher_teaching_ratio` sum：`4153.64`
  - `allocation` sum：`209731`
  - Mismatches：`[]`

Formal production 福智 import acceptance（2026-05-21）：
- Connectivity：direct ARP route to `140.125.243.100` was unavailable in this runtime; production SQL was reached through the local tunnel `127.0.0.1:11433`.
- Runtime connection binding：
  - `opendata` / HEIP target and university lookup：`HEIP_114_PRODUCTION`.
  - `ulist` / period lookup：`IP_114_PRODUCTION`.
  - Local credentials were loaded from an uncommitted temporary override and are intentionally omitted.
- Production schema preflight：
  - `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO.rpt_seq` is `IDENTITY(1,1)`.
  - `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION.rpt_seq` is `IDENTITY(1,1)`.
  - `SYS_B_PERIOD` exists in `IP_114_PRODUCTION`, not `HEIP_114_PRODUCTION`.
- CLI import outcome for `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/(1階)【校17】課程數比率表_福智.xlsx`：
  - `success = true`.
  - `sourceRowCount = 1`.
  - `preparedRowCount = 5`.
  - `committedRowCount = 5`.
- Production DB verification：
  - `SYS_B_UNIVERSITY` 福智：`UNIVERSITY_ID = 1R10`, `UNIVERSITY_KEY = 00001F02B415`, `ACTIVE = Y`.
  - `SYS_B_PERIOD` 114/1：`PERIOD_KEY = 00002090C5F2`.
  - `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`：`ID = 114-S20-1R10-1`, `RPT_SEQ = 3097`, `ACTIVE = N`.
  - `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION`：4 rows, `RPT_SEQ = 12382..12385`, all `ACTIVE = N`, allocation sum `26`.

## Remaining Gate

校17 shared-SOP gate 已關閉，`school-migration-checklist` 可標記為 `CLI_DONE`。

補充：
- 本次 DB closeout 只替代 persistence / provider parity gate；156 多列表頭 normalization gate 仍以先前 `/tmp/ipweb-school17-acceptance/school17-artifact.json` 的 JSON acceptance 為權威證據。
- 若之後原始 mounted 156 檔重新可用，可直接沿用同一個 verifier 與 acceptance DB bootstrap 重新跑一次 raw-source-to-MSSQL closeout。
