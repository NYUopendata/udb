# StudentInternshipSituation Reverse Analysis

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-05-26

## Legacy findings

`FrmStudentInternshipSituation` 對應 `CreateStudentInternshipSituationCommand` / `BatchInsertStudentInternshipSituationCommand`，每列來源資料會寫：

- 1 筆 parent：`SIRD_STUDENT_INTERNSHIP_SITUATION`
- 10 筆 detail：`SIRD_STUDENT_INTERNSHIP_PERIOD_STATS`
- 5 筆 detail：`SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`

| Legacy source field | Target behavior |
| --- | --- |
| `學年度` | 寫入 `year`。 |
| `學校代碼` | 補齊四碼後 lookup `SYS_B_UNIVERSITY.UNIVERSITY_KEY`。 |
| `學系代碼` / `學系名稱` | 寫入 `isced_id` / `department_name`。 |
| `學制班別` / `學制名稱` | 以 `SYSTEM_NAME` lookup `SYS_SYSTEM_DET`。 |
| 五個 period 的 `人次男/女` | 展成 `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS`。 |
| 五個 period 的 `總時數` | 展成 `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`。 |

## Source shape

兩份權威來源都不是 flat workbook，而是同 shape 的 4-row header block：

1. row 1：`學20.學生實習情形`
2. row 2：main grouped headers（`寒假實習`、`暑期實習`、`全學期/單一學期`、`學期期間實習`、`全學年實習`）
3. row 3：subgroup headers（`人次` / `總時數`；`全學年實習` 使用 `人數`）
4. row 4：`男` / `女` / `總時數`
5. row 5 起：data

| Source | Observed rows | Notes |
| --- | --- | --- |
| HEDB `SRC-HEDB-INTERNSHIP-20-21` | `1512` | raw file name 含 `高教`。 |
| TVEDB `SRC-TVEDB-INTERNSHIP-20-21` | `1449` | raw file name 含 `技職`。 |

## Normalization decisions

| Source label | CLI-facing label / behavior |
| --- | --- |
| `系所代碼` | `學系代碼` |
| `系所名稱` | `學系名稱` |
| `學制班別` | `學制名稱` |
| `暑期實習*` | `暑假實習*` |
| `全學年實習人數男/女` | `全學年實習人次男/女` |
| `設立別`、`學校類別`、`學校名稱` | 保留在 normalized workbook 作 provenance，不寫入 target table。 |

## Root-cause matrix

| Gap | Contract / test action | Implementation action |
| --- | --- | --- |
| Raw workbook 是四層 grouped headers，不是 legacy flat headers | Bind Python normalization as SOP primary path; add 4-row header Python test | `normalize_student_excel.py` + `student-normalization.headers.json` 雙 mapping（HEDB/TVEDB） |
| raw source 使用 `暑期實習`，legacy command 用 `暑假實習` | Add explicit alias guard | preprocessor canonical output 與 CLI header aliases 同步把 `暑期` 正規化成 `暑假` |
| `全學年實習` 的 count group 是 `人數`，不是 `人次` | Record known semantic fold | contract/narrative 明寫 target 只保留 generic `count` |
| Legacy `Id` 使用 `GetHashCode()`，跨 run 不穩定 | Add deterministic-id quality guard | 改成 source-intrinsic SHA-256 token business key，且長度 guard `<= 50` |
| `SYS_SYSTEM_DET` 是實際 lookup dependency，但 repo 沒有 production rows | Record slice-specific acceptance seed override | shared bootstrap renderer 重用 `system_det_rows` override |
| HEDB/TVEDB 要 sequential 匯入同一 acceptance DB，三張 target table PK 都是 `rpt_seq` | Add sequential MSSQL offset test | SQL persistence 對三張表各自讀取 target `MAX(rpt_seq)+1` 作 offset |

## Legacy equivalence notes

1. `serial_number` 仍保留 legacy 行為固定為 `1`。
2. 每筆來源列仍是 `1 + 10 + 5` 筆 write-plan row，與 legacy aggregate shape 一致。
3. CLI 的 intentional divergence 是 business key：不再使用 `GetHashCode()`，改用 SHA-256 token；這是穩定性修正，不改變 row grouping。
4. Acceptance DB 的 `school_system_id` 使用 deterministic local seed codes，因 repo 沒有 production `SYS_SYSTEM_DET` data dump；contract 已保證 business key 不依賴這些 local codes。
