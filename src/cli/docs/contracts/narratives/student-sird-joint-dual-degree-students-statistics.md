# SirdJointDualDegreeStudentsStatistics narrative

Document metadata:
- Version: 0.1.2
- Status: acceptance-complete
- Last updated: 2026-10-02
- Contract binding: `../student-sird-joint-dual-degree-students-statistics.contract.yaml`
- Changelog:
  - 0.1.0 / 2026-05-28: Added the student joint-dual dual-source CLI slice contract for TVEDB `學9、10` + HEDB `學6(上下)`, including degree hard-fail parsing, grouped-header compatibility, and single-table acceptance DB bindings.

## Version 0.1.0

`SirdJointDualDegreeStudentsStatistics` 是非統計處 student family 的雙來源單表 slice。SOP 主路徑是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-sird-joint-dual-degree-students-statistics import`，而且高教司 HEDB `學6(上下)` 與技職司 TVEDB `學9、10` 必須作為同一個 migration slice 一起 acceptance / verification。

這張 slice 有一個不能漂移的 legacy 語義：`SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS` base table 同時餵給「學9 合作案件數」與「學10 修讀學生數」。base table本身不存「案件數」欄位；案件數 view 是對 cooperation row 做 distinct / group count。CLI 因此必須保留 source cooperation row 粒度，不能在 importer 內先把來源列彙總成案件數。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmSirdJointDualDegreeStudentsStatistics.cs`，核心 rules 分散在：

1. `ImportExcel/OpenDataInputModel/Student/SirdJointDualDegreeStudentsStatistics/Command/CreateJointDualDegreeStudentCommandHandler.cs`
2. `.../Command/BatchInsertJointDualDegreeStudentCommand.cs`
3. `.../Entity/AcademicDegree.cs`
4. `.../Entity/StudeyDetail.cs`

真正會改變 persisted rows 的 legacy 規則有：

1. `學校代碼` 必須先補成標準 code，再 lookup `UNIVERSITY_KEY`
2. `RPT_MST_KEY` 必須由 `YEAR + SEMESTER + ACTIVE='Y'` lookup `SYS_RPT_MST`
3. `EduSystem` lookup 是 **學制代碼優先，查不到才 fallback 學制名稱**
4. `授予學位` 只接受有效 degree code / 名稱；CLI 故意改成 unknown degree **hard-fail**
5. `AREA` persisted value 必須是 `合作學校國別代碼`，不是國別名稱
6. 每筆來源列固定展開成 `Male` / `Female` 兩筆 target rows，`0` count 也照寫
7. `AcademicDepartment.FromString("", name)` 會把 blank `DepartmentId` canonicalize 成 `N/A`
8. `CooperationUnit.FromValue("", english)` 會把 blank 中文合作校名 canonicalize 成 `無`；blank 英文合作校名則 canonicalize 成 `N/A`
9. `JOINT_DUAL_SERIAL_KEY = 1`
10. `ISCED_ID = DEPARTMENT_ID`，`EXTERNAL_DEPARTMENT_ID = DEPARTMENT_ID`
11. audit defaults 固定 `HAVE_DATA='Y'`, `ACTIVE='N'`, `TRX_USER_KEY='Robot'`, `TRX_USER_SERIAL_KEY=1`

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-STUDENT-1141201` | `114【校庫】學生類.xlsx` | `學6(上下)` | `3535` |
| `SRC-TVEDB-STUDENT-1141201` | `學生類.xlsx` | `學9、10` | `912` |

實際 workbook shape：

1. TVEDB `學9、10` 是 flat-header workbook，row 1 直接是 headers，row 2 起就是 data rows。
2. HEDB `學6(上下)` 有 row 1 note、row 2 merged title、row 3-5 grouped headers，row 6 起才是 data rows。
3. HEDB raw source 額外帶 `學制代碼`、`單位類別`，而且 `授予學位` 是單欄 code-like 值。
4. TVEDB raw source 只有 `學制班別` 名稱，且 `國別名稱` 出現在 `國別代碼` 前面，沒有 `學制代碼` / `單位類別`。

真實 source profiling 顯示：

- HEDB `學制代碼 / 學制名稱` 共有 `RB1/學士班`, `RD1/博士班`, `RM1/碩士班`, `RNB2/進修學士班`, `RNM2/碩士在職專班`, `TB8/不分學制`
- TVEDB `學制名稱` 額外出現 `二技(日)`, `五專(日)`, `四技(日)`, `四技進修部`
- HEDB `授予學位` 觀測值為 `1`, `2`, `3`, `4`, `6`
- TVEDB `授予學位` 觀測值為 `副學士`, `副學士及學士`, `博士`, `學士`, `學士及碩士`, `碩士`

## Normalization Bindings

Python preprocessor 使用兩個 mappings：

- `student-sird-joint-dual-degree-students-statistics-hedb`
- `student-sird-joint-dual-degree-students-statistics-tvedb`

Normalization 決策：

1. HEDB 產出 23 欄 canonical workbook，保留 `學校名稱`、`學制代碼`、`單位類別`
2. TVEDB 也產出 23 欄 canonical workbook，但 `學制代碼` / `單位類別` 由 normalizer 補成 blank provenance-only 欄位，而且必須 append 在輸出尾端
3. HEDB canonical 順序保留 `學制代碼 -> 學制名稱 -> 國別代碼 -> 國別名稱`
4. TVEDB canonical 順序保留 raw source `國別名稱 -> 國別代碼`，因為 normalizer 只重寫 header、不重排資料列
5. `學校代碼(統計處)` 正規化成 `學校代碼`
6. `學院` 正規化成 `學院名稱`
7. `單位代碼(統計處)` / `單位代碼(統計處代碼)` 正規化成 `單位代碼`
8. `學制班別` / `學制班別(日間)` 正規化成 `學制名稱`
9. grouped-header raw workbook reader compatibility path 保留，但正式 acceptance 以 Python normalized workbook 為準

## Pipeline Bindings

Pipeline 固定走：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑或 normalized artifact prefix 推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `RPT_MST_KEY` 由 `SYS_RPT_MST` 的 `YEAR + SEMESTER + ACTIVE='Y'` resolve
- `EDU_SYSTEM_ID` 先試 `學制代碼 -> SCHOOL_SYSTEM`，查不到才 fallback `學制名稱 -> SYSTEM_NAME`
- `授予學位` 同時接受 HEDB code `1..8` 與 TVEDB 中文名稱，最後 persisted 為 `1..8`
- `AREA` persisted value 固定用 `合作學校國別代碼`
- blank `DepartmentId` 會沿 legacy `AcademicDepartment` 規則改成 `N/A`
- blank `CooperationName` / blank `CooperationEnglishName` 會沿 legacy `CooperationUnit` 規則改成 `無` / `N/A`
- 每筆 source row 產生 **Male + Female 各 1 筆**
- `GENDER` persisted token 固定是 `Male` / `Female`，不是 `男` / `女`

## Persistence Bindings

Target raw table 是 `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`。此 slice 會消耗 `SYS_SEQ.SEQ_RPT`：

1. `JOINT_DUAL_KEY` 由 `SEQ_RPT` 依 prepared row count exact allocation
2. `RPT_SEQ` 從 target table `MAX(RPT_SEQ)+1` 起算
3. `SYSTEM_ID` persisted value 是 resolved `SYSTEM_DET_KEY`
4. `ISCED_ID`、`EXTERNAL_DEPARTMENT_ID` 與 `DEPARTMENT_ID` 都使用 canonicalized `DepartmentId`；若 raw blank 且 `DepartmentName` 有值，三欄都寫 `N/A`
5. 每筆 gender row 同時帶四組 counts：`NATIVE_COUNT`、`OPPOSITE_COUNT`、`T_NATIVE_COUNT`、`T_OPPOSITE_COUNT`

## Acceptance DB Bindings

此 slice 的真實 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SYSTEM_DET`
- `SYS_RPT_MST`
- `SYS_SEQ`
- `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`

