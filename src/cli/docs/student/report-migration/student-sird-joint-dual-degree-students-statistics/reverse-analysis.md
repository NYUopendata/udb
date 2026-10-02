# Reverse Analysis — SirdJointDualDegreeStudentsStatistics

## Legacy entry and aggregate

- Form: `ImportExcel/OpenData/Student/FrmSirdJointDualDegreeStudentsStatistics.cs`
- Command handler: `ImportExcel/OpenDataInputModel/Student/SirdJointDualDegreeStudentsStatistics/Command/CreateJointDualDegreeStudentCommandHandler.cs`
- Batch insert: `ImportExcel/OpenDataInputModel/Student/SirdJointDualDegreeStudentsStatistics/Command/BatchInsertJointDualDegreeStudentCommand.cs`
- Department entity: `ImportExcel/OpenDataInputModel/Shared/AcademicDepartment.cs`
- Cooperation entity: `ImportExcel/OpenDataInputModel/Student/SirdJointDualDegreeStudentsStatistics/Entity/CooperationUnit.cs`
- Aggregate detail: `ImportExcel/OpenDataInputModel/Student/SirdJointDualDegreeStudentsStatistics/Entity/StudeyDetail.cs`

這張 slice 有一個不能漂移的 legacy 語義：`SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS` base table 同時被 `學9` 合作案件數 view 與 `學10` 修讀學生數 view 使用。legacy 匯入是保留 cooperation row 粒度寫 base table，後續再由報表端 distinct/group；CLI 不能先把來源列彙總成案件數。

legacy WinForms 直接讀 worksheet rows、查 reference tables，最後每筆來源列固定寫成 **2 筆 target rows**：

1. `Male`
2. `Female`

## Legacy lookup dependencies

1. `Public.GetUniversityKey(universityId)`
2. `Public.GetSchoolSystembyID(學制代碼)`
3. `Public.GetSchoolSystembyName(學制名稱 / 學制班別)`
4. `Public.GetSysRptMstKey(year, semester)` / 等價 `SYS_RPT_MST`
5. `IPEntities.GetsysKey("SEQ_RPT", preparedRowCount)`
6. `AcademicDepartment.FromString(isced, name)`
7. `CooperationUnit.FromValue(chineseName, englishName)`

對 CLI 的直接影響：

- `學校代碼` 必須先補成標準長度，再 lookup `UNIVERSITY_KEY`
- `SYSTEM_ID` persisted value 必須是 resolved `SYSTEM_DET_KEY`
- `EduSystem` resolver 必須維持 **code-first / name-fallback**
- `RPT_MST_KEY` 依 `YEAR + SEMESTER + ACTIVE='Y'` 取得
- 所有 target rows 共用同一批 `SEQ_RPT`
- blank `DepartmentId` 不能 fail-stop；要沿 legacy 改寫成 `N/A`
- blank `CooperationName` 不能 fail-stop；要沿 legacy 改寫成 `無`
- blank `CooperationEnglishName` 要沿 legacy 改寫成 `N/A`

## Workbook findings

### TVEDB

- Workbook: `.../技專/學生類.xlsx`
- Worksheet: `學9、10`
- row 1 = flat headers
- row 2 起 = data rows
- observed data rows = `912`
- raw source只有 `學制班別` 名稱，沒有 `學制代碼` / `單位類別`
- raw source的 `國別名稱` 出現在 `國別代碼` 前面

### HEDB

- Workbook: `.../校庫/114【校庫】學生類.xlsx`
- Worksheet: `學6(上下)`
- row 1 = note
- row 2 = merged title，實際值為 `學9、學10.雙聯學制學生人數、合作案件數統計`
- row 3-5 = grouped headers
- row 6 起 = data rows
- observed data rows = `3535`
- raw source保留 `學制代碼`、`學制名稱`、`單位類別`
- 真實資料存在 `TB8 / 不分學制 / 不分系所` 且 `單位代碼` 空白的 rows
- 真實資料也存在中文合作校名空白、只留英文合作校名的 rows

## Fixed target behavior

每筆 source row 固定展開成：

1. `Male`
2. `Female`

不可因 count 為 `0` 就 drop row。另有固定 defaults：

- `JOINT_DUAL_SERIAL_KEY = 1`
- `ISCED_ID = DEPARTMENT_ID`
- `EXTERNAL_DEPARTMENT_ID = DEPARTMENT_ID`
- `AREA = 合作學校國別代碼`
- `HAVE_DATA = 'Y'`
- `ACTIVE = 'N'`
- `TRX_USER_KEY = 'Robot'`
- `TRX_USER_SERIAL_KEY = 1`

## Legacy blank fallback that must not drift

legacy value objects 不是把部分 blank 欄位直接視為 invalid，而是先 canonicalize：

| Legacy rule | CLI closeout rule |
| --- | --- |
| `AcademicDepartment.FromString("", name)` | `DepartmentId -> N/A`，並同步寫到 `DEPARTMENT_ID` / `ISCED_ID` / `EXTERNAL_DEPARTMENT_ID` |
| `CooperationUnit.FromValue("", english)` | `CooperationName -> 無` |
| `CooperationUnit.FromValue(chinese, "")` | `CooperationEnglishName -> N/A` |

本次 acceptance 已驗證這不是理論 edge case：MSSQL closeout DB 中有 `636` 筆 target rows 寫入 `DEPARTMENT_ID='N/A'`，以及 `90` 筆 target rows 寫入 `COOPERATION_NAME='無'`，且都來自 HEDB。

## Normalization constraints that must not drift

1. HEDB `sourceHeaders` 必須對齊 Python/OpenXML merged-cell materialization 後的 header block，而不是 openpyxl 直接看到的 sparse row；真實形狀是 `1 / 22 / 23 / 23 / 23`。
2. TVEDB raw `學9、10` 的 `國別名稱` 在 `國別代碼` 前面；normalizer 只重寫 header，不重排資料列，所以 canonical workbook 必須保留這個順序。
3. TVEDB blank `學制代碼` / `單位類別` 是 provenance-only 欄位，只能留在 normalized workbook 尾端；若插進中間，CLI/OpenXML reader 重新讀回時會造成後續 numeric 欄位 left-shift。

## Header aliases that must remain accepted

| Workbook header | CLI canonical header |
| --- | --- |
| `學校代碼(統計處)` | `學校代碼` |
| `學院` | `學院名稱` |
| `單位代碼(統計處)` | `單位代碼` |
| `單位代碼(統計處代碼)` | `單位代碼` |
| `學制班別` | `學制名稱` |
| `學制班別(日間)` | `學制名稱` |
| `合作學校國別代碼` | `國別代碼` |
| `合作學校國別(地區)` | `國別名稱` |
| `合作學校中文名稱` | `中文名稱` |
| `合作學校英文名稱` | `英文名稱` |
| `修讀學生數本國學生男` | `修讀本國男` |
| `修讀學生數本國學生女` | `修讀本國女` |
| `修讀學生數對方學校學生男` | `修讀對方男` |
| `修讀學生數對方學校學生女` | `修讀對方女` |

## Intentional CLI scope

CLI 只保留會改變 persisted rows 的規則：lookup、degree parsing、blank fallback canonicalization、normalization order、audit defaults、`DATA_SOURCE` inference、`SEQ_RPT` key allocation，以及 `RPT_SEQ` monotonic offset。legacy UI-only console 提示與非阻斷式訊息不納入 blocking logic。
