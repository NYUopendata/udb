# Reverse Analysis — SirdStudySituationStatistics

## Legacy entry and aggregate

- Form: `ImportExcel/OpenData/Student/FrmSirdStudySituationStatistics.cs`
- Aggregate: `ImportExcel/OpenDataInputModel/Student/SirdStudySituation/AggregateModel/StudySituationReport.cs`
- Entity: `ImportExcel/OpenDataInputModel/Student/SirdStudySituation/Entity/StudySituation.cs`
- App service: `ImportExcel/OpenDataInputModel/Student/SirdStudySituation/Service/StudySituationAppService.cs`
- Commands: `CreateStudySituationCommand.cs`, `BatchInsertStudySituationCommand.cs`

legacy WinForms 的核心粒度不是 `性別` 展開，而是 **每筆來源列本身就帶一個 gender**，再把四個統計項目寫成四筆 target rows。

## Fixed row expansion

每筆 source row 固定展開成：

1. `Interscholastic`
2. `Minor`
3. `DoubleMajor`
4. `Coures`

注意：

- `Coures` 是 legacy token 拼字，CLI 與 target table 都必須保留。
- target column 名稱同樣保留 DB legacy typo：`STUDEY_KIND`。
- 不可因 count 為 `0` 就 drop row；每筆來源列一定保留 4 筆 rows。

## Legacy lookup dependencies

1. `Public.GetUniversityKey(universityId)`
2. `SYS_SYSTEM_DET`：有 `學制代碼` 時先查 `SCHOOL_SYSTEM`，否則 fallback `SYSTEM_NAME`
3. `Public.GetSysRptMstKey(year, semester)` / 等價 `SYS_RPT_MST`
4. `IPEntities.GetsysKey("SEQ_RPT", preparedRowCount)`
5. `AcademicDepartment.FromString(isced, name)`

對 CLI 的直接影響：

- `學校代碼` 必須先補成標準長度，再 lookup `UNIVERSITY_KEY`
- `SYSTEM_ID` persisted value 必須是 resolved `SYSTEM_DET_KEY`
- `EduSystem` resolver 必須維持 **code-first / name-fallback**
- `RPT_MST_KEY` 依 `YEAR + SEMESTER + ACTIVE='Y'` 取得
- 所有 target rows 共用同一批 `SEQ_RPT`
- blank `DepartmentId` 不能 fail-stop；要沿 legacy 改寫成 `N/A`

## Workbook findings

### TVEDB

- Workbook: `.../技專/學生類.xlsx`
- Worksheet: `學6、7、8`
- row 1 = flat headers
- row 2 起 = data rows
- observed data rows = `4473`
- raw source只有 `學制班別` 名稱，沒有 `學制代碼` / `單位類別`

### HEDB

- Workbook: `.../校庫/114【校庫】學生類.xlsx`
- Worksheet: `學9(上下)`
- row 1 = note
- row 2 = merged title，實際值為 `學6、7 、8.校際選課、輔系、雙主修、學分學程人次`
- row 3 = flat headers
- row 4 起 = data rows
- observed data rows = `11538`
- raw source保留 `學制代碼`、`學制名稱`、`單位類別`
- 真實資料存在 `RNB1` / `RB6` / `TB2` 等 acceptance 需額外補 seed 的 school-system codes

## Normalized workbook constraints

兩邊最終都 canonicalize 成同一組業務欄位，但 header order 必須 source-specific：

| Source | Canonical detail |
| --- | --- |
| HEDB | 保留 `學制代碼 -> 學制名稱 -> 性別 -> 4 個 count -> 單位類別` |
| TVEDB | 先寫 `學制名稱 -> 性別 -> 4 個 count`，再把 synthetic blank `學制代碼` / `單位類別` append 在尾端 |

如果把 TVEDB blank `學制代碼` 插在中間，normalized workbook 再由 CLI/OpenXML 讀取時會把 `學制名稱` / `性別` / counts 整體左移；因此這個 tail-column canonicalization 是 slice-specific hard requirement。

## Persistence defaults

真正會影響 persisted rows 的 legacy defaults 是：

- `STUDY_SITUATION_SERIAL_KEY = 1`
- `ISCED_ID = DEPARTMENT_ID`
- `EXTERNAL_DEPARTMENT_ID = '-'`
- `HAVE_DATA = 'Y'`
- `ACTIVE = 'N'`
- `TRX_USER_KEY = 'Robot'`
- `TRX_USER_SERIAL_KEY = 1`

## Legacy blank fallback that must not drift

legacy value objects 不是把部分 blank 欄位直接視為 invalid，而是先 canonicalize：

| Legacy rule | CLI closeout rule |
| --- | --- |
| `AcademicDepartment.FromString("", name)` | `DepartmentId -> N/A`，並同步寫到 `DEPARTMENT_ID` / `ISCED_ID` |

這個 fallback 已被測試鎖住，但本輪真實 acceptance `DEPARTMENT_ID='N/A'` 實際命中 `0` rows。

## Header aliases that must remain accepted

| Workbook header | CLI canonical header |
| --- | --- |
| `學校代碼(統計處)` | `學校代碼` |
| `學校代號` | `學校代碼` |
| `單位代碼(統計處)` | `單位代碼` |
| `單位代碼(統計處代碼)` | `單位代碼` |
| `科系代碼` | `單位代碼` |
| `學系名稱` | `單位名稱` |
| `科系名稱` | `單位名稱` |
| `學制班別` | `學制名稱` |
| `學制班別(日間)` | `學制名稱` |
| `學分學程人次(含教育學程及一般學程)` | `學分學程人次` |

## Intentional CLI scope

CLI 只保留會改變 persisted rows 的規則：`UNIVERSITY_KEY` lookup、`SYS_SYSTEM_DET` dual-path lookup、`RPT_MST_KEY` lookup、4-row `STUDEY_KIND` expansion、blank count `-> 0`、tail synthetic columns canonicalization、`SEQ_RPT` key allocation，以及 `RPT_SEQ` monotonic offset。legacy UI-only console 提示與非阻斷式訊息不納入 blocking logic。
