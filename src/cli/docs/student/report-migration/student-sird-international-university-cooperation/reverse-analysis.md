# Reverse Analysis — SirdInternationalUniversityCooperation

## Legacy entry and aggregate

- Form: `ImportExcel/OpenData/Student/FrmSirdInterNationalUniversityCooperation.cs`
- Aggregate: `ImportExcel/OpenDataInputModel/Student/SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION.cs`
- Related processor: `ImportExcel/ReportProcessing/Processors/SirdInternationalUniversityCooperationProcessor.cs`

legacy WinForms 的核心行為很固定：每筆來源列代表一個 `學校 x 國別` 粒度，最後會寫成 4 筆 target rows。

## Fixed row expansion

每筆 source row 固定展開成：

1. `Partner`
2. `DualDegree`
3. `ExchangeProgrammeAmount`
4. `ExchangeProgrammeCount`

不可因 count 為 `0` 就 drop row。這 4 筆 row 共用同一組 `YEAR / DATA_SOURCE / UNIVERSITY_KEY / NATION_ID`。

## Legacy lookup dependencies

1. `Public.GetUniversityKey(universityId)`
2. `IPEntities.GetsysKey("SEQ_RPT", preparedRowCount)`

此 slice 沒有 `RPT_MST_KEY`、沒有 `SYSTEM_ID`，也沒有 `SEMESTER` persistence，所以 acceptance DB 只需要保留最小依賴：

- `SYS_B_UNIVERSITY`
- `SYS_SEQ`
- `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`

## Workbook findings

### TVEDB

- Workbook: `.../技專/學生類.xlsx`
- Worksheet: `學11`
- row 1 = flat headers
- row 2 起 = data rows
- observed data rows = `348`
- `交流計畫金額` 真實 cell 是字串，例如 `2940000.000`

### HEDB

- Workbook: `.../校庫/114【校庫】學生類.xlsx`
- Worksheet: `研8`
- row 1 = title
- row 2 = main headers
- row 3 = grouped subheaders
- row 4 起 = data rows
- observed data rows = `1858`

materialized grouped-header block 為：

| Row | Materialized cells |
| --- | --- |
| 1 | `學11.學校辦理國際合作與交流資料表-以「校」統計` |
| 2 | `學年度 / 學校代碼(統計處) / 學校名稱 / 合作國別(地區)代碼 / 合作國別(地區) / 與國外及兩岸大學建立姊妹校數 / 建立跨國學位合作(雙聯學制)學校數 / 與國外及兩岸學校進行學術合作交流計畫 / 與國外及兩岸學校進行學術合作交流計畫` |
| 3 | `學年度 / 學校代碼(統計處) / 學校名稱 / 合作國別(地區)代碼 / 合作國別(地區) / 與國外及兩岸大學建立姊妹校數 / 建立跨國學位合作(雙聯學制)學校數 / 件數 / 金額` |

## Legacy bug intentionally fixed

legacy form 先做 `GetsysKey(dataList.Count())`，但實際會寫 `dataList.Count() * 4` rows；這是明顯少配 key。CLI 已改成：

- prepared row count = `source_rows * 4`
- `SEQ_RPT` exact allocation = `prepared row count`

這個修正是 intentional behavioral fix，不可漂移回 legacy under-allocation。

## Header aliases that must remain accepted

| Workbook header | CLI canonical header |
| --- | --- |
| `學校代碼(統計處)` | `學校代碼` |
| `合作國別(地區)代碼` | `國別代碼` |
| `合作國別(地區)` | `國別名稱` |
| `與國外及兩岸大學建立姊妹校數` | `姊妹校數` |
| `建立跨國學位合作(雙聯學制)學校數` | `雙聯學制學校數` |

## Intentional CLI scope

CLI 只保留會改變 persisted rows 的規則：`UNIVERSITY_KEY` lookup、`DATA_SOURCE` inference、4-row item expansion、decimal-string amount parsing、`SEQ_RPT` exact allocation、`RPT_SEQ` monotonic offset，以及 audit defaults。legacy UI-only 訊息不納入 blocking logic。
