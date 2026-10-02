# SirdStudySituationStatistics narrative

Document metadata:
- Version: 0.1.2
- Status: acceptance-complete
- Last updated: 2026-10-02
- Contract binding: `../student-sird-study-situation-statistics.contract.yaml`
- Changelog:
  - 0.1.0 / 2026-05-29: Added the student study-situation dual-source CLI slice contract for TVEDB `學6、7、8` + HEDB `學9(上下)`, including 4-row `STUDEY_KIND` expansion, HEDB merged-title matching, TVEDB tail synthetic columns, and exact `SEQ_RPT` allocation.

## Version 0.1.0

`SirdStudySituationStatistics` 是非統計處 student family 的雙來源單表 slice。SOP 主路徑是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-sird-study-situation-statistics import`，而且 HEDB `學9(上下)` 與 TVEDB `學6、7、8` 必須作為同一張 migration slice 一起 replay / acceptance。

這張 slice 的 target `SIRD_STUDY_SITUATION_STATISTICS` 不是 gender expansion，而是 **每筆來源列固定展開四個 study kinds**：`Interscholastic`、`Minor`、`DoubleMajor`、`Coures`。其中 `Coures` 與 target column `STUDEY_KIND` 都是 legacy typo，CLI 必須保留。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmSirdStudySituationStatistics.cs`，對應 aggregate/report model 在 `ImportExcel/OpenDataInputModel/Student/SirdStudySituation/AggregateModel/StudySituationReport.cs`，batch write 在 `BatchInsertStudySituationCommand.cs`。真正會改變 persisted rows 的 legacy 規則有：

1. `學校代碼` 必須先補成標準 code，再 lookup `UNIVERSITY_KEY`
2. `學制代碼` 有值時先 lookup `SYS_SYSTEM_DET.SCHOOL_SYSTEM`，否則 fallback `SYSTEM_NAME`
3. `YEAR + SEMESTER` 必須 lookup active `SYS_RPT_MST`
4. 每筆來源列固定展開 `Interscholastic` / `Minor` / `DoubleMajor` / `Coures` 四筆
5. `STUDY_SITUATION_SERIAL_KEY = 1`
6. `ISCED_ID = DEPARTMENT_ID`
7. `EXTERNAL_DEPARTMENT_ID = '-'`
8. audit defaults 固定 `HAVE_DATA='Y'`, `ACTIVE='N'`, `TRX_USER_KEY='Robot'`, `TRX_USER_SERIAL_KEY=1`

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-STUDENT-1141201` | `114【校庫】學生類.xlsx` | `學9(上下)` | `11538` |
| `SRC-TVEDB-STUDENT-1141201` | `學生類.xlsx` | `學6、7、8` | `4473` |

實際 workbook shape：

1. TVEDB `學6、7、8` 是 flat-header workbook，row 1 headers、row 2 起 data rows。
2. HEDB `學9(上下)` 有 row 1 note、row 2 merged title、row 3 headers、row 4 起 data rows。
3. HEDB row 2 真實 title 不是 `學9...`，而是 `學6、7 、8.校際選課、輔系、雙主修、學分學程人次`。
4. TVEDB 真實來源沒有 `學制代碼` / `單位類別`；這兩欄只存在於 normalized workbook 的 provenance path。

## Normalization Bindings

Python preprocessor 使用兩個 mappings：

- `student-sird-study-situation-statistics-hedb`
- `student-sird-study-situation-statistics-tvedb`

Normalization 決策：

1. HEDB 產出 14 欄 canonical workbook，保留 `學制代碼 -> 學制名稱 -> 性別 -> 4 個 count -> 單位類別`
2. TVEDB flat headers canonicalize 到同一組業務欄位，但 blank `學制代碼` / `單位類別` 必須 append 在輸出尾端
3. `學校代碼(統計處)`、`單位代碼(統計處代碼)`、`學制班別` 會 canonicalize 成 `學校代碼`、`單位代碼`、`學制名稱`
4. HEDB grouped-title raw workbook reader compatibility path 保留，但正式 replay 以 Python normalized workbook 為準

## Pipeline Bindings

Pipeline 固定走：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `report_master_key` 由 `SYS_RPT_MST` 的 `YEAR + SEMESTER + ACTIVE='Y'` resolve
- `SYSTEM_ID` 先試 `學制代碼 -> SCHOOL_SYSTEM`，查不到才 fallback `學制名稱 -> SYSTEM_NAME`
- `性別` 會 canonicalize `男/女/M/F/Male/Female` 成 `Male/Female`
- blank counts 會寫 `0`；negative 或非整數 literal fail-stop
- 每筆 source row 產生 **4 筆 `STUDEY_KIND` rows**
- `DepartmentId` blank 且 `DepartmentName` 非 blank 時，會 fallback 成 `N/A`

## Persistence Bindings

Target raw table 是 `SIRD_STUDY_SITUATION_STATISTICS`。此 slice 會消耗 `SYS_SEQ.SEQ_RPT`：

1. `STUDY_SITUATION_KEY` 由 `SEQ_RPT` 依 prepared row count exact allocation
2. `RPT_SEQ` 從 target table `MAX(RPT_SEQ)+1` 起算
3. `EXTERNAL_DEPARTMENT_ID` persisted value 固定寫 `'-'`
4. `ISCED_ID` persisted value 固定等於 `DEPARTMENT_ID`
5. DB column `STUDEY_KIND` 與 token `Coures` 的 misspelling 都視為 required legacy parity

## Acceptance DB Bindings

此 slice 的真實 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SYSTEM_DET`
- `SYS_RPT_MST`
- `SYS_SEQ`
- `SIRD_STUDY_SITUATION_STATISTICS`

