# Reverse Analysis — SirdParticipationStatistics

## Legacy entry and aggregate

- Form: `ImportExcel/OpenData/Student/FrmSirdParticipation.cs`
- Aggregate: `ImportExcel/OpenDataInputModel/Student/SirdParticipationStatisticscs.cs`

Legacy 直接在 UI 端讀 row / cell，沒有額外 service layer。每筆來源 row 先建 `SirdParticipationStatisticscs` aggregate，再把四個 measures 依序 append 到 `ParticipationList`。

## Legacy lookup dependencies

1. `Public.GetUniversityKey(universityId)`
2. `Public.GetRptMstKey(year, "2")`
3. `Public.GetSchoolSystembyID(學制代碼)`
4. `Public.GetSchoolSystembyName(學制名稱)`

對 CLI 的直接影響：

- 不能只靠 `SYS_B_PERIOD`；必須新增 `SYS_RPT_MST` resolver
- `SYSTEM_ID` 必須寫 `SYSTEM_DET_KEY`，所以 dual lookup 只能把 `學制代碼/名稱` 當 query token

## Workbook findings

### TVEDB

- Workbook: `.../技專/學生類.xlsx`
- Worksheet: `學15`
- row 1 = flat headers
- row 2 起 = data rows
- observed data rows = `408`
- distinct `學制班別` = `13`

### HEDB

- Workbook: `.../校庫/114【校庫】學生類.xlsx`
- Worksheet: `學19`
- row 1 = title
- row 2 = grouped headers
- row 3 = subgroup headers
- row 4 起 = data rows
- observed data rows = `451`
- title row 仍標 `學15`

## Header mismatches that must not be reintroduced

| Workbook header | Legacy literal |
| --- | --- |
| `學校代碼(統計處)` | `學校代碼` |
| `參與競賽獲獎人次` | `參與競獲獎人次` |
| `學生論文出版及展演活動-篇數(場數)` | `學生論文出版及展演活動篇數(場數)` |
| `學生論文出版及展演活動-人次` | `學生論文出版及展演活動人次` |

CLI / normalizer 一律以 workbook 實際欄位作 canonical source，legacy typo 只保留 alias。
