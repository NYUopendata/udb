# Contract Narrative: SCHOOL_TEACHER_TEACHING_RATIO

Document metadata:
- Version: 1.7.0
- Status: implemented
- Last updated: 2026-10-06
- Contract binding: `../school-teacher-teaching-ratio.contract.yaml`
- Changelog:
  - 1.4.0 / 2026-05-21: Recorded production connection split for HEIP target/university lookup versus IP period lookup, plus production `rpt_seq` IDENTITY acceptance.
  - 1.3.0 / 2026-05-21: Bound school17 shared bootstrap seed to the `UNI-` university key prefix and recorded the renderer-based MSSQL acceptance rerun.
  - 1.2.0 / 2026-05-20: Bound the school17 acceptance DB dependency inventory and evidence tier to the shared acceptance DB bootstrap contract.
  - 1.1.0 / 2026-05-20: Synced the machine-readable command options with `--university-lookup` and bound persistence/schema quality guards required by the shared SOP.
  - 1.0.0 / 2026-05-20: Established 校17 CLI import contract from ImportExcel reverse analysis and 156 source-file evidence.

## Version 1.7.0

目前CLI僅接受shared Python projection的固定9欄及必要manifest；原表格式辨識與byte-copy入口屬歷史行為，已由[固定輸入契約](../../school/report-migration/teacher-teaching-ratio/normalization/contract.md)取代。七profile共746原資料列，596保留、150附原列原因排除；原件selected worksheet全13754實體格對帳，其他工作表明列排除範圍。比例2dp與雙表追加/identity業務保持不變。以下舊版本敘述為歷史證據，不作目前原格式入口授權。

## Version 1.4.0

Formal production import revealed that school17 has two reference/target connection roles. `opendata` points to `HEIP_114_PRODUCTION` for target writes and `SYS_B_UNIVERSITY` lookup, while `ulist` points to `IP_114_PRODUCTION` for `SYS_B_PERIOD` lookup. The CLI now preserves this legacy split and falls back to `opendata` only for single-DB container acceptance setups.

Production schema also confirmed both target `rpt_seq` columns are `IDENTITY(1,1)`. The CLI uses SqlBulkCopy without `KeepIdentity`, so formal production generates `rpt_seq` values even though the write plan carries deterministic placeholder values for JSON/container parity.

## Version 1.3.0

本次使用 shared bootstrap renderer 重新執行校17 container MSSQL acceptance。初次 rerun 發現 renderer 沿用 accounting `UT-` seed prefix，會造成 `SYS_B_UNIVERSITY.UNIVERSITY_KEY` 與校17既有 artifact 的 `UNI-` expectation 不一致；因此 contract 明確綁定 `acceptance_db.university_key_prefix: UNI-`。重建 DB 後，主表、明細與 numeric sums 均與 source replay artifact 相符。

## Version 1.2.0

本次補上 school17 pilot 發現的 acceptance DB dependency inventory。校17目前實際 call-site 只依賴 `SYS_B_UNIVERSITY`、`SYS_B_PERIOD` 與兩張 SIRD target tables；`SYS_SEQ`、`OPENDATA_B_SBRD_UNIVERSITY_MTL`、`SYS_SYSTEM_DET` 屬 shared baseline readiness，不是目前 school17 business path 的讀寫依賴。

本次也將 evidence tier 註記為 B：可讀來源副本 replay artifact -> DB verification。原先記錄的 mounted 11410 原始檔在本輪 runtime 不可見，因此不能寫成 mounted-source direct compare。

## Version 1.1.0

本次 contract sync 補回 CLI 已實作但先前未記入 machine-readable contract 的 `--university-lookup legacy|dapper` option。此 option 在目前 runtime 只影響 resolution mode trace，不改變校17 business row 內容；因此 quality gate 補的是 invalid mode fail-stop 與 command-contract 對齊，而不是兩套不同的業務規則。

本次也把 shared SOP 要求的 persistence/schema guard 綁進 quality 範圍：JSON artifact provider、雙表 SqlBulkCopy commit、detail bulk insert 失敗時不得誤標成功，以及 DataTable / data model 必須維持 ERD column shape。

## Version 1.0.0

