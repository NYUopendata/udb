# Student moe part-time student assistant narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-10-01
- Contract binding: `../student-moe-part-time-student-assistant.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-05-26: Added the first assistant-family student CLI slice contract for `學17 -> MOE_PART_TIME_STUDENT_ASSISTANT`.

## Version 1.0.0

`學17` 是 student internship family 之後的下一張 assistant-family slice。這張報表的兩份權威來源分別來自高教司與技職司，且 shape 都是 title row + single header row + data rows；SOP 主路徑仍先走 `src/cli/tools/normalize_student_excel.py`，把 title row 移除並 canonicalize raw header aliases，再交給 `student-moe-part-time-student-assistant import`。

2026-05-26 已完成 dual-source normalized-workbook JSON replay 與 sequential MSSQL acceptance。真實 acceptance 使用 shared bootstrap renderer 建立 local MSSQL database，並以同一張 `MOE_PART_TIME_STUDENT_ASSISTANT` target table 連續寫入 HEDB `148` rows 與 TVEDB `146` rows；最終 DB 驗證得到 `294` rows、`SEQ_RPT=294`，且 assistant-type numeric sums 與 raw source totals 相符。

這張 slice 的 target 是單表 `MOE_PART_TIME_STUDENT_ASSISTANT`。每筆 source row 不直接一對一寫入，而是依 legacy semantics 展開成兩筆 target rows：

- `ASSISTANT_TYPE = AWARD`
- `ASSISTANT_TYPE = LABOR`

Legacy `CreateMoePartTimeStudentAssistantCommandHandler` 實際寫入的 assistant type 就是這兩個英文 token，而不是中文欄位名；CLI 明確沿用這個 canonical value。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistant.cs`，真正的 mapping 與 persistence boundary 分別在：

- `CreateMoePartTimeStudentAssistantCommandHandler.cs`
- `BatchMoePartTimeStudentAssistantCommandHandler.cs`
- `MoePartTimeStudentAssistantReport.cs`

CLI slice 對應 command 為 `student-moe-part-time-student-assistant import`，由 student normalization tooling、worksheet reader、business-rule stage、write plan、JSON persistence 與 MSSQL persistence 組成完整 import pipeline。

## Source Bindings

本 slice 綁定兩份原始來源：

| Source ID | Workbook | Worksheet | Observed rows |
| --- | --- | --- | --- |
| `SRC-HEDB-MOE-ASSISTANT-17` | `(1階)【學17】兼任助理-4.xlsx` | `學17` | `74` |
| `SRC-TVEDB-MOE-ASSISTANT-17` | `(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` | `學17` | `73` |

兩份 raw workbook 的 `學17` sheet 結構一致：

1. row 1：title `學17.獎助生及勞僱型學生兼任助理人數-以「校」統計`
2. row 2：headers（含 `學校統計處代碼` 與兩個長中文 count headers）
3. row 3 起：data rows

TVEDB 在 footer 前還有一列 blank spacer；normalization 與 reader compatibility path 都必須在 `統計說明` 前停下，不能把 footer 當成 data row。

## Normalization Bindings

SOP primary path：

`raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-moe-part-time-student-assistant import`

Preprocessor 使用 `src/cli/config/student-normalization.headers.json` 內兩個 mappings：

- `student-moe-part-time-student-assistant-hedb`
- `student-moe-part-time-student-assistant-tvedb`

兩者輸出的 flat headers 相同，只是輸出檔名前綴保留 `高教司` / `技職司`，讓後續 CLI 仍可從 normalized artifact path 推得 `data_source = HEDB | TVEDB`。normalized workbook 保留 `設立別`、`學校類別`、`學校名稱` 等 provenance columns，但 persistence 階段只寫 target 需要的欄位。

Reader 也保留 raw title/header ingestion 的 compatibility path，能在 fixture / reverse-analysis 場景下直接接受 title row + header row workbook，但這不是 SOP 主路徑。

## Pipeline Bindings

Pipeline 使用 shared 七階段：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

Business rule 關鍵點：

- `data_source` 必須由完整檔案路徑或 normalized artifact prefix 推得 `HEDB` / `TVEDB`
- `university_key` 來自 `SYS_B_UNIVERSITY`
- 每筆 source row 產生 2 筆 target rows，順序固定為 `AWARD` 後 `LABOR`
- `Award` / `Labor` count 若是空白或非整數，視為 validation failure；CLI 不把它默默轉成 0

## Persistence Bindings

Target table 是 `MOE_PART_TIME_STUDENT_ASSISTANT`。Legacy 寫入時使用 `GetsysKey("SEQ_RPT", count)` 為每筆展開後 detail row 配發 `STUDENT_ASSISTANT_KEY`；CLI 沿用 shared `DapperSysSequenceService` 走 `SEQ_RPT`，JSON artifact 先保留 deterministic temporary keys，MSSQL commit 再替換成正式 key。

`RPT_SEQ` 由 write-plan row order 給定 zero-based placeholder。MSSQL persistence 會再填入 `trx_date`，其餘 audit 欄位固定寫 `Robot` / `1`。

## Acceptance DB Bindings

此 slice 使用 shared bootstrap renderer。實際 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SEQ`
- `MOE_PART_TIME_STUDENT_ASSISTANT`

`SYS_B_PERIOD`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL`、`SYS_SYSTEM_DET` 仍屬 shared baseline readiness，但不是本 slice 的實際 call-site query/write dependency。

本 slice 的 sequential MSSQL acceptance 額外要求 `rpt_seq` 不是每次從 `0` 重頭開始，而是讀取既有 `MAX(rpt_seq)+1` 作為 offset，才能讓 HEDB / TVEDB 在同一 acceptance DB 連續匯入。

## Quality Bindings

最低測試集合包括：

- Python normalization 能處理 HEDB / TVEDB `學17` title/header block
- flat-header import 會把每筆來源列展成 `AWARD` / `LABOR`
- raw title/header compatibility path 可讀
- missing required header 在 `PrepareWrite` 前 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- `data_source` 必須依 full path 推斷
- JSON persistence 與 MSSQL persistence 都能正確寫入 `MOE_PART_TIME_STUDENT_ASSISTANT`

## 2026-10-01 Stage effect amendment 1.0.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 1.1.0：七角色職責修正

Rules 一筆 accepted source 對應一筆 typed ruled 資料，保留校碼／school lookup／來源判定與原 numeric 錯誤順序；Shape 擁有固定2筆目標展列、原 tokens、原順序與零值。Prepare 只處理既有 audit／temporary keys／local indexes。report-only parser 收回 stage-private，HeaderMapBuilder 維持 ReadSource／Validate 純結構共用。既有 Seed 介面／泛型足以完成，無新增 engine 或編排。

MSSQL 仍使用原同 transaction 的 SEQ_RPT 與 MAX RPT_SEQ offset；offset 加法 checked Int32，晚列超界必須在任何 Bulk 前失敗且 SEQ 回滾。JSON local indexes 與完整 write plan 值不變。Trace Rules output 與 Shape input 改為 accepted source 數，Shape output 是 expanded target 數。驗收含兩個當前 raw 來源逐欄／完整 ordered plan 前後、兩輪同 DB 全欄／keys／SEQ／實際 Bulk rollback，以及 canonical DDL／model／DataTable／actual schema。正式 reference NOT_RUN；既有驗收與歷史 source SHA 保留。

Infra COUNT 改為 nullable Int32 並保留DBNull，對齊既有DataTable與canonicalDDL；上游business必填非負Int32不變。
