# SirdCollegeGrandPeopleStatisticsAndDegreeInfo narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../student-sird-college-grand-people-statistics-and-degree-info.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-05-27: Added the student college-grand CLI slice contract for `學2-3 -> SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO`.

## Version 1.0.0

`SirdCollegeGrandPeopleStatisticsAndDegreeInfo` 是非統計處 student family 的雙來源單表 slice。SOP 主路徑是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-sird-college-grand-people-statistics-and-degree-info import`，且高教司 HEDB `學20-2(含停辦)` 與技職司 TVEDB `學2-3(大漢也要匯)` 必須作為同一個 migration slice 一起驗收。

Legacy `FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo` 會查 `SYS_B_UNIVERSITY`、`SYS_SYSTEM_DET`，再把每筆來源列寫成一筆 `SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO` raw row。CLI 保留這個單列對單列 persistence 模型，但只實作會影響 imported rows 的規則；`education_degree_list` side-channel validation 與 `CreateExcelFile()` debug workbook 都不再複製。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo.cs`，aggregate 與 error side-channel 在 `ImportExcel/OpenDataInputModel/Student/SirdCollegeGrandPeopleStatisticsAndDegreeInfo/SirdCollegeGrandPeopleStatisticsAndDegreeInfo.cs`。真正影響 imported rows 的 legacy rule 只有：

1. `學校代碼` 先補成標準 code，再 lookup `UNIVERSITY_KEY`
2. `EDU_SYSTEM_ID` persisted value 是 `SYSTEM_DET_KEY`，不是 `SCHOOL_SYSTEM`
3. HEDB 有 `學制代碼` 時先查 `SCHOOL_SYSTEM`；沒有才 fallback `SYSTEM_NAME`
4. `DEPARTMENT_GROUP` / degree 欄位允許 blank fallback `"-"`
5. `DEGREE_ENGLISH_SHORT_NAME` 要先移除所有空白

CLI 明確不保留兩個 legacy side-channel：

