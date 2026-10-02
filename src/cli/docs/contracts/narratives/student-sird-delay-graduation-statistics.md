# Narrative: student-sird-delay-graduation-statistics

Version: 0.2.2
Status: implemented
Date: 2026-10-02

## Version 0.2.0

- Closed the slice with real dual-source normalization artifacts, `114/1 -> RPTMST1141` acceptance DB evidence, and sequential MSSQL replay into `IPWEB_STUDENT_DELAY_GRADUATION_IT`.
- Locked the HEDB `學26` OpenXML merged-cell materialization shape and the TVEDB `修件` -> `條件` alias into both the packet evidence and `acceptance_db` bindings.

## Context Bindings

This slice imports **申請延長修業年限學生數** (Delay Graduation Statistics) into `SIRD_DELAY_GRADUATION_STATISTICS`. Data originates from two annual workbooks:

- HEDB: `114【校庫】學生類.xlsx`, worksheet `學26`
- TVEDB: `學生類.xlsx`, worksheet `學4`

Legacy entry: `ImportExcel/OpenData/Student/FrmSirdDelayGraduation.cs`

## Source Bindings

Both sources share the same 24-column normalized schema. The key source differences:

| Aspect | HEDB 學26 | TVEDB 學4 |
| --- | --- | --- |
| Header rows | 5 (complex grouped) | 1 (flat) |
| Column count | 24 | 22 (no 學制代碼/單位類別) |
| STATUS values | `Y` / `N` | `原住民族學生` / `非原住民族學生` |
| DoNotPass alias | `因未通過畢業門檻(條件)因素` | `因未通過畢業門檻(修件)因素` |
| DataSource | `HEDB` | `TVEDB` |

## Normalization Bindings

Config key: `student-sird-delay-graduation-statistics-hedb` and `student-sird-delay-graduation-statistics-tvedb`.

TVEDB normalization appends synthetic `學制代碼` and `單位類別` columns at the end of each output row (empty values) to align with the HEDB schema. HEDB normalization must match the real 5-row header block after OpenXML merged-cell materialization, including the row 2 multiline title repeated across 23 cells and the row 4/row 5 merged-fill expansion under `申請延長修業年限因素`.

## Pipeline Bindings

1. **ReadSource** → `SirdDelayGraduationStatisticsWorksheetReader` reads the flat-normalized workbook
2. **Validate** → header map construction, required field validation, MissingRequiredHeader error collection
3. **ApplyBusinessRules** → university key resolution, education system resolution, report master key resolution, STATUS/DELAY_TIME/gender parsing
4. **ShapeTarget** → 1:10 expansion; each source row → 10 rows with FACTOR codes `1`–`10`; SubTotal discarded
5. **PrepareWrite** → fixed defaults (SERIAL_KEY=1, HAVE_DATA=Y, ACTIVE=N, Robot)
6. **Commit** → JSON persistence or SQL bulk insert via `SEQ_RPT` key allocation
7. **ProjectResult** → `SirdDelayGraduationStatisticsImportOutcome`

## Persistence Bindings

SQL persistence uses `DapperSysSequenceService.GetsysKey("SEQ_RPT", count)` to allocate `DELAY_GRADUATION_KEY` values for all rows.

`COLLEGE_NAME` column name is correct (legacy codebase has typo `COLLAGE_NAME` which is NOT used here).

`ISCED_ID` maps to the same value as `DEPARTMENT_ID` (the ISCED-mapped department code).

## Acceptance DB Bindings

Acceptance DB uses the shared bootstrap renderer with `UNI-` university keys, one active `SYS_RPT_MST` row for `114/1 -> RPTMST1141`, and 12 deterministic `SYS_SYSTEM_DET` rows covering all HEDB/TVEDB delay-graduation system tokens.

Real acceptance evidence is:

- HEDB normalized rows: `6730`, JSON replay rows: `67300`
- TVEDB normalized rows: `6051`, JSON replay rows: `60510`
- Combined MSSQL rows: `127810`
- `RPT_SEQ=0..127809`, `SEQ_RPT.NOW_VALUE=127810`
- DB `(DATA_SOURCE, FACTOR)` grouped `SUM(COUNT)` exactly matches the JSON write plan

## 2026-10-01 Stage effect amendment 0.2.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 0.2.2

此輪不重造既有Shape；Rules來源粒度與原numeric/lookup優先序保持，報表數值helper改為Rules私有。Shape完成原展列及target欄映射，Prepare只投影既成值、序號與稽核。查詢沿既有readonly QueryService/DTO pattern，保留sameconn code-first TOP1排序與blankkey fallback。寫入加checked原MAX offset，Study COUNT只infra nullable對齊DDL。若before實測VARCHAR名稱相容字形損失，僅已確認target名稱於Shape NFKC，raw/normalized文字仍完全保留。完整QA與限定source/欄/值證據在[本輪packet](../../student/report-migration/stage-role-audit-2026-10-01/sird-existing/contract-qa.md)；正式references仍NOT_RUN。

本輪實測44列名稱損失均為Study的DEPARTMENT_NAME，只有該slice於Shape修正；本slice名稱值保持，不新增NFKC。
