# Reverse Analysis — SirdCollegeGrandPeopleStatisticsAndDegreeInfo

## Legacy entry and aggregate

- Form: `ImportExcel/OpenData/Student/FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo.cs`
- Aggregate: `ImportExcel/OpenDataInputModel/Student/SirdCollegeGrandPeopleStatisticsAndDegreeInfo/SirdCollegeGrandPeopleStatisticsAndDegreeInfo.cs`

Legacy 直接在 WinForms 端讀 row / cell、查 reference tables，然後把每筆來源列寫進 `SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO`。沒有額外 row expansion；一筆來源列對一筆 target raw row。

## Legacy lookup dependencies

1. `Public.GetUniversityKey(universityId)`
2. `Public.GetSchoolSystembyID(學制代碼)`
3. `Public.GetSchoolSystembyName(學制班別)`

對 CLI 的直接影響：

- `學校代碼` 必須先補成標準長度，再 lookup `UNIVERSITY_KEY`
- `EDU_SYSTEM_ID` persisted value 必須是 `SYSTEM_DET_KEY`
- HEDB `學制代碼` 要優先走 code lookup；沒有 code 時才能 fallback name lookup

## Workbook findings

### TVEDB

- Workbook: `.../技專/學生類.xlsx`
- Worksheet: `學2-3(大漢也要匯)`
- row 1 = flat headers
- row 2 起 = data rows
- observed data rows = `3381`
- distinct `學制班別` = `13`

### HEDB

- Workbook: `.../校庫/114【校庫】學生類.xlsx`
- Worksheet: `學20-2(含停辦)`
- row 1 = note
- row 2 = title
- row 3-5 = grouped headers
- row 6 起 = data rows
- observed data rows = `5720`
- grouped source 另外帶 `備註`、`單位類別` 兩欄，不進 target raw table

## Header mismatches that must not be reintroduced

| Workbook header | CLI canonical header |
| --- | --- |
| `學校代碼(統計處)` | `學校代碼` |
| `單位代碼(統計處)` | `單位代碼` |
| `學制班別` | `學制名稱` |
| `畢業授予學位-中文名稱` | `畢業授予學位中文名稱` |
| `畢業授予學位-英文名稱-全稱` | `畢業授予學位英文名稱全稱` |
| `畢業授予學位-英文名稱-簡稱` | `畢業授予學位英文名稱簡稱` |
| `畢業生數-小計` | `畢業總人數小計` |
| `畢業生數-男` | `畢業總人數男` |
| `畢業生數-女` | `畢業總人數女` |

CLI / normalizer 一律以 workbook 實際欄位作 canonical source，legacy literal 與 hyphen 版本只保留 alias。

## Source profiling notes

- `小計 == 男 + 女` 在 HEDB / TVEDB 兩邊都成立
- `學籍分組` 空白很多，但不影響 imported rows
- `DEGREE_ENGLISH_SHORT_NAME` 真實 source 沒有 blank，仍必須保留去空白規則
- legacy duplicate key（不含 short name）與 strict key（含 short name）在真實 source 都是 `0`

## Intentional CLI scope

下列 legacy behaviors 不保留：

1. `education_degree_list` 只記錯不擋 row 的 `_errors` side-channel
2. `CreateExcelFile()` debug/error workbook
3. 不影響 imported rows 的 legacy regex / duplicate side-check

CLI 只保留會改變 target persisted rows 的規則：lookup、blank fallback、short-name 去空白、audit defaults、`DATA_SOURCE` inference、以及 `RPT_SEQ` sequential offset。
