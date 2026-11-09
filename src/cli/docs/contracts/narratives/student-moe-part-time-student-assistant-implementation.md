# MoePartTimeStudentAssistantImplementation narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-10-01
- Contract binding: `../student-moe-part-time-student-assistant-implementation.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-05-27: Added the second assistant-family student CLI slice contract for `學18 -> MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`.

## Version 1.0.0

`學18` 延續 `學17` assistant family，但報表意義從 headcount summary 轉成「工讀助學金 / 生活助學金執行情形」。兩份權威來源分別來自高教司與技職司，raw workbook 都是 title row + 3-row grouped headers + data rows。SOP 主路徑仍先走 `src/cli/tools/normalize_student_excel.py`，將 grouped headers 扁平化，再交給 `student-moe-part-time-student-assistant-implementation import`。

這張 slice 的 target 是單表 `MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`。每筆 source row 依 legacy semantics 固定展成五筆 target rows：

- `工讀助學金 / 純助學型`
- `工讀助學金 / 勞僱型`
- `工讀助學金 / 附服務負擔型`
- `生活助學金 / 純助學型`
- `生活助學金 / 附服務負擔型`

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistantImplementation.cs`。真正的 row-expansion semantics 不在 form 內另建新 aggregate，而是透過：

- `CreateAssistantImplementationFlattenFormatCommand.cs`
- `MoePartTimeStudentAssistant.cs`

CLI slice 對應 command 為 `student-moe-part-time-student-assistant-implementation import`，由 student normalization tooling、worksheet reader、business-rule stage、write plan、JSON persistence 與 MSSQL persistence 組成完整 import pipeline。

## Source Bindings

本 slice 綁定兩份原始來源：

| Source ID | Workbook | Worksheet | Observed rows |
| --- | --- | --- | --- |
| `SRC-HEDB-MOE-ASSISTANT-18-19` | `(1階)【學18、學19】兼任助理-3.xlsx` | `學18` | `74` |
| `SRC-TVEDB-MOE-ASSISTANT-17-19` | `(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` | `學18` | `74` |

兩份 raw workbook 的 `學18` sheet 結構一致：

1. row 1：title `學18.學校執行工讀及生活助學金情形-以「校」統計`
2. row 2：主群組 headers（`工讀助學金` / `生活助學金`）
3. row 3：子群組 headers（`純助學型` / `勞僱型` / `附服務負擔型`）
4. row 4：measure headers（`人數` / `金額` / `時數`）
5. row 5 起：data rows

額外邊界：

- HEDB 的 `學年度` 在多數 data rows 以 merged blank 呈現，normalized workbook 仍會保留空白，需要 CLI carry-forward。
- TVEDB footer 前保留一列「只有學年度、其餘皆空」的 aggregate row；normalizer 不會丟棄，CLI 需在 import 階段跳過。

## Normalization Bindings

SOP primary path：

`raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-moe-part-time-student-assistant-implementation import`

Preprocessor 使用 `src/cli/config/student-normalization.headers.json` 內兩個 mappings：

- `student-moe-part-time-student-assistant-implementation-hedb`
- `student-moe-part-time-student-assistant-implementation-tvedb`

兩者輸出的 flat headers 相同，只是輸出檔名前綴保留 `高教司` / `技職司`，讓後續 CLI 仍可從 normalized artifact path 推得 `data_source = HEDB | TVEDB`。normalized workbook 會保留 `設立別`、`學校類別`、`學校名稱` 等 provenance columns。

Reader 也保留 raw grouped-header ingestion 的 compatibility path，能在 fixture / reverse-analysis 場景下直接接受 title row + grouped header workbook，但這不是 SOP 主路徑。

## Pipeline Bindings

Pipeline 使用 shared 七階段：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

Business rule 關鍵點：

- `data_source` 必須由完整檔案路徑或 normalized artifact prefix 推得 `HEDB` / `TVEDB`
- `university_key` 來自 `SYS_B_UNIVERSITY`
- `學年度` 空白時，使用上一筆非空白值 carry-forward
- literal `NULL` 或 blank numeric 視為 `0`
- 沒有 `UNIVERSITY_ID`、沒有 `學校名稱`、且沒有任何 measure 的 rows 視為 aggregate rows，CLI 直接跳過
- 每筆 source row 產生 5 筆 target rows，順序固定為工讀純助學、工讀勞僱、工讀附服務、生活純助學、生活附服務

## Persistence Bindings

