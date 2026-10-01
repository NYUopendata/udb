# SirdContinuingEducationAndExchangeStudentsStatistics narrative

Document metadata:
- Version: 0.2.2
- Status: acceptance-complete
- Last updated: 2026-10-02
- Contract binding: `../student-sird-continuing-education-and-exchange-students-statistics.contract.yaml`
- Changelog:
  - 0.2.0 / 2026-05-28: Closed dual-source acceptance, fixed the TVEDB synthetic blank column ordering, and recorded the normalized-workbook re-read constraint.
  - 0.1.0 / 2026-05-28: Added the student continuing-education / exchange dual-source CLI slice contract for `學5` + `學8(上下)`.

## Version 0.2.0

Acceptance closeout 保留原本 dual-source scope，但把 TVEDB normalized workbook 的 synthetic blank 欄位策略鎖成 **尾端 append**：`學制代碼` / `單位類別` 必須留在 canonical workbook 尾端，避免 normalizer 只會 tail-pad 的前提下，re-read normalized workbook 時把 `女` 欄左移。HEDB 則維持 `學制代碼 -> 學制名稱` 的 code-first canonical 順序。

## Version 0.1.0

`SirdContinuingEducationAndExchangeStudentsStatistics` 是非統計處 student family 的雙來源單表 slice。SOP 主路徑是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-sird-continuing-education-and-exchange-students-statistics import`，而且高教司 HEDB `學8(上下)` 與技職司 TVEDB `學5` 必須作為同一個 migration slice 一起 acceptance / verification。

Legacy `FrmSirdContinuingEducationAndExchangeStudentStatistics` 會查 `SYS_B_UNIVERSITY`、`SYS_SYSTEM_DET`、`SYS_RPT_MST`、`SYS_SEQ(SEQRPT)`，再把每筆來源列寫成 **2 筆 target rows**（男 / 女各一筆）。CLI 保留這個 persisted-row model，只保留會改變 imported rows 的規則。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmSirdContinuingEducationAndExchangeStudentStatistics.cs`，核心 app service 在 `ImportExcel/OpenDataInputModel/Student/SirdContinuingEducationAndExchangeStudents/AppService/ContinuingEducationAndExchangeStudentsAppService.cs`。真正影響 persisted rows 的 legacy 規則有：

1. `學校代碼` 必須先補成標準 code，再 lookup `UNIVERSITY_KEY`
2. `RPT_MST_KEY` 必須由 `YEAR + SEMESTER + ACTIVE='Y'` lookup `SYS_RPT_MST`
3. `EduSystem` lookup 是 **學制代碼優先，查不到才 fallback 學制名稱**
4. `ExchangeCategory.FromString()` 同時接受 HEDB code `001..010` 與 TVEDB 中文名稱
5. `LearnChinese == null ? YesOrNo.NoValue()`，也就是缺值時 persisted value 必須是 `"-"`，不是 `"N"`
6. 每筆來源列固定展開成 `Male` / `Female` 兩筆 target rows，`0` count 也照寫
7. `EXCHANGE_STUDENTS_SERIAL_KEY = 1`、`EXTERNAL_DEPARTMENT_ID = ""`
8. audit defaults 固定 `HAVE_DATA='Y'`, `ACTIVE='N'`, `TRX_USER_KEY='Robot'`, `TRX_USER_SERIAL_KEY=1`

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-STUDENT-1141201` | `114【校庫】學生類.xlsx` | `學8(上下)` | `9878` |
| `SRC-TVEDB-STUDENT-1141201` | `學生類.xlsx` | `學5` | `1826` |

實際 workbook shape：

1. TVEDB `學5` 是 flat-header workbook，row 1 直接是 headers，row 2 起就是 data rows。
2. HEDB `學8(上下)` 有 row 1 note、row 2 merged title、row 3-4 grouped headers，row 5 起才是 data rows。
3. HEDB raw source 額外帶 `學制代碼`、`單位類別`，而且 `出國進修、交流期間` 已經是 code `001..010`。
4. TVEDB raw source 只有 `學制班別` 名稱、中文 category 名稱，且沒有 `學制代碼` / `單位類別` / `附設華語文中心`。

真實 source profiling 顯示：

- HEDB `學制代碼 / 學制名稱` 共有 `RB1/學士班`, `RD1/博士班`, `RM1/碩士班`, `RNB1/二年制在職專班`, `RNB2/進修學士班`, `RNM2/碩士在職專班`, `TB2/五年制專科班`
- TVEDB `學制名稱` 額外出現 `不分學制`, `二專進修部`, `二技(日)`, `二技進修部`, `五專(日)`, `四技(日)`, `四技進修部`, `4+X(日間)`
- 兩邊真實來源都看不到 `附設華語文中心` 欄，所以 CLI 必須以缺值 `"-"` 對齊 legacy

## Normalization Bindings

Python preprocessor 使用兩個 mappings：

- `student-sird-continuing-education-and-exchange-students-statistics-hedb`
- `student-sird-continuing-education-and-exchange-students-statistics-tvedb`

Normalization 決策：

1. HEDB 產出 17 欄 canonical workbook，保留 `學校名稱`、`學制代碼`、`單位類別`
2. TVEDB 也產出 17 欄 canonical workbook，但 `學制代碼` / `單位類別` 由 normalizer 補成 blank provenance-only 欄位，而且必須 append 在輸出尾端，不可插在 `學制名稱` 前面
3. `學校代碼(統計處)` 正規化成 `學校代碼`
4. `學院` 正規化成 `學院名稱`
5. `單位代碼(統計處)` 正規化成 `單位代碼`
6. `學制班別` / `學制班別(日間)` 正規化成 `學制名稱`
7. `對方學校(機構)國別(地區)*` 與 `對方學校(機構)名稱-*` 一律 canonicalize 成 `國別代碼 / 國別名稱 / 中文名稱 / 英文名稱`
8. grouped-header raw workbook reader compatibility path 保留，但正式 acceptance 以 Python normalized workbook 為準

## Pipeline Bindings

Pipeline 固定走：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑或 normalized artifact prefix 推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `RPT_MST_KEY` 由 `SYS_RPT_MST` 的 `YEAR + SEMESTER + ACTIVE='Y'` resolve
- `EDU_SYSTEM_ID` 先試 `學制代碼 -> SCHOOL_SYSTEM`，查不到才 fallback `學制名稱 -> SYSTEM_NAME`
- `出國進修、交流期間` 同時接受 HEDB code 與 TVEDB 中文名稱，最後 persisted 為 category code
- blank / missing `附設華語文中心` 一律 canonicalize 成 `"-"`
- 每筆 source row 產生 **Male + Female 各 1 筆**
- `GENDER` persisted token 固定是 `Male` / `Female`，不是 `男` / `女`

## Persistence Bindings

Target raw table 是 `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`。此 slice 會消耗 `SYS_SEQ.SEQ_RPT`：

1. `EXCHANGE_STUDENTS_KEY` 由 `SEQ_RPT` 依 prepared row count exact allocation
2. `RPT_SEQ` 從 target table `MAX(RPT_SEQ)+1` 起算
3. `SYSTEM_ID` persisted value 是 resolved `SYSTEM_DET_KEY`
4. `ISCED_ID` 與 `DEPARTMENT_ID` 都使用 raw `單位代碼`

## Acceptance DB Bindings

此 slice 的真實 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SYSTEM_DET`
- `SYS_RPT_MST`
- `SYS_SEQ`
- `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`