acceptance DB `IPWEB_STUDENT_STUDY_SITUATION_IT` 已完成 dual-source bootstrap 與 sequential MSSQL acceptance，驗收事實為：

- bootstrap `SYS_B_UNIVERSITY ACTIVE=150`、`SYS_RPT_MST ACTIVE=2`、`SEQ_RPT=0`
- HEDB `11538 -> 46152`
- TVEDB `4473 -> 17892`
- total `64044`
- `RPT_SEQ=0..64043`、`SEQ_RPT.NOW_VALUE=64044`
- `Interscholastic` / `Minor` / `DoubleMajor` / `Coures` 四種 `STUDEY_KIND` 各自都有 `16011` rows
- `(DATA_SOURCE, STUDEY_KIND, GENDER)` grouped `SUM(COUNT)` 與 JSON write plan 完全一致
- `RNB1` / `RB6` / `TB2` / `S090014..017` 與 `1195` extra-school-list seed 都有真實命中

## Quality Bindings

最低測試集合包括：

- Python normalization 能 flatten HEDB `學9(上下)` note/title/header block
- Python normalization 能鎖住 TVEDB tail synthetic `學制代碼` / `單位類別`
- alias headers 可接受 `學校代碼(統計處)` / `單位代碼(統計處代碼)` / `學制班別`
- `STUDEY_KIND` expansion 固定輸出 4 筆，且保留 `Coures`
- raw HEDB compatibility path 可讀
- missing required header 會在 `Validate` 階段 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure

## 2026-10-01 Stage effect amendment 0.1.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 0.1.2

此輪不重造既有Shape；Rules來源粒度與原numeric/lookup優先序保持，報表數值helper改為Rules私有。Shape完成原展列及target欄映射，Prepare只投影既成值、序號與稽核。查詢沿既有readonly QueryService/DTO pattern，保留sameconn code-first TOP1排序與blankkey fallback。寫入加checked原MAX offset，Study COUNT只infra nullable對齊DDL。若before實測VARCHAR名稱相容字形損失，僅已確認target名稱於Shape NFKC，raw/normalized文字仍完全保留。完整QA與限定source/欄/值證據在[本輪packet](../../student/report-migration/stage-role-audit-2026-10-01/sird-existing/contract-qa.md)；正式references仍NOT_RUN。

本輪實測44列名稱損失均為Study的DEPARTMENT_NAME，只有該slice於Shape修正；本slice為此限定修正。
