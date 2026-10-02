# Reverse Analysis — SirdContinuingEducationAndExchangeStudentsStatistics

## Legacy entry and aggregate

- Form: `ImportExcel/OpenData/Student/FrmSirdContinuingEducationAndExchangeStudentStatistics.cs`
- Aggregate: `ImportExcel/OpenDataInputModel/Student/SirdContinuingEducationAndExchangeStudents/Entities/ContinuingEducationAndExchangeStudent.cs`
- App service: `ImportExcel/OpenDataInputModel/Student/SirdContinuingEducationAndExchangeStudents/AppService/ContinuingEducationAndExchangeStudentsAppService.cs`

Legacy WinForms 直接讀 worksheet rows、查 reference tables，再把每筆來源列寫成 **2 筆 target rows**：

1. `Male`
2. `Female`

## Legacy lookup dependencies

1. `Public.GetUniversityKey(universityId)`
2. `Public.GetSchoolSystembyID(學制代碼)`
3. `Public.GetSchoolSystembyName(學制名稱/學制班別)`
4. `Public.GetSysRptMstKey(year, semester)` / 等價 `SYS_RPT_MST`
5. `IPEntities.GetsysKey("SEQ_RPT", preparedRowCount)`

對 CLI 的直接影響：

- `學校代碼` 必須先補成標準長度，再 lookup `UNIVERSITY_KEY`
- `SYSTEM_ID` persisted value 必須是 resolved `SYSTEM_DET_KEY`
- `EduSystem` resolver 必須維持 **code-first / name-fallback**
- `RPT_MST_KEY` 依 `YEAR + SEMESTER + ACTIVE='Y'` 取得
- 所有 target rows 共用同一批 `SEQ_RPT`

## Workbook findings

### TVEDB

- Workbook: `.../技專/學生類.xlsx`
- Worksheet: `學5`
- row 1 = flat headers
- row 2 起 = data rows
- observed data rows = `1826`
- raw source只有 `學制班別` 名稱與中文 category 名稱
- raw source沒有 `學制代碼`、`單位類別`、`附設華語文中心`

### HEDB

- Workbook: `.../校庫/114【校庫】學生類.xlsx`
- Worksheet: `學8(上下)`
- row 1 = note
- row 2 = merged title
- row 3-4 = grouped headers
- row 5 起 = data rows
- observed data rows = `9878`
- raw source保留 `學制代碼`、`學制名稱`、`單位類別`
- `出國進修、交流期間` 已經是 `001..010` code

## Fixed target behavior

每筆 source row 固定展開成：

1. `Male`
2. `Female`

不可因 count 為 `0` 就 drop row。另有固定 defaults：

- `EXCHANGE_STUDENTS_SERIAL_KEY = 1`
- `EXTERNAL_DEPARTMENT_ID = ""`
- `HAVE_DATA = 'Y'`
- `ACTIVE = 'N'`
- `TRX_USER_KEY = 'Robot'`
- `TRX_USER_SERIAL_KEY = 1`
- `LearnChinese` 缺值時 persisted value = `"-"`

## Normalization constraint that must not drift

TVEDB raw `學5` 沒有 `學制代碼` / `單位類別`。Python normalizer 雖然可以補 synthetic blank headers，但它對資料列只有 tail-padding，**不會在資料列中間 materialize blank values**。因此：

| Source | Canonical order |
| --- | --- |
| HEDB | `... 單位名稱, 學制代碼, 學制名稱, 國別代碼 ... 女, 單位類別` |
| TVEDB | `... 單位名稱, 學制名稱, 國別代碼 ... 女, 學制代碼, 單位類別` |

如果把 TVEDB blank `學制代碼` 插在 `學制名稱` 前面，normalized workbook 重新被 CLI/OpenXML reader 讀回時，`女` 會整體左移並在 `Validate` 階段報 `MissingCellValue(FemaleCount)`。這次 closeout 已把此規則鎖成 regression。

## Header aliases that must remain accepted

| Workbook header | CLI canonical header |
| --- | --- |
| `學校代碼(統計處)` | `學校代碼` |
| `學院` | `學院名稱` |
| `單位代碼(統計處)` | `單位代碼` |
| `學制班別` | `學制名稱` |
| `學制班別(日間)` | `學制名稱` |
| `對方學校(機構)國別(地區)代碼` | `國別代碼` |
| `對方學校(機構)國別(地區)` | `國別名稱` |
| `對方學校(機構)名稱-中文名稱` | `中文名稱` |
| `對方學校(機構)名稱-英文名稱` | `英文名稱` |
| `本國學生-男` | `男` |
| `本國學生-女` | `女` |

## Intentional CLI scope

CLI 只保留會改變 persisted rows 的規則：lookup、category parsing、synthetic blank normalization order、audit defaults、`DATA_SOURCE` inference、`SEQ_RPT` key allocation，以及 `RPT_SEQ` monotonic offset。任何 legacy UI-only訊息或 non-blocking console output 都不納入 blocking logic。
