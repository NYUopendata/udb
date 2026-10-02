# Reverse Analysis: SirdDelayGraduationStatistics

Document metadata:
- Version: 1.0.0
- Last updated: 2026-05-30

## Legacy Entry Points

| File | Role |
| --- | --- |
| `ImportExcel/OpenData/Student/FrmSirdDelayGraduation.cs` | Windows Forms import entry point |
| `ImportExcel/OpenDataInputModel/Student/DelayGraduation/Entity/DelayFactor.cs` | Factor code constants and Excel column order |
| `ImportExcel/OpenDataInputModel/Student/DelayGraduation/Command/CreateDelayGraduationCommand.cs` | DB insert command construction |
| `ImportExcel/OpenDataInputModel/Student/DelayGraduation/Entity/DelayGraduation.cs` | Domain model for a single delay graduation row |

## Target Table

`SIRD_DELAY_GRADUATION_STATISTICS` in schema `dbo`.

Key columns:

| Column | Type | Notes |
| --- | --- | --- |
| `DELAY_GRADUATION_KEY` | varchar(12) | `SEQ_RPT` allocated PK |
| `DELAY_GRADUATION_SERIAL_KEY` | int | Always `1` |
| `RPT_MST_KEY` | varchar(12) | Report master key |
| `DATA_SOURCE` | varchar(12) | `HEDB` or `TVEDB` |
| `UNIVERSITY_KEY` | varchar(12) | Resolved from university id |
| `COLLEGE_NAME` | varchar(100) | College/院 name (note: NOT `COLLAGE_NAME`) |
| `ISCED_ID` | varchar(12) | Same as `DEPARTMENT_ID` |
| `DEPARTMENT_ID` | varchar(12) | Dept code, or `N/A` if blank |
| `DEPARTMENT_NAME` | varchar(100) | |
| `SYSTEM_ID` | varchar(12) | Education system key |
| `GENDER` | varchar(10) | `Male` / `Female` |
| `STATUS` | varchar(1) | `Y` (indigenous) / `N` (non-indigenous) |
| `DELAY_TIME` | int | Required; blank → error |
| `FACTOR` | varchar(2) | `1`–`10` (one row per factor) |
| `COUNT` | int | Can be null/0 |
| `HAVE_DATA` | varchar(1) | Always `Y` |
| `ACTIVE` | varchar(1) | Always `N` |

## Source Workbooks

### HEDB 學26

5-row header structure after OpenXML `fill_merged_cells` materialization:
- Row 1: 1 cell (note about 研究學院)
- Row 2: 23 repeated title cells (`學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計` + 換行補充)
- Row 3: 7 cells (mostly blank, note about 班別名稱)
- Row 4: 24 cells (main headers; cols 13–23 all become `申請延長修業年限因素`, col 24 is `單位類別`)
- Row 5: 24 cells (cols 1–12 are filled from row 4 vertical merge; cols 13–23 are factor sub-headers; col 24 is `單位類別`)

Normalized output headers are canonicalized to:
`["學年度","學期","學校代碼","學校名稱","學院","單位代碼","單位名稱","學制代碼","學制名稱","性別","身份類別","延長修業學期數","小計","因畢業學分未修滿因素","因未通過畢業門檻因素","因修讀雙主修因素","因修讀輔系因素","因修讀跨校學位因素","因出國學習因素","因修讀教育學程(學分學程)因素","因病因素","因個人因素","其他因素","單位類別"]`

**身份類別** in HEDB: `Y` / `N` (pass-through).

### TVEDB 學4

1-row flat header (22 columns, no `學制代碼` or `單位類別`):
`["學年度","學期","學校統計處代碼","學校名稱","學院","單位代碼(統計處代碼)","單位名稱","學制班別","性別","身份類別","延長修業學期數","小計","因畢業學分未修滿因素","因未通過畢業門檻(修件)因素","因修讀雙主修因素","因修讀輔系因素","因修讀跨校學位因素","因出國學習因素","因修讀教育學程(學分學程)因素","因病因素","因個人因素","其他因素"]`

**身份類別** in TVEDB: `原住民族學生` / `非原住民族學生`.
**DoNotPass** alias: `因未通過畢業門檻(修件)因素` (vs HEDB `因未通過畢業門檻(條件)因素`).

## Factor Mapping (from legacy DelayFactor.cs)

Excel column order maps to factor codes:

| Excel Column | Field | FACTOR code |
| --- | --- | --- |
| 12 | SubTotal | (skipped) |
| 13 | NotEnough | `1` |
| 14 | DoNotPass | `2` |
| 15 | DoubleMajor | `3` |
| 16 | Minor | `4` |
| 17 | CrossSchool | `5` |
| 18 | StudyAbroad | `6` |
| 19 | TeacherEducationProgram | `8` |
| 20 | Sick | `9` |
| 21 | Personal | `10` |
| 22 | Other | `7` (last in Excel but factor code 7) |

ShapeTargetStage writes rows in factor-code order: 1,2,3,4,5,6,7,8,9,10.