Acceptance DB 需要同時保留：

1. HEDB 真實 `SCHOOL_SYSTEM` codes：`RB1`, `RD1`, `RM1`, `RNB2`, `RNM2`, `TB8`
2. TVEDB-only names：`二技(日)`, `五專(日)`, `四技(日)`, `四技進修部`
3. `SYS_RPT_MST` active rows for `113/1` and `113/2`

這樣 HEDB code-first 路徑與 TVEDB name-only 路徑都能在 acceptance DB 內 resolve 到 deterministic `SYSTEM_DET_KEY`。

## Quality Bindings

最低測試集合包括：

- Python normalization 能 flatten HEDB `學6(上下)` note + title + 三層 grouped-header block
- Python normalization 能 canonicalize TVEDB `學9、10` flat headers，並把 blank `學制代碼` / `單位類別` 固定補在輸出尾端
- alias headers 可接受 `學校代碼(統計處)` / `學院` / `單位代碼(統計處代碼)` / `學制班別`
- degree parser 可同時 parse HEDB code 與 TVEDB 中文名稱，且 unknown degree 會 hard-fail
- flat-header TVEDB import 會展開 male/female 兩筆 target rows，且 `DataSource=TVEDB`
- normalized TVEDB flat workbook 重新被 CLI 讀回時，trailing blank `學制代碼` / `單位類別` 不會讓 female counts left-shift
- raw grouped-header HEDB compatibility path 可讀並優先用 `學制代碼` lookup
- blank `DepartmentId` 會寫成 `N/A`
- blank `CooperationName` 會寫成 `無`
- missing required header 會在 `Validate` 階段 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- JSON persistence 與 MSSQL persistence 都能正確寫入 target table，且 `SEQ_RPT` / `RPT_SEQ` 行為正確

## 2026-10-01 Stage effect amendment 0.1.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 0.1.2

此輪不重造既有Shape；Rules來源粒度與原numeric/lookup優先序保持，報表數值helper改為Rules私有。Shape完成原展列及target欄映射，Prepare只投影既成值、序號與稽核。查詢沿既有readonly QueryService/DTO pattern，保留sameconn code-first TOP1排序與blankkey fallback。寫入加checked原MAX offset，Study COUNT只infra nullable對齊DDL。若before實測VARCHAR名稱相容字形損失，僅已確認target名稱於Shape NFKC，raw/normalized文字仍完全保留。完整QA與限定source/欄/值證據在[本輪packet](../../student/report-migration/stage-role-audit-2026-10-01/sird-existing/contract-qa.md)；正式references仍NOT_RUN。

本輪實測44列名稱損失均為Study的DEPARTMENT_NAME，只有該slice於Shape修正；本slice名稱值保持，不新增NFKC。
