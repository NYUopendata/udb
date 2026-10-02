# MoePartTimeStudentAssistantAvgSalary narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-10-01
- Contract binding: `../student-moe-part-time-student-assistant-avg-salary.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-05-27: Added the second assistant-family student CLI slice contract for `學19 -> MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`.

## Version 1.0.0

`學19` 延續 assistant family，但 legacy / downstream semantics 已經從 headcount summary 轉成「兼任助理平均每月支給金額人數」。SOP 主路徑仍是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-moe-part-time-student-assistant-avg-salary import`。CLI slice 只寫入單表 `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`，每筆來源列固定展開為 `2 assistant types × 6 salary buckets = 12` 筆 target rows。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistantAvgSalary.cs`。該 form 直接在 UI 端解析 Excel row，建立 `MoePartTimeStudentAssistant -> AvgSalary -> Salary` aggregate，最後 bulk insert 到 `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`。

Legacy 有兩個值得明確記錄的細節：

1. `ASSISTANT_TYPE` / `SALARY_TYPE` literals 已經是目前 CLI 沿用的最終 target values：`獎助生` / `勞僱型學生兼任助理`，以及 `3000` / `6000` / `9000` / `9000-half` / `half-base` / `base`。
2. `FrmMoePartTimeStudentAssistantAvgSalary.Execute()` 會呼叫 `GetsysKey("SEQ_RPT", dataList.Count() * 12 * 2 * 6)`，但真正 insert loop 每筆 prepared row 只消耗一個 key。CLI 沒有複製這個 over-allocation 行為，而是精準配置 `prepared_row_count` 個 sequence keys，避免 acceptance DB 產生人為跳號。

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-MOE-ASSISTANT-18-19` | `(1階)【學18、學19】兼任助理-3.xlsx` | `學19` | `888` |
| `SRC-TVEDB-MOE-ASSISTANT-17-19` | `(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` | `學19` | `804` |

Raw workbook 共同形狀：

1. row 1：title
2. row 2：主群組 header（`獎助生月支領金額人數` / `勞僱型學生兼任助理月支領金額人數`）
3. row 3：salary bucket header
4. row 4 起：data rows

實際邊界：

- HEDB `學年度` 大量因 merged cells 而為 blank；CLI 只能對 `學年度` 做 carry-forward。
- HEDB count cells 含大量 literal `NULL`。
- TVEDB 每個 school block 之間有 blank spacer rows；這些 rows 不是 footer，不能提早結束 normalization。
- TVEDB 各校月份數不固定，實際資料列不是 `school_count × 12`。
- downstream view / combo literals 只認 `1個月..11個月` 與 `12個月內`，因此 raw `1 個月` / `12 個月` 不能直接原樣寫入。

## Normalization Bindings

Python preprocessor 使用 `src/cli/config/student-normalization.headers.json` 內兩個 mappings：

- `student-moe-part-time-student-assistant-avg-salary-hedb`
- `student-moe-part-time-student-assistant-avg-salary-tvedb`

兩者都做：

- title + 2-row grouped header flattening
- `stopBefore = ["統計說明", "註", "備註", "資料來源"]`
- `allowedTransforms = ["materializeMergedCells", "skipBlankSpacerRows"]`

TVEDB `學19` 曾發生過 HEDB mapping file pattern 過寬、誤匹配同檔名 family 的問題；repo config 已加 regression guard，確保 TVEDB filename 只會落到 TVEDB mapping。

Reader 保留 raw grouped-header compatibility path，但這只給 fixture / reverse-analysis / emergency fallback 使用，不是 SOP 主路徑。

## Pipeline Bindings

Pipeline 使用 shared 七階段：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑或 normalized artifact prefix 推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `NULL` / blank numeric cells canonicalize 成 `0`
- blank `學年度` 只對 year carry-forward
- `WORKING_MONTH` 先移除內部空白，再 canonicalize：
  - `1 個月 -> 1個月`
  - `12個月` / `12 個月 -> 12個月內`
- 每筆來源列固定展開 12 筆 target rows，順序固定為：
  - 獎助生 / `3000`
  - 獎助生 / `6000`
  - 獎助生 / `9000`
  - 獎助生 / `9000-half`
  - 獎助生 / `half-base`
  - 獎助生 / `base`
  - 勞僱型學生兼任助理 / `3000`
  - 勞僱型學生兼任助理 / `6000`
  - 勞僱型學生兼任助理 / `9000`
  - 勞僱型學生兼任助理 / `9000-half`
  - 勞僱型學生兼任助理 / `half-base`
  - 勞僱型學生兼任助理 / `base`

## Persistence Bindings

Target table 是 `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`。JSON artifact 先保留 deterministic temporary keys；MSSQL commit 再用 `SEQ_RPT` 配發正式 `ASSISTANT_IMPLEMENTATION_KEY`。

`RPT_SEQ` 由 write-plan row order 給 zero-based placeholder，MSSQL persistence 會先查 `MAX(rpt_seq)+1` 作 offset，讓 HEDB / TVEDB 可 sequential 匯入同一 acceptance DB。

## Acceptance DB Bindings

本 slice 實際 current call-site dependency inventory：

- `SYS_B_UNIVERSITY`
- `SYS_SEQ`
- `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`

`SYS_B_PERIOD`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL`、`SYS_SYSTEM_DET` 仍屬 shared baseline readiness，但不是當前 CLI importer 的直接 query/write dependency。

## Quality Bindings

最低測試集合包括：

- Python normalization 能處理 HEDB / TVEDB `學19` grouped headers
- repo config 的 TVEDB filename 不可再誤匹配 HEDB avg-salary mapping
- flat-header import 會 carry-forward blank year、canonicalize month、把 `NULL` 轉成 `0`
- skipped aggregate row 不可覆蓋後續 year carry-forward state
- raw grouped-header compatibility path 可讀
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- JSON persistence 與 MSSQL persistence 都能正確寫入 `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`

## 2026-10-01 Stage effect amendment 1.0.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 1.1.0：七角色職責修正

Rules 一筆 accepted source 對應一筆 typed ruled 資料，保留校碼／school lookup／來源判定與原 numeric 錯誤順序；Shape 擁有固定12筆目標展列、原 tokens、原順序與零值。Prepare 只處理既有 audit／temporary keys／local indexes。report-only parser 收回 stage-private，HeaderMapBuilder 維持 ReadSource／Validate 純結構共用。既有 Seed 介面／泛型足以完成，無新增 engine 或編排。

MSSQL 仍使用原同 transaction 的 SEQ_RPT 與 MAX RPT_SEQ offset；offset 加法 checked Int32，晚列超界必須在任何 Bulk 前失敗且 SEQ 回滾。JSON local indexes 與完整 write plan 值不變。Trace Rules output 與 Shape input 改為 accepted source 數，Shape output 是 expanded target 數。驗收含兩個當前 raw 來源逐欄／完整 ordered plan 前後、兩輪同 DB 全欄／keys／SEQ／實際 Bulk rollback，以及 canonical DDL／model／DataTable／actual schema。正式 reference NOT_RUN；既有驗收與歷史 source SHA 保留。