Acceptance DB 需要同時保留：

1. HEDB 真實 `SCHOOL_SYSTEM` codes：`RB1`, `RD1`, `RM1`, `RNB1`, `RNB2`, `RNM2`, `TB2`
2. TVEDB-only names：`不分學制`, `二專進修部`, `二技(日)`, `二技進修部`, `五專(日)`, `四技(日)`, `四技進修部`, `4+X(日間)`
3. `SYS_RPT_MST` active rows for `113/1` and `113/2`

這樣 HEDB code-first 路徑與 TVEDB name-only 路徑都能在 acceptance DB 內 resolve 到 deterministic `SYSTEM_DET_KEY`。

## Quality Bindings

最低測試集合包括：

- Python normalization 能 flatten HEDB `學8(上下)` merged-title + grouped-header block
- Python normalization 能 canonicalize TVEDB `學5` flat headers，並把 blank `學制代碼` / `單位類別` 固定補在輸出尾端
- alias headers 可接受 `學校代碼(統計處)` / `學院` / `單位代碼(統計處)` / `學制班別`
- `ExchangeCategory` 可同時 parse HEDB code 與 TVEDB 中文名稱
- `LearnChinese` 缺值時一定是 `"-"`
- flat-header TVEDB import 會展開 male/female 兩筆 target rows，且 `DataSource=TVEDB`
- normalized TVEDB flat workbook 重新被 CLI 讀回時，`女` 欄不得因 synthetic blank column 而 left-shift
- raw grouped-header HEDB compatibility path 可讀並優先用 `學制代碼` lookup
- missing required header 會在 `Validate` 階段 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- JSON persistence 與 MSSQL persistence 都能正確寫入 target table，且 `SEQ_RPT` / `RPT_SEQ` 行為正確

## 2026-10-01 Stage effect amendment 0.2.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 0.2.2

此輪不重造既有Shape；Rules來源粒度與原numeric/lookup優先序保持，報表數值helper改為Rules私有。Shape完成原展列及target欄映射，Prepare只投影既成值、序號與稽核。查詢沿既有readonly QueryService/DTO pattern，保留sameconn code-first TOP1排序與blankkey fallback。寫入加checked原MAX offset，Study COUNT只infra nullable對齊DDL。若before實測VARCHAR名稱相容字形損失，僅已確認target名稱於Shape NFKC，raw/normalized文字仍完全保留。完整QA與限定source/欄/值證據在[本輪packet](../../student/report-migration/stage-role-audit-2026-10-01/sird-existing/contract-qa.md)；正式references仍NOT_RUN。

本輪實測44列名稱損失均為Study的DEPARTMENT_NAME，只有該slice於Shape修正；本slice名稱值保持，不新增NFKC。
