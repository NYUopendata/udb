# STAT_FOREIGN_STUDENT_STATISTICS Reverse Analysis

Document metadata:
- Version: 0.3.0
- Status: closeout-reviewed
- Last updated: 2026-06-10
- Changelog:
  - 0.3.0 / 2026-06-10: Restored legacy-equivalent `ForeignTotal` male/female persistence for `學3-7` and added SQL/Excel alignment checks.
  - 0.2.0 / 2026-05-30: Closed the slice with normalized-workbook acceptance and added the production-DDL `RPT_SEQ` continuity finding.
  - 0.1.0 / 2026-05-30: Added the initial foreign-student reverse analysis.

## Legacy findings

Legacy entry 為 `ImportExcel/OpenData/Student/FrmStatForeignStudentStatistics.cs`，processor 由 `ImportExcel/ReportProcessing/Processors/StatForeignStudentStatisticsProcessor.cs` 掛入 `STAT_FOREIGN_STUDENT_STATISTICS`。legacy form 內保留多個 format-specific branch（`StatImportFormatby106`、`StatImportFormatby107`、`SirdImportFormatbyHedb108`），但最終都落到同一張 target table。

114 年 CLI slice 收斂成三種 sheet kinds：

| Worksheet | Sheet kind | Source grain | Persisted grain |
| --- | --- | --- | --- |
| `學3-1~4` | `CurrentStudents` | 系所 + 日夜別 + 等級別 | `NormalTotal`、`ForeignTotal` 與四種身份別；`DATA_TYPE=PERCENTAGE` |
| `學3-5` | `GraduateStudentsByNation` | 系所 + 日夜別 + 等級別 + 國別 | 四種身份別男/女列；`GRADE=G`；`DATA_TYPE=NATION` |
| `學3-7` | `StudentsByNationAndGrade` | 系所 + 日夜別 + 等級別 + 國別 + 年級別 | `ForeignTotal` 男/女 + 四種身份別男/女列；保留 raw `GRADE`；`DATA_TYPE=NATION` |

## Target-table decision

雖然 `STAT_FOREIGN_STUDENT_STATISTICS` 同時存在於 HEIP 與 IP ERD，但 CLI closeout 明確綁到 **HEIP**：

1. `StatForeignStudentStatisticsDataModel` / `StatForeignStudentStatisticsDataTable` / `SqlStatForeignStudentStatisticsPersistence` 的欄位 shape 全部對齊 HEIP DDL。
2. shared bootstrap acceptance 直接使用 `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_FOREIGN_STUDENT_STATISTICS.md` 建表（v0.2 closeout 寫入 `430518` rows；v0.3 因 `學3-7` 補回 `ForeignTotal` 男/女，full replay 目標為 `488766` rows）。
3. 沒有任何 CLI call-site、test 或 acceptance evidence 指向 IP 同名表。

## Source shape

| Worksheet | Raw header shape | Data start row | Closeout note |
| --- | --- | ---: | --- |
| `學3-1~4` | 3-row grouped | `4` | 真實 raw current 欄位包含 `外生-計/男/女`、`僑生-計/男/女`、`港澳生-計/男/女`、`陸生-計/男/女` |
| `學3-5` | 4-row grouped | `5` | normalization exact-match 必須對齊 merged-fill 後的 row matrix，而不是肉眼看到的空白 merged cells |
| `學3-7` | 4-row grouped | `5` | raw `GRADE` 需保留 `191` 等文字，不可映射成固定 enum |

Observed source rows：

- `學3-1~4 = 9642`
- `學3-5 = 6612`
- `學3-7 = 29124`

## Normalization decision

closeout 前一度只驗證 raw workbook aggregation；正式 closeout 則改以 shared student SOP 為準：

- raw workbook -> `normalize_student_excel.py`
- 產出三份 normalized workbooks
- 逐份執行 CLI import
- 寫入同一個 shared bootstrap acceptance DB

raw workbook aggregation 仍保留，但降級為 compatibility path。

## Root-cause matrix

| Gap | Contract / doc action | Test action | Implementation action |
| --- | --- | --- | --- |
| `學3-1~4` 真實 current identity headers 使用 `-計/-男/-女` | contract / narrative 明示真實 raw shape | `Header_map_accepts_actual_current_headers_with_hyphenated_identity_columns` | `StatForeignStudentStatisticsHeaderMapBuilder` 補齊 hyphenated aliases |
| `學3-5` / `學3-7` 真實上是 4-row grouped，不是 flat row-2 | closeout docs 與 normalization config 改寫 | Python normalization tests + reader integration tests | `student-normalization.headers.json` 對齊 exact header block |
| `學3-1~4` 比例欄會出現 scientific notation | packet / narrative 記錄 parser quirk | `Parse_optional_percent_accepts_scientific_notation` | `ParseOptionalPercent()` 改用 `NumberStyles.Float` 並 round 到 2 位 |
| `學3-7` `GRADE` 不能被固定 enum 化，且需持久化 `ForeignTotal` 男/女 | contract 綁 raw grade preservation + legacy identity semantics | `Apply_business_rules_keeps_raw_grade_for_by_grade_sheet` | `ExpandStudentsByNationAndGrade()` 新增 `ForeignTotal` 男/女投影 |
| acceptance seed 若把 `UNIVERSITY_ID` 正規化成數值，lookup 會 miss | acceptance contract 綁 string-preserved school ids | shared bootstrap replay | `DapperUniversityQueryService` 維持 padded-string lookup |
| production DDL 下 `RPT_SEQ` 是 PK，三次 sequential imports 不能都從 0 開始 | acceptance evidence 明示 `RPT_SEQ` continuity | `Sql_persistence_derives_rpt_seq_from_allocated_sequence_key_range` | `SqlStatForeignStudentStatisticsPersistence` 改由 allocated `SEQ_RPT` key range 回推 persisted `RPT_SEQ` |

## Legacy equivalence notes

1. `學3-1~4` 每筆 source row 仍產生 `15` 筆 target rows：`NormalTotal` 1 筆、`ForeignTotal` 2 筆、四種身份別各 3 筆。
2. `學3-5` 只持久化四種身份別男/女列；`學3-7` 會額外持久化 `ForeignTotal` 男/女，`合計` 欄仍只作 `male + female == total` invariant 檢查。
3. `RPT_MST_KEY` 來自 `SYS_RPT_MST`（`114/1 -> RPTMST1141`），不是 `SYS_B_PERIOD`。
4. `DapperUniversityQueryService` 以 `RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)` 做 lookup；因此 `0001`、`1R02` 這類 code 必須維持字串型。
5. accepted primary path 已由 raw workbook 直讀改成 normalized workbook；這是 closeout 的刻意 SOP 收斂，不是資料列展開語意變更。