1. `education_degree_list` 查核只會把錯誤加進 `_errors`，不會阻止 `_rows` 進 bulk insert
2. `CreateExcelFile()` 只是 debug workbook artifact，不影響實際 target rows

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-STUDENT-1141201` | `114【校庫】學生類.xlsx` | `學20-2(含停辦)` | `5720` |
| `SRC-TVEDB-STUDENT-1141201` | `學生類.xlsx` | `學2-3(大漢也要匯)` | `3381` |

實際 workbook shape：

1. TVEDB `學2-3(大漢也要匯)` 是 flat-header workbook，row 1 直接是 headers，row 2 起就是 data rows。
2. HEDB `學20-2(含停辦)` 有 row 1 note、row 2 title、row 3-5 grouped headers，row 6 起才是 data rows。
3. HEDB raw source 另外帶 `備註` 與 `單位類別` 欄位；這兩欄只保留在 normalized workbook 供 provenance/acceptance 檢查，不會進 target raw table。

真實 source profiling 顯示：

- HEDB `學制代碼/學制班別` 共有 8 組 code-name pairs
- TVEDB `學制班別` 共有 13 個 distinct names
- 兩邊都沒有 `小計 != 男 + 女` mismatch
- duplicate key（legacy key 與 strict key）在真實 source 都是 `0`

## Normalization Bindings

Python preprocessor 使用兩個 mappings：

- `student-sird-college-grand-people-statistics-and-degree-info-hedb`
- `student-sird-college-grand-people-statistics-and-degree-info-tvedb`

Normalization 決策：

1. HEDB 產出 17 欄 canonical workbook，保留 `學制代碼`、`畢業總人數小計`、`備註`、`單位類別`
2. TVEDB 產出 15 欄 canonical workbook，不額外補 HEDB-only `學制代碼` / `單位類別`
3. `學校代碼(統計處)` 正規化成 `學校代碼`
4. `單位代碼(統計處)` 正規化成 `單位代碼`
5. `學制班別` 正規化成 `學制名稱`
6. `畢業授予學位-*` 與 `畢業生數-*` 一律 canonicalize 成無連字號的 CLI headers
7. grouped-header raw workbook 仍保留 reader 內 compatibility path，但正式 acceptance 以 Python normalized workbook 為準

## Pipeline Bindings

Pipeline 固定走：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑或 normalized artifact prefix 推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `EDU_SYSTEM_ID` 先試 `學制代碼 -> SCHOOL_SYSTEM`，查不到再 fallback `學制名稱 -> SYSTEM_NAME`
- `DEPARTMENT_GROUP`、`DEGREE_CHINESE_NAME`、`DEGREE_ENGLISH_NAME`、`DEGREE_ENGLISH_SHORT_NAME` 都允許 blank fallback `"-"`
- `DEGREE_ENGLISH_SHORT_NAME` 在 fallback 前必須先做 `Replace(" ", "")`
- 每筆 source row 只產生 1 筆 target raw row；`畢業總人數小計` 僅供 acceptance parity，不參與 persistence

## Persistence Bindings

Target raw table 是 `SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO`。此 slice 不使用 `SYS_SEQ`；JSON artifact 直接寫 deterministic write plan，MSSQL commit 再以 `MAX(rpt_seq)+1` 做 offset，讓 HEDB / TVEDB 可以 sequential 匯入同一個 acceptance DB。

CLI target 寫入對應：

- `ISCED_ID <- 單位代碼`
- `DEPARTMENT_NAME <- 單位名稱`
- `EDU_SYSTEM_ID <- resolved SYSTEM_DET_KEY`
- `DATA_SOURCE <- inferred HEDB|TVEDB`
- audit defaults 固定 `HAVE_DATA=Y`, `ACTIVE=N`, `TRX_USER_KEY=Robot`, `TRX_USER_SERIAL_KEY=1`

## Acceptance DB Bindings

此 slice 的真實 call-site dependency inventory 只有：

- `SYS_B_UNIVERSITY`
- `SYS_SYSTEM_DET`
- `SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO`

shared baseline 裡的 `SYS_B_PERIOD`、`SYS_RPT_MST`、`SYS_SEQ` 不是這張 slice 的實際 query/write dependency。Acceptance DB 必須同時支援：

1. HEDB `學制代碼 -> SCHOOL_SYSTEM` lookup
2. TVEDB `學制名稱 -> SYSTEM_NAME` lookup

因此 local `SYS_SYSTEM_DET` seeds 不能只放 deterministic name-only rows；對 HEDB 真實有 code 的名稱（如 `RB1`, `RD1`, `RM1`, `RNM2`）必須保留真實 `SCHOOL_SYSTEM`，再額外補 TVEDB-only names 的 deterministic local rows。

## Quality Bindings

最低測試集合包括：

- Python normalization 能 flatten HEDB `學20-2(含停辦)` 五列 header block
- Python normalization 能 canonicalize TVEDB `學2-3(大漢也要匯)` flat headers
- alias headers 可接受 `學校代碼(統計處)` / `單位代碼(統計處)` / `畢業生數-男` / `畢業生數-女`
- flat-header TVEDB import 會走名稱 lookup、blank fallback、short-name 去空白
- raw grouped-header HEDB compatibility path 可讀並優先用 `學制代碼` lookup
- missing required header 會在 `Validate` 階段 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- JSON persistence 與 MSSQL persistence 都能正確寫入 `SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO`

## 2026-10-01 Stage effect amendment 1.0.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## 2026-10-01 職責 amendment 1.1.0

Rules 保留來源粒度、型別轉換與既有lookup；四項目展列移至Shape，院系學位保持原1:1 identity Shape。單一owner parser收回stage private；reader及Validate共用HeaderMap保留必要性。學制／master SQL從resolver移入report-owned readonly QueryService，SQL、排序、code優先與錯誤順序保持。Prepare只技術plan；Commit沿用原MAXoffset、同transaction及原SEQ策略，補checked防止晚列整數溢位。Nullable model按原DDL對齊；business來源要求不放寬。合作數值原向零截斷保持，上界改在原row／field回InvalidCount，不留Unexpected。現在來源hash另保manifest，舊provenance不覆寫；全欄、兩輪DB與實際Bulk回滾後才finalreview。正式reference NOT_RUN。

### 同批明示文字行為修正

原source與JSON保留compatibility ideographs及NBSP，但VARCHAR實際DB把數／理映至一般字，英文名稱NBSP轉問號。這是已觀測資料損失，於Rules僅DepartmentName／DegreeChineseName／DegreeEnglishName依原trim／dash後NFKC；raw／normalized lexical完全保留。Wholeplan before精確原值、after僅三欄明示NFKC，其餘全部exact，不改identifier、shortname、表或SQL。DB驗收按after逐欄，不容差／全plan正規化，不宣稱任意Unicode皆可VARCHAR。

Current pinned TVEDB profile的headers為14欄（optional備註缺席），對应manifest／matrix依實際來源驗，不覆寫舊15欄歷史來源紀錄。