此 contract 綁定校17「學校課程數由專兼任教師授課數及其比率-以『校』統計」的 CLI import。Legacy 入口是 `AgentMain.button14_Click_1 -> StatTeacherTeachingRatioProcessor -> FrmStatTeacherTeachingRatio`，資料列先轉成 `CreateTeacherTeachingRatioCommand`，再展開成一筆 ratio 主表與四筆 course allocation 明細。

## Context Bindings

- WinForms 入口：`ImportExcel/AgentMain.cs#button14_Click_1`。
- Processor：`ImportExcel/ReportProcessing/Processors/StatTeacherTeachingRatioProcessor.cs`。
- Form：`ImportExcel/OpenData/School/FrmStatTeacherTeachingRatio.cs`。
- Command：`ImportExcel/OpenDataInputModel/School/StatTeacherCourseRatios/Commands/CreateTeacherTeachingRatioCommand.cs`。
- Batch insert：`ImportExcel/OpenDataInputModel/School/StatTeacherCourseRatios/Commands/BatchInsertTeacherTeachingRatioCommand.cs`。

## Source Bindings

CLI 接受兩種來源形態。第一種是 ImportExcel 已使用的單列 header workbook，欄位名稱等於 legacy `[Header]`。第二種是 156 課程網原始檔常見的校17多列表頭，讀取時必須壓平成同一組 legacy header，來源資料列本身不應被改寫。

本輪在 156 找到的 11410 原始驗收檔為：

`/home/cys/掛載/wd_data/windows_backup/E/計畫業務/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)校17-大專校院-專兼任教師授課比率表(技職子瑜)-回填1205修.xlsx`

## Pipeline Bindings

Pipeline 使用與既有 CLI migration 一致的七階段：`ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`。查詢學期與學校 key 是 legacy 等價的一部分，失敗時必須在 business-rules 階段產生結構化 validation issue。Formal production binding uses `opendata` for university lookup and `ulist` for period lookup.

CLI command 支援 `--university-lookup legacy|dapper`；目前兩個 token 都走同一個 QueryService-based `LegacyUniversityKeyResolver`，差異只投影在 `UniversityResolutionMode` trace，不改變匯入資料列的 business semantics。

`FrmStatTeacherTeachingRatio` 會透過 `InactiveSchoolSpecification` 只匯入現行學校；學校查詢無結果的來源列視為非現行學校並略過，不進入數值解析或 persistence write plan。

## Persistence Bindings

Persistence contract 是 `school.teacher_teaching_ratio.persistence`。主表為 `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`，明細表為 `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION`。

Formal production target is `HEIP_114_PRODUCTION`; `rpt_seq` is database-generated by target IDENTITY columns.

## Acceptance DB Bindings

Bootstrap contract 是 `shared.acceptance_db.bootstrap`。校17的 `SYS_B_UNIVERSITY.UNIVERSITY_KEY` seed prefix 使用 `UNI-`，以符合既有校17 artifact / legacy acceptance expectation。校17 dependency inventory：

| Object | Role | Required by current call-site | Call-site |
| --- | --- | --- | --- |
| `SYS_B_UNIVERSITY` | University lookup | Yes | `DapperUniversityQueryService` |
| `SYS_B_PERIOD` | Period lookup | Yes | `DapperPeriodKeyResolver` via `ulist` / `IP_114_PRODUCTION` |
| `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO` | Target raw table | Yes | `SqlTeacherTeachingRatioPersistence` |
| `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION` | Target raw table | Yes | `SqlTeacherTeachingRatioPersistence` |
| `SYS_SEQ` | Shared baseline sequence | No | Not used by this writer |
| `OPENDATA_B_SBRD_UNIVERSITY_MTL` | Shared baseline view projection | No | Not queried by this command |
| `SYS_SYSTEM_DET` | Shared baseline system detail reference | No | Not queried by this command |

## Quality Bindings

最小驗證必須包含單列 header 匯入、課程網多列表頭壓平、缺少必要欄位 fail-stop、invalid `--university-lookup` mode fail-stop、dry-run 與 MSSQL target conflict guard、JSON artifact provider、MSSQL DataTable 欄位順序與 ERD DDL 一致性、雙表 commit 成功與 detail bulk insert fail-stop。


## Version 1.5.0

四flat各獨立append，optional manifest原path與bytecopy SHA，ApplyEffect只修角色；保current parser/sharedv3/period語意，明列legacy差異、historical_sequence_gap及隔離remediation。原始course-network row81/formula/cache直接驗收deferred，既有能力保留。
