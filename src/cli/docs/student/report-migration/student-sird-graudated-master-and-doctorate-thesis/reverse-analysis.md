# Reverse Analysis — SirdGraudatedMasterAndDoctorateThesis

## Legacy entry and aggregate

- Form: `ImportExcel/OpenData/Student/FrmSirdGraudatedMasterAndDoctorateThesis.cs`
- Aggregate: `ImportExcel/OpenDataInputModel/Student/SirdGraudatedMasterAndDoctorateThesis.cs`
- Processor: `ImportExcel/ReportProcessing/Processors/SirdGraudatedMasterAndDoctorateThesisProcessor.cs`

Legacy 在 WinForms 端直接讀 row / cell、查 reference tables，然後把每筆來源列寫成 `1 master + 13 detail`。兩張 target table 都會被同一輪匯入更新：

1. `GraudatedMasterAndDoctorateThesisMaster`
2. `GraudatedMasterAndDoctorateThesisDetail`

## Legacy lookup dependencies

1. `Public.GetUniversityKey(universityId)`
2. `Public.GetSchoolSystembyID(學制代碼)`
3. `Public.GetSchoolSystembyName(學制班別)`
4. `IPEntities.GetsysKey("SEQ_RPT", preparedRowCount)`

對 CLI 的直接影響：

- `學校代碼` 必須先補成標準長度，再 lookup `UNIVERSITY_KEY`
- `EDU_SYSTEM_ID` persisted value 必須是 `SYSTEM_DET_KEY`
- resolver 的最終效果必須是 **name-first / code-fallback**
- master/detail key 都要走同一批 `SEQ_RPT`

## Workbook findings

### TVEDB

- Workbook: `.../技專/學生類.xlsx`
- Worksheet: `學2-4`
- row 1 = flat headers
- row 2 起 = data rows
- observed data rows = `949`
- percentage columns 是 literal `%` 字串
- raw workbook 沒有 `學籍分組` header；normalizer 需要補一欄 blank canonical `學籍分組`

### HEDB

- Workbook: `.../校庫/114【校庫】學生類.xlsx`
- Worksheet: `學20-3`
- row 1 = note
- row 2 = title
- row 3-4 = grouped headers
- row 5 起 = data rows
- observed data rows = `3667`
- grouped source 額外帶 `學制代碼`、`單位類別`

## Fixed row expansion shape

每筆 source row 必須固定展開成：

1. **master x 1**
2. **detail x 13**

detail order 是 legacy hard-coded：

1. `GraudatedCount / A`
2. `AcademicResearchEthicsEducation / A1`
3. `AcademicResearchEthicsEducation / A2`
4. `AcademicResearchEthicsEducation / A3`
5. `AcademicResearchEthicsEducation / B`
6. `Thesis / C1`
7. `Thesis / C2`
8. `Thesis / C3`
9. `Thesis / D`
10. `ExaminationCommittee / E`
11. `ExaminationCommittee / F`
12. `ExaminationCommittee / G`
13. `ExaminationCommittee / H`

另外兩個 serial key 都是固定值：

- `GraudatedThesisMasterSerialKey = 1`
- `GraudatedThesisDetailSerialKey = 1`

## Percentage behavior that must not drift

Legacy `AddThesisDetail()` 對 `B/D/H` 的規則不是單純 decimal parse：

| Source literal | Persisted numeric |
| --- | --- |
| `100%` | `100` |
| `33.33%` | `33.33` |
| `0.6667` | `66.67` |
| `3.85E-2` | `3.85` |
| `1` | `100` |
| blank | `0` |

真實 source profiling 已確認：

- TVEDB 百分比欄沒有 blank
- HEDB 百分比欄有 `6` 個 blank，分布在 `B/D/H`
- HEDB normalized workbook 可能把 fraction cell 序列化成 scientific notation，例如 `3.85E-2`

因此 CLI 不能把 blank 當 validation failure，必須對齊 legacy 行為寫入 `0`。

## Header mismatches that must not be reintroduced

| Workbook header | CLI canonical header |
| --- | --- |
| `學校代碼(統計處)` | `學校代碼` |
| `單位代碼(統計處)` | `單位代碼` |
| `單位代碼(統計處代碼)` | `單位代碼` |
| `學制班別` | `學制名稱` |
| `畢業生修讀學術倫理教育課程人數及比率-修習比率(%)` | `修習比率(%)(B)` |
| `學位論文-延後及不公開比率(%)` | `延後及不公開比率(%)(D)` |
| `學位論文考試委員人次-遴聘稀少或特殊條件之考試委員人次比率(%)` | `遴聘稀少或特殊條件之考試委員人次比率(%)(H)` |

CLI / normalizer 一律以 workbook 實際欄位作 canonical source，legacy literal 與 formula 版本只保留 alias。

## Intentional CLI scope

下列 legacy behaviors 不保留成 blocking logic：

1. `Console.WriteLine("A1+A2+A3 != A")`
2. `Console.WriteLine("C1+C2+C3 != A")`

CLI 只保留會改變 target persisted rows 的規則：lookup、blank fallback、百分比換算、audit defaults、`DATA_SOURCE` inference、`SEQ_RPT` key allocation、以及 master/detail 的各自 `RPT_SEQ` offset。
