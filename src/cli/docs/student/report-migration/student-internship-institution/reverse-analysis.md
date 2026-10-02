# StudentInternshipInstitution Reverse Analysis

Document metadata:
- Version: 0.1.0
- Status: acceptance-reviewed
- Last updated: 2026-05-26

## Legacy findings

`FrmStudentInternshipInstitution` 對應 `CreateStudentInternshipInstitutionCommand` / `BatchInsertStudentInternshipInstitutionCommand`，每列來源資料會寫：

- 1 筆 parent：`SIRD_STUDENT_INTERNSHIP_INSTITUTION`
- 8 筆 detail：`SIRD_STUDENT_INTERNSHIP_EQUITY`

| Legacy source field | Target behavior |
| --- | --- |
| `學年度` | 寫入 `year`。 |
| `學校代碼` | 補齊四碼後 lookup `SYS_B_UNIVERSITY.UNIVERSITY_KEY`。 |
| `系所代碼` / `系所名稱` | 寫入 `isced_id` / `department_name`。 |
| `學制班別` / `學制名稱` | 以 `SYSTEM_NAME` lookup `SYS_SYSTEM_DET`。 |
| `實習機構行業別` / `實習機構數` | 寫 parent `industry` / `count`。 |
| `投保情形(人次)` 4 欄 | 展成 4 筆 `insurance` detail rows。 |
| `實習待遇(人次)` 4 欄 | 展成 4 筆 `salary` detail rows。 |

## Source shape

兩份權威來源都不是 flat workbook，而是同 shape 的 grouped-header sheet：

1. row 1：`學21.學生實習機構及權益保障`
2. row 2：main grouped headers
3. row 3：subgroup headers
4. row 4 起：data

| Source | Observed rows | Notes |
| --- | --- | --- |
| HEDB `SRC-HEDB-INTERNSHIP-20-21` | `3337` | raw file name含 `高教`。 |
| TVEDB `SRC-TVEDB-INTERNSHIP-20-21` | `3344` | raw file name含 `技職`，不是 legacy regex 原本只處理的 `技專`。 |

## Normalization decisions

| Source label | CLI-facing label / behavior |
| --- | --- |
| `系所代碼` | `學系代碼` |
| `系所名稱` | `學系名稱` |
| `學制班別` | `學制名稱` |
| `僅勞保` / `僅校外實習保險` / `兩者皆有` / `兩者皆無` | `投保勞保` / `投保校外實習保險` / `投保兩者皆有` / `投保兩者皆無` |
| `工資` / `獎學金` / `津貼` / `無` | `待遇工資` / `待遇獎學金` / `待遇津貼` / `待遇無` |
| `設立別`、`學校類別`、`學校名稱` | 保留在 normalized workbook 作 provenance，不寫入 target table。 |

## Root-cause matrix

| Gap | Contract / test action | Implementation action |
| --- | --- | --- |
| Raw workbook 是 grouped headers，不是 legacy flat headers | Bind Python normalization as SOP primary path; add grouped-header Python test | `normalize_student_excel.py` + `student-normalization.headers.json` 雙 mapping（HEDB/TVEDB） |
| TVEDB source path 用 `技職`，legacy regex 只寫 `技專` | Add explicit data-source inference guard | `StudentInternshipInstitutionValueParser.InferDataSource` 支援 `技.*專|技.*職` |
| Legacy `Id` 使用 `GetHashCode()`，跨 run 不穩定 | Add deterministic-id quality guard | 改成 source-intrinsic SHA-256 token business key |
| `SYS_SYSTEM_DET` 是實際 lookup dependency，但 repo 沒有 production rows | Record slice-specific acceptance seed override | shared bootstrap renderer 支援 `acceptance_db.reference_seed_overrides.system_det_rows` |
| `SYS_SYSTEM_DET.SYSTEM_NAME` 是 `varchar`，local DB default collation 會吃掉中文 | Add bootstrap collation guard | create-database SQL 改成 `Chinese_Taiwan_Stroke_CI_AS` |
| HEDB/TVEDB 要 sequential 匯入同一 acceptance DB，但 target PK 是 `rpt_seq` | Add sequential MSSQL offset test | SQL persistence 讀取 target `MAX(rpt_seq)+1` 作 offset |

## Legacy equivalence notes

1. `serial_number` 仍保留 legacy 行為固定為 `1`。
2. 每筆來源列仍是 `1 + 8` 筆 write-plan row，與 legacy aggregate shape 一致。
3. CLI 的 intentional divergence 是 business key：不再使用 `GetHashCode()`，改用 SHA-256 token；這是穩定性修正，不改變 row grouping。
4. Acceptance DB 的 `school_system_id` 使用 deterministic local seed codes，因 repo 沒有 production `SYS_SYSTEM_DET` data dump；contract 已保證 business key 不依賴這些 local codes。