Target table 是 `MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`。Legacy 寫入時使用 `GetsysKey("SEQ_RPT", count)` 為每筆展開後 detail row 配發 `ASSISTANT_IMPLEMENTATION_KEY`；CLI 沿用 shared `DapperSysSequenceService` 走 `SEQ_RPT`，JSON artifact 先保留 deterministic temporary keys，MSSQL commit 再替換成正式 key。

`RPT_SEQ` 由 write-plan row order 給定 zero-based placeholder。MSSQL persistence 會先讀 `MAX(rpt_seq)+1` 作為 offset，讓 HEDB / TVEDB 可 sequential 匯入同一 acceptance DB。

## Acceptance DB Bindings

此 slice 使用 shared bootstrap renderer。實際 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SEQ`
- `MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`

`SYS_B_PERIOD`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL`、`SYS_SYSTEM_DET` 仍屬 shared baseline readiness，但不是本 slice 的實際 call-site query/write dependency。

## Quality Bindings

最低測試集合包括：

- Python normalization 能處理 HEDB / TVEDB `學18` grouped headers
- flat-header import 會 carry-forward blank year 並跳過 aggregate total row
- raw grouped-header compatibility path 可讀
- missing required header 在 `PrepareWrite` 前 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- `data_source` 必須依 full path 推斷
- JSON persistence 與 MSSQL persistence 都能正確寫入 `MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`

## 2026-10-01 Stage effect amendment 1.0.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 1.1.0：七角色職責修正

Rules 一筆 accepted source 對應一筆 typed ruled 資料，保留校碼／school lookup／來源判定與原 numeric 錯誤順序；Shape 擁有固定5筆目標展列、原 tokens、原順序與零值。Prepare 只處理既有 audit／temporary keys／local indexes。report-only parser 收回 stage-private，HeaderMapBuilder 維持 ReadSource／Validate 純結構共用。既有 Seed 介面／泛型足以完成，無新增 engine 或編排。

MSSQL 仍使用原同 transaction 的 SEQ_RPT 與 MAX RPT_SEQ offset；offset 加法 checked Int32，晚列超界必須在任何 Bulk 前失敗且 SEQ 回滾。JSON local indexes 與完整 write plan 值不變。Trace Rules output 與 Shape input 改為 accepted source 數，Shape output 是 expanded target 數。驗收含兩個當前 raw 來源逐欄／完整 ordered plan 前後、兩輪同 DB 全欄／keys／SEQ／實際 Bulk rollback，以及 canonical DDL／model／DataTable／actual schema。正式 reference NOT_RUN；既有驗收與歷史 source SHA 保留。

明示 correctness change：既有 rounding 後金額必須不超9999999999，時數不超99999999.99；分別在Rules以AmountOutOfRange／HourOutOfRange標示原source row／field，禁止 JSON接受而SQL於Bulk才溢位。既有blank／NULL零值、非負政策及合法數值rounding保留。

## Version 1.2.0：canonical long-format source profile

學18另可接受明確選取的 canonical 長格式來源。原始表格為年度、學校代碼／名稱、助學金類別、助學方式、參與人數及每位學生月平均領取金額／服務時數；共用 normalization config 以明確 `mapping-id` 將八個來源欄投影到固定七欄，學校名稱保留在原件與 manifest 的來源追溯中。此 mapping 不依年份、來源檔名或 hash 指定部門；兩種 sheet 名均有獨立 mapping，來源格式不符時停止。

CLI 必須明確提供 `--source-profile moe-long-v1`、`--data-source HEDB|TVEDB` 及 normalizer manifest。CLI 核對 manifest 的 target table、來源與輸出工作表、source/output path 與雜湊、canonical headers、輸入欄位完整性、資料列數及原始列號區間，再讀取 canonical workbook；即使 normalizer 已通過，CLI 仍會逐列查核學校代碼。不得從原始檔名或路徑推定來源單位，也不得直接讀取八欄原始格式。既有寬格式 flat/header-block 輸入保留原入口。

每筆長格式來源列只產生一筆 detail row；助學金類別與助學方式原值對應 `CATEGORY` / `TYPE`，參與人數對應 `COUNT`，月平均領取金額與服務時數原值分別進入 `NT` / `HOUR`，沿用既有非負數值解析及 target 精度處理，不乘參與人數、不加總或重算平均。僅接受契約列出的五種類別／方式組合；來源沒有的類別不補零列。`DataSource` 由明示參數取得，原始來源列號沿 pipeline 保留至 target row provenance。
